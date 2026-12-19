using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_font.h

	// size_t sk_font_break_text(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, float maxWidth, float* measuredWidth, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_break_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_font_break_text (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, SKTextEncoding encoding, Single maxWidth, Single* measuredWidth, sk_paint_t paint);

	// void sk_font_delete(sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_delete (sk_font_t font);

	// sk_font_edging_t sk_font_get_edging(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_edging")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKFontEdging sk_font_get_edging (sk_font_t font);

	// sk_font_hinting_t sk_font_get_hinting(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_hinting")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKFontHinting sk_font_get_hinting (sk_font_t font);

	// float sk_font_get_metrics(const sk_font_t* font, sk_fontmetrics_t* metrics)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_metrics")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_font_get_metrics (sk_font_t font, SKFontMetrics* metrics);

	// bool sk_font_get_path(const sk_font_t* font, uint16_t glyph, sk_path_t* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_get_path (sk_font_t font, UInt16 glyph, sk_path_t path);

	// void sk_font_get_paths(const sk_font_t* font, uint16_t[-1] glyphs, int count, const sk_glyph_path_proc glyphPathProc, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_paths")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_get_paths (sk_font_t font, UInt16* glyphs, Int32 count, void* glyphPathProc, void* context);

	// void sk_font_get_pos(const sk_font_t* font, const uint16_t[-1] glyphs, int count, sk_point_t[-1] pos, sk_point_t* origin)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_pos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_get_pos (sk_font_t font, UInt16* glyphs, Int32 count, SKPoint* pos, SKPoint* origin);

	// float sk_font_get_scale_x(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_scale_x")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_font_get_scale_x (sk_font_t font);

	// float sk_font_get_size(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_font_get_size (sk_font_t font);

	// float sk_font_get_skew_x(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_skew_x")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_font_get_skew_x (sk_font_t font);

	// sk_typeface_t* sk_font_get_typeface(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_typeface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_font_get_typeface (sk_font_t font);

	// void sk_font_get_widths_bounds(const sk_font_t* font, const uint16_t[-1] glyphs, int count, float[-1] widths, sk_rect_t[-1] bounds, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_widths_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_get_widths_bounds (sk_font_t font, UInt16* glyphs, Int32 count, Single* widths, SKRect* bounds, sk_paint_t paint);

	// void sk_font_get_xpos(const sk_font_t* font, const uint16_t[-1] glyphs, int count, float[-1] xpos, float origin)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_xpos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_get_xpos (sk_font_t font, UInt16* glyphs, Int32 count, Single* xpos, Single origin);

	// bool sk_font_is_baseline_snap(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_baseline_snap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_baseline_snap (sk_font_t font);

	// bool sk_font_is_embedded_bitmaps(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_embedded_bitmaps")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_embedded_bitmaps (sk_font_t font);

	// bool sk_font_is_embolden(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_embolden")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_embolden (sk_font_t font);

	// bool sk_font_is_force_auto_hinting(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_force_auto_hinting")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_force_auto_hinting (sk_font_t font);

	// bool sk_font_is_linear_metrics(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_linear_metrics")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_linear_metrics (sk_font_t font);

	// bool sk_font_is_subpixel(const sk_font_t* font)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_subpixel")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_font_is_subpixel (sk_font_t font);

	// float sk_font_measure_text(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, sk_rect_t* bounds, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_measure_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_font_measure_text (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, SKTextEncoding encoding, SKRect* bounds, sk_paint_t paint);

	// void sk_font_measure_text_no_return(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, sk_rect_t* bounds, const sk_paint_t* paint, float* measuredWidth)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_measure_text_no_return")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_measure_text_no_return (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, SKTextEncoding encoding, SKRect* bounds, sk_paint_t paint, Single* measuredWidth);

	// sk_font_t* sk_font_new_with_values(sk_typeface_t* typeface, float size, float scaleX, float skewX)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_new_with_values")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_font_t sk_font_new_with_values (sk_typeface_t typeface, Single size, Single scaleX, Single skewX);

	// void sk_font_set_baseline_snap(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_baseline_snap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_baseline_snap (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_edging(sk_font_t* font, sk_font_edging_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_edging")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_edging (sk_font_t font, SKFontEdging value);

	// void sk_font_set_embedded_bitmaps(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_embedded_bitmaps")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_embedded_bitmaps (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_embolden(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_embolden")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_embolden (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_force_auto_hinting(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_force_auto_hinting")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_force_auto_hinting (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_hinting(sk_font_t* font, sk_font_hinting_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_hinting")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_hinting (sk_font_t font, SKFontHinting value);

	// void sk_font_set_linear_metrics(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_linear_metrics")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_linear_metrics (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_scale_x(sk_font_t* font, float value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_scale_x")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_scale_x (sk_font_t font, Single value);

	// void sk_font_set_size(sk_font_t* font, float value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_size (sk_font_t font, Single value);

	// void sk_font_set_skew_x(sk_font_t* font, float value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_skew_x")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_skew_x (sk_font_t font, Single value);

	// void sk_font_set_subpixel(sk_font_t* font, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_subpixel")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_subpixel (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

	// void sk_font_set_typeface(sk_font_t* font, sk_typeface_t* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_typeface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_set_typeface (sk_font_t font, sk_typeface_t value);

	// int sk_font_text_to_glyphs(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, uint16_t[-1] glyphs, int maxGlyphCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_text_to_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_font_text_to_glyphs (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, SKTextEncoding encoding, UInt16* glyphs, Int32 maxGlyphCount);

	// uint16_t sk_font_unichar_to_glyph(const sk_font_t* font, int32_t uni)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_unichar_to_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt16 sk_font_unichar_to_glyph (sk_font_t font, Int32 uni);

	// void sk_font_unichars_to_glyphs(const sk_font_t* font, const int32_t[-1] uni, int count, uint16_t[-1] glyphs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_unichars_to_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_font_unichars_to_glyphs (sk_font_t font, Int32* uni, Int32 count, UInt16* glyphs);

	// void sk_text_utils_get_path(const void* text, size_t length, sk_text_encoding_t encoding, float x, float y, const sk_font_t* font, sk_path_t* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_text_utils_get_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_text_utils_get_path (void* text, /* size_t */ IntPtr length, SKTextEncoding encoding, Single x, Single y, sk_font_t font, sk_path_t path);

	// void sk_text_utils_get_pos_path(const void* text, size_t length, sk_text_encoding_t encoding, const sk_point_t[-1] pos, const sk_font_t* font, sk_path_t* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_text_utils_get_pos_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_text_utils_get_pos_path (void* text, /* size_t */ IntPtr length, SKTextEncoding encoding, SKPoint* pos, sk_font_t font, sk_path_t path);

	#endregion

}
