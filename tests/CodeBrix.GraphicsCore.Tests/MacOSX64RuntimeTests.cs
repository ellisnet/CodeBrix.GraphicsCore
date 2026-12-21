using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.MacOSX64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class MacOSX64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_osx_x64()
        => MacOSX64Runtime.RuntimeIdentifier.Should().Be("osx-x64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => MacOSX64Runtime.SkiaLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.SkiaLibraryName + ".dylib");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => MacOSX64Runtime.HarfBuzzLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".dylib");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        MacOSX64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        MacOSX64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(MacOSX64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever");
}
