using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

public class GraphicsContextOptionsTests
{
    [Fact]
    public void RenderPath_defaults_to_GpuAuto()
        => new GraphicsContextOptions().RenderPath.Should().Be(WebGpuRenderPath.GpuAuto);

    [Fact]
    public void Backend_and_PowerPreference_default_to_the_platform_and_high_performance()
    {
        //Act
        GraphicsContextOptions options = new GraphicsContextOptions();

        //Assert
        options.Backend.Should().Be(GraphicsBackend.Default);
        options.PowerPreference.Should().Be(PowerPreference.HighPerformance);
        options.AdapterSelector.Should().BeNull();
    }
}
