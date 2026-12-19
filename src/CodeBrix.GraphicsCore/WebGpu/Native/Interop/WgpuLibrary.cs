using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Interop;

/// <summary>
/// Finds and loads the native CodeBrixSkia library (the GPU renderer and WebGPU implementation), and checks that
/// the one it found speaks the contract this binding was generated from.
/// </summary>
/// <remarks>
/// <para>
/// The native libraries are not in the CodeBrix.GraphicsCore package: each platform package (for example
/// <c>CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever</c>) carries them in the standard NuGet
/// <c>runtimes/&lt;rid&gt;/native/</c> layout. When an application publishes for one runtime identifier, the build
/// system copies the right one beside the application and the operating system finds it without help. When an
/// application runs without a runtime identifier the natives can stay in their <c>runtimes/&lt;rid&gt;/native/</c>
/// folders, where nothing looks. The resolver installed here does.
/// </para>
/// <para>
/// The resolver is the one DllImportResolver of the CodeBrix.GraphicsCore assembly (an assembly can have only
/// one). It resolves both native libraries of the assembly - <c>CodeBrixSkia</c> and <c>codebrix_harfbuzz</c> -
/// and leaves every other name to the runtime.
/// </para>
/// <para>
/// If nothing can be loaded, the exception lists every path that was tried and names the platform package to add.
/// </para>
/// </remarks>
internal static class WgpuLibrary
{
    /// <summary>The name the <c>LibraryImport</c> declarations ask for.</summary>
    public const string LibraryName = GraphicsCoreNativeLibraries.SkiaLibraryName;

    private static readonly object Gate = new object();
    private static readonly Dictionary<string, IntPtr> OtherHandles = new Dictionary<string, IntPtr>(StringComparer.Ordinal);

    private static IntPtr handle;
    private static string loadedPath;
    private static bool resolverInstalled;
    private static bool verified;

    /// <summary>The full path of the native library that was loaded, once one has been.</summary>
    public static string LoadedPath
    {
        get
        {
            lock (Gate) return loadedPath;
        }
    }

    /// <summary>The operating-system handle of the loaded native library, or zero before it has been loaded.</summary>
    public static IntPtr Handle
    {
        get
        {
            lock (Gate) return handle;
        }
    }

    /// <summary>True once the native library has been loaded and its contract version accepted.</summary>
    public static bool IsLoaded
    {
        get
        {
            lock (Gate) return handle != IntPtr.Zero && verified;
        }
    }

    /// <summary>The runtime identifier folder this platform's native library lives in.</summary>
    /// <exception cref="WgpuException">No platform package carries a native for the current platform.</exception>
    public static string RuntimeIdentifier
    {
        get
        {
            string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;
            if (GraphicsCoreNativeLibraries.GetPlatformPackageId(runtimeIdentifier) == null)
            {
                throw new WgpuException(
                    "CodeBrix.GraphicsCore has no platform package with native libraries for " + runtimeIdentifier
                    + " (this process is running on " + RuntimeInformation.OSDescription + " / "
                    + RuntimeInformation.ProcessArchitecture + ").");
            }

            return runtimeIdentifier;
        }
    }

    /// <summary>The file name the native library has on this platform.</summary>
    public static string NativeFileName => NativeFileNameOf(LibraryName);

    /// <summary>The file name a native library of this assembly has on this platform.</summary>
    /// <param name="libraryName">The name the imports ask for (<c>CodeBrixSkia</c> or <c>codebrix_harfbuzz</c>).</param>
    /// <returns>The file name, for example <c>libCodeBrixSkia.so</c> on Linux.</returns>
    public static string NativeFileNameOf(string libraryName)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return libraryName + ".dll";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) return "lib" + libraryName + ".dylib";
        return "lib" + libraryName + ".so";
    }

    /// <summary>Loads the native library if it is not loaded already, and checks its contract version.</summary>
    /// <exception cref="WgpuException">
    /// The library could not be found - the message names the runtime identifier, lists every path that was
    /// tried and names the platform package to add - or it reports a contract version this binding was not
    /// generated from.
    /// </exception>
    public static void EnsureLoaded()
    {
        lock (Gate)
        {
            if (handle != IntPtr.Zero && verified) return;

            InstallResolverNoLock();

            if (handle == IntPtr.Zero)
            {
                IntPtr loaded = LoadNoLock();
                if (loaded == IntPtr.Zero)
                {
                    throw new WgpuException(DescribeLoadFailure(BaseDirectories(), GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier, NativeFileName));
                }
            }
        }

        // Outside the lock: this calls into the native library, which loads through the resolver above.
        uint reportedApi = WebGpu.CodebrixGetApiVersion();
        if (reportedApi != Constants.ApiVersion)
        {
            throw new WgpuException(DescribeVersionMismatch(LoadedPath, reportedApi));
        }

        lock (Gate) verified = true;
    }

    /// <summary>Builds the "wrong contract version" message.</summary>
    /// <param name="path">Where the library was loaded from.</param>
    /// <param name="reportedApi">The contract version it reports.</param>
    /// <returns>The message.</returns>
    internal static string DescribeVersionMismatch(string path, uint reportedApi) =>
        $"The native CodeBrixSkia library at '{path}' reports WebGPU contract version {reportedApi}, but this package "
        + $"was generated from contract version {Constants.ApiVersion}. Use the platform package version that "
        + "matches this CodeBrix.GraphicsCore version.";

    /// <summary>Builds the "nothing could be loaded" message, listing every path that would be tried.</summary>
    /// <param name="baseDirectories">The directories to probe, in order.</param>
    /// <param name="runtimeIdentifier">The runtime identifier folder to look under.</param>
    /// <param name="fileName">The native file name to look for.</param>
    /// <returns>The message.</returns>
    internal static string DescribeLoadFailure(IReadOnlyList<string> baseDirectories, string runtimeIdentifier, string fileName)
    {
        StringBuilder message = new StringBuilder();
        message.Append(GraphicsCoreNativeLibraries.BuildMissingLibraryMessage(
            LibraryName, runtimeIdentifier, "the library was not found in the application's output or on the native library search path"));
        message.Append(Environment.NewLine);
        message.Append("CodeBrix.GraphicsCore looked for '");
        message.Append(fileName);
        message.Append("' at:");

        foreach (string candidate in EnumerateProbePaths(baseDirectories, runtimeIdentifier, fileName))
        {
            message.Append(Environment.NewLine);
            message.Append("    ");
            message.Append(candidate);
        }

        message.Append(Environment.NewLine);
        message.Append("    ");
        message.Append(fileName);
        message.Append("  (the operating system's own search path)");
        message.Append(Environment.NewLine);
        message.Append(
            "A platform package places this library under runtimes/" + runtimeIdentifier + "/native/. If the package is "
            + "referenced and the library is still missing, the application was probably published in a way that "
            + "dropped it - a trimmed or single-file publish, or a manual copy of the managed assemblies alone.");
        return message.ToString();
    }

    /// <summary>Lists, in order, every path the loader would try.</summary>
    /// <param name="baseDirectories">The directories to probe.</param>
    /// <param name="runtimeIdentifier">The runtime identifier folder to look under.</param>
    /// <param name="fileName">The native file name to look for.</param>
    /// <returns>The candidate paths.</returns>
    internal static IReadOnlyList<string> EnumerateProbePaths(IReadOnlyList<string> baseDirectories, string runtimeIdentifier, string fileName)
    {
        List<string> paths = new List<string>();

        foreach (string directory in baseDirectories)
        {
            if (string.IsNullOrEmpty(directory)) continue;
            Add(paths, Path.Combine(directory, "runtimes", runtimeIdentifier, "native", fileName));
            Add(paths, Path.Combine(directory, fileName));
        }

        return paths;
    }

    /// <summary>The directories the loader probes, most likely first.</summary>
    /// <returns>The directories, without duplicates.</returns>
    internal static IReadOnlyList<string> BaseDirectories()
    {
        List<string> directories = new List<string>();
        Add(directories, AppContext.BaseDirectory);

        string assemblyDirectory = null;
        try
        {
            string location = typeof(WgpuLibrary).Assembly.Location;
            if (!string.IsNullOrEmpty(location)) assemblyDirectory = Path.GetDirectoryName(location);
        }
        catch (NotSupportedException)
        {
            // A single-file or in-memory assembly has no location; the base directory is all there is.
        }

        Add(directories, assemblyDirectory);
        return directories;
    }

    /// <summary>Installs the resolver of the CodeBrix.GraphicsCore assembly, without loading anything.</summary>
    /// <remarks>
    /// Called from the static constructor of <see cref="WebGpu" />, so the resolver is in place before any WebGPU
    /// import can run. Code that calls the other native library of the assembly first calls it too.
    /// </remarks>
    public static void EnsureResolverInstalled()
    {
        lock (Gate) InstallResolverNoLock();
    }

    private static void InstallResolverNoLock()
    {
        if (resolverInstalled) return;
        NativeLibrary.SetDllImportResolver(typeof(WgpuLibrary).Assembly, Resolve);
        resolverInstalled = true;
    }

    /// <summary>
    /// Loads one of the assembly's native libraries the same way the import resolver does (probing the
    /// <c>runtimes/&lt;rid&gt;/native/</c> folders first), for <see cref="GraphicsCoreNativeLibraries" />' checks.
    /// Returns <see cref="IntPtr.Zero" /> for a name the resolver does not handle or a library it cannot find.
    /// </summary>
    internal static IntPtr ResolveForCheck(string libraryName) => Resolve(libraryName, typeof(WgpuLibrary).Assembly, null);

    private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (string.Equals(libraryName, LibraryName, StringComparison.Ordinal))
        {
            lock (Gate)
            {
                if (handle != IntPtr.Zero) return handle;
                return LoadNoLock();
            }
        }

        if (string.Equals(libraryName, GraphicsCoreNativeLibraries.HarfBuzzLibraryName, StringComparison.Ordinal))
        {
            lock (Gate)
            {
                if (OtherHandles.TryGetValue(libraryName, out IntPtr existing)) return existing;
                IntPtr found = Probe(libraryName, out _);
                if (found != IntPtr.Zero) OtherHandles[libraryName] = found;
                return found;
            }
        }

        return IntPtr.Zero;
    }

    private static IntPtr LoadNoLock()
    {
        IntPtr found = Probe(LibraryName, out string path);
        if (found == IntPtr.Zero) return IntPtr.Zero;

        handle = found;
        loadedPath = path;
        return found;
    }

    private static IntPtr Probe(string libraryName, out string path)
    {
        string fileName = NativeFileNameOf(libraryName);
        string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;

        // Android loads the library the APK carries by name; there is no runtimes/ folder on the device.
        if (!OperatingSystem.IsAndroid())
        {
            foreach (string candidate in EnumerateProbePaths(BaseDirectories(), runtimeIdentifier, fileName))
            {
                if (!File.Exists(candidate)) continue;
                if (!NativeLibrary.TryLoad(candidate, out IntPtr found)) continue;

                path = candidate;
                return found;
            }
        }

        if (NativeLibrary.TryLoad(libraryName, typeof(WgpuLibrary).Assembly, null, out IntPtr system))
        {
            path = fileName + " (operating-system search path)";
            return system;
        }

        path = null;
        return IntPtr.Zero;
    }

    private static void Add(List<string> target, string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        foreach (string existing in target)
        {
            if (string.Equals(existing, value, StringComparison.Ordinal)) return;
        }

        target.Add(value);
    }
}
