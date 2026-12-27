// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

public partial class GfxSkiaModel
{
    private const int HarfBuzzFontScale = 512;
    private const float MinimumStableTextMeasureSize = 16f;

    private bool TryDrawShapedText(
        CodeBrix.GraphicsCore.Skia.GfxCanvas canvas,
        string text,
        float x,
        float y,
        CodeBrix.GraphicsCore.Skia.GfxPaint paint,
        CodeBrix.GraphicsCore.Skia.GfxFont font,
        CodeBrix.GraphicsCore.Skia.GfxTextAlign textAlign)
    {
        if (!TryShapeText(text, x, y, font, rightToLeft: null, out var result))
        {
            return false;
        }

        using var builder = new CodeBrix.GraphicsCore.Skia.GfxTextBlobBuilder();

        var glyphs = new ushort[result.Codepoints.Length];
        for (var i = 0; i < result.Codepoints.Length; i++)
        {
            glyphs[i] = result.Codepoints[i];
        }

        builder.AddPositionedRun(glyphs, font, result.Points);
        using var textBlob = builder.Build();
        if (textBlob is null)
        {
            return false;
        }

        var xOffset = textAlign switch
        {
            CodeBrix.GraphicsCore.Skia.GfxTextAlign.Center => -(result.Width * 0.5f),
            CodeBrix.GraphicsCore.Skia.GfxTextAlign.Right => -result.Width,
            _ => 0f
        };

        canvas.DrawText(textBlob, xOffset, 0, paint);
        return true;
    }

    internal float GetTextAdvance(string text, CodeBrix.GraphicsCore.Skia.GfxPaint paint, CodeBrix.GraphicsCore.Skia.GfxFont font)
    {
        if (TryCreateStableMeasureFont(font, out var stableFont, out var scaleDown))
        {
            using (stableFont)
            {
                if (TryShapeText(text, 0f, 0f, stableFont, rightToLeft: null, out var stableResult))
                {
                    return stableResult.Width * scaleDown;
                }

                return stableFont.MeasureText(text, paint) * scaleDown;
            }
        }

        if (TryShapeText(text, 0f, 0f, font, rightToLeft: null, out var result))
        {
            return result.Width;
        }

        return font.MeasureText(text, paint);
    }

    private static bool TryCreateStableMeasureFont(
        CodeBrix.GraphicsCore.Skia.GfxFont font,
        out CodeBrix.GraphicsCore.Skia.GfxFont stableFont,
        out float scaleDown)
    {
        stableFont = null!;
        scaleDown = 1f;
        if (font.Size <= 0f || font.Size >= MinimumStableTextMeasureSize)
        {
            return false;
        }

        var scaleUp = MinimumStableTextMeasureSize / font.Size;
        scaleDown = 1f / scaleUp;
        stableFont = new CodeBrix.GraphicsCore.Skia.GfxFont(font.Typeface, MinimumStableTextMeasureSize)
        {
            ScaleX = font.ScaleX,
            SkewX = font.SkewX,
            Subpixel = font.Subpixel,
            Edging = font.Edging,
            Embolden = font.Embolden
        };
        return true;
    }

    internal bool TryShapeGlyphRun(string text, GfxPaint paint, out ShapedGlyphRun shapedRun)
    {
        return TryShapeGlyphRun(text, paint, rightToLeft: null, out shapedRun);
    }

    internal bool TryShapeGlyphRun(string text, GfxPaint paint, bool? rightToLeft, out ShapedGlyphRun shapedRun)
    {
        shapedRun = default;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        using var font = ToGfxFont(paint);
        if (font is null || !TryShapeText(text, 0f, 0f, font, rightToLeft, out var result))
        {
            return false;
        }

        var points = new GfxPoint[result.Points.Length];
        for (var i = 0; i < result.Points.Length; i++)
        {
            points[i] = new GfxPoint(result.Points[i].X, result.Points[i].Y);
        }

        shapedRun = new ShapedGlyphRun(result.Codepoints, points, result.Clusters, result.Width);
        return true;
    }

    private bool TryShapeText(
        string text,
        float x,
        float y,
        CodeBrix.GraphicsCore.Skia.GfxFont font,
        bool? rightToLeft,
        out ShapedTextResult result)
    {
        if (string.IsNullOrEmpty(text) ||
            font.Typeface is null)
        {
            result = default;
            return false;
        }

        if (!HarfBuzzTextShaper.TryCreate(font.Typeface, out var shaper))
        {
            result = default;
            return false;
        }

        using (shaper)
        {
            result = shaper.Shape(text, x, y, font, rightToLeft);
        }

        return result.Codepoints.Length > 0;
    }

    private static Blob ToHarfBuzzBlob(CodeBrix.GraphicsCore.Skia.GfxStreamAsset asset)
    {
        if (asset is null)
        {
            throw new ArgumentNullException(nameof(asset));
        }

        var size = asset.Length;
        Blob blob;

        var memoryBase = asset.GetMemoryBase();
        if (memoryBase != IntPtr.Zero)
        {
            blob = new Blob(memoryBase, size, MemoryMode.ReadOnly, asset.Dispose);
        }
        else
        {
            var ptr = Marshal.AllocCoTaskMem(size);
            asset.Read(ptr, size);
            blob = new Blob(ptr, size, MemoryMode.ReadOnly, () =>
            {
                Marshal.FreeCoTaskMem(ptr);
                asset.Dispose();
            });
        }

        blob.MakeImmutable();
        return blob;
    }

    private readonly record struct ShapedTextResult(
        ushort[] Codepoints,
        CodeBrix.GraphicsCore.Skia.GfxPoint[] Points,
        int[] Clusters,
        float Width);

    private sealed class HarfBuzzTextShaper : IDisposable
    {
        private readonly Font _font;

        private HarfBuzzTextShaper(CodeBrix.GraphicsCore.Skia.GfxTypeface typeface, Font font)
        {
            Typeface = typeface ?? throw new ArgumentNullException(nameof(typeface));
            _font = font ?? throw new ArgumentNullException(nameof(font));
        }

        public static bool TryCreate(CodeBrix.GraphicsCore.Skia.GfxTypeface typeface, out HarfBuzzTextShaper shaper)
        {
            if (typeface is null)
            {
                throw new ArgumentNullException(nameof(typeface));
            }

            int index;
            var stream = typeface.OpenStream(out index);
            if (stream is null)
            {
                shaper = null!;
                return false;
            }

            using var blob = ToHarfBuzzBlob(stream);
            using var face = new Face(blob, index);
            face.Index = index;
            face.UnitsPerEm = typeface.UnitsPerEm;

            var font = new Font(face);
            font.SetScale(HarfBuzzFontScale, HarfBuzzFontScale);
            font.SetFunctionsOpenType();

            shaper = new HarfBuzzTextShaper(typeface, font);
            return true;
        }

        public CodeBrix.GraphicsCore.Skia.GfxTypeface Typeface { get; }

        public void Dispose()
        {
            _font.Dispose();
        }

        public ShapedTextResult Shape(string text, float xOffset, float yOffset, CodeBrix.GraphicsCore.Skia.GfxFont font, bool? rightToLeft)
        {
            if (string.IsNullOrEmpty(text))
            {
                return default;
            }

            using var buffer = new Buffer();
            buffer.ClusterLevel = ClusterLevel.Characters;
            buffer.AddUtf16(text);
            buffer.GuessSegmentProperties();
            if (rightToLeft.HasValue)
            {
                buffer.Direction = rightToLeft.Value ? Direction.RightToLeft : Direction.LeftToRight;
            }

            _font.Shape(buffer);

            var length = buffer.Length;
            var glyphInfos = buffer.GlyphInfos;
            var glyphPositions = buffer.GlyphPositions;

            var textSizeY = font.Size / HarfBuzzFontScale;
            var textSizeX = textSizeY * font.ScaleX;
            var startX = xOffset;

            var glyphs = new ushort[length];
            var points = new CodeBrix.GraphicsCore.Skia.GfxPoint[length];
            var clusters = new int[length];

            for (var i = 0; i < length; i++)
            {
                glyphs[i] = (ushort)glyphInfos[i].Codepoint;
                clusters[i] = (int)glyphInfos[i].Cluster;
                points[i] = new CodeBrix.GraphicsCore.Skia.GfxPoint(
                    xOffset + (glyphPositions[i].XOffset * textSizeX),
                    yOffset - (glyphPositions[i].YOffset * textSizeY));

                xOffset += glyphPositions[i].XAdvance * textSizeX;
                yOffset += glyphPositions[i].YAdvance * textSizeY;
            }

            return new ShapedTextResult(glyphs, points, clusters, xOffset - startX);
        }
    }
}
