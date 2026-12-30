using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-math.h

	// extern hb_position_t hb_ot_math_get_constant(hb_font_t* font, hb_ot_math_constant_t constant)
	internal static Int32 hb_ot_math_get_constant (hb_font_t font, OpenTypeMathConstant constant) =>
		Backend.hb_ot_math_get_constant (NativeHandle.Live (font, "Font"), constant);

	// extern unsigned int hb_ot_math_get_glyph_assembly(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, unsigned int start_offset, unsigned int* parts_count, hb_ot_math_glyph_part_t* parts, hb_position_t* italics_correction)
	internal static UInt32 hb_ot_math_get_glyph_assembly (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* parts_count, OpenTypeMathGlyphPart* parts, Int32* italics_correction) =>
		Backend.hb_ot_math_get_glyph_assembly (NativeHandle.Live (font, "Font"), glyph, direction, start_offset, parts_count, parts, italics_correction);

	// extern hb_position_t hb_ot_math_get_glyph_italics_correction(hb_font_t* font, hb_codepoint_t glyph)
	internal static Int32 hb_ot_math_get_glyph_italics_correction (hb_font_t font, UInt32 glyph) =>
		Backend.hb_ot_math_get_glyph_italics_correction (NativeHandle.Live (font, "Font"), glyph);

	// extern hb_position_t hb_ot_math_get_glyph_kerning(hb_font_t* font, hb_codepoint_t glyph, hb_ot_math_kern_t kern, hb_position_t correction_height)
	internal static Int32 hb_ot_math_get_glyph_kerning (hb_font_t font, UInt32 glyph, OpenTypeMathKern kern, Int32 correction_height) =>
		Backend.hb_ot_math_get_glyph_kerning (NativeHandle.Live (font, "Font"), glyph, kern, correction_height);

	// extern hb_position_t hb_ot_math_get_glyph_top_accent_attachment(hb_font_t* font, hb_codepoint_t glyph)
	internal static Int32 hb_ot_math_get_glyph_top_accent_attachment (hb_font_t font, UInt32 glyph) =>
		Backend.hb_ot_math_get_glyph_top_accent_attachment (NativeHandle.Live (font, "Font"), glyph);

	// extern unsigned int hb_ot_math_get_glyph_variants(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, unsigned int start_offset, unsigned int* variants_count, hb_ot_math_glyph_variant_t* variants)
	internal static UInt32 hb_ot_math_get_glyph_variants (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* variants_count, OpenTypeMathGlyphVariant* variants) =>
		Backend.hb_ot_math_get_glyph_variants (NativeHandle.Live (font, "Font"), glyph, direction, start_offset, variants_count, variants);

	// extern hb_position_t hb_ot_math_get_min_connector_overlap(hb_font_t* font, hb_direction_t direction)
	internal static Int32 hb_ot_math_get_min_connector_overlap (hb_font_t font, Direction direction) =>
		Backend.hb_ot_math_get_min_connector_overlap (NativeHandle.Live (font, "Font"), direction);

	// extern hb_bool_t hb_ot_math_has_data(hb_face_t* face)
	internal static bool hb_ot_math_has_data (hb_face_t face) =>
		Backend.hb_ot_math_has_data (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_math_is_glyph_extended_shape(hb_face_t* face, hb_codepoint_t glyph)
	internal static bool hb_ot_math_is_glyph_extended_shape (hb_face_t face, UInt32 glyph) =>
		Backend.hb_ot_math_is_glyph_extended_shape (NativeHandle.Live (face, "Face"), glyph);

	#endregion

}
