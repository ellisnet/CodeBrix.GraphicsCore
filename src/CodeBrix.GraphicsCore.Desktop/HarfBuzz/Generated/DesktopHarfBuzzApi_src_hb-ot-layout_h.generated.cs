using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-layout_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void hb_ot_layout_collect_features (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t feature_indexes) =>
		Native.hb_ot_layout_collect_features (face, table_tag, scripts, languages, features, feature_indexes);

	internal override void hb_ot_layout_collect_features_map (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, hb_map_t feature_map) =>
		Native.hb_ot_layout_collect_features_map (face, table_tag, script_index, language_index, feature_map);

	internal override void hb_ot_layout_collect_lookups (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t lookup_indexes) =>
		Native.hb_ot_layout_collect_lookups (face, table_tag, scripts, languages, features, lookup_indexes);

	internal override UInt32 hb_ot_layout_feature_get_characters (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* char_count, UInt32* characters) =>
		Native.hb_ot_layout_feature_get_characters (face, table_tag, feature_index, start_offset, char_count, characters);

	internal override UInt32 hb_ot_layout_feature_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		Native.hb_ot_layout_feature_get_lookups (face, table_tag, feature_index, start_offset, lookup_count, lookup_indexes);

	internal override bool hb_ot_layout_feature_get_name_ids (hb_face_t face, UInt32 table_tag, UInt32 feature_index, OpenTypeNameId* label_id, OpenTypeNameId* tooltip_id, OpenTypeNameId* sample_id, UInt32* num_named_parameters, OpenTypeNameId* first_param_id) =>
		Native.hb_ot_layout_feature_get_name_ids (face, table_tag, feature_index, label_id, tooltip_id, sample_id, num_named_parameters, first_param_id);

	internal override UInt32 hb_ot_layout_feature_with_variations_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 variations_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		Native.hb_ot_layout_feature_with_variations_get_lookups (face, table_tag, feature_index, variations_index, start_offset, lookup_count, lookup_indexes);

	internal override UInt32 hb_ot_layout_get_attach_points (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* point_count, UInt32* point_array) =>
		Native.hb_ot_layout_get_attach_points (face, glyph, start_offset, point_count, point_array);

	internal override bool hb_ot_layout_get_baseline (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		Native.hb_ot_layout_get_baseline (font, baseline_tag, direction, script_tag, language_tag, coord);

	internal override bool hb_ot_layout_get_baseline2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		Native.hb_ot_layout_get_baseline2 (font, baseline_tag, direction, script, language, coord);

	internal override void hb_ot_layout_get_baseline_with_fallback (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		Native.hb_ot_layout_get_baseline_with_fallback (font, baseline_tag, direction, script_tag, language_tag, coord);

	internal override void hb_ot_layout_get_baseline_with_fallback2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		Native.hb_ot_layout_get_baseline_with_fallback2 (font, baseline_tag, direction, script, language, coord);

	internal override bool hb_ot_layout_get_font_extents (hb_font_t font, Direction direction, UInt32 script_tag, UInt32 language_tag, FontExtents* extents) =>
		Native.hb_ot_layout_get_font_extents (font, direction, script_tag, language_tag, extents);

	internal override bool hb_ot_layout_get_font_extents2 (hb_font_t font, Direction direction, UInt32 script, IntPtr language, FontExtents* extents) =>
		Native.hb_ot_layout_get_font_extents2 (font, direction, script, language, extents);

	internal override OpenTypeLayoutGlyphClass hb_ot_layout_get_glyph_class (hb_face_t face, UInt32 glyph) =>
		Native.hb_ot_layout_get_glyph_class (face, glyph);

	internal override void hb_ot_layout_get_glyphs_in_class (hb_face_t face, OpenTypeLayoutGlyphClass klass, hb_set_t glyphs) =>
		Native.hb_ot_layout_get_glyphs_in_class (face, klass, glyphs);

	internal override OpenTypeLayoutBaselineTag hb_ot_layout_get_horizontal_baseline_tag_for_script (UInt32 script) =>
		Native.hb_ot_layout_get_horizontal_baseline_tag_for_script (script);

	internal override UInt32 hb_ot_layout_get_ligature_carets (hb_font_t font, Direction direction, UInt32 glyph, UInt32 start_offset, UInt32* caret_count, Int32* caret_array) =>
		Native.hb_ot_layout_get_ligature_carets (font, direction, glyph, start_offset, caret_count, caret_array);

	internal override bool hb_ot_layout_get_size_params (hb_face_t face, UInt32* design_size, UInt32* subfamily_id, OpenTypeNameId* subfamily_name_id, UInt32* range_start, UInt32* range_end) =>
		Native.hb_ot_layout_get_size_params (face, design_size, subfamily_id, subfamily_name_id, range_start, range_end);

	internal override bool hb_ot_layout_has_glyph_classes (hb_face_t face) =>
		Native.hb_ot_layout_has_glyph_classes (face);

	internal override bool hb_ot_layout_has_positioning (hb_face_t face) =>
		Native.hb_ot_layout_has_positioning (face);

	internal override bool hb_ot_layout_has_substitution (hb_face_t face) =>
		Native.hb_ot_layout_has_substitution (face);

	internal override bool hb_ot_layout_language_find_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 feature_tag, UInt32* feature_index) =>
		Native.hb_ot_layout_language_find_feature (face, table_tag, script_index, language_index, feature_tag, feature_index);

	internal override UInt32 hb_ot_layout_language_get_feature_indexes (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_indexes) =>
		Native.hb_ot_layout_language_get_feature_indexes (face, table_tag, script_index, language_index, start_offset, feature_count, feature_indexes);

	internal override UInt32 hb_ot_layout_language_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		Native.hb_ot_layout_language_get_feature_tags (face, table_tag, script_index, language_index, start_offset, feature_count, feature_tags);

	internal override bool hb_ot_layout_language_get_required_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index, UInt32* feature_tag) =>
		Native.hb_ot_layout_language_get_required_feature (face, table_tag, script_index, language_index, feature_index, feature_tag);

	internal override bool hb_ot_layout_language_get_required_feature_index (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index) =>
		Native.hb_ot_layout_language_get_required_feature_index (face, table_tag, script_index, language_index, feature_index);

	internal override bool hb_ot_layout_lookup_collect_glyph_alternates (hb_face_t face, UInt32 lookup_index, hb_map_t alternate_count, hb_map_t alternate_glyphs) =>
		Native.hb_ot_layout_lookup_collect_glyph_alternates (face, lookup_index, alternate_count, alternate_glyphs);

	internal override void hb_ot_layout_lookup_collect_glyphs (hb_face_t face, UInt32 table_tag, UInt32 lookup_index, hb_set_t glyphs_before, hb_set_t glyphs_input, hb_set_t glyphs_after, hb_set_t glyphs_output) =>
		Native.hb_ot_layout_lookup_collect_glyphs (face, table_tag, lookup_index, glyphs_before, glyphs_input, glyphs_after, glyphs_output);

	internal override UInt32 hb_ot_layout_lookup_get_glyph_alternates (hb_face_t face, UInt32 lookup_index, UInt32 glyph, UInt32 start_offset, UInt32* alternate_count, UInt32* alternate_glyphs) =>
		Native.hb_ot_layout_lookup_get_glyph_alternates (face, lookup_index, glyph, start_offset, alternate_count, alternate_glyphs);

	internal override Int32 hb_ot_layout_lookup_get_optical_bound (hb_font_t font, UInt32 lookup_index, Direction direction, UInt32 glyph) =>
		Native.hb_ot_layout_lookup_get_optical_bound (font, lookup_index, direction, glyph);

	internal override void hb_ot_layout_lookup_substitute_closure (hb_face_t face, UInt32 lookup_index, hb_set_t glyphs) =>
		Native.hb_ot_layout_lookup_substitute_closure (face, lookup_index, glyphs);

	internal override bool hb_ot_layout_lookup_would_substitute (hb_face_t face, UInt32 lookup_index, UInt32* glyphs, UInt32 glyphs_length, bool zero_context) =>
		Native.hb_ot_layout_lookup_would_substitute (face, lookup_index, glyphs, glyphs_length, zero_context);

	internal override void hb_ot_layout_lookups_substitute_closure (hb_face_t face, hb_set_t lookups, hb_set_t glyphs) =>
		Native.hb_ot_layout_lookups_substitute_closure (face, lookups, glyphs);

	internal override UInt32 hb_ot_layout_script_get_language_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 start_offset, UInt32* language_count, UInt32* language_tags) =>
		Native.hb_ot_layout_script_get_language_tags (face, table_tag, script_index, start_offset, language_count, language_tags);

	internal override bool hb_ot_layout_script_select_language (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index) =>
		Native.hb_ot_layout_script_select_language (face, table_tag, script_index, language_count, language_tags, language_index);

	internal override bool hb_ot_layout_script_select_language2 (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index, UInt32* chosen_language) =>
		Native.hb_ot_layout_script_select_language2 (face, table_tag, script_index, language_count, language_tags, language_index, chosen_language);

	internal override bool hb_ot_layout_table_find_feature_variations (hb_face_t face, UInt32 table_tag, Int32* coords, UInt32 num_coords, UInt32* variations_index) =>
		Native.hb_ot_layout_table_find_feature_variations (face, table_tag, coords, num_coords, variations_index);

	internal override bool hb_ot_layout_table_find_script (hb_face_t face, UInt32 table_tag, UInt32 script_tag, UInt32* script_index) =>
		Native.hb_ot_layout_table_find_script (face, table_tag, script_tag, script_index);

	internal override UInt32 hb_ot_layout_table_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		Native.hb_ot_layout_table_get_feature_tags (face, table_tag, start_offset, feature_count, feature_tags);

	internal override UInt32 hb_ot_layout_table_get_lookup_count (hb_face_t face, UInt32 table_tag) =>
		Native.hb_ot_layout_table_get_lookup_count (face, table_tag);

	internal override UInt32 hb_ot_layout_table_get_script_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* script_count, UInt32* script_tags) =>
		Native.hb_ot_layout_table_get_script_tags (face, table_tag, start_offset, script_count, script_tags);

	internal override bool hb_ot_layout_table_select_script (hb_face_t face, UInt32 table_tag, UInt32 script_count, UInt32* script_tags, UInt32* script_index, UInt32* chosen_script) =>
		Native.hb_ot_layout_table_select_script (face, table_tag, script_count, script_tags, script_index, chosen_script);

	internal override IntPtr hb_ot_tag_to_language (UInt32 tag) =>
		Native.hb_ot_tag_to_language (tag);

	internal override UInt32 hb_ot_tag_to_script (UInt32 tag) =>
		Native.hb_ot_tag_to_script (tag);

	internal override void hb_ot_tags_from_script_and_language (UInt32 script, IntPtr language, UInt32* script_count, UInt32* script_tags, UInt32* language_count, UInt32* language_tags) =>
		Native.hb_ot_tags_from_script_and_language (script, language, script_count, script_tags, language_count, language_tags);

	internal override void hb_ot_tags_to_script_and_language (UInt32 script_tag, UInt32 language_tag, UInt32* script, IntPtr* language) =>
		Native.hb_ot_tags_to_script_and_language (script_tag, language_tag, script, language);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_collect_features")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_collect_features (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t feature_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_collect_features_map")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_collect_features_map (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, hb_map_t feature_map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_collect_lookups")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_collect_lookups (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t lookup_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_feature_get_characters")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_feature_get_characters (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* char_count, UInt32* characters);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_feature_get_lookups")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_feature_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_feature_get_name_ids")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_feature_get_name_ids (hb_face_t face, UInt32 table_tag, UInt32 feature_index, OpenTypeNameId* label_id, OpenTypeNameId* tooltip_id, OpenTypeNameId* sample_id, UInt32* num_named_parameters, OpenTypeNameId* first_param_id);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_feature_with_variations_get_lookups")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_feature_with_variations_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 variations_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_attach_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_get_attach_points (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* point_count, UInt32* point_array);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_baseline")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_get_baseline (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_baseline2")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_get_baseline2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_baseline_with_fallback")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_get_baseline_with_fallback (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_baseline_with_fallback2")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_get_baseline_with_fallback2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_font_extents")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_get_font_extents (hb_font_t font, Direction direction, UInt32 script_tag, UInt32 language_tag, FontExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_font_extents2")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_get_font_extents2 (hb_font_t font, Direction direction, UInt32 script, IntPtr language, FontExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_glyph_class")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeLayoutGlyphClass hb_ot_layout_get_glyph_class (hb_face_t face, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_glyphs_in_class")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_get_glyphs_in_class (hb_face_t face, OpenTypeLayoutGlyphClass klass, hb_set_t glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_horizontal_baseline_tag_for_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeLayoutBaselineTag hb_ot_layout_get_horizontal_baseline_tag_for_script (UInt32 script);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_ligature_carets")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_get_ligature_carets (hb_font_t font, Direction direction, UInt32 glyph, UInt32 start_offset, UInt32* caret_count, Int32* caret_array);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_get_size_params")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_get_size_params (hb_face_t face, UInt32* design_size, UInt32* subfamily_id, OpenTypeNameId* subfamily_name_id, UInt32* range_start, UInt32* range_end);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_has_glyph_classes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_has_glyph_classes (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_has_positioning")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_has_positioning (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_has_substitution")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_has_substitution (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_language_find_feature")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_language_find_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 feature_tag, UInt32* feature_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_language_get_feature_indexes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_language_get_feature_indexes (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_language_get_feature_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_language_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_language_get_required_feature")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_language_get_required_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index, UInt32* feature_tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_language_get_required_feature_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_language_get_required_feature_index (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_collect_glyph_alternates")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_lookup_collect_glyph_alternates (hb_face_t face, UInt32 lookup_index, hb_map_t alternate_count, hb_map_t alternate_glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_collect_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_lookup_collect_glyphs (hb_face_t face, UInt32 table_tag, UInt32 lookup_index, hb_set_t glyphs_before, hb_set_t glyphs_input, hb_set_t glyphs_after, hb_set_t glyphs_output);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_get_glyph_alternates")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_lookup_get_glyph_alternates (hb_face_t face, UInt32 lookup_index, UInt32 glyph, UInt32 start_offset, UInt32* alternate_count, UInt32* alternate_glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_get_optical_bound")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_layout_lookup_get_optical_bound (hb_font_t font, UInt32 lookup_index, Direction direction, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_substitute_closure")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_lookup_substitute_closure (hb_face_t face, UInt32 lookup_index, hb_set_t glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookup_would_substitute")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_lookup_would_substitute (hb_face_t face, UInt32 lookup_index, UInt32* glyphs, UInt32 glyphs_length, [MarshalAs (UnmanagedType.I1)] bool zero_context);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_lookups_substitute_closure")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_layout_lookups_substitute_closure (hb_face_t face, hb_set_t lookups, hb_set_t glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_script_get_language_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_script_get_language_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 start_offset, UInt32* language_count, UInt32* language_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_script_select_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_script_select_language (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_script_select_language2")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_script_select_language2 (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index, UInt32* chosen_language);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_find_feature_variations")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_table_find_feature_variations (hb_face_t face, UInt32 table_tag, Int32* coords, UInt32 num_coords, UInt32* variations_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_find_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_table_find_script (hb_face_t face, UInt32 table_tag, UInt32 script_tag, UInt32* script_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_get_feature_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_table_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_get_lookup_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_table_get_lookup_count (hb_face_t face, UInt32 table_tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_get_script_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_layout_table_get_script_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* script_count, UInt32* script_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_layout_table_select_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_layout_table_select_script (hb_face_t face, UInt32 table_tag, UInt32 script_count, UInt32* script_tags, UInt32* script_index, UInt32* chosen_script);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_tag_to_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial IntPtr hb_ot_tag_to_language (UInt32 tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_tag_to_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_tag_to_script (UInt32 tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_tags_from_script_and_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_tags_from_script_and_language (UInt32 script, IntPtr language, UInt32* script_count, UInt32* script_tags, UInt32* language_count, UInt32* language_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_tags_to_script_and_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_tags_to_script_and_language (UInt32 script_tag, UInt32 language_tag, UInt32* script, IntPtr* language);
	}
}
