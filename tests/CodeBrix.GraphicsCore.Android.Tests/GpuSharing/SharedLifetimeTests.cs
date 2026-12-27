using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>A texture both sides use is let go when neither needs it any more, not before, and always.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class SharedLifetimeTests
{
    [Fact]
    public void submits_through_every_handle_of_the_queue_are_seen()
    {
        // The engine makes a new handle whenever it is asked for the queue. A submit through one the library does not know
        // goes past its lock and its layout changes, which can hang the GPU.

        //Arrange
        using SharedGpu gpu = new SharedGpu(withContext: false);
        Queue second = Gpu.DeviceGetQueue(gpu.Device.Device);
        Gpu.QueueAddRef(second);
        Gpu.QueueRelease(second);
        long before = gpu.Statistics.Submits;

        //Act
        gpu.SubmitNothing();
        Gpu.QueueSubmit(second, 0, null);
        Gpu.QueueSubmitForIndex(second, 0, null);

        //Assert
        second.Handle.Should().NotBe(gpu.Device.Queue.Handle);
        gpu.Statistics.Submits.Should().Be(before + 3);
        Gpu.QueueRelease(second);
    }

    // Everything that can still name a texture when its last visible handle goes away.
    public static TheoryData<string> LastNames() => new TheoryData<string>("encoder", "command buffer", "never submitted", "bind group", "bundle", "bundle encoder", "write", "view", "recording", "inserted recording");

    [Theory]
    [MemberData(nameof(LastNames))]
    public void a_dropped_texture_lives_as_long_as_its(string lastName)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        GfxSurface screen = gpu.Screen(64, 64);
        Texture result = gpu.Texture(64, 64, TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        TextureView resultView = Gpu.TextureCreateView(result, null);
        int wrong = 0;
        int early = 0;

        // Other textures come and go and the GPU finishes, so that an image freed too early is really gone and its memory used again.
        void Noise()
        {
            for (int index = 0; index < 3; index++)
            {
                Texture other = gpu.Texture(64, 64);
                gpu.Clear(other, 0, 1, 0);
                Gpu.TextureRelease(other);
            }

            Gpu.DevicePoll(gpu.Device.Device, 1, null);
            gpu.Shared.Collect();
        }

        //Act
        for (int loop = 0; loop < 40; loop++)
        {
            int red = loop + 50;
            Texture texture = gpu.Texture(64, 64);
            gpu.Clear(texture, red / 255.0, 0, 0);
            TextureView view = Gpu.TextureCreateView(texture, null);
            uint[] pixels = null;
            switch (lastName)
            {
                case "encoder":
                case "command buffer":
                case "never submitted":
                {
                    BindGroup group = gpu.SampleGroup(view);
                    CommandEncoder encoder = gpu.Encoder();
                    gpu.RecordSample(encoder, group, resultView);
                    Gpu.BindGroupRelease(group);
                    Gpu.TextureViewRelease(view);
                    Gpu.TextureRelease(texture);
                    if (lastName == "encoder")
                    {
                        Noise();
                        gpu.Finish(encoder);
                        break;
                    }

                    CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
                    Gpu.CommandEncoderRelease(encoder);
                    Noise();
                    if (lastName == "command buffer") Gpu.QueueSubmit(gpu.Device.Queue, 1, &commands);
                    else gpu.Clear(result, red / 255.0, 0, 0);
                    Gpu.CommandBufferRelease(commands);
                    break;
                }

                case "bind group":
                case "view":
                {
                    BindGroup group = lastName == "view" ? default : gpu.SampleGroup(view);
                    Gpu.TextureRelease(texture);
                    if (lastName != "view") Gpu.TextureViewRelease(view);
                    Noise();
                    if (lastName == "view")
                    {
                        group = gpu.SampleGroup(view);
                        Gpu.TextureViewRelease(view);
                    }

                    CommandEncoder encoder = gpu.Encoder();
                    gpu.RecordSample(encoder, group, resultView);
                    Gpu.BindGroupRelease(group);
                    gpu.Finish(encoder);
                    break;
                }

                case "bundle":
                case "bundle encoder":
                {
                    BindGroup group = gpu.SampleGroup(view);
                    TextureFormat format = TextureFormat.RGBA8Unorm;
                    RenderBundleEncoderDescriptor descriptor = new RenderBundleEncoderDescriptor { ColorFormatCount = 1, ColorFormats = &format, SampleCount = 1 };
                    RenderBundleEncoder bundleEncoder = Gpu.DeviceCreateRenderBundleEncoder(gpu.Device.Device, &descriptor);
                    Gpu.RenderBundleEncoderAddRef(bundleEncoder);   // before the encoder knows a shared texture
                    Gpu.RenderBundleEncoderSetPipeline(bundleEncoder, gpu.SamplePipeline());
                    Gpu.RenderBundleEncoderSetBindGroup(bundleEncoder, 0, group, 0, null);
                    Gpu.RenderBundleEncoderDraw(bundleEncoder, 3, 1, 0, 0);
                    Gpu.BindGroupRelease(group);
                    Gpu.TextureViewRelease(view);
                    Gpu.TextureRelease(texture);
                    Gpu.RenderBundleEncoderRelease(bundleEncoder);
                    if (lastName == "bundle encoder") Noise();
                    RenderBundle bundle = Gpu.RenderBundleEncoderFinish(bundleEncoder, null);
                    Gpu.RenderBundleEncoderRelease(bundleEncoder);
                    if (lastName == "bundle") Noise();
                    CommandEncoder encoder = gpu.Encoder();
                    gpu.RecordSample(encoder, default, resultView, bundle);
                    Gpu.RenderBundleRelease(bundle);
                    gpu.Finish(encoder);
                    break;
                }

                case "write":
                    Gpu.TextureViewRelease(view);
                    gpu.Write(texture, 64, 64, uint.MaxValue);
                    Gpu.TextureRelease(texture);
                    gpu.Clear(result, red / 255.0, 0, 0);
                    Noise();
                    break;

                default:
                {
                    GfxImage image = gpu.Image(texture);
                    GfxSurface surface = gpu.Surface(texture);
                    screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                    surface.Canvas.DrawRect(0, 0, 5, 5, blue);
                    using GfxGpuRecording recording = gpu.Recorder.Snap();
                    image.Dispose();
                    surface.Dispose();
                    Gpu.TextureViewRelease(view);
                    Gpu.TextureRelease(texture);
                    if (lastName == "inserted recording") gpu.Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
                    Noise();
                    if (gpu.Statistics.SkiaSessions != 1) early++;
                    if (lastName == "recording") gpu.Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
                    pixels = gpu.Read(screen, 64, 64);
                    break;
                }
            }

            pixels ??= gpu.Read(result, 64, 64);
            if (!Near(pixels[(40 * 64) + 40], Pixel(red, 0, 0))) wrong++;
        }

        //Assert
        (wrong, early).Should().Be((0, 0));
        Gpu.TextureViewRelease(resultView);
        Gpu.TextureRelease(result);
        screen.Dispose();
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_texture_destroyed_while_Skia_has_work_with_it_is_freed_afterwards_with_its_handles_still_held()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxSurface screen = gpu.Screen(64, 64);
        int wrong = 0;

        //Act
        for (int loop = 0; loop < 60; loop++)
        {
            int red = loop + 50;
            bool written = loop % 3 == 0;
            Texture texture = gpu.Texture(64, 64, written ? TextureUsage.CopyDst | TextureUsage.TextureBinding : SharedGpu.AllUsages);
            TextureView view = Gpu.TextureCreateView(texture, null);
            if (written) gpu.Write(texture, 64, 64, Pixel(red, 0, 0));
            else gpu.Clear(texture, red / 255.0, 0, 0);
            gpu.SubmitNothing();
            using (GfxImage image = gpu.Image(texture))
            {
                Gpu.TextureDestroy(texture);
                Gpu.TextureDestroy(texture);
                screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                gpu.Insert();
            }

            if (!Near(gpu.Read(screen, 64, 64)[100], Pixel(red, 0, 0))) wrong++;
            for (int attempt = 0; attempt < 200 && HasImage(texture); attempt++)
            {
                gpu.Context.CheckAsyncWorkCompletion();
                Thread.Sleep(1);
            }

            if (HasImage(texture)) wrong++;
            Gpu.TextureViewRelease(view);
            Gpu.TextureRelease(texture);
        }

        //Assert
        wrong.Should().Be(0);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void many_textures_are_created_drawn_into_and_dropped_in_any_order()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue, IsAntialias = true };
        Texture result = gpu.Texture(512, 512, TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        Random random = new Random(1);
        int most = 0;
        int wrong = 0;

        //Act
        for (int cycle = 0; cycle < 1500; cycle++)
        {
            uint size = (uint)(256 + (random.Next(4) * 256));
            int red = (cycle % 200) + 50;
            Texture texture = gpu.Texture(size, size);
            gpu.Clear(texture, red / 255.0, 0, 0);
            GfxSurface surface = gpu.Surface(texture);
            surface.Canvas.DrawCircle(100, 100, 50, blue);
            GfxGpuRecording recording = gpu.Recorder.Snap();

            // Every order of letting go, all before the GPU has done anything.
            int order = random.Next(4);
            if (order == 0) Gpu.TextureRelease(texture);
            if (order != 1) surface.Dispose();
            if (gpu.Context.InsertRecording(recording) != GfxGpuInsertStatus.Success) wrong++;
            if (order == 2) recording.Dispose();
            gpu.Submit();
            if (order == 1) surface.Dispose();
            if (order != 2) recording.Dispose();
            if (cycle % 50 == 0 && order != 0)
            {
                gpu.Sample(texture, result);
                uint[] pixels = gpu.Read(result, 512, 512);
                if (!Near(pixels[0], Pixel(red, 0, 0)) || !Near(pixels[(100 * 512) + 100], Pixel(0, 0, 255))) wrong++;
            }

            if (order != 0) Gpu.TextureRelease(texture);
            most = Math.Max(most, gpu.Statistics.LiveTextures);
        }

        //Assert
        wrong.Should().Be(0);
        Gpu.TextureRelease(result);
        gpu.ShouldBeDrained();
        gpu.Statistics.CreatedTextures.Should().Be(1501);
        most.Should().BeLessThan(500);
    }

    [Fact]
    public void what_is_never_disposed_is_freed_by_the_finalizers()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        bool stop = false;
        Thread collector = new Thread(() =>
        {
            while (!Volatile.Read(ref stop))
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Thread.Sleep(5);    // leaves the drawing some time, which a debug build needs
            }
        });
        collector.Start();

        //Act
        for (int cycle = 0; cycle < 200; cycle++) Forget(gpu);
        Volatile.Write(ref stop, true);
        collector.Join();

        //Assert
        for (int attempt = 0; attempt < 5; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            gpu.Recorder.Snap()?.Dispose();     // deletes the surfaces the finalizers handed over
            gpu.Submit(sync: true);
            if (gpu.Statistics.SkiaSessions == 0) break;
        }

        gpu.ShouldBeDrained();
        gpu.Statistics.CreatedTextures.Should().Be(400);
    }

    // Not inlined, so that nothing of the test keeps the objects alive. The surface draws for as long as others are finalized.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Forget(SharedGpu gpu)
    {
        Texture drawn = gpu.Texture(100, 100);
        Texture sampled = gpu.Texture(100, 100);
        gpu.Clear(sampled, 1, 0, 0);
        GfxSurface surface = gpu.Surface(drawn);
        GfxImage image = gpu.Image(sampled);
        for (int index = 0; index < 10; index++) surface.Canvas.DrawImage(image, index, 0, GfxSamplingOptions.Default);
        GfxImage snapshot = surface.Snapshot();
        gpu.Context.InsertRecording(gpu.Recorder.Snap());
        Gpu.TextureRelease(drawn);
        Gpu.TextureRelease(sampled);
        gpu.Submit();
        GC.KeepAlive(surface);
        GC.KeepAlive(image);
        GC.KeepAlive(snapshot);
    }

    [Fact]
    public void everything_can_be_let_go_in_any_order()
    {
        //Arrange
        Random random = new Random(2);
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };

        // The last one: the device first and what is drawn last, which is the worst.
        int[][] orders = Enumerable.Range(0, 39).Select(_ => Enumerable.Range(0, 8).OrderBy(_ => random.Next()).ToArray()).Append(new[] { 0, 5, 4, 3, 2, 1, 6, 7 }).ToArray();
        List<string> left = new List<string>();

        //Act
        foreach (int[] order in orders)
        {
            SharedGpu gpu = new SharedGpu();
            Texture texture = gpu.Texture(128, 128);
            gpu.Clear(texture, 1, 0, 0);
            GfxSurface surface = gpu.Surface(texture);
            surface.Canvas.DrawRect(0, 0, 50, 50, blue);
            GfxSurface own = gpu.Screen(64, 64);
            own.Canvas.DrawRect(0, 0, 50, 50, blue);
            GfxImage snapshot = own.Snapshot();
            GfxGpuRecording recording = gpu.Recorder.Snap();
            if (random.Next(2) == 0) gpu.Context.InsertRecording(recording);
            if (random.Next(2) == 0) gpu.Context.Submit();
            foreach (int item in order)
            {
                switch (item)
                {
                    case 0:
                        gpu.ReleasePipeline();
                        gpu.Device.Dispose();
                        break;
                    case 1: Gpu.TextureRelease(texture); break;
                    case 2: surface.Dispose(); break;
                    case 3: recording.Dispose(); break;
                    case 4: gpu.Recorder.Dispose(); break;
                    case 5: gpu.Context.Dispose(); break;
                    case 6: own.Dispose(); break;
                    case 7: snapshot.Dispose(); break;
                }
            }

            for (int attempt = 0; attempt < 400 && !gpu.Shared.IsGone; attempt++)
            {
                gpu.Shared.Collect();
                Thread.Sleep(1);
            }

            if (!gpu.Shared.IsGone) left.Add(string.Concat(order) + ": " + gpu.Statistics);
        }

        //Assert
        left.Should().BeEmpty();
    }

    [Fact]
    public void the_device_ends_with_the_applications_last_reference()
    {
        //Arrange
        SharedGpu gpu = new SharedGpu(withContext: false);
        Device device = gpu.Device.Device;
        Texture texture = gpu.Texture(256, 256);
        gpu.Clear(texture, 1, 0, 0);
        Gpu.TextureRelease(texture);
        Gpu.DeviceAddRef(device);

        //Act
        gpu.Dispose();
        bool goneTooEarly = gpu.Shared.IsGone;
        Gpu.DeviceRelease(device);

        //Assert - at once, although the GPU may still have been busy with the texture
        goneTooEarly.Should().BeFalse();
        gpu.Shared.IsGone.Should().BeTrue();
        gpu.Statistics.LiveTextures.Should().Be(0);
    }

    [Fact]
    public void a_texture_Skia_has_finished_with_is_let_go_when_nothing_is_called_any_more()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Texture last = gpu.Texture(1024, 1024);
        GfxImage image = gpu.Image(last);

        //Act
        Gpu.TextureRelease(last);
        int kept = gpu.EngineTextures();
        image.Dispose();
        bool freed = SpinWait.SpinUntil(() => gpu.EngineTextures() == 0, 3000);

        //Assert
        kept.Should().Be(1);
        freed.Should().BeTrue();
    }

    // After a loss the engine frees an image with the last handle, at once, and waits for nothing. So the library's own has to last that long.
    [Fact]
    public void a_texture_Skia_draws_into_is_kept_until_the_GPU_has_finished_and_not_only_until_the_submit()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxImageFilter filter = GfxImageFilter.CreateBlur(40, 40);
        using GfxPaint blurred = new GfxPaint { Color = GfxColors.Blue, ImageFilter = filter };
        Texture texture = gpu.Texture(2048, 2048);
        int finished = 0;
        QueueWorkDoneCallbackInfo info = new QueueWorkDoneCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnWorkDone, Userdata1 = &finished };

        //Act
        using (GfxSurface surface = gpu.Surface(texture))
        {
            for (int index = 0; index < 60; index++) surface.Canvas.DrawRect(index, index, 1900, 1900, blurred);
            gpu.Insert();
        }

        Gpu.TextureRelease(texture);
        gpu.Submit();
        gpu.SubmitNothing();    // finished when everything before it is
        Gpu.QueueOnSubmittedWorkDone(gpu.Device.Queue, info);
        int busy = 0;
        for (int attempt = 0; attempt < 10000 && gpu.EngineTextures() != 0; attempt++)
        {
            Gpu.DevicePoll(gpu.Device.Device, 0, null);
            if (Volatile.Read(ref finished) == 0) busy++;
            gpu.Context.CheckAsyncWorkCompletion();
            Thread.Sleep(1);
        }

        Thread.Sleep(20);       // Skia's own signal comes a moment before the one of the empty submit
        Gpu.DevicePoll(gpu.Device.Device, 0, null);

        //Assert
        busy.Should().BeGreaterThan(0, "the GPU has to work for a while, or the test says nothing");
        finished.Should().Be(1);
        gpu.ShouldBeDrained();
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnWorkDone(QueueWorkDoneStatus status, StringView message, void* finished, void* unused) => Volatile.Write(ref *(int*)finished, 1);

    [Fact]
    public void dropped_textures_do_not_fill_the_memory()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu(withContext: false);
        gpu.Shared.MaxDroppedBytes = 64 * 1024 * 1024;
        long before = GpuMemory();
        long most = 0;

        //Act
        for (int index = 0; index < 300; index++)
        {
            Texture big = gpu.Texture(2048, 2048);
            for (int pass = 0; pass < 4; pass++) gpu.Clear(big, 1, 0, 0);
            Gpu.TextureRelease(big);
            if (index % 7 == 0) most = Math.Max(most, GpuMemory() - before);
        }

        //Assert
        TestContext.Current.SendDiagnosticMessage("{0} MB of dropped textures at most", most >> 20);
        most.Should().BeLessThan(140 * 1024 * 1024);
        gpu.ShouldBeDrained();
    }

    // Skia's work is submitted and drawn before the engine hears of it. What becomes of a loss the engine finds itself: SharedLossTests.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void after_DeviceDestroy_Skia_finishes_only_what_was_inserted_and_everything_is_freed(bool insertedBefore)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Texture texture = gpu.Texture(64, 64);
        gpu.Clear(texture, 1, 0, 0);
        GfxImage image = gpu.Image(texture);
        GfxSurface screen = gpu.Screen(64, 64);
        screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
        GfxGpuRecording recording = gpu.Recorder.Snap();
        if (insertedBefore) gpu.Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
        bool lostBefore = gpu.Context.IsDeviceLost;

        //Act
        Gpu.DeviceDestroy(gpu.Device.Device);
        bool lostAfter = gpu.Context.IsDeviceLost;
        bool hadImage = HasImage(texture);
        GfxGpuInsertStatus status = gpu.Context.InsertRecording(recording);
        int readBacks = 0;
        gpu.Context.RequestReadPixels(screen, new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul), new GfxRectI(0, 0, 64, 64), result => readBacks += result == null ? 1 : 100);
        bool submitted = gpu.Context.Submit(new GfxGpuSubmitInfo { Sync = true });
        using GfxGpuContext another = gpu.CreateContext();

        //Assert
        (lostBefore, lostAfter, hadImage, status, readBacks, submitted, another == null).Should().Be((false, true, insertedBefore, GfxGpuInsertStatus.AddCommandsFailed, 1, true, true));
        HasImage(texture).Should().BeFalse();
        gpu.Device.IsLost.Should().BeTrue();
        recording.Dispose();
        image.Dispose();
        screen.Dispose();
        Gpu.TextureRelease(texture);
        gpu.Errors.Clear();
        gpu.ShouldBeDrained();
    }

    // Of a loss the application makes itself, everything it asked for before still comes. The other kind: SharedLossTests.
    [Fact]
    public void a_read_back_pending_at_DeviceDestroy_still_gets_its_pixels()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        Texture texture = gpu.Texture(64, 64);
        gpu.Clear(texture, 1, 0, 0);
        GfxSurface surface = gpu.Surface(texture);
        surface.Canvas.DrawRect(0, 0, 10, 10, blue);
        gpu.Insert();
        List<uint> pixels = new List<uint>();
        gpu.Context.RequestReadPixels(surface, new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul), new GfxRectI(0, 0, 64, 64), result =>
        {
            ReadOnlySpan<byte> row = result.GetPlaneData(0);
            pixels.Add(MemoryMarshal.Read<uint>(row));
            pixels.Add(MemoryMarshal.Read<uint>(row.Slice(63 * 4)));
        });

        //Act
        Gpu.DeviceDestroy(gpu.Device.Device);
        gpu.Submit(sync: true);

        //Assert
        pixels.Should().Equal(Pixel(0, 0, 255), Pixel(255, 0, 0));
        surface.Dispose();
        Gpu.TextureRelease(texture);
        gpu.Errors.Clear();
        gpu.ShouldBeDrained();
    }

    // An application learns of a loss some time after it, and must not fall over its own drawing until then.
    [Theory]
    [InlineData("used before")]
    [InlineData("never used")]
    [InlineData("made afterwards")]
    [InlineData("made afterwards, to sample")]
    public void after_the_loss_of_the_device_drawing_goes_on_without_effect(string texture)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        using GfxSurface screen = gpu.Screen(64, 64);
        Texture target = gpu.Texture(64, 64);
        if (texture == "used before")
        {
            using GfxSurface surface = gpu.Surface(target);
            surface.Canvas.DrawRect(0, 0, 10, 10, blue);
            gpu.Insert();
            gpu.Submit(sync: true);
        }

        //Act
        Gpu.DeviceDestroy(gpu.Device.Device);
        if (texture.StartsWith("made afterwards"))
        {
            Gpu.TextureRelease(target);
            target = gpu.Texture(64, 64, texture.EndsWith("sample") ? TextureUsage.TextureBinding | TextureUsage.CopyDst : SharedGpu.AllUsages);
        }

        List<GfxGpuInsertStatus> statuses = new List<GfxGpuInsertStatus>();
        for (int frame = 0; frame < 5; frame++)
        {
            if (!texture.EndsWith("sample"))
            {
                using GfxSurface surface = gpu.Surface(target);
                surface.Canvas.DrawRect(0, 0, 10, 10, blue);
                using GfxImage snapshot = surface.Snapshot();
                screen.Canvas.DrawImage(snapshot, 0, 0, GfxSamplingOptions.Default);
            }

            using (GfxImage image = gpu.Image(target)) screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
            using GfxGpuRecording recording = gpu.Recorder.Snap();
            statuses.Add(gpu.Context.InsertRecording(recording));
            gpu.Context.Submit();
        }

        //Assert
        HasImage(target).Should().BeFalse();
        statuses.Should().OnlyContain(status => status == GfxGpuInsertStatus.AddCommandsFailed);
        Gpu.TextureRelease(target);
        gpu.Errors.Clear();
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void other_threads_drop_textures_while_Skia_has_work_with_them()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        using BlockingCollection<Texture> dropped = new BlockingCollection<Texture>();
        Thread[] droppers = Enumerable.Range(0, 3).Select(_ => new Thread(() =>
        {
            foreach (Texture texture in dropped.GetConsumingEnumerable())
            {
                Gpu.TextureRelease(texture);
                gpu.Shared.Collect();
            }
        })).ToArray();
        foreach (Thread thread in droppers) thread.Start();

        //Act
        for (int cycle = 0; cycle < 1000; cycle++)
        {
            Texture texture = gpu.Texture(256, 256);
            gpu.Clear(texture, 1, 0, 0);
            using (GfxSurface surface = gpu.Surface(texture))
            {
                surface.Canvas.DrawRect(10, 10, 50, 50, blue);
                dropped.Add(texture, TestContext.Current.CancellationToken);
                gpu.Insert();
            }

            gpu.Submit();
        }

        dropped.CompleteAdding();
        foreach (Thread thread in droppers) thread.Join();

        //Assert
        gpu.ShouldBeDrained();
        gpu.Statistics.CreatedTextures.Should().Be(1000);
    }
}
