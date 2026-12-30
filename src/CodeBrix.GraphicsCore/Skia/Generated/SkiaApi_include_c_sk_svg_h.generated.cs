using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_svg.h

	// sk_canvas_t* sk_svgcanvas_create_with_stream(const sk_rect_t* bounds, sk_wstream_t* stream)
	internal static sk_canvas_t sk_svgcanvas_create_with_stream (GfxRect* bounds, sk_wstream_t stream) =>
		Backend.sk_svgcanvas_create_with_stream (bounds, NativeHandle.Live (stream, "GfxWStream"));

	#endregion

}
