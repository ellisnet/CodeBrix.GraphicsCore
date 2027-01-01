using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>A window whose images the window system holds back, on the software adapter.</summary>
[Collection(nameof(RunAloneCollection))]
public sealed class WindowSurfaceTests
{
    [Fact]
    public void a_frame_that_times_out_is_skipped_and_the_surface_goes_on()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The other platforms have no Wayland.");
        using WaylandCompositor window = WaylandCompositor.TryStart();
        Assert.SkipWhen(window == null, "This machine has no libwayland-client.");
        NativeWindowSource source = NativeWindowSource.FromWayland(window.Display, window.Surface);
        bool made = GraphicsContext.TryCreate(new GraphicsContextOptions { RenderPath = WebGpuRenderPath.Cpu, CompatibleWindow = source }, out GraphicsContext context, out string reason);
        Assert.SkipUnless(made, reason ?? string.Empty);
        using GraphicsContext gpu = context;
        using WindowSurface surface = gpu.CreateWindowSurface(source);
        surface.Configure(64, 48);
        GpuTexture depth = surface.DepthTexture;

        //Act
        List<bool> before = Enumerable.Range(0, 5).Select(_ => Draw()).ToList();
        window.HoldBuffers(TimeSpan.FromSeconds(8));
        List<bool> held = new List<bool>();
        while (held.Count < 10 && !held.Contains(false)) held.Add(Draw());
        bool hasFrame = surface.HasFrame;
        window.GiveBuffersBack();
        List<bool> after = Enumerable.Range(0, 5).Select(_ => Draw()).ToList();

        //Assert
        before.Should().OnlyContain(drawn => drawn);
        held[^1].Should().BeFalse();
        hasFrame.Should().BeFalse();
        after.Should().OnlyContain(drawn => drawn);
        surface.DepthTexture.Should().BeSameAs(depth, "nothing was configured again");
        gpu.TakeErrors().Should().BeEmpty();

        bool Draw()
        {
            if (surface.TryAcquire(out RenderTargetView view) != SurfaceAcquireResult.Ready) return false;
            using (GraphicsFrame frame = gpu.BeginFrame())
            {
                frame.BeginRenderPass(view, Color4.Black).Dispose();
                frame.Submit();
            }

            surface.Present();
            return true;
        }
    }
}
