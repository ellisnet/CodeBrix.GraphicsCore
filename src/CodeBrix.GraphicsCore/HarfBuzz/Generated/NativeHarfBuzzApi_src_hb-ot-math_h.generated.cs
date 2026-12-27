using System;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-math_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual Int32 hb_ot_math_get_constant (hb_font_t font, OpenTypeMathConstant constant) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_constant));

	internal virtual UInt32 hb_ot_math_get_glyph_assembly (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* parts_count, OpenTypeMathGlyphPart* parts, Int32* italics_correction) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_glyph_assembly));

	internal virtual Int32 hb_ot_math_get_glyph_italics_correction (hb_font_t font, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_glyph_italics_correction));

	internal virtual Int32 hb_ot_math_get_glyph_kerning (hb_font_t font, UInt32 glyph, OpenTypeMathKern kern, Int32 correction_height) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_glyph_kerning));

	internal virtual Int32 hb_ot_math_get_glyph_top_accent_attachment (hb_font_t font, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_glyph_top_accent_attachment));

	internal virtual UInt32 hb_ot_math_get_glyph_variants (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* variants_count, OpenTypeMathGlyphVariant* variants) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_glyph_variants));

	internal virtual Int32 hb_ot_math_get_min_connector_overlap (hb_font_t font, Direction direction) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_get_min_connector_overlap));

	internal virtual bool hb_ot_math_has_data (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_has_data));

	internal virtual bool hb_ot_math_is_glyph_extended_shape (hb_face_t face, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_math_is_glyph_extended_shape));
}
