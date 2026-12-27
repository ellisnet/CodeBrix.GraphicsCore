using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_math_get_constant (IntPtr font, OpenTypeMathConstant constant) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_math_get_glyph_assembly (IntPtr font, uint glyph, Direction direction, uint start_offset, uint* parts_count, OpenTypeMathGlyphPart* parts, int* italics_correction) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_math_get_glyph_italics_correction (IntPtr font, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_math_get_glyph_kerning (IntPtr font, uint glyph, OpenTypeMathKern kern, int correction_height) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_math_get_glyph_top_accent_attachment (IntPtr font, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_math_get_glyph_variants (IntPtr font, uint glyph, Direction direction, uint start_offset, uint* variants_count, OpenTypeMathGlyphVariant* variants) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_math_get_min_connector_overlap (IntPtr font, Direction direction) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_math_has_data (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_math_is_glyph_extended_shape (IntPtr face, uint glyph) =>
		throw NotOnAndroid.Operation ();
}
