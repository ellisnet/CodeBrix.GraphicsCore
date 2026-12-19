using System;
using System.IO;
using GraphicsCoreDemo.Hosting;
using GraphicsCoreDemo.Scenes;

namespace GraphicsCoreDemo;

/// <summary>
/// A tour of CodeBrix.GraphicsCore.Graphics3D, one short scene per feature: multisampling, the model renderer's looks and
/// drawing order, frustum culling, picking with the orbit controller, local lights, shadows, level of detail, glows and
/// bloom, GPU particles, the frame timer, water, text - and a CodeBrix.GraphicsCore.Skia animation drawn over the 3D view
/// through Skia's Graphite renderer on the same Dawn device. Every scene runs live in an SDL3 window (X11 or Wayland)
/// or headless into PNG files.
/// <code>
///   dotnet run --project samples/GraphicsCoreDemo                                  live window, first scene
///   dotnet run --project samples/GraphicsCoreDemo -- --scene shadows               live, starting at a scene
///   dotnet run --project samples/GraphicsCoreDemo -- --headless out --scene all    every scene to PNG files
///   dotnet run --project samples/GraphicsCoreDemo -- --list                        the scenes
/// </code>
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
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

        return options.HeadlessFolder != null ? HeadlessRunner.Run(assets, options) : LiveRunner.Run(assets, options);
    }
}
