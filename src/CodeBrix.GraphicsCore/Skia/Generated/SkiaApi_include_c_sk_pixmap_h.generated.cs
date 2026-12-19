using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorspace_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_pixmap.h

	// void sk_color_get_bit_shift(int* a, int* r, int* g, int* b)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_get_bit_shift")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_color_get_bit_shift (Int32* a, Int32* r, Int32* g, Int32* b);

	// sk_pmcolor_t sk_color_premultiply(const sk_color_t color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_premultiply")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_color_premultiply (UInt32 color);

	// void sk_color_premultiply_array(const sk_color_t* colors, int size, sk_pmcolor_t* pmcolors)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_premultiply_array")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_color_premultiply_array (UInt32* colors, Int32 size, UInt32* pmcolors);

	// sk_color_t sk_color_unpremultiply(const sk_pmcolor_t pmcolor)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_unpremultiply")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_color_unpremultiply (UInt32 pmcolor);

	// void sk_color_unpremultiply_array(const sk_pmcolor_t* pmcolors, int size, sk_color_t* colors)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_unpremultiply_array")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_color_unpremultiply_array (UInt32* pmcolors, Int32 size, UInt32* colors);

	// bool sk_jpegencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_jpegencoder_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_jpegencoder_encode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_jpegencoder_encode (sk_wstream_t dst, sk_pixmap_t src, SKJpegEncoderOptions* options);

	// bool sk_pixmap_compute_is_opaque(const sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_compute_is_opaque")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_compute_is_opaque (sk_pixmap_t cpixmap);

	// void sk_pixmap_destructor(sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_destructor")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_destructor (sk_pixmap_t cpixmap);

	// bool sk_pixmap_erase_color(const sk_pixmap_t* cpixmap, sk_color_t color, const sk_irect_t* subset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_erase_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_erase_color (sk_pixmap_t cpixmap, UInt32 color, SKRectI* subset);

	// bool sk_pixmap_erase_color4f(const sk_pixmap_t* cpixmap, const sk_color4f_t* color, const sk_irect_t* subset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_erase_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_erase_color4f (sk_pixmap_t cpixmap, SKColorF* color, SKRectI* subset);

	// bool sk_pixmap_extract_subset(const sk_pixmap_t* cpixmap, sk_pixmap_t* result, const sk_irect_t* subset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_extract_subset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_extract_subset (sk_pixmap_t cpixmap, sk_pixmap_t result, SKRectI* subset);

	// sk_colorspace_t* sk_pixmap_get_colorspace(const sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_colorspace")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorspace_t sk_pixmap_get_colorspace (sk_pixmap_t cpixmap);

	// void sk_pixmap_get_info(const sk_pixmap_t* cpixmap, sk_imageinfo_t* cinfo)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_info")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_get_info (sk_pixmap_t cpixmap, SKImageInfoNative* cinfo);

	// float sk_pixmap_get_pixel_alphaf(const sk_pixmap_t* cpixmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_alphaf")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_pixmap_get_pixel_alphaf (sk_pixmap_t cpixmap, Int32 x, Int32 y);

	// sk_color_t sk_pixmap_get_pixel_color(const sk_pixmap_t* cpixmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_pixmap_get_pixel_color (sk_pixmap_t cpixmap, Int32 x, Int32 y);

	// void sk_pixmap_get_pixel_color4f(const sk_pixmap_t* cpixmap, int x, int y, sk_color4f_t* color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_get_pixel_color4f (sk_pixmap_t cpixmap, Int32 x, Int32 y, SKColorF* color);

	// size_t sk_pixmap_get_row_bytes(const sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_row_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_pixmap_get_row_bytes (sk_pixmap_t cpixmap);

	// void* sk_pixmap_get_writable_addr(const sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_writable_addr")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_pixmap_get_writable_addr (sk_pixmap_t cpixmap);

	// void* sk_pixmap_get_writeable_addr_with_xy(const sk_pixmap_t* cpixmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_writeable_addr_with_xy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_pixmap_get_writeable_addr_with_xy (sk_pixmap_t cpixmap, Int32 x, Int32 y);

	// sk_pixmap_t* sk_pixmap_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_pixmap_t sk_pixmap_new ();

	// sk_pixmap_t* sk_pixmap_new_with_params(const sk_imageinfo_t* cinfo, const void* addr, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_new_with_params")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_pixmap_t sk_pixmap_new_with_params (SKImageInfoNative* cinfo, void* addr, /* size_t */ IntPtr rowBytes);

	// bool sk_pixmap_read_pixels(const sk_pixmap_t* cpixmap, const sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_read_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_read_pixels (sk_pixmap_t cpixmap, SKImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY);

	// void sk_pixmap_reset(sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_reset (sk_pixmap_t cpixmap);

	// void sk_pixmap_reset_with_params(sk_pixmap_t* cpixmap, const sk_imageinfo_t* cinfo, const void* addr, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_reset_with_params")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_reset_with_params (sk_pixmap_t cpixmap, SKImageInfoNative* cinfo, void* addr, /* size_t */ IntPtr rowBytes);

	// bool sk_pixmap_scale_pixels(const sk_pixmap_t* cpixmap, const sk_pixmap_t* dst, const sk_sampling_options_t* sampling)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_scale_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pixmap_scale_pixels (sk_pixmap_t cpixmap, sk_pixmap_t dst, SKSamplingOptions* sampling);

	// void sk_pixmap_set_colorspace(sk_pixmap_t* cpixmap, sk_colorspace_t* colorspace)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_set_colorspace")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pixmap_set_colorspace (sk_pixmap_t cpixmap, sk_colorspace_t colorspace);

	// bool sk_pngencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_pngencoder_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pngencoder_encode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_pngencoder_encode (sk_wstream_t dst, sk_pixmap_t src, SKPngEncoderOptions* options);

	// void sk_swizzle_swap_rb(uint32_t* dest, const uint32_t* src, int count)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_swizzle_swap_rb")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_swizzle_swap_rb (UInt32* dest, UInt32* src, Int32 count);

	// bool sk_webpencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_webpencoder_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_webpencoder_encode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_webpencoder_encode (sk_wstream_t dst, sk_pixmap_t src, SKWebpEncoderOptions* options);

	// bool sk_webpencoder_encode_animated(sk_wstream_t* dst, const sk_webpencoder_frame_t* src, int count, const sk_webpencoder_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_webpencoder_encode_animated")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_webpencoder_encode_animated (sk_wstream_t dst, SKWebpEncoderFrameNative* src, Int32 count, SKWebpEncoderOptions* options);

	#endregion

}
