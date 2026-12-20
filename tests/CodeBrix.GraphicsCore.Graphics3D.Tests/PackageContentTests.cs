using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>Opens the Graphics3D package produced by the same build as the library under test and checks its contents and dependencies.</summary>
public class PackageContentTests
{
    private const string PackageId = "CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever";

    private static string Configuration =>
        AppContext.BaseDirectory.Replace('\\', '/').Contains("/bin/Release/", StringComparison.Ordinal) ? "Release" : "Debug";

    private static string RepositoryRoot()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "CodeBrix.GraphicsCore.slnx"))) directory = directory.Parent;
        return directory?.FullName;
    }

    private static readonly Assembly Library = typeof(GraphicsContext).Assembly;

    /// <summary>The path of the nupkg the build of the library under test produced: bin/&lt;configuration&gt;/ and the library's own version, in NuGet's normalized form (a zero revision is dropped).</summary>
    private static string PackageUnderTest()
    {
        Version version = Library.GetName().Version;
        string normalized = version.Revision > 0 ? version.ToString() : version.ToString(3);
        string root = RepositoryRoot();
        string package = root == null ? null : Path.Combine(root, "src", "CodeBrix.GraphicsCore.Graphics3D", "bin", Configuration, PackageId + "." + normalized + ".nupkg");
        Assert.True(package != null && File.Exists(package), "The build of the Graphics3D library should have packed " + (package ?? PackageId + ".<version>.nupkg") + ".");
        return package;
    }

    private static XDocument Nuspec(ZipArchive zip)
    {
        using Stream stream = zip.Entries.Single(entry => entry.FullName.EndsWith(".nuspec", StringComparison.Ordinal)).Open();
        return XDocument.Load(stream);
    }

    [Fact]
    public void package_contains_the_assembly_and_its_own_documents()
    {
        //Arrange
        string package = PackageUnderTest();

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        string[] entries = zip.Entries.Select(entry => entry.FullName).ToArray();
        using StreamReader readme = new StreamReader(zip.GetEntry("README.md").Open());
        string readmeText = readme.ReadToEnd();

        //Assert
        entries.Should().Contain(new[]
        {
            "lib/net10.0/CodeBrix.GraphicsCore.Graphics3D.dll",
            "lib/net10.0/CodeBrix.GraphicsCore.Graphics3D.xml",
            "README.md",
            "AGENT-README.txt",
            "THIRD-PARTY-NOTICES.txt",
            "icon-codebrix-128.png",
        });
        entries.Should().NotContain(name => name.StartsWith("runtimes/", StringComparison.Ordinal));
        readmeText.Should().StartWith("# CodeBrix.GraphicsCore.Graphics3D");
    }

    [Fact]
    public void package_carries_no_font_files()
    {
        //Arrange - the text tests carry OFL fonts; none of them may ship in the package
        string package = PackageUnderTest();
        string[] fontExtensions = { ".ttf", ".otf", ".ttc", ".woff", ".woff2" };

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        string[] entries = zip.Entries.Select(entry => entry.FullName).ToArray();

        //Assert
        entries.Should().NotContain(name => fontExtensions.Any(extension => name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)));
        entries.Should().NotContain(name => Path.GetFileName(name).StartsWith("OFL", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void package_depends_on_graphicscore_imaging_and_gltf2_only()
    {
        //Arrange
        string package = PackageUnderTest();

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        var dependencies = Nuspec(zip).Descendants().Where(element => element.Name.LocalName == "dependency")
            .Select(element => new { Id = (string)element.Attribute("id"), Version = (string)element.Attribute("version") })
            .ToArray();

        //Assert
        dependencies.Select(dependency => dependency.Id).Should().BeEquivalentTo(new[] { "CodeBrix.GraphicsCore.ApacheLicenseForever", "CodeBrix.Imaging.ApacheLicenseForever", "CodeBrix.Graphics3D.Gltf2.MitLicenseForever" });
        dependencies.Single(dependency => dependency.Id == "CodeBrix.Imaging.ApacheLicenseForever").Version.Should().Be("1.0.354.1340");
        dependencies.Single(dependency => dependency.Id == "CodeBrix.Graphics3D.Gltf2.MitLicenseForever").Version.Should().Be("1.0.340.1047");
    }

    [Fact]
    public void package_contains_nothing_but_the_assembly_the_documents()
    {
        //Arrange
        string package = PackageUnderTest();
        string[] expected =
        {
            "_rels/.rels", "[Content_Types].xml", PackageId + ".nuspec",
            "lib/net10.0/CodeBrix.GraphicsCore.Graphics3D.dll", "lib/net10.0/CodeBrix.GraphicsCore.Graphics3D.xml",
            "README.md", "AGENT-README.txt", "THIRD-PARTY-NOTICES.txt", "icon-codebrix-128.png",
        };

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        string[] unexpected = zip.Entries.Select(entry => entry.FullName)
            .Where(name => !expected.Contains(name, StringComparer.Ordinal)
                && !name.StartsWith("package/services/metadata/core-properties/", StringComparison.Ordinal))
            .ToArray();

        //Assert
        unexpected.Should().BeEmpty();
    }

    [Fact]
    public void package_documents_are_the_packages_own_files()
    {
        //Arrange
        string package = PackageUnderTest();
        string root = RepositoryRoot();
        (string Packed, string Source)[] documents =
        {
            ("README.md", "src/CodeBrix.GraphicsCore.Graphics3D/README.md"),
            ("AGENT-README.txt", "src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt"),
            ("THIRD-PARTY-NOTICES.txt", "THIRD-PARTY-NOTICES.txt"),
            ("icon-codebrix-128.png", "icon-codebrix-128.png"),
        };

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        string[] different = documents.Where(document =>
        {
            using Stream stream = zip.GetEntry(document.Packed).Open();
            using MemoryStream copy = new MemoryStream();
            stream.CopyTo(copy);
            return !copy.ToArray().AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root, document.Source)));
        }).Select(document => document.Packed).ToArray();

        //Assert
        different.Should().BeEmpty();
    }

    [Fact]
    public void package_metadata_is_complete()
    {
        //Arrange
        string package = PackageUnderTest();

        //Act
        using ZipArchive zip = ZipFile.OpenRead(package);
        XDocument nuspec = Nuspec(zip);
        string Value(string name) => nuspec.Descendants().FirstOrDefault(element => element.Name.LocalName == name)?.Value;
        XElement license = nuspec.Descendants().Single(element => element.Name.LocalName == "license");
        XElement repository = nuspec.Descendants().Single(element => element.Name.LocalName == "repository");

        //Assert
        Value("id").Should().Be(PackageId);
        Regex.IsMatch(Value("version"), @"^1\.\d+\.\d{1,3}\.\d{1,4}$").Should().BeTrue();
        ((string)license.Attribute("type")).Should().Be("expression");
        license.Value.Should().Be("Apache-2.0 AND BSD-3-Clause");
        Value("icon").Should().Be("icon-codebrix-128.png");
        Value("readme").Should().Be("README.md");
        Value("projectUrl").Should().Be("https://github.com/ellisnet/CodeBrix.GraphicsCore");
        ((string)repository.Attribute("url")).Should().Be("https://github.com/ellisnet/CodeBrix.GraphicsCore");
        Value("authors").Should().Be("Jeremy Ellis");
        Value("description").Should().NotBeNullOrWhiteSpace();
    }
}
