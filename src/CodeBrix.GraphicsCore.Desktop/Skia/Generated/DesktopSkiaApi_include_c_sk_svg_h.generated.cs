using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_canvas_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_svg_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_canvas_t sk_svgcanvas_create_with_stream (GfxRect* bounds, sk_wstream_t stream) =>
		Native.sk_svgcanvas_create_with_stream (bounds, stream);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_svgcanvas_create_with_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_svgcanvas_create_with_stream (GfxRect* bounds, sk_wstream_t stream);
	}
}
