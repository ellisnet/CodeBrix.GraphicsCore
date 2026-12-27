using System;

namespace CodeBrix.GraphicsCore;

/// <summary>
/// The exception thrown when a native library of CodeBrix.GraphicsCore cannot be loaded, usually because the
/// application lacks the platform package for the platform it runs on, or has it in another version than
/// CodeBrix.GraphicsCore.
/// </summary>
public sealed class GraphicsCoreNativeLibraryException : Exception
{
    /// <summary>
    /// Creates the exception.
    /// </summary>
    /// <param name="libraryName">The name of the native library that could not be loaded.</param>
    /// <param name="runtimeIdentifier">The runtime identifier of the process.</param>
    /// <param name="message">The message, which names the platform package to add when one exists.</param>
    public GraphicsCoreNativeLibraryException(string libraryName, string runtimeIdentifier, string message)
        : base(message)
    {
        LibraryName = libraryName;
        RuntimeIdentifier = runtimeIdentifier;
    }

    /// <summary>
    /// Gets the name of the native library that could not be loaded, such as <c>CodeBrixSkia</c>.
    /// </summary>
    public string LibraryName { get; }

    /// <summary>
    /// Gets the runtime identifier of the process, such as <c>linux-x64</c>.
    /// </summary>
    public string RuntimeIdentifier { get; }
}
