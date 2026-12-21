using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

public class WebGpuDeviceOptionsTests
{
    [Fact]
    public void RenderPath_defaults_to_GpuAuto()
        => new WebGpuDeviceOptions().RenderPath.Should().Be(WebGpuRenderPath.GpuAuto);

    [Fact]
    public void defaults_are_the_primary_backends_high_performance_and_no_callbacks()
    {
        //Act
        WebGpuDeviceOptions options = new WebGpuDeviceOptions();

        //Assert
        options.Backends.Should().Be(InstanceBackend.Primary);
        options.PowerPreference.Should().Be(PowerPreference.HighPerformance);
        options.RequiredFeatures.Should().BeEmpty();
        options.RequiredLimits.HasValue.Should().BeFalse();
        options.Label.Should().BeNull();
        options.UncapturedError.Should().BeNull();
        options.DeviceLost.Should().BeNull();
    }
}
