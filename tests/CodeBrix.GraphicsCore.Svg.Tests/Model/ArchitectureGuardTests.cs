using System;
using System.IO;
using System.Linq;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class ArchitectureGuardTests
{
    [Fact]
    public void production_code_does_not_reference_drawable_namespace()
    {
        //Arrange
        var repoRoot = FindRepoRoot();
        var srcRoot = Path.Combine(repoRoot, "src", "CodeBrix.GraphicsCore.Svg");

        //Act
        var offenders = Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(repoRoot, path).Replace('\\', '/'))
            .Where(static relativePath => !relativePath.StartsWith("src/CodeBrix.GraphicsCore.Svg/Model/Drawables/", StringComparison.Ordinal))
            .Where(relativePath =>
            {
                var fullPath = Path.Combine(repoRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
                var content = File.ReadAllText(fullPath);
                return content.Contains("CodeBrix.GraphicsCore.Svg.Model.Drawables", StringComparison.Ordinal);
            })
            .OrderBy(static relativePath => relativePath, StringComparer.Ordinal)
            .ToArray();

        //Assert
        (offenders.Length == 0).Should().BeTrue("Unexpected production references to CodeBrix.GraphicsCore.Svg.Model.Drawables were found: "
            + string.Join(", ", offenders));
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CodeBrix.GraphicsCore.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the CodeBrix.GraphicsCore repository root.");
    }
}
