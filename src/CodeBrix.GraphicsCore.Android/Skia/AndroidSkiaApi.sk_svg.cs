using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_svgcanvas_create_with_stream (GfxRect* bounds, IntPtr stream) =>
		HandleTable.Own (S.SKSvgCanvas.Create (*(S.SKRect*)bounds, WStream (stream)));
}
