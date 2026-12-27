using System;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-layout_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_ot_layout_collect_features (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t feature_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_collect_features));

	internal virtual void hb_ot_layout_collect_features_map (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, hb_map_t feature_map) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_collect_features_map));

	internal virtual void hb_ot_layout_collect_lookups (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t lookup_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_collect_lookups));

	internal virtual UInt32 hb_ot_layout_feature_get_characters (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* char_count, UInt32* characters) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_feature_get_characters));

	internal virtual UInt32 hb_ot_layout_feature_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_feature_get_lookups));

	internal virtual bool hb_ot_layout_feature_get_name_ids (hb_face_t face, UInt32 table_tag, UInt32 feature_index, OpenTypeNameId* label_id, OpenTypeNameId* tooltip_id, OpenTypeNameId* sample_id, UInt32* num_named_parameters, OpenTypeNameId* first_param_id) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_feature_get_name_ids));

	internal virtual UInt32 hb_ot_layout_feature_with_variations_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 variations_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_feature_with_variations_get_lookups));

	internal virtual UInt32 hb_ot_layout_get_attach_points (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* point_count, UInt32* point_array) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_attach_points));

	internal virtual bool hb_ot_layout_get_baseline (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_baseline));

	internal virtual bool hb_ot_layout_get_baseline2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_baseline2));

	internal virtual void hb_ot_layout_get_baseline_with_fallback (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_baseline_with_fallback));

	internal virtual void hb_ot_layout_get_baseline_with_fallback2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_baseline_with_fallback2));

	internal virtual bool hb_ot_layout_get_font_extents (hb_font_t font, Direction direction, UInt32 script_tag, UInt32 language_tag, FontExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_font_extents));

	internal virtual bool hb_ot_layout_get_font_extents2 (hb_font_t font, Direction direction, UInt32 script, IntPtr language, FontExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_font_extents2));

	internal virtual OpenTypeLayoutGlyphClass hb_ot_layout_get_glyph_class (hb_face_t face, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_glyph_class));

	internal virtual void hb_ot_layout_get_glyphs_in_class (hb_face_t face, OpenTypeLayoutGlyphClass klass, hb_set_t glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_glyphs_in_class));

	internal virtual OpenTypeLayoutBaselineTag hb_ot_layout_get_horizontal_baseline_tag_for_script (UInt32 script) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_horizontal_baseline_tag_for_script));

	internal virtual UInt32 hb_ot_layout_get_ligature_carets (hb_font_t font, Direction direction, UInt32 glyph, UInt32 start_offset, UInt32* caret_count, Int32* caret_array) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_ligature_carets));

	internal virtual bool hb_ot_layout_get_size_params (hb_face_t face, UInt32* design_size, UInt32* subfamily_id, OpenTypeNameId* subfamily_name_id, UInt32* range_start, UInt32* range_end) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_get_size_params));

	internal virtual bool hb_ot_layout_has_glyph_classes (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_has_glyph_classes));

	internal virtual bool hb_ot_layout_has_positioning (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_has_positioning));

	internal virtual bool hb_ot_layout_has_substitution (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_has_substitution));

	internal virtual bool hb_ot_layout_language_find_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 feature_tag, UInt32* feature_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_language_find_feature));

	internal virtual UInt32 hb_ot_layout_language_get_feature_indexes (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_language_get_feature_indexes));

	internal virtual UInt32 hb_ot_layout_language_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_language_get_feature_tags));

	internal virtual bool hb_ot_layout_language_get_required_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index, UInt32* feature_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_language_get_required_feature));

	internal virtual bool hb_ot_layout_language_get_required_feature_index (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_language_get_required_feature_index));

	internal virtual bool hb_ot_layout_lookup_collect_glyph_alternates (hb_face_t face, UInt32 lookup_index, hb_map_t alternate_count, hb_map_t alternate_glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_collect_glyph_alternates));

	internal virtual void hb_ot_layout_lookup_collect_glyphs (hb_face_t face, UInt32 table_tag, UInt32 lookup_index, hb_set_t glyphs_before, hb_set_t glyphs_input, hb_set_t glyphs_after, hb_set_t glyphs_output) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_collect_glyphs));

	internal virtual UInt32 hb_ot_layout_lookup_get_glyph_alternates (hb_face_t face, UInt32 lookup_index, UInt32 glyph, UInt32 start_offset, UInt32* alternate_count, UInt32* alternate_glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_get_glyph_alternates));

	internal virtual Int32 hb_ot_layout_lookup_get_optical_bound (hb_font_t font, UInt32 lookup_index, Direction direction, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_get_optical_bound));

	internal virtual void hb_ot_layout_lookup_substitute_closure (hb_face_t face, UInt32 lookup_index, hb_set_t glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_substitute_closure));

	internal virtual bool hb_ot_layout_lookup_would_substitute (hb_face_t face, UInt32 lookup_index, UInt32* glyphs, UInt32 glyphs_length, bool zero_context) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookup_would_substitute));

	internal virtual void hb_ot_layout_lookups_substitute_closure (hb_face_t face, hb_set_t lookups, hb_set_t glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_lookups_substitute_closure));

	internal virtual UInt32 hb_ot_layout_script_get_language_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 start_offset, UInt32* language_count, UInt32* language_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_script_get_language_tags));

	internal virtual bool hb_ot_layout_script_select_language (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_script_select_language));

	internal virtual bool hb_ot_layout_script_select_language2 (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index, UInt32* chosen_language) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_script_select_language2));

	internal virtual bool hb_ot_layout_table_find_feature_variations (hb_face_t face, UInt32 table_tag, Int32* coords, UInt32 num_coords, UInt32* variations_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_find_feature_variations));

	internal virtual bool hb_ot_layout_table_find_script (hb_face_t face, UInt32 table_tag, UInt32 script_tag, UInt32* script_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_find_script));

	internal virtual UInt32 hb_ot_layout_table_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_get_feature_tags));

	internal virtual UInt32 hb_ot_layout_table_get_lookup_count (hb_face_t face, UInt32 table_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_get_lookup_count));

	internal virtual UInt32 hb_ot_layout_table_get_script_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* script_count, UInt32* script_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_get_script_tags));

	internal virtual bool hb_ot_layout_table_select_script (hb_face_t face, UInt32 table_tag, UInt32 script_count, UInt32* script_tags, UInt32* script_index, UInt32* chosen_script) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_layout_table_select_script));

	internal virtual IntPtr hb_ot_tag_to_language (UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_tag_to_language));

	internal virtual UInt32 hb_ot_tag_to_script (UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_tag_to_script));

	internal virtual void hb_ot_tags_from_script_and_language (UInt32 script, IntPtr language, UInt32* script_count, UInt32* script_tags, UInt32* language_count, UInt32* language_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_tags_from_script_and_language));

	internal virtual void hb_ot_tags_to_script_and_language (UInt32 script_tag, UInt32 language_tag, UInt32* script, IntPtr* language) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_tags_to_script_and_language));
}
