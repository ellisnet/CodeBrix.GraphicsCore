using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_font_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override IntPtr sk_font_break_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, Single maxWidth, Single* measuredWidth, sk_paint_t paint) =>
		Native.sk_font_break_text (font, text, byteLength, encoding, maxWidth, measuredWidth, paint);

	internal override void sk_font_delete (sk_font_t font) =>
		Native.sk_font_delete (font);

	internal override GfxFontEdging sk_font_get_edging (sk_font_t font) =>
		Native.sk_font_get_edging (font);

	internal override GfxFontHinting sk_font_get_hinting (sk_font_t font) =>
		Native.sk_font_get_hinting (font);

	internal override Single sk_font_get_metrics (sk_font_t font, GfxFontMetrics* metrics) =>
		Native.sk_font_get_metrics (font, metrics);

	internal override bool sk_font_get_path (sk_font_t font, UInt16 glyph, sk_path_t path) =>
		Native.sk_font_get_path (font, glyph, path);

	internal override void sk_font_get_paths (sk_font_t font, UInt16* glyphs, Int32 count, void* glyphPathProc, void* context) =>
		Native.sk_font_get_paths (font, glyphs, count, glyphPathProc, context);

	internal override void sk_font_get_pos (sk_font_t font, UInt16* glyphs, Int32 count, GfxPoint* pos, GfxPoint* origin) =>
		Native.sk_font_get_pos (font, glyphs, count, pos, origin);

	internal override Single sk_font_get_scale_x (sk_font_t font) =>
		Native.sk_font_get_scale_x (font);

	internal override Single sk_font_get_size (sk_font_t font) =>
		Native.sk_font_get_size (font);

	internal override Single sk_font_get_skew_x (sk_font_t font) =>
		Native.sk_font_get_skew_x (font);

	internal override sk_typeface_t sk_font_get_typeface (sk_font_t font) =>
		Native.sk_font_get_typeface (font);

	internal override void sk_font_get_widths_bounds (sk_font_t font, UInt16* glyphs, Int32 count, Single* widths, GfxRect* bounds, sk_paint_t paint) =>
		Native.sk_font_get_widths_bounds (font, glyphs, count, widths, bounds, paint);

	internal override void sk_font_get_xpos (sk_font_t font, UInt16* glyphs, Int32 count, Single* xpos, Single origin) =>
		Native.sk_font_get_xpos (font, glyphs, count, xpos, origin);

	internal override bool sk_font_is_baseline_snap (sk_font_t font) =>
		Native.sk_font_is_baseline_snap (font);

	internal override bool sk_font_is_embedded_bitmaps (sk_font_t font) =>
		Native.sk_font_is_embedded_bitmaps (font);

	internal override bool sk_font_is_embolden (sk_font_t font) =>
		Native.sk_font_is_embolden (font);

	internal override bool sk_font_is_force_auto_hinting (sk_font_t font) =>
		Native.sk_font_is_force_auto_hinting (font);

	internal override bool sk_font_is_linear_metrics (sk_font_t font) =>
		Native.sk_font_is_linear_metrics (font);

	internal override bool sk_font_is_subpixel (sk_font_t font) =>
		Native.sk_font_is_subpixel (font);

	internal override Single sk_font_measure_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint) =>
		Native.sk_font_measure_text (font, text, byteLength, encoding, bounds, paint);

	internal override void sk_font_measure_text_no_return (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint, Single* measuredWidth) =>
		Native.sk_font_measure_text_no_return (font, text, byteLength, encoding, bounds, paint, measuredWidth);

	internal override sk_font_t sk_font_new_with_values (sk_typeface_t typeface, Single size, Single scaleX, Single skewX) =>
		Native.sk_font_new_with_values (typeface, size, scaleX, skewX);

	internal override void sk_font_set_baseline_snap (sk_font_t font, bool value) =>
		Native.sk_font_set_baseline_snap (font, value);

	internal override void sk_font_set_edging (sk_font_t font, GfxFontEdging value) =>
		Native.sk_font_set_edging (font, value);

	internal override void sk_font_set_embedded_bitmaps (sk_font_t font, bool value) =>
		Native.sk_font_set_embedded_bitmaps (font, value);

	internal override void sk_font_set_embolden (sk_font_t font, bool value) =>
		Native.sk_font_set_embolden (font, value);

	internal override void sk_font_set_force_auto_hinting (sk_font_t font, bool value) =>
		Native.sk_font_set_force_auto_hinting (font, value);

	internal override void sk_font_set_hinting (sk_font_t font, GfxFontHinting value) =>
		Native.sk_font_set_hinting (font, value);

	internal override void sk_font_set_linear_metrics (sk_font_t font, bool value) =>
		Native.sk_font_set_linear_metrics (font, value);

	internal override void sk_font_set_scale_x (sk_font_t font, Single value) =>
		Native.sk_font_set_scale_x (font, value);

	internal override void sk_font_set_size (sk_font_t font, Single value) =>
		Native.sk_font_set_size (font, value);

	internal override void sk_font_set_skew_x (sk_font_t font, Single value) =>
		Native.sk_font_set_skew_x (font, value);

	internal override void sk_font_set_subpixel (sk_font_t font, bool value) =>
		Native.sk_font_set_subpixel (font, value);

	internal override void sk_font_set_typeface (sk_font_t font, sk_typeface_t value) =>
		Native.sk_font_set_typeface (font, value);

	internal override Int32 sk_font_text_to_glyphs (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, UInt16* glyphs, Int32 maxGlyphCount) =>
		Native.sk_font_text_to_glyphs (font, text, byteLength, encoding, glyphs, maxGlyphCount);

	internal override UInt16 sk_font_unichar_to_glyph (sk_font_t font, Int32 uni) =>
		Native.sk_font_unichar_to_glyph (font, uni);

	internal override void sk_font_unichars_to_glyphs (sk_font_t font, Int32* uni, Int32 count, UInt16* glyphs) =>
		Native.sk_font_unichars_to_glyphs (font, uni, count, glyphs);

	internal override void sk_text_utils_get_path (void* text, IntPtr length, GfxTextEncoding encoding, Single x, Single y, sk_font_t font, sk_path_t path) =>
		Native.sk_text_utils_get_path (text, length, encoding, x, y, font, path);

	internal override void sk_text_utils_get_pos_path (void* text, IntPtr length, GfxTextEncoding encoding, GfxPoint* pos, sk_font_t font, sk_path_t path) =>
		Native.sk_text_utils_get_pos_path (text, length, encoding, pos, font, path);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_break_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_font_break_text (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, GfxTextEncoding encoding, Single maxWidth, Single* measuredWidth, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_delete (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_edging")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxFontEdging sk_font_get_edging (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_hinting")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxFontHinting sk_font_get_hinting (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_metrics")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_font_get_metrics (sk_font_t font, GfxFontMetrics* metrics);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_get_path (sk_font_t font, UInt16 glyph, sk_path_t path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_paths")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_get_paths (sk_font_t font, UInt16* glyphs, Int32 count, void* glyphPathProc, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_pos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_get_pos (sk_font_t font, UInt16* glyphs, Int32 count, GfxPoint* pos, GfxPoint* origin);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_scale_x")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_font_get_scale_x (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_font_get_size (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_skew_x")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_font_get_skew_x (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_typeface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_font_get_typeface (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_widths_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_get_widths_bounds (sk_font_t font, UInt16* glyphs, Int32 count, Single* widths, GfxRect* bounds, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_get_xpos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_get_xpos (sk_font_t font, UInt16* glyphs, Int32 count, Single* xpos, Single origin);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_baseline_snap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_baseline_snap (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_embedded_bitmaps")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_embedded_bitmaps (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_embolden")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_embolden (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_force_auto_hinting")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_force_auto_hinting (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_linear_metrics")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_linear_metrics (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_is_subpixel")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_font_is_subpixel (sk_font_t font);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_measure_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_font_measure_text (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_measure_text_no_return")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_measure_text_no_return (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint, Single* measuredWidth);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_new_with_values")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_font_t sk_font_new_with_values (sk_typeface_t typeface, Single size, Single scaleX, Single skewX);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_baseline_snap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_baseline_snap (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_edging")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_edging (sk_font_t font, GfxFontEdging value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_embedded_bitmaps")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_embedded_bitmaps (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_embolden")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_embolden (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_force_auto_hinting")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_force_auto_hinting (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_hinting")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_hinting (sk_font_t font, GfxFontHinting value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_linear_metrics")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_linear_metrics (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_scale_x")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_scale_x (sk_font_t font, Single value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_size (sk_font_t font, Single value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_skew_x")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_skew_x (sk_font_t font, Single value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_subpixel")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_subpixel (sk_font_t font, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_set_typeface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_set_typeface (sk_font_t font, sk_typeface_t value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_text_to_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_font_text_to_glyphs (sk_font_t font, void* text, /* size_t */ IntPtr byteLength, GfxTextEncoding encoding, UInt16* glyphs, Int32 maxGlyphCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_unichar_to_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt16 sk_font_unichar_to_glyph (sk_font_t font, Int32 uni);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_font_unichars_to_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_font_unichars_to_glyphs (sk_font_t font, Int32* uni, Int32 count, UInt16* glyphs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_text_utils_get_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_text_utils_get_path (void* text, /* size_t */ IntPtr length, GfxTextEncoding encoding, Single x, Single y, sk_font_t font, sk_path_t path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_text_utils_get_pos_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_text_utils_get_pos_path (void* text, /* size_t */ IntPtr length, GfxTextEncoding encoding, GfxPoint* pos, sk_font_t font, sk_path_t path);
	}
}
