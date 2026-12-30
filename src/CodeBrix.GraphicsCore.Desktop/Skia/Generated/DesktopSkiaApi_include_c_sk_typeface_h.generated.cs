using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_data_t = System.IntPtr;
using sk_fontmgr_t = System.IntPtr;
using sk_fontstyle_t = System.IntPtr;
using sk_fontstyleset_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_typeface_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override Int32 sk_fontmgr_count_families (sk_fontmgr_t param0) =>
		Native.sk_fontmgr_count_families (param0);

	internal override sk_fontmgr_t sk_fontmgr_create_default () =>
		Native.sk_fontmgr_create_default ();

	internal override sk_typeface_t sk_fontmgr_create_from_data (sk_fontmgr_t param0, sk_data_t data, Int32 index) =>
		Native.sk_fontmgr_create_from_data (param0, data, index);

	internal override sk_typeface_t sk_fontmgr_create_from_file (sk_fontmgr_t param0, void* path, Int32 index) =>
		Native.sk_fontmgr_create_from_file (param0, path, index);

	internal override sk_typeface_t sk_fontmgr_create_from_stream (sk_fontmgr_t param0, sk_stream_asset_t stream, Int32 index) =>
		Native.sk_fontmgr_create_from_stream (param0, stream, index);

	internal override sk_fontstyleset_t sk_fontmgr_create_styleset (sk_fontmgr_t param0, Int32 index) =>
		Native.sk_fontmgr_create_styleset (param0, index);

	internal override void sk_fontmgr_get_family_name (sk_fontmgr_t param0, Int32 index, sk_string_t familyName) =>
		Native.sk_fontmgr_get_family_name (param0, index, familyName);

	internal override sk_typeface_t sk_fontmgr_legacy_create_typeface (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		Native.sk_fontmgr_legacy_create_typeface (param0, familyName, style);

	internal override sk_fontstyleset_t sk_fontmgr_match_family (sk_fontmgr_t param0, IntPtr familyName) =>
		Native.sk_fontmgr_match_family (param0, familyName);

	internal override sk_typeface_t sk_fontmgr_match_family_style (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style) =>
		Native.sk_fontmgr_match_family_style (param0, familyName, style);

	internal override sk_typeface_t sk_fontmgr_match_family_style_character (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style, String[] bcp47, Int32 bcp47Count, Int32 character) =>
		Native.sk_fontmgr_match_family_style_character (param0, familyName, style, bcp47, bcp47Count, character);

	internal override void sk_fontmgr_unref (sk_fontmgr_t param0) =>
		Native.sk_fontmgr_unref (param0);

	internal override void sk_fontstyle_delete (sk_fontstyle_t fs) =>
		Native.sk_fontstyle_delete (fs);

	internal override GfxFontStyleSlant sk_fontstyle_get_slant (sk_fontstyle_t fs) =>
		Native.sk_fontstyle_get_slant (fs);

	internal override Int32 sk_fontstyle_get_weight (sk_fontstyle_t fs) =>
		Native.sk_fontstyle_get_weight (fs);

	internal override Int32 sk_fontstyle_get_width (sk_fontstyle_t fs) =>
		Native.sk_fontstyle_get_width (fs);

	internal override sk_fontstyle_t sk_fontstyle_new (Int32 weight, Int32 width, GfxFontStyleSlant slant) =>
		Native.sk_fontstyle_new (weight, width, slant);

	internal override sk_fontstyleset_t sk_fontstyleset_create_empty () =>
		Native.sk_fontstyleset_create_empty ();

	internal override sk_typeface_t sk_fontstyleset_create_typeface (sk_fontstyleset_t fss, Int32 index) =>
		Native.sk_fontstyleset_create_typeface (fss, index);

	internal override Int32 sk_fontstyleset_get_count (sk_fontstyleset_t fss) =>
		Native.sk_fontstyleset_get_count (fss);

	internal override void sk_fontstyleset_get_style (sk_fontstyleset_t fss, Int32 index, sk_fontstyle_t fs, sk_string_t style) =>
		Native.sk_fontstyleset_get_style (fss, index, fs, style);

	internal override sk_typeface_t sk_fontstyleset_match_style (sk_fontstyleset_t fss, sk_fontstyle_t style) =>
		Native.sk_fontstyleset_match_style (fss, style);

	internal override void sk_fontstyleset_unref (sk_fontstyleset_t fss) =>
		Native.sk_fontstyleset_unref (fss);

	internal override sk_typeface_t sk_typeface_clone_with_arguments (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount, Int32 collectionIndex, Int32 paletteIndex, GfxFontPaletteOverride* paletteOverrides, Int32 paletteOverrideCount) =>
		Native.sk_typeface_clone_with_arguments (typeface, coordinates, coordinateCount, collectionIndex, paletteIndex, paletteOverrides, paletteOverrideCount);

	internal override sk_data_t sk_typeface_copy_table_data (sk_typeface_t typeface, UInt32 tag) =>
		Native.sk_typeface_copy_table_data (typeface, tag);

	internal override Int32 sk_typeface_count_glyphs (sk_typeface_t typeface) =>
		Native.sk_typeface_count_glyphs (typeface);

	internal override Int32 sk_typeface_count_tables (sk_typeface_t typeface) =>
		Native.sk_typeface_count_tables (typeface);

	internal override sk_typeface_t sk_typeface_create_empty () =>
		Native.sk_typeface_create_empty ();

	internal override sk_string_t sk_typeface_get_family_name (sk_typeface_t typeface) =>
		Native.sk_typeface_get_family_name (typeface);

	internal override GfxFontStyleSlant sk_typeface_get_font_slant (sk_typeface_t typeface) =>
		Native.sk_typeface_get_font_slant (typeface);

	internal override Int32 sk_typeface_get_font_weight (sk_typeface_t typeface) =>
		Native.sk_typeface_get_font_weight (typeface);

	internal override Int32 sk_typeface_get_font_width (sk_typeface_t typeface) =>
		Native.sk_typeface_get_font_width (typeface);

	internal override sk_fontstyle_t sk_typeface_get_fontstyle (sk_typeface_t typeface) =>
		Native.sk_typeface_get_fontstyle (typeface);

	internal override bool sk_typeface_get_kerning_pair_adjustments (sk_typeface_t typeface, UInt16* glyphs, Int32 count, Int32* adjustments) =>
		Native.sk_typeface_get_kerning_pair_adjustments (typeface, glyphs, count, adjustments);

	internal override sk_string_t sk_typeface_get_post_script_name (sk_typeface_t typeface) =>
		Native.sk_typeface_get_post_script_name (typeface);

	internal override IntPtr sk_typeface_get_table_data (sk_typeface_t typeface, UInt32 tag, IntPtr offset, IntPtr length, void* data) =>
		Native.sk_typeface_get_table_data (typeface, tag, offset, length, data);

	internal override IntPtr sk_typeface_get_table_size (sk_typeface_t typeface, UInt32 tag) =>
		Native.sk_typeface_get_table_size (typeface, tag);

	internal override Int32 sk_typeface_get_table_tags (sk_typeface_t typeface, UInt32* tags) =>
		Native.sk_typeface_get_table_tags (typeface, tags);

	internal override Int32 sk_typeface_get_units_per_em (sk_typeface_t typeface) =>
		Native.sk_typeface_get_units_per_em (typeface);

	internal override Int32 sk_typeface_get_variation_design_parameters (sk_typeface_t typeface, GfxFontVariationAxis* parameters, Int32 parameterCount) =>
		Native.sk_typeface_get_variation_design_parameters (typeface, parameters, parameterCount);

	internal override Int32 sk_typeface_get_variation_design_position (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount) =>
		Native.sk_typeface_get_variation_design_position (typeface, coordinates, coordinateCount);

	internal override bool sk_typeface_is_fixed_pitch (sk_typeface_t typeface) =>
		Native.sk_typeface_is_fixed_pitch (typeface);

	internal override sk_stream_asset_t sk_typeface_open_stream (sk_typeface_t typeface, Int32* ttcIndex) =>
		Native.sk_typeface_open_stream (typeface, ttcIndex);

	internal override UInt16 sk_typeface_unichar_to_glyph (sk_typeface_t typeface, Int32 unichar) =>
		Native.sk_typeface_unichar_to_glyph (typeface, unichar);

	internal override void sk_typeface_unichars_to_glyphs (sk_typeface_t typeface, Int32* unichars, Int32 count, UInt16* glyphs) =>
		Native.sk_typeface_unichars_to_glyphs (typeface, unichars, count, glyphs);

	internal override void sk_typeface_unref (sk_typeface_t typeface) =>
		Native.sk_typeface_unref (typeface);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_count_families")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_fontmgr_count_families (sk_fontmgr_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_default")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontmgr_t sk_fontmgr_create_default ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_create_from_data (sk_fontmgr_t param0, sk_data_t data, Int32 index);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_file")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_create_from_file (sk_fontmgr_t param0, /* char */ void* path, Int32 index);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_create_from_stream (sk_fontmgr_t param0, sk_stream_asset_t stream, Int32 index);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_styleset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontstyleset_t sk_fontmgr_create_styleset (sk_fontmgr_t param0, Int32 index);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_get_family_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_fontmgr_get_family_name (sk_fontmgr_t param0, Int32 index, sk_string_t familyName);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_legacy_create_typeface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_legacy_create_typeface (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontstyleset_t sk_fontmgr_match_family (sk_fontmgr_t param0, IntPtr familyName);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family_style")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_match_family_style (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family_style_character")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontmgr_match_family_style_character (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style, [MarshalAs (UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPUTF8Str)] String[] bcp47, Int32 bcp47Count, Int32 character);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_fontmgr_unref (sk_fontmgr_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_fontstyle_delete (sk_fontstyle_t fs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_slant")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxFontStyleSlant sk_fontstyle_get_slant (sk_fontstyle_t fs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_weight")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_fontstyle_get_weight (sk_fontstyle_t fs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_fontstyle_get_width (sk_fontstyle_t fs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontstyle_t sk_fontstyle_new (Int32 weight, Int32 width, GfxFontStyleSlant slant);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_create_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontstyleset_t sk_fontstyleset_create_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_create_typeface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontstyleset_create_typeface (sk_fontstyleset_t fss, Int32 index);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_get_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_fontstyleset_get_count (sk_fontstyleset_t fss);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_get_style")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_fontstyleset_get_style (sk_fontstyleset_t fss, Int32 index, sk_fontstyle_t fs, sk_string_t style);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_match_style")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_fontstyleset_match_style (sk_fontstyleset_t fss, sk_fontstyle_t style);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_fontstyleset_unref (sk_fontstyleset_t fss);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_clone_with_arguments")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_typeface_clone_with_arguments (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount, Int32 collectionIndex, Int32 paletteIndex, GfxFontPaletteOverride* paletteOverrides, Int32 paletteOverrideCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_copy_table_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_typeface_copy_table_data (sk_typeface_t typeface, UInt32 tag);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_count_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_count_glyphs (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_count_tables")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_count_tables (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_create_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t sk_typeface_create_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_family_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_string_t sk_typeface_get_family_name (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_slant")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxFontStyleSlant sk_typeface_get_font_slant (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_weight")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_font_weight (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_font_width (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_fontstyle")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_fontstyle_t sk_typeface_get_fontstyle (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_kerning_pair_adjustments")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_typeface_get_kerning_pair_adjustments (sk_typeface_t typeface, UInt16* glyphs, Int32 count, Int32* adjustments);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_post_script_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_string_t sk_typeface_get_post_script_name (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_typeface_get_table_data (sk_typeface_t typeface, UInt32 tag, /* size_t */ IntPtr offset, /* size_t */ IntPtr length, void* data);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_typeface_get_table_size (sk_typeface_t typeface, UInt32 tag);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_table_tags (sk_typeface_t typeface, UInt32* tags);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_units_per_em")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_units_per_em (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_variation_design_parameters")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_variation_design_parameters (sk_typeface_t typeface, GfxFontVariationAxis* parameters, Int32 parameterCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_variation_design_position")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_typeface_get_variation_design_position (sk_typeface_t typeface, GfxFontVariationPositionCoordinate* coordinates, Int32 coordinateCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_is_fixed_pitch")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_typeface_is_fixed_pitch (sk_typeface_t typeface);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_open_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_asset_t sk_typeface_open_stream (sk_typeface_t typeface, Int32* ttcIndex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unichar_to_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt16 sk_typeface_unichar_to_glyph (sk_typeface_t typeface, Int32 unichar);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unichars_to_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_typeface_unichars_to_glyphs (sk_typeface_t typeface, Int32* unichars, Int32 count, UInt16* glyphs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_typeface_unref (sk_typeface_t typeface);
	}
}
