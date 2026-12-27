using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// The hand-written Dawn structs and feature values against Dawn's generated header (<c>dawn/webgpu.h</c>). The native
/// library's own layout list does not have them, so <see cref="CodeBrixWebGpuNative.CheckStructLayouts" /> does not.
/// </summary>
public unsafe class DawnExtensionsTests
{
    [Fact]
    public void feature_values_are_Dawns()
    {
        ((uint)WebGpuExtendedFeatures.HostMappedPointer).Should().Be(0x0005000Fu);
        ((uint)WebGpuExtendedFeatures.Unorm16TextureFormats).Should().Be(0x0005000Cu);
        ((uint)WebGpuExtendedFeatures.Unorm16Filterable).Should().Be(0x0005003Du);
    }

    [Fact]
    public void BufferHostMappedPointer_has_Dawns_layout()
    {
        //Arrange
        BufferHostMappedPointer value = default;
        byte* start = (byte*)&value;

        //Assert
        sizeof(BufferHostMappedPointer).Should().Be(40);
        ((long)((byte*)&value.Chain - start)).Should().Be(0);
        ((long)((byte*)&value.Pointer - start)).Should().Be(16);
        ((long)((byte*)&value.DisposeCallback - start)).Should().Be(24);
        ((long)((byte*)&value.Userdata - start)).Should().Be(32);
        ((uint)BufferHostMappedPointer.StructType).Should().Be(0x00050012u);
    }

    [Fact]
    public void HostMappedPointerLimits_has_Dawns_layout()
    {
        //Arrange
        HostMappedPointerLimits value = default;
        byte* start = (byte*)&value;

        //Assert
        sizeof(HostMappedPointerLimits).Should().Be(24);
        ((long)((byte*)&value.Chain - start)).Should().Be(0);
        ((long)((byte*)&value.HostMappedPointerAlignment - start)).Should().Be(16);
        ((uint)HostMappedPointerLimits.StructType).Should().Be(0x00050043u);
    }

    [Fact]
    public void ShaderModuleSPIRVOptionsDescriptor_has_Dawns_layout()
    {
        //Arrange
        ShaderModuleSPIRVOptionsDescriptor value = default;
        byte* start = (byte*)&value;

        //Assert
        sizeof(ShaderModuleSPIRVOptionsDescriptor).Should().Be(24);
        ((long)((byte*)&value.Chain - start)).Should().Be(0);
        ((long)((byte*)&value.AllowNonUniformDerivatives - start)).Should().Be(16);
        ((uint)ShaderModuleSPIRVOptionsDescriptor.StructType).Should().Be(0x0005000Bu);
    }

    [Fact]
    public void SurfaceDescriptorFromWindowsWinUISwapChainPanel_has_Dawns_layout()
    {
        //Arrange
        SurfaceDescriptorFromWindowsWinUISwapChainPanel value = default;
        byte* start = (byte*)&value;

        //Assert
        sizeof(SurfaceDescriptorFromWindowsWinUISwapChainPanel).Should().Be(24);
        ((long)((byte*)&value.Chain - start)).Should().Be(0);
        ((long)((byte*)&value.SwapChainPanel - start)).Should().Be(16);
        ((uint)SurfaceDescriptorFromWindowsWinUISwapChainPanel.StructType).Should().Be(0x00050041u);
    }
}
