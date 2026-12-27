using System;
using System.Collections.Generic;
using System.Threading;
using CodeBrix.WebGpu.Native;
using SkiaSharp;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// The meeting point of WebGPU and Skia on one WebGPU device: the one lock around every queue submit, the count of
/// submits, and the textures both sides use.
/// </summary>
/// <remarks>
/// <para>
/// There is one for every WebGPU device on Vulkan that the main library makes, for as long as the application, a Skia
/// context or a configured surface uses the device. It holds its own references to the WebGPU device and
/// queue and lets go of them only then. The Vulkan device therefore outlives every Skia object made on it, whatever order
/// the application disposes things in.
/// </para>
/// <para>
/// Lock order: <c>collectLock</c> or <c>throttleLock</c>, a device's submit lock, the state lock. None of the last two is ever
/// held while waiting for the GPU. The state lock is one for all devices, because a handle is found by its address, and the
/// address of an object that goes away on one device can come back on another.
/// </para>
/// <para>
/// The rules the code depends on are in MAINTAINER-README.txt, "One GPU for WebGPU and Skia".
/// </para>
/// </remarks>
internal sealed unsafe partial class SharedGpuDevice
{
    private const long Forever = -1;

    private static readonly object StateLock = new object();
    private static readonly Dictionary<IntPtr, SharedGpuDevice> Devices = new Dictionary<IntPtr, SharedGpuDevice>();
    private readonly object submitLock = new object();
    private readonly object collectLock = new object();
    private readonly object throttleLock = new object();
    private readonly VulkanApi vulkan;
    private readonly Timer idleTimer;

    // Guarded by the state lock unless noted.
    private readonly List<SharedTexture> sessions = new List<SharedTexture>();
    private readonly List<SharedTexture> handBacks = new List<SharedTexture>();
    private readonly List<IDisposable> deferredDisposals = new List<IDisposable>();
    private readonly List<SKGraphiteReleaseDelegate> afterSubmit = new List<SKGraphiteReleaseDelegate>();   // guarded by the submit lock
    private readonly List<ulong> lateFences = new List<ulong>();    // of waits that gave up: the GPU still uses them

    /// <summary>Safeguards the tests switch off, to show that they would notice when one is missing. Nothing else sets it.</summary>
    internal static SharedGpuFaults Faults { get; set; }

    private int acquiring;              // threads inside wgpuSurfaceGetCurrentTexture; guarded by the submit lock
    private int references;             // the application + contexts + configured surfaces; guarded by the state lock
    private int deviceReferences;       // the application's references to the WebGPU device; zero for a device it did not get from the main library
    private int unsubmitted;            // contexts with something inserted that they have not submitted yet; guarded by the state lock
    private long submits;               // of both sides; written under the submit lock
    private long webGpuSubmits;         // of the WebGPU side; written under the submit lock
    private ulong lastSubmissionIndex;  // the newest index the engine returned; written under the submit lock
    private long createdTextures;
    private long droppedBytes;          // of the textures dropped since throttleFence; guarded by the state lock
    private ulong throttleFence;        // stands for the submits up to the last time droppedBytes was reset; guarded by throttleLock
    private long handOvers;
    private long settles;
    private volatile bool lost;         // the driver said so
    private volatile bool webGpuGone;   // wgpuDeviceDestroy was called, or the engine gave the device up; Vulkan still works
    private volatile bool givenUp;      // the engine gave the device up by itself: nothing was moved to Skia's layout before
    private bool destroyRequested;      // wgpuDeviceDestroy still has to reach the engine; guarded by the state lock

    private SharedGpuDevice(Device device, VulkanApi vulkan)
    {
        this.vulkan = vulkan;
        Device = device;
        Queue = Engine.DeviceGetQueue(device);
        Engine.DeviceAddRef(device);
        idleTimer = new Timer(_ => Collect(), null, Timeout.Infinite, Timeout.Infinite);
    }

    /// <summary>The WebGPU device.</summary>
    internal Device Device { get; }

    /// <summary>The device's queue, through a handle of the library's own.</summary>
    internal Queue Queue { get; }

    /// <summary>The Vulkan side of the device.</summary>
    internal VulkanApi Vulkan => vulkan;

    /// <summary>True after a driver reported the device lost, or after <c>wgpuDeviceDestroy</c>.</summary>
    internal bool IsLost => lost || webGpuGone;

    /// <summary>How many bytes of dropped textures the GPU may still be busy with before a new texture waits for it.</summary>
    internal long MaxDroppedBytes { get; set; } = 256L * 1024 * 1024;

    /// <summary>True once the last user is gone and the WebGPU device has been let go.</summary>
    internal bool IsGone { get; private set; }

    private static bool Has(SharedGpuFaults fault) => (Faults & fault) != 0;

    private object SubmitLock => Has(SharedGpuFaults.NoSubmitLock) ? new object() : submitLock;

    // ---- The device and who uses it --------------------------------------------------------------------------------

    /// <summary>The shared side of a WebGPU device the library knows, without a reference.</summary>
    /// <param name="device">The WebGPU device.</param>
    /// <returns>The shared device, or null for a device that is not on Vulkan or that the main library did not make.</returns>
    internal static SharedGpuDevice Find(Device device)
    {
        lock (StateLock) return Devices.GetValueOrDefault(device.Handle);
    }

    /// <summary>Finds or makes the shared side of a WebGPU device and takes a reference, which <see cref="RemoveReference" /> gives back.</summary>
    /// <param name="device">The WebGPU device.</param>
    /// <returns>The shared device, or null when the device does not run on Vulkan.</returns>
    internal static SharedGpuDevice Attach(Device device)
    {
        lock (StateLock)
        {
            if (!Devices.TryGetValue(device.Handle, out SharedGpuDevice shared))
            {
                VulkanApi vulkan = VulkanApi.FromDevice(device);
                if (vulkan == null) return null;
                shared = new SharedGpuDevice(device, vulkan);
                Devices.Add(device.Handle, shared);
            }

            shared.references++;
            return shared;
        }
    }

    /// <summary>The application got a new device, with one reference to it. From here on its textures can be shared.</summary>
    /// <param name="device">The WebGPU device.</param>
    internal static void DeviceCreated(Device device)
    {
        SharedGpuDevice shared = Attach(device);
        if (shared == null) return;
        lock (StateLock) shared.deviceReferences++;
    }

    /// <summary><c>wgpuDeviceAddRef</c>.</summary>
    /// <param name="device">The device.</param>
    internal static void DeviceAddRef(Device device)
    {
        Engine.DeviceAddRef(device);
        lock (StateLock)
        {
            if (Devices.TryGetValue(device.Handle, out SharedGpuDevice shared) && shared.deviceReferences != 0) shared.deviceReferences++;
        }
    }

    /// <summary><c>wgpuDeviceRelease</c>. With the application's last reference the device goes away, unless Skia still needs it.</summary>
    /// <param name="device">The device.</param>
    internal static void DeviceRelease(Device device)
    {
        SharedGpuDevice shared;
        lock (StateLock)
        {
            if (Devices.TryGetValue(device.Handle, out shared) && (shared.deviceReferences == 0 || --shared.deviceReferences != 0)) shared = null;
        }

        Engine.DeviceRelease(device);
        if (shared == null) return;

        // As with the engine alone, the device's callbacks do not run after this call when nothing else uses the device:
        // a context that waits for the collector must not keep it a little longer.
        lock (shared.collectLock) shared.DrainDisposals();
        shared.RemoveReference();
    }

    internal void AddReference()
    {
        lock (StateLock) references++;
    }

    internal void RemoveReference()
    {
        lock (StateLock)
        {
            if (--references != 0) return;
            Devices.Remove(Device.Handle);
            ForgetQueues();
        }

        idleTimer.Dispose();
        lock (collectLock) DrainDisposals();
        if (throttleFence != 0) lateFences.Add(throttleFence);
        WaitForSubmittedWork();
        foreach (ulong fence in lateFences) vulkan.DestroyFence(fence);
        vulkan.DestroyCommands();

        Engine.QueueRelease(Queue);
        Engine.DeviceRelease(Device);
        IsGone = true;
    }

    /// <summary>A picture of the counters, for tests and diagnostics.</summary>
    /// <returns>The counters.</returns>
    internal SharedGpuStatistics GetStatistics()
    {
        lock (StateLock)
        {
            int live = 0;
            foreach (SharedTexture texture in ByTexture.Values)
            {
                if (texture.Device == this) live++;
            }

            return new SharedGpuStatistics(createdTextures, live, sessions.Count, deferredDisposals.Count, Volatile.Read(ref submits), handOvers, settles);
        }
    }

    // ---- Skia's side of a texture ----------------------------------------------------------------------------------

    /// <summary>Creates Skia's context under the submit lock, because Graphite submits its own static buffers while it is being created.</summary>
    /// <param name="description">The Vulkan objects.</param>
    /// <param name="options">The options.</param>
    /// <returns>The context, or null.</returns>
    internal SKGraphiteContext CreateSkiaContext(SKGraphiteVkBackendContext description, SKGraphiteContextOptions options)
    {
        lock (SubmitLock)
        {
            SKGraphiteContext context = SKGraphiteContext.CreateVulkan(description, options);
            submits++;
            return context;
        }
    }

    internal SkiaUse BeginSkiaUse(SharedTexture texture, GraphiteContext context, bool draw, SKGraphiteReleaseDelegate released)
    {
        lock (StateLock)
        {
            if (texture.Destroyed) throw new ObjectDisposedException(nameof(Texture), "The WebGPU texture has been destroyed.");
            if (texture.SkiaUses == 0)
            {
                // For Skia: the engine does not know of its work, and would free the image with the application's last handle.
                Engine.TextureAddRef(texture.Handle);
                ByTexture[texture.Handle.Handle] = texture;

                // Between sessions Skia has no belief about the layout, so the kind of the first use decides where
                // the two sides will meet from now on.
                SKGraphiteVkTextureInfo info = new SKGraphiteVkTextureInfo
                {
                    SampleCount = 1, Format = (int)texture.Image.Format, ImageUsageFlags = texture.Image.Usage, Flags = texture.Image.Flags, AspectMask = 1,
                };
                texture.HomeIsDraw = draw;
                texture.SessionTexture = SKGraphiteBackendTexture.CreateVulkan(
                    (int)texture.Width, (int)texture.Height, info, draw ? VulkanApi.LayoutColorAttachment : VulkanApi.LayoutShaderReadOnly, vulkan.QueueFamilyIndex, (IntPtr)texture.Image.Image);
                texture.SessionContext = context;
                texture.HandedOverAt = -1;
                texture.ForeignKindUses = 0;
                texture.LayoutDisturbed = false;
                sessions.Add(texture);
            }
            else if (!ReferenceEquals(texture.SessionContext, context))
            {
                throw new InvalidOperationException("Another GfxGpuContext still uses this WebGPU texture. One texture can be used by one context at a time: dispose the other context's surfaces and images of it, submit that context and wait for it first.");
            }

            texture.SkiaUses++;
            bool foreignKind = draw != texture.HomeIsDraw;
            if (foreignKind) texture.ForeignKindUses++;
            context.AddUser();
            return new SkiaUse(texture, texture.SessionTexture, foreignKind, released);
        }
    }

    internal void EndSkiaUse(SharedTexture texture, bool foreignKind)
    {
        GraphiteContext context;
        lock (StateLock)
        {
            context = texture.SessionContext;

            // Skia releases a wrapper only after the submit that used it, and that submit settled the layout.
            if (foreignKind) texture.ForeignKindUses--;
            if (--texture.SkiaUses == 0)
            {
                deferredDisposals.Add(new SessionEnd(this, texture.Handle, texture.SessionTexture, texture.Destroyed));
                texture.SessionTexture = null;
                texture.SessionContext = null;
                sessions.Remove(texture);
                ForgetIfUnused(texture);
                ScheduleCollect();
            }
        }

        context.RemoveUser();
    }

    /// <summary>
    /// Runs a release callback of the application: now, or, when Skia called back from inside a submit, right after that
    /// submit has given the lock back. The application's code must not run with it: it may take locks of its own.
    /// </summary>
    /// <param name="released">The callback.</param>
    internal void RunOutsideSubmit(SKGraphiteReleaseDelegate released)
    {
        if (Monitor.IsEntered(submitLock)) afterSubmit.Add(released);
        else released();
    }

    internal void MarkLayoutDisturbed(SharedTexture texture)
    {
        lock (StateLock) texture.LayoutDisturbed = true;
    }

    /// <summary>Keeps an object to be disposed on a later collection, away from callbacks and finalizers.</summary>
    /// <param name="item">The object.</param>
    internal void DisposeLater(IDisposable item)
    {
        lock (StateLock) deferredDisposals.Add(item);
        ScheduleCollect();
    }

    /// <summary>
    /// The textures whose last use by a context may have left another layout than the agreed one. They are settled once. Each
    /// one counts as used by Skia until the caller calls <see cref="EndSkiaUse" /> for it.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <returns>The textures, or null.</returns>
    internal List<SharedTexture> TexturesToSettle(GraphiteContext context)
    {
        if (Has(SharedGpuFaults.NoSettle)) return null;
        List<SharedTexture> result = null;
        lock (StateLock)
        {
            if (IsLost) return null;
            foreach (SharedTexture texture in sessions)
            {
                if (!ReferenceEquals(texture.SessionContext, context) || texture.Destroyed || (texture.ForeignKindUses == 0 && !texture.LayoutDisturbed)) continue;
                (result ??= new List<SharedTexture>()).Add(texture);
                texture.LayoutDisturbed = false;
                texture.SkiaUses++;
                context.AddUser();
                NeedHandBack(texture);
                settles++;
            }
        }

        return result;
    }

    // Skia is about to end its work on the texture with a layout change. The next WebGPU submit then starts by moving the
    // texture to a state other than the one the engine believes it is in, because only a change makes the engine wait.
    // The state lock must be held.
    private void NeedHandBack(SharedTexture texture)
    {
        texture.HandBackState = texture.HomeIsDraw ? CodebrixTextureState.ShaderResource
            : (texture.Image.Usage & VulkanApi.UsageColorAttachment) != 0 ? CodebrixTextureState.ColorTarget
            : (texture.Image.Usage & VulkanApi.UsageTransferDst) != 0 ? CodebrixTextureState.CopyDst : CodebrixTextureState.CopySrc;
        if (texture.HandBackNeeded) return;
        texture.HandBackNeeded = true;
        handBacks.Add(texture);
    }

    /// <summary>
    /// Submits a context's inserted recordings. Under the one lock, first WebGPU moves every texture Skia may touch into
    /// the layout Skia believes it is in, then Skia submits; no other submit can fall between the two.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="graphite">Skia's context.</param>
    /// <param name="info">How to submit. Not with <c>Sync</c>: the wait would hold the lock.</param>
    /// <returns>Skia's answer.</returns>
    internal bool SubmitSkia(GraphiteContext context, SKGraphiteContext graphite, SKGraphiteSubmitInfo info)
    {
        bool success;
        SKGraphiteReleaseDelegate[] releases = null;
        lock (SubmitLock)
        {
            if (!IsLost && !Has(SharedGpuFaults.NoHandOver)) HandOverToSkia(context);
            if (givenUp && !lost) DiscardForSkia(context);     // also when the hand-over itself found the loss
            lock (StateLock)
            {
                // Before the submit: a session can end inside it.
                foreach (SharedTexture texture in sessions)
                {
                    if (texture.HomeIsDraw && ReferenceEquals(texture.SessionContext, context)) NeedHandBack(texture);
                }
            }

            success = graphite.Submit(info);
            submits++;
            if (afterSubmit.Count != 0)
            {
                releases = afterSubmit.ToArray();
                afterSubmit.Clear();
            }

            lock (StateLock)
            {
                if (context.HasUnsubmittedWork) unsubmitted--;
                context.HasUnsubmittedWork = false;
            }
        }

        if (graphite.IsDeviceLost) lost = true;
        if (releases != null) foreach (SKGraphiteReleaseDelegate release in releases) release();
        DestroyEngineDevice();
        return success;
    }

    /// <summary>The engine reported the device lost.</summary>
    /// <param name="byItself">False when it was destroyed or released.</param>
    internal void MarkLost(bool byItself)
    {
        lock (StateLock)
        {
            if (byItself) givenUp = true;
            webGpuGone = true;
        }
    }

    /// <summary>
    /// Has to be asked before anything is inserted into a context, and noted that something was. On a lost device nothing may be
    /// inserted any more: a texture whose image Skia has not been given yet has none, and no texture can be moved for Skia.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <returns>False when the device is lost or destroyed.</returns>
    internal bool BeginInsert(GraphiteContext context)
    {
        lock (StateLock)
        {
            if (IsLost) return false;
            if (!context.HasUnsubmittedWork) unsubmitted++;
            context.HasUnsubmittedWork = true;
            return true;
        }
    }

    private bool HandOverNeeded(GraphiteContext context)
    {
        lock (StateLock) return sessions.Exists(texture => IsToHandOver(texture, context));
    }

    // When nothing on the WebGPU side ran since the last hand-over, the image is still where Skia left it. No context: any.
    private bool IsToHandOver(SharedTexture texture, GraphiteContext context) =>
        (context == null || ReferenceEquals(texture.SessionContext, context)) && texture.HandedOverAt != webGpuSubmits;

    // The WebGPU engine lets no submit through while a thread waits for the display inside wgpuSurfaceGetCurrentTexture. A submit
    // that went in would wait there with our lock in its hands and stop Skia as well, so it waits here, with the lock given back.
    // The submit lock must be held; other threads can have submitted when this returns.
    private void WaitForAcquire()
    {
        if (Has(SharedGpuFaults.NoSubmitLock) || Has(SharedGpuFaults.NoAcquireGate)) return;
        while (acquiring != 0) Monitor.Wait(submitLock);
    }

    // The submit lock must be held. No context: the textures of every context.
    private void HandOverToSkia(GraphiteContext context)
    {
        if (HandOverNeeded(context)) WaitForAcquire();     // it can let other submits in, so what to move is looked up afterwards
        List<SharedTexture> move;
        lock (StateLock)
        {
            move = sessions.FindAll(texture => IsToHandOver(texture, context));
            foreach (SharedTexture texture in move) Engine.TextureAddRef(texture.Handle);     // Skia can let go of one meanwhile
        }

        if (move.Count == 0) return;
        CommandEncoder encoder = Engine.DeviceCreateCommandEncoder(Device, null);
        foreach (SharedTexture texture in move)
        {
            if (!texture.IsInitialized) Initialize(encoder, texture);
            Engine.CodebrixCommandEncoderTransitionTexture(encoder, texture.Handle, texture.HomeIsDraw ? CodebrixTextureState.ColorTarget : CodebrixTextureState.ShaderResource);
        }

        CommandBuffer commands = Engine.CommandEncoderFinish(encoder, null);
        lastSubmissionIndex = Math.Max(lastSubmissionIndex, Engine.QueueSubmitForIndex(Queue, 1, &commands));
        submits++;
        webGpuSubmits++;
        Engine.CommandBufferRelease(commands);
        Engine.CommandEncoderRelease(encoder);

        // The engine puts no barrier before a use in the state the texture is in already, which is what a WebGPU pass leaves behind.
        // Skia's own barrier covers its drawing, but not the change of layout its render pass begins with.
        if (move.Exists(texture => texture.HomeIsDraw) && vulkan.SubmitColorWriteBarrier() == VulkanApi.ErrorDeviceLost) lost = true;
        lock (StateLock)
        {
            handOvers += move.Count;
            foreach (SharedTexture texture in move)
            {
                texture.IsInitialized = true;
                texture.HandedOverAt = webGpuSubmits;
            }
        }

        foreach (SharedTexture texture in move) Engine.TextureRelease(texture.Handle);
    }

    // What was inserted before the engine gave the device up is still submitted: Skia cannot take it back, and the images it was
    // given live on. But the engine moves no texture any more, and nobody knows in which layout it left them. So they go to the
    // layout Skia expects without their content, and read-backs that wait for this submit fail. The submit lock must be held.
    private void DiscardForSkia(GraphiteContext context)
    {
        ulong[] images;
        ulong[] sampled;
        lock (StateLock)
        {
            if (!context.HasUnsubmittedWork) return;
            List<SharedTexture> move = sessions.FindAll(texture => IsToHandOver(texture, context) && texture.Image.Image != NoImage);
            if (move.Count == 0) return;
            images = move.FindAll(texture => texture.HomeIsDraw).ConvertAll(texture => texture.Image.Image).ToArray();
            sampled = move.FindAll(texture => !texture.HomeIsDraw).ConvertAll(texture => texture.Image.Image).ToArray();
            foreach (SharedTexture texture in move) texture.HandedOverAt = webGpuSubmits;
        }

        context.ForgetReadBacks();
        if (vulkan.SubmitDiscard(images, sampled) == VulkanApi.ErrorDeviceLost) lost = true;
        submits++;
    }

    // A pass that loads what is there and draws nothing. The engine clears a texture before its first use when nothing it knows of
    // has written it, and it knows nothing of Skia: without this pass it would erase what Skia drew into a new texture.
    private static void Initialize(CommandEncoder encoder, SharedTexture texture)
    {
        TextureView view = Engine.TextureCreateView(texture.Handle, null);
        RenderPassColorAttachment attachment = new RenderPassColorAttachment { View = view, LoadOp = LoadOp.Load, StoreOp = StoreOp.Store, DepthSlice = Constants.DepthSliceUndefined };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        RenderPassEncoder pass = Engine.CommandEncoderBeginRenderPass(encoder, &descriptor);
        Engine.RenderPassEncoderEnd(pass);
        Engine.RenderPassEncoderRelease(pass);
        Engine.TextureViewRelease(view);
    }
}
