using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_canvas_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_surface_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_surface_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_surface_async_rescale_and_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Native.sk_surface_async_rescale_and_read_pixels (surface, dstInfo, srcRect, rescaleGamma, rescaleMode, callback, context);

	internal override void sk_surface_draw (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, sk_paint_t paint) =>
		Native.sk_surface_draw (surface, canvas, x, y, paint);

	internal override void sk_surface_draw_with_sampling (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t paint) =>
		Native.sk_surface_draw_with_sampling (surface, canvas, x, y, sampling, paint);

	internal override sk_canvas_t sk_surface_get_canvas (sk_surface_t param0) =>
		Native.sk_surface_get_canvas (param0);

	internal override sk_surfaceprops_t sk_surface_get_props (sk_surface_t surface) =>
		Native.sk_surface_get_props (surface);

	internal override sk_image_t sk_surface_new_image_snapshot (sk_surface_t param0) =>
		Native.sk_surface_new_image_snapshot (param0);

	internal override sk_image_t sk_surface_new_image_snapshot_with_crop (sk_surface_t surface, GfxRectI* bounds) =>
		Native.sk_surface_new_image_snapshot_with_crop (surface, bounds);

	internal override sk_surface_t sk_surface_new_null (Int32 width, Int32 height) =>
		Native.sk_surface_new_null (width, height);

	internal override sk_surface_t sk_surface_new_raster (GfxImageInfoNative* param0, IntPtr rowBytes, sk_surfaceprops_t param2) =>
		Native.sk_surface_new_raster (param0, rowBytes, param2);

	internal override sk_surface_t sk_surface_new_raster_direct (GfxImageInfoNative* param0, void* pixels, IntPtr rowBytes, void* releaseProc, void* context, sk_surfaceprops_t props) =>
		Native.sk_surface_new_raster_direct (param0, pixels, rowBytes, releaseProc, context, props);

	internal override bool sk_surface_peek_pixels (sk_surface_t surface, sk_pixmap_t pixmap) =>
		Native.sk_surface_peek_pixels (surface, pixmap);

	internal override bool sk_surface_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		Native.sk_surface_read_pixels (surface, dstInfo, dstPixels, dstRowBytes, srcX, srcY);

	internal override void sk_surface_unref (sk_surface_t param0) =>
		Native.sk_surface_unref (param0);

	internal override void sk_surfaceprops_delete (sk_surfaceprops_t props) =>
		Native.sk_surfaceprops_delete (props);

	internal override UInt32 sk_surfaceprops_get_flags (sk_surfaceprops_t props) =>
		Native.sk_surfaceprops_get_flags (props);

	internal override GfxPixelGeometry sk_surfaceprops_get_pixel_geometry (sk_surfaceprops_t props) =>
		Native.sk_surfaceprops_get_pixel_geometry (props);

	internal override sk_surfaceprops_t sk_surfaceprops_new (UInt32 flags, GfxPixelGeometry geometry) =>
		Native.sk_surfaceprops_new (flags, geometry);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_async_rescale_and_read_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_surface_async_rescale_and_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_draw")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_surface_draw (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_draw_with_sampling")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_surface_draw_with_sampling (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_get_canvas")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_surface_get_canvas (sk_surface_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_get_props")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surfaceprops_t sk_surface_get_props (sk_surface_t surface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_image_snapshot")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_surface_new_image_snapshot (sk_surface_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_image_snapshot_with_crop")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_surface_new_image_snapshot_with_crop (sk_surface_t surface, GfxRectI* bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_null")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_surface_new_null (Int32 width, Int32 height);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_raster")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_surface_new_raster (GfxImageInfoNative* param0, /* size_t */ IntPtr rowBytes, sk_surfaceprops_t param2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_raster_direct")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_surface_new_raster_direct (GfxImageInfoNative* param0, void* pixels, /* size_t */ IntPtr rowBytes, void* releaseProc, void* context, sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_peek_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_surface_peek_pixels (sk_surface_t surface, sk_pixmap_t pixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_read_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_surface_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_surface_unref (sk_surface_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_surfaceprops_delete (sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_get_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_surfaceprops_get_flags (sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_get_pixel_geometry")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPixelGeometry sk_surfaceprops_get_pixel_geometry (sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surfaceprops_t sk_surfaceprops_new (UInt32 flags, GfxPixelGeometry geometry);
	}
}
