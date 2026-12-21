using System;
using System.IO;
using CodeBrix.GraphicsCore.Graphics3D;
using GraphicsCoreDemo.Hosting;
using GraphicsCoreDemo.Scenes;

namespace GraphicsCoreDemo;

/// <summary>
/// A tour of CodeBrix.GraphicsCore.Graphics3D, one short scene per feature: multisampling, the model renderer's looks and
/// drawing order, frustum culling, picking with the orbit controller, local lights, shadows, level of detail, glows and
/// bloom, GPU particles, the frame timer, water, text - and a CodeBrix.GraphicsCore.Skia animation drawn over the 3D view
/// through Skia's Graphite renderer on the same Dawn device. Every scene runs live in an SDL3 window (Wayland or X11 on
/// Linux, Win32 on Windows, Cocoa with Metal on macOS) or headless into PNG files. The program is shared by the three
/// heads, which pass their platform:
/// <code>
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux                                  live window, first scene
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --scene shadows               live, starting at a scene
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless out --scene all    every scene to PNG files
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --list                        the scenes
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --render-path cpu             on the software adapter
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Windows                                (on Windows)
///   dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.MacOS                                  (on macOS)
/// </code>
/// </summary>
public static class DemoApp
{
    /// <summary>Runs the program: called by each head's <c>Main</c>.</summary>
    /// <param name="args">The command line.</param>
    /// <param name="platform">The head's platform: it decides the live window's video driver and how its surface is made.</param>
    /// <returns>The exit code: 0; 1 for a bad command line or a window that could not be set up; 2 from a headless run
    /// in which WebGPU reported an error.</returns>
    public static int Run(string[] args, HeadPlatform platform)
    {
        DemoOptions options;
        try
        {
            options = DemoOptions.Parse(args);
        }
        catch (ArgumentException e)
        {
            Console.Error.WriteLine(e.Message + " Try --help.");
            return 1;
        }

        if (options.ShowHelp)
        {
            Console.WriteLine(DemoOptions.Help);
            return 0;
        }

        if (options.VideoDriver != null && platform != HeadPlatform.Linux)
        {
            Console.Error.WriteLine("--video-driver is for the Linux head only (this head uses SDL's "
                + (platform == HeadPlatform.Windows ? "windows" : "cocoa") + " driver).");
            return 1;
        }

        if (options.ListScenes)
        {
            foreach (SceneInfo scene in SceneCatalog.All) Console.WriteLine(scene.Key.PadRight(18) + scene.Title);
            return 0;
        }

        string assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        if (!Directory.Exists(assets))
        {
            Console.Error.WriteLine("The Assets folder is missing next to the program: " + assets);
            return 1;
        }

        if (options.Scene != null && options.Scene != "all" && SceneCatalog.IndexOf(options.Scene) < 0)
        {
            Console.Error.WriteLine("There is no scene '" + options.Scene + "'. Try --list.");
            return 1;
        }

        if (options.HeadlessFolder == null) return LiveRunner.Run(assets, options, platform);
        try
        {
            return HeadlessRunner.Run(assets, options);
        }
        catch (GraphicsException e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }
}
