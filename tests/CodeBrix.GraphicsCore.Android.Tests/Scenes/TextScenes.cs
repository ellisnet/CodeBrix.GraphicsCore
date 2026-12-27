using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class TextScenes
{
    private static GfxTypeface Inter => GfxTypeface.FromFile(Scene.Content("fonts/InterVariable.ttf"));

    [Scene]
    private static byte[] fonts_and_edging() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Black };
        using GfxTypeface typeface = Inter;
        float y = 24;
        foreach (GfxFontEdging edging in Enum.GetValues<GfxFontEdging>())
        {
            foreach (GfxFontHinting hinting in Enum.GetValues<GfxFontHinting>())
            {
                using GfxFont font = new GfxFont(typeface, 15, 1.1f, -0.1f) { Edging = edging, Hinting = hinting, Subpixel = hinting == GfxFontHinting.None, Embolden = edging == GfxFontEdging.Alias };
                canvas.DrawText("Hamburgefonstiv ÄÖÜ 0123", 10.3f, y, GfxTextAlign.Left, font, paint);
                y += 21;
            }
        }

        using GfxFont system = new GfxFont(GfxTypeface.Default, 20);
        canvas.DrawText("the default typeface", 200, 290, GfxTextAlign.Center, system, paint);
    });

    [Scene]
    private static byte[] typefaces_from_data_and_streams() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Black };
        using GfxData data = GfxData.Create(Scene.Content("fonts/InterVariable.ttf"));
        using GfxTypeface fromData = GfxTypeface.FromData(data);
        using FileStream file = File.OpenRead(Scene.Content("fonts/content-font.ttf"));
        using GfxTypeface fromStream = GfxTypeface.FromStream(file);
        float y = 40;
        foreach (GfxTypeface typeface in new[] { fromData, fromStream, GfxTypeface.FromFamilyName("DejaVu Sans", GfxFontStyle.Bold), GfxTypeface.FromFamilyName("no such family") })
        {
            using GfxFont font = new GfxFont(typeface, 26);
            canvas.DrawText("Typeface " + typeface.UnitsPerEm, 10, y, GfxTextAlign.Left, font, paint);
            y += 45;
        }
    });

    [Scene]
    private static byte[] text_blobs() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.DarkBlue };
        using GfxFont font = new GfxFont(Inter, 22) { Subpixel = true };
        ushort[] glyphs = font.GetGlyphs("GraphicsCore");
        float[] advances = font.GetGlyphOffsets(glyphs);
        using GfxTextBlobBuilder builder = new GfxTextBlobBuilder();
        builder.AddRun(glyphs, font, new GfxPoint(10, 40));
        builder.AddHorizontalRun(glyphs, font, advances.Select(x => x * 1.2f).ToArray(), 80);
        builder.AddPositionedRun(glyphs, font, advances.Select((x, i) => new GfxPoint(20 + x, 120 + (i % 3 * 6))).ToArray());
        builder.AddRotationScaleRun(glyphs, font, advances.Select((x, i) => GfxRotationScaleMatrix.CreateDegrees(1, i * 5, 20 + (x * 1.4f), 170, 0, 0)).ToArray());
        using GfxTextBlob blob = builder.Build();
        canvas.DrawText(blob, 5, 5, paint);
        using GfxPathBuilder curve = new GfxPathBuilder();
        curve.MoveTo(20, 260);
        curve.QuadTo(180, 190, 380, 280);
        using GfxPath path = curve.Detach();
        canvas.DrawTextOnPath("Text on a curved path", path, new GfxPoint(0, 0), true, GfxTextAlign.Left, font, paint);
        canvas.DrawTextOnPath("unwarped", path, new GfxPoint(210, -20), false, GfxTextAlign.Left, font, paint);
    });

    [Scene]
    private static byte[] glyph_paths() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, Color = GfxColors.Black };
        using GfxFont font = new GfxFont(Inter, 60);
        using (GfxPath one = font.GetGlyphPath(font.GetGlyph('g')))
        {
            canvas.Translate(10, 70);
            canvas.DrawPath(one, paint);
        }

        using (GfxPath text = font.GetTextPath("Path", new GfxPoint(60, 0))) canvas.DrawPath(text, paint);
        using (GfxPath positioned = font.GetTextPath("ab", new[] { new GfxPoint(230, 0), new GfxPoint(300, 40) })) canvas.DrawPath(positioned, paint);
        int index = 0;
        font.GetGlyphPaths(font.GetGlyphs("Core "), (path, matrix) =>
        {
            canvas.Save();
            canvas.Translate((index++ * 50) + 10, 120);
            canvas.Concat(in matrix);
            if (path != null) canvas.DrawPath(path, paint);
            path?.Dispose();
            canvas.Restore();
        });
    });

    [Scene]
    private static byte[] measurements()
    {
        StringBuilder text = new StringBuilder();
        using GfxPaint stroke = new GfxPaint { Style = GfxPaintStyle.Stroke, StrokeWidth = 3 };
        using GfxFont font = new GfxFont(Inter, 17.5f) { Subpixel = true, LinearMetrics = true, BaselineSnap = false, EmbeddedBitmaps = true, ForceAutoHinting = false, SkewX = 0.1f, ScaleX = 1.2f };
        const string Sample = "Wörter, 日本 and more";
        GfxFontMetrics metrics = font.Metrics;
        float width = font.MeasureText(Sample, out GfxRect bounds, stroke);
        text.Append(CultureInfo.InvariantCulture, $"{font.Spacing} {metrics.Ascent} {metrics.Descent} {metrics.Leading} {metrics.Top} {metrics.Bottom} {metrics.XHeight} {metrics.CapHeight} {metrics.UnderlinePosition} {metrics.StrikeoutThickness} {metrics.AverageCharacterWidth} {metrics.MaxCharacterWidth}\n");
        text.Append(CultureInfo.InvariantCulture, $"{width} {bounds} {font.MeasureText(Sample)} {font.CountGlyphs(Sample)} {font.BreakText(Sample, 60, out float broken)} {broken} {font.ContainsGlyphs(Sample)}\n");
        text.AppendJoin(' ', font.GetGlyphs(Sample)).AppendJoin(' ', font.GetGlyphPositions(Sample, new GfxPoint(3, 4))).AppendJoin(' ', font.GetGlyphOffsets(Sample, 2));
        float[] widths = font.GetGlyphWidths(Sample, out GfxRect[] each, stroke);
        text.AppendJoin(' ', widths).AppendJoin(' ', each);
        text.Append(CultureInfo.InvariantCulture, $"{font.Size} {font.ScaleX} {font.SkewX} {font.Edging} {font.Hinting} {font.Subpixel} {font.LinearMetrics} {font.BaselineSnap} {font.EmbeddedBitmaps} {font.ForceAutoHinting} {font.Embolden} {ReferenceEquals(font.Typeface, font.Typeface)}");
        using GfxTextBlob blob = GfxTextBlob.Create("Intercepts", font);
        text.Append(CultureInfo.InvariantCulture, $"{blob.Bounds} {blob.CountIntercepts(-3, 0)}").AppendJoin(' ', blob.GetIntercepts(-3, 0));
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] shaped_text() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Black };
        using GfxTypeface typeface = Inter;
        using GfxFont font = new GfxFont(typeface, 30) { Subpixel = true };
        using GfxShaper shaper = new GfxShaper(typeface);
        canvas.DrawShapedText(shaper, "AVATAR To Wa -> fi 1/2", 10, 50, GfxTextAlign.Left, font, paint);
        using Buffer buffer = new Buffer();
        buffer.AddUtf8("Kerning: AV");
        buffer.GuessSegmentProperties();
        GfxShaper.Result result = shaper.Shape(buffer, 10, 100, font);
        using GfxTextBlobBuilder builder = new GfxTextBlobBuilder();
        builder.AddPositionedRun(result.Codepoints.Select(c => (ushort)c).ToArray(), font, result.Points);
        using GfxTextBlob blob = builder.Build();
        canvas.DrawText(blob, 0, 0, paint);
    });

    [Scene]
    private static byte[] shaping_results()
    {
        StringBuilder text = new StringBuilder();
        using Blob blob = Blob.FromFile(Scene.Content("fonts/InterVariable.ttf"));
        blob.MakeImmutable();
        using Face face = new Face(blob, 0) { Index = 0, UnitsPerEm = 2048 };
        using Font font = new Font(face);
        font.SetScale(1000, 1000);
        font.SetFunctionsOpenType();
        foreach (Feature[] features in new[] { Array.Empty<Feature>(), new[] { new Feature(new Tag('k', 'e', 'r', 'n'), 0) } })
        {
            using Buffer buffer = new Buffer();
            buffer.AddUtf8("AVATAR ffi Ẅ ->");
            buffer.GuessSegmentProperties();
            font.Shape(buffer, features);
            text.Append(CultureInfo.InvariantCulture, $"{buffer.Length} {buffer.Direction} {buffer.ContentType}\n");
            foreach (GlyphInfo info in buffer.GlyphInfos) text.Append(CultureInfo.InvariantCulture, $"{info.Codepoint}/{info.Cluster} ");
            foreach (GlyphPosition position in buffer.GlyphPositions) text.Append(CultureInfo.InvariantCulture, $"{position.XAdvance},{position.YAdvance},{position.XOffset},{position.YOffset} ");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }
}
