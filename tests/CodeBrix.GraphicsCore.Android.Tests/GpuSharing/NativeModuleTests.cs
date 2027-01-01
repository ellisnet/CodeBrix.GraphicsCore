using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>A native module that draws through the function table on a device that Skia draws on as well.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class NativeModuleTests
{
    [Fact]
    public void a_module_and_Skia_draw_into_the_same_texture_in_turn()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        NativeModule module = new NativeModule(CodebrixDeviceHandoff.From(gpu.Device));
        Texture texture = module.Texture(64, 64);
        int known = gpu.Statistics.LiveTextures;

        //Act
        module.Clear(texture, 1, 0, 0);
        using (GfxSurface surface = gpu.Surface(texture))
        using (GfxPaint blue = new GfxPaint { Color = GfxColors.Blue })
        {
            surface.Canvas.DrawRect(0, 0, 32, 64, blue);
            gpu.Insert();
            gpu.Submit();
        }

        module.Write(texture, 5, 5, Pixel(1, 2, 3));
        uint[] pixels = module.Read(texture, 64, 64);
        uint[] imported = null;
        using (GfxImage image = gpu.Image(texture))
        using (GfxSurface screen = gpu.Screen(64, 64))
        {
            module.Clear(texture, 0, 1, 0, withIndex: true);
            screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
            gpu.Insert();
            imported = gpu.Read(screen, 64, 64);
        }

        //Assert
        known.Should().Be(1, "a texture that the module makes is one that Skia can share");
        (pixels[0], pixels[(5 * 64) + 5], pixels[63]).Should().Be((Pixel(0, 0, 255), Pixel(1, 2, 3), Pixel(255, 0, 0)));
        imported.Should().OnlyContain(pixel => pixel == Pixel(0, 255, 0));
        module.Table->TextureRelease(texture);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_module_submits_on_two_threads_while_Skia_draws()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        NativeModule module = new NativeModule(CodebrixDeviceHandoff.From(gpu.Device));
        ConcurrentQueue<string> failures = new ConcurrentQueue<string>();
        Stopwatch watch = Stopwatch.StartNew();
        bool Running() => watch.ElapsedMilliseconds < 4000 && failures.IsEmpty;
        Texture moving = module.Texture(256, 256);
        module.Clear(moving, 0, 1, 0);
        int reads = 0;
        int submits = 0;
        Thread Start(Action action)
        {
            Thread thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception exception)
                {
                    failures.Enqueue(exception.ToString());
                }
            });
            thread.Start();
            return thread;
        }

        //Act - one thread makes, draws, reads and drops its own texture, one draws what Skia samples
        Thread reader = Start(() =>
        {
            for (; Running(); reads++)
            {
                Texture own = module.Texture(320, 200);
                module.Clear(own, (reads % 250) / 255.0, 0, 0);
                uint[] pixels = module.Read(own, 320, 200);
                module.Table->TextureRelease(own);
                if (pixels == null || !Near(pixels[5000], Pixel(reads % 250, 0, 0))) failures.Enqueue("the module's read " + reads);
            }
        });
        Thread submitter = Start(() =>
        {
            while (Running())
            {
                module.Clear(moving, 0, 1, submits % 2, withIndex: true);
                if (++submits % 8 == 0) module.Table->DevicePoll(module.Device, 1, null);
            }
        });
        int frames = 0;
        using (GfxSurface screen = gpu.Screen(400, 300))
        using (GfxPaint blue = new GfxPaint { Color = GfxColors.Blue, IsAntialias = true })
        {
            for (; Running(); frames++)
            {
                using (GfxImage image = gpu.Image(moving))
                {
                    screen.Canvas.Clear(GfxColors.Black);
                    screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                    screen.Canvas.DrawCircle(330, 100, 40, blue);
                    gpu.Insert();
                }

                gpu.Submit(sync: frames % 8 == 0);
                if (frames % 50 != 0) continue;
                uint[] pixels = gpu.Read(screen, 400, 300);
                uint sample = pixels[(50 * 400) + 50];
                if ((sample != Pixel(0, 255, 0) && sample != Pixel(0, 255, 255)) || pixels[(100 * 400) + 330] != Pixel(0, 0, 255)) failures.Enqueue("Skia frame " + frames);
            }
        }

        reader.Join();
        submitter.Join();

        //Assert
        failures.Should().BeEmpty();
        new[] { reads, submits, frames }.Should().OnlyContain(count => count > 0);
        TestContext.Current.SendDiagnosticMessage("{0} read-backs, {1} submits of the module, {2} Skia frames; {3}", reads, submits, frames, gpu.Statistics);
        module.Table->TextureRelease(moving);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_module_presents_a_surface_while_Skia_draws()
    {
        //Arrange
        using XlibWindow window = XlibWindow.OpenOrSkip();
        using SharedGpu gpu = new SharedGpu();
        NativeModule module = new NativeModule(CodebrixDeviceHandoff.From(gpu.Device));
        CodebrixProcTable* table = module.Table;
        Surface surface = window.CreateSurface(gpu.Device.Instance);
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = module.Device, Format = TextureFormat.BGRA8Unorm, Usage = TextureUsage.RenderAttachment | TextureUsage.CopyDst,
            Width = 256, Height = 128, PresentMode = PresentMode.Fifo, AlphaMode = CompositeAlphaMode.Auto,
        };
        table->SurfaceConfigure(surface, &configuration);
        bool stop = false;
        int drawn = 0;
        string failure = null;
        Thread painter = new Thread(() =>
        {
            try
            {
                using GfxSurface screen = gpu.Screen(100, 100);
                for (; !Volatile.Read(ref stop); drawn++)
                {
                    screen.Canvas.Clear(GfxColors.Red);
                    gpu.Insert();
                    gpu.Submit(sync: drawn % 8 == 0);
                }
            }
            catch (Exception exception)
            {
                failure = exception.ToString();
            }
        });
        painter.Start();
        int presented = 0;

        //Act
        for (int frame = 0; frame < 30; frame++)
        {
            SurfaceTexture current = default;
            table->SurfaceGetCurrentTexture(surface, &current);
            if (current.Texture.IsNull) continue;
            module.Clear(current.Texture, 0, 0, 1);
            if (table->SurfacePresent(surface) == Status.Success) presented++;
            table->TextureRelease(current.Texture);
        }

        Volatile.Write(ref stop, true);
        painter.Join();
        table->SurfaceAddRef(surface);
        table->SurfaceRelease(surface);
        table->SurfaceUnconfigure(surface);
        table->SurfaceRelease(surface);

        //Assert
        failure.Should().BeNull();
        presented.Should().Be(30);
        drawn.Should().BeGreaterThan(0);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_module_keeps_the_device_and_a_texture_with_references_of_its_own()
    {
        //Arrange
        SharedGpu gpu = new SharedGpu();
        NativeModule module = new NativeModule(CodebrixDeviceHandoff.From(gpu.Device));
        CodebrixProcTable* table = module.Table;
        Texture texture = gpu.Texture(16, 16, TextureUsage.RenderAttachment);
        Queue queue = gpu.Device.Queue;

        //Act - the application lets go of everything first
        table->TextureAddRef(texture);
        table->DeviceAddRef(module.Device);
        table->QueueAddRef(queue);
        TextureUsage usage = table->TextureGetUsage(texture);
        Gpu.TextureRelease(texture);
        gpu.Dispose();
        bool goneTooEarly = gpu.Shared.IsGone;
        module.Clear(texture, 0, 1, 0);
        table->DevicePoll(module.Device, 1, null);
        table->TextureDestroy(texture);
        table->TextureRelease(texture);
        table->QueueRelease(queue);
        table->DeviceRelease(module.Device);

        //Assert
        usage.Should().Be(TextureUsage.RenderAttachment);
        goneTooEarly.Should().BeFalse();
        gpu.Shared.IsGone.Should().BeTrue();
        gpu.Errors.Should().BeEmpty();
    }
}
