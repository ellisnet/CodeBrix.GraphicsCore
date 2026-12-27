using System.Collections.Generic;
using System.IO;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

internal sealed class TestAssetLoader : ISvgAssetLoader
{
    public bool EnableSvgFonts => false;

    public GfxImage LoadImage(Stream stream)
        => new() { Data = GfxImage.FromStream(stream) };

    public List<TypefaceSpan> FindTypefaces(string text, GfxPaint paintPreferredTypeface)
        => new();

    public GfxFontMetrics GetFontMetrics(GfxPaint paint)
        => default;

    public float MeasureText(string text, GfxPaint paint, ref GfxRect bounds)
        => 0f;

    public GfxPath GetTextPath(string text, GfxPaint paint, float x, float y)
        => new GfxPath();
}
