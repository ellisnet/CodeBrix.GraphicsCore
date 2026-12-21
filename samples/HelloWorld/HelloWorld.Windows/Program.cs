namespace HelloWorld.Windows;

/// <summary>
/// The Windows head of HelloWorld: the program is in HelloWorld.Core. SDL's "windows" video driver opens the window;
/// the WebGPU surface is made on its HWND and HINSTANCE.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => HelloWorldApp.Run(args, HeadPlatform.Windows);
}
