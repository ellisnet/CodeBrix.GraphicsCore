using System;
using System.IO;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class PictureScenes
{
    /// <summary>A recorded picture of the given size.</summary>
    public static GfxPicture Record(GfxRect bounds, bool useRTree = false)
    {
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        Draw(recorder.BeginRecording(bounds, useRTree), bounds);
        return recorder.EndRecording();
    }

    private static void Draw(GfxCanvas canvas, GfxRect bounds)
    {
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.MediumVioletRed };
        canvas.DrawOval(bounds, paint);
        paint.Color = GfxColors.LightGreen;
        canvas.DrawRect(bounds.Left, bounds.Top, bounds.Width / 2, bounds.Height / 3, paint);
    }

    [Scene]
    private static byte[] pictures_and_drawables() => Scene.Picture(canvas =>
    {
        using GfxPicture picture = Record(new GfxRect(0, 0, 100, 60));
        using GfxPicture tree = Record(new GfxRect(0, 0, 100, 60), useRTree: true);
        canvas.DrawPicture(picture, 10, 10);
        GfxMatrix matrix = GfxMatrix.CreateRotationDegrees(20, 200, 50);
        using GfxPaint half = new GfxPaint { Color = new GfxColor(0, 0, 0, 100) };
        canvas.DrawPicture(tree, in matrix, half);
        canvas.DrawPicture(picture);
        using GfxData data = picture.Serialize();
        using GfxPicture read = GfxPicture.Deserialize(data);
        canvas.Save();
        canvas.Translate(10, 100);
        read.Playback(canvas);
        canvas.Restore();
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        Draw(recorder.BeginRecording(new GfxRect(0, 0, 80, 40)), new GfxRect(0, 0, 80, 40));
        using GfxDrawable drawable = recorder.EndRecordingAsDrawable();
        canvas.DrawDrawable(drawable, 150, 120);
        canvas.DrawDrawable(drawable, GfxMatrix.CreateScale(1.5f, 0.5f).PostConcat(GfxMatrix.CreateTranslation(250, 120)));
        drawable.Draw(canvas, 150, 180);
        using GfxPicture snapshot = drawable.Snapshot();
        canvas.DrawPicture(snapshot, 250, 180);
    });

    [Scene]
    private static byte[] a_drawable_of_the_application() => Scene.Picture(canvas =>
    {
        using Star star = new Star(GfxColors.Goldenrod);
        canvas.DrawDrawable(star, 10, 10);
        star.Draw(canvas, 120, 20);
        using GfxPicture snapshot = star.Snapshot();
        canvas.DrawPicture(snapshot, 230, 30);
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        GfxCanvas recording = recorder.BeginRecording(new GfxRect(0, 0, 200, 120));
        recording.DrawDrawable(star, 5, 5);
        star.Color = GfxColors.RoyalBlue;
        star.NotifyDrawingChanged();
        recording.DrawDrawable(star, 95, 5);
        using GfxPicture recorded = recorder.EndRecording();
        canvas.DrawPicture(recorded, 10, 140);
    });

    [Scene]
    private static byte[] what_a_picture_says()
    {
        using GfxPicture picture = Record(new GfxRect(1, 2, 90, 50));
        using Star star = new Star(GfxColors.Goldenrod);
        using GfxPicture snapshot = star.Snapshot();
        using MemoryStream all = new MemoryStream();
        using GfxData data = picture.Serialize();
        all.Write(data.AsSpan());
        all.Write(Encoding.UTF8.GetBytes($"{picture.CullRect} {picture.ApproximateOperationCount} {star.Bounds} {star.ApproximateBytesUsed} {snapshot.CullRect}"));
        return all.ToArray();
    }

    [Scene]
    private static byte[] a_pdf_document()
    {
        using MemoryStream stream = new MemoryStream();
        using (GfxDocument document = GfxDocument.CreatePdf(stream))
        {
            GfxCanvas canvas = document.BeginPage(200, 120);
            Draw(canvas, new GfxRect(20, 20, 180, 100));
            canvas.DrawUrlAnnotation(new GfxRect(20, 20, 100, 40), "https://example.com/");
            using (GfxFont font = new GfxFont(GfxTypeface.FromFile(Scene.Content("fonts/content-font.ttf")), 20))
            {
                canvas.DrawText("GraphicsCore", 30, 60, GfxTextAlign.Left, font, new GfxPaint());
            }

            document.EndPage();
            canvas = document.BeginPage(100, 100, new GfxRect(10, 10, 90, 90));
            Draw(canvas, new GfxRect(0, 0, 100, 100));
            document.EndPage();
            document.Close();
        }

        return stream.ToArray();
    }

    [Scene]
    private static byte[] a_pdf_document_with_metadata()
    {
        using MemoryStream stream = new MemoryStream();
        // Not PdfA: such a file has an identifier made from the time.
        GfxDocumentPdfMetadata metadata = new GfxDocumentPdfMetadata
        {
            Title = "Prüfung", Author = "Nobody", Subject = "scenes", Keywords = "a, b", Creator = "tests", Producer = "GraphicsCore", RasterDpi = 144, EncodingQuality = 80,
            // Local times about noon: SkiaSharp has the wrong zone for others.
            Creation = new DateTime(2026, 5, 6, 12, 8, 9, DateTimeKind.Local), Modified = new DateTime(2026, 5, 7, 12, 8, 9),
        };
        using (GfxDocument document = GfxDocument.CreatePdf(stream, metadata))
        {
            using GfxImage image = ImageScenes.Checkers(40, 30);
            using GfxPaint shadow = new GfxPaint { ImageFilter = GfxImageFilter.CreateDropShadow(4, 4, 2, 2, GfxColors.Black) };
            document.BeginPage(200, 120).DrawImage(image, 20, 20, GfxSamplingOptions.Default, shadow);
            document.EndPage();
            document.Close();
        }

        return stream.ToArray();
    }

    [Scene]
    private static byte[] an_svg_document()
    {
        using MemoryStream stream = new MemoryStream();
        using (GfxCanvas canvas = GfxSvgCanvas.Create(new GfxRect(0, 0, 200, 120), stream))
        {
            Draw(canvas, new GfxRect(20, 20, 180, 100));
            using GfxShader gradient = GfxShader.CreateLinearGradient(new GfxPoint(0, 0), new GfxPoint(50, 50), new[] { GfxColors.Red, GfxColors.Blue }, GfxShaderTileMode.Clamp);
            canvas.DrawCircle(50, 50, 30, new GfxPaint { Shader = gradient });
        }

        using GfxDynamicMemoryWStream memory = new GfxDynamicMemoryWStream();
        using (GfxCanvas canvas = GfxSvgCanvas.Create(new GfxRect(0, 0, 50, 50), memory)) Draw(canvas, new GfxRect(0, 0, 50, 50));
        using GfxData data = memory.DetachAsData();
        stream.Write(data.AsSpan());
        return stream.ToArray();
    }

    private sealed class Star(GfxColor color) : GfxDrawable
    {
        public GfxColor Color { get; set; } = color;

        protected internal override GfxRect OnGetBounds() => new GfxRect(0, 0, 90, 90);

        protected internal override int OnGetApproximateBytesUsed() => 77;

        protected internal override void OnDraw(GfxCanvas canvas)
        {
            using GfxPathBuilder builder = new GfxPathBuilder { FillType = GfxPathFillType.EvenOdd };
            builder.AddPoly(new[] { new GfxPoint(45, 0), new GfxPoint(72, 85), new GfxPoint(0, 32), new GfxPoint(90, 32), new GfxPoint(18, 85) });
            using GfxPath path = builder.Detach();
            using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = Color };
            canvas.DrawPath(path, paint);
        }
    }
}
