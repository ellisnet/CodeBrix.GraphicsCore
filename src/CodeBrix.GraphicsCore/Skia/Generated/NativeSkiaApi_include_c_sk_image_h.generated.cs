using System;
using sk_bitmap_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_image_async_read_result_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_imagefilter_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_shader_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_image_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual Int32 sk_image_async_read_result_get_count (sk_image_async_read_result_t result) =>
		throw NativeBackend.NotSupported (nameof (sk_image_async_read_result_get_count));

	internal virtual void* sk_image_async_read_result_get_data (sk_image_async_read_result_t result, Int32 planeIndex) =>
		throw NativeBackend.NotSupported (nameof (sk_image_async_read_result_get_data));

	internal virtual IntPtr sk_image_async_read_result_get_row_bytes (sk_image_async_read_result_t result, Int32 planeIndex) =>
		throw NativeBackend.NotSupported (nameof (sk_image_async_read_result_get_row_bytes));

	internal virtual void sk_image_async_rescale_and_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_image_async_rescale_and_read_pixels));

	internal virtual GfxAlphaType sk_image_get_alpha_type (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_alpha_type));

	internal virtual GfxColorTypeNative sk_image_get_color_type (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_color_type));

	internal virtual sk_colorspace_t sk_image_get_colorspace (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_colorspace));

	internal virtual Int32 sk_image_get_height (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_height));

	internal virtual UInt32 sk_image_get_unique_id (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_unique_id));

	internal virtual Int32 sk_image_get_width (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_get_width));

	internal virtual bool sk_image_is_alpha_only (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_is_alpha_only));

	internal virtual bool sk_image_is_lazy_generated (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_is_lazy_generated));

	internal virtual bool sk_image_is_texture_backed (sk_image_t image) =>
		throw NativeBackend.NotSupported (nameof (sk_image_is_texture_backed));

	internal virtual sk_image_t sk_image_make_non_texture_image (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_non_texture_image));

	internal virtual sk_image_t sk_image_make_raster_image (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_raster_image));

	internal virtual sk_shader_t sk_image_make_raw_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_raw_shader));

	internal virtual sk_shader_t sk_image_make_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_shader));

	internal virtual sk_image_t sk_image_make_subset_raster (sk_image_t cimage, GfxRectI* subset) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_subset_raster));

	internal virtual sk_image_t sk_image_make_with_filter_raster (sk_image_t cimage, sk_imagefilter_t filter, GfxRectI* subset, GfxRectI* clipBounds, GfxRectI* outSubset, GfxPointI* outOffset) =>
		throw NativeBackend.NotSupported (nameof (sk_image_make_with_filter_raster));

	internal virtual sk_image_t sk_image_new_from_bitmap (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_from_bitmap));

	internal virtual sk_image_t sk_image_new_from_encoded (sk_data_t cdata) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_from_encoded));

	internal virtual sk_image_t sk_image_new_from_picture (sk_picture_t picture, GfxSizeI* dimensions, GfxMatrix* cmatrix, sk_paint_t paint, bool useFloatingPointBitDepth, sk_colorspace_t colorSpace, sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_from_picture));

	internal virtual sk_image_t sk_image_new_raster (sk_pixmap_t pixmap, void* releaseProc, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_raster));

	internal virtual sk_image_t sk_image_new_raster_copy (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_raster_copy));

	internal virtual sk_image_t sk_image_new_raster_copy_with_pixmap (sk_pixmap_t pixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_raster_copy_with_pixmap));

	internal virtual sk_image_t sk_image_new_raster_data (GfxImageInfoNative* cinfo, sk_data_t pixels, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_image_new_raster_data));

	internal virtual bool sk_image_peek_pixels (sk_image_t image, sk_pixmap_t pixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_image_peek_pixels));

	internal virtual bool sk_image_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		throw NativeBackend.NotSupported (nameof (sk_image_read_pixels));

	internal virtual bool sk_image_read_pixels_into_pixmap (sk_image_t image, sk_pixmap_t dst, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		throw NativeBackend.NotSupported (nameof (sk_image_read_pixels_into_pixmap));

	internal virtual void sk_image_ref (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_ref));

	internal virtual sk_data_t sk_image_ref_encoded (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_ref_encoded));

	internal virtual bool sk_image_scale_pixels (sk_image_t image, sk_pixmap_t dst, GfxSamplingOptions* sampling, GfxImageCachingHint cachingHint) =>
		throw NativeBackend.NotSupported (nameof (sk_image_scale_pixels));

	internal virtual void sk_image_unref (sk_image_t cimage) =>
		throw NativeBackend.NotSupported (nameof (sk_image_unref));
}
