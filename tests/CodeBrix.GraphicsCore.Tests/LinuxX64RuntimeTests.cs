using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.LinuxX64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class LinuxX64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_linux_x64()
        => LinuxX64Runtime.RuntimeIdentifier.Should().Be("linux-x64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => LinuxX64Runtime.SkiaLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.SkiaLibraryName + ".so");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => LinuxX64Runtime.HarfBuzzLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".so");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        LinuxX64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        LinuxX64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(LinuxX64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever");
}
