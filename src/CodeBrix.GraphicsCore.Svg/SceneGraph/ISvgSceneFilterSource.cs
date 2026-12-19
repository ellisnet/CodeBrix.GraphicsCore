using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

internal interface ISvgSceneFilterSource
{
    SKPicture SourceGraphic(SKRect? clip);
    SKPicture BackgroundImage(SKRect? clip);
    SKPicture FillPaint(SKRect? clip);
    SKPicture StrokePaint(SKRect? clip);
}
