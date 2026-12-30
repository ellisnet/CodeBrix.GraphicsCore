using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-color.h

	// extern unsigned int hb_ot_color_get_svg_document_count(hb_face_t* face)
	internal static UInt32 hb_ot_color_get_svg_document_count (hb_face_t face) =>
		Backend.hb_ot_color_get_svg_document_count (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_color_get_svg_document_glyph_range(hb_face_t* face, unsigned int svg_document_index, hb_codepoint_t* start_glyph_id, hb_codepoint_t* end_glyph_id)
	internal static bool hb_ot_color_get_svg_document_glyph_range (hb_face_t face, UInt32 svg_document_index, UInt32* start_glyph_id, UInt32* end_glyph_id) =>
		Backend.hb_ot_color_get_svg_document_glyph_range (NativeHandle.Live (face, "Face"), svg_document_index, start_glyph_id, end_glyph_id);

	// extern unsigned int hb_ot_color_glyph_get_layers(hb_face_t* face, hb_codepoint_t glyph, unsigned int start_offset, unsigned int* layer_count, hb_ot_color_layer_t* layers)
	internal static UInt32 hb_ot_color_glyph_get_layers (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* layer_count, OpenTypeColorLayer* layers) =>
		Backend.hb_ot_color_glyph_get_layers (NativeHandle.Live (face, "Face"), glyph, start_offset, layer_count, layers);

	// extern hb_bool_t hb_ot_color_glyph_get_svg_document_index(hb_face_t* face, hb_codepoint_t glyph, unsigned int* svg_document_index)
	internal static bool hb_ot_color_glyph_get_svg_document_index (hb_face_t face, UInt32 glyph, UInt32* svg_document_index) =>
		Backend.hb_ot_color_glyph_get_svg_document_index (NativeHandle.Live (face, "Face"), glyph, svg_document_index);

	// extern hb_bool_t hb_ot_color_glyph_has_paint(hb_face_t* face, hb_codepoint_t glyph)
	internal static bool hb_ot_color_glyph_has_paint (hb_face_t face, UInt32 glyph) =>
		Backend.hb_ot_color_glyph_has_paint (NativeHandle.Live (face, "Face"), glyph);

	// extern hb_blob_t* hb_ot_color_glyph_reference_png(hb_font_t* font, hb_codepoint_t glyph)
	internal static hb_blob_t hb_ot_color_glyph_reference_png (hb_font_t font, UInt32 glyph) =>
		Backend.hb_ot_color_glyph_reference_png (NativeHandle.Live (font, "Font"), glyph);

	// extern hb_blob_t* hb_ot_color_glyph_reference_svg(hb_face_t* face, hb_codepoint_t glyph)
	internal static hb_blob_t hb_ot_color_glyph_reference_svg (hb_face_t face, UInt32 glyph) =>
		Backend.hb_ot_color_glyph_reference_svg (NativeHandle.Live (face, "Face"), glyph);

	// extern hb_bool_t hb_ot_color_has_layers(hb_face_t* face)
	internal static bool hb_ot_color_has_layers (hb_face_t face) =>
		Backend.hb_ot_color_has_layers (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_color_has_paint(hb_face_t* face)
	internal static bool hb_ot_color_has_paint (hb_face_t face) =>
		Backend.hb_ot_color_has_paint (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_color_has_palettes(hb_face_t* face)
	internal static bool hb_ot_color_has_palettes (hb_face_t face) =>
		Backend.hb_ot_color_has_palettes (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_color_has_png(hb_face_t* face)
	internal static bool hb_ot_color_has_png (hb_face_t face) =>
		Backend.hb_ot_color_has_png (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_color_has_svg(hb_face_t* face)
	internal static bool hb_ot_color_has_svg (hb_face_t face) =>
		Backend.hb_ot_color_has_svg (NativeHandle.Live (face, "Face"));

	// extern hb_ot_name_id_t hb_ot_color_palette_color_get_name_id(hb_face_t* face, unsigned int color_index)
	internal static OpenTypeNameId hb_ot_color_palette_color_get_name_id (hb_face_t face, UInt32 color_index) =>
		Backend.hb_ot_color_palette_color_get_name_id (NativeHandle.Live (face, "Face"), color_index);

	// extern unsigned int hb_ot_color_palette_get_colors(hb_face_t* face, unsigned int palette_index, unsigned int start_offset, unsigned int* color_count, hb_color_t* colors)
	internal static UInt32 hb_ot_color_palette_get_colors (hb_face_t face, UInt32 palette_index, UInt32 start_offset, UInt32* color_count, HBColor* colors) =>
		Backend.hb_ot_color_palette_get_colors (NativeHandle.Live (face, "Face"), palette_index, start_offset, color_count, colors);

	// extern unsigned int hb_ot_color_palette_get_count(hb_face_t* face)
	internal static UInt32 hb_ot_color_palette_get_count (hb_face_t face) =>
		Backend.hb_ot_color_palette_get_count (NativeHandle.Live (face, "Face"));

	// extern hb_ot_color_palette_flags_t hb_ot_color_palette_get_flags(hb_face_t* face, unsigned int palette_index)
	internal static OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (hb_face_t face, UInt32 palette_index) =>
		Backend.hb_ot_color_palette_get_flags (NativeHandle.Live (face, "Face"), palette_index);

	// extern hb_ot_name_id_t hb_ot_color_palette_get_name_id(hb_face_t* face, unsigned int palette_index)
	internal static OpenTypeNameId hb_ot_color_palette_get_name_id (hb_face_t face, UInt32 palette_index) =>
		Backend.hb_ot_color_palette_get_name_id (NativeHandle.Live (face, "Face"), palette_index);

	#endregion

}
