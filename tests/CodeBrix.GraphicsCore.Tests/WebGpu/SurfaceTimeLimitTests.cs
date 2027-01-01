using System;
using System.Diagnostics;
using System.Threading;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// A window system that gives no buffer back: the next texture of the surface is not waited for without end. The window
/// system is <see cref="WaylandCompositor" />, and the adapter the software one.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed unsafe class SurfaceTimeLimitTests
{
    [Fact]
    public void SurfaceGetCurrentTexture_gives_up_after_a_second_and_works_again_afterwards()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The other platforms have no Wayland.");
        using WaylandCompositor window = WaylandCompositor.TryStart();
        Assert.SkipWhen(window == null, "This machine has no libwayland-client.");
        Instance instance = WebGpu.CreateInstance(null);
        SurfaceSourceWaylandSurface source = new SurfaceSourceWaylandSurface { Display = (void*)window.Display, Surface = (void*)window.Surface };
        source.Chain.SType = SurfaceSourceWaylandSurface.StructType;
        SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &source.Chain };
        Surface surface = WebGpu.InstanceCreateSurface(instance, &descriptor);
        bool found = WebGpuAdapters.TryRequestAdapter(instance, WebGpuRenderPath.Cpu, new RequestAdapterOptions { CompatibleSurface = surface }, out Adapter adapter, out _, out string reason);
        Assert.SkipUnless(found, reason ?? string.Empty);
        Device device = GpuSession.RequestDevice(instance, adapter, null, out string message);
        device.IsNull.Should().BeFalse(message);
        Queue queue = WebGpu.DeviceGetQueue(device);
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = device, Format = TextureFormat.BGRA8Unorm, Usage = TextureUsage.RenderAttachment, Width = 64, Height = 64,
            PresentMode = PresentMode.Fifo, AlphaMode = CompositeAlphaMode.Auto,
        };
        WebGpu.SurfaceConfigure(surface, &configuration);
        WebGpu.DevicePushErrorScope(device, ErrorFilter.Validation);

        //Act
        for (int frame = 0; frame < 5; frame++) DrawFrame(out _).Should().Be(SurfaceGetCurrentTextureStatus.SuccessOptimal);
        window.HoldBuffers(TimeSpan.FromSeconds(8));
        TimeSpan waited = default;
        SurfaceGetCurrentTextureStatus held = SurfaceGetCurrentTextureStatus.SuccessOptimal;
        for (int frame = 0; frame < 10 && held == SurfaceGetCurrentTextureStatus.SuccessOptimal; frame++) held = DrawFrame(out waited);
        SurfaceGetCurrentTextureStatus heldStill = DrawFrame(out TimeSpan waitedAgain);
        int frames = window.Frames;
        window.GiveBuffersBack();
        SurfaceGetCurrentTextureStatus[] after = new SurfaceGetCurrentTextureStatus[5];
        TimeSpan longest = default;
        for (int frame = 0; frame < after.Length; frame++)
        {
            after[frame] = DrawFrame(out TimeSpan time);
            if (time > longest) longest = time;
        }

        //Assert
        (held, heldStill).Should().Be((SurfaceGetCurrentTextureStatus.Timeout, SurfaceGetCurrentTextureStatus.Timeout));
        waited.Should().BeGreaterThan(TimeSpan.FromSeconds(0.9)).And.BeLessThan(TimeSpan.FromSeconds(5));
        waitedAgain.Should().BeGreaterThan(TimeSpan.FromSeconds(0.9)).And.BeLessThan(TimeSpan.FromSeconds(5));
        after.Should().OnlyContain(status => status == SurfaceGetCurrentTextureStatus.SuccessOptimal);
        longest.Should().BeLessThan(TimeSpan.FromSeconds(0.9));
        // The compositor counts on a thread of its own, so the last frame can still be on its way.
        SpinWait.SpinUntil(() => window.Frames >= frames + after.Length, TimeSpan.FromSeconds(5));
        window.Frames.Should().Be(frames + after.Length, "the surface is still the same one");
        GpuSession.PopErrorScope(instance, device).Should().Be((PopErrorScopeStatus.Success, ErrorType.NoError, string.Empty));
        WebGpu.SurfaceUnconfigure(surface);
        WebGpu.SurfaceRelease(surface);
        WebGpu.QueueRelease(queue);
        WebGpu.DeviceRelease(device);
        WebGpu.AdapterRelease(adapter);
        WebGpu.InstanceRelease(instance);

        SurfaceGetCurrentTextureStatus DrawFrame(out TimeSpan time)
        {
            SurfaceTexture current = default;
            long start = Stopwatch.GetTimestamp();
            WebGpu.SurfaceGetCurrentTexture(surface, &current);
            time = Stopwatch.GetElapsedTime(start);
            current.Texture.IsNull.Should().Be(current.Status != SurfaceGetCurrentTextureStatus.SuccessOptimal);
            if (current.Texture.IsNull) return current.Status;
            TextureView view = WebGpu.TextureCreateView(current.Texture, null);
            RenderPassColorAttachment color = new RenderPassColorAttachment
            {
                View = view, DepthSlice = Constants.DepthSliceUndefined, LoadOp = LoadOp.Clear, StoreOp = StoreOp.Store,
            };
            RenderPassDescriptor pass = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &color };
            CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(device, null);
            RenderPassEncoder drawing = WebGpu.CommandEncoderBeginRenderPass(encoder, &pass);
            WebGpu.RenderPassEncoderEnd(drawing);
            CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
            WebGpu.QueueSubmit(queue, 1, &commands);
            WebGpu.SurfacePresent(surface);
            WebGpu.CommandBufferRelease(commands);
            WebGpu.RenderPassEncoderRelease(drawing);
            WebGpu.CommandEncoderRelease(encoder);
            WebGpu.TextureViewRelease(view);
            WebGpu.TextureRelease(current.Texture);
            WebGpu.DevicePoll(device, 0, null);
            return current.Status;
        }
    }
}
