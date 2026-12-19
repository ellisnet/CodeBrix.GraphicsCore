using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.WebGpu.Native.Interop;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Whether the native CodeBrixSkia library can be expected in the test output. A runtime identifier with a platform
/// package (linux-x64) has its natives committed in the repository, so a missing or unloadable library FAILS the tests
/// that need it; on a runtime identifier without a platform package those tests skip.
/// </summary>
internal static class NativeLibraryPresence
{
    /// <summary>The message of every test that fails because the native library is missing.</summary>
    public const string AbsentReason = "The native CodeBrixSkia library is not in the test output; it ships in CodeBrix.GraphicsCore.LinuxX64 (src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/).";

    /// <summary>The reason given by every test that skips because no platform package exists for this runtime.</summary>
    public const string NoPlatformReason = "CodeBrix.GraphicsCore has no platform package (and so no native library) for this runtime identifier yet.";

    /// <summary>True when this runtime identifier has a platform package, so its native library must be present.</summary>
    public static bool PlatformHasNatives =>
        GraphicsCoreNativeLibraries.GetPlatformPackageId(GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier) != null;

    /// <summary>True when the native library file is at one of the paths the loader probes.</summary>
    public static bool IsPresent =>
        WgpuLibrary.EnumerateProbePaths(WgpuLibrary.BaseDirectories(), GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier, WgpuLibrary.NativeFileName).Any(File.Exists);

    /// <summary>Skips the calling test on a runtime without a platform package; fails it when the native library is missing.</summary>
    public static void RequireNative()
    {
        Assert.SkipUnless(PlatformHasNatives, NoPlatformReason);
        if (!IsPresent) Assert.Fail(AbsentReason);
    }
}
