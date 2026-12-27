#if GRAPHICSCORE
global using MyPaint = CodeBrix.GraphicsCore.Skia.SKPaint;
#else
global using MyPaint = SkiaSharp.SKPaint;
#endif
