using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-color_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override UInt32 hb_ot_color_get_svg_document_count (hb_face_t face) =>
		Native.hb_ot_color_get_svg_document_count (face);

	internal override bool hb_ot_color_get_svg_document_glyph_range (hb_face_t face, UInt32 svg_document_index, UInt32* start_glyph_id, UInt32* end_glyph_id) =>
		Native.hb_ot_color_get_svg_document_glyph_range (face, svg_document_index, start_glyph_id, end_glyph_id);

	internal override UInt32 hb_ot_color_glyph_get_layers (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* layer_count, OpenTypeColorLayer* layers) =>
		Native.hb_ot_color_glyph_get_layers (face, glyph, start_offset, layer_count, layers);

	internal override bool hb_ot_color_glyph_get_svg_document_index (hb_face_t face, UInt32 glyph, UInt32* svg_document_index) =>
		Native.hb_ot_color_glyph_get_svg_document_index (face, glyph, svg_document_index);

	internal override bool hb_ot_color_glyph_has_paint (hb_face_t face, UInt32 glyph) =>
		Native.hb_ot_color_glyph_has_paint (face, glyph);

	internal override hb_blob_t hb_ot_color_glyph_reference_png (hb_font_t font, UInt32 glyph) =>
		Native.hb_ot_color_glyph_reference_png (font, glyph);

	internal override hb_blob_t hb_ot_color_glyph_reference_svg (hb_face_t face, UInt32 glyph) =>
		Native.hb_ot_color_glyph_reference_svg (face, glyph);

	internal override bool hb_ot_color_has_layers (hb_face_t face) =>
		Native.hb_ot_color_has_layers (face);

	internal override bool hb_ot_color_has_paint (hb_face_t face) =>
		Native.hb_ot_color_has_paint (face);

	internal override bool hb_ot_color_has_palettes (hb_face_t face) =>
		Native.hb_ot_color_has_palettes (face);

	internal override bool hb_ot_color_has_png (hb_face_t face) =>
		Native.hb_ot_color_has_png (face);

	internal override bool hb_ot_color_has_svg (hb_face_t face) =>
		Native.hb_ot_color_has_svg (face);

	internal override OpenTypeNameId hb_ot_color_palette_color_get_name_id (hb_face_t face, UInt32 color_index) =>
		Native.hb_ot_color_palette_color_get_name_id (face, color_index);

	internal override UInt32 hb_ot_color_palette_get_colors (hb_face_t face, UInt32 palette_index, UInt32 start_offset, UInt32* color_count, HBColor* colors) =>
		Native.hb_ot_color_palette_get_colors (face, palette_index, start_offset, color_count, colors);

	internal override UInt32 hb_ot_color_palette_get_count (hb_face_t face) =>
		Native.hb_ot_color_palette_get_count (face);

	internal override OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (hb_face_t face, UInt32 palette_index) =>
		Native.hb_ot_color_palette_get_flags (face, palette_index);

	internal override OpenTypeNameId hb_ot_color_palette_get_name_id (hb_face_t face, UInt32 palette_index) =>
		Native.hb_ot_color_palette_get_name_id (face, palette_index);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_get_svg_document_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_color_get_svg_document_count (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_get_svg_document_glyph_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_get_svg_document_glyph_range (hb_face_t face, UInt32 svg_document_index, UInt32* start_glyph_id, UInt32* end_glyph_id);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_get_layers")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_color_glyph_get_layers (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* layer_count, OpenTypeColorLayer* layers);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_get_svg_document_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_glyph_get_svg_document_index (hb_face_t face, UInt32 glyph, UInt32* svg_document_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_has_paint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_glyph_has_paint (hb_face_t face, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_reference_png")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_ot_color_glyph_reference_png (hb_font_t font, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_glyph_reference_svg")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_ot_color_glyph_reference_svg (hb_face_t face, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_layers")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_has_layers (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_paint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_has_paint (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_palettes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_has_palettes (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_png")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_has_png (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_has_svg")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_color_has_svg (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_color_get_name_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeNameId hb_ot_color_palette_color_get_name_id (hb_face_t face, UInt32 color_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_colors")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_color_palette_get_colors (hb_face_t face, UInt32 palette_index, UInt32 start_offset, UInt32* color_count, HBColor* colors);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_color_palette_get_count (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeColorPaletteFlags hb_ot_color_palette_get_flags (hb_face_t face, UInt32 palette_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_color_palette_get_name_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeNameId hb_ot_color_palette_get_name_id (hb_face_t face, UInt32 palette_index);
	}
}
