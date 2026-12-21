namespace HelloWorld.Linux;

/// <summary>
/// The Linux head of HelloWorld: the program is in HelloWorld.Core. In a Wayland session it runs as a native Wayland
/// client (never through XWayland), in an X11 session on X11; SDL_VIDEO_DRIVER, when set, chooses instead.
/// </summary>
internal static class Program
{
    private static int Main(string[] args) => HelloWorldApp.Run(args, HeadPlatform.Linux);
}
