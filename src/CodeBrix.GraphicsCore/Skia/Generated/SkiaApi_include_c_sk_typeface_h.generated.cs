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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_count_families")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_fontmgr_count_families (sk_fontmgr_t param0);

	// sk_fontmgr_t* sk_fontmgr_create_default()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_default")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontmgr_t sk_fontmgr_create_default ();

	// sk_typeface_t* sk_fontmgr_create_from_data(sk_fontmgr_t*, sk_data_t* data, int index)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_create_from_data (sk_fontmgr_t param0, sk_data_t data, Int32 index);

	// sk_typeface_t* sk_fontmgr_create_from_file(sk_fontmgr_t*, const char* path, int index)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_file")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_create_from_file (sk_fontmgr_t param0, /* char */ void* path, Int32 index);

	// sk_typeface_t* sk_fontmgr_create_from_stream(sk_fontmgr_t*, sk_stream_asset_t* stream, int index)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_create_from_stream (sk_fontmgr_t param0, sk_stream_asset_t stream, Int32 index);

	// sk_fontstyleset_t* sk_fontmgr_create_styleset(sk_fontmgr_t*, int index)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_create_styleset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontstyleset_t sk_fontmgr_create_styleset (sk_fontmgr_t param0, Int32 index);

	// void sk_fontmgr_get_family_name(sk_fontmgr_t*, int index, sk_string_t* familyName)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_get_family_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_fontmgr_get_family_name (sk_fontmgr_t param0, Int32 index, sk_string_t familyName);

	// sk_typeface_t* sk_fontmgr_legacy_create_typeface(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_legacy_create_typeface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_legacy_create_typeface (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style);

	// sk_fontstyleset_t* sk_fontmgr_match_family(sk_fontmgr_t*, const char* familyName)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontstyleset_t sk_fontmgr_match_family (sk_fontmgr_t param0, IntPtr familyName);

	// sk_typeface_t* sk_fontmgr_match_family_style(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family_style")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_match_family_style (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style);

	// sk_typeface_t* sk_fontmgr_match_family_style_character(sk_fontmgr_t*, const char* familyName, sk_fontstyle_t* style, const char** bcp47, int bcp47Count, int32_t character)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_match_family_style_character")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontmgr_match_family_style_character (sk_fontmgr_t param0, IntPtr familyName, sk_fontstyle_t style, [MarshalAs (UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPStr)] String[] bcp47, Int32 bcp47Count, Int32 character);

	// void sk_fontmgr_unref(sk_fontmgr_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontmgr_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_fontmgr_unref (sk_fontmgr_t param0);

	// void sk_fontstyle_delete(sk_fontstyle_t* fs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_fontstyle_delete (sk_fontstyle_t fs);

	// sk_font_style_slant_t sk_fontstyle_get_slant(const sk_fontstyle_t* fs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_slant")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKFontStyleSlant sk_fontstyle_get_slant (sk_fontstyle_t fs);

	// int sk_fontstyle_get_weight(const sk_fontstyle_t* fs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_weight")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_fontstyle_get_weight (sk_fontstyle_t fs);

	// int sk_fontstyle_get_width(const sk_fontstyle_t* fs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_get_width")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_fontstyle_get_width (sk_fontstyle_t fs);

	// sk_fontstyle_t* sk_fontstyle_new(int weight, int width, sk_font_style_slant_t slant)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyle_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontstyle_t sk_fontstyle_new (Int32 weight, Int32 width, SKFontStyleSlant slant);

	// sk_fontstyleset_t* sk_fontstyleset_create_empty()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_create_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontstyleset_t sk_fontstyleset_create_empty ();

	// sk_typeface_t* sk_fontstyleset_create_typeface(sk_fontstyleset_t* fss, int index)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_create_typeface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontstyleset_create_typeface (sk_fontstyleset_t fss, Int32 index);

	// int sk_fontstyleset_get_count(sk_fontstyleset_t* fss)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_get_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_fontstyleset_get_count (sk_fontstyleset_t fss);

	// void sk_fontstyleset_get_style(sk_fontstyleset_t* fss, int index, sk_fontstyle_t* fs, sk_string_t* style)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_get_style")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_fontstyleset_get_style (sk_fontstyleset_t fss, Int32 index, sk_fontstyle_t fs, sk_string_t style);

	// sk_typeface_t* sk_fontstyleset_match_style(sk_fontstyleset_t* fss, sk_fontstyle_t* style)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_match_style")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_fontstyleset_match_style (sk_fontstyleset_t fss, sk_fontstyle_t style);

	// void sk_fontstyleset_unref(sk_fontstyleset_t* fss)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_fontstyleset_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_fontstyleset_unref (sk_fontstyleset_t fss);

	// sk_typeface_t* sk_typeface_clone_with_arguments(const sk_typeface_t* typeface, const sk_fontarguments_variation_position_coordinate_t* coordinates, int coordinateCount, int collectionIndex, int paletteIndex, const sk_fontarguments_palette_override_t* paletteOverrides, int paletteOverrideCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_clone_with_arguments")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_typeface_clone_with_arguments (sk_typeface_t typeface, SKFontVariationPositionCoordinate* coordinates, Int32 coordinateCount, Int32 collectionIndex, Int32 paletteIndex, SKFontPaletteOverride* paletteOverrides, Int32 paletteOverrideCount);

	// sk_data_t* sk_typeface_copy_table_data(const sk_typeface_t* typeface, sk_font_table_tag_t tag)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_copy_table_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_typeface_copy_table_data (sk_typeface_t typeface, UInt32 tag);

	// int sk_typeface_count_glyphs(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_count_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_count_glyphs (sk_typeface_t typeface);

	// int sk_typeface_count_tables(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_count_tables")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_count_tables (sk_typeface_t typeface);

	// sk_typeface_t* sk_typeface_create_empty()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_create_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t sk_typeface_create_empty ();

	// sk_string_t* sk_typeface_get_family_name(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_family_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_string_t sk_typeface_get_family_name (sk_typeface_t typeface);

	// sk_font_style_slant_t sk_typeface_get_font_slant(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_slant")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKFontStyleSlant sk_typeface_get_font_slant (sk_typeface_t typeface);

	// int sk_typeface_get_font_weight(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_weight")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_font_weight (sk_typeface_t typeface);

	// int sk_typeface_get_font_width(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_font_width")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_font_width (sk_typeface_t typeface);

	// sk_fontstyle_t* sk_typeface_get_fontstyle(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_fontstyle")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_fontstyle_t sk_typeface_get_fontstyle (sk_typeface_t typeface);

	// bool sk_typeface_get_kerning_pair_adjustments(const sk_typeface_t* typeface, const uint16_t[-1] glyphs, int count, int32_t[-1] adjustments)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_kerning_pair_adjustments")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_typeface_get_kerning_pair_adjustments (sk_typeface_t typeface, UInt16* glyphs, Int32 count, Int32* adjustments);

	// sk_string_t* sk_typeface_get_post_script_name(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_post_script_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_string_t sk_typeface_get_post_script_name (sk_typeface_t typeface);

	// size_t sk_typeface_get_table_data(const sk_typeface_t* typeface, sk_font_table_tag_t tag, size_t offset, size_t length, void* data)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_typeface_get_table_data (sk_typeface_t typeface, UInt32 tag, /* size_t */ IntPtr offset, /* size_t */ IntPtr length, void* data);

	// size_t sk_typeface_get_table_size(const sk_typeface_t* typeface, sk_font_table_tag_t tag)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_typeface_get_table_size (sk_typeface_t typeface, UInt32 tag);

	// int sk_typeface_get_table_tags(const sk_typeface_t* typeface, sk_font_table_tag_t[-1] tags)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_table_tags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_table_tags (sk_typeface_t typeface, UInt32* tags);

	// int sk_typeface_get_units_per_em(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_units_per_em")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_units_per_em (sk_typeface_t typeface);

	// int sk_typeface_get_variation_design_parameters(const sk_typeface_t* typeface, sk_fontarguments_variation_axis_t* parameters, int parameterCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_variation_design_parameters")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_variation_design_parameters (sk_typeface_t typeface, SKFontVariationAxis* parameters, Int32 parameterCount);

	// int sk_typeface_get_variation_design_position(const sk_typeface_t* typeface, sk_fontarguments_variation_position_coordinate_t* coordinates, int coordinateCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_get_variation_design_position")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_typeface_get_variation_design_position (sk_typeface_t typeface, SKFontVariationPositionCoordinate* coordinates, Int32 coordinateCount);

	// bool sk_typeface_is_fixed_pitch(const sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_is_fixed_pitch")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_typeface_is_fixed_pitch (sk_typeface_t typeface);

	// sk_stream_asset_t* sk_typeface_open_stream(const sk_typeface_t* typeface, int* ttcIndex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_open_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_asset_t sk_typeface_open_stream (sk_typeface_t typeface, Int32* ttcIndex);

	// uint16_t sk_typeface_unichar_to_glyph(const sk_typeface_t* typeface, const int32_t unichar)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unichar_to_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt16 sk_typeface_unichar_to_glyph (sk_typeface_t typeface, Int32 unichar);

	// void sk_typeface_unichars_to_glyphs(const sk_typeface_t* typeface, const int32_t[-1] unichars, int count, uint16_t[-1] glyphs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unichars_to_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_typeface_unichars_to_glyphs (sk_typeface_t typeface, Int32* unichars, Int32 count, UInt16* glyphs);

	// void sk_typeface_unref(sk_typeface_t* typeface)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_typeface_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_typeface_unref (sk_typeface_t typeface);

	#endregion

}
