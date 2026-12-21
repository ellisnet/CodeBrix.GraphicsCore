using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using GraphicsCoreDemo.Hud;
using GraphicsCoreDemo.Scenes;

namespace GraphicsCoreDemo.Rendering;

/// <summary>
/// One GPU device for everything: a <see cref="GraphicsContext" /> creates the Dawn device, and a Skia Graphite
/// context (<see cref="SKGraphiteContext.CreateDawn(SKGraphiteDawnBackendContext)" />) is made on the SAME instance,
/// device and queue, which the "skia-graphite" scene draws through. Each frame:
/// <list type="number">
/// <item>the scene draws its 3D picture into an RGBA16Float HDR target (1 or 4 samples, Depth32Float depth - what the
/// water's scene capture reads); bloom when the scene uses it; the tone mapper writes the final target, an RGBA8
/// texture that is both a Graphics3D texture target and a Graphite surface (<see cref="FinalTarget" />) - all one
/// frame on that target;</item>
/// <item>the scene's work between frames (Skia drawing on the same texture through Graphite);</item>
/// <item>a second frame on the final target LOADS the picture and draws the scene's 2D overlay and the HUD with the
/// sprite batch and the atlas text, so they lie on top of anything Skia drew.</item>
/// </list>
/// The frame timer times every pass. Headless runs read the final target back; live runs draw it, scaled, onto the
/// window surface.
/// </summary>
internal sealed class DemoRenderer : IDisposable
{
    /// <summary>The direction the daylight travels (the sky's sun and the key light agree).</summary>
    public static readonly Vector3 SunDirection = Vector3.Normalize(new Vector3(0.45f, -0.8f, 0.4f));

    private readonly List<string> bottomLines = new List<string>();
    private GpuTexture targetTexture;
    private string graphiteReason;

    /// <summary>Creates the device, the shared renderers and targets of the given size.</summary>
    /// <param name="assets">The Assets folder.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="headless">True for a headless run (the timer's numbers are then left out of the HUD unless <paramref name="showTimings" />).</param>
    /// <param name="showTimings">Show the measured numbers in a headless HUD.</param>
    /// <param name="renderPath">Where the work runs: a hardware GPU, or the software adapter.</param>
    /// <exception cref="GraphicsException">No adapter fits the render path, or no device could be created.</exception>
    public DemoRenderer(string assets, int width, int height, bool headless, bool showTimings, WebGpuRenderPath renderPath)
    {
        // Timestamp queries let the frame timer measure GPU time; a device without them still runs (CPU times only).
        GraphicsContextOptions options = new GraphicsContextOptions { Label = "GraphicsCoreDemo", RenderPath = renderPath };
        options.RequiredFeatures.Add(FeatureName.TimestampQuery);
        if (!GraphicsContext.TryCreate(options, out GraphicsContext context, out string reason))
        {
            Console.WriteLine("No device with timestamp queries (" + reason + "); trying without.");
            context = GraphicsContext.Create(new GraphicsContextOptions { Label = "GraphicsCoreDemo", RenderPath = renderPath });
        }

        Context = context;
        CreateGraphite();
        Headless = headless;
        ShowTimings = !headless || showTimings;
        Assets = new SceneAssets(Context, assets);
        Sprites = new SpriteBatch(Context);
        Sky = Context.CreateSkyboxRenderer();
        ToneMapper = Context.CreateToneMapper();
        ToneMapper.Operator = ToneMapOperator.KhronosPbrNeutral;
        Bloom = Context.CreateBloomRenderer();
        Timer = Context.CreateFrameTimer(new FrameTimerOptions { MaxPasses = 16, SmoothingFrames = 30 });
        Text = new HudText(Context, Assets.FontFolder);
        DaySky = Context.CreateProceduralSky(new ProceduralSkyOptions
        {
            SunDirection = SunDirection,
            ZenithColor = new Color4(0.14f, 0.32f, 0.70f),
            HorizonColor = new Color4(0.42f, 0.58f, 0.82f),
            GroundColor = new Color4(0.10f, 0.13f, 0.08f),
            Turbidity = 2f,
        });
        DuskSky = Context.CreateProceduralSky(new ProceduralSkyOptions
        {
            SunDirection = Vector3.Normalize(new Vector3(0.9f, -0.06f, 0.3f)),
            ZenithColor = new Color4(0.03f, 0.04f, 0.12f),
            HorizonColor = new Color4(0.30f, 0.14f, 0.10f),
            GroundColor = new Color4(0.02f, 0.02f, 0.03f),
            Turbidity = 4f,
        });
        Resize(width, height);
    }

    /// <summary>The graphics context; it owns the Dawn device.</summary>
    public GraphicsContext Context { get; }

    /// <summary>Skia's Graphite context on the same Dawn device, or null (<see cref="GraphiteReason" /> says why).</summary>
    public SKGraphiteContext Graphite { get; private set; }

    /// <summary>The Graphite recorder every Skia drawing of the demo records into, or null.</summary>
    public SKGraphiteRecorder Recorder { get; private set; }

    /// <summary>Why there is no Skia drawing on the device (no Graphite context, or no surface over the final target), or null.</summary>
    public string GraphiteReason => graphiteReason ?? Target?.SkiaReason;

    /// <summary>True in a headless run.</summary>
    public bool Headless { get; }

    /// <summary>True when the HUD shows the frame timer's measured numbers.</summary>
    public bool ShowTimings { get; }

    /// <summary>False hides the HUD.</summary>
    public bool ShowHud { get; set; } = true;

    /// <summary>The kit models.</summary>
    public SceneAssets Assets { get; }

    /// <summary>The sprite batch of the overlay frame.</summary>
    public SpriteBatch Sprites { get; }

    /// <summary>The skybox renderer.</summary>
    public SkyboxRenderer Sky { get; }

    /// <summary>The tone mapper (Khronos PBR Neutral).</summary>
    public ToneMapper ToneMapper { get; }

    /// <summary>The bloom renderer.</summary>
    public BloomRenderer Bloom { get; }

    /// <summary>The frame timer (every pass of every frame is timed).</summary>
    public FrameTimer Timer { get; }

    /// <summary>The HUD's fonts and glyph atlas.</summary>
    public HudText Text { get; }

    /// <summary>A late-morning procedural sky.</summary>
    public EnvironmentMap DaySky { get; }

    /// <summary>A dusk sky (for scenes lit by their own lights).</summary>
    public EnvironmentMap DuskSky { get; }

    /// <summary>The final target (RGBA8; a Graphics3D texture target and a Graphite surface on one texture).</summary>
    public FinalTarget Target { get; private set; }

    /// <summary>The HDR scene target.</summary>
    public HeadlessRenderTarget Hdr { get; private set; }

    /// <summary>The width in pixels.</summary>
    public int Width => Target.Width;

    /// <summary>The height in pixels.</summary>
    public int Height => Target.Height;

    /// <summary>Daylight: the sun as the key light, the day sky as the environment.</summary>
    /// <returns>A new lighting (the scene may change it).</returns>
    public SceneLighting DayLighting() => new SceneLighting
    {
        LightDirection = SunDirection,
        LightColor = new Color4(1f, 0.95f, 0.86f),
        LightIntensity = 1.7f,
        Environment = DaySky,
        EnvironmentIntensity = 0.85f,
    };

    /// <summary>Dusk: a faint key light and sky, for scenes lit by their own lights and glows.</summary>
    /// <returns>A new lighting.</returns>
    public SceneLighting DuskLighting() => new SceneLighting
    {
        LightDirection = Vector3.Normalize(new Vector3(0.9f, -0.25f, 0.3f)),
        LightColor = new Color4(1f, 0.6f, 0.4f),
        LightIntensity = 0.25f,
        Environment = DuskSky,
        EnvironmentIntensity = 0.6f,
    };

    /// <summary>Makes the targets again for a new size.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Resize(int width, int height)
    {
        width = Math.Max(1, width);
        height = Math.Max(1, height);
        if (Target != null && Target.Width == width && Target.Height == height) return;
        Context.WaitIdle();
        if (targetTexture != null) Sprites.Forget(targetTexture);
        targetTexture?.Dispose();
        Hdr?.Dispose();
        Target?.Dispose();
        Target = new FinalTarget(Context, Graphite, Recorder, width, height);
        Hdr = Context.CreateHeadlessTargetWithSamples(width, height, 4, TextureFormat.RGBA16Float, withDepth: true, TextureFormat.Depth32Float);
        targetTexture = Context.WrapTexture(Target, "final");
    }

    /// <summary>Renders one frame of a scene into the final target.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="sceneIndex">Its index (for the HUD).</param>
    /// <param name="time">Scene seconds.</param>
    /// <param name="delta">The step since the last frame (0 when paused).</param>
    /// <param name="paused">The scene clock is paused (for the HUD).</param>
    public void RenderFrame(DemoScene scene, int sceneIndex, double time, double delta, bool paused)
    {
        scene.Update(time, delta);
        if (Hdr.SampleCount != scene.SampleCount) Hdr.SetSampleCount(scene.SampleCount);
        SceneFrame sceneFrame = new SceneFrame(this, time, delta);
        Timer.BeginFrame();

        // Frame 1: the 3D picture, bloom, tone mapping into the final target.
        using (GraphicsFrame frame = Context.BeginFrame(Target))
        {
            sceneFrame.Frame = frame;
            scene.Render(sceneFrame);
            if (scene.UsesBloom) Bloom.Apply(frame, Hdr.Color);
            RenderPassOptions options = new RenderPassOptions { Timestamps = Timer.Pass("tone map"), Label = "tone map" };
            using (RenderPass pass = frame.BeginRenderPass(Color4.Black, null, in options))
            {
                scene.Compose(pass, sceneFrame);
            }

            frame.Submit();
        }

        // Between the frames: Skia drawing on the same texture through Graphite ...
        sceneFrame.Frame = null;
        scene.AfterScene(sceneFrame);

        // Frame 2: the 2D overlay and the HUD, on top of everything (it loads the picture).
        using (GraphicsFrame frame = Context.BeginFrame(Target))
        {
            sceneFrame.Frame = frame;
            RenderPassOptions options = new RenderPassOptions { Timestamps = Timer.Pass("overlay"), Label = "overlay" };
            using (RenderPass pass = frame.BeginRenderPass(null, null, in options))
            {
                Sprites.Begin(pass);
                scene.DrawOverlay(Sprites, Text, sceneFrame);
                Text.Flush(Sprites);
                if (ShowHud)
                {
                    bottomLines.Clear();
                    bottomLines.Add(ShowTimings
                        ? "frame timer: " + Timer.Timings
                        : "frame timer: its numbers show live (a headless render leaves them out; --timings shows them)");
                    scene.AddStats(bottomLines);
                    DemoHud.Draw(Sprites, Text, scene, sceneIndex, Width, Height, bottomLines, paused);
                }

                Text.Flush(Sprites);
                Sprites.End();
            }

            Timer.EndFrame(frame);
            frame.Submit();
        }

        Text.FrameDone();
        sceneFrame.Frame = null;
    }

    /// <summary>Draws the final target onto a window surface, scaled to fill it, and presents it.</summary>
    /// <param name="surface">The configured surface.</param>
    /// <returns>True when a frame was presented.</returns>
    public bool PresentTo(WindowSurface surface)
    {
        if (surface.TryAcquire(out RenderTargetView view) != SurfaceAcquireResult.Ready) return false;
        using (GraphicsFrame frame = Context.BeginFrame(Target))
        {
            using (RenderPass pass = frame.BeginRenderPass(view, Color4.Black, null))
            {
                Sprites.Begin(pass, null, BlendPreset.Opaque);
                Sprites.Draw(targetTexture, new RectangleF(0, 0, view.Width, view.Height), Color4.White);
                Sprites.End();
            }

            frame.Submit();
        }

        surface.Present();
        return true;
    }

    /// <summary>Reads the final target's pixels: tight rows of RGBA bytes.</summary>
    /// <returns>Width x height x 4 bytes.</returns>
    public byte[] ReadRgba()
    {
        Context.WaitIdle();
        return Target.GpuTexture.ReadPixels();
    }

    /// <summary>Releases everything, the device last.</summary>
    public void Dispose()
    {
        Context.WaitIdle();
        Text.Dispose();
        targetTexture?.Dispose();
        Hdr?.Dispose();
        Target?.Dispose();
        Recorder?.Dispose();
        Graphite?.Dispose();
        Timer.Dispose();
        Bloom.Dispose();
        ToneMapper.Dispose();
        Sky.Dispose();
        Sprites.Dispose();
        DaySky.Dispose();
        DuskSky.Dispose();
        Assets.Dispose();
        Context.Dispose();
    }

    /// <summary>
    /// Makes Skia's Graphite context on the context's own Dawn instance, device and queue (Graphite takes its own
    /// references), and one recorder. Failing is not fatal: the 3D scenes do not need it.
    /// </summary>
    private void CreateGraphite()
    {
        if (Context.Instance.IsNull)
        {
            graphiteReason = "the graphics context has no WebGPU instance";
            return;
        }

        using (SKGraphiteDawnBackendContext backend = new SKGraphiteDawnBackendContext
        {
            WgpuInstance = Context.Instance.Handle,
            WgpuDevice = Context.Device.Handle,
            WgpuQueue = Context.Queue.Handle,
        })
        {
            Graphite = SKGraphiteContext.CreateDawn(backend);
        }

        if (Graphite == null)
        {
            graphiteReason = "SKGraphiteContext.CreateDawn returned null";
            return;
        }

        Recorder = Graphite.CreateRecorder();
        if (Recorder == null) graphiteReason = "SKGraphiteContext.CreateRecorder returned null";
    }
}
