using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class GraphicsCoreNativeLibrariesTests
{
    [Fact]
    public void SkiaLibraryName_is_codebrix_named()
        => GraphicsCoreNativeLibraries.SkiaLibraryName.Should().Be("CodeBrixSkia");

    [Fact]
    public void HarfBuzzLibraryName_is_codebrix_named()
        => GraphicsCoreNativeLibraries.HarfBuzzLibraryName.Should().Be("codebrix_harfbuzz");

    [Theory]
    [InlineData("linux-x64", "CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever")]
    [InlineData("linux-arm64", "CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever")]
    [InlineData("linux-riscv64", "CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever")]
    [InlineData("osx-arm64", "CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever")]
    [InlineData("osx-x64", "CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever")]
    [InlineData("win-x64", "CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever")]
    [InlineData("win-arm64", "CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever")]
    [InlineData("android-arm64", "CodeBrix.GraphicsCore.Android.ApacheLicenseForever")]
    [InlineData("android-x64", "CodeBrix.GraphicsCore.Android.ApacheLicenseForever")]
    public void GetPlatformPackageId_returns_the_platform_package(string runtimeIdentifier, string packageId)
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(runtimeIdentifier).Should().Be(packageId);

    [Theory]
    [InlineData("win-x86")]
    [InlineData("linux-arm")]
    [InlineData("linux-musl-x64")]
    [InlineData("android-arm")]
    [InlineData("")]
    public void GetPlatformPackageId_returns_null_for_platforms_without_a_package(string runtimeIdentifier)
        => GraphicsCoreNativeLibraries.GetPlatformPackageId(runtimeIdentifier).Should().BeNull();

    [Fact]
    public void GetPlatformPackageId_throws_on_null()
    {
        //Arrange
        Action action = () => GraphicsCoreNativeLibraries.GetPlatformPackageId(null);

        //Act + Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData("linux", Architecture.X64, "linux-x64")]
    [InlineData("linux", Architecture.Arm64, "linux-arm64")]
    [InlineData("linux", Architecture.RiscV64, "linux-riscv64")]
    [InlineData("win", Architecture.X86, "win-x86")]
    [InlineData("osx", Architecture.Arm64, "osx-arm64")]
    public void BuildRuntimeIdentifier_joins_operating_system_and_architecture(string operatingSystem, Architecture architecture, string expected)
        => GraphicsCoreNativeLibraries.BuildRuntimeIdentifier(operatingSystem, architecture).Should().Be(expected);

    [Fact]
    public void CurrentRuntimeIdentifier_matches_the_process()
    {
        //Arrange
        string expectedArchitecture = RuntimeInformation.ProcessArchitecture == Architecture.X64 ? "-x64" : "-";

        //Act
        string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;

        //Assert
        runtimeIdentifier.Should().Contain(expectedArchitecture);
        if (OperatingSystem.IsLinux())
        {
            runtimeIdentifier.Should().StartWith("linux-");
        }
    }

    [Fact]
    public void BuildMissingLibraryMessage_names_the_platform_package()
    {
        //Act
        string message = GraphicsCoreNativeLibraries.BuildMissingLibraryMessage("CodeBrixSkia", "linux-x64", "not found");

        //Assert
        message.Should().Contain("CodeBrixSkia");
        message.Should().Contain("CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever");
        message.Should().Contain("not found");
    }

    [Theory]
    [InlineData("CodeBrixSkia")]
    [InlineData("codebrix_harfbuzz")]
    public void BuildMissingLibraryMessage_names_the_package_and_no_native_library_on_android(string libraryName)
    {
        //Act
        string message = GraphicsCoreNativeLibraries.BuildMissingLibraryMessage(libraryName, "android-arm64", "not found");

        //Assert
        message.Should().Be(
            "CodeBrix.GraphicsCore cannot work on android-arm64 (not found). "
            + "Add the platform package CodeBrix.GraphicsCore.Android.ApacheLicenseForever to the application.");
    }

    [Fact]
    public void BuildMissingLibraryMessage_says_when_no_platform_package_exists()
        => GraphicsCoreNativeLibraries.BuildMissingLibraryMessage("CodeBrixSkia", "linux-musl-x64", "not found").Should().Contain("no platform package for linux-musl-x64");

    [Fact]
    public void TryLoad_reports_a_reason_for_a_missing_library()
    {
        //Act
        bool loaded = GraphicsCoreNativeLibraries.TryLoad("codebrix_no_such_library_for_tests", out string reason);

        //Assert
        loaded.Should().BeFalse();
        reason.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void EnsureLoaded_throws_an_exception_naming_the_library()
    {
        //Arrange
        Action action = () => GraphicsCoreNativeLibraries.EnsureLoaded("codebrix_no_such_library_for_tests");

        //Act + Assert
        GraphicsCoreNativeLibraryException exception = action.Should().Throw<GraphicsCoreNativeLibraryException>().Which;
        exception.LibraryName.Should().Be("codebrix_no_such_library_for_tests");
        exception.RuntimeIdentifier.Should().Be(GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier);
    }
}
