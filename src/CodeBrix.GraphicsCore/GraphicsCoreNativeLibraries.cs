using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore;

/// <summary>
/// Names of the native libraries CodeBrix.GraphicsCore calls, the platform packages that carry them, and a check
/// that they can be loaded.
/// </summary>
/// <remarks>
/// The native libraries are not in this package. Each platform has its own package (for example
/// <c>CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever</c>) that an application adds for every platform it runs
/// on. Without it the application still compiles, and the first call into a native library fails;
/// <see cref="EnsureAvailable" /> turns that failure into a <see cref="GraphicsCoreNativeLibraryException" /> that
/// names the package to add.
/// </remarks>
public static class GraphicsCoreNativeLibraries
{
    /// <summary>
    /// The name the library loads the renderer and WebGPU native library by: <c>CodeBrixSkia</c>
    /// (<c>libCodeBrixSkia.so</c> on Linux, <c>libCodeBrixSkia.dylib</c> on macOS, <c>CodeBrixSkia.dll</c> on Windows).
    /// </summary>
    public const string SkiaLibraryName = "CodeBrixSkia";

    /// <summary>
    /// The name the library loads the text-shaping native library by: <c>codebrix_harfbuzz</c>
    /// (<c>libcodebrix_harfbuzz.so</c> on Linux, <c>libcodebrix_harfbuzz.dylib</c> on macOS, <c>codebrix_harfbuzz.dll</c>
    /// on Windows).
    /// </summary>
    public const string HarfBuzzLibraryName = "codebrix_harfbuzz";

    private static readonly IReadOnlyDictionary<string, string> PlatformPackages = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["linux-x64"] = "CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever",
        ["linux-arm64"] = "CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever",
        ["linux-riscv64"] = "CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever",
        ["osx-arm64"] = "CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever",
        ["osx-x64"] = "CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever",
        ["win-x64"] = "CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever",
        ["win-arm64"] = "CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever",
        ["android-arm64"] = "CodeBrix.GraphicsCore.Android.ApacheLicenseForever",
        ["android-x64"] = "CodeBrix.GraphicsCore.Android.ApacheLicenseForever",
    };

    private static readonly object LoadLock = new object();
    private static readonly Dictionary<string, string> LoadFailures = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly HashSet<string> Loaded = new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// The portable runtime identifier of the running process, such as <c>linux-x64</c> or <c>win-arm64</c>.
    /// </summary>
    public static string CurrentRuntimeIdentifier { get; } = BuildRuntimeIdentifier(GetOperatingSystemPart(), RuntimeInformation.ProcessArchitecture);

    /// <summary>
    /// Returns the NuGet package ID of the platform package that carries the native libraries for a runtime
    /// identifier, or <see langword="null" /> when no platform package exists for it yet.
    /// </summary>
    /// <param name="runtimeIdentifier">A portable runtime identifier, such as <c>linux-x64</c>.</param>
    /// <returns>The package ID, or <see langword="null" />.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="runtimeIdentifier" /> is <see langword="null" />.</exception>
    public static string GetPlatformPackageId(string runtimeIdentifier)
    {
        ArgumentNullException.ThrowIfNull(runtimeIdentifier);
        return PlatformPackages.TryGetValue(runtimeIdentifier, out string packageId) ? packageId : null;
    }

    /// <summary>
    /// Gets whether both native libraries can be loaded in this process.
    /// </summary>
    public static bool IsAvailable => TryLoad(SkiaLibraryName, out _) && TryLoad(HarfBuzzLibraryName, out _);

    /// <summary>
    /// Loads both native libraries, or throws an exception that explains which platform package is missing or that its
    /// version does not fit this assembly.
    /// </summary>
    /// <exception cref="GraphicsCoreNativeLibraryException">A native library could not be loaded.</exception>
    public static void EnsureAvailable()
    {
        EnsureLoaded(SkiaLibraryName);
        EnsureLoaded(HarfBuzzLibraryName);
    }

    internal static void EnsureLoaded(string libraryName)
    {
        if (!TryLoad(libraryName, out string reason))
        {
            throw new GraphicsCoreNativeLibraryException(libraryName, CurrentRuntimeIdentifier, BuildMissingLibraryMessage(libraryName, CurrentRuntimeIdentifier, reason));
        }
    }

    internal static bool TryLoad(string libraryName, out string reason)
    {
        lock (LoadLock)
        {
            if (Loaded.Contains(libraryName))
            {
                reason = null;
                return true;
            }

            if (LoadFailures.TryGetValue(libraryName, out reason))
            {
                return false;
            }

            NativeBackend backend = NativeBackend.Current;
            if (backend == null)
            {
                reason = NativeBackend.MissingReason;
            }
            else if (backend.TryLoadLibrary(libraryName, out reason))
            {
                Loaded.Add(libraryName);
                return true;
            }

            LoadFailures[libraryName] = reason;
            return false;
        }
    }

    internal static string BuildMissingLibraryMessage(string libraryName, string runtimeIdentifier, string reason)
    {
        // Nothing is missing then, and adding the package would not help.
        if (NativeBackend.VersionMismatch != null) return NativeBackend.VersionMismatch;

        string packageId = GetPlatformPackageId(runtimeIdentifier);
        string advice = packageId != null
            ? "Add the platform package " + packageId + " to the application."
            : "CodeBrix.GraphicsCore has no platform package for " + runtimeIdentifier + " yet.";
        // The library names are those of the desktop packages. No file of such a name belongs in an Android application.
        string problem = runtimeIdentifier.StartsWith("android-", StringComparison.Ordinal)
            ? "CodeBrix.GraphicsCore cannot work on "
            : "CodeBrix.GraphicsCore could not load its native library '" + libraryName + "' on ";
        return problem + runtimeIdentifier + " (" + reason + "). " + advice;
    }

    internal static string BuildRuntimeIdentifier(string operatingSystemPart, Architecture architecture)
    {
        string architecturePart = architecture switch
        {
            Architecture.X64 => "x64",
            Architecture.X86 => "x86",
            Architecture.Arm64 => "arm64",
            Architecture.Arm => "arm",
            Architecture.RiscV64 => "riscv64",
            Architecture.LoongArch64 => "loongarch64",
            _ => architecture.ToString().ToLowerInvariant(),
        };
        return operatingSystemPart + "-" + architecturePart;
    }

    private static string GetOperatingSystemPart()
    {
        if (OperatingSystem.IsAndroid()) return "android";
        if (OperatingSystem.IsWindows()) return "win";
        if (OperatingSystem.IsMacOS()) return "osx";
        if (OperatingSystem.IsLinux()) return "linux";
        return RuntimeInformation.OSDescription.Split(' ')[0].ToLowerInvariant();
    }
}
