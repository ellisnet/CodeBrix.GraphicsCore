using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_image.h

	// int32_t sk_image_async_read_result_get_count(const sk_image_async_read_result_t* result)
	internal static Int32 sk_image_async_read_result_get_count (sk_image_async_read_result_t result) =>
		Backend.sk_image_async_read_result_get_count (NativeHandle.Live (result, "GfxImageReadPixelsResult"));

	// const void* sk_image_async_read_result_get_data(const sk_image_async_read_result_t* result, int32_t planeIndex)
	internal static void* sk_image_async_read_result_get_data (sk_image_async_read_result_t result, Int32 planeIndex) =>
		Backend.sk_image_async_read_result_get_data (NativeHandle.Live (result, "GfxImageReadPixelsResult"), planeIndex);

	// size_t sk_image_async_read_result_get_row_bytes(const sk_image_async_read_result_t* result, int32_t planeIndex)
	internal static IntPtr sk_image_async_read_result_get_row_bytes (sk_image_async_read_result_t result, Int32 planeIndex) =>
		Backend.sk_image_async_read_result_get_row_bytes (NativeHandle.Live (result, "GfxImageReadPixelsResult"), planeIndex);

	// void sk_image_async_rescale_and_read_pixels(const sk_image_t* image, const sk_imageinfo_t* dstInfo, const sk_irect_t* srcRect, sk_image_rescale_gamma_t rescaleGamma, sk_image_rescale_mode_t rescaleMode, sk_image_async_read_pixels_proc callback, void* context)
	internal static void sk_image_async_rescale_and_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Backend.sk_image_async_rescale_and_read_pixels (NativeHandle.Live (image, "GfxImage"), dstInfo, srcRect, rescaleGamma, rescaleMode, callback, context);

	// sk_alphatype_t sk_image_get_alpha_type(const sk_image_t* image)
	internal static GfxAlphaType sk_image_get_alpha_type (sk_image_t image) =>
		Backend.sk_image_get_alpha_type (NativeHandle.Live (image, "GfxImage"));

	// sk_colortype_t sk_image_get_color_type(const sk_image_t* image)
	internal static GfxColorTypeNative sk_image_get_color_type (sk_image_t image) =>
		Backend.sk_image_get_color_type (NativeHandle.Live (image, "GfxImage"));

	// sk_colorspace_t* sk_image_get_colorspace(const sk_image_t* image)
	internal static sk_colorspace_t sk_image_get_colorspace (sk_image_t image) =>
		Backend.sk_image_get_colorspace (NativeHandle.Live (image, "GfxImage"));

	// int sk_image_get_height(const sk_image_t* cimage)
	internal static Int32 sk_image_get_height (sk_image_t cimage) =>
		Backend.sk_image_get_height (NativeHandle.Live (cimage, "GfxImage"));

	// uint32_t sk_image_get_unique_id(const sk_image_t* cimage)
	internal static UInt32 sk_image_get_unique_id (sk_image_t cimage) =>
		Backend.sk_image_get_unique_id (NativeHandle.Live (cimage, "GfxImage"));

	// int sk_image_get_width(const sk_image_t* cimage)
	internal static Int32 sk_image_get_width (sk_image_t cimage) =>
		Backend.sk_image_get_width (NativeHandle.Live (cimage, "GfxImage"));

	// bool sk_image_is_alpha_only(const sk_image_t* image)
	internal static bool sk_image_is_alpha_only (sk_image_t image) =>
		Backend.sk_image_is_alpha_only (NativeHandle.Live (image, "GfxImage"));

	// bool sk_image_is_lazy_generated(const sk_image_t* image)
	internal static bool sk_image_is_lazy_generated (sk_image_t image) =>
		Backend.sk_image_is_lazy_generated (NativeHandle.Live (image, "GfxImage"));

	// bool sk_image_is_texture_backed(const sk_image_t* image)
	internal static bool sk_image_is_texture_backed (sk_image_t image) =>
		Backend.sk_image_is_texture_backed (NativeHandle.Live (image, "GfxImage"));

	// sk_image_t* sk_image_make_non_texture_image(const sk_image_t* cimage)
	internal static sk_image_t sk_image_make_non_texture_image (sk_image_t cimage) =>
		Backend.sk_image_make_non_texture_image (NativeHandle.Live (cimage, "GfxImage"));

	// sk_image_t* sk_image_make_raster_image(const sk_image_t* cimage)
	internal static sk_image_t sk_image_make_raster_image (sk_image_t cimage) =>
		Backend.sk_image_make_raster_image (NativeHandle.Live (cimage, "GfxImage"));

	// sk_shader_t* sk_image_make_raw_shader(const sk_image_t* image, sk_shader_tilemode_t tileX, sk_shader_tilemode_t tileY, const sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	internal static sk_shader_t sk_image_make_raw_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Backend.sk_image_make_raw_shader (NativeHandle.Live (image, "GfxImage"), tileX, tileY, sampling, cmatrix);

	// sk_shader_t* sk_image_make_shader(const sk_image_t* image, sk_shader_tilemode_t tileX, sk_shader_tilemode_t tileY, const sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	internal static sk_shader_t sk_image_make_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Backend.sk_image_make_shader (NativeHandle.Live (image, "GfxImage"), tileX, tileY, sampling, cmatrix);

	// sk_image_t* sk_image_make_subset_raster(const sk_image_t* cimage, const sk_irect_t* subset)
	internal static sk_image_t sk_image_make_subset_raster (sk_image_t cimage, GfxRectI* subset) =>
		Backend.sk_image_make_subset_raster (NativeHandle.Live (cimage, "GfxImage"), subset);

	// sk_image_t* sk_image_make_with_filter_raster(const sk_image_t* cimage, const sk_imagefilter_t* filter, const sk_irect_t* subset, const sk_irect_t* clipBounds, sk_irect_t* outSubset, sk_ipoint_t* outOffset)
	internal static sk_image_t sk_image_make_with_filter_raster (sk_image_t cimage, sk_imagefilter_t filter, GfxRectI* subset, GfxRectI* clipBounds, GfxRectI* outSubset, GfxPointI* outOffset) =>
		Backend.sk_image_make_with_filter_raster (cimage, filter, subset, clipBounds, outSubset, outOffset);

	// sk_image_t* sk_image_new_from_bitmap(const sk_bitmap_t* cbitmap)
	internal static sk_image_t sk_image_new_from_bitmap (sk_bitmap_t cbitmap) =>
		Backend.sk_image_new_from_bitmap (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// sk_image_t* sk_image_new_from_encoded(const sk_data_t* cdata)
	internal static sk_image_t sk_image_new_from_encoded (sk_data_t cdata) =>
		Backend.sk_image_new_from_encoded (cdata);

	// sk_image_t* sk_image_new_from_picture(sk_picture_t* picture, const sk_isize_t* dimensions, const sk_matrix_t* cmatrix, const sk_paint_t* paint, bool useFloatingPointBitDepth, const sk_colorspace_t* colorSpace, const sk_surfaceprops_t* props)
	internal static sk_image_t sk_image_new_from_picture (sk_picture_t picture, GfxSizeI* dimensions, GfxMatrix* cmatrix, sk_paint_t paint, bool useFloatingPointBitDepth, sk_colorspace_t colorSpace, sk_surfaceprops_t props) =>
		Backend.sk_image_new_from_picture (picture, dimensions, cmatrix, paint, useFloatingPointBitDepth, colorSpace, props);

	// sk_image_t* sk_image_new_raster(const sk_pixmap_t* pixmap, sk_image_raster_release_proc releaseProc, void* context)
	internal static sk_image_t sk_image_new_raster (sk_pixmap_t pixmap, void* releaseProc, void* context) =>
		Backend.sk_image_new_raster (NativeHandle.Live (pixmap, "GfxPixmap"), releaseProc, context);

	// sk_image_t* sk_image_new_raster_copy(const sk_imageinfo_t* cinfo, const void* pixels, size_t rowBytes)
	internal static sk_image_t sk_image_new_raster_copy (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes) =>
		Backend.sk_image_new_raster_copy (cinfo, pixels, rowBytes);

	// sk_image_t* sk_image_new_raster_copy_with_pixmap(const sk_pixmap_t* pixmap)
	internal static sk_image_t sk_image_new_raster_copy_with_pixmap (sk_pixmap_t pixmap) =>
		Backend.sk_image_new_raster_copy_with_pixmap (NativeHandle.Live (pixmap, "GfxPixmap"));

	// sk_image_t* sk_image_new_raster_data(const sk_imageinfo_t* cinfo, sk_data_t* pixels, size_t rowBytes)
	internal static sk_image_t sk_image_new_raster_data (GfxImageInfoNative* cinfo, sk_data_t pixels, IntPtr rowBytes) =>
		Backend.sk_image_new_raster_data (cinfo, pixels, rowBytes);

	// bool sk_image_peek_pixels(const sk_image_t* image, sk_pixmap_t* pixmap)
	internal static bool sk_image_peek_pixels (sk_image_t image, sk_pixmap_t pixmap) =>
		Backend.sk_image_peek_pixels (NativeHandle.Live (image, "GfxImage"), pixmap);

	// bool sk_image_read_pixels(const sk_image_t* image, const sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY, sk_image_caching_hint_t cachingHint)
	internal static bool sk_image_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		Backend.sk_image_read_pixels (NativeHandle.Live (image, "GfxImage"), dstInfo, dstPixels, dstRowBytes, srcX, srcY, cachingHint);

	// bool sk_image_read_pixels_into_pixmap(const sk_image_t* image, const sk_pixmap_t* dst, int srcX, int srcY, sk_image_caching_hint_t cachingHint)
	internal static bool sk_image_read_pixels_into_pixmap (sk_image_t image, sk_pixmap_t dst, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		Backend.sk_image_read_pixels_into_pixmap (NativeHandle.Live (image, "GfxImage"), NativeHandle.Live (dst, "GfxPixmap"), srcX, srcY, cachingHint);

	// void sk_image_ref(const sk_image_t* cimage)
	internal static void sk_image_ref (sk_image_t cimage) =>
		Backend.sk_image_ref (cimage);

	// sk_data_t* sk_image_ref_encoded(const sk_image_t* cimage)
	internal static sk_data_t sk_image_ref_encoded (sk_image_t cimage) =>
		Backend.sk_image_ref_encoded (NativeHandle.Live (cimage, "GfxImage"));

	// bool sk_image_scale_pixels(const sk_image_t* image, const sk_pixmap_t* dst, const sk_sampling_options_t* sampling, sk_image_caching_hint_t cachingHint)
	internal static bool sk_image_scale_pixels (sk_image_t image, sk_pixmap_t dst, GfxSamplingOptions* sampling, GfxImageCachingHint cachingHint) =>
		Backend.sk_image_scale_pixels (NativeHandle.Live (image, "GfxImage"), NativeHandle.Live (dst, "GfxPixmap"), sampling, cachingHint);

	// void sk_image_unref(const sk_image_t* cimage)
	internal static void sk_image_unref (sk_image_t cimage) =>
		Backend.sk_image_unref (cimage);

	#endregion

}
