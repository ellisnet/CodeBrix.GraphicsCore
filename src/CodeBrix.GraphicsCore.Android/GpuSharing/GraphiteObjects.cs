using System;
using System.Collections.Generic;
using CodeBrix.WebGpu.Native;
using SkiaSharp;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>A Graphite recorder: the object behind the handle of a <see cref="Skia.GfxGpuRecorder" />.</summary>
/// <param name="context">Its context.</param>
/// <param name="skia">Skia's recorder.</param>
internal sealed class GraphiteRecorder(GraphiteContext context, SKGraphiteRecorder skia) : IDisposable
{
    // Shared textures with an operation in what is being recorded that leaves them in another layout than drawing does.
    private List<SharedTexture> disturbed;

    /// <summary>The context.</summary>
    internal GraphiteContext Context { get; } = context;

    /// <summary>Skia's recorder.</summary>
    internal SKGraphiteRecorder Skia { get; } = skia;

    /// <summary>
    /// Notes a snapshot, a copy, or anything else that is not drawing on a canvas. It counts from the moment the recording
    /// with it is inserted.
    /// </summary>
    /// <param name="texture">The texture, or null when it is not a shared one.</param>
    internal void Disturb(SharedTexture texture)
    {
        if (texture == null || disturbed?.Contains(texture) == true) return;
        (disturbed ??= new List<SharedTexture>()).Add(texture);
    }

    /// <summary>Takes what was recorded so far.</summary>
    /// <returns>The recording, or null.</returns>
    internal GraphiteRecording Snap()
    {
        SKGraphiteRecording recording = Skia.Snap();
        if (recording == null) return null;
        GraphiteRecording snapped = new GraphiteRecording(Context, recording, disturbed);
        disturbed = null;
        return snapped;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Skia.Dispose();
        Context.RemoveUser();
    }
}

/// <summary>A Graphite recording: the object behind the handle of a <see cref="Skia.GfxGpuRecording" />.</summary>
/// <param name="context">The context of its recorder.</param>
/// <param name="skia">Skia's recording.</param>
/// <param name="disturbed">See <see cref="GraphiteRecorder.Disturb" />; null for none.</param>
internal sealed class GraphiteRecording(GraphiteContext context, SKGraphiteRecording skia, List<SharedTexture> disturbed) : IDisposable
{
    private readonly IDisposable hold = context.KeepAlive();

    /// <summary>Skia's recording.</summary>
    internal SKGraphiteRecording Skia { get; } = skia;

    /// <summary>The recording was inserted into the context.</summary>
    internal void Inserted()
    {
        if (disturbed != null) foreach (SharedTexture texture in disturbed) texture.MarkLayoutDisturbed();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Skia.Dispose();
        hold.Dispose();
    }
}

/// <summary>A texture for Graphite to wrap: the object behind the handle of a <see cref="Skia.GfxGpuBackendTexture" />. A WebGPU texture, or a Vulkan image.</summary>
internal sealed class GraphiteBackendTexture : IDisposable
{
    /// <summary>For a WebGPU texture. Holds a reference to it, so that the address stays that of this texture.</summary>
    /// <param name="texture">The texture.</param>
    internal GraphiteBackendTexture(Texture texture)
    {
        SharedGpuDevice.TextureAddRef(texture);
        WebGpu = texture;
    }

    /// <summary>For a Vulkan image, whose memory, layout and lifetime are the application's business.</summary>
    /// <param name="skia">Skia's description of the image.</param>
    internal GraphiteBackendTexture(SKGraphiteBackendTexture skia) => Skia = skia;

    /// <summary>The WebGPU texture, or null for a Vulkan image.</summary>
    internal Texture WebGpu { get; }

    /// <summary>Skia's description of the Vulkan image, or null for a WebGPU texture.</summary>
    internal SKGraphiteBackendTexture Skia { get; }

    /// <summary>The width and height in pixels.</summary>
    internal SKSizeI Dimensions => Skia?.Dimensions ?? new SKSizeI((int)Engine.TextureGetWidth(WebGpu), (int)Engine.TextureGetHeight(WebGpu));

    /// <inheritdoc />
    public void Dispose()
    {
        if (Skia != null) Skia.Dispose();
        else SharedGpuDevice.TextureRelease(WebGpu);
    }
}

/// <summary>What belongs to a surface or an image of a Graphite context, and ends right after it.</summary>
internal class GraphiteBelonging : IDisposable
{
    private readonly IDisposable hold;

    /// <summary>Holds the context for a new surface or image.</summary>
    /// <param name="recorder">The recorder it was made with.</param>
    /// <param name="texture">The shared texture it wraps, or null.</param>
    internal GraphiteBelonging(GraphiteRecorder recorder, SharedTexture texture)
    {
        hold = recorder.Context.KeepAlive();
        Recorder = recorder;
        Texture = texture;
        GraphiteHold.IsNeeded = true;
    }

    /// <summary>The recorder it was made with.</summary>
    internal GraphiteRecorder Recorder { get; }

    /// <summary>The shared texture it wraps, or null.</summary>
    internal SharedTexture Texture { get; }

    /// <inheritdoc />
    public virtual void Dispose() => hold.Dispose();
}

/// <summary>What belongs to an image that was uploaded to the GPU.</summary>
/// <remarks>
/// The image provider of a recorder gives images to Skia, one reference each time, and SkiaSharp ends the object it is
/// given. The main library's cache gives the same image many times. SkiaSharp's own cache keeps the native image and
/// makes a new object for it whenever it is asked, given an image with the id of the one that was uploaded; so every
/// upload goes through a cache of its own.
/// </remarks>
/// <param name="recorder">The recorder it was uploaded with.</param>
/// <param name="cache">The cache, which holds this image only.</param>
/// <param name="source">The image it was made of.</param>
/// <param name="mipmapped">Whether it was made with mip levels.</param>
internal sealed class GraphiteUpload(GraphiteRecorder recorder, SKGraphiteImageCache cache, SKImage source, bool mipmapped) : GraphiteBelonging(recorder, null)
{
    private readonly uint sourceId = source.UniqueId;
    private readonly WeakReference<SKImage> source = new WeakReference<SKImage>(source);

    /// <summary>An object for the image, with a reference of its own.</summary>
    /// <param name="original">The image it was made of, as far as the caller knows, or null.</param>
    /// <returns>The object, or null when no image with the id of the original is left.</returns>
    internal SKImage Object(SKImage original)
    {
        if (original == null || original.UniqueId != sourceId)
        {
            if (!source.TryGetTarget(out original) || original.Handle == IntPtr.Zero) return null;
        }

        return cache.FindOrCreate(Recorder.Skia, original, mipmapped);
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        cache.Dispose();
        base.Dispose();
    }
}
