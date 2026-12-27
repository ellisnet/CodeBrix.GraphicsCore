using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

internal static class CloneTestData
{
    public static GfxPaint CreatePaint()
    {
        return new GfxPaint
        {
            Style = GfxPaintStyle.Stroke,
            IsAntialias = true,
            IsDither = true,
            StrokeWidth = 2,
            StrokeCap = GfxStrokeCap.Round,
            StrokeJoin = GfxStrokeJoin.Bevel,
            StrokeMiter = 3,
            Typeface = GfxTypeface.FromFamilyName("Test", GfxFontStyleWeight.Bold, GfxFontStyleWidth.Condensed, GfxFontStyleSlant.Italic),
            TextSize = 14,
            TextAlign = GfxTextAlign.Center,
            LcdRenderText = true,
            SubpixelText = true,
            TextEncoding = GfxTextEncoding.Utf16,
            Color = new GfxColor(1, 2, 3, 4),
            Shader = GfxShader.CreateColor(new GfxColor(5, 6, 7, 8), GfxColorSpace.Srgb),
            ColorFilter = GfxColorFilter.CreateBlendMode(new GfxColor(9, 10, 11, 12), GfxBlendMode.Src),
            ImageFilter = GfxImageFilter.CreateBlur(1f, 2f),
            PathEffect = GfxPathEffect.CreateDash(new float[] { 1f, 2f, 3f }, 0.5f),
            BlendMode = GfxBlendMode.Multiply,
            FilterQuality = GfxFilterQuality.High
        };
    }

    public static GfxPath CreatePath()
    {
        var path = new GfxPath { FillType = GfxPathFillType.EvenOdd };
        path.MoveTo(1, 2);
        path.LineTo(3, 4);
        path.AddRect(GfxRect.Create(0, 0, 10, 20));
        path.AddPoly(new[] { new GfxPoint(1, 1), new GfxPoint(2, 2) }, true);
        return path;
    }

    public static GfxImage CreateImage()
        => new GfxImage { Data = new byte[] { 1, 2, 3, 4 }, Width = 10, Height = 20 };

    public static GfxTextBlob CreateTextBlob()
        => GfxTextBlob.CreatePositioned("Text", new[] { new GfxPoint(1, 2), new GfxPoint(3, 4) });

    public static ClipPath CreateClipPath()
    {
        var clip = new ClipPath
        {
            Transform = GfxMatrix.CreateScale(2, 3),
            Clip = new ClipPath()
        };

        clip.Clips!.Add(new PathClip
        {
            Path = CreatePath(),
            Transform = GfxMatrix.CreateTranslation(1, 2),
            Clip = clip.Clip
        });

        clip.Clip!.Clips!.Add(new PathClip
        {
            Path = CreatePath()
        });

        return clip;
    }

    public static GfxPicture CreatePicture()
    {
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(CreatePath(), CreatePaint())
        };

        return new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);
    }

    public static LinearGradientShader CreateLinearGradientShader()
    {
        return (LinearGradientShader)GfxShader.CreateLinearGradient(
            new GfxPoint(0, 0),
            new GfxPoint(1, 1),
            new[] { new GfxColorF(1f, 0f, 0f, 1f), new GfxColorF(0f, 1f, 0f, 1f) },
            GfxColorSpace.Srgb,
            new[] { 0f, 1f },
            GfxShaderTileMode.Clamp,
            GfxMatrix.CreateScale(1, 2));
    }

    public static GfxColorFilter CreateColorMatrixFilter()
        => GfxColorFilter.CreateColorMatrix(new float[] { 1f, 0f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 0f, 1f, 0f });

    public static GfxImageFilter CreateLeafImageFilter()
        => GfxImageFilter.CreateBlur(1f, 2f);

    public static GfxPictureRecorder CreateRecorderWithCommand()
    {
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        canvas.DrawText("Draw", 1, 2, CreatePaint());
        return recorder;
    }
}
