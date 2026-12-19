using System;
using System.IO;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>Files of this repository the WebGPU tests compare the binding with (the native layer's contract files).</summary>
internal static class RepositoryFiles
{
    /// <summary>The repository root: the nearest ancestor of the test output holding CodeBrix.GraphicsCore.slnx.</summary>
    public static readonly string Root = FindRoot(AppContext.BaseDirectory)
        ?? throw new InvalidOperationException("Cannot find CodeBrix.GraphicsCore.slnx above " + AppContext.BaseDirectory);

    /// <summary>The native WebGPU layer's folder.</summary>
    public static string WebGpuLayer => Path.Combine(Root, "graphicscore-native-tools", "codebrix", "webgpu");

    /// <summary>A path under the native WebGPU layer's folder.</summary>
    /// <param name="relative">The path relative to the layer folder, with forward slashes.</param>
    /// <returns>The full path.</returns>
    public static string Layer(string relative) => Path.Combine(WebGpuLayer, relative.Replace('/', Path.DirectorySeparatorChar));

    private static string FindRoot(string start)
    {
        DirectoryInfo directory = new DirectoryInfo(start);
        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CodeBrix.GraphicsCore.slnx"))) return directory.FullName;
            directory = directory.Parent;
        }

        return null;
    }
}
