using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.WindowsArm64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class WindowsArm64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_win_arm64()
        => WindowsArm64Runtime.RuntimeIdentifier.Should().Be("win-arm64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => WindowsArm64Runtime.SkiaLibraryFileName.Should().Be(GraphicsCoreNativeLibraries.SkiaLibraryName + ".dll");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => WindowsArm64Runtime.HarfBuzzLibraryFileName.Should().Be(GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".dll");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        WindowsArm64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        WindowsArm64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(WindowsArm64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever");
}
