using System;
using sk_canvas_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_svg_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_canvas_t sk_svgcanvas_create_with_stream (GfxRect* bounds, sk_wstream_t stream) =>
		throw NativeBackend.NotSupported (nameof (sk_svgcanvas_create_with_stream));
}
