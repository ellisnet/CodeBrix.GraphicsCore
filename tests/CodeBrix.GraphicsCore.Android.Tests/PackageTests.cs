using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>What the package of CodeBrix.GraphicsCore.Android depends on, and what its guide says, read from the project's own files.</summary>
public class PackageTests
{
    private static readonly string Folder = Path.Combine(RepositoryFiles.Root, "src", "CodeBrix.GraphicsCore.Android");

    private static readonly XDocument Project = XDocument.Load(Path.Combine(Folder, "CodeBrix.GraphicsCore.Android.csproj"));

    // The guide in one line, so that a line break in the middle of a sentence does not matter.
    private static readonly string Guide = string.Join(' ', File.ReadAllText(Path.Combine(Folder, "AGENT-README.txt")).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));

    // The members through which an application meets an operation of the not-supported list, where the operation is not one itself.
    private static readonly Dictionary<string, string> Members = new Dictionary<string, string>
    {
        ["sk_graphite_mtl_backend_texture_new"] = "GfxGpuBackendTexture.CreateMetal",
        ["sk_graphite_context_make_metal"] = "GfxGpuContext.CreateMetal",
        ["sk_graphite_recorder_perform_deferred_cleanup"] = "GfxGpuRecorder.PerformDeferredCleanup",
        ["sk_graphite_recorder_get_current_budgeted_bytes"] = "GfxGpuRecorder.CurrentBudgetedBytes",
    };

    private static string[] IncludesOf(string item) => Project.Descendants(item).Select(element => (string)element.Attribute("Include")).ToArray();

    [Fact]
    public void the_package_depends_on_the_main_package_and_the_libraries_that_do_the_work()
    {
        //Assert
        IncludesOf("PackageReference").Should().BeEquivalentTo(new[] { "CodeBrix.WebGpu.Native.MitLicenseForever", "HarfBuzzSharp", "SkiaSharp", "SkiaSharp.Skottie" });
        IncludesOf("ProjectReference").Select(path => path.Replace('\\', '/')).Should().Equal("../CodeBrix.GraphicsCore/CodeBrix.GraphicsCore.csproj");
    }

    [Fact]
    public void these_tests_run_with_the_versions_of_the_package()
    {
        //Arrange
        XDocument tests = XDocument.Load(Path.Combine(RepositoryFiles.Root, "tests", "CodeBrix.GraphicsCore.Android.Tests", "CodeBrix.GraphicsCore.Android.Tests.csproj"));
        Dictionary<string, string> tested = tests.Descendants("PackageReference").ToDictionary(element => (string)element.Attribute("Include"), element => (string)element.Attribute("Version"));

        //Act
        string[] different = Project.Descendants("PackageReference").Where(element => tested[(string)element.Attribute("Include")] != (string)element.Attribute("Version"))
            .Select(element => (string)element.Attribute("Include")).ToArray();

        //Assert
        different.Should().BeEmpty();
    }

    [Fact]
    public void the_guide_names_every_operation_that_is_not_supported()
    {
        //Arrange
        const BindingFlags declared = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        Type[] libraries = { typeof(AndroidSkiaApi), typeof(AndroidHarfBuzzApi), typeof(AndroidSkottieApi), typeof(AndroidSceneGraphApi), typeof(AndroidResourcesApi), typeof(AndroidWebGpu) };
        string[] operations = libraries.SelectMany(library => library.GetMethods(declared))
            .Where(method => method.GetCustomAttribute<NotOnAndroidAttribute>() is { Reason: not NotOnAndroid.NeverCalled }).Select(method => method.Name).ToArray();

        //Act
        string[] missing = operations.Where(operation => !Guide.Contains(Members.GetValueOrDefault(operation, operation), StringComparison.Ordinal)).ToArray();

        //Assert
        operations.Should().Contain(Members.Keys);
        missing.Should().BeEmpty();
    }

    [Fact]
    public void the_guide_names_every_format_that_can_be_shared()
    {
        //Arrange
        string formats = SharedGpuDevice.SharedTextureRules[(SharedGpuDevice.SharedTextureRules.IndexOf("the format ", StringComparison.Ordinal) + "the format ".Length)..].Replace(" or ", ", ");

        //Assert
        Guide.Should().Contain(formats);
    }
}
