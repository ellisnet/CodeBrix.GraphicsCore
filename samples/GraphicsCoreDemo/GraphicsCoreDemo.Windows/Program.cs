using GraphicsCoreDemo.Hosting;

namespace GraphicsCoreDemo.Windows;

/// <summary>
/// The Windows head of GraphicsCoreDemo: the program is in GraphicsCoreDemo.Core. SDL's "windows" video driver opens
/// the live window; the WebGPU surface is made on its HWND and HINSTANCE.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => DemoApp.Run(args, HeadPlatform.Windows);
}
