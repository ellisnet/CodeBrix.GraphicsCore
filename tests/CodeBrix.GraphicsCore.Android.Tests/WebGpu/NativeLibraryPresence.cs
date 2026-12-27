namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// What the main library's tests with a GPU device ask before they start. Here the native library is the one of
/// CodeBrix.WebGpu.Native, which comes with that package, so a test that cannot load it fails.
/// </summary>
internal static class NativeLibraryPresence
{
    /// <summary>The message for a runtime identifier without a native library.</summary>
    public const string NoPlatformReason = "CodeBrix.WebGpu.Native has no native library for this runtime identifier.";

    /// <summary>True: the package has natives for all systems the tests run on.</summary>
    public static bool PlatformHasNatives => true;

    /// <summary>Checks nothing; the first call that needs the library loads it.</summary>
    public static void RequireNative()
    {
    }
}
