using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_surface_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_surface.h

	// void sk_surface_async_rescale_and_read_pixels(sk_surface_t* surface, const sk_imageinfo_t* dstInfo, const sk_irect_t* srcRect, sk_image_rescale_gamma_t rescaleGamma, sk_image_rescale_mode_t rescaleMode, sk_image_async_read_pixels_proc callback, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_async_rescale_and_read_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_surface_async_rescale_and_read_pixels (sk_surface_t surface, SKImageInfoNative* dstInfo, SKRectI* srcRect, SKImageRescaleGamma rescaleGamma, SKImageRescaleMode rescaleMode, void* callback, void* context);

	// void sk_surface_draw(sk_surface_t* surface, sk_canvas_t* canvas, float x, float y, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_draw")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_surface_draw (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, sk_paint_t paint);

	// void sk_surface_draw_with_sampling(sk_surface_t* surface, sk_canvas_t* canvas, float x, float y, const sk_sampling_options_t* sampling, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_draw_with_sampling")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_surface_draw_with_sampling (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, SKSamplingOptions* sampling, sk_paint_t paint);

	// sk_canvas_t* sk_surface_get_canvas(sk_surface_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_get_canvas")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_surface_get_canvas (sk_surface_t param0);

	// const sk_surfaceprops_t* sk_surface_get_props(sk_surface_t* surface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_get_props")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surfaceprops_t sk_surface_get_props (sk_surface_t surface);

	// sk_image_t* sk_surface_new_image_snapshot(sk_surface_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_image_snapshot")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_surface_new_image_snapshot (sk_surface_t param0);

	// sk_image_t* sk_surface_new_image_snapshot_with_crop(sk_surface_t* surface, const sk_irect_t* bounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_image_snapshot_with_crop")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_surface_new_image_snapshot_with_crop (sk_surface_t surface, SKRectI* bounds);

	// sk_surface_t* sk_surface_new_null(int width, int height)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_null")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_surface_new_null (Int32 width, Int32 height);

	// sk_surface_t* sk_surface_new_raster(const sk_imageinfo_t*, size_t rowBytes, const sk_surfaceprops_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_raster")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_surface_new_raster (SKImageInfoNative* param0, /* size_t */ IntPtr rowBytes, sk_surfaceprops_t param2);

	// sk_surface_t* sk_surface_new_raster_direct(const sk_imageinfo_t*, void* pixels, size_t rowBytes, const sk_surface_raster_release_proc releaseProc, void* context, const sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_new_raster_direct")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_surface_new_raster_direct (SKImageInfoNative* param0, void* pixels, /* size_t */ IntPtr rowBytes, void* releaseProc, void* context, sk_surfaceprops_t props);

	// bool sk_surface_peek_pixels(sk_surface_t* surface, sk_pixmap_t* pixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_peek_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_surface_peek_pixels (sk_surface_t surface, sk_pixmap_t pixmap);

	// bool sk_surface_read_pixels(sk_surface_t* surface, sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_read_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_surface_read_pixels (sk_surface_t surface, SKImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY);

	// void sk_surface_unref(sk_surface_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surface_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_surface_unref (sk_surface_t param0);

	// void sk_surfaceprops_delete(sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_surfaceprops_delete (sk_surfaceprops_t props);

	// uint32_t sk_surfaceprops_get_flags(sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_get_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_surfaceprops_get_flags (sk_surfaceprops_t props);

	// sk_pixelgeometry_t sk_surfaceprops_get_pixel_geometry(sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_get_pixel_geometry")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKPixelGeometry sk_surfaceprops_get_pixel_geometry (sk_surfaceprops_t props);

	// sk_surfaceprops_t* sk_surfaceprops_new(uint32_t flags, sk_pixelgeometry_t geometry)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_surfaceprops_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surfaceprops_t sk_surfaceprops_new (UInt32 flags, SKPixelGeometry geometry);

	#endregion

}
