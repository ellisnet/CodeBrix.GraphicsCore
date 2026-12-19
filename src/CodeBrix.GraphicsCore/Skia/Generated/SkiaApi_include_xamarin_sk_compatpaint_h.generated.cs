using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_compatpaint_t = System.IntPtr;
using sk_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_compatpaint.h

	// sk_compatpaint_t* sk_compatpaint_clone(const sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_clone")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_compatpaint_t sk_compatpaint_clone (sk_compatpaint_t paint);

	// void sk_compatpaint_delete(sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_delete (sk_compatpaint_t paint);

	// int sk_compatpaint_get_filter_quality(const sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_filter_quality")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_compatpaint_get_filter_quality (sk_compatpaint_t paint);

	// sk_font_t* sk_compatpaint_get_font(sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_font")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_font_t sk_compatpaint_get_font (sk_compatpaint_t paint);

	// bool sk_compatpaint_get_lcd_render_text(const sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_lcd_render_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_compatpaint_get_lcd_render_text (sk_compatpaint_t paint);

	// sk_text_align_t sk_compatpaint_get_text_align(const sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_text_align")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKTextAlign sk_compatpaint_get_text_align (sk_compatpaint_t paint);

	// sk_text_encoding_t sk_compatpaint_get_text_encoding(const sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_text_encoding")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKTextEncoding sk_compatpaint_get_text_encoding (sk_compatpaint_t paint);

	// sk_font_t* sk_compatpaint_make_font(sk_compatpaint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_make_font")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_font_t sk_compatpaint_make_font (sk_compatpaint_t paint);

	// sk_compatpaint_t* sk_compatpaint_new_with_font(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_new_with_font")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_compatpaint_t sk_compatpaint_new_with_font (sk_font_t font);

	// void sk_compatpaint_reset(sk_compatpaint_t* paint, const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_reset (sk_compatpaint_t paint, sk_font_t font);

	// void sk_compatpaint_set_filter_quality(sk_compatpaint_t* paint, int quality)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_filter_quality")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_set_filter_quality (sk_compatpaint_t paint, Int32 quality);

	// void sk_compatpaint_set_is_antialias(sk_compatpaint_t* paint, bool antialias)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_is_antialias")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_set_is_antialias (sk_compatpaint_t paint, [MarshalAs (UnmanagedType.I1)] bool antialias);

	// void sk_compatpaint_set_lcd_render_text(sk_compatpaint_t* paint, bool lcdRenderText)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_lcd_render_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_set_lcd_render_text (sk_compatpaint_t paint, [MarshalAs (UnmanagedType.I1)] bool lcdRenderText);

	// void sk_compatpaint_set_text_align(sk_compatpaint_t* paint, sk_text_align_t align)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_text_align")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_set_text_align (sk_compatpaint_t paint, SKTextAlign align);

	// void sk_compatpaint_set_text_encoding(sk_compatpaint_t* paint, sk_text_encoding_t encoding)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_text_encoding")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_compatpaint_set_text_encoding (sk_compatpaint_t paint, SKTextEncoding encoding);

	#endregion

}
