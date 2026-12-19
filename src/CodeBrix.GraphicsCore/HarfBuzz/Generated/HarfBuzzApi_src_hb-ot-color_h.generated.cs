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
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_get_svg_document_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_color_get_svg_document_count (hb_face_t face);

	// extern hb_bool_t hb_ot_color_get_svg_document_glyph_range(hb_face_t* face, unsigned int svg_document_index, hb_codepoint_t* start_glyph_id, hb_codepoint_t* end_glyph_id)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_get_svg_document_glyph_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_get_svg_document_glyph_range (hb_face_t face, UInt32 svg_document_index, UInt32* start_glyph_id, UInt32* end_glyph_id);

	// extern unsigned int hb_ot_color_glyph_get_layers(hb_face_t* face, hb_codepoint_t glyph, unsigned int start_offset, unsigned int* layer_count, hb_ot_color_layer_t* layers)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_get_layers")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_color_glyph_get_layers (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* layer_count, OpenTypeColorLayer* layers);

	// extern hb_bool_t hb_ot_color_glyph_get_svg_document_index(hb_face_t* face, hb_codepoint_t glyph, unsigned int* svg_document_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_get_svg_document_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_glyph_get_svg_document_index (hb_face_t face, UInt32 glyph, UInt32* svg_document_index);

	// extern hb_bool_t hb_ot_color_glyph_has_paint(hb_face_t* face, hb_codepoint_t glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_has_paint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_glyph_has_paint (hb_face_t face, UInt32 glyph);

	// extern hb_blob_t* hb_ot_color_glyph_reference_png(hb_font_t* font, hb_codepoint_t glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_reference_png")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_ot_color_glyph_reference_png (hb_font_t font, UInt32 glyph);

	// extern hb_blob_t* hb_ot_color_glyph_reference_svg(hb_face_t* face, hb_codepoint_t glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_reference_svg")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_ot_color_glyph_reference_svg (hb_face_t face, UInt32 glyph);

	// extern hb_bool_t hb_ot_color_has_layers(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_layers")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_has_layers (hb_face_t face);

	// extern hb_bool_t hb_ot_color_has_paint(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_paint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_has_paint (hb_face_t face);

	// extern hb_bool_t hb_ot_color_has_palettes(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_palettes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_has_palettes (hb_face_t face);

	// extern hb_bool_t hb_ot_color_has_png(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_png")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_has_png (hb_face_t face);

	// extern hb_bool_t hb_ot_color_has_svg(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_svg")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_color_has_svg (hb_face_t face);

	// extern hb_ot_name_id_t hb_ot_color_palette_color_get_name_id(hb_face_t* face, unsigned int color_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_color_get_name_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial OpenTypeNameId hb_ot_color_palette_color_get_name_id (hb_face_t face, UInt32 color_index);

	// extern unsigned int hb_ot_color_palette_get_colors(hb_face_t* face, unsigned int palette_index, unsigned int start_offset, unsigned int* color_count, hb_color_t* colors)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_colors")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_color_palette_get_colors (hb_face_t face, UInt32 palette_index, UInt32 start_offset, UInt32* color_count, HBColor* colors);

	// extern unsigned int hb_ot_color_palette_get_count(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_color_palette_get_count (hb_face_t face);

	// extern hb_ot_color_palette_flags_t hb_ot_color_palette_get_flags(hb_face_t* face, unsigned int palette_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (hb_face_t face, UInt32 palette_index);

	// extern hb_ot_name_id_t hb_ot_color_palette_get_name_id(hb_face_t* face, unsigned int palette_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_name_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial OpenTypeNameId hb_ot_color_palette_get_name_id (hb_face_t face, UInt32 palette_index);

	#endregion

}
