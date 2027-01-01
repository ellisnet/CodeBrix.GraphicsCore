using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore;

/// <summary>
/// What a platform library supplies: every native operation of this assembly, and the loading of the native libraries
/// behind them.
/// </summary>
/// <remarks>
/// <para>
/// This assembly holds no native declarations of its own renderer, text-shaping and WebGPU libraries. Each class that
/// stands for a native API (<see cref="SkiaApi" />, <see cref="HarfBuzzApi" />, <c>WebGpu</c>, ...) passes its calls to
/// one object of the abstract class of the same name with <c>Native</c> in front (<see cref="NativeSkiaApi" />, ...).
/// The platform library overrides the methods; an operation it does not override throws
/// <see cref="PlatformNotSupportedException" />. Calls into the operating system itself (<c>Kernel32.dll</c>, the C
/// library) are not part of this.
/// </para>
/// <para>
/// The platform library arrives with the platform packages. This assembly cannot reference it and finds it by name.
/// </para>
/// <para>
/// NuGet can combine a newer version of this assembly with an older platform package, when another library asks for the
/// newer one. Such a platform library lacks operations, so it is refused; see <see cref="ContractHash" />.
/// </para>
/// </remarks>
internal abstract unsafe class NativeBackend
{
    private static readonly Lazy<(NativeBackend Backend, string VersionMismatch)> Found = new Lazy<(NativeBackend Backend, string VersionMismatch)>(Find);

    private static Func<NativeBackend> createForTests;

    /// <summary>The platform library's object, or null when the application has no platform library that can be used.</summary>
    public static NativeBackend Current => Found.Value.Backend;

    /// <summary>
    /// The complete message about a platform library of another version, or null when there is none. It takes the place
    /// of the message about a missing platform package.
    /// </summary>
    public static string VersionMismatch => Found.Value.VersionMismatch;

    /// <summary>Why nothing can be loaded when <see cref="Current" /> is null.</summary>
    public static string MissingReason => VersionMismatch ??
        "the application has no " + (OperatingSystem.IsAndroid() ? "CodeBrix.GraphicsCore.Android.dll" : "CodeBrix.GraphicsCore.Desktop.dll")
        + ", which comes with the platform package";

    /// <summary>
    /// Returns <see cref="Current" />, or throws the exception that names the platform package to add or says that its
    /// version is another one.
    /// </summary>
    /// <param name="libraryName">The native library the caller needs.</param>
    /// <returns>The platform library's object.</returns>
    /// <exception cref="GraphicsCoreNativeLibraryException">The application has no platform library, or one of another version.</exception>
    public static NativeBackend Require(string libraryName)
    {
        if (Current != null) return Current;
        string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;
        throw new GraphicsCoreNativeLibraryException(
            libraryName, runtimeIdentifier, GraphicsCoreNativeLibraries.BuildMissingLibraryMessage(libraryName, runtimeIdentifier, MissingReason));
    }

    /// <summary>
    /// For tests: takes this platform library instead of the one that belongs to the operating system, so that one of
    /// another system can run on a desktop. Applications cannot reach it.
    /// </summary>
    /// <param name="create">Creates the platform library's object.</param>
    /// <exception cref="InvalidOperationException">The platform library is in use already.</exception>
    public static void UseForTests(Func<NativeBackend> create)
    {
        if (Found.IsValueCreated) throw new InvalidOperationException("The platform library is chosen already. Call this before anything else.");
        createForTests = create;
    }

    /// <summary>The exception of an operation the platform library does not override.</summary>
    /// <param name="operation">The operation's name.</param>
    /// <returns>The exception to throw.</returns>
    public static PlatformNotSupportedException NotSupported(string operation) =>
        new PlatformNotSupportedException("CodeBrix.GraphicsCore: the operation " + operation + " is not supported on this platform.");

    /// <summary>
    /// The value of <see cref="NativeLayerContract.Hash" /> the platform library was compiled with. An override returns
    /// that constant itself, so that the compiler puts the value into the platform library.
    /// </summary>
    public abstract ulong ContractHash { get; }

    /// <summary>Creates the drawing operations. Called once, before the first of them; checks the native library.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeSkiaApi CreateSkiaApi();

    /// <summary>Creates the animation operations. Called once, after <see cref="CreateSkiaApi" />.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeSkottieApi CreateSkottieApi();

    /// <summary>Creates the scene-graph operations. Called once, after <see cref="CreateSkiaApi" />.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeSceneGraphApi CreateSceneGraphApi();

    /// <summary>Creates the resource-provider operations. Called once, after <see cref="CreateSkiaApi" />.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeResourcesApi CreateResourcesApi();

    /// <summary>Creates the text-shaping operations. Called once, before the first of them; checks the native library.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeHarfBuzzApi CreateHarfBuzzApi();

    /// <summary>Creates the WebGPU operations. Called once, before the first of them; loads nothing.</summary>
    /// <returns>The operations.</returns>
    public abstract NativeWebGpu CreateWebGpu();

    /// <summary>
    /// Whether the library works with a version of the renderer, for <see cref="GfxSkiaVersion.CheckNativeLibraryCompatible(bool)" />.
    /// Unless overridden, only the milestone the library is built against is accepted: the platform package carries its
    /// own renderer. A platform library whose renderer comes from elsewhere has its own rule.
    /// </summary>
    /// <param name="version">The milestone and increment of the renderer in use.</param>
    /// <param name="throwIfIncompatible">Whether to throw instead of returning false.</param>
    /// <returns>True when the version is supported.</returns>
    /// <exception cref="InvalidOperationException">The version is not supported and <paramref name="throwIfIncompatible" /> is true.</exception>
    public virtual bool CheckSkiaVersion(Version version, bool throwIfIncompatible) =>
        GfxSkiaVersion.CheckNativeLibraryCompatible(GfxSkiaVersion.NativeMinimum, version, throwIfIncompatible);

    /// <summary>Loads a native library, or says why it cannot be loaded.</summary>
    /// <param name="libraryName">One of the names in <see cref="GraphicsCoreNativeLibraries" />.</param>
    /// <param name="reason">Why the library could not be loaded, or null when it was.</param>
    /// <returns>True when the library is loaded.</returns>
    public abstract bool TryLoadLibrary(string libraryName, out string reason);

    /// <summary>Loads the WebGPU library if it is not loaded yet, and checks its contract version.</summary>
    /// <exception cref="WgpuException">The library is missing or has another contract version.</exception>
    public abstract void EnsureWebGpuLoaded();

    /// <summary>Runs code that uses the device's native queue by itself, for <see cref="WebGpu.Native.WebGpu.RunOnNativeQueue" />.</summary>
    /// <param name="device">The device.</param>
    /// <param name="action">The code.</param>
    /// <returns>False, without running it, when the device is lost.</returns>
    public virtual bool RunOnNativeQueue(Device device, Action action) => throw NotSupported(nameof(RunOnNativeQueue));

    /// <summary>Where the WebGPU library was loaded from, or null before it has been.</summary>
    public abstract string WebGpuLibraryPath { get; }

    /// <summary>
    /// The flags the platform's WebGPU engine refuses for a format, which
    /// <see cref="WebGpu.Native.WebGpu.GetTextureFormatFeatures" /> clears, whatever the native library reports.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="hasFeature">Whether the adapter has a feature.</param>
    /// <returns>The flags to clear.</returns>
    public abstract CodebrixTextureFormatFeatureFlags RefusedFormatFeatures(TextureFormat format, Func<FeatureName, bool> hasFeature);

    /// <summary>The export of the platform's WebGPU library that implements a function-table symbol.</summary>
    /// <param name="symbol">The C symbol of the function-table entry.</param>
    /// <returns>The export name.</returns>
    public abstract string ExportName(string symbol);

    /// <summary>What the loaded WebGPU library knows about a function-table symbol.</summary>
    /// <param name="symbol">The C symbol.</param>
    /// <returns>The status; <see cref="CodebrixProcStatus.Unknown" /> for a symbol that is not in the function table.</returns>
    public abstract CodebrixProcStatus GetProcStatus(string symbol);

    /// <summary>Builds the function table for native modules, in memory that is never freed. Called once, after <see cref="EnsureWebGpuLoaded" />.</summary>
    /// <returns>The table.</returns>
    /// <exception cref="WgpuException">The library lacks an export the table needs.</exception>
    public abstract CodebrixProcTable* CreateProcTable();

    // The names are constants passed straight to Type.GetType: that is the form the trimmer understands, so it keeps
    // the class in a trimmed application.
    private static (NativeBackend Backend, string VersionMismatch) Find()
    {
        string assemblyName = OperatingSystem.IsAndroid() ? "CodeBrix.GraphicsCore.Android" : "CodeBrix.GraphicsCore.Desktop";
        try
        {
            NativeBackend backend = createForTests?.Invoke() ?? (OperatingSystem.IsAndroid()
                ? Create(Type.GetType("CodeBrix.GraphicsCore.Android.AndroidBackend, CodeBrix.GraphicsCore.Android", throwOnError: true))
                : Create(Type.GetType("CodeBrix.GraphicsCore.Desktop.DesktopBackend, CodeBrix.GraphicsCore.Desktop", throwOnError: true)));
            return backend.ContractHash == NativeLayerContract.Hash ? (backend, null) : (null, VersionMismatchMessage(assemblyName));
        }
        catch (FileNotFoundException exception) when (IsAssembly(exception.FileName, assemblyName))
        {
            return (null, null);
        }
        catch (Exception exception) when (exception is TypeLoadException or MissingMemberException or FileNotFoundException or FileLoadException)
        {
            // The platform library does not fit this assembly: it lacks an abstract member, or asks for something that
            // is not here, such as a newer version of this assembly.
            return (null, VersionMismatchMessage(assemblyName));
        }
    }

    private static NativeBackend Create(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type backendType)
    {
        try
        {
            return (NativeBackend)Activator.CreateInstance(backendType);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is TypeLoadException or MissingMemberException)
        {
            throw exception.InnerException;
        }
    }

    private static bool IsAssembly(string fileName, string assemblyName) =>
        fileName != null && (fileName == assemblyName || fileName.StartsWith(assemblyName + ",", StringComparison.Ordinal));

    private static string VersionMismatchMessage(string assemblyName)
    {
        string platformVersion;
        try
        {
            platformVersion = Assembly.Load(assemblyName).GetName().Version?.ToString();
        }
        catch (IOException)
        {
            platformVersion = null;
        }

        Version mainVersion = typeof(NativeBackend).Assembly.GetName().Version;
        string packageId = GraphicsCoreNativeLibraries.GetPlatformPackageId(GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier);
        return "The platform package" + (packageId != null ? " " + packageId : "") + " and CodeBrix.GraphicsCore are of different versions that do not work together: "
            + assemblyName + ".dll is version " + (platformVersion ?? "unknown") + ", CodeBrix.GraphicsCore.dll is version " + mainVersion
            + ". Use the same version of all CodeBrix.GraphicsCore packages in the application.";
    }
}
