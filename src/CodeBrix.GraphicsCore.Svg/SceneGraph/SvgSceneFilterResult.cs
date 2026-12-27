using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Primitives;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

internal sealed class SvgSceneFilterResult
{
    public SvgSceneFilterResult(string key, GfxImageFilter filter, SvgColorInterpolation colorSpace)
    {
        Key = key;
        Filter = filter;
        ColorSpace = colorSpace;
    }

    public string Key { get; }

    public GfxImageFilter Filter { get; }

    public SvgColorInterpolation ColorSpace { get; }
}
