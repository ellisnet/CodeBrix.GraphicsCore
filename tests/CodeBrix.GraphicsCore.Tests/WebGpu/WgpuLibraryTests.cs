using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Desktop;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

public class WgpuLibraryTests
{
    [Fact]
    public void EnumerateProbePaths_tries_the_runtimes_folder_before_the_application_folder()
    {
        //Arrange
        string root = Path.Combine(Path.GetTempPath(), "app");

        //Act
        IReadOnlyList<string> paths = WgpuLibrary.EnumerateProbePaths(root, "linux-x64", "libCodeBrixSkia.so");

        //Assert
        paths.Should().Equal(
            Path.Combine(root, "runtimes", "linux-x64", "native", "libCodeBrixSkia.so"),
            Path.Combine(root, "libCodeBrixSkia.so"));
    }

    [Fact]
    public void DescribeLoadFailure_names_the_runtime_every_path_and_the_platform_package()
    {
        //Arrange
        string root = Path.Combine(Path.GetTempPath(), "app");

        //Act
        string message = WgpuLibrary.DescribeLoadFailure(root, "linux-x64", "libCodeBrixSkia.so");

        //Assert
        message.Should().Contain("linux-x64");
        message.Should().Contain(Path.Combine(root, "runtimes", "linux-x64", "native", "libCodeBrixSkia.so"));
        message.Should().Contain("runtimes/linux-x64/native/");
        message.Should().Contain("beside CodeBrix.GraphicsCore.Desktop.dll");
        message.Should().Contain("CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever");
    }

    [Fact]
    public void DescribeLoadFailure_says_when_no_platform_package_exists()
    {
        //Act
        string message = WgpuLibrary.DescribeLoadFailure(Path.GetTempPath(), "linux-musl-x64", "libCodeBrixSkia.so");

        //Assert
        message.Should().Contain("no platform package for linux-musl-x64");
    }

    [Fact]
    public void DescribeVersionMismatch_names_both_versions()
    {
        //Act
        string message = WgpuLibrary.DescribeVersionMismatch("/x/libCodeBrixSkia.so", 7);

        //Assert
        message.Should().Contain("contract version 7");
        message.Should().Contain("contract version 5");
    }

    [Fact]
    public void NativeFileName_matches_the_platform()
    {
        //Arrange
        string expected = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "CodeBrixSkia.dll"
            : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "libCodeBrixSkia.dylib"
            : "libCodeBrixSkia.so";

        //Act
        string name = WgpuLibrary.NativeFileName;

        //Assert
        name.Should().Be(expected);
    }

    [Theory]
    [InlineData("CodeBrixSkia", "libCodeBrixSkia.so")]
    [InlineData("codebrix_harfbuzz", "libcodebrix_harfbuzz.so")]
    public void NativeFileNameOf_names_both_native_libraries_on_linux(string libraryName, string expected)
    {
        //Arrange
        Assert.SkipUnless(RuntimeInformation.IsOSPlatform(OSPlatform.Linux), "Linux file names.");

        //Act
        string name = WgpuLibrary.NativeFileNameOf(libraryName);

        //Assert
        name.Should().Be(expected);
    }

    [Fact]
    public void EnsureLoaded_marks_the_library_loaded()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        WgpuLibrary.EnsureLoaded();

        //Assert
        WgpuLibrary.IsLoaded.Should().BeTrue();
    }

    [Fact]
    public void LibraryName_is_the_import_name()
        => WebGpu.LibraryName.Should().Be("CodeBrixSkia");

    [Fact]
    public void LibraryName_is_the_skia_library_name()
        => WgpuLibrary.LibraryName.Should().Be(GraphicsCoreNativeLibraries.SkiaLibraryName);
}
