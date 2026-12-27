using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_colorspace_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_pixmap_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_color_get_bit_shift (Int32* a, Int32* r, Int32* g, Int32* b) =>
		Native.sk_color_get_bit_shift (a, r, g, b);

	internal override UInt32 sk_color_premultiply (UInt32 color) =>
		Native.sk_color_premultiply (color);

	internal override void sk_color_premultiply_array (UInt32* colors, Int32 size, UInt32* pmcolors) =>
		Native.sk_color_premultiply_array (colors, size, pmcolors);

	internal override UInt32 sk_color_unpremultiply (UInt32 pmcolor) =>
		Native.sk_color_unpremultiply (pmcolor);

	internal override void sk_color_unpremultiply_array (UInt32* pmcolors, Int32 size, UInt32* colors) =>
		Native.sk_color_unpremultiply_array (pmcolors, size, colors);

	internal override bool sk_jpegencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxJpegEncoderOptions* options) =>
		Native.sk_jpegencoder_encode (dst, src, options);

	internal override bool sk_pixmap_compute_is_opaque (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_compute_is_opaque (cpixmap);

	internal override void sk_pixmap_destructor (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_destructor (cpixmap);

	internal override bool sk_pixmap_erase_color (sk_pixmap_t cpixmap, UInt32 color, GfxRectI* subset) =>
		Native.sk_pixmap_erase_color (cpixmap, color, subset);

	internal override bool sk_pixmap_erase_color4f (sk_pixmap_t cpixmap, GfxColorF* color, GfxRectI* subset) =>
		Native.sk_pixmap_erase_color4f (cpixmap, color, subset);

	internal override bool sk_pixmap_extract_subset (sk_pixmap_t cpixmap, sk_pixmap_t result, GfxRectI* subset) =>
		Native.sk_pixmap_extract_subset (cpixmap, result, subset);

	internal override sk_colorspace_t sk_pixmap_get_colorspace (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_get_colorspace (cpixmap);

	internal override void sk_pixmap_get_info (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo) =>
		Native.sk_pixmap_get_info (cpixmap, cinfo);

	internal override Single sk_pixmap_get_pixel_alphaf (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Native.sk_pixmap_get_pixel_alphaf (cpixmap, x, y);

	internal override UInt32 sk_pixmap_get_pixel_color (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Native.sk_pixmap_get_pixel_color (cpixmap, x, y);

	internal override void sk_pixmap_get_pixel_color4f (sk_pixmap_t cpixmap, Int32 x, Int32 y, GfxColorF* color) =>
		Native.sk_pixmap_get_pixel_color4f (cpixmap, x, y, color);

	internal override IntPtr sk_pixmap_get_row_bytes (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_get_row_bytes (cpixmap);

	internal override void* sk_pixmap_get_writable_addr (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_get_writable_addr (cpixmap);

	internal override void* sk_pixmap_get_writeable_addr_with_xy (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Native.sk_pixmap_get_writeable_addr_with_xy (cpixmap, x, y);

	internal override sk_pixmap_t sk_pixmap_new () =>
		Native.sk_pixmap_new ();

	internal override sk_pixmap_t sk_pixmap_new_with_params (GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		Native.sk_pixmap_new_with_params (cinfo, addr, rowBytes);

	internal override bool sk_pixmap_read_pixels (sk_pixmap_t cpixmap, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		Native.sk_pixmap_read_pixels (cpixmap, dstInfo, dstPixels, dstRowBytes, srcX, srcY);

	internal override void sk_pixmap_reset (sk_pixmap_t cpixmap) =>
		Native.sk_pixmap_reset (cpixmap);

	internal override void sk_pixmap_reset_with_params (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		Native.sk_pixmap_reset_with_params (cpixmap, cinfo, addr, rowBytes);

	internal override bool sk_pixmap_scale_pixels (sk_pixmap_t cpixmap, sk_pixmap_t dst, GfxSamplingOptions* sampling) =>
		Native.sk_pixmap_scale_pixels (cpixmap, dst, sampling);

	internal override void sk_pixmap_set_colorspace (sk_pixmap_t cpixmap, sk_colorspace_t colorspace) =>
		Native.sk_pixmap_set_colorspace (cpixmap, colorspace);

	internal override bool sk_pngencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxPngEncoderOptions* options) =>
		Native.sk_pngencoder_encode (dst, src, options);

	internal override void sk_swizzle_swap_rb (UInt32* dest, UInt32* src, Int32 count) =>
		Native.sk_swizzle_swap_rb (dest, src, count);

	internal override bool sk_webpencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxWebpEncoderOptions* options) =>
		Native.sk_webpencoder_encode (dst, src, options);

	internal override bool sk_webpencoder_encode_animated (sk_wstream_t dst, GfxWebpEncoderFrameNative* src, Int32 count, GfxWebpEncoderOptions* options) =>
		Native.sk_webpencoder_encode_animated (dst, src, count, options);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_get_bit_shift")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_color_get_bit_shift (Int32* a, Int32* r, Int32* g, Int32* b);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_premultiply")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_color_premultiply (UInt32 color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_premultiply_array")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_color_premultiply_array (UInt32* colors, Int32 size, UInt32* pmcolors);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_unpremultiply")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_color_unpremultiply (UInt32 pmcolor);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color_unpremultiply_array")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_color_unpremultiply_array (UInt32* pmcolors, Int32 size, UInt32* colors);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_jpegencoder_encode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_jpegencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxJpegEncoderOptions* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_compute_is_opaque")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_compute_is_opaque (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_destructor")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_destructor (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_erase_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_erase_color (sk_pixmap_t cpixmap, UInt32 color, GfxRectI* subset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_erase_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_erase_color4f (sk_pixmap_t cpixmap, GfxColorF* color, GfxRectI* subset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_extract_subset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_extract_subset (sk_pixmap_t cpixmap, sk_pixmap_t result, GfxRectI* subset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_colorspace")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_pixmap_get_colorspace (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_info")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_get_info (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_alphaf")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_pixmap_get_pixel_alphaf (sk_pixmap_t cpixmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_pixmap_get_pixel_color (sk_pixmap_t cpixmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_pixel_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_get_pixel_color4f (sk_pixmap_t cpixmap, Int32 x, Int32 y, GfxColorF* color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_row_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_pixmap_get_row_bytes (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_writable_addr")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_pixmap_get_writable_addr (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_get_writeable_addr_with_xy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_pixmap_get_writeable_addr_with_xy (sk_pixmap_t cpixmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pixmap_t sk_pixmap_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_new_with_params")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pixmap_t sk_pixmap_new_with_params (GfxImageInfoNative* cinfo, void* addr, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_read_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_read_pixels (sk_pixmap_t cpixmap, GfxImageInfoNative* dstInfo, void* dstPixels, /* size_t */ IntPtr dstRowBytes, Int32 srcX, Int32 srcY);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_reset (sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_reset_with_params")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_reset_with_params (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo, void* addr, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_scale_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pixmap_scale_pixels (sk_pixmap_t cpixmap, sk_pixmap_t dst, GfxSamplingOptions* sampling);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pixmap_set_colorspace")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pixmap_set_colorspace (sk_pixmap_t cpixmap, sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pngencoder_encode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pngencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxPngEncoderOptions* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_swizzle_swap_rb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_swizzle_swap_rb (UInt32* dest, UInt32* src, Int32 count);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_webpencoder_encode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_webpencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxWebpEncoderOptions* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_webpencoder_encode_animated")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_webpencoder_encode_animated (sk_wstream_t dst, GfxWebpEncoderFrameNative* src, Int32 count, GfxWebpEncoderOptions* options);
	}
}
