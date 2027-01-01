using System;
using System.IO;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Graphics3D.Models;
using Schema = CodeBrix.Graphics3D.Gltf2.Schema2;
using ValidationMode = CodeBrix.Graphics3D.Gltf2.Validation.ValidationMode;

namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>glTF 2.0 model loading (read by CodeBrix.Graphics3D.Gltf2) and the model renderer.</summary>
public sealed partial class GraphicsContext
{
    /// <summary>
    /// Loads a glTF 2.0 model (.glb, or .gltf with its external .bin and image files) onto the GPU: geometry into one
    /// shared vertex and index buffer, materials, textures (decoded by CodeBrix.Imaging, mipmapped on the GPU),
    /// samplers, node hierarchy, skins, morph targets and animation clips. See <see cref="Model" />.
    /// </summary>
    /// <param name="path">The .glb or .gltf file.</param>
    /// <param name="options">The options (null for the defaults).</param>
    /// <returns>The model.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="InvalidDataException">The file is not a glTF 2.0 model the reader accepts (the message says why: a parse or validation error, a missing .bin, a required extension that is not supported ...).</exception>
    /// <exception cref="GraphicsException">WebGPU rejected a buffer or texture.</exception>
    public Model LoadModel(string path, ModelLoadOptions options = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        ThrowIfDisposed();
        if (!File.Exists(path)) throw new FileNotFoundException("The model file does not exist.", path);
        options ??= new ModelLoadOptions();
        string fullPath = Path.GetFullPath(path);
        Schema.ModelRoot root = Read(validation => Schema.ModelRoot.Load(fullPath, new Schema.ReadSettings { Validation = validation }), options.Validation, "'" + path + "'", out string validationWarning);
        return GltfModelLoader.Load(this, root, Path.GetFileNameWithoutExtension(fullPath), fullPath, Path.GetDirectoryName(fullPath), false, options, validationWarning);
    }

    /// <summary>
    /// Loads a glTF 2.0 model from a stream (a .glb, or a .gltf whose external files resolve against
    /// <paramref name="baseDirectory" />). See <see cref="LoadModel(string, ModelLoadOptions)" />.
    /// </summary>
    /// <param name="stream">The stream, positioned at the model.</param>
    /// <param name="baseDirectory">The folder external .bin and image files are read from, or null when the model has none.</param>
    /// <param name="options">The options (null for the defaults).</param>
    /// <returns>The model.</returns>
    /// <exception cref="InvalidDataException">The stream is not a glTF 2.0 model the reader accepts.</exception>
    public Model LoadModel(Stream stream, string baseDirectory = null, ModelLoadOptions options = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ThrowIfDisposed();
        options ??= new ModelLoadOptions();
        Schema.ModelRoot root = Read(
            stream,
            () => baseDirectory != null
                ? Schema.ReadContext.CreateFromDirectory(new DirectoryInfo(baseDirectory))
                : Schema.ReadContext.Create(asset => throw new FileNotFoundException("The model refers to the external file '" + asset + "', but no base directory was given.")),
            options,
            out string validationWarning);
        return GltfModelLoader.Load(this, root, options.Label ?? "model", null, baseDirectory == null ? null : Path.GetFullPath(baseDirectory), false, options, validationWarning);
    }

    /// <summary>
    /// Loads a glTF 2.0 model that is not in a folder - an Android asset, an entry of an archive, an embedded resource -
    /// with a function that opens the .bin and image files the model names. See
    /// <see cref="LoadModel(string, ModelLoadOptions)" />.
    /// </summary>
    /// <remarks>
    /// <para>
    /// THE NAME the function receives is relative to the model file and written with '/': <c>scene.bin</c>,
    /// <c>textures/wood.png</c>. It is the URI in the model with percent-encoding decoded (<c>my%20wood.png</c> gives
    /// <c>my wood.png</c>), a backslash turned into '/', and then <c>.</c> and <c>..</c> taken out
    /// (<c>./a/../b.png</c> gives <c>b.png</c>). Only a name outside of the model's folder begins with <c>../</c>
    /// (<c>../shared/wood.png</c>): put the place the model came from in front of it, or return null. The letters keep
    /// their case. A model from an unknown source can name anything, also a rooted path or a web address, so a function
    /// that opens files on a disk has to check the name.
    /// </para>
    /// <para>
    /// The function is called before this method returns, on the same thread, for every file the model names, also for
    /// images when <see cref="ModelLoadOptions.LoadTextures" /> is false or the texture is in the cache. It can be asked
    /// for a name more than once, so it has to return a new stream each time. The stream is read from its position to its
    /// end and disposed. Data inside the model (a .glb's own, or <c>data:</c> URIs) is not asked for.
    /// </para>
    /// <para>
    /// Textures go into a <see cref="ModelLoadOptions.TextureCache" /> only with
    /// <see cref="ModelLoadOptions.TextureCacheFolder" />.
    /// </para>
    /// </remarks>
    /// <param name="stream">The stream, positioned at the model.</param>
    /// <param name="openFile">Opens the file of a name; null when there is no such file.</param>
    /// <param name="options">The options (null for the defaults).</param>
    /// <returns>The model.</returns>
    /// <exception cref="InvalidDataException">The stream is not a glTF 2.0 model the reader accepts, or one of its files could not be opened (the message has the file's name; the inner exception is a <see cref="FileNotFoundException" /> when the function gave null, or an <see cref="IOException" /> around what it threw).</exception>
    [OverloadResolutionPriority(-1)] // LoadModel(stream, null) goes on meaning the overload with a folder.
    public Model LoadModel(Stream stream, Func<string, Stream> openFile, ModelLoadOptions options = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(openFile);
        ThrowIfDisposed();
        options ??= new ModelLoadOptions();
        Schema.ModelRoot root = Read(stream, () => Schema.ReadContext.Create(uri => ModelFileNames.Read(openFile, uri)), options, out string validationWarning);
        return GltfModelLoader.Load(this, root, options.Label ?? "model", null, null, true, options, validationWarning);
    }

    /// <summary>Creates a renderer that draws <see cref="ModelInstance" />s.</summary>
    /// <returns>The renderer.</returns>
    public ModelRenderer CreateModelRenderer() => new ModelRenderer(this);

    /// <summary>Reads a document from a stream; <paramref name="files" /> makes the context that finds its external files.</summary>
    private static Schema.ModelRoot Read(Stream stream, Func<Schema.ReadContext> files, ModelLoadOptions options, out string validationWarning)
    {
        MemoryStream copy = new MemoryStream();
        stream.CopyTo(copy);
        return Read(
            validation =>
            {
                copy.Position = 0;
                return files().WithSettingsFrom(new Schema.ReadSettings { Validation = validation }).ReadSchema2(copy);
            },
            options.Validation,
            "stream",
            out validationWarning);
    }

    /// <summary>
    /// Reads a document with the requested validation. Under <see cref="ModelValidation.TryFix" /> a document that
    /// fails validation is read once more without validation (many exporters write small spec violations, such as a
    /// scene root that is another node's child); the validation message becomes a model warning.
    /// </summary>
    private static Schema.ModelRoot Read(Func<ValidationMode, Schema.ModelRoot> read, ModelValidation validation, string what, out string validationWarning)
    {
        validationWarning = null;
        try
        {
            return read(Map(validation));
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            if (validation == ModelValidation.TryFix && exception is CodeBrix.Graphics3D.Gltf2.Validation.ModelException)
            {
                try
                {
                    Schema.ModelRoot root = read(ValidationMode.Skip);
                    validationWarning = "The file failed glTF validation and was read without it: " + exception.Message;
                    return root;
                }
                catch (Exception retry) when (retry is not OutOfMemoryException)
                {
                    throw new InvalidDataException("The glTF model " + what + " could not be read: " + exception.Message + " (reading it without validation failed too: " + retry.Message + ")", exception);
                }
            }

            throw new InvalidDataException("The glTF model " + what + " could not be read: " + exception.Message, exception);
        }
    }

    private static ValidationMode Map(ModelValidation validation) => validation switch
    {
        ModelValidation.Strict => ValidationMode.Strict,
        ModelValidation.Skip => ValidationMode.Skip,
        _ => ValidationMode.TryFix,
    };
}
