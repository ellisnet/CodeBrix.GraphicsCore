using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using GraphicsCoreDemo.Rendering;

namespace GraphicsCoreDemo.Scenes;

/// <summary>
/// SVG ON GRAPHITE, OVER 3D: three SVG documents (in Assets/svg, written for this sample) are loaded with
/// CodeBrix.GraphicsCore.Svg (<see cref="GfxSvg" />), which parses each one into a Skia picture; after the 3D frame
/// (pets playing round a camp fire, the camera orbiting) has been submitted, the pictures are drawn through Skia's
/// Graphite renderer straight onto the same GPU texture, exactly like the skia-graphite scene draws its 2D content
/// (<see cref="FinalTarget.DrawWithSkia" />). Shown: a badge (gradients, a dashed ring, a star path, a drop-shadow
/// filter, text) that scales in with a bounce and rocks gently; a compass rose whose own SMIL animation
/// (animateTransform, animate) is driven by the scene time through <see cref="GfxSvg.SetAnimationTime" />, moving
/// along a path and turning; and a sunset card (clip path, blurred glow, mask, opacity, text) that fades in and out.
/// The SVG text uses the sample's Roboto font through a <see cref="CustomTypefaceProvider" /> - no system font.
/// </summary>
internal sealed class SvgScene : DemoScene
{
    /// <summary>The loop length in seconds.</summary>
    public const double Loop = 8.0;

    private readonly List<ModelInstance> instances = new List<ModelInstance>();
    private readonly List<ModelInstance> pets = new List<ModelInstance>();
    private readonly Camera camera = new Camera { FieldOfView = 0.8f, NearPlane = 0.1f, FarPlane = 200f };
    private readonly List<CustomTypefaceProvider> fonts = new List<CustomTypefaceProvider>();
    private ModelRenderer models;
    private SceneLighting lighting;
    private Model ground;
    private GfxSvg badge;
    private GfxSvg rose;
    private GfxSvg sunset;
    private string loadError;
    private bool drawn;

    /// <inheritdoc />
    public override string Key => "svg";

    /// <inheritdoc />
    public override string Title => "SVG documents on Graphite over 3D";

    /// <inheritdoc />
    public override string[] Legend => new[]
    {
        "CodeBrix.GraphicsCore.Svg turns SVG documents into Skia pictures; Graphite draws them onto the 3D frame's GPU texture.",
        "Badge: gradients, dashed ring, star path, drop-shadow filter, text. Rose: its own SMIL animation, driven by the scene time.",
        "Sunset: clip path, blurred glow, mask, opacity. SVG text uses the sample's Roboto font (no system font).",
    };

    /// <inheritdoc />
    public override double[] DefaultStills => new[] { 0.6, 2.0, 4.5, 7.2 };

    /// <inheritdoc />
    public override void Update(double time, double delta)
    {
        OrbitCamera orbit = new OrbitCamera { Target = new Vector3(0f, 0.8f, 0f), Distance = 9f, Pitch = 0.3f, Yaw = -0.6f + ((float)time * 0.08f) };
        orbit.Apply(camera);
        for (int index = 0; index < pets.Count; index++)
        {
            float angle = (index * MathF.Tau / pets.Count) - ((float)time * 0.35f);
            pets[index].World = SceneKit.Standing(pets[index].Model, new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle)) * 2.6f, 0.9f, angle - (MathF.PI / 2f));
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
        // The SVG pictures go onto the submitted 3D frame through Graphite, on the same queue.
        drawn = loadError == null && Demo.Target.DrawWithSkia(canvas => DrawDocuments(canvas, frame.Width, frame.Height, frame.Time));
    }

    /// <inheritdoc />
    public override void AddStats(List<string> lines)
    {
        if (loadError != null)
        {
            lines.Add("SVG: NOT loaded - " + loadError);
            return;
        }

        lines.Add(drawn
            ? "SVG on Graphite: 3 documents drawn this frame (rose: SMIL animation at the scene time)"
            : "SVG on Graphite: NOT drawn - " + (Demo.GraphiteReason ?? "Graphite refused the recording"));
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        badge?.Dispose();
        rose?.Dispose();
        sunset?.Dispose();
        foreach (CustomTypefaceProvider font in fonts) font.Dispose();
        models?.Dispose();
        ground?.Dispose();
    }

    /// <inheritdoc />
    protected override void Setup()
    {
        models = Gpu.CreateModelRenderer();
        lighting = Demo.DayLighting();
        ground = SceneKit.Ground(Gpu, 80f, SceneKit.Color(118, 172, 90));
        instances.Add(ground.CreateInstance());
        Model fire = Demo.Assets.Prop("campfire-pit");
        instances.Add(fire.CreateInstance(SceneKit.Standing(fire, Vector3.Zero, 0.5f, 0f)));
        foreach ((string name, float x, float z, float h) in new[] { ("tree-tall", -5.5f, -3.5f, 4f), ("tree", 5f, -4f, 3.4f), ("tree-autumn", 5.5f, 3.5f, 3.2f), ("rock-b", -4.2f, 3f, 0.9f), ("barrel", 2.4f, -3.2f, 0.9f) })
        {
            Model model = Demo.Assets.Prop(name);
            instances.Add(model.CreateInstance(SceneKit.Standing(model, new Vector3(x, 0f, z), h, x)));
        }

        foreach (string name in new[] { "bunny", "pig", "cat" })
        {
            ModelInstance pet = Demo.Assets.Animal(name).CreateInstance();
            pet.Animation.Play("walk", AnimationLoopMode.Loop, 1f, pets.Count * 0.3f);
            pets.Add(pet);
            instances.Add(pet);
        }

        try
        {
            string folder = Path.Combine(Demo.Assets.Folder, "svg");
            badge = Load(Path.Combine(folder, "badge.svg"));
            rose = Load(Path.Combine(folder, "rose.svg"));
            sunset = Load(Path.Combine(folder, "sunset.svg"));
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or ArgumentException)
        {
            loadError = exception.GetType().Name + ": " + exception.Message;
        }
    }

    /// <summary>Loads one document, with the sample's Roboto font as the SVG text's typeface.</summary>
    private GfxSvg Load(string path)
    {
        GfxSvg svg = new GfxSvg();
        foreach (string file in new[] { "Roboto-Regular.ttf", "Roboto-Bold.ttf" })
        {
            CustomTypefaceProvider font = new CustomTypefaceProvider(Path.Combine(Demo.Assets.FontFolder, file));
            fonts.Add(font);
            svg.Settings.TypefaceProviders.Insert(0, font);
        }

        if (svg.Load(path) == null) throw new InvalidOperationException("GfxSvg.Load returned no picture for " + Path.GetFileName(path));
        return svg;
    }

    /// <summary>Draws the three documents at scene time <paramref name="time" /> for a frame size.</summary>
    private void DrawDocuments(GfxCanvas canvas, int width, int height, double time)
    {
        float u = height / 540f;
        double t = time % Loop;

        // The badge: scales in with a bounce, rocks gently, and scales out at the end of the loop.
        float grow = (float)(t < 1.2 ? BounceOut(t / 1.2) : t > Loop - 0.6 ? 1 - ((t - (Loop - 0.6)) / 0.6) : 1);
        DrawCentered(canvas, badge, 40 * u + (120 * u), 150 * u + (125 * u), 0.95f * u * grow, (float)(Math.Sin(time * 1.4) * 8));

        // The rose: its own SMIL animation seeked to the scene time; it travels along a gentle arc and turns as a whole.
        rose.SetAnimationTime(TimeSpan.FromSeconds(time));
        rose.FlushPendingAnimationFrame();
        float along = (float)(0.5 + (0.5 * Math.Sin(time * 0.6)));
        float roseX = (width * 0.5f) - (150 * u) + (along * 200 * u);
        float roseY = 225 * u + (float)(Math.Cos(time * 0.6) * 20 * u);
        DrawCentered(canvas, rose, roseX, roseY, 0.7f * u, (float)(time * 10));

        // The sunset card: fades in, holds, fades out, through a layer with the card's opacity.
        float fade = (float)Math.Clamp(Math.Min(t / 1.0, (Loop - t) / 1.0), 0, 1);
        GfxRect cull = sunset.Picture.CullRect;
        float scale = 1.05f * u;
        float cardX = width - (cull.Width * scale) - (40 * u);
        float cardY = height - (cull.Height * scale) - (110 * u);
        using GfxPaint layer = new GfxPaint { Color = GfxColors.White.WithAlpha((byte)(fade * 255)) };
        canvas.Save();
        canvas.Translate(cardX, cardY);
        canvas.Scale(scale);
        canvas.SaveLayer(cull, layer);
        sunset.Draw(canvas);
        canvas.Restore();
        canvas.Restore();
    }

    /// <summary>Draws a document centred on a point, scaled and turned about its centre.</summary>
    private static void DrawCentered(GfxCanvas canvas, GfxSvg svg, float x, float y, float scale, float degrees)
    {
        if (scale <= 0) return;
        GfxRect cull = svg.Picture.CullRect;
        canvas.Save();
        canvas.Translate(x, y);
        canvas.RotateDegrees(degrees);
        canvas.Scale(scale);
        canvas.Translate(-cull.MidX, -cull.MidY);
        svg.Draw(canvas);
        canvas.Restore();
    }

    private static double BounceOut(double f)
    {
        const double n = 7.5625;
        const double d = 2.75;
        if (f < 1 / d) return n * f * f;
        if (f < 2 / d) return (n * (f -= 1.5 / d) * f) + 0.75;
        if (f < 2.5 / d) return (n * (f -= 2.25 / d) * f) + 0.9375;
        return (n * (f -= 2.625 / d) * f) + 0.984375;
    }
}
