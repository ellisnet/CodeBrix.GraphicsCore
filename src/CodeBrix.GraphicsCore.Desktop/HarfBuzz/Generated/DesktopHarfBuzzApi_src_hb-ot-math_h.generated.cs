using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-math_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override Int32 hb_ot_math_get_constant (hb_font_t font, OpenTypeMathConstant constant) =>
		Native.hb_ot_math_get_constant (font, constant);

	internal override UInt32 hb_ot_math_get_glyph_assembly (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* parts_count, OpenTypeMathGlyphPart* parts, Int32* italics_correction) =>
		Native.hb_ot_math_get_glyph_assembly (font, glyph, direction, start_offset, parts_count, parts, italics_correction);

	internal override Int32 hb_ot_math_get_glyph_italics_correction (hb_font_t font, UInt32 glyph) =>
		Native.hb_ot_math_get_glyph_italics_correction (font, glyph);

	internal override Int32 hb_ot_math_get_glyph_kerning (hb_font_t font, UInt32 glyph, OpenTypeMathKern kern, Int32 correction_height) =>
		Native.hb_ot_math_get_glyph_kerning (font, glyph, kern, correction_height);

	internal override Int32 hb_ot_math_get_glyph_top_accent_attachment (hb_font_t font, UInt32 glyph) =>
		Native.hb_ot_math_get_glyph_top_accent_attachment (font, glyph);

	internal override UInt32 hb_ot_math_get_glyph_variants (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* variants_count, OpenTypeMathGlyphVariant* variants) =>
		Native.hb_ot_math_get_glyph_variants (font, glyph, direction, start_offset, variants_count, variants);

	internal override Int32 hb_ot_math_get_min_connector_overlap (hb_font_t font, Direction direction) =>
		Native.hb_ot_math_get_min_connector_overlap (font, direction);

	internal override bool hb_ot_math_has_data (hb_face_t face) =>
		Native.hb_ot_math_has_data (face);

	internal override bool hb_ot_math_is_glyph_extended_shape (hb_face_t face, UInt32 glyph) =>
		Native.hb_ot_math_is_glyph_extended_shape (face, glyph);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_constant")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_math_get_constant (hb_font_t font, OpenTypeMathConstant constant);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_glyph_assembly")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_math_get_glyph_assembly (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* parts_count, OpenTypeMathGlyphPart* parts, Int32* italics_correction);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_glyph_italics_correction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_math_get_glyph_italics_correction (hb_font_t font, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_glyph_kerning")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_math_get_glyph_kerning (hb_font_t font, UInt32 glyph, OpenTypeMathKern kern, Int32 correction_height);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_glyph_top_accent_attachment")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_math_get_glyph_top_accent_attachment (hb_font_t font, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_glyph_variants")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_math_get_glyph_variants (hb_font_t font, UInt32 glyph, Direction direction, UInt32 start_offset, UInt32* variants_count, OpenTypeMathGlyphVariant* variants);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_get_min_connector_overlap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_math_get_min_connector_overlap (hb_font_t font, Direction direction);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_has_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_math_has_data (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_math_is_glyph_extended_shape")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_math_is_glyph_extended_shape (hb_face_t face, UInt32 glyph);
	}
}
