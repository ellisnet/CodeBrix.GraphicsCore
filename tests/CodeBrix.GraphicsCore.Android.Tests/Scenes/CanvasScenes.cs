using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class CanvasScenes
{
    [Scene]
    private static byte[] shapes_dashes_clip_rotation_path_and_text() => Scene.Picture(canvas =>
    {
        using GfxPaint fill = new GfxPaint { IsAntialias = true, Color = GfxColors.SteelBlue };
        canvas.DrawRect(new GfxRect(10.5f, 10, 120, 80), fill);
        fill.Color = new GfxColor(200, 40, 40, 128);
        canvas.DrawOval(new GfxRect(60, 30, 220, 160), fill);
        using GfxPaint stroke = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 3, StrokeJoin = GfxStrokeJoin.Round };
        using GfxPathEffect dash = GfxPathEffect.CreateDash(new float[] { 8, 4 }, 0);
        stroke.PathEffect = dash;
        if (!ReferenceEquals(stroke.PathEffect, dash)) throw new InvalidOperationException("The path effect is another object.");
        using GfxPathBuilder builder = new GfxPathBuilder();
        builder.MoveTo(20, 200);
        builder.LineTo(150, 250);
        builder.CubicTo(200, 150, 250, 290, 380, 180);
        using GfxPath path = builder.Detach();
        int count = canvas.Save();
        canvas.ClipRect(new GfxRect(0, 0, 350, 280));
        canvas.Translate(10, -5);
        canvas.RotateDegrees(4);
        canvas.DrawPath(path, stroke);
        canvas.RestoreToCount(count);
        using GfxFont font = new GfxFont(GfxTypeface.FromFile(Scene.Content("fonts/content-font.ttf")), 28) { Subpixel = true, Edging = GfxFontEdging.Antialias };
        canvas.DrawText("GraphicsCore 123", 40, 130, GfxTextAlign.Left, font, fill);
    });

    [Scene]
    private static byte[] layers_and_clips() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.OrangeRed };
        using GfxPaint half = new GfxPaint { Color = new GfxColor(0, 0, 0, 128) };
        canvas.SaveLayer(half);
        canvas.DrawCircle(80, 80, 60, paint);
        paint.Color = GfxColors.SeaGreen;
        canvas.DrawCircle(120, 80, 60, paint);
        canvas.Restore();
        canvas.SaveLayer(new GfxRect(200, 20, 300, 90), half);
        canvas.DrawColor(GfxColors.Navy);
        canvas.Restore();
        canvas.Save();
        using (GfxPathBuilder builder = new GfxPathBuilder())
        {
            builder.AddCircle(200, 200, 70);
            using GfxPath circle = builder.Detach();
            canvas.ClipPath(circle, GfxClipOperation.Intersect, antialias: true);
        }

        canvas.ClipRect(new GfxRect(180, 180, 220, 220), GfxClipOperation.Difference);
        canvas.Clear(GfxColors.Gold);
        canvas.Restore();
        using GfxImageFilter blur = GfxImageFilter.CreateBlur(3, 3);
        using GfxPaint multiply = new GfxPaint { BlendMode = GfxBlendMode.Multiply };
        canvas.SaveLayer(new GfxCanvasSaveLayerRec { Bounds = new GfxRect(20, 180, 380, 260), Paint = multiply, Backdrop = blur });
        canvas.DrawRect(40, 190, 300, 50, paint);
        canvas.Restore();
    });

    [Scene]
    private static byte[] matrices() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Purple };
        canvas.Save();
        GfxMatrix perspective = new GfxMatrix(1.1f, 0.2f, 20, -0.1f, 0.9f, 30, 0.001f, 0.0005f, 1);
        canvas.Concat(in perspective);
        canvas.DrawRect(10, 10, 120, 90, paint);
        canvas.Restore();
        canvas.Save();
        GfxMatrix44 rotation = GfxMatrix44.CreateRotationDegrees(0.2f, 1, 0.3f, 30);
        canvas.Translate(260, 140);
        canvas.Concat(in rotation);
        canvas.Skew(0.2f, 0);
        canvas.Scale(1.5f, 0.75f);
        canvas.DrawRoundRect(new GfxRect(-50, -40, 50, 40), 14, 22, paint);
        canvas.Restore();
        canvas.SetMatrix(GfxMatrix.CreateRotationDegrees(-15, 100, 200));
        canvas.DrawRect(60, 200, 100, 30, paint);
        canvas.ResetMatrix();
        canvas.DrawRect(5, 290, 390, 5, paint);
    });

    [Scene]
    private static byte[] canvas_state()
    {
        using GfxBitmap bitmap = new GfxBitmap(123, 77);
        using GfxCanvas canvas = new GfxCanvas(bitmap);
        canvas.Save();
        canvas.Translate(3, 4);
        canvas.RotateDegrees(12);
        canvas.Scale(2, 3);
        canvas.ClipRect(new GfxRect(1, 2, 20, 11.5f), antialias: true);
        StringBuilder state = new StringBuilder();
        state.Append(CultureInfo.InvariantCulture, $"{canvas.SaveCount} {canvas.DeviceClipBounds} {canvas.LocalClipBounds} {canvas.IsClipEmpty} {canvas.IsClipRect} {canvas.QuickReject(new GfxRect(100, 100, 110, 110))} ");
        state.AppendJoin(' ', canvas.TotalMatrix.Values.Select(BitConverter.SingleToInt32Bits));
        GfxMatrix matrix = canvas.TotalMatrix;
        state.Append(CultureInfo.InvariantCulture, $" {matrix.IsInvertible} {matrix.MapPoint(5, 6)} {matrix.MapVector(5, 6)} {matrix.MapRect(new GfxRect(1, 2, 3, 4))} {matrix.MapRadius(4)} ");
        matrix.TryInvert(out GfxMatrix inverse);
        state.AppendJoin(' ', inverse.PostConcat(matrix).PreConcat(matrix).Values.Select(BitConverter.SingleToInt32Bits));
        GfxPoint[] mapped = matrix.MapPoints(new[] { new GfxPoint(1, 2), new GfxPoint(3, 4) }).Concat(matrix.MapVectors(new[] { new GfxPoint(1, 2) })).ToArray();
        state.AppendJoin(' ', mapped);
        return Encoding.UTF8.GetBytes(state.ToString());
    }

    [Scene]
    private static byte[] lines_points_and_strokes() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Style = GfxPaintStyle.Stroke, StrokeWidth = 12, Color = GfxColors.DarkCyan };
        float y = 20;
        foreach (GfxStrokeCap cap in Enum.GetValues<GfxStrokeCap>())
        {
            paint.StrokeCap = cap;
            canvas.DrawLine(20, y, 150, y + 8, paint);
            canvas.DrawPoints(GfxPointMode.Polygon, new[] { new GfxPoint(200, y), new GfxPoint(260, y + 10), new GfxPoint(300, y - 5) }, paint);
            y += 25;
        }

        foreach (GfxStrokeJoin join in Enum.GetValues<GfxStrokeJoin>())
        {
            paint.StrokeJoin = join;
            paint.StrokeMiter = 3;
            using GfxPathBuilder builder = new GfxPathBuilder();
            builder.MoveTo(20, y + 40);
            builder.LineTo(60, y);
            builder.LineTo(80, y + 40);
            builder.QuadTo(120, y - 20, 160, y + 40);
            using GfxPath path = builder.Detach();
            canvas.DrawPath(path, paint);
            y += 50;
        }

        paint.StrokeWidth = 5;
        paint.StrokeCap = GfxStrokeCap.Round;
        canvas.DrawPoints(GfxPointMode.Points, Enumerable.Range(0, 20).Select(i => new GfxPoint(220 + (i * 8), 200 + (i % 5 * 9))).ToArray(), paint);
        canvas.DrawPoint(350, 280, paint);
    });

    [Scene]
    private static byte[] shapes_of_every_kind() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Teal };
        canvas.DrawPaint(new GfxPaint { Color = GfxColors.AliceBlue });
        canvas.DrawColor(new GfxColorF(0.5f, 0.2f, 0.1f, 0.1f), GfxBlendMode.SrcOver);
        canvas.DrawArc(new GfxRect(10, 10, 110, 90), 20, 250, true, paint);
        canvas.DrawArc(new GfxRect(130, 10, 230, 90), 20, 250, false, paint);
        GfxPoint[] corners = { new GfxPoint(250, 10), new GfxPoint(380, 30), new GfxPoint(270, 100), new GfxPoint(390, 90) };
        canvas.DrawVertices(GfxVertexMode.TriangleStrip, corners, new[] { GfxColors.Red, GfxColors.Lime, GfxColors.Blue, GfxColors.Yellow }, paint);
        GfxPoint[] cubics =
        {
            new GfxPoint(20, 120), new GfxPoint(60, 100), new GfxPoint(100, 140), new GfxPoint(140, 120), new GfxPoint(160, 160), new GfxPoint(120, 200),
            new GfxPoint(140, 240), new GfxPoint(100, 220), new GfxPoint(60, 260), new GfxPoint(20, 240), new GfxPoint(0, 200), new GfxPoint(40, 160),
        };
        canvas.DrawPatch(cubics, new[] { GfxColors.Red, GfxColors.Lime, GfxColors.Blue, GfxColors.Yellow }, null, paint);
        using GfxNWayCanvas both = new GfxNWayCanvas(400, 300);
        both.AddCanvas(canvas);
        both.DrawCircle(250, 200, 40, paint);
        both.RemoveCanvas(canvas);
        both.DrawCircle(300, 200, 40, paint);
    });

    [Scene]
    private static byte[] images_on_a_canvas() => Scene.Picture(canvas =>
    {
        using GfxImage image = ImageScenes.Checkers(48, 32);
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = new GfxColor(0, 0, 0, 200) };
        canvas.DrawImage(image, 10, 10, GfxSamplingOptions.Default);
        canvas.DrawImage(image, 70.5f, 10.25f, new GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.Linear), paint);
        canvas.DrawImage(image, new GfxRect(140, 10, 240, 90), new GfxSamplingOptions(GfxCubicResampler.Mitchell), paint);
        canvas.DrawImage(image, new GfxRect(4, 4, 30, 20), new GfxRect(250, 10, 390, 90), new GfxSamplingOptions(GfxFilterMode.Linear));
        canvas.DrawImageNinePatch(image, new GfxRectI(8, 8, 40, 24), new GfxRect(10, 110, 150, 200), GfxFilterMode.Linear);
        canvas.DrawImageLattice(image, new[] { 8, 40 }, new[] { 8, 24 }, new GfxRect(160, 110, 300, 200));
        canvas.DrawAtlas(
            image,
            new[] { new GfxRect(0, 0, 16, 16), new GfxRect(16, 16, 32, 32) },
            new[] { GfxRotationScaleMatrix.CreateDegrees(2, 30, 330, 130, 8, 8), GfxRotationScaleMatrix.CreateTranslation(350, 170) },
            new[] { GfxColors.Red, GfxColors.Blue },
            GfxBlendMode.Modulate,
            new GfxSamplingOptions(GfxFilterMode.Linear));
        using GfxBitmap bitmap = GfxBitmap.FromImage(image);
        canvas.DrawBitmap(bitmap, new GfxRect(10, 220, 110, 280), GfxSamplingOptions.Default);
    });

    [Scene]
    private static byte[] blend_modes() => Scene.Picture(canvas =>
    {
        int index = 0;
        foreach (GfxBlendMode mode in Enum.GetValues<GfxBlendMode>())
        {
            GfxRect cell = GfxRect.Create(index % 8 * 50, index / 8 * 70, 46, 60);
            canvas.SaveLayer(cell, null);
            using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = new GfxColor(220, 60, 20, 200) };
            canvas.DrawOval(new GfxRect(cell.Left, cell.Top, cell.Right - 12, cell.Bottom - 12), paint);
            paint.Color = new GfxColor(20, 90, 220, 180);
            paint.BlendMode = mode;
            canvas.DrawRect(new GfxRect(cell.Left + 14, cell.Top + 14, cell.Right, cell.Bottom), paint);
            canvas.Restore();
            index++;
        }

        using GfxBlender arithmetic = GfxBlender.CreateArithmetic(0.3f, 0.4f, 0.5f, 0.1f, true);
        using GfxPaint blended = new GfxPaint { Color = GfxColors.Coral, Blender = arithmetic };
        canvas.DrawRect(300, 230, 80, 50, blended);
    });

    [Scene]
    private static byte[] regions_and_round_rectangles()
    {
        StringBuilder text = new StringBuilder();
        using GfxRoundRect round = new GfxRoundRect(new GfxRect(20, 20, 180, 120), 20, 30);
        using GfxRoundRect corners = new GfxRoundRect();
        corners.SetRectRadii(new GfxRect(40, 40, 150, 100), new[] { new GfxPoint(1, 2), new GfxPoint(12, 14), new GfxPoint(20, 5), new GfxPoint(9, 9) });
        using GfxRegion region = new GfxRegion(new GfxRectI(200, 20, 300, 100));
        region.Op(new GfxRectI(250, 60, 350, 140), GfxRegionOperation.XOR);
        region.Op(new GfxRectI(210, 30, 230, 50), GfxRegionOperation.Difference);
        using (GfxRegion.RectIterator rects = region.CreateRectIterator()) while (rects.Next(out GfxRectI rect)) text.Append(rect).Append(' ');
        using (GfxRegion.ClipIterator rects = region.CreateClipIterator(new GfxRectI(220, 40, 280, 80))) while (rects.Next(out GfxRectI rect)) text.Append(rect).Append(' ');
        using (GfxRegion.SpanIterator spans = region.CreateSpanIterator(70, 190, 360)) while (spans.Next(out int left, out int right)) text.Append(left).Append('-').Append(right).Append(' ');
        text.Append(CultureInfo.InvariantCulture, $"{region.Bounds} {region.IsComplex} {region.Contains(220, 40)} {region.QuickReject(new GfxRectI(0, 0, 9, 9))} {round.Type} {corners.Type} {corners.Radii[1]} {corners.Contains(new GfxRect(60, 60, 70, 70))}");
        using GfxRoundRect turned = corners.Transform(GfxMatrix.CreateScale(2, 0.5f));
        text.Append(CultureInfo.InvariantCulture, $" {turned.Rect} {turned.Radii[2]}");
        byte[] picture = Scene.Picture(canvas =>
        {
            using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.DarkOliveGreen };
            canvas.DrawRoundRectDifference(round, corners, paint);
            canvas.DrawRegion(region, paint);
            corners.Offset(10, 130);
            corners.Inflate(5, 5);
            canvas.Save();
            canvas.ClipRoundRect(corners, antialias: true);
            canvas.DrawColor(GfxColors.Plum);
            canvas.Restore();
            region.Translate(-10, 130);
            canvas.ClipRegion(region);
            using GfxPath boundary = region.GetBoundaryPath();
            paint.Style = GfxPaintStyle.Stroke;
            paint.StrokeWidth = 7;
            canvas.DrawPath(boundary, paint);
        });
        return picture.Concat(Encoding.UTF8.GetBytes(text.ToString())).ToArray();
    }
}
