using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.LinuxArm64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class LinuxArm64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_linux_arm64()
        => LinuxArm64Runtime.RuntimeIdentifier.Should().Be("linux-arm64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => LinuxArm64Runtime.SkiaLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.SkiaLibraryName + ".so");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => LinuxArm64Runtime.HarfBuzzLibraryFileName.Should().Be("lib" + GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".so");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        LinuxArm64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        LinuxArm64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(LinuxArm64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever");
}
