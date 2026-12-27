using System;
using System.Collections.Concurrent;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>Presenting what Skia drew, on a surface of the shared device. The window is never shown.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class SharedSurfaceTests
{
    [Fact]
    public void Skia_draws_frames_that_are_presented_while_another_thread_draws_with_Skia_too()
    {
        //Arrange
        using XlibWindow window = XlibWindow.OpenOrSkip();
        using SharedGpu gpu = new SharedGpu();
        Surface surface = window.CreateSurface(gpu.Device.Instance);
        surface.IsNull.Should().BeFalse();
        ConcurrentQueue<string> failures = new ConcurrentQueue<string>();
        bool stop = false;
        int worked = 0;
        Thread worker = new Thread(() =>
        {
            try
            {
                using GfxGpuContext context = gpu.CreateContext();
                using GfxGpuRecorder recorder = context.CreateRecorder();
                using GfxSurface own = GfxSurface.Create(recorder, new GfxImageInfo(100, 100));
                for (; !Volatile.Read(ref stop); worked++)
                {
                    own.Canvas.Clear(GfxColors.Red);
                    using GfxGpuRecording recording = recorder.Snap();
                    context.InsertRecording(recording);
                    context.Submit(new GfxGpuSubmitInfo { Sync = worked % 8 == 0 });
                }
            }
            catch (Exception exception)
            {
                failures.Enqueue(exception.ToString());
            }
        });
        worker.Start();
        int presented = 0;

        //Act - with another size in between, and the surface taken down and made again in the middle
        foreach ((uint width, uint height) in new[] { (256u, 128u), (200u, 180u), (256u, 128u) })
        {
            window.Resize(width, height);
            Configure(gpu, surface, width, height);
            Texture canvas = gpu.Texture(width, height, SharedGpu.AllUsages, TextureFormat.BGRA8Unorm);
            for (int frame = 0; frame < 30; frame++)
            {
                using (GfxSurface drawing = gpu.Surface(canvas, GfxColorType.Bgra8888))
                {
                    drawing.Canvas.Clear(GfxColors.White);
                    using GfxPaint paint = new GfxPaint { Color = GfxColors.Green };
                    drawing.Canvas.DrawRect(frame, 0, 40, 40, paint);
                    gpu.Insert();
                }

                gpu.Submit();
                SurfaceTexture current = default;
                Gpu.SurfaceGetCurrentTexture(surface, &current);
                if (current.Texture.IsNull) continue;
                CommandEncoder encoder = gpu.Encoder();
                TexelCopyTextureInfo from = new TexelCopyTextureInfo { Texture = canvas, Aspect = TextureAspect.All };
                TexelCopyTextureInfo to = new TexelCopyTextureInfo { Texture = current.Texture, Aspect = TextureAspect.All };
                Extent3D size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 };
                Gpu.CommandEncoderCopyTextureToTexture(encoder, &from, &to, &size);
                gpu.Finish(encoder);
                if (Gpu.SurfacePresent(surface) == Status.Success) presented++;
                Gpu.TextureRelease(current.Texture);
            }

            Gpu.TextureRelease(canvas);
            if (width != 200) continue;

            // The engine takes the swapchain down in the release, and waits for the whole device: no other thread may submit then.
            for (int again = 0; again < 20; again++)
            {
                Gpu.SurfaceUnconfigure(surface);
                Gpu.SurfaceRelease(surface);
                surface = window.CreateSurface(gpu.Device.Instance);
                Configure(gpu, surface, width, height);
            }
        }

        // The device is let go while the surface is still configured: it has to live until the swapchain is gone.
        Volatile.Write(ref stop, true);
        worker.Join();
        Gpu.SurfaceAddRef(surface);
        Gpu.SurfaceRelease(surface);
        gpu.ShouldBeDrained();
        gpu.Dispose();
        bool goneTooEarly = gpu.Shared.IsGone;
        Gpu.SurfaceRelease(surface);

        //Assert
        failures.Should().BeEmpty();
        presented.Should().Be(90);
        worked.Should().BeGreaterThan(0);
        goneTooEarly.Should().BeFalse();
        gpu.Shared.IsGone.Should().BeTrue();
    }

    [Fact]
    public void Skia_cannot_draw_into_a_texture_of_the_surface_itself()
    {
        //Arrange
        using XlibWindow window = XlibWindow.OpenOrSkip();
        using SharedGpu gpu = new SharedGpu();
        Surface surface = window.CreateSurface(gpu.Device.Instance);
        Configure(gpu, surface, 256, 128);
        SurfaceTexture current = default;
        Gpu.SurfaceGetCurrentTexture(surface, &current);

        //Act
        Texture texture = current.Texture;
        Action draw = () => gpu.Surface(texture, GfxColorType.Bgra8888);

        //Assert
        draw.Should().Throw<PlatformNotSupportedException>().Which.Message.Should().Contain("such as that of a WebGPU surface");
        Gpu.TextureRelease(texture);
        Gpu.SurfaceUnconfigure(surface);
        Gpu.SurfaceRelease(surface);
    }

    private static void Configure(SharedGpu gpu, Surface surface, uint width, uint height)
    {
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = gpu.Device.Device, Format = TextureFormat.BGRA8Unorm, Usage = TextureUsage.RenderAttachment | TextureUsage.CopyDst,
            Width = width, Height = height, PresentMode = PresentMode.Fifo, AlphaMode = CompositeAlphaMode.Auto,
        };
        Gpu.SurfaceConfigure(surface, &configuration);
    }
}
