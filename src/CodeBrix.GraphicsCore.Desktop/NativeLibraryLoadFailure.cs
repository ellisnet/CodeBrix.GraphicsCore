using System;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>
/// Turns a failure to load one of the native libraries into the exception <see cref="GraphicsCoreNativeLibraries" />
/// describes, which names the platform package the application needs to add.
/// </summary>
internal static class NativeLibraryLoadFailure
{
    /// <summary>Creates the exception to throw when <paramref name="libraryName" /> could not be loaded.</summary>
    /// <param name="libraryName">The name the native library is loaded by.</param>
    /// <param name="exception">The exception the runtime threw while loading it.</param>
    /// <returns>The exception to throw.</returns>
    public static GraphicsCoreNativeLibraryException Create(string libraryName, DllNotFoundException exception)
    {
        string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;
        string message = GraphicsCoreNativeLibraries.BuildMissingLibraryMessage(libraryName, runtimeIdentifier, exception.Message);
        return new GraphicsCoreNativeLibraryException(libraryName, runtimeIdentifier, message);
    }
}
