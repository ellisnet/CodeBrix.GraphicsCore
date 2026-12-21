using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.MacOSArm64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class MacOSArm64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_osx_arm64()
        => MacOSArm64Runtime.RuntimeIdentifier.Should().Be("osx-arm64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => MacOSArm64Runtime.SkiaLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.SkiaLibraryName + ".dylib");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => MacOSArm64Runtime.HarfBuzzLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".dylib");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        MacOSArm64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        MacOSArm64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(MacOSArm64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever");
}
