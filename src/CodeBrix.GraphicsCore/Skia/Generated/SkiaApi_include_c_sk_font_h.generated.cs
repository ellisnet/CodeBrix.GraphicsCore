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
	internal static IntPtr sk_font_break_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, Single maxWidth, Single* measuredWidth, sk_paint_t paint) =>
		Backend.sk_font_break_text (NativeHandle.Live (font, "GfxFont"), text, byteLength, encoding, maxWidth, measuredWidth, paint);

	// void sk_font_delete(sk_font_t* font)
	internal static void sk_font_delete (sk_font_t font) =>
		Backend.sk_font_delete (font);

	// sk_font_edging_t sk_font_get_edging(const sk_font_t* font)
	internal static GfxFontEdging sk_font_get_edging (sk_font_t font) =>
		Backend.sk_font_get_edging (NativeHandle.Live (font, "GfxFont"));

	// sk_font_hinting_t sk_font_get_hinting(const sk_font_t* font)
	internal static GfxFontHinting sk_font_get_hinting (sk_font_t font) =>
		Backend.sk_font_get_hinting (NativeHandle.Live (font, "GfxFont"));

	// float sk_font_get_metrics(const sk_font_t* font, sk_fontmetrics_t* metrics)
	internal static Single sk_font_get_metrics (sk_font_t font, GfxFontMetrics* metrics) =>
		Backend.sk_font_get_metrics (NativeHandle.Live (font, "GfxFont"), metrics);

	// bool sk_font_get_path(const sk_font_t* font, uint16_t glyph, sk_path_t* path)
	internal static bool sk_font_get_path (sk_font_t font, UInt16 glyph, sk_path_t path) =>
		Backend.sk_font_get_path (NativeHandle.Live (font, "GfxFont"), glyph, NativeHandle.Live (path, "GfxPath"));

	// void sk_font_get_paths(const sk_font_t* font, uint16_t[-1] glyphs, int count, const sk_glyph_path_proc glyphPathProc, void* context)
	internal static void sk_font_get_paths (sk_font_t font, UInt16* glyphs, Int32 count, void* glyphPathProc, void* context) =>
		Backend.sk_font_get_paths (NativeHandle.Live (font, "GfxFont"), glyphs, count, glyphPathProc, context);

	// void sk_font_get_pos(const sk_font_t* font, const uint16_t[-1] glyphs, int count, sk_point_t[-1] pos, sk_point_t* origin)
	internal static void sk_font_get_pos (sk_font_t font, UInt16* glyphs, Int32 count, GfxPoint* pos, GfxPoint* origin) =>
		Backend.sk_font_get_pos (NativeHandle.Live (font, "GfxFont"), glyphs, count, pos, origin);

	// float sk_font_get_scale_x(const sk_font_t* font)
	internal static Single sk_font_get_scale_x (sk_font_t font) =>
		Backend.sk_font_get_scale_x (NativeHandle.Live (font, "GfxFont"));

	// float sk_font_get_size(const sk_font_t* font)
	internal static Single sk_font_get_size (sk_font_t font) =>
		Backend.sk_font_get_size (NativeHandle.Live (font, "GfxFont"));

	// float sk_font_get_skew_x(const sk_font_t* font)
	internal static Single sk_font_get_skew_x (sk_font_t font) =>
		Backend.sk_font_get_skew_x (NativeHandle.Live (font, "GfxFont"));

	// sk_typeface_t* sk_font_get_typeface(const sk_font_t* font)
	internal static sk_typeface_t sk_font_get_typeface (sk_font_t font) =>
		Backend.sk_font_get_typeface (NativeHandle.Live (font, "GfxFont"));

	// void sk_font_get_widths_bounds(const sk_font_t* font, const uint16_t[-1] glyphs, int count, float[-1] widths, sk_rect_t[-1] bounds, const sk_paint_t* paint)
	internal static void sk_font_get_widths_bounds (sk_font_t font, UInt16* glyphs, Int32 count, Single* widths, GfxRect* bounds, sk_paint_t paint) =>
		Backend.sk_font_get_widths_bounds (NativeHandle.Live (font, "GfxFont"), glyphs, count, widths, bounds, paint);

	// void sk_font_get_xpos(const sk_font_t* font, const uint16_t[-1] glyphs, int count, float[-1] xpos, float origin)
	internal static void sk_font_get_xpos (sk_font_t font, UInt16* glyphs, Int32 count, Single* xpos, Single origin) =>
		Backend.sk_font_get_xpos (NativeHandle.Live (font, "GfxFont"), glyphs, count, xpos, origin);

	// bool sk_font_is_baseline_snap(const sk_font_t* font)
	internal static bool sk_font_is_baseline_snap (sk_font_t font) =>
		Backend.sk_font_is_baseline_snap (NativeHandle.Live (font, "GfxFont"));

	// bool sk_font_is_embedded_bitmaps(const sk_font_t* font)
	internal static bool sk_font_is_embedded_bitmaps (sk_font_t font) =>
		Backend.sk_font_is_embedded_bitmaps (NativeHandle.Live (font, "GfxFont"));

	// bool sk_font_is_embolden(const sk_font_t* font)
	internal static bool sk_font_is_embolden (sk_font_t font) =>
		Backend.sk_font_is_embolden (NativeHandle.Live (font, "GfxFont"));

	// bool sk_font_is_force_auto_hinting(const sk_font_t* font)
	internal static bool sk_font_is_force_auto_hinting (sk_font_t font) =>
		Backend.sk_font_is_force_auto_hinting (NativeHandle.Live (font, "GfxFont"));

	// bool sk_font_is_linear_metrics(const sk_font_t* font)
	internal static bool sk_font_is_linear_metrics (sk_font_t font) =>
		Backend.sk_font_is_linear_metrics (NativeHandle.Live (font, "GfxFont"));

	// bool sk_font_is_subpixel(const sk_font_t* font)
	internal static bool sk_font_is_subpixel (sk_font_t font) =>
		Backend.sk_font_is_subpixel (NativeHandle.Live (font, "GfxFont"));

	// float sk_font_measure_text(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, sk_rect_t* bounds, const sk_paint_t* paint)
	internal static Single sk_font_measure_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint) =>
		Backend.sk_font_measure_text (NativeHandle.Live (font, "GfxFont"), text, byteLength, encoding, bounds, NativeHandle.Live (paint, "GfxPaint"));

	// void sk_font_measure_text_no_return(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, sk_rect_t* bounds, const sk_paint_t* paint, float* measuredWidth)
	internal static void sk_font_measure_text_no_return (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint, Single* measuredWidth) =>
		Backend.sk_font_measure_text_no_return (NativeHandle.Live (font, "GfxFont"), text, byteLength, encoding, bounds, paint, measuredWidth);

	// sk_font_t* sk_font_new_with_values(sk_typeface_t* typeface, float size, float scaleX, float skewX)
	internal static sk_font_t sk_font_new_with_values (sk_typeface_t typeface, Single size, Single scaleX, Single skewX) =>
		Backend.sk_font_new_with_values (typeface, size, scaleX, skewX);

	// void sk_font_set_baseline_snap(sk_font_t* font, bool value)
	internal static void sk_font_set_baseline_snap (sk_font_t font, bool value) =>
		Backend.sk_font_set_baseline_snap (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_edging(sk_font_t* font, sk_font_edging_t value)
	internal static void sk_font_set_edging (sk_font_t font, GfxFontEdging value) =>
		Backend.sk_font_set_edging (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_embedded_bitmaps(sk_font_t* font, bool value)
	internal static void sk_font_set_embedded_bitmaps (sk_font_t font, bool value) =>
		Backend.sk_font_set_embedded_bitmaps (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_embolden(sk_font_t* font, bool value)
	internal static void sk_font_set_embolden (sk_font_t font, bool value) =>
		Backend.sk_font_set_embolden (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_force_auto_hinting(sk_font_t* font, bool value)
	internal static void sk_font_set_force_auto_hinting (sk_font_t font, bool value) =>
		Backend.sk_font_set_force_auto_hinting (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_hinting(sk_font_t* font, sk_font_hinting_t value)
	internal static void sk_font_set_hinting (sk_font_t font, GfxFontHinting value) =>
		Backend.sk_font_set_hinting (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_linear_metrics(sk_font_t* font, bool value)
	internal static void sk_font_set_linear_metrics (sk_font_t font, bool value) =>
		Backend.sk_font_set_linear_metrics (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_scale_x(sk_font_t* font, float value)
	internal static void sk_font_set_scale_x (sk_font_t font, Single value) =>
		Backend.sk_font_set_scale_x (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_size(sk_font_t* font, float value)
	internal static void sk_font_set_size (sk_font_t font, Single value) =>
		Backend.sk_font_set_size (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_skew_x(sk_font_t* font, float value)
	internal static void sk_font_set_skew_x (sk_font_t font, Single value) =>
		Backend.sk_font_set_skew_x (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_subpixel(sk_font_t* font, bool value)
	internal static void sk_font_set_subpixel (sk_font_t font, bool value) =>
		Backend.sk_font_set_subpixel (NativeHandle.Live (font, "GfxFont"), value);

	// void sk_font_set_typeface(sk_font_t* font, sk_typeface_t* value)
	internal static void sk_font_set_typeface (sk_font_t font, sk_typeface_t value) =>
		Backend.sk_font_set_typeface (NativeHandle.Live (font, "GfxFont"), value);

	// int sk_font_text_to_glyphs(const sk_font_t* font, const void* text, size_t byteLength, sk_text_encoding_t encoding, uint16_t[-1] glyphs, int maxGlyphCount)
	internal static Int32 sk_font_text_to_glyphs (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, UInt16* glyphs, Int32 maxGlyphCount) =>
		Backend.sk_font_text_to_glyphs (NativeHandle.Live (font, "GfxFont"), text, byteLength, encoding, glyphs, maxGlyphCount);

	// uint16_t sk_font_unichar_to_glyph(const sk_font_t* font, int32_t uni)
	internal static UInt16 sk_font_unichar_to_glyph (sk_font_t font, Int32 uni) =>
		Backend.sk_font_unichar_to_glyph (NativeHandle.Live (font, "GfxFont"), uni);

	// void sk_font_unichars_to_glyphs(const sk_font_t* font, const int32_t[-1] uni, int count, uint16_t[-1] glyphs)
	internal static void sk_font_unichars_to_glyphs (sk_font_t font, Int32* uni, Int32 count, UInt16* glyphs) =>
		Backend.sk_font_unichars_to_glyphs (NativeHandle.Live (font, "GfxFont"), uni, count, glyphs);

	// void sk_text_utils_get_path(const void* text, size_t length, sk_text_encoding_t encoding, float x, float y, const sk_font_t* font, sk_path_t* path)
	internal static void sk_text_utils_get_path (void* text, IntPtr length, GfxTextEncoding encoding, Single x, Single y, sk_font_t font, sk_path_t path) =>
		Backend.sk_text_utils_get_path (text, length, encoding, x, y, NativeHandle.Live (font, "GfxFont"), NativeHandle.Live (path, "GfxPath"));

	// void sk_text_utils_get_pos_path(const void* text, size_t length, sk_text_encoding_t encoding, const sk_point_t[-1] pos, const sk_font_t* font, sk_path_t* path)
	internal static void sk_text_utils_get_pos_path (void* text, IntPtr length, GfxTextEncoding encoding, GfxPoint* pos, sk_font_t font, sk_path_t path) =>
		Backend.sk_text_utils_get_pos_path (text, length, encoding, pos, NativeHandle.Live (font, "GfxFont"), NativeHandle.Live (path, "GfxPath"));

	#endregion

}
