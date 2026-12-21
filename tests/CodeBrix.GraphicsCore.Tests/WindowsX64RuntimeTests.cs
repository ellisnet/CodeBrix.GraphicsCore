using CodeBrix.GraphicsCore;
using CodeBrix.GraphicsCore.WindowsX64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class WindowsX64RuntimeTests
{
    [Fact]
    public void RuntimeIdentifier_is_win_x64()
        => WindowsX64Runtime.RuntimeIdentifier.Should().Be("win-x64");

    [Fact]
    public void SkiaLibraryFileName_matches_the_name_the_library_loads()
        => WindowsX64Runtime.SkiaLibraryFileName.Should().Be(GraphicsCoreNativeLibraries.SkiaLibraryName + ".dll");

    [Fact]
    public void HarfBuzzLibraryFileName_matches_the_name_the_library_loads()
        => WindowsX64Runtime.HarfBuzzLibraryFileName.Should().Be(GraphicsCoreNativeLibraries.HarfBuzzLibraryName + ".dll");

    [Fact]
    public void License_file_names_are_unique_per_library()
    {
        //Assert
        WindowsX64Runtime.SkiaLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixSkia.txt");
        WindowsX64Runtime.HarfBuzzLibraryLicenseFileName.Should().Be("LICENSE-CodeBrixHarfBuzz.txt");
    }

    [Fact]
    public void Platform_package_is_the_one_the_core_library_names()
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(WindowsX64Runtime.RuntimeIdentifier).Should().Be("CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever");
}
