#if GRAPHICSCORE
global using MyPaint = CodeBrix.GraphicsCore.Skia.GfxPaint;
#else
global using MyPaint = SkiaSharp.SKPaint;
#endif
