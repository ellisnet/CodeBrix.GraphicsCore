using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

internal interface ISvgSceneFilterSource
{
    GfxPicture SourceGraphic(GfxRect? clip);
    GfxPicture BackgroundImage(GfxRect? clip);
    GfxPicture FillPaint(GfxRect? clip);
    GfxPicture StrokePaint(GfxRect? clip);
}
