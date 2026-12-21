using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.LinuxRiscv64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class LinuxRiscv64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_linux_riscv64()
        => LinuxRiscv64Runtime.RuntimeIdentifier.Should().Be("linux-riscv64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => LinuxRiscv64Runtime.SkiaLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.SkiaLibraryName + ".so");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => LinuxRiscv64Runtime.HarfBuzzLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".so");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        LinuxRiscv64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        LinuxRiscv64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(LinuxRiscv64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever");
}
