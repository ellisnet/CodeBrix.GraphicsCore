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

/// <summary>Several threads on one queue, and waiting for it.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class SharedQueueTests
{
    [Fact]
    public void WebGPU_and_Skia_submit_from_three_threads()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        ConcurrentQueue<string> failures = new ConcurrentQueue<string>();
        Stopwatch watch = Stopwatch.StartNew();
        bool Running() => watch.ElapsedMilliseconds < 4000 && failures.IsEmpty;

        // A texture WebGPU draws again from another thread while Skia samples it: the two never wait for each other.
        Texture moving = gpu.Texture(256, 256);
        gpu.Clear(moving, 0, 1, 0);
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

        //Act
        Thread reader = Start(() =>
        {
            Texture own = gpu.Texture(320, 200);
            for (; Running(); reads++)
            {
                gpu.Clear(own, (reads % 250) / 255.0, 0, 0);
                if (!Near(gpu.Read(own, 320, 200)[5000], Pixel(reads % 250, 0, 0))) failures.Enqueue("WebGPU read " + reads);
            }

            Gpu.TextureRelease(own);
        });
        Thread submitter = Start(() =>
        {
            while (Running())
            {
                gpu.Clear(moving, 0, 1, submits % 2);
                if (++submits % 8 == 0) Gpu.PollDevice(gpu.Device.Device, true, TimeSpan.Zero);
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
        TestContext.Current.SendDiagnosticMessage("{0} read-backs, {1} WebGPU submits, {2} Skia frames; {3}", reads, submits, frames, gpu.Statistics);
        Gpu.TextureRelease(moving);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void contexts_are_made_on_two_threads_while_a_third_submits()
    {
        // Skia submits work of its own while a context is made.

        //Arrange
        using SharedGpu gpu = new SharedGpu(withContext: false);
        ConcurrentQueue<string> failures = new ConcurrentQueue<string>();
        void Contexts()
        {
            try
            {
                for (int index = 0; index < 30; index++)
                {
                    using GfxGpuContext context = gpu.CreateContext();
                    using GfxGpuRecorder recorder = context.CreateRecorder();
                    Texture texture = gpu.Texture(64, 64);
                    using (GfxSurface surface = gpu.Surface(texture, recorder: recorder))
                    {
                        surface.Canvas.Clear(new GfxColor(1, 2, 3));
                        using GfxGpuRecording recording = recorder.Snap();
                        context.InsertRecording(recording);
                        context.Submit();
                    }

                    if (!Near(gpu.Read(texture, 64, 64)[100], Pixel(1, 2, 3))) failures.Enqueue("context " + index);
                    Gpu.TextureRelease(texture);
                }
            }
            catch (Exception exception)
            {
                failures.Enqueue(exception.ToString());
            }
        }

        //Act
        Thread[] threads = { new Thread(Contexts), new Thread(Contexts) };
        foreach (Thread thread in threads) thread.Start();
        Texture target = gpu.Texture(64, 64);
        for (int submits = 1; threads.Any(thread => thread.IsAlive); submits++)
        {
            gpu.Clear(target, 0, 1, 0);
            if (submits % 8 == 0) Gpu.DevicePoll(gpu.Device.Device, 1, null);
        }

        //Assert
        failures.Should().BeEmpty();
        Gpu.TextureRelease(target);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_waiting_poll_says_how_it_ended()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu(withContext: false);
        Device device = gpu.Device.Device;
        Texture texture = gpu.Texture(2048, 2048);
        gpu.Clear(texture, 1, 0, 0);
        ulong index = Gpu.QueueSubmitForIndex(gpu.Device.Queue, 0, null);

        //Act
        CodebrixPollResult known = Gpu.PollDevice(device, true, TimeSpan.Zero, index);
        CodebrixPollResult foreign = Gpu.PollDevice(device, true, TimeSpan.FromSeconds(1), index + 1000);
        SampleOften(gpu, texture);
        CodebrixPollResult impatient = Gpu.PollDevice(device, true, TimeSpan.FromTicks(1));
        CodebrixPollResult patient = Gpu.PollDevice(device, true, TimeSpan.FromSeconds(10));
        uint empty = Gpu.DevicePoll(device, 1, null);

        //Assert
        known.Should().BeOneOf(CodebrixPollResult.QueueEmpty, CodebrixPollResult.WaitSucceeded);
        foreign.Should().Be(CodebrixPollResult.InvalidSubmissionIndex);
        impatient.Should().Be(CodebrixPollResult.Timeout);
        patient.Should().BeOneOf(CodebrixPollResult.QueueEmpty, CodebrixPollResult.WaitSucceeded);
        empty.Should().Be(1);
        gpu.Errors.Should().BeEmpty();
        Gpu.TextureRelease(texture);
        gpu.ShouldBeDrained();
    }

    // Work for some milliseconds, in passes that are short each, so that the GPU stays free for others.
    private static void SampleOften(SharedGpu gpu, Texture texture)
    {
        Texture target = gpu.Texture(2048, 2048);
        TextureView source = Gpu.TextureCreateView(texture, null);
        TextureView view = Gpu.TextureCreateView(target, null);
        BindGroup group = gpu.SampleGroup(source);
        CommandEncoder encoder = gpu.Encoder();
        for (int pass = 0; pass < 60; pass++) gpu.RecordSample(encoder, group, view);
        gpu.Finish(encoder);
        Gpu.BindGroupRelease(group);
        Gpu.TextureViewRelease(view);
        Gpu.TextureViewRelease(source);
        Gpu.TextureRelease(target);
    }
}
