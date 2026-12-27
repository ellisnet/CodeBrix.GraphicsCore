using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Draws a picture with Graphite into a texture of a WebGPU device, and reads it back with WebGPU.</summary>
internal static unsafe class GpuPicture
{
    // One sample on both sides. By default Skia antialiases paths with four samples, except where it knows a driver to be
    // bad at that, and it knows other drivers through Vulkan than through Dawn: Intel's through Vulkan only.
    private static readonly GfxGpuContextOptions Options = new GfxGpuContextOptions { InternalMultisampleCount = 1, GpuBudgetInBytes = -1 };

    /// <summary>Draws on a white texture and returns its pixels, in the order of a bitmap.</summary>
    /// <param name="draw">Draws.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The pixels.</returns>
    public static byte[] Draw(Action<GfxCanvas> draw, int width, int height)
    {
        using WebGpuDevice gpu = WebGpuDevice.Create(new WebGpuDeviceOptions { UncapturedError = (type, message) => Console.Error.WriteLine(type + ": " + message) });
        using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext { Instance = gpu.Instance.Handle, Device = gpu.Device.Handle, Queue = gpu.Queue.Handle };
        using GfxGpuContext context = GfxGpuContext.CreateWebGpu(backend, Options);
        using GfxGpuImageCache cache = new GfxGpuImageCache();
        using GfxGpuRecorder recorder = context.CreateRecorder(-1, cache.FindOrCreate);
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Dimension = TextureDimension.Dimension2D, Format = TextureFormat.BGRA8Unorm, MipLevelCount = 1, SampleCount = 1,
            Usage = TextureUsage.RenderAttachment | TextureUsage.TextureBinding | TextureUsage.CopySrc | TextureUsage.CopyDst,
            Size = new Extent3D { Width = (uint)width, Height = (uint)height, DepthOrArrayLayers = 1 },
        };
        Texture texture = Gpu.DeviceCreateTexture(gpu.Device, &descriptor);
        using (GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle))
        using (GfxSurface surface = GfxSurface.Create(recorder, wrapped, GfxColorType.Bgra8888))
        {
            surface.Canvas.Clear(GfxColors.White);
            draw(surface.Canvas);
            using GfxGpuRecording recording = recorder.Snap();
            context.InsertRecording(recording);
            context.Submit();
        }

        byte[] pixels = Read(gpu, texture, (uint)width, (uint)height);
        Gpu.TextureRelease(texture);
        return pixels;
    }

    private static byte[] Read(WebGpuDevice gpu, Texture texture, uint width, uint height)
    {
        uint stride = ((width * 4) + 255) & ~255u;
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.CopySrc | BufferUsage.CopyDst, Size = stride * height };
        Buffer buffer = Gpu.DeviceCreateBuffer(gpu.Device, &descriptor);
        CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(gpu.Device, null);
        TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All };
        TexelCopyBufferInfo destination = new TexelCopyBufferInfo { Buffer = buffer, Layout = new TexelCopyBufferLayout { BytesPerRow = stride, RowsPerImage = height } };
        Extent3D size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 };
        Gpu.CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &size);
        byte[] rows = WebGpuScenes.SubmitAndRead(gpu, encoder, buffer, stride * height);
        Gpu.BufferRelease(buffer);
        byte[] pixels = new byte[width * height * 4];
        for (int row = 0; row < height; row++) rows.AsSpan(row * (int)stride, (int)width * 4).CopyTo(pixels.AsSpan(row * (int)width * 4));
        return pixels;
    }
}
