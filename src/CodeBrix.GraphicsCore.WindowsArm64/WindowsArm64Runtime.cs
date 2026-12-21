namespace CodeBrix.GraphicsCore.WindowsArm64;

/// <summary>
/// Names of the Windows arm64 runtime this package targets and of the native libraries it carries.
/// </summary>
/// <remarks>
/// The package places the native libraries in the standard NuGet <c>runtimes/win-arm64/native/</c> folder, each with
/// its licence text beside it, so NuGet copies them into the output of an application that runs on Windows arm64:
/// under <c>runtimes/win-arm64/native/</c> in a build for any runtime, directly into the output folder in a build or
/// publish for <c>win-arm64</c>.
/// </remarks>
public static class WindowsArm64Runtime
{
    /// <summary>
    /// The .NET runtime identifier of the platform this package supports: <c>win-arm64</c>.
    /// </summary>
    public const string RuntimeIdentifier = "win-arm64";

    /// <summary>
    /// The file name of the renderer and WebGPU native library: <c>CodeBrixSkia.dll</c>.
    /// </summary>
    public const string SkiaLibraryFileName = "CodeBrixSkia.dll";

    /// <summary>
    /// The file name of the licence text beside the renderer and WebGPU native library:
    /// <c>LICENSE-CodeBrixSkia.txt</c>. It covers the library and the third-party code compiled into it.
    /// </summary>
    public const string SkiaLibraryLicenseFileName = "LICENSE-CodeBrixSkia.txt";

    /// <summary>
    /// The file name of the text-shaping native library: <c>codebrix_harfbuzz.dll</c>.
    /// </summary>
    public const string HarfBuzzLibraryFileName = "codebrix_harfbuzz.dll";

    /// <summary>
    /// The file name of the licence text beside the text-shaping native library:
    /// <c>LICENSE-CodeBrixHarfBuzz.txt</c>.
    /// </summary>
    public const string HarfBuzzLibraryLicenseFileName = "LICENSE-CodeBrixHarfBuzz.txt";
}
