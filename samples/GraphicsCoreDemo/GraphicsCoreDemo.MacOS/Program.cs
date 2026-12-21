using GraphicsCoreDemo.Hosting;

namespace GraphicsCoreDemo.MacOS;

/// <summary>
/// The macOS head of GraphicsCoreDemo: the program is in GraphicsCoreDemo.Core. SDL's "cocoa" video driver opens a
/// Metal-ready live window; the WebGPU surface is made on the CAMetalLayer of the window's Metal view.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => DemoApp.Run(args, HeadPlatform.MacOS);
}
