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
	internal static void sk_surface_async_rescale_and_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Backend.sk_surface_async_rescale_and_read_pixels (NativeHandle.Live (surface, "GfxSurface"), dstInfo, srcRect, rescaleGamma, rescaleMode, callback, context);

	// void sk_surface_draw(sk_surface_t* surface, sk_canvas_t* canvas, float x, float y, const sk_paint_t* paint)
	internal static void sk_surface_draw (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, sk_paint_t paint) =>
		Backend.sk_surface_draw (NativeHandle.Live (surface, "GfxSurface"), NativeHandle.Live (canvas, "GfxCanvas"), x, y, paint);

	// void sk_surface_draw_with_sampling(sk_surface_t* surface, sk_canvas_t* canvas, float x, float y, const sk_sampling_options_t* sampling, const sk_paint_t* paint)
	internal static void sk_surface_draw_with_sampling (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t paint) =>
		Backend.sk_surface_draw_with_sampling (NativeHandle.Live (surface, "GfxSurface"), NativeHandle.Live (canvas, "GfxCanvas"), x, y, sampling, paint);

	// sk_canvas_t* sk_surface_get_canvas(sk_surface_t*)
	internal static sk_canvas_t sk_surface_get_canvas (sk_surface_t param0) =>
		Backend.sk_surface_get_canvas (NativeHandle.Live (param0, "GfxSurface"));

	// const sk_surfaceprops_t* sk_surface_get_props(sk_surface_t* surface)
	internal static sk_surfaceprops_t sk_surface_get_props (sk_surface_t surface) =>
		Backend.sk_surface_get_props (NativeHandle.Live (surface, "GfxSurface"));

	// sk_image_t* sk_surface_new_image_snapshot(sk_surface_t*)
	internal static sk_image_t sk_surface_new_image_snapshot (sk_surface_t param0) =>
		Backend.sk_surface_new_image_snapshot (NativeHandle.Live (param0, "GfxSurface"));

	// sk_image_t* sk_surface_new_image_snapshot_with_crop(sk_surface_t* surface, const sk_irect_t* bounds)
	internal static sk_image_t sk_surface_new_image_snapshot_with_crop (sk_surface_t surface, GfxRectI* bounds) =>
		Backend.sk_surface_new_image_snapshot_with_crop (NativeHandle.Live (surface, "GfxSurface"), bounds);

	// sk_surface_t* sk_surface_new_null(int width, int height)
	internal static sk_surface_t sk_surface_new_null (Int32 width, Int32 height) =>
		Backend.sk_surface_new_null (width, height);

	// sk_surface_t* sk_surface_new_raster(const sk_imageinfo_t*, size_t rowBytes, const sk_surfaceprops_t*)
	internal static sk_surface_t sk_surface_new_raster (GfxImageInfoNative* param0, IntPtr rowBytes, sk_surfaceprops_t param2) =>
		Backend.sk_surface_new_raster (param0, rowBytes, param2);

	// sk_surface_t* sk_surface_new_raster_direct(const sk_imageinfo_t*, void* pixels, size_t rowBytes, const sk_surface_raster_release_proc releaseProc, void* context, const sk_surfaceprops_t* props)
	internal static sk_surface_t sk_surface_new_raster_direct (GfxImageInfoNative* param0, void* pixels, IntPtr rowBytes, void* releaseProc, void* context, sk_surfaceprops_t props) =>
		Backend.sk_surface_new_raster_direct (param0, pixels, rowBytes, releaseProc, context, props);

	// bool sk_surface_peek_pixels(sk_surface_t* surface, sk_pixmap_t* pixmap)
	internal static bool sk_surface_peek_pixels (sk_surface_t surface, sk_pixmap_t pixmap) =>
		Backend.sk_surface_peek_pixels (NativeHandle.Live (surface, "GfxSurface"), pixmap);

	// bool sk_surface_read_pixels(sk_surface_t* surface, sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY)
	internal static bool sk_surface_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		Backend.sk_surface_read_pixels (NativeHandle.Live (surface, "GfxSurface"), dstInfo, dstPixels, dstRowBytes, srcX, srcY);

	// void sk_surface_unref(sk_surface_t*)
	internal static void sk_surface_unref (sk_surface_t param0) =>
		Backend.sk_surface_unref (param0);

	// void sk_surfaceprops_delete(sk_surfaceprops_t* props)
	internal static void sk_surfaceprops_delete (sk_surfaceprops_t props) =>
		Backend.sk_surfaceprops_delete (props);

	// uint32_t sk_surfaceprops_get_flags(sk_surfaceprops_t* props)
	internal static UInt32 sk_surfaceprops_get_flags (sk_surfaceprops_t props) =>
		Backend.sk_surfaceprops_get_flags (NativeHandle.Live (props, "GfxSurfaceProperties"));

	// sk_pixelgeometry_t sk_surfaceprops_get_pixel_geometry(sk_surfaceprops_t* props)
	internal static GfxPixelGeometry sk_surfaceprops_get_pixel_geometry (sk_surfaceprops_t props) =>
		Backend.sk_surfaceprops_get_pixel_geometry (NativeHandle.Live (props, "GfxSurfaceProperties"));

	// sk_surfaceprops_t* sk_surfaceprops_new(uint32_t flags, sk_pixelgeometry_t geometry)
	internal static sk_surfaceprops_t sk_surfaceprops_new (UInt32 flags, GfxPixelGeometry geometry) =>
		Backend.sk_surfaceprops_new (flags, geometry);

	#endregion

}
