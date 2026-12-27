#if GRAPHICSCORE
using CodeBrix.GraphicsCore.Skia;
#else
using SkiaSharp;
#endif

class C
{
#if GRAPHICSCORE
	CodeBrix.GraphicsCore.Skia.GfxPaint p;
#endif
	SKPaint q;
}
