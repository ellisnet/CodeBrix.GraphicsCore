using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override bool hb_ot_color_has_layers (IntPtr face) =>
		Face (face).HasColorLayers;

	internal override bool hb_ot_color_has_palettes (IntPtr face) =>
		Face (face).HasPalettes;

	internal override bool hb_ot_color_has_png (IntPtr face) =>
		Face (face).HasColorPng;

	internal override bool hb_ot_color_has_svg (IntPtr face) =>
		Face (face).HasColorSvg;

	internal override OpenTypeNameId hb_ot_color_palette_color_get_name_id (IntPtr face, uint color_index) =>
		(OpenTypeNameId)Face (face).GetPaletteColorNameId (checked ((int)color_index));

	internal override uint hb_ot_color_palette_get_colors (IntPtr face, uint palette_index, uint start_offset, uint* color_count, HBColor* colors) =>
		CopyPart<HB.HBColor> (Face (face).GetPaletteColors (checked ((int)palette_index)), start_offset, color_count, colors);

	internal override uint hb_ot_color_palette_get_count (IntPtr face) =>
		(uint)Face (face).PaletteCount;

	internal override OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (IntPtr face, uint palette_index) =>
		(OpenTypeColorPaletteFlags)Face (face).GetPaletteFlags (checked ((int)palette_index));

	internal override OpenTypeNameId hb_ot_color_palette_get_name_id (IntPtr face, uint palette_index) =>
		(OpenTypeNameId)Face (face).GetPaletteNameId (checked ((int)palette_index));

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_color_get_svg_document_count (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_color_get_svg_document_glyph_range (IntPtr face, uint svg_document_index, uint* start_glyph_id, uint* end_glyph_id) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_color_glyph_get_layers (IntPtr face, uint glyph, uint start_offset, uint* layer_count, OpenTypeColorLayer* layers) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_color_glyph_get_svg_document_index (IntPtr face, uint glyph, uint* svg_document_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_color_glyph_has_paint (IntPtr face, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_ot_color_glyph_reference_png (IntPtr font, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_ot_color_glyph_reference_svg (IntPtr face, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_color_has_paint (IntPtr face) =>
		throw NotOnAndroid.Operation ();
}
