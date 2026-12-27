using System;
using sk_canvas_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_surface_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_surface_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_surface_async_rescale_and_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_async_rescale_and_read_pixels));

	internal virtual void sk_surface_draw (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_draw));

	internal virtual void sk_surface_draw_with_sampling (sk_surface_t surface, sk_canvas_t canvas, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_draw_with_sampling));

	internal virtual sk_canvas_t sk_surface_get_canvas (sk_surface_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_get_canvas));

	internal virtual sk_surfaceprops_t sk_surface_get_props (sk_surface_t surface) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_get_props));

	internal virtual sk_image_t sk_surface_new_image_snapshot (sk_surface_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_new_image_snapshot));

	internal virtual sk_image_t sk_surface_new_image_snapshot_with_crop (sk_surface_t surface, GfxRectI* bounds) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_new_image_snapshot_with_crop));

	internal virtual sk_surface_t sk_surface_new_null (Int32 width, Int32 height) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_new_null));

	internal virtual sk_surface_t sk_surface_new_raster (GfxImageInfoNative* param0, IntPtr rowBytes, sk_surfaceprops_t param2) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_new_raster));

	internal virtual sk_surface_t sk_surface_new_raster_direct (GfxImageInfoNative* param0, void* pixels, IntPtr rowBytes, void* releaseProc, void* context, sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_new_raster_direct));

	internal virtual bool sk_surface_peek_pixels (sk_surface_t surface, sk_pixmap_t pixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_peek_pixels));

	internal virtual bool sk_surface_read_pixels (sk_surface_t surface, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_read_pixels));

	internal virtual void sk_surface_unref (sk_surface_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_surface_unref));

	internal virtual void sk_surfaceprops_delete (sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_surfaceprops_delete));

	internal virtual UInt32 sk_surfaceprops_get_flags (sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_surfaceprops_get_flags));

	internal virtual GfxPixelGeometry sk_surfaceprops_get_pixel_geometry (sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_surfaceprops_get_pixel_geometry));

	internal virtual sk_surfaceprops_t sk_surfaceprops_new (UInt32 flags, GfxPixelGeometry geometry) =>
		throw NativeBackend.NotSupported (nameof (sk_surfaceprops_new));
}
