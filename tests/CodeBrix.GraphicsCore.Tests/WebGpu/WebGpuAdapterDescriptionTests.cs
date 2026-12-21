using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

public class WebGpuAdapterDescriptionTests
{
    [Fact]
    public void FromAdapter_returns_null_for_a_null_adapter()
        => WebGpuAdapterDescription.FromAdapter(Adapter.Null).Should().BeNull();

    [Fact]
    public void FromAdapter_reads_the_name_backend_and_type()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        using WebGpuDevice device = WebGpuDevice.Create();

        //Act
        WebGpuAdapterDescription description = WebGpuAdapterDescription.FromAdapter(device.Adapter);

        //Assert
        description.Name.Should().NotBeNullOrEmpty();
        description.Backend.Should().Be(GpuSession.ExpectedBackendType);
        description.IsSoftware.Should().Be(description.AdapterType == AdapterType.CPU);
        description.ToString().Should().Be(description.Name + " (" + description.Backend + ", " + description.AdapterType + ")");
    }
}
