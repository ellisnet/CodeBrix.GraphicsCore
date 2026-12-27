using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.GraphicsCore.Skia;
using GraphicsCoreDemo.Rendering;

namespace GraphicsCoreDemo.Scenes;

/// <summary>
/// SKIA THROUGH GRAPHITE, ON THE SAME DEVICE: the 3D picture (animals walking round a camp fire under the day sky, the
/// camera orbiting slowly) is rendered by Graphics3D into the final target; after that frame has been submitted,
/// CodeBrix.GraphicsCore.Skia draws a 2D animation STRAIGHT ONTO THE SAME GPU TEXTURE through Skia's Graphite renderer,
/// whose context was made on the Graphics3D context's own Dawn instance, device and queue
/// (<see cref="GfxWebGpuBackendContext" />), and whose surface wraps the final target's texture
/// (<see cref="GfxGpuBackendTexture.CreateWebGpu" />). The drawing is recorded, snapped, inserted and submitted to the
/// same queue - no read-back, no upload, no second texture. Then the HUD frame lands on top of both. Shown: a title card
/// (linear gradient, rounded rectangle, text with GfxFont) sliding in and out, a ring of dots turning around a rotating
/// star path filled with a sweep gradient, a ball with a radial gradient bouncing along a dashed Bezier path, a
/// progress bar, and an image (a PNG decoded by Skia and uploaded with GfxImage.ToTextureImage). The animation loops
/// every <see cref="Loop" /> seconds.
/// </summary>
internal sealed class SkiaGraphiteScene : DemoScene
{
    /// <summary>The loop length in seconds.</summary>
    public const double Loop = 6.0;

    private static readonly GfxColor Gold = new GfxColor(255, 200, 87);

    private readonly List<ModelInstance> instances = new List<ModelInstance>();
    private readonly List<ModelInstance> walkers = new List<ModelInstance>();
    private readonly Camera camera = new Camera { FieldOfView = 0.8f, NearPlane = 0.1f, FarPlane = 200f };
    private ModelRenderer models;
    private SceneLighting lighting;
    private Model ground;
    private GfxTypeface bold;
    private GfxTypeface regular;
    private GfxImage rasterImage;
    private GfxImage gpuImage;
    private bool drawn;

    /// <inheritdoc />
    public override string Key => "skia-graphite";

    /// <inheritdoc />
    public override string Title => "Skia on Graphite over 3D, one device";

    /// <inheritdoc />
    public override string[] Legend => new[]
    {
        "CodeBrix.GraphicsCore.Skia draws the 2D animation straight onto the 3D frame's GPU texture through Skia's Graphite renderer.",
        "Graphite runs on the Graphics3D context's own Dawn device and queue: no read-back, no upload, no second texture.",
        "Paths, linear / radial / sweep gradients, a dashed Bezier, text with GfxFont (Roboto) and a PNG decoded and uploaded by Skia.",
    };

    /// <inheritdoc />
    public override double[] DefaultStills => new[] { 0.5, 1.5, 3.0, 5.2 };

    /// <inheritdoc />
    public override void Update(double time, double delta)
    {
        OrbitCamera orbit = new OrbitCamera { Target = new Vector3(0f, 0.8f, 0f), Distance = 9.5f, Pitch = 0.32f, Yaw = 0.4f + ((float)time * 0.1f) };
        orbit.Apply(camera);
        for (int index = 0; index < walkers.Count; index++)
        {
            float angle = (index * MathF.Tau / walkers.Count) + ((float)time * 0.3f);
            walkers[index].World = SceneKit.Standing(walkers[index].Model, new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle)) * 2.8f, 0.9f, angle + (MathF.PI / 2f));
        }

        Animate(instances, delta);
    }

    /// <inheritdoc />
    public override void Render(SceneFrame frame)
    {
        DrawModelsAndSky(frame, models, camera, lighting, renderer =>
        {
            foreach (ModelInstance instance in instances) renderer.Draw(instance);
        });
    }

    /// <inheritdoc />
    public override void AfterScene(SceneFrame frame)
    {
        // The 3D frame is submitted; Skia's drawing is submitted behind it on the same queue.
        drawn = Demo.Target.DrawWithSkia(canvas => DrawAnimation(canvas, frame.Width, frame.Height, frame.Time % Loop));
    }

    /// <inheritdoc />
    public override void AddStats(List<string> lines)
    {
        lines.Add(drawn
            ? "Skia on Graphite: drawn this frame (Dawn backend; " + Demo.Graphite.CurrentBudgetedBytes / 1024 + " KiB of Graphite GPU resources)"
            : "Skia on Graphite: NOT drawn - " + (Demo.GraphiteReason ?? "Graphite refused the recording"));
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        gpuImage?.Dispose();
        rasterImage?.Dispose();
        bold?.Dispose();
        regular?.Dispose();
        models?.Dispose();
        ground?.Dispose();
    }

    /// <inheritdoc />
    protected override void Setup()
    {
        models = Gpu.CreateModelRenderer();
        lighting = Demo.DayLighting();
        ground = SceneKit.Ground(Gpu, 80f, SceneKit.Color(110, 168, 84));
        instances.Add(ground.CreateInstance());
        Model fire = Demo.Assets.Prop("campfire-pit");
        instances.Add(fire.CreateInstance(SceneKit.Standing(fire, Vector3.Zero, 0.5f, 0f)));
        foreach ((string name, float x, float z, float h) in new[] { ("tree", -5f, -4f, 3.4f), ("tree-tall", 5.2f, -4.5f, 4f), ("tree-autumn", -6f, 3f, 3.2f), ("rock-a", 4f, 3f, 0.8f) })
        {
            Model model = Demo.Assets.Prop(name);
            instances.Add(model.CreateInstance(SceneKit.Standing(model, new Vector3(x, 0f, z), h, x)));
        }

        foreach (string name in new[] { "fox", "dog", "cat", "panda" })
        {
            ModelInstance walker = Demo.Assets.Animal(name).CreateInstance();
            walker.Animation.Play("walk", AnimationLoopMode.Loop, 1f, walkers.Count * 0.2f);
            walkers.Add(walker);
            instances.Add(walker);
        }

        // Skia's own font loading (the sample's Roboto files; no system font) and image decoding.
        bold = GfxTypeface.FromFile(Path.Combine(Demo.Assets.FontFolder, "Roboto-Bold.ttf"));
        regular = GfxTypeface.FromFile(Path.Combine(Demo.Assets.FontFolder, "Roboto-Regular.ttf"));
        rasterImage = GfxImage.FromEncodedData(Path.Combine(Demo.Assets.Folder, "cube-pets", "Textures", "colormap.png"));

        // Graphite draws only GPU images: upload the decoded PNG once, through the demo's recorder.
        if (rasterImage != null && Demo.Recorder != null) gpuImage = rasterImage.ToTextureImage(Demo.Recorder);
    }

    /// <summary>Draws the animation at time <paramref name="t" /> (0 to <see cref="Loop" />) for a frame size.</summary>
    private void DrawAnimation(GfxCanvas canvas, int width, int height, double t)
    {
        float u = height / 540f;
        float cardX = 40 * u;
        float cardY = 150 * u;

        // The title card: slides in, waits, slides out (a keyframe track with cubic easing).
        float slide = (float)Track(t, (0, -560), (0.9, 0, Ease.CubicOut), (4.8, 0, Ease.Linear), (5.7, -560, Ease.CubicIn));
        DrawCard(canvas, cardX + (slide * u), cardY, u);

        // A progress bar under the card.
        GfxRect track = new GfxRect(cardX, 282 * u, cardX + (260 * u), 290 * u);
        using (GfxPaint paint = new GfxPaint { IsAntialias = true, Color = new GfxColor(255, 255, 255, 60) })
        {
            canvas.DrawRoundRect(track, 4 * u, 4 * u, paint);
            paint.Color = Gold.WithAlpha(220);
            canvas.DrawRoundRect(new GfxRect(track.Left, track.Top, track.Left + Math.Max(8 * u, (float)(t / Loop) * track.Width), track.Bottom), 4 * u, 4 * u, paint);
        }

        // The ball's path: a dashed Bezier wave whose dashes march along, and the ball bouncing over it.
        float startX = 40 * u;
        float endX = width - (520 * u);
        float floor = 456 * u;
        DrawDashedWave(canvas, startX, endX, floor, u, (float)t);
        float along = (float)Track(t, (0, 0), (3, 1, Ease.BounceOut), (6, 0, Ease.CubicInOut));
        DrawBall(canvas, startX + (along * (endX - startX)), floor - (16 * u) - ((1 - along) * 120 * u), 16 * u);

        // A star path turning inside a ring of dots.
        float ringX = width - (250 * u);
        float ringY = 340 * u;
        DrawRing(canvas, ringX, ringY, u, t);

        // The image, sampled nearest so its colour blocks stay sharp.
        DrawImage(canvas, new GfxRect(width - (470 * u), 300 * u, width - (350 * u), 420 * u), u);
    }

    private void DrawCard(GfxCanvas canvas, float x, float y, float u)
    {
        GfxRect panel = new GfxRect(x, y, x + (520 * u), y + (118 * u));
        using GfxShader gradient = GfxShader.CreateLinearGradient(new GfxPoint(panel.Left, 0), new GfxPoint(panel.Right, 0), new[] { new GfxColor(20, 24, 44, 235), new GfxColor(70, 30, 100, 210) }, GfxShaderTileMode.Clamp);
        using GfxPaint fill = new GfxPaint { IsAntialias = true, Shader = gradient };
        canvas.DrawRoundRect(panel, 16 * u, 16 * u, fill);
        using GfxPaint accent = new GfxPaint { IsAntialias = true, Color = Gold };
        canvas.Save();
        canvas.ClipRoundRect(new GfxRoundRect(panel, 16 * u, 16 * u), GfxClipOperation.Intersect, true);
        canvas.DrawRect(new GfxRect(panel.Left, panel.Top, panel.Left + (9 * u), panel.Bottom), accent);
        canvas.Restore();
        using GfxFont title = new GfxFont(bold, 36 * u);
        using GfxFont subtitle = new GfxFont(regular, 21 * u);
        using GfxPaint white = new GfxPaint { IsAntialias = true, Color = GfxColors.White };
        canvas.DrawText("CodeBrix.GraphicsCore.Skia", x + (28 * u), y + (56 * u), GfxTextAlign.Left, title, white);
        canvas.DrawText("2D on Graphite, over the Graphics3D picture", x + (30 * u), y + (94 * u), GfxTextAlign.Left, subtitle, accent);
    }

    private static void DrawDashedWave(GfxCanvas canvas, float startX, float endX, float y, float u, float t)
    {
        using GfxPathBuilder builder = new GfxPathBuilder();
        builder.MoveTo(startX, y);
        int waves = 4;
        float step = (endX - startX) / waves;
        for (int index = 0; index < waves; index++)
        {
            float x0 = startX + (index * step);
            builder.CubicTo(x0 + (step * 0.3f), y - (10 * u), x0 + (step * 0.7f), y + (10 * u), x0 + step, y);
        }

        using GfxPath path = builder.Detach();
        using GfxPathEffect dash = GfxPathEffect.CreateDash(new[] { 14 * u, 9 * u }, -t * 40 * u);
        using GfxShader colours = GfxShader.CreateLinearGradient(new GfxPoint(startX, 0), new GfxPoint(endX, 0), new[] { new GfxColor(90, 200, 255), new GfxColor(255, 90, 200), Gold }, GfxShaderTileMode.Clamp);
        using GfxPaint stroke = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 4 * u, StrokeCap = GfxStrokeCap.Round, PathEffect = dash, Shader = colours };
        canvas.DrawPath(path, stroke);
    }

    private static void DrawBall(GfxCanvas canvas, float x, float y, float radius)
    {
        using GfxShader shading = GfxShader.CreateRadialGradient(new GfxPoint(x - (radius * 0.35f), y - (radius * 0.35f)), radius * 1.3f, new[] { new GfxColor(255, 230, 190), new GfxColor(255, 120, 60), new GfxColor(150, 40, 10) }, new[] { 0f, 0.55f, 1f }, GfxShaderTileMode.Clamp);
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Shader = shading };
        canvas.DrawCircle(x, y, radius, paint);
    }

    private static void DrawRing(GfxCanvas canvas, float x, float y, float u, double t)
    {
        using GfxPaint circle = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 3 * u, Color = new GfxColor(255, 255, 255, 90) };
        canvas.DrawCircle(x, y, 78 * u, circle);

        // The star: a path built point by point, turned on the canvas, filled with a sweep gradient and outlined.
        using GfxPathBuilder builder = new GfxPathBuilder();
        for (int index = 0; index < 10; index++)
        {
            double angle = (index * Math.PI / 5) - (Math.PI / 2);
            float radius = (index % 2 == 0 ? 46 : 19) * u;
            float px = (float)Math.Cos(angle) * radius;
            float py = (float)Math.Sin(angle) * radius;
            if (index == 0) builder.MoveTo(px, py);
            else builder.LineTo(px, py);
        }

        builder.Close();
        using GfxPath star = builder.Detach();
        canvas.Save();
        canvas.Translate(x, y);
        canvas.RotateDegrees((float)(t * 40));
        using GfxShader sweep = GfxShader.CreateSweepGradient(GfxPoint.Empty, new[] { new GfxColor(90, 200, 255), new GfxColor(255, 90, 200), Gold, new GfxColor(90, 200, 255) });
        using GfxPaint fill = new GfxPaint { IsAntialias = true, Shader = sweep };
        canvas.DrawPath(star, fill);
        using GfxPaint outline = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 2 * u, StrokeJoin = GfxStrokeJoin.Round, Color = GfxColors.White };
        canvas.DrawPath(star, outline);
        canvas.Restore();

        // Eight dots turning on the ring, coloured along a ramp, the leading one larger.
        GfxColor[] ramp = { new GfxColor(90, 200, 255), new GfxColor(255, 90, 200), new GfxColor(255, 220, 90) };
        using GfxPaint dot = new GfxPaint { IsAntialias = true };
        for (int index = 0; index < 8; index++)
        {
            double angle = (index * Math.PI / 4) + (t * 1.3);
            dot.Color = RampAt(ramp, index / 7f);
            canvas.DrawCircle(x + (float)(Math.Cos(angle) * 78 * u), y + (float)(Math.Sin(angle) * 78 * u), (index == 0 ? 15 : 9) * u, dot);
        }
    }

    private void DrawImage(GfxCanvas canvas, GfxRect rect, float u)
    {
        using GfxPaint frame = new GfxPaint { IsAntialias = true, Color = new GfxColor(14, 18, 30, 220) };
        GfxRect outer = GfxRect.Inflate(rect, 6 * u, 6 * u);
        canvas.DrawRoundRect(new GfxRect(outer.Left, outer.Top, outer.Right, outer.Bottom + (22 * u)), 8 * u, 8 * u, frame);
        if (gpuImage != null) canvas.DrawImage(gpuImage, rect, new GfxSamplingOptions(GfxFilterMode.Nearest));
        using GfxPaint border = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 1.5f * u, Color = Gold };
        canvas.DrawRect(rect, border);
        using GfxFont caption = new GfxFont(regular, 11 * u);
        using GfxPaint white = new GfxPaint { IsAntialias = true, Color = GfxColors.White };
        canvas.DrawText(gpuImage != null ? "a PNG, decoded by Skia" : "(image not uploaded)", rect.Left, rect.Bottom + (17 * u), GfxTextAlign.Left, caption, white);
    }

    private static GfxColor RampAt(GfxColor[] ramp, float at)
    {
        float position = Math.Clamp(at, 0f, 1f) * (ramp.Length - 1);
        int index = Math.Min(ramp.Length - 2, (int)position);
        float f = position - index;
        GfxColor a = ramp[index];
        GfxColor b = ramp[index + 1];
        return new GfxColor((byte)(a.Red + ((b.Red - a.Red) * f)), (byte)(a.Green + ((b.Green - a.Green) * f)), (byte)(a.Blue + ((b.Blue - a.Blue) * f)));
    }

    /// <summary>A keyframe track: the value at time <paramref name="t" />, each key easing in from the one before.</summary>
    private static double Track(double t, (double Time, double Value) first, params (double Time, double Value, Ease Easing)[] keys)
    {
        double previousTime = first.Time;
        double previousValue = first.Value;
        foreach ((double time, double value, Ease easing) in keys)
        {
            if (t <= time)
            {
                double f = time > previousTime ? (t - previousTime) / (time - previousTime) : 1;
                return previousValue + ((value - previousValue) * Apply(easing, Math.Clamp(f, 0, 1)));
            }

            previousTime = time;
            previousValue = value;
        }

        return previousValue;
    }

    private static double Apply(Ease easing, double f) => easing switch
    {
        Ease.CubicIn => f * f * f,
        Ease.CubicOut => 1 - Math.Pow(1 - f, 3),
        Ease.CubicInOut => f < 0.5 ? 4 * f * f * f : 1 - (Math.Pow((-2 * f) + 2, 3) / 2),
        Ease.BounceOut => BounceOut(f),
        _ => f,
    };

    private static double BounceOut(double f)
    {
        const double n = 7.5625;
        const double d = 2.75;
        if (f < 1 / d) return n * f * f;
        if (f < 2 / d) return (n * (f -= 1.5 / d) * f) + 0.75;
        if (f < 2.5 / d) return (n * (f -= 2.25 / d) * f) + 0.9375;
        return (n * (f -= 2.625 / d) * f) + 0.984375;
    }

    private enum Ease
    {
        Linear,
        CubicIn,
        CubicOut,
        CubicInOut,
        BounceOut,
    }
}
