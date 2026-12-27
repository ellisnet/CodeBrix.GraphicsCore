using System;
using System.Collections.Generic;
using System.Threading;
using SkiaSharp;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// A Skia Graphite context: on the Vulkan device of a WebGPU device, shared with WebGPU (<see cref="Device" />), or on a Vulkan
/// device of the application. Like the context it wraps, it is used from one thread at a time.
/// </summary>
/// <remarks>
/// Recorders, recordings, surfaces and images still call Vulkan when they are deleted, and Skia crashes when that happens
/// after its context is gone. So the context is only marked when it is disposed, and deleted when its last user is gone.
/// Skia tells when it has finished with a wrapped texture; for everything else the owner holds a token (<see cref="KeepAlive" />).
/// </remarks>
internal sealed class GraphiteContext : IDisposable
{
    private readonly SKGraphiteContext context;
    private SKGraphiteRecorder settleRecorder;
    private SKShader transparent;
    private int users = 1;   // the owner, the recorders and recordings, the wrappers, the tokens
    private int disposed;
    private int submits;
    private int forgotten = -1;     // read-backs asked for at this count of submits have no pixels

    private GraphiteContext(SharedGpuDevice device, SKGraphiteContext context)
    {
        Device = device;
        this.context = context;
        device?.AddReference();
    }

    /// <summary>The shared device, or null for a context on a Vulkan device of the application.</summary>
    internal SharedGpuDevice Device { get; }

    /// <summary>Skia's context, for the members that neither submit nor insert nor dispose.</summary>
    internal SKGraphiteContext Skia => context;

    /// <summary>Something was inserted that is not submitted yet. For the shared device, under its state lock.</summary>
    internal bool HasUnsubmittedWork { get; set; }

    /// <summary>True when Skia or the WebGPU side saw the device lost, or the application destroyed it.</summary>
    internal bool IsDeviceLost => Device?.IsLost == true || context.IsDeviceLost;

    /// <summary>Makes a context on a WebGPU device.</summary>
    /// <param name="device">The shared device.</param>
    /// <param name="options">The options.</param>
    /// <param name="problem">Receives why there is no context, or null.</param>
    /// <returns>The context, or null.</returns>
    internal static GraphiteContext Create(SharedGpuDevice device, SKGraphiteContextOptions options, out string problem)
    {
        problem = null;
        VulkanApi vulkan = device.Vulkan;
        if (device.IsLost) problem = "the WebGPU device is lost or destroyed";
        else if (!SKGraphiteContext.IsBackendAvailable(SKGraphiteBackend.Vulkan)) problem = "this SkiaSharp has no Graphite renderer for Vulkan";
        else if (vulkan.SkiaApiVersion < VulkanApi.ApiVersion11) problem = "the device's Vulkan instance is older than 1.1";    // Skia would end the process
        if (problem != null) return null;

        using SKGraphiteVkBackendContext description = new SKGraphiteVkBackendContext
        {
            VkInstance = vulkan.Instance,
            VkPhysicalDevice = vulkan.PhysicalDevice,
            VkDevice = vulkan.Device,
            VkQueue = vulkan.Queue,
            GraphicsQueueIndex = vulkan.QueueFamilyIndex,
            MaxApiVersion = vulkan.SkiaApiVersion,
            GetProcedureAddress = vulkan.Resolve,
        };
        SKGraphiteContext context = device.CreateSkiaContext(description, options);
        if (context != null) return new GraphiteContext(device, context);
        problem = "Skia cannot use the device";
        return null;
    }

    /// <summary>Makes a context on a Vulkan device of the application, which nothing here shares or locks.</summary>
    /// <param name="description">The Vulkan objects.</param>
    /// <param name="options">The options.</param>
    /// <returns>The context, or null.</returns>
    internal static GraphiteContext Create(SKGraphiteVkBackendContext description, SKGraphiteContextOptions options)
    {
        SKGraphiteContext context = SKGraphiteContext.CreateVulkan(description, options);
        return context == null ? null : new GraphiteContext(null, context);
    }

    /// <summary>
    /// Keeps Skia's context until the returned token is disposed. Take one for every Skia object with GPU memory of its own
    /// (a surface made on a recorder, a snapshot, a texture image, a recording) and dispose it after the object. Wrappers of
    /// shared textures and recorders already count.
    /// </summary>
    /// <returns>The token.</returns>
    internal IDisposable KeepAlive()
    {
        AddUser();
        return new Hold(this);
    }

    /// <summary>
    /// Has to be asked before anything is inserted into Skia's context: a recording, or the copy of a read-back.
    /// </summary>
    /// <returns>False when nothing can be inserted any more, because the shared device is lost or destroyed.</returns>
    internal bool BeginInsert() => Device == null || Device.BeginInsert(this);

    /// <summary>Asks for a surface's pixels. What Skia copies them with waits for the next submit, like a recording.</summary>
    /// <param name="surface">The surface.</param>
    /// <param name="info">What the pixels are to be.</param>
    /// <param name="part">The part of the surface.</param>
    /// <param name="gamma">How to scale.</param>
    /// <param name="mode">How well to scale.</param>
    /// <param name="read">Receives the pixels, or null. It is called once.</param>
    /// <returns>False when nothing was inserted, because the shared device is lost or destroyed.</returns>
    internal bool RequestReadPixels(SKSurface surface, SKImageInfo info, SKRectI part, SKImageRescaleGamma gamma, SKImageRescaleMode mode, Action<SKImageReadPixelsResult> read)
    {
        if (!BeginInsert())
        {
            read(null);
            return false;
        }

        int before = submits;
        context.RequestReadPixels(surface, info, part, gamma, mode, result => read(before == forgotten ? null : result));
        return true;
    }

    /// <summary>The submit that follows draws with textures that have lost their content: read-backs that wait for it get no pixels.</summary>
    internal void ForgetReadBacks() => forgotten = submits;

    /// <summary>
    /// Submits what was inserted. Shared textures are first moved to the layout Skia expects, and Skia leaves them in the
    /// layout WebGPU expects.
    /// </summary>
    /// <param name="info">How to submit. The wait of <see cref="SKGraphiteSubmitInfo.Sync" /> holds no lock.</param>
    /// <returns>Skia's answer.</returns>
    internal bool Submit(SKGraphiteSubmitInfo info)
    {
        if (Device == null) return context.Submit(info);
        Settle();
        bool sync = info.Sync;
        info.Sync = false;
        bool success = Device.SubmitSkia(this, context, info);
        submits++;
        if (sync)
        {
            Device.WaitForSubmittedWork();
            context.CheckAsyncWorkCompletion();
        }

        Device.Collect();
        return success;
    }

    /// <summary>Lets Skia run the callbacks of finished work and release what it no longer uses.</summary>
    internal void CheckAsyncWorkCompletion()
    {
        context.CheckAsyncWorkCompletion();
        Device?.Collect();
    }

    /// <summary>Submits and waits, so that every shared texture is where WebGPU expects it, and gives back the owner's use.</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0) return;
        Submit(new SKGraphiteSubmitInfo { Sync = true });
        settleRecorder?.Dispose();
        settleRecorder = null;
        transparent?.Dispose();
        transparent = null;
        context.CheckAsyncWorkCompletion();
        RemoveUser();
        Device?.Collect();
    }

    internal void AddUser() => Interlocked.Increment(ref users);

    internal void RemoveUser()
    {
        if (Interlocked.Decrement(ref users) != 0) return;

        // On a shared device this can run inside a Skia callback of the very context: the collector deletes it instead.
        if (Device == null) context.Dispose();
        else Device.DisposeLater(new Deleter(this));
    }

    // Ends every texture whose last Skia use was not its usual one with a use that has no effect on the pixels but puts
    // it back into the agreed layout: a transparent pixel drawn into it, or one pixel of it drawn elsewhere.
    private void Settle()
    {
        List<SharedTexture> textures = Device.TexturesToSettle(this);
        if (textures == null) return;
        if (BeginInsert()) DrawIntoAgreedLayout(textures);
        foreach (SharedTexture texture in textures) Device.EndSkiaUse(texture, false);
    }

    private void DrawIntoAgreedLayout(List<SharedTexture> textures)
    {
        settleRecorder ??= context.CreateRecorder();
        transparent ??= SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(1, 1), new[] { new SKColor(255, 0, 0, 0), new SKColor(0, 0, 255, 0) }, SKShaderTileMode.Clamp);
        List<IDisposable> made = new List<IDisposable>();
        using SKPaint paint = new SKPaint { Shader = transparent };
        SKSurface scratch = null;
        foreach (SharedTexture texture in textures)
        {
            SKColorType colorType = ColorTypeOf(texture.Image.Format);
            if (texture.HomeIsDraw)
            {
                SKSurface surface = texture.WrapSurface(this, settleRecorder, colorType);
                if (surface == null) continue;
                made.Add(surface);
                surface.Canvas.DrawRect(0, 0, 1, 1, paint);
            }
            else
            {
                if (scratch == null) made.Add(scratch = SKSurface.Create(settleRecorder, new SKImageInfo(1, 1, SKColorType.Rgba8888, SKAlphaType.Premul)));
                SKImage image = texture.WrapImage(this, settleRecorder, colorType, SKAlphaType.Premul);
                if (image == null) continue;
                made.Add(image);
                scratch.Canvas.DrawImage(image, 0, 0, SKSamplingOptions.Default);
            }
        }

        using (SKGraphiteRecording recording = settleRecorder.Snap()) if (recording != null) context.InsertRecording(recording);
        foreach (IDisposable item in made) item.Dispose();
    }

    private static SKColorType ColorTypeOf(uint vulkanFormat) => vulkanFormat switch
    {
        9 => SKColorType.Alpha8,
        16 => SKColorType.Rg88,
        43 => SKColorType.Srgba8888,
        44 or 50 => SKColorType.Bgra8888,
        64 => SKColorType.Rgba1010102,
        97 => SKColorType.RgbaF16,
        _ => SKColorType.Rgba8888,
    };

    private sealed class Hold(GraphiteContext owner) : IDisposable
    {
        private GraphiteContext owner = owner;

        public void Dispose() => Interlocked.Exchange(ref owner, null)?.RemoveUser();
    }

    private sealed class Deleter(GraphiteContext owner) : IDisposable
    {
        public void Dispose()
        {
            owner.context.Dispose();
            owner.Device.RemoveReference();
        }
    }
}
