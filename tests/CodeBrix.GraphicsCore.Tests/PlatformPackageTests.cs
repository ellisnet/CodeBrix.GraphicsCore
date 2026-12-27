using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using CodeBrix.GraphicsCore.LinuxArm64;
using CodeBrix.GraphicsCore.LinuxRiscv64;
using CodeBrix.GraphicsCore.LinuxX64;
using CodeBrix.GraphicsCore.MacOSArm64;
using CodeBrix.GraphicsCore.MacOSX64;
using CodeBrix.GraphicsCore.WindowsArm64;
using CodeBrix.GraphicsCore.WindowsX64;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>Opens the packages produced by the same build as these tests and checks what they carry and depend on.</summary>
public class PlatformPackageTests
{
    private const string MainPackageId = "CodeBrix.GraphicsCore.ApacheLicenseForever";

    private static ZipArchive OpenPackageOf(Type type)
    {
        string name = type.Assembly.GetName().Name;
        Version version = type.Assembly.GetName().Version;
        string normalized = version.Revision > 0 ? version.ToString() : version.ToString(3);
        string configuration = AppContext.BaseDirectory.Replace('\\', '/').Contains("/bin/Release/", StringComparison.Ordinal) ? "Release" : "Debug";
        DirectoryInfo root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "CodeBrix.GraphicsCore.slnx"))) root = root.Parent;
        string package = Path.Combine(root?.FullName ?? "", "src", name, "bin", configuration, name + ".ApacheLicenseForever." + normalized + ".nupkg");
        Assert.True(File.Exists(package), "The build should have packed " + package + ".");
        return ZipFile.OpenRead(package);
    }

    private static string[] LibrariesOf(ZipArchive package) =>
        package.Entries.Select(entry => entry.FullName).Where(name => name.StartsWith("lib/", StringComparison.Ordinal)).ToArray();

    private static string[] DependenciesOf(ZipArchive package)
    {
        using Stream stream = package.Entries.Single(entry => entry.FullName.EndsWith(".nuspec", StringComparison.Ordinal)).Open();
        return XDocument.Load(stream).Descendants().Where(element => element.Name.LocalName == "dependency")
            .Select(element => (string)element.Attribute("id")).ToArray();
    }

    [Theory]
    [InlineData(typeof(LinuxArm64Runtime))]
    [InlineData(typeof(LinuxRiscv64Runtime))]
    [InlineData(typeof(LinuxX64Runtime))]
    [InlineData(typeof(MacOSArm64Runtime))]
    [InlineData(typeof(MacOSX64Runtime))]
    [InlineData(typeof(WindowsArm64Runtime))]
    [InlineData(typeof(WindowsX64Runtime))]
    public void platform_package_carries_the_desktop_library_and_does_not_depend_on_it(Type runtime)
    {
        //Arrange
        string name = runtime.Assembly.GetName().Name;

        //Act
        using ZipArchive package = OpenPackageOf(runtime);

        //Assert
        LibrariesOf(package).Should().BeEquivalentTo(new[]
        {
            "lib/net10.0/" + name + ".dll", "lib/net10.0/" + name + ".xml", "lib/net10.0/CodeBrix.GraphicsCore.Desktop.dll",
        });
        DependenciesOf(package).Should().BeEquivalentTo(new[] { MainPackageId, "CodeBrix.Sdl3.ZlibLicenseForever" });
    }

    [Fact]
    public void main_package_has_one_assembly_and_no_dependencies()
    {
        //Act
        using ZipArchive package = OpenPackageOf(typeof(GraphicsCoreNativeLibraries));

        //Assert
        LibrariesOf(package).Should().BeEquivalentTo(new[] { "lib/net10.0/CodeBrix.GraphicsCore.dll", "lib/net10.0/CodeBrix.GraphicsCore.xml" });
        package.Entries.Should().NotContain(entry => entry.FullName.StartsWith("runtimes/", StringComparison.Ordinal));
        DependenciesOf(package).Should().BeEmpty();
    }

    // Who builds for a desktop reads no more of Android than which package to add there. That one has documents of its own.
    [Theory]
    [InlineData(typeof(GraphicsCoreNativeLibraries))]
    [InlineData(typeof(LinuxArm64Runtime))]
    [InlineData(typeof(LinuxRiscv64Runtime))]
    [InlineData(typeof(LinuxX64Runtime))]
    [InlineData(typeof(MacOSArm64Runtime))]
    [InlineData(typeof(MacOSX64Runtime))]
    [InlineData(typeof(WindowsArm64Runtime))]
    [InlineData(typeof(WindowsX64Runtime))]
    public void documents_of_a_desktop_package_only_name_the_package_for_Android(Type type)
    {
        //Arrange
        using ZipArchive package = OpenPackageOf(type);
        ZipArchiveEntry[] documents = package.Entries.Where(entry => entry.FullName is "README.md" or "AGENT-README.txt" || entry.FullName.EndsWith(".nuspec", StringComparison.Ordinal)).ToArray();

        //Act
        (string Document, string Line)[] mentioning = documents
            .SelectMany(document => TextOf(document).Split('\n').Where(line => line.Contains("Android", StringComparison.OrdinalIgnoreCase)).Select(line => (document.FullName, line))).ToArray();

        //Assert
        documents.Should().HaveCount(3);
        mentioning.Select(mention => mention.Document).Should().BeEquivalentTo("README.md", "AGENT-README.txt");
        mentioning.Should().OnlyContain(mention => mention.Line.Contains("CodeBrix.GraphicsCore.Android.ApacheLicenseForever"));
    }

    private static string TextOf(ZipArchiveEntry entry)
    {
        using StreamReader reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }
}
