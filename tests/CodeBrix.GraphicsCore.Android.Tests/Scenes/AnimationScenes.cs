using System;
using System.Globalization;
using System.IO;
using System.Text;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using CodeBrix.GraphicsCore.Skottie;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Lottie animations at several times, their resources, and the areas that change.</summary>
internal static class AnimationScenes
{
    private const string SunriseFile = "images/Sunrise.json";

    // Four seconds: a gradient rectangle that turns inside a mask, a circle whose outline is trimmed, both under a matte.
    private const string Shapes = """
        {"v":"5.5.7","fr":25,"ip":0,"op":100,"w":200,"h":150,"assets":[],"layers":[
          {"ty":4,"ind":1,"ip":0,"op":100,"st":0,"td":1,"ks":{"p":{"a":1,"k":[{"t":0,"s":[60,75],"i":{"x":[0.5],"y":[1]},"o":{"x":[0.5],"y":[0]}},{"t":100,"s":[140,75]}]}},
           "shapes":[{"ty":"sr","sy":1,"pt":{"k":5},"p":{"k":[0,0]},"r":{"k":0},"ir":{"k":30},"or":{"k":70},"is":{"k":0},"os":{"k":0}},{"ty":"fl","c":{"k":[0,0,0,1]},"o":{"k":100}}]},
          {"ty":4,"ind":2,"ip":0,"op":100,"st":0,"tt":1,"ks":{"r":{"a":1,"k":[{"t":0,"s":[0],"i":{"x":[1],"y":[1]},"o":{"x":[0],"y":[0]}},{"t":100,"s":[180]}]},"p":{"k":[100,75]}},
           "masksProperties":[{"mode":"a","inv":false,"pt":{"k":{"c":true,"v":[[-90,-60],[90,-60],[60,60],[-60,60]],"i":[[0,0],[0,0],[0,0],[0,0]],"o":[[0,0],[0,0],[0,0],[0,0]]}},"o":{"k":80}}],"hasMask":true,
           "shapes":[{"ty":"rc","p":{"k":[0,0]},"s":{"k":[160,110]},"r":{"k":12}},{"ty":"gf","t":1,"s":{"k":[-80,0]},"e":{"k":[80,0]},"g":{"p":3,"k":{"k":[0,0.9,0.2,0.1,0.5,0.1,0.8,0.3,1,0.1,0.2,0.9]}},"o":{"k":100}}]},
          {"ty":4,"ind":3,"ip":10,"op":90,"st":0,"ks":{"p":{"k":[100,75]},"o":{"a":1,"k":[{"t":10,"s":[0],"i":{"x":[1],"y":[1]},"o":{"x":[0],"y":[0]}},{"t":30,"s":[100]}]}},
           "shapes":[{"ty":"el","p":{"k":[0,0]},"s":{"k":[130,130]}},{"ty":"tm","s":{"k":0},"e":{"a":1,"k":[{"t":10,"s":[0],"i":{"x":[1],"y":[1]},"o":{"x":[0],"y":[0]}},{"t":90,"s":[100]}]},"o":{"k":0},"m":1},
                     {"ty":"st","c":{"k":[0.2,0.1,0.5,1]},"o":{"k":100},"w":{"k":8},"lc":2,"lj":2}]}]}
        """;

    // Images: IMAGE is a data URI, "checkers.png" a file. Text: a font that the font manager is asked for.
    private const string Resources = """
        {"v":"5.5.7","fr":10,"ip":0,"op":20,"w":200,"h":120,
         "assets":[{"id":"inside","w":40,"h":30,"u":"","p":"IMAGE","e":1},{"id":"file","w":40,"h":30,"u":"","p":"checkers.png","e":0}],
         "fonts":{"list":[{"fName":"Some","fFamily":"DejaVu Sans","fStyle":"Bold","ascent":75}]},
         "layers":[
          {"ty":2,"ind":1,"refId":"inside","ip":0,"op":20,"st":0,"ks":{"p":{"a":1,"k":[{"t":0,"s":[10,10],"i":{"x":[1],"y":[1]},"o":{"x":[0],"y":[0]}},{"t":20,"s":[80,30]}]},"r":{"k":10}}},
          {"ty":2,"ind":2,"refId":"file","ip":0,"op":20,"st":0,"ks":{"p":{"k":[140,20]},"s":{"k":[120,150]}}},
          {"ty":5,"ind":3,"ip":0,"op":20,"st":0,"ks":{"p":{"k":[20,100]}},"t":{"d":{"k":[{"t":0,"s":{"s":24,"f":"Some","t":"Grüße 12","j":0,"lh":28,"ls":0,"fc":[0.1,0.3,0.2]}}]},"p":{},"m":{"g":1,"a":{"k":[0,0]}},"a":[]}},
          {"ty":1,"ind":4,"ip":0,"op":20,"st":0,"sw":200,"sh":120,"sc":"#e8e0c8","ks":{}}]}
        """;

    [Scene]
    private static byte[] the_sunrise_at_several_times()
    {
        using Animation animation = Animation.Create(Scene.Content(SunriseFile));
        using MemoryStream all = new MemoryStream();
        foreach (double part in new[] { 0, 0.1, 0.27, 0.5, 0.73, 1 })
        {
            animation.Seek(part);
            all.Write(Scene.Picture(canvas => animation.Render(canvas, new GfxRect(10, 5, 180, 300)), 190, 310));
        }

        return all.ToArray();
    }

    [Scene]
    private static byte[] shapes_masks_and_mattes()
    {
        // Each way to make an animation, and each way to choose the moment.
        using GfxData data = GfxData.CreateCopy(Encoding.UTF8.GetBytes(Shapes));
        using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes("\uFEFF" + Shapes));
        using GfxStream managed = new GfxManagedStream(new MemoryStream(Encoding.UTF8.GetBytes(Shapes)));
        using Animation one = Animation.Parse(Shapes);
        using Animation two = Animation.Create(data);
        using Animation three = Animation.Create(stream);
        using Animation four = Animation.Create(managed);
        using MemoryStream all = new MemoryStream();
        foreach (double seconds in new[] { 0, 0.5, 1.7, 3.2, 3.99 })
        {
            one.SeekFrameTime(seconds);
            two.SeekFrameTime(TimeSpan.FromSeconds(seconds));
            three.SeekFrame(seconds * 25);
            four.Seek(seconds / 4);
            all.Write(Scene.Picture(canvas =>
            {
                one.Render(canvas, new GfxRect(0, 0, 200, 150));
                two.Render(canvas, new GfxRect(200, 0, 400, 150), AnimationRenderFlags.SkipTopLevelIsolation);
                three.Render(canvas, new GfxRect(0, 150, 200, 200), AnimationRenderFlags.DisableTopLevelClipping);
                four.Render(canvas, new GfxRect(200, 150, 400, 300));
            }));
        }

        return all.ToArray();
    }

    [Scene]
    private static byte[] images_and_fonts_of_an_animation()
    {
        string folder = Directory.CreateTempSubdirectory("animation-scenes").FullName;
        try
        {
            using (GfxImage checkers = ImageScenes.Checkers(40, 30))
            using (GfxData png = checkers.Encode(GfxEncodedImageFormat.Png, 100))
            using (FileStream file = File.Create(Path.Combine(folder, "checkers.png")))
            {
                png.SaveTo(file);
            }

            string json = Resources.Replace("IMAGE", "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(Path.Combine(folder, "checkers.png"))));
            using FileResourceProvider files = new FileResourceProvider(folder, preDecode: true);
            using CachingResourceProvider cache = new CachingResourceProvider(files);
            using DataUriResourceProvider both = new DataUriResourceProvider(cache);
            using DataUriResourceProvider inside = new DataUriResourceProvider(preDecode: true);
            using FileResourceProvider missing = new FileResourceProvider(Path.Combine(folder, "missing"));
            using MemoryStream all = new MemoryStream();
            all.Write(Encoding.UTF8.GetBytes($"{missing.Handle == IntPtr.Zero} {Load(files, "checkers.png")} {Load(both, "checkers.png")} {Load(both, "no.png")} {Load(inside, "checkers.png")} {files.Load("..", Path.GetFileName(folder) + "/checkers.png")?.Size}"));
            foreach (ResourceProvider provider in new ResourceProvider[] { null, files, inside, both })
            {
                foreach (AnimationBuilderFlags flags in new[] { AnimationBuilderFlags.None, AnimationBuilderFlags.DeferImageLoading | AnimationBuilderFlags.PreferEmbeddedFonts })
                {
                    using AnimationBuilder builder = Animation.CreateBuilder(flags);
                    if (provider != null) builder.SetResourceProvider(provider);
                    if (provider == both) builder.SetFontManager(GfxFontManager.Default);
                    using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    using Animation animation = builder.Build(stream);
                    all.Write(Encoding.UTF8.GetBytes($"{builder.Stats.JsonSize} {builder.Stats.AnimatorCount}"));
                    animation.Seek(0.4);
                    all.Write(Scene.Picture(canvas => animation.Render(canvas, new GfxRect(0, 0, 400, 240))));
                }
            }

            return all.ToArray();
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Scene]
    private static byte[] what_an_animation_says()
    {
        StringBuilder text = new StringBuilder();
        foreach (string json in new[] { File.ReadAllText(Scene.Content(SunriseFile)), Shapes, Resources, Shapes.Replace("\"fr\":25", "\"fr\":29.97").Replace("\"op\":100,\"w\"", "\"op\":77.3,\"w\"") })
        {
            using Animation animation = Animation.Parse(json);
            text.AppendLine(CultureInfo.InvariantCulture, $"{animation.Duration.Ticks} {animation.Fps:R} {animation.InPoint:R} {animation.OutPoint:R} {animation.Version} {animation.Size}");
        }

        // Every duration that a frame rate can give arrives as the desktop library gives it.
        for (int frames = 1; frames < 200; frames += 7)
        {
            using Animation animation = Animation.Parse(FormattableString.Invariant($$"""{"v":"5","fr":{{(frames % 60) + 0.7}},"ip":0,"op":{{frames}},"w":10,"h":10,"layers":[]}"""));
            text.Append(animation?.Duration.Ticks).Append(' ');
        }

        text.AppendLine();
        foreach (string json in new[] { "{}", "nothing", "" })
        {
            using Animation animation = Animation.Parse(json);
            using GfxData data = GfxData.CreateCopy(Encoding.UTF8.GetBytes(json));
            using Animation created = Animation.Create(data);
            using AnimationBuilder builder = Animation.CreateBuilder();
            using Animation built = builder.Build(data);
            text.AppendLine($"{animation == null} {created == null} {built == null}");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] the_areas_that_change()
    {
        StringBuilder text = new StringBuilder();
        using InvalidationController controller = new InvalidationController();
        text.AppendLine(controller.Bounds.ToString());
        controller.Begin();
        controller.Invalidate(new GfxRect(1, 2, 30, 40), GfxMatrix.CreateScale(2, 3));
        controller.Invalidate(new GfxRect(-5, 2, 3, 4), GfxMatrix.CreateRotationDegrees(30));
        text.AppendLine(controller.Bounds.ToString());
        controller.End();
        text.AppendLine(controller.Bounds.ToString());
        controller.Reset();
        text.AppendLine(controller.Bounds.ToString());
        foreach (string json in new[] { File.ReadAllText(Scene.Content(SunriseFile)), Shapes })
        {
            using Animation animation = Animation.Parse(json);
            for (int step = 0; step <= 10; step++)
            {
                controller.Reset();
                if (step % 3 == 0) animation.Seek(step / 10.0, controller);
                else if (step % 3 == 1) animation.SeekFrame(step * animation.OutPoint / 10, controller);
                else animation.SeekFrameTime(step * animation.Duration.TotalSeconds / 10, controller);
                text.AppendLine(controller.Bounds.ToString());
            }
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private static string Load(ResourceProvider provider, string name)
    {
        using GfxData data = provider.Load(name);
        return data == null ? "nothing" : data.Size + " bytes";
    }
}
