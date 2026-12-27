using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Marks a method that draws something the desktop and the Android library have to draw alike.</summary>
/// <remarks>
/// The method is static, takes nothing, returns a <c>byte[]</c>, and is found by this attribute, so a file with new scenes
/// needs no change anywhere else. It uses the public API of CodeBrix.GraphicsCore only: one of the two programs that run
/// it has no Android library.
/// </remarks>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class SceneAttribute : Attribute
{
}

/// <summary>A scene, and what scenes share.</summary>
/// <param name="name">The class and the method.</param>
/// <param name="draw">Draws it.</param>
internal sealed class Scene(string name, Func<byte[]> draw)
{
    // Skia chooses the instructions of this CPU here, which can round a color another way. Without this, a scene would
    // depend on whether another test made the same call before.
    static Scene() => GfxGraphics.Init();

    /// <summary>Every scene, in the order of the names.</summary>
    public static IReadOnlyList<Scene> All { get; } = typeof(Scene).Assembly.GetTypes()
        .SelectMany(type => type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
        .Where(method => method.GetCustomAttribute<SceneAttribute>() != null)
        .Select(method => new Scene(method.DeclaringType.Name + "." + method.Name, method.CreateDelegate<Func<byte[]>>()))
        .OrderBy(scene => scene.Name, StringComparer.Ordinal).ToArray();

    /// <summary>The name, for example <c>PathScenes.dashes</c>.</summary>
    public string Name { get; } = name;

    // While it is not null, Picture also draws with the GPU and adds the pixels here.
    [ThreadStatic]
    private static List<byte[]> onTheGpu;

    /// <summary>Draws the scene, and every picture in it with the GPU as well.</summary>
    /// <returns>The pixels of those pictures, one after the other; empty for a scene without a picture.</returns>
    public byte[] DrawOnTheGpu()
    {
        onTheGpu = new List<byte[]>();
        try
        {
            draw();
            return onTheGpu.SelectMany(pixels => pixels).ToArray();
        }
        finally
        {
            onTheGpu = null;
        }
    }

    /// <summary>Draws the scene.</summary>
    /// <returns>Pixels, or whatever else the two libraries have to agree on.</returns>
    public byte[] Draw() => draw();

    /// <summary>Draws on a white bitmap and returns its pixels.</summary>
    /// <param name="draw">Draws.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The pixels.</returns>
    public static byte[] Picture(Action<GfxCanvas> draw, int width = 400, int height = 300)
    {
        using GfxBitmap bitmap = new GfxBitmap(width, height);
        using (GfxCanvas canvas = new GfxCanvas(bitmap))
        {
            canvas.Clear(GfxColors.White);
            draw(canvas);
        }

        onTheGpu?.Add(GpuPicture.Draw(draw, width, height));
        return bitmap.GetPixelSpan().ToArray();
    }

    /// <summary>A file of the test content.</summary>
    /// <param name="path">For example <c>fonts/content-font.ttf</c>.</param>
    /// <returns>The complete path.</returns>
    public static string Content(string path) => Path.Combine(AppContext.BaseDirectory, "Content", path);
}
