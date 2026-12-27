using System;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-color_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UInt32 hb_ot_color_get_svg_document_count (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_get_svg_document_count));

	internal virtual bool hb_ot_color_get_svg_document_glyph_range (hb_face_t face, UInt32 svg_document_index, UInt32* start_glyph_id, UInt32* end_glyph_id) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_get_svg_document_glyph_range));

	internal virtual UInt32 hb_ot_color_glyph_get_layers (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* layer_count, OpenTypeColorLayer* layers) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_glyph_get_layers));

	internal virtual bool hb_ot_color_glyph_get_svg_document_index (hb_face_t face, UInt32 glyph, UInt32* svg_document_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_glyph_get_svg_document_index));

	internal virtual bool hb_ot_color_glyph_has_paint (hb_face_t face, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_glyph_has_paint));

	internal virtual hb_blob_t hb_ot_color_glyph_reference_png (hb_font_t font, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_glyph_reference_png));

	internal virtual hb_blob_t hb_ot_color_glyph_reference_svg (hb_face_t face, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_glyph_reference_svg));

	internal virtual bool hb_ot_color_has_layers (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_has_layers));

	internal virtual bool hb_ot_color_has_paint (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_has_paint));

	internal virtual bool hb_ot_color_has_palettes (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_has_palettes));

	internal virtual bool hb_ot_color_has_png (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_has_png));

	internal virtual bool hb_ot_color_has_svg (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_has_svg));

	internal virtual OpenTypeNameId hb_ot_color_palette_color_get_name_id (hb_face_t face, UInt32 color_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_palette_color_get_name_id));

	internal virtual UInt32 hb_ot_color_palette_get_colors (hb_face_t face, UInt32 palette_index, UInt32 start_offset, UInt32* color_count, HBColor* colors) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_palette_get_colors));

	internal virtual UInt32 hb_ot_color_palette_get_count (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_palette_get_count));

	internal virtual OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (hb_face_t face, UInt32 palette_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_palette_get_flags));

	internal virtual OpenTypeNameId hb_ot_color_palette_get_name_id (hb_face_t face, UInt32 palette_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_color_palette_get_name_id));
}
