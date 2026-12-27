#if GRAPHICSCORE
using CodeBrix.GraphicsCore.Skia;
#else
using SkiaSharp;
#endif

static class M { public static SKColor ToSKColor(this int x) => default; }
