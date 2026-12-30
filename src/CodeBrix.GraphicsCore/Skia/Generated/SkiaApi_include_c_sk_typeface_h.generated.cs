using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_data_t = System.IntPtr;
using sk_fontmgr_t = System.IntPtr;
using sk_fontstyle_t = System.IntPtr;
using sk_fontstyleset_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_typeface.h

	// int sk_fontmgr_count_families(sk_fontmgr_t*)
	internal static Int32 sk_fontmgr_count_families (sk_fontmgr_t param0) =>
		Backend.sk_fontmgr_count_families (NativeHandle.Live (param0, "GfxFontManager"));

	// sk_fontmgr_t* sk_fontmgr_create_default()
	internal static sk_fontmgr_t sk_fontmgr_create_default () =>
		Backend.sk_fontmgr_create_default ();

	// sk_typeface_t* sk_fontmgr_create_from_data(sk_fontmgr_t*, sk_data_t* data, int index)
	internal static sk_typeface_t sk_fontmgr_create_from_data (sk_fontmgr_t param0, sk_data_t data, Int32 index) =>
		Backend.sk_fontmgr_create_from_data (NativeHandle.Live (param0, "GfxFontManager"), data, index);

	// sk_typeface_t* sk_fontmgr_create_from_file(sk_fontmgr_t*, const char* path, int index)
	internal static sk_typeface_t sk_fontmgr_create_from_file (sk_fontmgr_t param0, void* path, Int32 index) =>
		Backend.sk_fontmgr_create_from_file (NativeHandle.Live (param0, "GfxFontManager"), path, index);

	// sk_typeface_t* sk_fontmgr_create_from_stream(sk_fontmgr_t*, sk_stream_asset_t* stream, int index)
	internal static sk_typeface_t sk_fontmgr_create_from_stream (sk_fontmgr_t param0, sk_stream_asset_t stream, Int32 index) =>
		Backend.sk_fontmgr_create_from_stream (NativeHandle.Live (param0, "GfxFontManager"), stream, index);

	// sk_fontstyleset_t* sk_fontmgr_create_styleset(sk_fontmgr_t*, int index)
	internal static sk_fontstyleset_t sk_fontmgr_create_styleset (sk_fontmgr_t param0, Int32 index) =>
		Backend.sk_fontmgr_create_styleset (NativeHandle.Live (param0, "GfxFontManager"), index);

	// void sk_fontmgr_get_family_name(sk_fontmgr_t*, int index, sk_string_t* familyName)
	internal static void sk_fontmgr_get_family_name (sk_fontmgr_t param0, Int32 index, sk_string_t familyName) =>
		Backend.sk_fontmgr_get_family_name (NativeHandle.Live (param0, "GfxFontManager"), index, NativeHandle.Live (familyName, "GfxString"));

	// sk_typeface_t* sk_fontmgr_legacy_create_typeface(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style)
	internal static sk_typeface_t sk_fontmgr_legacy_create_typeface (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		Backend.sk_fontmgr_legacy_create_typeface (NativeHandle.Live (param0, "GfxFontManager"), familyName, NativeHandle.Live (style, "GfxFontStyle"));

	// sk_fontstyleset_t* sk_fontmgr_match_family(sk_fontmgr_t*, const char* familyName)
	internal static sk_fontstyleset_t sk_fontmgr_match_family (sk_fontmgr_t param0, IntPtr familyName) =>
		Backend.sk_fontmgr_match_family (NativeHandle.Live (param0, "GfxFontManager"), familyName);

	// sk_typeface_t* sk_fontmgr_match_family_style(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style)
	internal static sk_typeface_t sk_fontmgr_match_family_style (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		Backend.sk_fontmgr_match_family_style (NativeHandle.Live (param0, "GfxFontManager"), familyName, NativeHandle.Live (style, "GfxFontStyle"));

	// sk_typeface_t* sk_fontmgr_match_family_style_character(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style, const char** bcp47, int bcp47Count, int32_t character)
	internal static sk_typeface_t sk_fontmgr_match_family_style_character (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style, String[] bcp47, Int32 bcp47Count, Int32 character) =>
		Backend.sk_fontmgr_match_family_style_character (NativeHandle.Live (param0, "GfxFontManager"), familyName, NativeHandle.Live (style, "GfxFontStyle"), bcp47, bcp47Count, character);

	// void sk_fontmgr_unref(sk_fontmgr_t*)
	internal static void sk_fontmgr_unref (sk_fontmgr_t param0) =>
		Backend.sk_fontmgr_unref (param0);

	// void sk_fontstyle_delete(sk_fontstyle_t* fs)
	internal static void sk_fontstyle_delete (sk_fontstyle_t fs) =>
		Backend.sk_fontstyle_delete (fs);

	// sk_font_style_slant_t sk_fontstyle_get_slant(const sk_fontstyle_t* fs)
	internal static GfxFontStyleSlant sk_fontstyle_get_slant (sk_fontstyle_t fs) =>
		Backend.sk_fontstyle_get_slant (NativeHandle.Live (fs, "GfxFontStyle"));

	// int sk_fontstyle_get_weight(const sk_fontstyle_t* fs)
	internal static Int32 sk_fontstyle_get_weight (sk_fontstyle_t fs) =>
		Backend.sk_fontstyle_get_weight (NativeHandle.Live (fs, "GfxFontStyle"));

	// int sk_fontstyle_get_width(const sk_fontstyle_t* fs)
	internal static Int32 sk_fontstyle_get_width (sk_fontstyle_t fs) =>
		Backend.sk_fontstyle_get_width (NativeHandle.Live (fs, "GfxFontStyle"));

	// sk_fontstyle_t* sk_fontstyle_new(int weight, int width, sk_font_style_slant_t slant)
	internal static sk_fontstyle_t sk_fontstyle_new (Int32 weight, Int32 width, GfxFontStyleSlant slant) =>
		Backend.sk_fontstyle_new (weight, width, slant);

	// sk_fontstyleset_t* sk_fontstyleset_create_empty()
	internal static sk_fontstyleset_t sk_fontstyleset_create_empty () =>
		Backend.sk_fontstyleset_create_empty ();

	// sk_typeface_t* sk_fontstyleset_create_typeface(sk_fontstyleset_t* fss, int index)
	internal static sk_typeface_t sk_fontstyleset_create_typeface (sk_fontstyleset_t fss, Int32 index) =>
		Backend.sk_fontstyleset_create_typeface (NativeHandle.Live (fss, "GfxFontStyleSet"), index);

	// int sk_fontstyleset_get_count(sk_fontstyleset_t* fss)
	internal static Int32 sk_fontstyleset_get_count (sk_fontstyleset_t fss) =>
		Backend.sk_fontstyleset_get_count (NativeHandle.Live (fss, "GfxFontStyleSet"));

	// void sk_fontstyleset_get_style(sk_fontstyleset_t* fss, int index, sk_fontstyle_t* fs, sk_string_t* style)
	internal static void sk_fontstyleset_get_style (sk_fontstyleset_t fss, Int32 index, sk_fontstyle_t fs, sk_string_t style) =>
		Backend.sk_fontstyleset_get_style (NativeHandle.Live (fss, "GfxFontStyleSet"), index, fs, style);

	// sk_typeface_t* sk_fontstyleset_match_style(sk_fontstyleset_t* fss, sk_fontstyle_t* style)
	internal static sk_typeface_t sk_fontstyleset_match_style (sk_fontstyleset_t fss, sk_fontstyle_t style) =>
		Backend.sk_fontstyleset_match_style (NativeHandle.Live (fss, "GfxFontStyleSet"), NativeHandle.Live (style, "GfxFontStyle"));

	// void sk_fontstyleset_unref(sk_fontstyleset_t* fss)
	internal static void sk_fontstyleset_unref (sk_fontstyleset_t fss) =>
		Backend.sk_fontstyleset_unref (fss);

	// sk_typeface_t* sk_typeface_clone_with_arguments(const sk_typeface_t* typeface, const sk_fontarguments_variation_position_coordinate_t* coordinates, int coordinateCount, int collectionIndex, int paletteIndex, const sk_fontarguments_palette_override_t* paletteOverrides, int paletteOverrideCount)
	internal static sk_typeface_t sk_typeface_clone_with_arguments (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount, Int32 collectionIndex, Int32 paletteIndex, GfxFontPaletteOverride* paletteOverrides, Int32 paletteOverrideCount) =>
		Backend.sk_typeface_clone_with_arguments (NativeHandle.Live (typeface, "GfxTypeface"), coordinates, coordinateCount, collectionIndex, paletteIndex, paletteOverrides, paletteOverrideCount);

	// sk_data_t* sk_typeface_copy_table_data(const sk_typeface_t* typeface, sk_font_table_tag_t tag)
	internal static sk_data_t sk_typeface_copy_table_data (sk_typeface_t typeface, UInt32 tag) =>
		Backend.sk_typeface_copy_table_data (NativeHandle.Live (typeface, "GfxTypeface"), tag);

	// int sk_typeface_count_glyphs(const sk_typeface_t* typeface)
	internal static Int32 sk_typeface_count_glyphs (sk_typeface_t typeface) =>
		Backend.sk_typeface_count_glyphs (NativeHandle.Live (typeface, "GfxTypeface"));

	// int sk_typeface_count_tables(const sk_typeface_t* typeface)
	internal static Int32 sk_typeface_count_tables (sk_typeface_t typeface) =>
		Backend.sk_typeface_count_tables (NativeHandle.Live (typeface, "GfxTypeface"));

	// sk_typeface_t* sk_typeface_create_empty()
	internal static sk_typeface_t sk_typeface_create_empty () =>
		Backend.sk_typeface_create_empty ();

	// sk_string_t* sk_typeface_get_family_name(const sk_typeface_t* typeface)
	internal static sk_string_t sk_typeface_get_family_name (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_family_name (NativeHandle.Live (typeface, "GfxTypeface"));

	// sk_font_style_slant_t sk_typeface_get_font_slant(const sk_typeface_t* typeface)
	internal static GfxFontStyleSlant sk_typeface_get_font_slant (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_font_slant (NativeHandle.Live (typeface, "GfxTypeface"));

	// int sk_typeface_get_font_weight(const sk_typeface_t* typeface)
	internal static Int32 sk_typeface_get_font_weight (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_font_weight (NativeHandle.Live (typeface, "GfxTypeface"));

	// int sk_typeface_get_font_width(const sk_typeface_t* typeface)
	internal static Int32 sk_typeface_get_font_width (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_font_width (NativeHandle.Live (typeface, "GfxTypeface"));

	// sk_fontstyle_t* sk_typeface_get_fontstyle(const sk_typeface_t* typeface)
	internal static sk_fontstyle_t sk_typeface_get_fontstyle (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_fontstyle (NativeHandle.Live (typeface, "GfxTypeface"));

	// bool sk_typeface_get_kerning_pair_adjustments(const sk_typeface_t* typeface, const uint16_t[-1] glyphs, int count, int32_t[-1] adjustments)
	internal static bool sk_typeface_get_kerning_pair_adjustments (sk_typeface_t typeface, UInt16* glyphs, Int32 count, Int32* adjustments) =>
		Backend.sk_typeface_get_kerning_pair_adjustments (NativeHandle.Live (typeface, "GfxTypeface"), glyphs, count, adjustments);

	// sk_string_t* sk_typeface_get_post_script_name(const sk_typeface_t* typeface)
	internal static sk_string_t sk_typeface_get_post_script_name (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_post_script_name (NativeHandle.Live (typeface, "GfxTypeface"));

	// size_t sk_typeface_get_table_data(const sk_typeface_t* typeface, sk_font_table_tag_t tag, size_t offset, size_t length, void* data)
	internal static IntPtr sk_typeface_get_table_data (sk_typeface_t typeface, UInt32 tag, IntPtr offset, IntPtr length, void* data) =>
		Backend.sk_typeface_get_table_data (NativeHandle.Live (typeface, "GfxTypeface"), tag, offset, length, data);

	// size_t sk_typeface_get_table_size(const sk_typeface_t* typeface, sk_font_table_tag_t tag)
	internal static IntPtr sk_typeface_get_table_size (sk_typeface_t typeface, UInt32 tag) =>
		Backend.sk_typeface_get_table_size (NativeHandle.Live (typeface, "GfxTypeface"), tag);

	// int sk_typeface_get_table_tags(const sk_typeface_t* typeface, sk_font_table_tag_t[-1] tags)
	internal static Int32 sk_typeface_get_table_tags (sk_typeface_t typeface, UInt32* tags) =>
		Backend.sk_typeface_get_table_tags (NativeHandle.Live (typeface, "GfxTypeface"), tags);

	// int sk_typeface_get_units_per_em(const sk_typeface_t* typeface)
	internal static Int32 sk_typeface_get_units_per_em (sk_typeface_t typeface) =>
		Backend.sk_typeface_get_units_per_em (NativeHandle.Live (typeface, "GfxTypeface"));

	// int sk_typeface_get_variation_design_parameters(const sk_typeface_t* typeface, sk_fontarguments_variation_axis_t* parameters, int parameterCount)
	internal static Int32 sk_typeface_get_variation_design_parameters (sk_typeface_t typeface, GfxFontVariationAxis* parameters, Int32 parameterCount) =>
		Backend.sk_typeface_get_variation_design_parameters (NativeHandle.Live (typeface, "GfxTypeface"), parameters, parameterCount);

	// int sk_typeface_get_variation_design_position(const sk_typeface_t* typeface, sk_fontarguments_variation_position_coordinate_t* coordinates, int coordinateCount)
	internal static Int32 sk_typeface_get_variation_design_position (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount) =>
		Backend.sk_typeface_get_variation_design_position (NativeHandle.Live (typeface, "GfxTypeface"), coordinates, coordinateCount);

	// bool sk_typeface_is_fixed_pitch(const sk_typeface_t* typeface)
	internal static bool sk_typeface_is_fixed_pitch (sk_typeface_t typeface) =>
		Backend.sk_typeface_is_fixed_pitch (NativeHandle.Live (typeface, "GfxTypeface"));

	// sk_stream_asset_t* sk_typeface_open_stream(const sk_typeface_t* typeface, int* ttcIndex)
	internal static sk_stream_asset_t sk_typeface_open_stream (sk_typeface_t typeface, Int32* ttcIndex) =>
		Backend.sk_typeface_open_stream (NativeHandle.Live (typeface, "GfxTypeface"), ttcIndex);

	// uint16_t sk_typeface_unichar_to_glyph(const sk_typeface_t* typeface, const int32_t unichar)
	internal static UInt16 sk_typeface_unichar_to_glyph (sk_typeface_t typeface, Int32 unichar) =>
		Backend.sk_typeface_unichar_to_glyph (NativeHandle.Live (typeface, "GfxTypeface"), unichar);

	// void sk_typeface_unichars_to_glyphs(const sk_typeface_t* typeface, const int32_t[-1] unichars, int count, uint16_t[-1] glyphs)
	internal static void sk_typeface_unichars_to_glyphs (sk_typeface_t typeface, Int32* unichars, Int32 count, UInt16* glyphs) =>
		Backend.sk_typeface_unichars_to_glyphs (NativeHandle.Live (typeface, "GfxTypeface"), unichars, count, glyphs);

	// void sk_typeface_unref(sk_typeface_t* typeface)
	internal static void sk_typeface_unref (sk_typeface_t typeface) =>
		Backend.sk_typeface_unref (typeface);

	#endregion

}
