using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class PaintScenes
{
    private static readonly GfxColor[] Colors = { GfxColors.Red, new GfxColor(255, 220, 0, 120), GfxColors.Blue };

    private static readonly GfxColorF[] ColorFs = { new GfxColorF(1, 0, 0), new GfxColorF(0.2f, 0.9f, 0.1f, 0.5f), new GfxColorF(0, 0, 1) };

    private static readonly float[] Positions = { 0, 0.3f, 1 };

    // Draws one cell for each: a rounded rectangle, 90 by 65, in its own coordinates.
    private static byte[] Cells(IEnumerable<Func<GfxPaint>> paints) => Scene.Picture(
        canvas =>
        {
            int index = 0;
            foreach (Func<GfxPaint> create in paints)
            {
                using GfxPaint paint = create();
                paint.IsAntialias = true;
                canvas.Save();
                canvas.Translate((index % 6 * 100) + 5, (index / 6 * 75) + 5);
                canvas.DrawRoundRect(new GfxRect(4, 4, 86, 61), 12, 9, paint);
                canvas.Restore();
                index++;
            }
        },
        width: 600,
        height: 450);

    private static Func<GfxPaint> With(Func<GfxShader> create) => () =>
    {
        using GfxShader shader = create();
        return new GfxPaint { Shader = shader };
    };

    private static Func<GfxPaint> With(Func<GfxImageFilter> create) => () =>
    {
        using GfxImageFilter filter = create();
        return new GfxPaint { ImageFilter = filter, Color = GfxColors.DarkOrange };
    };

    private static Func<GfxPaint> With(Func<GfxColorFilter> create) => () =>
    {
        using GfxColorFilter filter = create();
        using GfxShader shader = GfxShader.CreateLinearGradient(new GfxPoint(0, 0), new GfxPoint(90, 0), Colors, GfxShaderTileMode.Clamp);
        return new GfxPaint { ColorFilter = filter, Shader = shader };
    };

    private static Func<GfxPaint> With(Func<GfxMaskFilter> create) => () =>
    {
        using GfxMaskFilter filter = create();
        return new GfxPaint { MaskFilter = filter, Color = GfxColors.Indigo };
    };

    private static Func<GfxPaint> With(Func<GfxPathEffect> create) => () =>
    {
        using GfxPathEffect effect = create();
        return new GfxPaint { PathEffect = effect, Style = GfxPaintStyle.Stroke, StrokeWidth = 4, Color = GfxColors.Maroon };
    };

    [Scene]
    private static byte[] gradients()
    {
        GfxMatrix turned = GfxMatrix.CreateRotationDegrees(25, 45, 30);
        using GfxColorSpace linear = GfxColorSpace.CreateSrgbLinear();
        GfxPoint start = new GfxPoint(10, 10);
        GfxPoint end = new GfxPoint(60, 40);
        return Cells(new[]
        {
            With(() => GfxShader.CreateLinearGradient(start, end, Colors, GfxShaderTileMode.Clamp)),
            With(() => GfxShader.CreateLinearGradient(start, end, Colors, Positions, GfxShaderTileMode.Repeat, turned)),
            With(() => GfxShader.CreateLinearGradient(start, end, ColorFs, linear, Positions, GfxShaderTileMode.Mirror)),
            With(() => GfxShader.CreateLinearGradient(start, end, ColorFs, null, Positions, GfxShaderTileMode.Decal, turned)),
            With(() => GfxShader.CreateRadialGradient(end, 30, Colors, GfxShaderTileMode.Clamp)),
            With(() => GfxShader.CreateRadialGradient(end, 30, Colors, Positions, GfxShaderTileMode.Mirror, turned)),
            With(() => GfxShader.CreateRadialGradient(end, 30, ColorFs, linear, Positions, GfxShaderTileMode.Repeat, turned)),
            With(() => GfxShader.CreateSweepGradient(end, Colors)),
            With(() => GfxShader.CreateSweepGradient(end, Colors, Positions, GfxShaderTileMode.Repeat, 20, 120, turned)),
            With(() => GfxShader.CreateSweepGradient(end, ColorFs, linear, Positions, GfxShaderTileMode.Clamp, 20, 220)),
            With(() => GfxShader.CreateTwoPointConicalGradient(start, 5, end, 25, Colors, GfxShaderTileMode.Clamp)),
            With(() => GfxShader.CreateTwoPointConicalGradient(start, 5, end, 25, Colors, Positions, GfxShaderTileMode.Decal, turned)),
            With(() => GfxShader.CreateTwoPointConicalGradient(start, 5, end, 25, ColorFs, linear, Positions, GfxShaderTileMode.Mirror, turned)),
        });
    }

    [Scene]
    private static byte[] shaders()
    {
        GfxMatrix turned = GfxMatrix.CreateRotationDegrees(25, 45, 30);
        GfxSamplingOptions smooth = new GfxSamplingOptions(GfxFilterMode.Linear);
        using GfxImage image = ImageScenes.Checkers(24, 18);
        using GfxBitmap bitmap = GfxBitmap.FromImage(image);
        using GfxPicture picture = PictureScenes.Record(new GfxRect(0, 0, 30, 20));
        using GfxShader red = GfxShader.CreateColor(new GfxColor(200, 20, 20, 180));
        using GfxShader sweep = GfxShader.CreateSweepGradient(new GfxPoint(45, 30), Colors);
        using GfxColorFilter luma = GfxColorFilter.CreateLumaColor();
        using GfxBlender blender = GfxBlender.CreateBlendMode(GfxBlendMode.Difference);
        return Cells(new[]
        {
            With(() => GfxShader.CreateEmpty()),
            With(() => GfxShader.CreateColor(GfxColors.OliveDrab)),
            With(() => GfxShader.CreateColor(new GfxColorF(0.3f, 0.6f, 0.9f, 0.7f), GfxColorSpace.CreateSrgb())),
            With(() => image.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Mirror)),
            With(() => image.ToShader(GfxShaderTileMode.Clamp, GfxShaderTileMode.Decal, smooth, turned)),
            With(() => image.ToRawShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat, smooth, turned)),
            With(() => bitmap.ToShader(GfxShaderTileMode.Mirror, GfxShaderTileMode.Repeat, turned)),
            With(() => picture.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat)),
            With(() => picture.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Mirror, GfxFilterMode.Linear, turned, new GfxRect(0, 0, 40, 25))),
            With(() => GfxShader.CreatePerlinNoiseFractalNoise(0.05f, 0.08f, 3, 2)),
            With(() => GfxShader.CreatePerlinNoiseTurbulence(0.05f, 0.08f, 3, 2, new GfxSizeI(40, 40))),
            With(() => GfxShader.CreateBlend(GfxBlendMode.Multiply, red, sweep)),
            With(() => GfxShader.CreateBlend(blender, red, sweep)),
            With(() => sweep.WithColorFilter(luma)),
            With(() => sweep.WithLocalMatrix(turned)),
        });
    }

    [Scene]
    private static byte[] color_filters()
    {
        float[] sepia = { 0.39f, 0.77f, 0.19f, 0, 0, 0.35f, 0.69f, 0.17f, 0, 0, 0.27f, 0.53f, 0.13f, 0, 0.1f, 0, 0, 0, 1, 0 };
        byte[] inverted = Enumerable.Range(0, 256).Select(i => (byte)(255 - i)).ToArray();
        byte[] same = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
        using GfxColorFilter blue = GfxColorFilter.CreateBlendMode(GfxColors.Blue, GfxBlendMode.SrcATop);
        using GfxColorFilter lighting = GfxColorFilter.CreateLighting(new GfxColor(128, 200, 255), new GfxColor(40, 0, 0));
        return Cells(new[]
        {
            With(() => GfxColorFilter.CreateColorMatrix(sepia)),
            With(() => GfxColorFilter.CreateHslaColorMatrix(sepia)),
            With(() => GfxColorFilter.CreateLumaColor()),
            With(() => GfxColorFilter.CreateBlendMode(new GfxColor(0, 200, 0, 90), GfxBlendMode.Overlay)),
            With(() => GfxColorFilter.CreateLighting(new GfxColor(128, 200, 255), new GfxColor(40, 0, 0))),
            With(() => GfxColorFilter.CreateTable(inverted)),
            With(() => GfxColorFilter.CreateTable(same, inverted, same, inverted)),
            With(() => GfxColorFilter.CreateCompose(lighting, blue)),
            With(() => GfxColorFilter.CreateLerp(0.4f, lighting, blue)),
            With(() => GfxColorFilter.CreateSrgbToLinearGamma()),
            With(() => GfxColorFilter.CreateLinearToSrgbGamma()),
            With(() => GfxColorFilter.CreateHighContrast(true, GfxHighContrastConfigInvertStyle.InvertLightness, 0.3f)),
            With(() => GfxColorFilter.CreateOverdraw(new[] { GfxColors.Red, GfxColors.Lime, GfxColors.Blue, GfxColors.Yellow, GfxColors.Cyan, GfxColors.Black })),
        });
    }

    [Scene]
    private static byte[] mask_filters_and_path_effects()
    {
        using GfxPathBuilder builder = new GfxPathBuilder();
        builder.MoveTo(-4, -3);
        builder.LineTo(4, 0);
        builder.LineTo(-4, 3);
        builder.Close();
        using GfxPath arrow = builder.Detach();
        using GfxPathEffect dash = GfxPathEffect.CreateDash(new float[] { 9, 3, 2, 3 }, 1);
        using GfxPathEffect corner = GfxPathEffect.CreateCorner(6);
        using GfxShader fade = GfxShader.CreateLinearGradient(new GfxPoint(0, 0), new GfxPoint(90, 0), new[] { GfxColors.Black, GfxColors.Transparent }, GfxShaderTileMode.Clamp);
        byte[] steps = Enumerable.Range(0, 256).Select(i => (byte)(i / 64 * 64)).ToArray();
        return Cells(new[]
        {
            With(() => GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, 4)),
            With(() => GfxMaskFilter.CreateBlur(GfxBlurStyle.Outer, 3, false)),
            With(() => GfxMaskFilter.CreateBlur(GfxBlurStyle.Solid, 3)),
            With(() => GfxMaskFilter.CreateBlur(GfxBlurStyle.Inner, 5)),
            With(() => GfxMaskFilter.CreateShader(fade)),
            With(() => GfxMaskFilter.CreateTable(steps)),
            With(() => GfxMaskFilter.CreateGamma(2.2f)),
            With(() => GfxMaskFilter.CreateClip(40, 200)),
            With(() => GfxPathEffect.CreateDash(new float[] { 9, 3, 2, 3 }, 1)),
            With(() => GfxPathEffect.CreateDiscrete(6, 3, 5)),
            With(() => GfxPathEffect.CreateCorner(8)),
            With(() => GfxPathEffect.Create1DPath(arrow, 12, 3, GfxPath1DPathEffectStyle.Rotate)),
            With(() => GfxPathEffect.Create2DLine(2, GfxMatrix.CreateScale(6, 6))),
            With(() => GfxPathEffect.Create2DPath(GfxMatrix.CreateScale(12, 9), arrow)),
            With(() => GfxPathEffect.CreateCompose(dash, corner)),
            With(() => GfxPathEffect.CreateSum(dash, corner)),
            With(() => GfxPathEffect.CreateTrim(0.2f, 0.7f)),
            With(() => GfxPathEffect.CreateTrim(0.2f, 0.7f, GfxTrimPathEffectMode.Inverted)),
        });
    }

    [Scene]
    private static byte[] image_filters()
    {
        GfxRect crop = new GfxRect(10, 8, 80, 55);
        GfxPoint3 light = new GfxPoint3(30, 10, 40);
        GfxPoint3 target = new GfxPoint3(50, 40, 0);
        using GfxImage image = ImageScenes.Checkers(40, 30);
        using GfxPicture picture = PictureScenes.Record(new GfxRect(0, 0, 60, 40));
        using GfxImageFilter source = GfxImageFilter.CreateImage(image);
        using GfxImageFilter blur = GfxImageFilter.CreateBlur(2, 1);
        using GfxColorFilter luma = GfxColorFilter.CreateLumaColor();
        using GfxBlender blender = GfxBlender.CreateArithmetic(0.1f, 0.5f, 0.6f, 0, true);
        using GfxShader noise = GfxShader.CreatePerlinNoiseFractalNoise(0.06f, 0.06f, 2, 1);
        float[] kernel = { -1, -1, -1, -1, 9, -1, -1, -1, -1 };
        GfxSamplingOptions smooth = new GfxSamplingOptions(GfxFilterMode.Linear);
        return Cells(new[]
        {
            With(() => GfxImageFilter.CreateBlur(4, 2)),
            With(() => GfxImageFilter.CreateBlur(4, 2, GfxShaderTileMode.Clamp, source, crop)),
            With(() => GfxImageFilter.CreateColorFilter(luma, source)),
            With(() => GfxImageFilter.CreateCompose(blur, source)),
            With(() => GfxImageFilter.CreateCrop(crop, GfxShaderTileMode.Repeat, source)),
            With(() => GfxImageFilter.CreateEmpty()),
            With(() => GfxImageFilter.CreateDropShadow(4, 5, 2, 2, GfxColors.Black)),
            With(() => GfxImageFilter.CreateDropShadowOnly(4, 5, 2, 2, GfxColors.Black, source, crop)),
            With(() => GfxImageFilter.CreateDilate(2, 1, source)),
            With(() => GfxImageFilter.CreateErode(1, 2, source, crop)),
            With(() => GfxImageFilter.CreateOffset(6, -4)),
            With(() => GfxImageFilter.CreateOffset(6, -4, source, crop)),
            With(() => GfxImageFilter.CreateMerge(source, blur)),
            With(() => GfxImageFilter.CreateMerge(new[] { source, null, blur }, crop)),
            With(() => GfxImageFilter.CreateArithmetic(0.2f, 0.5f, 0.4f, 0.1f, true, source, blur)),
            With(() => GfxImageFilter.CreateArithmetic(0.2f, 0.5f, 0.4f, 0.1f, false, source, null, crop)),
            With(() => GfxImageFilter.CreateBlendMode(GfxBlendMode.Xor, source, blur)),
            With(() => GfxImageFilter.CreateBlendMode(blender, source, null, crop)),
            With(() => GfxImageFilter.CreatePicture(picture)),
            With(() => GfxImageFilter.CreatePicture(picture, crop)),
            With(() => GfxImageFilter.CreateImage(image, new GfxRect(4, 4, 30, 20), crop, smooth)),
            With(() => GfxImageFilter.CreateTile(new GfxRect(0, 0, 20, 15), crop, source)),
            With(() => GfxImageFilter.CreateMatrix(GfxMatrix.CreateRotationDegrees(20, 45, 30), smooth, source)),
            With(() => GfxImageFilter.CreateMatrixConvolution(new GfxSizeI(3, 3), kernel, 1, 0, new GfxPointI(1, 1), GfxShaderTileMode.Clamp, false, source)),
            With(() => GfxImageFilter.CreateMagnifier(crop, 2, 5, smooth, source)),
            With(() => GfxImageFilter.CreateDisplacementMapEffect(GfxColorChannel.R, GfxColorChannel.G, 8, source)),
            With(() => GfxImageFilter.CreateShader(noise, true, crop)),
            With(() => GfxImageFilter.CreateDistantLitDiffuse(light, GfxColors.White, 2, 0.8f, source)),
            With(() => GfxImageFilter.CreatePointLitDiffuse(light, GfxColors.Yellow, 2, 0.8f, source, crop)),
            With(() => GfxImageFilter.CreateSpotLitDiffuse(light, target, 2, 40, GfxColors.White, 2, 0.8f, source)),
            With(() => GfxImageFilter.CreateDistantLitSpecular(light, GfxColors.White, 2, 0.8f, 4, source)),
            With(() => GfxImageFilter.CreatePointLitSpecular(light, GfxColors.Cyan, 2, 0.8f, 4, source, crop)),
            With(() => GfxImageFilter.CreateSpotLitSpecular(light, target, 2, 40, GfxColors.White, 2, 0.8f, 4, source)),
        });
    }

    [Scene]
    private static byte[] the_state_of_a_paint()
    {
        using GfxPaint paint = new GfxPaint
        {
            IsAntialias = true, IsDither = true, Style = GfxPaintStyle.StrokeAndFill, StrokeWidth = 3.5f, StrokeMiter = 7, StrokeCap = GfxStrokeCap.Square,
            StrokeJoin = GfxStrokeJoin.Bevel, BlendMode = GfxBlendMode.Screen,
        };
        paint.SetColor(new GfxColorF(0.1f, 0.2f, 0.3f, 0.4f), GfxColorSpace.CreateSrgbLinear());
        using GfxPaint clone = paint.Clone();
        paint.Reset();
        clone.GetFastBounds(new GfxRect(1, 2, 3, 4), out GfxRect bounds);
        return System.Text.Encoding.UTF8.GetBytes(string.Join('|', new[] { paint, clone }.Select(p =>
            $"{p.IsAntialias} {p.IsDither} {p.Style} {p.StrokeWidth} {p.StrokeMiter} {p.StrokeCap} {p.StrokeJoin} {p.BlendMode} {p.Color} {p.ColorF} {p.Shader == null} {p.ImageFilter == null}")) + bounds);
    }
}
