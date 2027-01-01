using System;
using System.Collections.Generic;
using System.IO;

namespace CodeBrix.GraphicsCore.Graphics3D.Models;

/// <summary>
/// The names of the files beside a model that is not in a folder: what the application's function is asked for, and what
/// stands for the file in a <see cref="ModelTextureCache" />.
/// </summary>
internal static class ModelFileNames
{
    /// <summary>
    /// The name for the URI in the model: percent-encoding decoded (UTF-8), '\' as '/', and "." and ".." taken out where a
    /// folder stands before them, in this order. A ".." that leaves the model's folder stays at the front.
    /// </summary>
    /// <param name="uri">The URI as the model has it.</param>
    /// <returns>The name.</returns>
    public static string FromUri(string uri) => Resolve(Uri.UnescapeDataString(uri));

    /// <summary>The key of a picture in a texture cache. No path on a disk starts like it.</summary>
    /// <param name="folder">The name the application gave the model's folder (<see cref="ModelLoadOptions.TextureCacheFolder" />).</param>
    /// <param name="uri">The URI as the model has it.</param>
    /// <returns>The key.</returns>
    public static string CacheKey(string folder, string uri)
    {
        string name = FromUri(uri);
        return "name:" + (folder.Length == 0 ? name : Resolve(folder.TrimEnd('/', '\\') + "/" + name));
    }

    /// <summary>Opens a file with the application's function and reads it whole.</summary>
    /// <param name="openFile">The function.</param>
    /// <param name="uri">The URI as the model has it.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="FileNotFoundException">The function gave null.</exception>
    /// <exception cref="IOException">The function or its stream threw.</exception>
    /// <exception cref="InvalidDataException">A buffer of the model has neither a URI nor data.</exception>
    public static ArraySegment<byte> Read(Func<string, Stream> openFile, string uri)
    {
        if (uri == null) throw new InvalidDataException("A buffer of the model names no file and the model has no data for it.");
        string name = FromUri(uri);
        using MemoryStream copy = new MemoryStream();
        bool found = false;
        try
        {
            using Stream stream = openFile(name);
            if (stream != null)
            {
                found = true;
                stream.CopyTo(copy);
            }
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            throw new IOException("The model's file '" + name + "' could not be opened: " + exception.Message, exception);
        }

        if (!found) throw new FileNotFoundException("The model's file '" + name + "' was not found (the function that opens its files gave null).", name);
        return new ArraySegment<byte>(copy.GetBuffer(), 0, (int)copy.Length);
    }

    private static string Resolve(string path)
    {
        List<string> parts = new List<string>();
        foreach (string part in path.Replace('\\', '/').Split('/'))
        {
            if (part == ".") continue;
            if (part == ".." && parts.Count > 0 && parts[^1].Length > 0 && parts[^1] != "..") parts.RemoveAt(parts.Count - 1);
            else parts.Add(part);
        }

        return string.Join('/', parts);
    }
}
