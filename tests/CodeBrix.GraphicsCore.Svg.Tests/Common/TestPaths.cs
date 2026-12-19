using System;
using System.IO;

namespace CodeBrix.GraphicsCore.Svg.Tests.Common;

/// <summary>
/// Where the tests find their files, independent of the current directory: the assets copied to the output
/// (Assets/, TestAssets/), the corpora read in place from the test project folder (Externals/, ChromeReference/), and
/// a scratch folder in the output for the images the pixel-comparison tests render.
/// </summary>
internal static class TestPaths
{
    private static readonly Lazy<string> projectDirectory = new Lazy<string>(FindProjectDirectory);

    /// <summary>The test project folder (the one holding CodeBrix.GraphicsCore.Svg.Tests.csproj).</summary>
    public static string ProjectDirectory => projectDirectory.Value;

    /// <summary>A path under the copied Assets folder in the test output.</summary>
    /// <param name="parts">The path parts below Assets.</param>
    /// <returns>The full path.</returns>
    public static string Asset(params string[] parts) => Path.Combine(AppContext.BaseDirectory, "Assets", Path.Combine(parts));

    /// <summary>A path under Externals in the test project folder.</summary>
    /// <param name="parts">The path parts below Externals.</param>
    /// <returns>The full path.</returns>
    public static string External(params string[] parts) => Path.Combine(ProjectDirectory, "Externals", Path.Combine(parts));

    /// <summary>A path under ChromeReference in the test project folder.</summary>
    /// <param name="parts">The path parts below ChromeReference.</param>
    /// <returns>The full path.</returns>
    public static string ChromeReference(params string[] parts) => Path.Combine(ProjectDirectory, "ChromeReference", Path.Combine(parts));

    /// <summary>A path in the scratch folder for rendered images (created on demand, in the test output).</summary>
    /// <param name="name">The file name.</param>
    /// <returns>The full path.</returns>
    public static string Actual(string name)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Actual");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, name);
    }

    private static string FindProjectDirectory()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CodeBrix.GraphicsCore.Svg.Tests.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the CodeBrix.GraphicsCore.Svg.Tests project folder above " + AppContext.BaseDirectory);
    }
}
