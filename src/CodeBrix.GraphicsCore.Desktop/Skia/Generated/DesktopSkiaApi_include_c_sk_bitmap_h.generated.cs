using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_bitmap_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_bitmap_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_bitmap_destructor (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_destructor (cbitmap);

	internal override void sk_bitmap_erase (sk_bitmap_t cbitmap, UInt32 color) =>
		Native.sk_bitmap_erase (cbitmap, color);

	internal override void sk_bitmap_erase_rect (sk_bitmap_t cbitmap, UInt32 color, GfxRectI* rect) =>
		Native.sk_bitmap_erase_rect (cbitmap, color, rect);

	internal override bool sk_bitmap_extract_alpha (sk_bitmap_t cbitmap, sk_bitmap_t dst, sk_paint_t paint, GfxPointI* offset) =>
		Native.sk_bitmap_extract_alpha (cbitmap, dst, paint, offset);

	internal override bool sk_bitmap_extract_subset (sk_bitmap_t cbitmap, sk_bitmap_t dst, GfxRectI* subset) =>
		Native.sk_bitmap_extract_subset (cbitmap, dst, subset);

	internal override void* sk_bitmap_get_addr (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Native.sk_bitmap_get_addr (cbitmap, x, y);

	internal override UInt16* sk_bitmap_get_addr_16 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Native.sk_bitmap_get_addr_16 (cbitmap, x, y);

	internal override UInt32* sk_bitmap_get_addr_32 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Native.sk_bitmap_get_addr_32 (cbitmap, x, y);

	internal override Byte* sk_bitmap_get_addr_8 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Native.sk_bitmap_get_addr_8 (cbitmap, x, y);

	internal override IntPtr sk_bitmap_get_byte_count (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_get_byte_count (cbitmap);

	internal override void sk_bitmap_get_info (sk_bitmap_t cbitmap, GfxImageInfoNative* info) =>
		Native.sk_bitmap_get_info (cbitmap, info);

	internal override UInt32 sk_bitmap_get_pixel_color (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Native.sk_bitmap_get_pixel_color (cbitmap, x, y);

	internal override void sk_bitmap_get_pixel_colors (sk_bitmap_t cbitmap, UInt32* colors) =>
		Native.sk_bitmap_get_pixel_colors (cbitmap, colors);

	internal override void* sk_bitmap_get_pixels (sk_bitmap_t cbitmap, IntPtr* length) =>
		Native.sk_bitmap_get_pixels (cbitmap, length);

	internal override IntPtr sk_bitmap_get_row_bytes (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_get_row_bytes (cbitmap);

	internal override bool sk_bitmap_install_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, void* releaseProc, void* context) =>
		Native.sk_bitmap_install_pixels (cbitmap, cinfo, pixels, rowBytes, releaseProc, context);

	internal override bool sk_bitmap_install_pixels_with_pixmap (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		Native.sk_bitmap_install_pixels_with_pixmap (cbitmap, cpixmap);

	internal override bool sk_bitmap_is_immutable (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_is_immutable (cbitmap);

	internal override bool sk_bitmap_is_null (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_is_null (cbitmap);

	internal override sk_shader_t sk_bitmap_make_shader (sk_bitmap_t cbitmap, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Native.sk_bitmap_make_shader (cbitmap, tmx, tmy, sampling, cmatrix);

	internal override sk_bitmap_t sk_bitmap_new () =>
		Native.sk_bitmap_new ();

	internal override void sk_bitmap_notify_pixels_changed (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_notify_pixels_changed (cbitmap);

	internal override bool sk_bitmap_peek_pixels (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		Native.sk_bitmap_peek_pixels (cbitmap, cpixmap);

	internal override bool sk_bitmap_ready_to_draw (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_ready_to_draw (cbitmap);

	internal override void sk_bitmap_reset (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_reset (cbitmap);

	internal override void sk_bitmap_set_immutable (sk_bitmap_t cbitmap) =>
		Native.sk_bitmap_set_immutable (cbitmap);

	internal override void sk_bitmap_set_pixels (sk_bitmap_t cbitmap, void* pixels) =>
		Native.sk_bitmap_set_pixels (cbitmap, pixels);

	internal override void sk_bitmap_swap (sk_bitmap_t cbitmap, sk_bitmap_t cother) =>
		Native.sk_bitmap_swap (cbitmap, cother);

	internal override bool sk_bitmap_try_alloc_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, IntPtr rowBytes) =>
		Native.sk_bitmap_try_alloc_pixels (cbitmap, requestedInfo, rowBytes);

	internal override bool sk_bitmap_try_alloc_pixels_with_flags (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, UInt32 flags) =>
		Native.sk_bitmap_try_alloc_pixels_with_flags (cbitmap, requestedInfo, flags);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_destructor")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_destructor (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_erase")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_erase (sk_bitmap_t cbitmap, UInt32 color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_erase_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_erase_rect (sk_bitmap_t cbitmap, UInt32 color, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_extract_alpha")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_extract_alpha (sk_bitmap_t cbitmap, sk_bitmap_t dst, sk_paint_t paint, GfxPointI* offset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_extract_subset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_extract_subset (sk_bitmap_t cbitmap, sk_bitmap_t dst, GfxRectI* subset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_bitmap_get_addr (sk_bitmap_t cbitmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_16")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt16* sk_bitmap_get_addr_16 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_32")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32* sk_bitmap_get_addr_32 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_addr_8")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte* sk_bitmap_get_addr_8 (sk_bitmap_t cbitmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_byte_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_bitmap_get_byte_count (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_info")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_get_info (sk_bitmap_t cbitmap, GfxImageInfoNative* info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixel_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_bitmap_get_pixel_color (sk_bitmap_t cbitmap, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixel_colors")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_get_pixel_colors (sk_bitmap_t cbitmap, UInt32* colors);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_bitmap_get_pixels (sk_bitmap_t cbitmap, /* size_t */ IntPtr* length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_get_row_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_bitmap_get_row_bytes (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_install_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_install_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes, void* releaseProc, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_install_pixels_with_pixmap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_install_pixels_with_pixmap (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_is_immutable (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_is_null")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_is_null (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_make_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_bitmap_make_shader (sk_bitmap_t cbitmap, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions* sampling, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_bitmap_t sk_bitmap_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_notify_pixels_changed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_notify_pixels_changed (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_peek_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_peek_pixels (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_ready_to_draw")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_ready_to_draw (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_reset (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_set_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_set_immutable (sk_bitmap_t cbitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_set_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_set_pixels (sk_bitmap_t cbitmap, void* pixels);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_swap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_bitmap_swap (sk_bitmap_t cbitmap, sk_bitmap_t cother);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_try_alloc_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_try_alloc_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_bitmap_try_alloc_pixels_with_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_bitmap_try_alloc_pixels_with_flags (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, UInt32 flags);
	}
}
