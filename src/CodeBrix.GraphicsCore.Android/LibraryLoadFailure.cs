using System;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>Turns a failure to load a native library of SkiaSharp or HarfBuzzSharp into the exception <see cref="GraphicsCoreNativeLibraries" /> describes.</summary>
internal static class LibraryLoadFailure
{
    /// <summary>Creates the exception to throw.</summary>
    /// <param name="libraryName">The name the main library calls the native library by.</param>
    /// <param name="exception">The exception the runtime threw while loading it.</param>
    /// <returns>The exception to throw.</returns>
    public static GraphicsCoreNativeLibraryException Create(string libraryName, Exception exception)
    {
        string runtimeIdentifier = GraphicsCoreNativeLibraries.CurrentRuntimeIdentifier;
        return new GraphicsCoreNativeLibraryException(
            libraryName, runtimeIdentifier, GraphicsCoreNativeLibraries.BuildMissingLibraryMessage(libraryName, runtimeIdentifier, exception.Message));
    }
}
