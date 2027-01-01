using System;
using System.Collections.Generic;
using System.Threading;
using CodeBrix.WebGpu.Native;
using SkiaSharp;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>A Graphite recorder: the object behind the handle of a <see cref="Skia.GfxGpuRecorder" />.</summary>
/// <remarks>
/// SkiaSharp cannot empty the cache of GPU memory that Skia's recorder has, so <see cref="FreeGpuResources" /> puts a new
/// recorder in its place. Ask for <see cref="Skia" /> each time, and never keep it.
/// </remarks>
internal sealed class GraphiteRecorder : IDisposable
{
    private readonly Func<SKGraphiteRecorder> create;

    // Work recorded with the recorders before this one, in order. It goes with the next recording.
    private List<SKGraphiteRecording> earlier;
    private int surfaces;
    private bool isUsed;

    // Shared textures with an operation in what is being recorded that leaves them in another layout than drawing does.
    private List<SharedTexture> disturbed;

    private GraphiteRecorder(GraphiteContext context, SKGraphiteRecorder skia, Func<SKGraphiteRecorder> create)
    {
        Context = context;
        Skia = skia;
        this.create = create;
        context.AddUser();
    }

    /// <summary>The context.</summary>
    internal GraphiteContext Context { get; }

    /// <summary>Skia's recorder, which can be another one the next time.</summary>
    internal SKGraphiteRecorder Skia { get; private set; }

    /// <summary>Makes a recorder.</summary>
    /// <param name="context">Its context.</param>
    /// <param name="create">Makes Skia's recorder, or returns null.</param>
    /// <returns>The recorder, or null when Skia made none.</returns>
    internal static GraphiteRecorder Create(GraphiteContext context, Func<SKGraphiteRecorder> create)
    {
        SKGraphiteRecorder skia = create();
        return skia == null ? null : new GraphiteRecorder(context, skia, create);
    }

    /// <summary>Something was made with Skia's recorder.</summary>
    /// <param name="isSurface">It is a surface, which cannot be drawn on without that recorder.</param>
    internal void Made(bool isSurface)
    {
        isUsed = true;
        if (isSurface) Interlocked.Increment(ref surfaces);
    }

    /// <summary>A surface of this recorder is gone.</summary>
    internal void SurfaceEnded() => Interlocked.Decrement(ref surfaces);

    /// <summary>
    /// Gives back the GPU memory of Skia's recorder, by ending it and going on with a new one. Does nothing while a surface is
    /// alive, or when nothing was made since the last time.
    /// </summary>
    internal void FreeGpuResources()
    {
        if (!isUsed || Volatile.Read(ref surfaces) != 0) return;
        SKGraphiteRecorder next = create();
        if (next == null) return;

        // Surfaces that are gone can have left work behind, and images that are still to be uploaded.
        SKGraphiteRecording rest = Skia.Snap();
        if (rest != null) (earlier ??= new List<SKGraphiteRecording>()).Add(rest);
        SKGraphiteRecorder last = Skia;
        Skia = next;
        isUsed = false;
        last.Dispose();
    }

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
        if (recording == null && earlier == null) return null;
        GraphiteRecording snapped = new GraphiteRecording(Context, recording, earlier, disturbed);
        earlier = null;
        disturbed = null;
        return snapped;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (earlier != null) foreach (SKGraphiteRecording recording in earlier) recording.Dispose();
        earlier = null;
        Skia.Dispose();
        Context.RemoveUser();
    }
}

/// <summary>A Graphite recording: the object behind the handle of a <see cref="Skia.GfxGpuRecording" />.</summary>
/// <param name="context">The context of its recorder.</param>
/// <param name="skia">Skia's recording, or null when there are only earlier ones.</param>
/// <param name="earlier">What was recorded before it with other recorders of Skia (<see cref="GraphiteRecorder.FreeGpuResources" />); null for none.</param>
/// <param name="disturbed">See <see cref="GraphiteRecorder.Disturb" />; null for none.</param>
internal sealed class GraphiteRecording(GraphiteContext context, SKGraphiteRecording skia, List<SKGraphiteRecording> earlier, List<SharedTexture> disturbed) : IDisposable
{
    private readonly IDisposable hold = context.KeepAlive();

    /// <summary>Inserts the recording into a context of Skia.</summary>
    /// <param name="target">Skia's context.</param>
    /// <param name="info">How to insert it. The recording is filled in here.</param>
    /// <returns>Skia's answer.</returns>
    internal SKGraphiteInsertStatus InsertInto(SKGraphiteContext target, SKGraphiteInsertRecordingInfo info)
    {
        SKGraphiteInsertStatus status = SKGraphiteInsertStatus.Success;
        for (int i = 0; i < earlier?.Count && status == SKGraphiteInsertStatus.Success; i++) status = target.InsertRecording(earlier[i]);
        if (status == SKGraphiteInsertStatus.Success && skia != null)
        {
            info.Recording = skia.Handle;
            status = target.InsertRecording(info);
        }

        if (status == SKGraphiteInsertStatus.Success && disturbed != null) foreach (SharedTexture texture in disturbed) texture.MarkLayoutDisturbed();
        GC.KeepAlive(this);
        return status;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (earlier != null) foreach (SKGraphiteRecording recording in earlier) recording.Dispose();
        skia?.Dispose();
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
    private readonly bool isSurface;

    /// <summary>Holds the context for a new surface or image.</summary>
    /// <param name="recorder">The recorder it was made with.</param>
    /// <param name="texture">The shared texture it wraps, or null.</param>
    /// <param name="isSurface">It is a surface.</param>
    internal GraphiteBelonging(GraphiteRecorder recorder, SharedTexture texture, bool isSurface = false)
    {
        hold = recorder.Context.KeepAlive();
        recorder.Made(isSurface);
        this.isSurface = isSurface;
        Recorder = recorder;
        Texture = texture;
        GraphiteHold.IsNeeded = true;
    }

    /// <summary>The recorder it was made with.</summary>
    internal GraphiteRecorder Recorder { get; }

    /// <summary>The shared texture it wraps, or null.</summary>
    internal SharedTexture Texture { get; }

    /// <inheritdoc />
    public virtual void Dispose()
    {
        if (isSurface) Recorder.SurfaceEnded();
        hold.Dispose();
    }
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
