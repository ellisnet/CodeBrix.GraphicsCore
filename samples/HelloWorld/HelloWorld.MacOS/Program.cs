namespace HelloWorld.MacOS;

/// <summary>
/// The macOS head of HelloWorld: the program is in HelloWorld.Core. SDL's "cocoa" video driver opens a Metal-ready
/// window; the WebGPU surface is made on the CAMetalLayer of the window's Metal view.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => HelloWorldApp.Run(args, HeadPlatform.MacOS);
}
