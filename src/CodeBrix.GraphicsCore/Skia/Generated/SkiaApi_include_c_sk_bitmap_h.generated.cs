using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_bitmap_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_bitmap.h

	// void sk_bitmap_destructor(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_destructor")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_destructor (sk_bitmap_t cbitmap);

	// void sk_bitmap_erase(sk_bitmap_t* cbitmap, sk_color_t color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_erase")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_erase (sk_bitmap_t cbitmap, UInt32 color);

	// void sk_bitmap_erase_rect(sk_bitmap_t* cbitmap, sk_color_t color, sk_irect_t* rect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_erase_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_erase_rect (sk_bitmap_t cbitmap, UInt32 color, SKRectI* rect);

	// bool sk_bitmap_extract_alpha(sk_bitmap_t* cbitmap, sk_bitmap_t* dst, const sk_paint_t* paint, sk_ipoint_t* offset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_extract_alpha")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_extract_alpha (sk_bitmap_t cbitmap, sk_bitmap_t dst, sk_paint_t paint, SKPointI* offset);

	// bool sk_bitmap_extract_subset(sk_bitmap_t* cbitmap, sk_bitmap_t* dst, sk_irect_t* subset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_extract_subset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_extract_subset (sk_bitmap_t cbitmap, sk_bitmap_t dst, SKRectI* subset);

	// void* sk_bitmap_get_addr(sk_bitmap_t* cbitmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_bitmap_get_addr (sk_bitmap_t cbitmap, Int32 x, Int32 y);

	// uint16_t* sk_bitmap_get_addr_16(sk_bitmap_t* cbitmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_16")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt16* sk_bitmap_get_addr_16 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

	// uint32_t* sk_bitmap_get_addr_32(sk_bitmap_t* cbitmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_32")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32* sk_bitmap_get_addr_32 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

	// uint8_t* sk_bitmap_get_addr_8(sk_bitmap_t* cbitmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_8")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte* sk_bitmap_get_addr_8 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

	// size_t sk_bitmap_get_byte_count(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_byte_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_bitmap_get_byte_count (sk_bitmap_t cbitmap);

	// void sk_bitmap_get_info(sk_bitmap_t* cbitmap, sk_imageinfo_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_info")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_get_info (sk_bitmap_t cbitmap, SKImageInfoNative* info);

	// sk_color_t sk_bitmap_get_pixel_color(sk_bitmap_t* cbitmap, int x, int y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixel_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_bitmap_get_pixel_color (sk_bitmap_t cbitmap, Int32 x, Int32 y);

	// void sk_bitmap_get_pixel_colors(sk_bitmap_t* cbitmap, sk_color_t* colors)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixel_colors")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_get_pixel_colors (sk_bitmap_t cbitmap, UInt32* colors);

	// void* sk_bitmap_get_pixels(sk_bitmap_t* cbitmap, size_t* length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_bitmap_get_pixels (sk_bitmap_t cbitmap, /* size_t */ IntPtr* length);

	// size_t sk_bitmap_get_row_bytes(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_row_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_bitmap_get_row_bytes (sk_bitmap_t cbitmap);

	// bool sk_bitmap_install_pixels(sk_bitmap_t* cbitmap, const sk_imageinfo_t* cinfo, void* pixels, size_t rowBytes, const sk_bitmap_release_proc releaseProc, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_install_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_install_pixels (sk_bitmap_t cbitmap, SKImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes, void* releaseProc, void* context);

	// bool sk_bitmap_install_pixels_with_pixmap(sk_bitmap_t* cbitmap, const sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_install_pixels_with_pixmap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_install_pixels_with_pixmap (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap);

	// bool sk_bitmap_is_immutable(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_is_immutable (sk_bitmap_t cbitmap);

	// bool sk_bitmap_is_null(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_is_null")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_is_null (sk_bitmap_t cbitmap);

	// sk_shader_t* sk_bitmap_make_shader(sk_bitmap_t* cbitmap, sk_shader_tilemode_t tmx, sk_shader_tilemode_t tmy, sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_make_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_bitmap_make_shader (sk_bitmap_t cbitmap, SKShaderTileMode tmx, SKShaderTileMode tmy, SKSamplingOptions* sampling, SKMatrix* cmatrix);

	// sk_bitmap_t* sk_bitmap_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_bitmap_t sk_bitmap_new ();

	// void sk_bitmap_notify_pixels_changed(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_notify_pixels_changed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_notify_pixels_changed (sk_bitmap_t cbitmap);

	// bool sk_bitmap_peek_pixels(sk_bitmap_t* cbitmap, sk_pixmap_t* cpixmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_peek_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_peek_pixels (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap);

	// bool sk_bitmap_ready_to_draw(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_ready_to_draw")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_ready_to_draw (sk_bitmap_t cbitmap);

	// void sk_bitmap_reset(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_reset (sk_bitmap_t cbitmap);

	// void sk_bitmap_set_immutable(sk_bitmap_t* cbitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_set_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_set_immutable (sk_bitmap_t cbitmap);

	// void sk_bitmap_set_pixels(sk_bitmap_t* cbitmap, void* pixels)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_set_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_set_pixels (sk_bitmap_t cbitmap, void* pixels);

	// void sk_bitmap_swap(sk_bitmap_t* cbitmap, sk_bitmap_t* cother)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_swap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_bitmap_swap (sk_bitmap_t cbitmap, sk_bitmap_t cother);

	// bool sk_bitmap_try_alloc_pixels(sk_bitmap_t* cbitmap, const sk_imageinfo_t* requestedInfo, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_try_alloc_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_try_alloc_pixels (sk_bitmap_t cbitmap, SKImageInfoNative* requestedInfo, /* size_t */ IntPtr rowBytes);

	// bool sk_bitmap_try_alloc_pixels_with_flags(sk_bitmap_t* cbitmap, const sk_imageinfo_t* requestedInfo, uint32_t flags)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_try_alloc_pixels_with_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_bitmap_try_alloc_pixels_with_flags (sk_bitmap_t cbitmap, SKImageInfoNative* requestedInfo, UInt32 flags);

	#endregion

}
