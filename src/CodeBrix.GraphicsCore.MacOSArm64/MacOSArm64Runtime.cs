namespace CodeBrix.GraphicsCore.MacOSArm64;

/// <summary>
/// Names of the macOS arm64 (Apple Silicon) runtime this package targets and of the native libraries it carries.
/// </summary>
/// <remarks>
/// The package places the native libraries in the standard NuGet <c>runtimes/osx-arm64/native/</c> folder, each with
/// its licence text beside it, so NuGet copies them into the output of an application that runs on macOS arm64
/// (Apple Silicon): under <c>runtimes/osx-arm64/native/</c> in a build for any runtime, directly into the output
/// folder in a build or publish for <c>osx-arm64</c>.
/// </remarks>
public static class MacOSArm64Runtime
{
    /// <summary>
    /// The .NET runtime identifier of the platform this package supports: <c>osx-arm64</c>.
    /// </summary>
    public const string RuntimeIdentifier = "osx-arm64";

    /// <summary>
    /// The file name of the renderer and WebGPU native library: <c>libCodeBrixSkia.dylib</c>.
    /// </summary>
    public const string SkiaLibraryFileName = "libCodeBrixSkia.dylib";

    /// <summary>
    /// The file name of the licence text beside the renderer and WebGPU native library:
    /// <c>LICENSE-CodeBrixSkia.txt</c>. It covers the library and the third-party code compiled into it.
    /// </summary>
    public const string SkiaLibraryLicenseFileName = "LICENSE-CodeBrixSkia.txt";

    /// <summary>
    /// The file name of the text-shaping native library: <c>libcodebrix_harfbuzz.dylib</c>.
    /// </summary>
    public const string HarfBuzzLibraryFileName = "libcodebrix_harfbuzz.dylib";

    /// <summary>
    /// The file name of the licence text beside the text-shaping native library:
    /// <c>LICENSE-CodeBrixHarfBuzz.txt</c>.
    /// </summary>
    public const string HarfBuzzLibraryLicenseFileName = "LICENSE-CodeBrixHarfBuzz.txt";
}
