namespace GraphicsCoreDemo.Hosting;

/// <summary>
/// The operating system a head runs on: each head (GraphicsCoreDemo.Linux, .Windows, .MacOS) passes its own. It decides
/// the live window's SDL video driver and how its WebGPU surface is made; headless runs are the same on every platform.
/// </summary>
public enum HeadPlatform
{
    /// <summary>Linux: a native Wayland client in a Wayland session, an X11 client in an X11 session.</summary>
    Linux,

    /// <summary>Windows: SDL's "windows" video driver; the WebGPU surface is made on the window's HWND.</summary>
    Windows,

    /// <summary>macOS: SDL's "cocoa" video driver; the WebGPU surface is made on a CAMetalLayer in the window.</summary>
    MacOS,
}
