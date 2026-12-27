using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_compatpaint_t = System.IntPtr;
using sk_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_compatpaint_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_compatpaint_t sk_compatpaint_clone (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_clone (paint);

	internal override void sk_compatpaint_delete (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_delete (paint);

	internal override Int32 sk_compatpaint_get_filter_quality (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_get_filter_quality (paint);

	internal override sk_font_t sk_compatpaint_get_font (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_get_font (paint);

	internal override bool sk_compatpaint_get_lcd_render_text (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_get_lcd_render_text (paint);

	internal override GfxTextAlign sk_compatpaint_get_text_align (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_get_text_align (paint);

	internal override GfxTextEncoding sk_compatpaint_get_text_encoding (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_get_text_encoding (paint);

	internal override sk_font_t sk_compatpaint_make_font (sk_compatpaint_t paint) =>
		Native.sk_compatpaint_make_font (paint);

	internal override sk_compatpaint_t sk_compatpaint_new_with_font (sk_font_t font) =>
		Native.sk_compatpaint_new_with_font (font);

	internal override void sk_compatpaint_reset (sk_compatpaint_t paint, sk_font_t font) =>
		Native.sk_compatpaint_reset (paint, font);

	internal override void sk_compatpaint_set_filter_quality (sk_compatpaint_t paint, Int32 quality) =>
		Native.sk_compatpaint_set_filter_quality (paint, quality);

	internal override void sk_compatpaint_set_is_antialias (sk_compatpaint_t paint, bool antialias) =>
		Native.sk_compatpaint_set_is_antialias (paint, antialias);

	internal override void sk_compatpaint_set_lcd_render_text (sk_compatpaint_t paint, bool lcdRenderText) =>
		Native.sk_compatpaint_set_lcd_render_text (paint, lcdRenderText);

	internal override void sk_compatpaint_set_text_align (sk_compatpaint_t paint, GfxTextAlign align) =>
		Native.sk_compatpaint_set_text_align (paint, align);

	internal override void sk_compatpaint_set_text_encoding (sk_compatpaint_t paint, GfxTextEncoding encoding) =>
		Native.sk_compatpaint_set_text_encoding (paint, encoding);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_clone")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_compatpaint_t sk_compatpaint_clone (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_delete (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_filter_quality")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_compatpaint_get_filter_quality (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_font")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_font_t sk_compatpaint_get_font (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_lcd_render_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_compatpaint_get_lcd_render_text (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_text_align")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxTextAlign sk_compatpaint_get_text_align (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_get_text_encoding")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxTextEncoding sk_compatpaint_get_text_encoding (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_make_font")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_font_t sk_compatpaint_make_font (sk_compatpaint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_new_with_font")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_compatpaint_t sk_compatpaint_new_with_font (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_reset (sk_compatpaint_t paint, sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_filter_quality")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_set_filter_quality (sk_compatpaint_t paint, Int32 quality);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_is_antialias")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_set_is_antialias (sk_compatpaint_t paint, [MarshalAs (UnmanagedType.I1)] bool antialias);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_lcd_render_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_set_lcd_render_text (sk_compatpaint_t paint, [MarshalAs (UnmanagedType.I1)] bool lcdRenderText);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_text_align")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_set_text_align (sk_compatpaint_t paint, GfxTextAlign align);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_compatpaint_set_text_encoding")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_compatpaint_set_text_encoding (sk_compatpaint_t paint, GfxTextEncoding encoding);
	}
}
