using System;
using System.Diagnostics;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.Sdl3;
using static CodeBrix.Sdl3.SDL3;

namespace HelloWorld;

/// <summary>
/// "Hello World" in a window, with the minimum of the stack: SDL3 opens the window, Dawn makes the WebGPU device (one
/// <see cref="WebGpuDevice" />, on the render path asked for: a hardware GPU or the software adapter) and the window's
/// surface, and Skia's Graphite renderer draws the text straight into the surface's texture. No Graphics3D, no
/// SVG. On Linux a small red label in the bottom-right corner says which window system the window is on (X11,
/// Wayland, or X11 through XWayland), as SDL's video driver reports it. It prints how long each start-up step took,
/// measured from the moment the process started, up to the first frame presented. The program is shared by the three
/// heads, which pass their platform:
/// <code>
///   dotnet run --project samples/HelloWorld/HelloWorld.Linux       the window, until it is closed (or Escape)
///   dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --exit-after-first-frame
///   dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --render-path cpu    gpu-auto (default), gpu-no-fallback or cpu
///   dotnet run --project samples/HelloWorld/HelloWorld.Windows     (on Windows)
///   dotnet run --project samples/HelloWorld/HelloWorld.MacOS       (on macOS)
/// </code>
/// </summary>
public static unsafe class HelloWorldApp
{
    private static readonly DateTime ProcessStart = Process.GetCurrentProcess().StartTime;

    private const string Usage = "Options: --exit-after-first-frame, --render-path gpu-auto|gpu-no-fallback|cpu (default gpu-auto).";

    /// <summary>Runs the program: called by each head's <c>Main</c>.</summary>
    /// <param name="args">The command line.</param>
    /// <param name="platform">The head's platform: it decides SDL's video driver and how the window's surface is made.</param>
    /// <returns>The exit code: 0, or 1 for a bad command line or when the font, SDL, the window or the WebGPU device
    /// could not be set up.</returns>
    public static int Run(string[] args, HeadPlatform platform)
    {
        bool exitAfterFirstFrame = false;
        WebGpuRenderPath renderPath = WebGpuRenderPath.GpuAuto;
        for (int index = 0; index < args.Length; index++)
        {
            switch (args[index])
            {
                case "--exit-after-first-frame":
                    exitAfterFirstFrame = true;
                    break;
                case "--render-path":
                    string value = index + 1 < args.Length ? args[++index] : string.Empty;
                    if (!TryParseRenderPath(value, out renderPath))
                    {
                        Console.Error.WriteLine("Unknown render path '" + value + "': --render-path takes gpu-auto, gpu-no-fallback or cpu.");
                        return 1;
                    }

                    break;
                default:
                    Console.Error.WriteLine("Unknown argument '" + args[index] + "'. " + Usage);
                    return 1;
            }
        }

        Mark("Main entered (.NET runtime start-up)");

        // 1. The font, copied to Fonts/ in the output from the CodeBrix.Platform.Fonts.Roboto package. Without it Skia
        //    would quietly fall back to a system font, so a missing file stops the program before anything is opened.
        string fontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "Roboto-Regular.ttf");
        using GfxTypeface typeface = GfxTypeface.FromFile(fontPath);
        if (typeface == null)
        {
            Console.Error.WriteLine("The font could not be loaded: " + fontPath);
            return 1;
        }

        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.White };
        using GfxPaint labelPaint = new GfxPaint { IsAntialias = true, Color = GfxColors.Red };
        Mark("font loaded (" + typeface.FamilyName + ")");

        // 2. SDL3 opens the window, on the video driver the head's platform calls for (SdlVideo); on macOS the window
        //    gets a Metal view, whose CAMetalLayer the WebGPU surface is made on.
        if (!SdlVideo.Init(platform)) return 1;

        Mark("SDL video initialised (" + SDL_GetCurrentVideoDriver() + ")");
        string label = platform == HeadPlatform.Linux ? WindowSystemLabel() : null;
        SDL_Window* window = SDL_CreateWindow("Hello World", 800, 450,
            SDL_WindowFlags.SDL_WINDOW_RESIZABLE | SDL_WindowFlags.SDL_WINDOW_HIGH_PIXEL_DENSITY | SdlVideo.WindowFlags(platform));
        if (window == null)
        {
            Console.Error.WriteLine("SDL_CreateWindow failed: " + SDL_GetError());
            SDL_Quit();
            return 1;
        }

        IntPtr metalView = IntPtr.Zero;
        IntPtr metalLayer = IntPtr.Zero;
        if (platform == HeadPlatform.MacOS)
        {
            metalView = SDL_Metal_CreateView(window);
            metalLayer = metalView == IntPtr.Zero ? IntPtr.Zero : SDL_Metal_GetLayer(metalView);
            if (metalLayer == IntPtr.Zero)
            {
                Console.Error.WriteLine("SDL_Metal_CreateView failed: " + SDL_GetError());
                if (metalView != IntPtr.Zero) SDL_Metal_DestroyView(metalView);
                SDL_DestroyWindow(window);
                SDL_Quit();
                return 1;
            }
        }

        Mark("window created");

        // 3. WebGPU on Dawn: instance, adapter, device and queue in one WebGpuDevice, on the adapter the render path calls
        //    for. WebGPU errors nobody captured are printed to standard error.
        WebGpuDeviceOptions deviceOptions = new WebGpuDeviceOptions
        {
            RenderPath = renderPath,
            Label = "HelloWorld",
            UncapturedError = (type, message) => Console.Error.WriteLine(type + ": " + message),
        };
        if (!WebGpuDevice.TryCreate(deviceOptions, out WebGpuDevice created, out string reason))
        {
            Console.Error.WriteLine("No WebGPU device for render path " + renderPath + ": " + reason);
            if (metalView != IntPtr.Zero) SDL_Metal_DestroyView(metalView);
            SDL_DestroyWindow(window);
            SDL_Quit();
            return 1;
        }

        using WebGpuDevice gpu = created;
        Instance instance = gpu.Instance;
        Adapter adapter = gpu.Adapter;
        Device device = gpu.Device;
        Queue queue = gpu.Queue;
        Mark("WebGPU instance, adapter and device (" + gpu.ActiveRenderPath + ": " + gpu.AdapterInfo.Name + ")");

        // 4. The window's WebGPU surface, from the native handles SDL reports, in a format Graphite can draw into.
        Surface surface = CreateSurface(instance, window, metalLayer);
        TextureFormat format = ChooseFormat(surface, adapter);
        GfxColorType colorType = format == TextureFormat.BGRA8Unorm ? GfxColorType.Bgra8888 : GfxColorType.Rgba8888;
        int width, height;
        SDL_GetWindowSizeInPixels(window, &width, &height);
        Configure(surface, device, format, width, height);
        Mark("WebGPU window surface configured (" + format + ", " + width + "x" + height + ")");

        // 5. Skia's Graphite renderer on the same device.
        using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext
            { Instance = instance.Handle, Device = device.Handle, Queue = queue.Handle };
        using GfxGpuContext graphite = GfxGpuContext.CreateWebGpu(backend);
        using GfxGpuRecorder recorder = graphite.CreateRecorder();
        Mark("Graphite context and recorder");

        // 6. Draw once, then sleep in SDL_WaitEvent; draw again only when the window is resized or exposed, or when there
        //    was no texture to draw into (a window that nobody sees yet): then try again a little later.
        bool drawn = Draw(surface, graphite, recorder, colorType, typeface, paint, label, labelPaint, width, height);
        if (!drawn) Console.Error.WriteLine("The first frame could not be drawn.");
        Mark("first frame presented");

        bool running = !exitAfterFirstFrame;
        while (running)
        {
            SDL_Event e;
            if (!(drawn ? SDL_WaitEvent(&e) : SDL_WaitEventTimeout(&e, 250)))
            {
                if (drawn) break;
                drawn = Draw(surface, graphite, recorder, colorType, typeface, paint, label, labelPaint, width, height);
                continue;
            }

            switch ((SDL_EventType)e.type)
            {
                case SDL_EventType.SDL_EVENT_QUIT:
                case SDL_EventType.SDL_EVENT_WINDOW_CLOSE_REQUESTED:
                    running = false;
                    break;
                case SDL_EventType.SDL_EVENT_KEY_DOWN:
                    if (e.key.key == SDL_Keycode.SDLK_ESCAPE) running = false;
                    break;
                case SDL_EventType.SDL_EVENT_WINDOW_PIXEL_SIZE_CHANGED:
                    SDL_GetWindowSizeInPixels(window, &width, &height);
                    Configure(surface, device, format, width, height);
                    drawn = Draw(surface, graphite, recorder, colorType, typeface, paint, label, labelPaint, width, height);
                    break;
                case SDL_EventType.SDL_EVENT_WINDOW_EXPOSED:
                    drawn = Draw(surface, graphite, recorder, colorType, typeface, paint, label, labelPaint, width, height);
                    break;
            }
        }

        WebGpu.SurfaceUnconfigure(surface);
        WebGpu.SurfaceRelease(surface);
        if (metalView != IntPtr.Zero) SDL_Metal_DestroyView(metalView);
        SDL_DestroyWindow(window);
        SDL_Quit();
        return 0;
    }

    /// <summary>Reads a <c>--render-path</c> value: gpu-auto, gpu-no-fallback or cpu.</summary>
    private static bool TryParseRenderPath(string value, out WebGpuRenderPath renderPath)
    {
        switch (value)
        {
            case "gpu-auto":
                renderPath = WebGpuRenderPath.GpuAuto;
                return true;
            case "gpu-no-fallback":
                renderPath = WebGpuRenderPath.GpuNoFallback;
                return true;
            case "cpu":
                renderPath = WebGpuRenderPath.Cpu;
                return true;
            default:
                renderPath = WebGpuRenderPath.GpuAuto;
                return false;
        }
    }

    /// <summary>
    /// The Linux head's window-system label, from the video driver SDL runs on: "Wayland", "X11", or "X11 (XWayland)"
    /// when the x11 driver runs inside a Wayland session (SDL_VIDEO_DRIVER=x11 there).
    /// </summary>
    private static string WindowSystemLabel()
    {
        string driver = SDL_GetCurrentVideoDriver() ?? string.Empty;
        if (driver == "wayland") return "Wayland";
        if (driver != "x11") return driver;
        bool waylandSession = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"))
            || string.Equals(Environment.GetEnvironmentVariable("XDG_SESSION_TYPE"), "wayland", StringComparison.OrdinalIgnoreCase);
        return waylandSession ? "X11 (XWayland)" : "X11";
    }

    /// <summary>
    /// Draws "Hello World" centred in the window's current texture, and the window-system label (when there is one)
    /// small in the bottom-right corner, and presents it. Returns false when there is no texture this time: for example with
    /// the status Timeout, while the window system holds the window's images back. Nothing is wrong then; draw later.
    /// </summary>
    private static bool Draw(Surface surface, GfxGpuContext graphite, GfxGpuRecorder recorder, GfxColorType colorType,
        GfxTypeface typeface, GfxPaint paint, string label, GfxPaint labelPaint, int width, int height)
    {
        if (width <= 0 || height <= 0) return false;

        SurfaceTexture frame = default;
        WebGpu.SurfaceGetCurrentTexture(surface, &frame);
        if (frame.Status != SurfaceGetCurrentTextureStatus.SuccessOptimal &&
            frame.Status != SurfaceGetCurrentTextureStatus.SuccessSuboptimal)
        {
            if (frame.Texture.Handle != 0) WebGpu.TextureRelease(frame.Texture);
            return false;
        }

        using (GfxGpuBackendTexture target = GfxGpuBackendTexture.CreateWebGpu(frame.Texture.Handle))
        using (GfxSurface canvasSurface = GfxSurface.Create(recorder, target, colorType))
        using (GfxFont font = new GfxFont(typeface, Math.Min(width / 6f, height / 3f)))
        {
            GfxCanvas canvas = canvasSurface.Canvas;
            canvas.Clear(GfxColors.MidnightBlue);
            GfxFontMetrics metrics = font.Metrics;
            float baseline = height / 2f - (metrics.Ascent + metrics.Descent) / 2f;
            canvas.DrawText("Hello World", width / 2f, baseline, GfxTextAlign.Center, font, paint);
            if (label != null)
            {
                using GfxFont labelFont = new GfxFont(typeface, Math.Max(12f, height / 30f));
                float margin = labelFont.Size * 0.6f;
                canvas.DrawText(label, width - margin, height - margin - labelFont.Metrics.Descent, GfxTextAlign.Right, labelFont, labelPaint);
            }

            using GfxGpuRecording recording = recorder.Snap();
            graphite.InsertRecording(recording);
            graphite.Submit();
        }

        WebGpu.SurfacePresent(surface);
        WebGpu.TextureRelease(frame.Texture);
        return true;
    }

    /// <summary>
    /// Creates the WebGPU surface on the window's native handles, read with CodeBrix.Sdl3's
    /// <see cref="SDLNativeWindowHandles" />: an X11 window, a Wayland surface, a Win32 window (its HWND and HINSTANCE),
    /// or - on macOS - the CAMetalLayer of the window's Metal view. SDL only reports the handles; Dawn makes the surface.
    /// </summary>
    private static Surface CreateSurface(Instance instance, SDL_Window* window, IntPtr metalLayer)
    {
        SDLNativeWindowHandles handles = SDLNativeWindowHandles.FromWindow(window);
        SurfaceDescriptor descriptor = default;
        switch (handles.System)
        {
            case SDLNativeWindowSystem.X11:
            {
                SurfaceSourceXlibWindow xlib = new SurfaceSourceXlibWindow
                    { Display = (void*)handles.X11Display, Window = handles.X11Window };
                xlib.Chain.SType = SurfaceSourceXlibWindow.StructType;
                descriptor.NextInChain = &xlib.Chain;
                return WebGpu.InstanceCreateSurface(instance, &descriptor);
            }

            case SDLNativeWindowSystem.Wayland:
            {
                SurfaceSourceWaylandSurface wayland = new SurfaceSourceWaylandSurface
                    { Display = (void*)handles.WaylandDisplay, Surface = (void*)handles.WaylandSurface };
                wayland.Chain.SType = SurfaceSourceWaylandSurface.StructType;
                descriptor.NextInChain = &wayland.Chain;
                return WebGpu.InstanceCreateSurface(instance, &descriptor);
            }

            case SDLNativeWindowSystem.Windows:
            {
                SurfaceSourceWindowsHWND win32 = new SurfaceSourceWindowsHWND
                    { Hinstance = (void*)handles.Win32Instance, Hwnd = (void*)handles.Win32Hwnd };
                win32.Chain.SType = SurfaceSourceWindowsHWND.StructType;
                descriptor.NextInChain = &win32.Chain;
                return WebGpu.InstanceCreateSurface(instance, &descriptor);
            }

            case SDLNativeWindowSystem.Cocoa when metalLayer != IntPtr.Zero:
            {
                SurfaceSourceMetalLayer metal = new SurfaceSourceMetalLayer { Layer = (void*)metalLayer };
                metal.Chain.SType = SurfaceSourceMetalLayer.StructType;
                descriptor.NextInChain = &metal.Chain;
                return WebGpu.InstanceCreateSurface(instance, &descriptor);
            }

            default:
                throw new InvalidOperationException("No WebGPU surface for the SDL video driver '" + handles.VideoDriver + "'.");
        }
    }

    /// <summary>Picks BGRA8Unorm or RGBA8Unorm from the surface's formats: Graphite refuses the sRGB ones.</summary>
    private static TextureFormat ChooseFormat(Surface surface, Adapter adapter)
    {
        SurfaceCapabilities capabilities = default;
        WebGpu.SurfaceGetCapabilities(surface, adapter, &capabilities);
        TextureFormat format = TextureFormat.BGRA8Unorm;
        for (nuint i = 0; i < capabilities.FormatCount; i++)
        {
            TextureFormat candidate = capabilities.Formats[i];
            if (candidate == TextureFormat.BGRA8Unorm || candidate == TextureFormat.RGBA8Unorm)
            {
                format = candidate;
                break;
            }
        }

        WebGpu.SurfaceCapabilitiesFreeMembers(capabilities);
        return format;
    }

    /// <summary>Configures the surface for the window's size in pixels.</summary>
    private static void Configure(Surface surface, Device device, TextureFormat format, int width, int height)
    {
        if (width <= 0 || height <= 0) return;
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = device,
            Format = format,
            Usage = TextureUsage.RenderAttachment,
            Width = (uint)width,
            Height = (uint)height,
            AlphaMode = CompositeAlphaMode.Auto,
            PresentMode = PresentMode.Fifo,
        };
        WebGpu.SurfaceConfigure(surface, &configuration);
    }

    /// <summary>Prints the time since the process started, and the step that just finished.</summary>
    private static void Mark(string step)
        => Console.WriteLine(((DateTime.Now - ProcessStart).TotalMilliseconds).ToString("0").PadLeft(6) + " ms  " + step);
}
