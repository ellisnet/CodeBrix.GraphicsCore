using System;
using System.Collections.Generic;
using System.Globalization;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace GraphicsCoreDemo.Hosting;

/// <summary>The command line.</summary>
internal sealed class DemoOptions
{
    /// <summary>The help text.</summary>
    public const string Help =
        "GraphicsCoreDemo.<Linux|Windows|MacOS> [--scene <key>|all] [--size WIDTHxHEIGHT] [--no-hud] [--timings]\n"
        + "      [--render-path gpu-auto|gpu-no-fallback|cpu]\n"
        + "  --render-path where the work runs, in both modes: gpu-auto (default) a hardware GPU, or the software\n"
        + "               adapter when there is none; gpu-no-fallback a hardware GPU or a clear error; cpu the\n"
        + "               software adapter (lavapipe on Linux, WARP on Windows; macOS has none) - much slower\n"
        + "  live (default): [--seconds S] [--max-frames N] [--video-driver x11|wayland]\n"
        + "      a window at vsync; Left/Right switch scenes, Space pauses, H hides the HUD, Esc quits\n"
        + "      --seconds S / --max-frames N close the window by itself (a quick check that it runs)\n"
        + "      --tour S     go on to the next scene every S seconds\n"
        + "      --video-driver x11|wayland   Linux head only: force SDL's video driver (x11 under Wayland runs\n"
        + "               through XWayland). By default the Linux head uses SDL_VIDEO_DRIVER when it is set,\n"
        + "               otherwise wayland when WAYLAND_DISPLAY is set or XDG_SESSION_TYPE=wayland, otherwise x11;\n"
        + "               it never falls back to another driver. The Windows head uses windows, the macOS head cocoa.\n"
        + "  headless: --headless <folder> [--frames N] [--fps F] [--stills T1,T2,...]\n"
        + "      renders each chosen scene at a fixed time step (1/F s, default 30 fps; nothing reads a clock):\n"
        + "      <folder>/<scene>/still-<T>s.png for each still time (default: the scene's own) and\n"
        + "      <folder>/<scene>/frames/frame-NNNN.png, the first N frames (default 24; 0 for none)\n"
        + "  --timings    headless: show the frame timer's measured numbers in the HUD (they differ run to run, so\n"
        + "               by default a headless HUD leaves them out and the pictures are the same every time)\n"
        + "  --list       the scenes";

    /// <summary>The folder for headless output, or null for the live window.</summary>
    public string HeadlessFolder { get; private set; }

    /// <summary>The scene key, "all", or null (the first scene live, every scene headless).</summary>
    public string Scene { get; private set; }

    /// <summary>Frames of the numbered sequence per scene (headless).</summary>
    public int SequenceFrames { get; private set; } = 24;

    /// <summary>Frames per second of scene time (headless).</summary>
    public double FramesPerSecond { get; private set; } = 30;

    /// <summary>Still times in seconds, or null for each scene's own.</summary>
    public double[] Stills { get; private set; }

    /// <summary>The width in pixels (0 = the mode's default).</summary>
    public int Width { get; private set; }

    /// <summary>The height in pixels (0 = the mode's default).</summary>
    public int Height { get; private set; }

    /// <summary>Live: close after this many seconds (0 = only on Escape or close).</summary>
    public double Seconds { get; private set; }

    /// <summary>Live: close after this many presented frames (0 = no limit).</summary>
    public int MaxFrames { get; private set; }

    /// <summary>Live: go on to the next scene every this many seconds (0 = never).</summary>
    public double Tour { get; private set; }

    /// <summary>Live, Linux head only: the SDL video driver to force, or null (the head chooses).</summary>
    public string VideoDriver { get; private set; }

    /// <summary>Where the work runs: a hardware GPU, or the software adapter (default <see cref="WebGpuRenderPath.GpuAuto" />).</summary>
    public WebGpuRenderPath RenderPath { get; private set; } = WebGpuRenderPath.GpuAuto;

    /// <summary>False hides the HUD.</summary>
    public bool Hud { get; private set; } = true;

    /// <summary>Headless: show the measured timings.</summary>
    public bool Timings { get; private set; }

    /// <summary>--list was given.</summary>
    public bool ListScenes { get; private set; }

    /// <summary>--help was given.</summary>
    public bool ShowHelp { get; private set; }

    /// <summary>Parses the arguments.</summary>
    /// <param name="args">The arguments.</param>
    /// <returns>The options.</returns>
    /// <exception cref="ArgumentException">An argument is unknown or its value is missing or bad.</exception>
    public static DemoOptions Parse(string[] args)
    {
        DemoOptions options = new DemoOptions();
        for (int index = 0; index < args.Length; index++)
        {
            string name = args[index];
            string Value()
            {
                if (index + 1 >= args.Length) throw new ArgumentException(name + " needs a value.");
                return args[++index];
            }

            switch (name)
            {
                case "--headless":
                    options.HeadlessFolder = Value();
                    break;
                case "--scene":
                    options.Scene = Value().ToLowerInvariant();
                    break;
                case "--frames":
                    options.SequenceFrames = Math.Max(0, int.Parse(Value(), CultureInfo.InvariantCulture));
                    break;
                case "--fps":
                    options.FramesPerSecond = Math.Clamp(double.Parse(Value(), CultureInfo.InvariantCulture), 1, 240);
                    break;
                case "--stills":
                    List<double> stills = new List<double>();
                    foreach (string item in Value().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        stills.Add(Math.Max(0, double.Parse(item, CultureInfo.InvariantCulture)));
                    }

                    options.Stills = stills.ToArray();
                    break;
                case "--size":
                    string[] parts = Value().Split('x', 'X');
                    if (parts.Length != 2) throw new ArgumentException("--size takes WIDTHxHEIGHT.");
                    options.Width = Math.Max(64, int.Parse(parts[0], CultureInfo.InvariantCulture));
                    options.Height = Math.Max(64, int.Parse(parts[1], CultureInfo.InvariantCulture));
                    break;
                case "--seconds":
                    options.Seconds = double.Parse(Value(), CultureInfo.InvariantCulture);
                    break;
                case "--max-frames":
                    options.MaxFrames = Math.Max(0, int.Parse(Value(), CultureInfo.InvariantCulture));
                    break;
                case "--tour":
                    options.Tour = Math.Max(0, double.Parse(Value(), CultureInfo.InvariantCulture));
                    break;
                case "--video-driver":
                    options.VideoDriver = Value();
                    break;
                case "--render-path":
                    string path = Value();
                    options.RenderPath = path switch
                    {
                        "gpu-auto" => WebGpuRenderPath.GpuAuto,
                        "gpu-no-fallback" => WebGpuRenderPath.GpuNoFallback,
                        "cpu" => WebGpuRenderPath.Cpu,
                        _ => throw new ArgumentException("Unknown render path '" + path + "': --render-path takes gpu-auto, gpu-no-fallback or cpu."),
                    };
                    break;
                case "--no-hud":
                    options.Hud = false;
                    break;
                case "--timings":
                    options.Timings = true;
                    break;
                case "--list":
                    options.ListScenes = true;
                    break;
                case "--help":
                case "-h":
                    options.ShowHelp = true;
                    break;
                default:
                    throw new ArgumentException("Unknown argument '" + name + "'.");
            }
        }

        return options;
    }
}
