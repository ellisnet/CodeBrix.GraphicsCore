using System;
using System.Collections.Generic;
using System.Threading;
using CodeBrix.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>The queue, waiting, and surfaces: everything that uses the Vulkan queue, or has to wait for it, on the WebGPU side.</summary>
internal sealed unsafe partial class SharedGpuDevice
{
    // Surfaces that have been configured, with their device, and references to surfaces. Taking a swapchain down waits for the device, which needs every queue free.
    private static readonly Dictionary<IntPtr, SharedGpuDevice> ConfiguredSurfaces = new Dictionary<IntPtr, SharedGpuDevice>();
    private static readonly Dictionary<IntPtr, int> SurfaceReferences = new Dictionary<IntPtr, int>();

    // The queue handles the application holds. A device has one queue, but the engine makes a new handle whenever it is asked for it.
    private static readonly Dictionary<IntPtr, QueueEntry> Queues = new Dictionary<IntPtr, QueueEntry>();

    /// <summary>The shared side of the device a queue belongs to, without a reference.</summary>
    /// <param name="queue">The queue.</param>
    /// <returns>The shared device, or null.</returns>
    internal static SharedGpuDevice Find(Queue queue)
    {
        lock (StateLock) return Queues.GetValueOrDefault(queue.Handle)?.Device;
    }

    /// <summary><c>wgpuDeviceGetQueue</c>.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The queue.</returns>
    internal static Queue DeviceGetQueue(Device device)
    {
        Queue queue = Engine.DeviceGetQueue(device);
        lock (StateLock)
        {
            if (!queue.IsNull && Devices.TryGetValue(device.Handle, out SharedGpuDevice shared)) Queues[queue.Handle] = new QueueEntry { Device = shared, Count = 1 };
        }

        return queue;
    }

    /// <summary>
    /// Notes a queue the application got from the engine itself, when it makes a Skia context with it. Its references are not seen here, so
    /// it is known until the device goes.
    /// </summary>
    /// <param name="queue">The queue.</param>
    internal void NoteQueue(Queue queue)
    {
        lock (StateLock)
        {
            if (!queue.IsNull) Queues.TryAdd(queue.Handle, new QueueEntry { Device = this });
        }
    }

    /// <summary><c>wgpuQueueAddRef</c>.</summary>
    /// <param name="queue">The queue.</param>
    internal static void QueueAddRef(Queue queue)
    {
        Engine.QueueAddRef(queue);
        lock (StateLock)
        {
            if (Queues.TryGetValue(queue.Handle, out QueueEntry entry) && entry.Count != 0) entry.Count++;
        }
    }

    /// <summary><c>wgpuQueueRelease</c>.</summary>
    /// <param name="queue">The queue.</param>
    internal static void QueueRelease(Queue queue)
    {
        lock (StateLock)
        {
            Engine.QueueRelease(queue);
            if (Queues.TryGetValue(queue.Handle, out QueueEntry entry) && entry.Count != 0 && --entry.Count == 0) Queues.Remove(queue.Handle);
        }
    }

    // The state lock must be held. A queue the application still holds can only be released after this.
    private void ForgetQueues()
    {
        foreach ((IntPtr handle, QueueEntry entry) in Queues)
        {
            if (entry.Device == this) Queues.Remove(handle);
        }
    }

    private sealed class QueueEntry
    {
        public SharedGpuDevice Device;
        public int Count;           // zero for a queue whose references are not seen here
    }

    /// <summary><c>wgpuQueueSubmitForIndex</c>, under the submit lock.</summary>
    /// <param name="count">How many command buffers.</param>
    /// <param name="commands">The command buffers.</param>
    /// <returns>The engine's submission index.</returns>
    internal ulong QueueSubmitForIndex(nuint count, CommandBuffer* commands)
    {
        ulong index;
        lock (SubmitLock)
        {
            WaitForAcquire();
            CommandBuffer prelude = RecordHandBacks(out CommandEncoder encoder);
            if (prelude.IsNull)
            {
                index = Engine.QueueSubmitForIndex(Queue, count, commands);
            }
            else
            {
                CommandBuffer[] all = new CommandBuffer[(int)count + 1];
                all[0] = prelude;
                for (int item = 0; item < (int)count; item++) all[item + 1] = commands[item];
                fixed (CommandBuffer* first = all) index = Engine.QueueSubmitForIndex(Queue, count + 1, first);
                Engine.CommandBufferRelease(prelude);
                Engine.CommandEncoderRelease(encoder);
            }

            submits++;
            webGpuSubmits++;
            lastSubmissionIndex = Math.Max(lastSubmissionIndex, index);
        }

        Collect();
        return index;
    }

    /// <summary>
    /// Runs code of the application that uses the Vulkan queue itself, while nothing else does: neither WebGPU nor Skia
    /// submits or presents until it returns. It must not wait for the GPU, and not call the library.
    /// </summary>
    /// <param name="action">The code.</param>
    /// <returns>False, without running it, when the device is lost.</returns>
    internal bool RunOnQueue(Action action)
    {
        lock (SubmitLock)
        {
            if (IsLost) return false;
            action();
            submits++;
            return true;
        }
    }

    // What has to run in front of the application's command buffers. The submit lock must be held.
    private CommandBuffer RecordHandBacks(out CommandEncoder encoder)
    {
        encoder = default;
        SharedTexture[] drawn;
        lock (StateLock)
        {
            if (IsLost || handBacks.Count == 0 || Has(SharedGpuFaults.NoHandBack)) return default;
            drawn = handBacks.ToArray();
            handBacks.Clear();
            foreach (SharedTexture texture in drawn)
            {
                texture.HandBackNeeded = false;
                Engine.TextureAddRef(texture.Handle);   // the application can release it meanwhile
            }
        }

        // The engine puts no barrier before a use in the state it believes the image is in, but Skia's work ended with a
        // layout transition the engine knows nothing of. Changing the state makes it wait for that.
        encoder = Engine.DeviceCreateCommandEncoder(Device, null);
        foreach (SharedTexture texture in drawn)
        {
            Engine.CodebrixCommandEncoderTransitionTexture(encoder, texture.Handle, texture.HandBackState);
            Engine.TextureRelease(texture.Handle);
        }

        return Engine.CommandEncoderFinish(encoder, null);
    }

    /// <summary><c>wgpuQueueWriteTexture</c>.</summary>
    /// <param name="queue">The queue.</param>
    /// <param name="destination">Where to write.</param>
    /// <param name="data">The data.</param>
    /// <param name="dataSize">Its size in bytes.</param>
    /// <param name="layout">How the data is laid out.</param>
    /// <param name="size">The size to write.</param>
    internal static void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* layout, Extent3D* size)
    {
        Engine.QueueWriteTexture(queue, destination, data, dataSize, layout, size);
        if (destination == null) return;

        // The engine keeps the data until the next WebGPU submit. When Skia is to use the texture before that, there has to be one: a hand-over.
        lock (StateLock)
        {
            if (ByTexture.TryGetValue(destination->Texture.Handle, out SharedTexture texture)) texture.HandedOverAt = -1;
        }
    }

    // ---- Waiting ---------------------------------------------------------------------------------------------------

    /// <summary><c>wgpuDevicePoll</c>. A wait is done on a Vulkan fence, so that other threads can go on submitting.</summary>
    /// <param name="wait">Whether to wait for everything submitted so far.</param>
    /// <param name="submissionIndex">A submission to wait for, or null. Waiting for everything includes it.</param>
    /// <returns>1 when no WebGPU work is left in flight.</returns>
    internal uint DevicePoll(uint wait, ulong* submissionIndex)
    {
        if (wait == 0 || IsLost || IsForeign(submissionIndex)) return Engine.DevicePoll(Device, wait, submissionIndex);
        long waitedFor = Volatile.Read(ref webGpuSubmits);
        WaitForSubmittedWork();
        uint empty = Engine.DevicePoll(Device, 0, null);

        // The engine sees its own semaphore, which the driver can signal a moment after our fence.
        for (int attempt = 0; empty == 0 && attempt < 100 && !IsLost && waitedFor == Volatile.Read(ref webGpuSubmits); attempt++)
        {
            Thread.Sleep(attempt < 10 ? 0 : 1);
            empty = Engine.DevicePoll(Device, 0, null);
        }

        return empty;
    }

    /// <summary><c>wgpuCodebrixDevicePoll</c>, with the same rule as <see cref="DevicePoll" />.</summary>
    /// <param name="wait">Whether to wait.</param>
    /// <param name="timeoutNs">The longest wait, or zero for no limit.</param>
    /// <param name="submissionIndex">A submission to wait for, or null.</param>
    /// <param name="result">Receives the outcome.</param>
    /// <returns>Success, or Error for a timeout and for everything that failed.</returns>
    internal Status CodebrixDevicePoll(uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result)
    {
        if (wait == 0 || IsLost || IsForeign(submissionIndex)) return Engine.CodebrixDevicePoll(Device, wait, timeoutNs, submissionIndex, result);
        bool finished = WaitForSubmittedWork(timeoutNs == 0 ? Forever : (long)Math.Min(timeoutNs, long.MaxValue));
        CodebrixPollResult outcome = CodebrixPollResult.Error;
        Engine.CodebrixDevicePoll(Device, 0, 0, null, &outcome);
        if (outcome == CodebrixPollResult.Poll) outcome = finished ? CodebrixPollResult.WaitSucceeded : CodebrixPollResult.Timeout;
        if (result != null) *result = outcome;
        return outcome is CodebrixPollResult.QueueEmpty or CodebrixPollResult.WaitSucceeded ? Status.Success : Status.Error;
    }

    // An index this device never returned: the engine says so without waiting.
    private bool IsForeign(ulong* submissionIndex) => submissionIndex != null && *submissionIndex > Volatile.Read(ref lastSubmissionIndex);

    /// <summary>
    /// <c>wgpuDeviceDestroy</c>. From here on nothing can be inserted into a Skia context. What was inserted before is still
    /// drawn: until it has been submitted, the call is remembered.
    /// </summary>
    internal void DeviceDestroy()
    {
        lock (SubmitLock)
        {
            WaitForAcquire();
            bool lostBefore;
            lock (StateLock)
            {
                lostBefore = IsLost;
                webGpuGone = true;
                destroyRequested = true;
            }

            if (!lostBefore) HandOverToSkia(null);
        }

        DestroyEngineDevice();
    }

    // The images Skia was given outlive a destroyed device, but the engine moves no texture any more. So it is destroyed when Skia
    // has submitted and drawn everything that was inserted before.
    private void DestroyEngineDevice()
    {
        lock (StateLock)
        {
            if (!destroyRequested || unsubmitted != 0) return;
            destroyRequested = false;
        }

        WaitForSubmittedWork();
        lock (SubmitLock) Engine.DeviceDestroy(Device);

        // The engine calls the device-lost callback in the first poll that finds the queue empty, and reports errors of the
        // dead device until then. The desktop's engine reports none. Another thread can have submitted something since the wait
        // above, so this waits too. Not under the lock: the callback is the application's.
        Engine.DevicePoll(Device, 1, null);
    }

    // ---- Surfaces --------------------------------------------------------------------------------------------------

    /// <summary>
    /// <c>wgpuSurfaceGetCurrentTexture</c>. This, not the present, is the call that waits for the display with vsync. The WebGPU
    /// engine lets no WebGPU submit through for as long as it waits; Skia submits that need no hand-over go on. To keep it from
    /// waiting at all, start a frame when the display says so (Choreographer), best with the Mailbox present mode.
    /// </summary>
    /// <param name="surface">The surface.</param>
    /// <param name="texture">Receives the texture and the status.</param>
    internal static void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* texture)
    {
        SharedGpuDevice device = FindConfigured(surface);
        if (device == null || Has(SharedGpuFaults.NoSubmitLock) || Has(SharedGpuFaults.NoAcquireGate))
        {
            Engine.SurfaceGetCurrentTexture(surface, texture);
            return;
        }

        lock (device.submitLock) device.acquiring++;
        try
        {
            Engine.SurfaceGetCurrentTexture(surface, texture);
        }
        finally
        {
            lock (device.submitLock)
            {
                device.acquiring--;
                Monitor.PulseAll(device.submitLock);
            }
        }
    }

    /// <summary><c>wgpuSurfacePresent</c>, under the submit lock, because it uses the queue.</summary>
    /// <param name="surface">The surface.</param>
    /// <returns>The engine's status.</returns>
    internal static Status SurfacePresent(Surface surface)
    {
        SharedGpuDevice device = FindConfigured(surface);
        if (device == null) return Engine.SurfacePresent(surface);
        lock (device.SubmitLock)
        {
            device.WaitForAcquire();   // of another surface
            return Engine.SurfacePresent(surface);
        }
    }

    /// <summary><c>wgpuSurfaceConfigure</c>. It can wait for the device, so the GPU's work is waited for first, without the lock.</summary>
    /// <param name="surface">The surface.</param>
    /// <param name="configuration">The configuration.</param>
    internal static void SurfaceConfigure(Surface surface, SurfaceConfiguration* configuration)
    {
        SharedGpuDevice before = FindConfigured(surface);
        SharedGpuDevice device = configuration == null ? null : Find(configuration->Device);
        if (device == null)
        {
            Engine.SurfaceConfigure(surface, configuration);
        }
        else
        {
            if (before != null && before != device) before.WaitForSubmittedWork();
            device.WhileIdle(() => Engine.SurfaceConfigure(surface, configuration));
        }

        SetConfigured(surface, device);
    }

    /// <summary>
    /// <c>wgpuSurfaceUnconfigure</c>, with the same rule as <see cref="SurfaceConfigure" />. The engine keeps the swapchain until the
    /// surface is released or configured again, so the surface stays with its device.
    /// </summary>
    /// <param name="surface">The surface.</param>
    internal static void SurfaceUnconfigure(Surface surface)
    {
        SharedGpuDevice device = FindConfigured(surface);
        if (device == null) Engine.SurfaceUnconfigure(surface);
        else device.WhileIdle(() => Engine.SurfaceUnconfigure(surface));
    }

    /// <summary><c>wgpuSurfaceAddRef</c>.</summary>
    /// <param name="surface">The surface.</param>
    internal static void SurfaceAddRef(Surface surface)
    {
        Engine.SurfaceAddRef(surface);
        lock (StateLock) SurfaceReferences[surface.Handle] = SurfaceReferences.GetValueOrDefault(surface.Handle) + 1;
    }

    /// <summary><c>wgpuSurfaceRelease</c>. The last release takes the swapchain down, with the same rule as <see cref="SurfaceConfigure" />.</summary>
    /// <param name="surface">The surface.</param>
    internal static void SurfaceRelease(Surface surface)
    {
        lock (StateLock)
        {
            if (SurfaceReferences.Remove(surface.Handle, out int more))
            {
                if (more != 1) SurfaceReferences[surface.Handle] = more - 1;
                Engine.SurfaceRelease(surface);
                return;
            }
        }

        // Forgotten before the release: the address can be given to another surface right after it.
        SharedGpuDevice device = FindConfigured(surface);
        device?.AddReference();
        SetConfigured(surface, null);
        if (device == null) Engine.SurfaceRelease(surface);
        else device.WhileIdle(() => Engine.SurfaceRelease(surface));
        device?.RemoveReference();
    }

    private static SharedGpuDevice FindConfigured(Surface surface)
    {
        lock (StateLock) return ConfiguredSurfaces.GetValueOrDefault(surface.Handle);
    }

    // A configured surface keeps the shared device: its swapchain has to be taken down under the lock, however late.
    private static void SetConfigured(Surface surface, SharedGpuDevice device)
    {
        SharedGpuDevice before;
        lock (StateLock)
        {
            if (ConfiguredSurfaces.Remove(surface.Handle, out before) && before == device)
            {
                ConfiguredSurfaces.Add(surface.Handle, device);
                return;
            }

            if (device != null)
            {
                device.references++;
                ConfiguredSurfaces.Add(surface.Handle, device);
            }
        }

        before?.RemoveReference();
    }

    private void WhileIdle(Action action)
    {
        WaitForSubmittedWork();
        lock (SubmitLock)
        {
            WaitForAcquire();
            action();
        }
    }
}
