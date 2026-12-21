using GraphicsCoreDemo.Hosting;

namespace GraphicsCoreDemo.Linux;

/// <summary>
/// The Linux head of GraphicsCoreDemo: the program is in GraphicsCoreDemo.Core. In a Wayland session the live window is a
/// native Wayland client (never through XWayland), in an X11 session an X11 window; SDL_VIDEO_DRIVER, when set, or
/// --video-driver x11|wayland chooses instead.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => DemoApp.Run(args, HeadPlatform.Linux);
}
