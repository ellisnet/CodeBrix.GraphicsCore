using System;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_font_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual IntPtr sk_font_break_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, Single maxWidth, Single* measuredWidth, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_font_break_text));

	internal virtual void sk_font_delete (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_delete));

	internal virtual GfxFontEdging sk_font_get_edging (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_edging));

	internal virtual GfxFontHinting sk_font_get_hinting (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_hinting));

	internal virtual Single sk_font_get_metrics (sk_font_t font, GfxFontMetrics* metrics) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_metrics));

	internal virtual bool sk_font_get_path (sk_font_t font, UInt16 glyph, sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_path));

	internal virtual void sk_font_get_paths (sk_font_t font, UInt16* glyphs, Int32 count, void* glyphPathProc, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_paths));

	internal virtual void sk_font_get_pos (sk_font_t font, UInt16* glyphs, Int32 count, GfxPoint* pos, GfxPoint* origin) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_pos));

	internal virtual Single sk_font_get_scale_x (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_scale_x));

	internal virtual Single sk_font_get_size (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_size));

	internal virtual Single sk_font_get_skew_x (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_skew_x));

	internal virtual sk_typeface_t sk_font_get_typeface (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_typeface));

	internal virtual void sk_font_get_widths_bounds (sk_font_t font, UInt16* glyphs, Int32 count, Single* widths, GfxRect* bounds, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_widths_bounds));

	internal virtual void sk_font_get_xpos (sk_font_t font, UInt16* glyphs, Int32 count, Single* xpos, Single origin) =>
		throw NativeBackend.NotSupported (nameof (sk_font_get_xpos));

	internal virtual bool sk_font_is_baseline_snap (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_baseline_snap));

	internal virtual bool sk_font_is_embedded_bitmaps (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_embedded_bitmaps));

	internal virtual bool sk_font_is_embolden (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_embolden));

	internal virtual bool sk_font_is_force_auto_hinting (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_force_auto_hinting));

	internal virtual bool sk_font_is_linear_metrics (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_linear_metrics));

	internal virtual bool sk_font_is_subpixel (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_font_is_subpixel));

	internal virtual Single sk_font_measure_text (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_font_measure_text));

	internal virtual void sk_font_measure_text_no_return (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, sk_paint_t paint, Single* measuredWidth) =>
		throw NativeBackend.NotSupported (nameof (sk_font_measure_text_no_return));

	internal virtual sk_font_t sk_font_new_with_values (sk_typeface_t typeface, Single size, Single scaleX, Single skewX) =>
		throw NativeBackend.NotSupported (nameof (sk_font_new_with_values));

	internal virtual void sk_font_set_baseline_snap (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_baseline_snap));

	internal virtual void sk_font_set_edging (sk_font_t font, GfxFontEdging value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_edging));

	internal virtual void sk_font_set_embedded_bitmaps (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_embedded_bitmaps));

	internal virtual void sk_font_set_embolden (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_embolden));

	internal virtual void sk_font_set_force_auto_hinting (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_force_auto_hinting));

	internal virtual void sk_font_set_hinting (sk_font_t font, GfxFontHinting value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_hinting));

	internal virtual void sk_font_set_linear_metrics (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_linear_metrics));

	internal virtual void sk_font_set_scale_x (sk_font_t font, Single value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_scale_x));

	internal virtual void sk_font_set_size (sk_font_t font, Single value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_size));

	internal virtual void sk_font_set_skew_x (sk_font_t font, Single value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_skew_x));

	internal virtual void sk_font_set_subpixel (sk_font_t font, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_subpixel));

	internal virtual void sk_font_set_typeface (sk_font_t font, sk_typeface_t value) =>
		throw NativeBackend.NotSupported (nameof (sk_font_set_typeface));

	internal virtual Int32 sk_font_text_to_glyphs (sk_font_t font, void* text, IntPtr byteLength, GfxTextEncoding encoding, UInt16* glyphs, Int32 maxGlyphCount) =>
		throw NativeBackend.NotSupported (nameof (sk_font_text_to_glyphs));

	internal virtual UInt16 sk_font_unichar_to_glyph (sk_font_t font, Int32 uni) =>
		throw NativeBackend.NotSupported (nameof (sk_font_unichar_to_glyph));

	internal virtual void sk_font_unichars_to_glyphs (sk_font_t font, Int32* uni, Int32 count, UInt16* glyphs) =>
		throw NativeBackend.NotSupported (nameof (sk_font_unichars_to_glyphs));

	internal virtual void sk_text_utils_get_path (void* text, IntPtr length, GfxTextEncoding encoding, Single x, Single y, sk_font_t font, sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_text_utils_get_path));

	internal virtual void sk_text_utils_get_pos_path (void* text, IntPtr length, GfxTextEncoding encoding, GfxPoint* pos, sk_font_t font, sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_text_utils_get_pos_path));
}
