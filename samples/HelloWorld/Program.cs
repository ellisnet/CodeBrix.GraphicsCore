using System;
using System.Diagnostics;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.Sdl3;
using static CodeBrix.Sdl3.SDL3;

namespace HelloWorld;

/// <summary>
/// "Hello World" in a window, with the minimum of the stack: SDL3 opens the window, Dawn makes the WebGPU device and the
/// window's surface, and Skia's Graphite renderer draws the text straight into the surface's texture. No Graphics3D, no
/// SVG. It prints how long each start-up step took, measured from the moment the process started, up to the first
/// frame presented.
/// <code>
///   dotnet run --project samples/HelloWorld                          the window, until it is closed (or Escape)
///   dotnet run --project samples/HelloWorld -- --exit-after-first-frame
/// </code>
/// </summary>
internal static unsafe class Program
{
    private static readonly DateTime ProcessStart = Process.GetCurrentProcess().StartTime;

    private static int Main(string[] args)
    {
        bool exitAfterFirstFrame = Array.IndexOf(args, "--exit-after-first-frame") >= 0;
        Mark("Main entered (.NET runtime start-up)");

        // 1. The font, copied to Fonts/ in the output from the CodeBrix.Platform.Fonts.Roboto package. Without it Skia
        //    would quietly fall back to a system font, so a missing file stops the program before anything is opened.
        string fontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "Roboto-Regular.ttf");
        using SKTypeface typeface = SKTypeface.FromFile(fontPath);
        if (typeface == null)
        {
            Console.Error.WriteLine("The font could not be loaded: " + fontPath);
            return 1;
        }

        using SKPaint paint = new SKPaint { IsAntialias = true, Color = SKColors.White };
        Mark("font loaded (" + typeface.FamilyName + ")");

        // 2. SDL3 opens the window.
        if (!SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO))
        {
            Console.Error.WriteLine("SDL_Init failed: " + SDL_GetError());
            return 1;
        }

        Mark("SDL video initialised (" + SDL_GetCurrentVideoDriver() + ")");
        SDL_Window* window = SDL_CreateWindow("Hello World", 800, 450,
            SDL_WindowFlags.SDL_WINDOW_RESIZABLE | SDL_WindowFlags.SDL_WINDOW_HIGH_PIXEL_DENSITY);
        if (window == null)
        {
            Console.Error.WriteLine("SDL_CreateWindow failed: " + SDL_GetError());
            SDL_Quit();
            return 1;
        }

        Mark("window created");

        // 3. WebGPU on Dawn: instance, adapter, device, queue.
        CodeBrixWebGpuNative.EnsureLoaded();
        InstanceDescriptor instanceDescriptor = default;
        Instance instance = WebGpu.CreateInstance(&instanceDescriptor);
        Adapter adapter = Gpu.RequestAdapter(instance);
        Device device = Gpu.RequestDevice(instance, adapter);
        Queue queue = WebGpu.DeviceGetQueue(device);
        Mark("WebGPU instance, adapter and device");

        // 4. The window's WebGPU surface, from the native handles SDL reports, in a format Graphite can draw into.
        Surface surface = CreateSurface(instance, window);
        TextureFormat format = ChooseFormat(surface, adapter);
        SKColorType colorType = format == TextureFormat.BGRA8Unorm ? SKColorType.Bgra8888 : SKColorType.Rgba8888;
        int width, height;
        SDL_GetWindowSizeInPixels(window, &width, &height);
        Configure(surface, device, format, width, height);
        Mark("WebGPU window surface configured (" + format + ", " + width + "x" + height + ")");

        // 5. Skia's Graphite renderer on the same device.
        using SKGraphiteDawnBackendContext backend = new SKGraphiteDawnBackendContext
            { WgpuInstance = instance.Handle, WgpuDevice = device.Handle, WgpuQueue = queue.Handle };
        using SKGraphiteContext graphite = SKGraphiteContext.CreateDawn(backend);
        using SKGraphiteRecorder recorder = graphite.CreateRecorder();
        Mark("Graphite context and recorder");

        // 6. Draw once, then sleep in SDL_WaitEvent; draw again only when the window is resized or exposed.
        if (!Draw(surface, graphite, recorder, colorType, typeface, paint, width, height))
            Console.Error.WriteLine("The first frame could not be drawn.");
        Mark("first frame presented");

        bool running = !exitAfterFirstFrame;
        while (running)
        {
            SDL_Event e;
            if (!SDL_WaitEvent(&e)) break;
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
                    Draw(surface, graphite, recorder, colorType, typeface, paint, width, height);
                    break;
                case SDL_EventType.SDL_EVENT_WINDOW_EXPOSED:
                    Draw(surface, graphite, recorder, colorType, typeface, paint, width, height);
                    break;
            }
        }

        WebGpu.SurfaceUnconfigure(surface);
        WebGpu.SurfaceRelease(surface);
        WebGpu.QueueRelease(queue);
        WebGpu.DeviceRelease(device);
        WebGpu.AdapterRelease(adapter);
        WebGpu.InstanceRelease(instance);
        SDL_DestroyWindow(window);
        SDL_Quit();
        return 0;
    }

    /// <summary>Draws "Hello World" centred in the window's current texture and presents it.</summary>
    private static bool Draw(Surface surface, SKGraphiteContext graphite, SKGraphiteRecorder recorder, SKColorType colorType,
        SKTypeface typeface, SKPaint paint, int width, int height)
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

        using (SKGraphiteBackendTexture target = SKGraphiteBackendTexture.CreateDawn(frame.Texture.Handle))
        using (SKSurface canvasSurface = SKSurface.Create(recorder, target, colorType))
        using (SKFont font = new SKFont(typeface, Math.Min(width / 6f, height / 3f)))
        {
            SKCanvas canvas = canvasSurface.Canvas;
            canvas.Clear(SKColors.MidnightBlue);
            SKFontMetrics metrics = font.Metrics;
            float baseline = height / 2f - (metrics.Ascent + metrics.Descent) / 2f;
            canvas.DrawText("Hello World", width / 2f, baseline, SKTextAlign.Center, font, paint);
            using SKGraphiteRecording recording = recorder.Snap();
            graphite.InsertRecording(recording);
            graphite.Submit();
        }

        WebGpu.SurfacePresent(surface);
        WebGpu.TextureRelease(frame.Texture);
        return true;
    }

    /// <summary>Creates the WebGPU surface on the window's X11 window or Wayland surface.</summary>
    private static Surface CreateSurface(Instance instance, SDL_Window* window)
    {
        SDL_PropertiesID properties = SDL_GetWindowProperties(window);
        SurfaceDescriptor descriptor = default;
        if (SDL_GetCurrentVideoDriver() == "wayland")
        {
            SurfaceSourceWaylandSurface wayland = new SurfaceSourceWaylandSurface
            {
                Display = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_DISPLAY_POINTER, IntPtr.Zero),
                Surface = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_SURFACE_POINTER, IntPtr.Zero),
            };
            wayland.Chain.SType = SurfaceSourceWaylandSurface.StructType;
            descriptor.NextInChain = &wayland.Chain;
            return WebGpu.InstanceCreateSurface(instance, &descriptor);
        }

        SurfaceSourceXlibWindow xlib = new SurfaceSourceXlibWindow
        {
            Display = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_X11_DISPLAY_POINTER, IntPtr.Zero),
            Window = (ulong)SDL_GetNumberProperty(properties, SDL_PROP_WINDOW_X11_WINDOW_NUMBER, 0),
        };
        xlib.Chain.SType = SurfaceSourceXlibWindow.StructType;
        descriptor.NextInChain = &xlib.Chain;
        return WebGpu.InstanceCreateSurface(instance, &descriptor);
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
