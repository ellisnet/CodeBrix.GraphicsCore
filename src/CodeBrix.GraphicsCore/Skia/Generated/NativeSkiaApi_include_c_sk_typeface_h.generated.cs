using System;
using sk_data_t = System.IntPtr;
using sk_fontmgr_t = System.IntPtr;
using sk_fontstyle_t = System.IntPtr;
using sk_fontstyleset_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_typeface_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual Int32 sk_fontmgr_count_families (sk_fontmgr_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_count_families));

	internal virtual sk_fontmgr_t sk_fontmgr_create_default () =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_create_default));

	internal virtual sk_typeface_t sk_fontmgr_create_from_data (sk_fontmgr_t param0, sk_data_t data, Int32 index) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_create_from_data));

	internal virtual sk_typeface_t sk_fontmgr_create_from_file (sk_fontmgr_t param0, void* path, Int32 index) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_create_from_file));

	internal virtual sk_typeface_t sk_fontmgr_create_from_stream (sk_fontmgr_t param0, sk_stream_asset_t stream, Int32 index) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_create_from_stream));

	internal virtual sk_fontstyleset_t sk_fontmgr_create_styleset (sk_fontmgr_t param0, Int32 index) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_create_styleset));

	internal virtual void sk_fontmgr_get_family_name (sk_fontmgr_t param0, Int32 index, sk_string_t familyName) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_get_family_name));

	internal virtual sk_typeface_t sk_fontmgr_legacy_create_typeface (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_legacy_create_typeface));

	internal virtual sk_fontstyleset_t sk_fontmgr_match_family (sk_fontmgr_t param0, IntPtr familyName) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_match_family));

	internal virtual sk_typeface_t sk_fontmgr_match_family_style (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_match_family_style));

	internal virtual sk_typeface_t sk_fontmgr_match_family_style_character (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style, String[] bcp47, Int32 bcp47Count, Int32 character) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_match_family_style_character));

	internal virtual void sk_fontmgr_unref (sk_fontmgr_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_fontmgr_unref));

	internal virtual void sk_fontstyle_delete (sk_fontstyle_t fs) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyle_delete));

	internal virtual GfxFontStyleSlant sk_fontstyle_get_slant (sk_fontstyle_t fs) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyle_get_slant));

	internal virtual Int32 sk_fontstyle_get_weight (sk_fontstyle_t fs) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyle_get_weight));

	internal virtual Int32 sk_fontstyle_get_width (sk_fontstyle_t fs) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyle_get_width));

	internal virtual sk_fontstyle_t sk_fontstyle_new (Int32 weight, Int32 width, GfxFontStyleSlant slant) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyle_new));

	internal virtual sk_fontstyleset_t sk_fontstyleset_create_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_create_empty));

	internal virtual sk_typeface_t sk_fontstyleset_create_typeface (sk_fontstyleset_t fss, Int32 index) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_create_typeface));

	internal virtual Int32 sk_fontstyleset_get_count (sk_fontstyleset_t fss) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_get_count));

	internal virtual void sk_fontstyleset_get_style (sk_fontstyleset_t fss, Int32 index, sk_fontstyle_t fs, sk_string_t style) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_get_style));

	internal virtual sk_typeface_t sk_fontstyleset_match_style (sk_fontstyleset_t fss, sk_fontstyle_t style) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_match_style));

	internal virtual void sk_fontstyleset_unref (sk_fontstyleset_t fss) =>
		throw NativeBackend.NotSupported (nameof (sk_fontstyleset_unref));

	internal virtual sk_typeface_t sk_typeface_clone_with_arguments (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount, Int32 collectionIndex, Int32 paletteIndex, GfxFontPaletteOverride* paletteOverrides, Int32 paletteOverrideCount) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_clone_with_arguments));

	internal virtual sk_data_t sk_typeface_copy_table_data (sk_typeface_t typeface, UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_copy_table_data));

	internal virtual Int32 sk_typeface_count_glyphs (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_count_glyphs));

	internal virtual Int32 sk_typeface_count_tables (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_count_tables));

	internal virtual sk_typeface_t sk_typeface_create_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_create_empty));

	internal virtual sk_string_t sk_typeface_get_family_name (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_family_name));

	internal virtual GfxFontStyleSlant sk_typeface_get_font_slant (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_font_slant));

	internal virtual Int32 sk_typeface_get_font_weight (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_font_weight));

	internal virtual Int32 sk_typeface_get_font_width (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_font_width));

	internal virtual sk_fontstyle_t sk_typeface_get_fontstyle (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_fontstyle));

	internal virtual bool sk_typeface_get_kerning_pair_adjustments (sk_typeface_t typeface, UInt16* glyphs, Int32 count, Int32* adjustments) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_kerning_pair_adjustments));

	internal virtual sk_string_t sk_typeface_get_post_script_name (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_post_script_name));

	internal virtual IntPtr sk_typeface_get_table_data (sk_typeface_t typeface, UInt32 tag, IntPtr offset, IntPtr length, void* data) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_table_data));

	internal virtual IntPtr sk_typeface_get_table_size (sk_typeface_t typeface, UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_table_size));

	internal virtual Int32 sk_typeface_get_table_tags (sk_typeface_t typeface, UInt32* tags) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_table_tags));

	internal virtual Int32 sk_typeface_get_units_per_em (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_units_per_em));

	internal virtual Int32 sk_typeface_get_variation_design_parameters (sk_typeface_t typeface, GfxFontVariationAxis* parameters, Int32 parameterCount) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_variation_design_parameters));

	internal virtual Int32 sk_typeface_get_variation_design_position (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_get_variation_design_position));

	internal virtual bool sk_typeface_is_fixed_pitch (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_is_fixed_pitch));

	internal virtual sk_stream_asset_t sk_typeface_open_stream (sk_typeface_t typeface, Int32* ttcIndex) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_open_stream));

	internal virtual UInt16 sk_typeface_unichar_to_glyph (sk_typeface_t typeface, Int32 unichar) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_unichar_to_glyph));

	internal virtual void sk_typeface_unichars_to_glyphs (sk_typeface_t typeface, Int32* unichars, Int32 count, UInt16* glyphs) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_unichars_to_glyphs));

	internal virtual void sk_typeface_unref (sk_typeface_t typeface) =>
		throw NativeBackend.NotSupported (nameof (sk_typeface_unref));
}
