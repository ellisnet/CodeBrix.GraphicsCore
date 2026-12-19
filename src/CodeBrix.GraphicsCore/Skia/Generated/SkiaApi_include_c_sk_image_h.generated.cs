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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_image_async_read_result_get_count (sk_image_async_read_result_t result);

	// const void* sk_image_async_read_result_get_data(const sk_image_async_read_result_t* result, int32_t planeIndex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_image_async_read_result_get_data (sk_image_async_read_result_t result, Int32 planeIndex);

	// size_t sk_image_async_read_result_get_row_bytes(const sk_image_async_read_result_t* result, int32_t planeIndex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_row_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_image_async_read_result_get_row_bytes (sk_image_async_read_result_t result, Int32 planeIndex);

	// void sk_image_async_rescale_and_read_pixels(const sk_image_t* image, const sk_imageinfo_t* dstInfo, const sk_irect_t* srcRect, sk_image_rescale_gamma_t rescaleGamma, sk_image_rescale_mode_t rescaleMode, sk_image_async_read_pixels_proc callback, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_rescale_and_read_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_image_async_rescale_and_read_pixels (sk_image_t image, SKImageInfoNative* dstInfo, SKRectI* srcRect, SKImageRescaleGamma rescaleGamma, SKImageRescaleMode rescaleMode, void* callback, void* context);

	// sk_alphatype_t sk_image_get_alpha_type(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_alpha_type")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKAlphaType sk_image_get_alpha_type (sk_image_t image);

	// sk_colortype_t sk_image_get_color_type(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_color_type")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKColorTypeNative sk_image_get_color_type (sk_image_t image);

	// sk_colorspace_t* sk_image_get_colorspace(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_colorspace")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorspace_t sk_image_get_colorspace (sk_image_t image);

	// int sk_image_get_height(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_height")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_image_get_height (sk_image_t cimage);

	// uint32_t sk_image_get_unique_id(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_unique_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_image_get_unique_id (sk_image_t cimage);

	// int sk_image_get_width(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_width")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_image_get_width (sk_image_t cimage);

	// bool sk_image_is_alpha_only(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_alpha_only")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_is_alpha_only (sk_image_t image);

	// bool sk_image_is_lazy_generated(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_lazy_generated")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_is_lazy_generated (sk_image_t image);

	// bool sk_image_is_texture_backed(const sk_image_t* image)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_texture_backed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_is_texture_backed (sk_image_t image);

	// sk_image_t* sk_image_make_non_texture_image(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_non_texture_image")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_make_non_texture_image (sk_image_t cimage);

	// sk_image_t* sk_image_make_raster_image(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_raster_image")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_make_raster_image (sk_image_t cimage);

	// sk_shader_t* sk_image_make_raw_shader(const sk_image_t* image, sk_shader_tilemode_t tileX, sk_shader_tilemode_t tileY, const sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_raw_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_image_make_raw_shader (sk_image_t image, SKShaderTileMode tileX, SKShaderTileMode tileY, SKSamplingOptions* sampling, SKMatrix* cmatrix);

	// sk_shader_t* sk_image_make_shader(const sk_image_t* image, sk_shader_tilemode_t tileX, sk_shader_tilemode_t tileY, const sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_image_make_shader (sk_image_t image, SKShaderTileMode tileX, SKShaderTileMode tileY, SKSamplingOptions* sampling, SKMatrix* cmatrix);

	// sk_image_t* sk_image_make_subset_raster(const sk_image_t* cimage, const sk_irect_t* subset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_subset_raster")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_make_subset_raster (sk_image_t cimage, SKRectI* subset);

	// sk_image_t* sk_image_make_with_filter_raster(const sk_image_t* cimage, const sk_imagefilter_t* filter, const sk_irect_t* subset, const sk_irect_t* clipBounds, sk_irect_t* outSubset, sk_ipoint_t* outOffset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_with_filter_raster")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_make_with_filter_raster (sk_image_t cimage, sk_imagefilter_t filter, SKRectI* subset, SKRectI* clipBounds, SKRectI* outSubset, SKPointI* outOffset);

	// sk_image_t* sk_image_new_from_bitmap(const sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_bitmap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_from_bitmap (sk_bitmap_t cbitmap);

	// sk_image_t* sk_image_new_from_encoded(const sk_data_t* cdata)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_encoded")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_from_encoded (sk_data_t cdata);

	// sk_image_t* sk_image_new_from_picture(sk_picture_t* picture, const sk_isize_t* dimensions, const sk_matrix_t* cmatrix, const sk_paint_t* paint, bool useFloatingPointBitDepth, const sk_colorspace_t* colorSpace, const sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_picture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_from_picture (sk_picture_t picture, SKSizeI* dimensions, SKMatrix* cmatrix, sk_paint_t paint, [MarshalAs (UnmanagedType.I1)] bool useFloatingPointBitDepth, sk_colorspace_t colorSpace, sk_surfaceprops_t props);

	// sk_image_t* sk_image_new_raster(const sk_pixmap_t* pixmap, sk_image_raster_release_proc releaseProc, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_raster (sk_pixmap_t pixmap, void* releaseProc, void* context);

	// sk_image_t* sk_image_new_raster_copy(const sk_imageinfo_t* cinfo, const void* pixels, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_raster_copy (SKImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes);

	// sk_image_t* sk_image_new_raster_copy_with_pixmap(const sk_pixmap_t* pixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_copy_with_pixmap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_raster_copy_with_pixmap (sk_pixmap_t pixmap);

	// sk_image_t* sk_image_new_raster_data(const sk_imageinfo_t* cinfo, sk_data_t* pixels, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_image_new_raster_data (SKImageInfoNative* cinfo, sk_data_t pixels, /* size_t */ IntPtr rowBytes);

	// bool sk_image_peek_pixels(const sk_image_t* image, sk_pixmap_t* pixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_peek_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_peek_pixels (sk_image_t image, sk_pixmap_t pixmap);

	// bool sk_image_read_pixels(const sk_image_t* image, const sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY, sk_image_caching_hint_t cachingHint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_read_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_read_pixels (sk_image_t image, SKImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY, SKImageCachingHint cachingHint);

	// bool sk_image_read_pixels_into_pixmap(const sk_image_t* image, const sk_pixmap_t* dst, int srcX, int srcY, sk_image_caching_hint_t cachingHint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_read_pixels_into_pixmap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_read_pixels_into_pixmap (sk_image_t image, sk_pixmap_t dst, Int32 srcX, Int32 srcY, SKImageCachingHint cachingHint);

	// void sk_image_ref(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_image_ref (sk_image_t cimage);

	// sk_data_t* sk_image_ref_encoded(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_ref_encoded")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_image_ref_encoded (sk_image_t cimage);

	// bool sk_image_scale_pixels(const sk_image_t* image, const sk_pixmap_t* dst, const sk_sampling_options_t* sampling, sk_image_caching_hint_t cachingHint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_scale_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_image_scale_pixels (sk_image_t image, sk_pixmap_t dst, SKSamplingOptions* sampling, SKImageCachingHint cachingHint);

	// void sk_image_unref(const sk_image_t* cimage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_image_unref (sk_image_t cimage);

	#endregion

}
