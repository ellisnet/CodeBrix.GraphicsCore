using System;
using System.Globalization;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class PathScenes
{
    private static GfxPath Mixed()
    {
        using GfxPathBuilder builder = new GfxPathBuilder { FillType = GfxPathFillType.EvenOdd };
        builder.MoveTo(20, 20);
        builder.RLineTo(60, 10);
        builder.RQuadTo(30, 30, 0, 60);
        builder.ConicTo(60, 160, 20, 110, 0.7f);
        builder.RCubicTo(-20, -10, 10, -40, 0, -50);
        builder.Close();
        builder.RMoveTo(120, 0);
        builder.ArcTo(new GfxRect(120, 20, 200, 90), 30, 200, false);
        builder.ArcTo(210, 60, 220, 120, 15);
        builder.ArcTo(20, 30, 15, GfxPathArcSize.Large, GfxPathDirection.CounterClockwise, 160, 130);
        builder.AddOval(new GfxRect(30, 40, 60, 90), GfxPathDirection.CounterClockwise);
        builder.AddRect(new GfxRect(230, 20, 300, 60));
        builder.AddRect(new GfxRect(240, 30, 290, 50), GfxPathDirection.CounterClockwise, 2);
        builder.AddRoundRect(new GfxRect(230, 70, 300, 120), 12, 8);
        builder.AddArc(new GfxRect(310, 20, 380, 90), 10, 300);
        builder.AddCircle(345, 130, 20);
        return builder.Detach();
    }

    [Scene]
    private static byte[] path_building() => Scene.Picture(canvas =>
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.DarkGreen };
        using GfxPath path = Mixed();
        canvas.DrawPath(path, paint);
        paint.Style = GfxPaintStyle.Stroke;
        paint.StrokeWidth = 5;
        using GfxPathBuilder builder = new GfxPathBuilder();
        builder.AddPath(path, 5, 140);
        builder.AddPath(path, GfxMatrix.CreateScale(0.3f, 0.3f).PostConcat(GfxMatrix.CreateTranslation(280, 200)), GfxPathAddMode.Extend);
        using GfxPath sum = builder.Snapshot();
        canvas.DrawPath(sum, paint);
        using GfxPath outline = paint.GetFillPath(path);
        paint.Style = GfxPaintStyle.Fill;
        paint.Color = new GfxColor(200, 0, 0, 80);
        canvas.DrawPath(outline, paint);
    });

    [Scene]
    private static byte[] what_a_path_says()
    {
        StringBuilder text = new StringBuilder();
        using GfxPath path = Mixed();
        using GfxPath copy = new GfxPath(path);
        copy.Transform(GfxMatrix.CreateRotationDegrees(10));
        using GfxPath moved = new GfxPath();
        path.Transform(GfxMatrix.CreateTranslation(10, 20), moved);
        foreach (GfxPath one in new[] { path, copy, moved })
        {
            text.Append(CultureInfo.InvariantCulture, $"{one.VerbCount} {one.PointCount} {one.FillType} {one.Bounds} {one.TightBounds} {one.IsConvex} {one.SegmentMasks} {one.Contains(40, 50)} {one.Contains(250, 40)}\n");
            for (int i = 0; i < one.PointCount; i++) text.Append(CultureInfo.InvariantCulture, $"{one.GetPoint(i)} ");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }
}
