using System;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

public class WebGpuRenderPathTests
{
    [Fact]
    public void values_are_GpuAuto_GpuNoFallback_and_Cpu_in_that_order()
        => Enum.GetNames<WebGpuRenderPath>().Should().Equal("GpuAuto", "GpuNoFallback", "Cpu");

    [Fact]
    public void GpuAuto_is_the_default_value()
        => default(WebGpuRenderPath).Should().Be(WebGpuRenderPath.GpuAuto);

    [Fact]
    public void active_render_path_values_are_Gpu_and_Cpu()
        => Enum.GetNames<WebGpuActiveRenderPath>().Should().Equal("Gpu", "Cpu");
}
