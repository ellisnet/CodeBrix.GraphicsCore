using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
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

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_image_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override Int32 sk_image_async_read_result_get_count (sk_image_async_read_result_t result) =>
		Native.sk_image_async_read_result_get_count (result);

	internal override void* sk_image_async_read_result_get_data (sk_image_async_read_result_t result, Int32 planeIndex) =>
		Native.sk_image_async_read_result_get_data (result, planeIndex);

	internal override IntPtr sk_image_async_read_result_get_row_bytes (sk_image_async_read_result_t result, Int32 planeIndex) =>
		Native.sk_image_async_read_result_get_row_bytes (result, planeIndex);

	internal override void sk_image_async_rescale_and_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Native.sk_image_async_rescale_and_read_pixels (image, dstInfo, srcRect, rescaleGamma, rescaleMode, callback, context);

	internal override GfxAlphaType sk_image_get_alpha_type (sk_image_t image) =>
		Native.sk_image_get_alpha_type (image);

	internal override GfxColorTypeNative sk_image_get_color_type (sk_image_t image) =>
		Native.sk_image_get_color_type (image);

	internal override sk_colorspace_t sk_image_get_colorspace (sk_image_t image) =>
		Native.sk_image_get_colorspace (image);

	internal override Int32 sk_image_get_height (sk_image_t cimage) =>
		Native.sk_image_get_height (cimage);

	internal override UInt32 sk_image_get_unique_id (sk_image_t cimage) =>
		Native.sk_image_get_unique_id (cimage);

	internal override Int32 sk_image_get_width (sk_image_t cimage) =>
		Native.sk_image_get_width (cimage);

	internal override bool sk_image_is_alpha_only (sk_image_t image) =>
		Native.sk_image_is_alpha_only (image);

	internal override bool sk_image_is_lazy_generated (sk_image_t image) =>
		Native.sk_image_is_lazy_generated (image);

	internal override bool sk_image_is_texture_backed (sk_image_t image) =>
		Native.sk_image_is_texture_backed (image);

	internal override sk_image_t sk_image_make_non_texture_image (sk_image_t cimage) =>
		Native.sk_image_make_non_texture_image (cimage);

	internal override sk_image_t sk_image_make_raster_image (sk_image_t cimage) =>
		Native.sk_image_make_raster_image (cimage);

	internal override sk_shader_t sk_image_make_raw_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Native.sk_image_make_raw_shader (image, tileX, tileY, sampling, cmatrix);

	internal override sk_shader_t sk_image_make_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Native.sk_image_make_shader (image, tileX, tileY, sampling, cmatrix);

	internal override sk_image_t sk_image_make_subset_raster (sk_image_t cimage, GfxRectI* subset) =>
		Native.sk_image_make_subset_raster (cimage, subset);

	internal override sk_image_t sk_image_make_with_filter_raster (sk_image_t cimage, sk_imagefilter_t filter, GfxRectI* subset, GfxRectI* clipBounds, GfxRectI* outSubset, GfxPointI* outOffset) =>
		Native.sk_image_make_with_filter_raster (cimage, filter, subset, clipBounds, outSubset, outOffset);

	internal override sk_image_t sk_image_new_from_bitmap (sk_bitmap_t cbitmap) =>
		Native.sk_image_new_from_bitmap (cbitmap);

	internal override sk_image_t sk_image_new_from_encoded (sk_data_t cdata) =>
		Native.sk_image_new_from_encoded (cdata);

	internal override sk_image_t sk_image_new_from_picture (sk_picture_t picture, GfxSizeI* dimensions, GfxMatrix* cmatrix, sk_paint_t paint, bool useFloatingPointBitDepth, sk_colorspace_t colorSpace, sk_surfaceprops_t props) =>
		Native.sk_image_new_from_picture (picture, dimensions, cmatrix, paint, useFloatingPointBitDepth, colorSpace, props);

	internal override sk_image_t sk_image_new_raster (sk_pixmap_t pixmap, void* releaseProc, void* context) =>
		Native.sk_image_new_raster (pixmap, releaseProc, context);

	internal override sk_image_t sk_image_new_raster_copy (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes) =>
		Native.sk_image_new_raster_copy (cinfo, pixels, rowBytes);

	internal override sk_image_t sk_image_new_raster_copy_with_pixmap (sk_pixmap_t pixmap) =>
		Native.sk_image_new_raster_copy_with_pixmap (pixmap);

	internal override sk_image_t sk_image_new_raster_data (GfxImageInfoNative* cinfo, sk_data_t pixels, IntPtr rowBytes) =>
		Native.sk_image_new_raster_data (cinfo, pixels, rowBytes);

	internal override bool sk_image_peek_pixels (sk_image_t image, sk_pixmap_t pixmap) =>
		Native.sk_image_peek_pixels (image, pixmap);

	internal override bool sk_image_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		Native.sk_image_read_pixels (image, dstInfo, dstPixels, dstRowBytes, srcX, srcY, cachingHint);

	internal override bool sk_image_read_pixels_into_pixmap (sk_image_t image, sk_pixmap_t dst, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint) =>
		Native.sk_image_read_pixels_into_pixmap (image, dst, srcX, srcY, cachingHint);

	internal override void sk_image_ref (sk_image_t cimage) =>
		Native.sk_image_ref (cimage);

	internal override sk_data_t sk_image_ref_encoded (sk_image_t cimage) =>
		Native.sk_image_ref_encoded (cimage);

	internal override bool sk_image_scale_pixels (sk_image_t image, sk_pixmap_t dst, GfxSamplingOptions* sampling, GfxImageCachingHint cachingHint) =>
		Native.sk_image_scale_pixels (image, dst, sampling, cachingHint);

	internal override void sk_image_unref (sk_image_t cimage) =>
		Native.sk_image_unref (cimage);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_image_async_read_result_get_count (sk_image_async_read_result_t result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_image_async_read_result_get_data (sk_image_async_read_result_t result, Int32 planeIndex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_read_result_get_row_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_image_async_read_result_get_row_bytes (sk_image_async_read_result_t result, Int32 planeIndex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_async_rescale_and_read_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_image_async_rescale_and_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_alpha_type")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxAlphaType sk_image_get_alpha_type (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_color_type")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxColorTypeNative sk_image_get_color_type (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_colorspace")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_image_get_colorspace (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_height")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_image_get_height (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_unique_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_image_get_unique_id (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_get_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_image_get_width (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_alpha_only")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_is_alpha_only (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_lazy_generated")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_is_lazy_generated (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_is_texture_backed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_is_texture_backed (sk_image_t image);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_non_texture_image")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_make_non_texture_image (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_raster_image")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_make_raster_image (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_raw_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_image_make_raw_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_image_make_shader (sk_image_t image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_subset_raster")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_make_subset_raster (sk_image_t cimage, GfxRectI* subset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_make_with_filter_raster")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_make_with_filter_raster (sk_image_t cimage, sk_imagefilter_t filter, GfxRectI* subset, GfxRectI* clipBounds, GfxRectI* outSubset, GfxPointI* outOffset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_bitmap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_from_bitmap (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_encoded")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_from_encoded (sk_data_t cdata);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_from_picture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_from_picture (sk_picture_t picture, GfxSizeI* dimensions, GfxMatrix* cmatrix, sk_paint_t paint, [MarshalAs (UnmanagedType.I1)] bool useFloatingPointBitDepth, sk_colorspace_t colorSpace, sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_raster (sk_pixmap_t pixmap, void* releaseProc, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_raster_copy (GfxImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_copy_with_pixmap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_raster_copy_with_pixmap (sk_pixmap_t pixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_new_raster_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_image_new_raster_data (GfxImageInfoNative* cinfo, sk_data_t pixels, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_peek_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_peek_pixels (sk_image_t image, sk_pixmap_t pixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_read_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_read_pixels (sk_image_t image, GfxImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_read_pixels_into_pixmap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_read_pixels_into_pixmap (sk_image_t image, sk_pixmap_t dst, Int32 srcX, Int32 srcY, GfxImageCachingHint cachingHint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_image_ref (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_ref_encoded")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_image_ref_encoded (sk_image_t cimage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_scale_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_image_scale_pixels (sk_image_t image, sk_pixmap_t dst, GfxSamplingOptions* sampling, GfxImageCachingHint cachingHint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_image_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_image_unref (sk_image_t cimage);
	}
}
