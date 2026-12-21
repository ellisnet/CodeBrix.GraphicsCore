using System;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace GraphicsCoreDemo.Rendering;

/// <summary>
/// The final picture of every frame: one RGBA8 texture on the demo's single Dawn device that BOTH renderers draw into.
/// Graphics3D sees it as an <see cref="IWebGpuTextureTarget" /> (<see cref="GraphicsContext.BeginFrame(IWebGpuTextureTarget, GpuTexture)" />
/// records into the encoder this target hands out, and the frame's Submit ends the pass - this target then finishes the
/// encoder and submits it to the device's queue). Skia sees the same texture as a Graphite surface
/// (<see cref="SKGraphiteBackendTexture.CreateDawn" /> + <see cref="SKSurface.Create(SKGraphiteRecorder, SKGraphiteBackendTexture, SKColorType)" />):
/// <see cref="DrawWithSkia" /> records the drawing, snaps the recording, inserts it into the Graphite context and
/// submits it to the SAME queue. Work on one queue runs in submission order, so whatever is drawn later lies on top -
/// no copy, no read-back, no second texture.
/// </summary>
internal sealed unsafe class FinalTarget : IWebGpuTextureTarget, IDisposable
{
    private readonly GraphicsContext context;
    private readonly GpuTexture texture;
    private readonly SKGraphiteContext graphite;
    private readonly SKGraphiteRecorder recorder;
    private readonly SKGraphiteBackendTexture backendTexture;
    private CommandEncoder encoder;
    private bool disposed;

    /// <summary>Creates the texture and, when a Graphite context is given, the Skia surface over it.</summary>
    /// <param name="context">The graphics context (owns the device).</param>
    /// <param name="graphite">The Graphite context on the same device, or null (no Skia drawing).</param>
    /// <param name="recorder">The Graphite recorder, or null.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    public FinalTarget(GraphicsContext context, SKGraphiteContext graphite, SKGraphiteRecorder recorder, int width, int height)
    {
        this.context = context;
        this.graphite = graphite;
        this.recorder = recorder;
        texture = context.CreateRenderTexture(width, height, TextureFormat.RGBA8Unorm, "final target");
        if (graphite == null || recorder == null)
        {
            SkiaReason = "no Graphite context on the device";
            return;
        }

        backendTexture = SKGraphiteBackendTexture.CreateDawn(texture.Handle.Handle);
        if (backendTexture == null || !backendTexture.IsValid)
        {
            SkiaReason = "Graphite could not wrap the WebGPU texture (SKGraphiteBackendTexture.CreateDawn returned " + (backendTexture == null ? "null" : "an invalid texture") + ")";
            return;
        }

        SkiaSurface = SKSurface.Create(recorder, backendTexture, SKColorType.Rgba8888);
        if (SkiaSurface == null) SkiaReason = "SKSurface.Create(recorder, backendTexture, Rgba8888) returned null";
    }

    /// <summary>The Skia surface over the texture (Graphite on Dawn), or null - <see cref="SkiaReason" /> says why.</summary>
    public SKSurface SkiaSurface { get; }

    /// <summary>Why there is no <see cref="SkiaSurface" />, or null.</summary>
    public string SkiaReason { get; }

    /// <summary>The texture as Graphics3D knows it (the owner's handle; read back through it).</summary>
    public GpuTexture GpuTexture => texture;

    /// <inheritdoc />
    public Texture Texture => disposed ? Texture.Null : texture.Handle;

    /// <inheritdoc />
    public TextureView TextureView => disposed ? TextureView.Null : texture.View;

    /// <inheritdoc />
    public TextureFormat Format => texture.Format;

    /// <inheritdoc />
    public int Width => texture.Width;

    /// <inheritdoc />
    public int Height => texture.Height;

    /// <inheritdoc />
    public int SampleCount => 1;

    /// <inheritdoc />
    public TextureUsage Usage => texture.Usage;

    /// <inheritdoc />
    public bool IsInWebGpuPass => !encoder.IsNull;

    /// <inheritdoc />
    public CommandEncoder BeginWebGpuPass()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!encoder.IsNull) throw new InvalidOperationException("The final target's WebGPU pass is already open.");
        encoder = WebGpu.DeviceCreateCommandEncoder(context.Device, null);
        return encoder;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Finishes and submits the encoder without an error scope of its own: a validation error reaches the context's
    /// uncaptured-error queue (<see cref="GraphicsContext.TakeErrors" />), which the runners print.
    /// </remarks>
    public void EndWebGpuPass()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (encoder.IsNull) throw new InvalidOperationException("The final target has no WebGPU pass open.");
        CommandEncoder open = encoder;
        encoder = CommandEncoder.Null;
        CommandBuffer commands = WebGpu.CommandEncoderFinish(open, null);
        WebGpu.CommandEncoderRelease(open);
        if (commands.IsNull) return;
        WebGpu.QueueSubmit(context.Queue, 1, &commands);
        WebGpu.CommandBufferRelease(commands);
    }

    /// <summary>
    /// Draws with Skia onto the texture through Graphite: <paramref name="draw" /> records onto the surface's canvas,
    /// then the recording is snapped, inserted and submitted to the device's queue (behind everything submitted before).
    /// </summary>
    /// <param name="draw">The drawing.</param>
    /// <returns>False when there is no Skia surface or Graphite refused the recording.</returns>
    public bool DrawWithSkia(Action<SKCanvas> draw)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (SkiaSurface == null) return false;
        if (!encoder.IsNull) throw new InvalidOperationException("Skia cannot draw while a WebGPU pass is open on the final target.");
        SKCanvas canvas = SkiaSurface.Canvas;
        int save = canvas.Save();
        draw(canvas);
        canvas.RestoreToCount(save);
        using SKGraphiteRecording recording = recorder.Snap();
        if (recording == null) return false;
        if (graphite.InsertRecording(recording) != SKGraphiteInsertStatus.Success) return false;
        return graphite.Submit();
    }

    /// <summary>Releases the Skia surface, its backend texture and the texture.</summary>
    public void Dispose()
    {
        if (disposed) return;
        if (!encoder.IsNull)
        {
            WebGpu.CommandEncoderRelease(encoder);
            encoder = CommandEncoder.Null;
        }

        SkiaSurface?.Dispose();
        backendTexture?.Dispose();
        texture.Dispose();
        disposed = true;
    }
}
