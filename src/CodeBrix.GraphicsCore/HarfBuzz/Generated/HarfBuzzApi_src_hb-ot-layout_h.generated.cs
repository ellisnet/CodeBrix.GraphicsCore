using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-layout.h

	// extern void hb_ot_layout_collect_features(hb_face_t* face, hb_tag_t table_tag, const hb_tag_t* scripts, const hb_tag_t* languages, const hb_tag_t* features, hb_set_t* feature_indexes)
	internal static void hb_ot_layout_collect_features (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t feature_indexes) =>
		Backend.hb_ot_layout_collect_features (NativeHandle.Live (face, "Face"), table_tag, scripts, languages, features, NativeHandle.Live (feature_indexes, "Set"));

	// extern void hb_ot_layout_collect_features_map(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, hb_map_t* feature_map)
	internal static void hb_ot_layout_collect_features_map (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, hb_map_t feature_map) =>
		Backend.hb_ot_layout_collect_features_map (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, NativeHandle.Live (feature_map, "Map"));

	// extern void hb_ot_layout_collect_lookups(hb_face_t* face, hb_tag_t table_tag, const hb_tag_t* scripts, const hb_tag_t* languages, const hb_tag_t* features, hb_set_t* lookup_indexes)
	internal static void hb_ot_layout_collect_lookups (hb_face_t face, UInt32 table_tag, UInt32* scripts, UInt32* languages, UInt32* features, hb_set_t lookup_indexes) =>
		Backend.hb_ot_layout_collect_lookups (NativeHandle.Live (face, "Face"), table_tag, scripts, languages, features, NativeHandle.Live (lookup_indexes, "Set"));

	// extern unsigned int hb_ot_layout_feature_get_characters(hb_face_t* face, hb_tag_t table_tag, unsigned int feature_index, unsigned int start_offset, unsigned int* char_count, hb_codepoint_t* characters)
	internal static UInt32 hb_ot_layout_feature_get_characters (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* char_count, UInt32* characters) =>
		Backend.hb_ot_layout_feature_get_characters (NativeHandle.Live (face, "Face"), table_tag, feature_index, start_offset, char_count, characters);

	// extern unsigned int hb_ot_layout_feature_get_lookups(hb_face_t* face, hb_tag_t table_tag, unsigned int feature_index, unsigned int start_offset, unsigned int* lookup_count, unsigned int* lookup_indexes)
	internal static UInt32 hb_ot_layout_feature_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		Backend.hb_ot_layout_feature_get_lookups (NativeHandle.Live (face, "Face"), table_tag, feature_index, start_offset, lookup_count, lookup_indexes);

	// extern hb_bool_t hb_ot_layout_feature_get_name_ids(hb_face_t* face, hb_tag_t table_tag, unsigned int feature_index, hb_ot_name_id_t* label_id, hb_ot_name_id_t* tooltip_id, hb_ot_name_id_t* sample_id, unsigned int* num_named_parameters, hb_ot_name_id_t* first_param_id)
	internal static bool hb_ot_layout_feature_get_name_ids (hb_face_t face, UInt32 table_tag, UInt32 feature_index, OpenTypeNameId* label_id, OpenTypeNameId* tooltip_id, OpenTypeNameId* sample_id, UInt32* num_named_parameters, OpenTypeNameId* first_param_id) =>
		Backend.hb_ot_layout_feature_get_name_ids (NativeHandle.Live (face, "Face"), table_tag, feature_index, label_id, tooltip_id, sample_id, num_named_parameters, first_param_id);

	// extern unsigned int hb_ot_layout_feature_with_variations_get_lookups(hb_face_t* face, hb_tag_t table_tag, unsigned int feature_index, unsigned int variations_index, unsigned int start_offset, unsigned int* lookup_count, unsigned int* lookup_indexes)
	internal static UInt32 hb_ot_layout_feature_with_variations_get_lookups (hb_face_t face, UInt32 table_tag, UInt32 feature_index, UInt32 variations_index, UInt32 start_offset, UInt32* lookup_count, UInt32* lookup_indexes) =>
		Backend.hb_ot_layout_feature_with_variations_get_lookups (NativeHandle.Live (face, "Face"), table_tag, feature_index, variations_index, start_offset, lookup_count, lookup_indexes);

	// extern unsigned int hb_ot_layout_get_attach_points(hb_face_t* face, hb_codepoint_t glyph, unsigned int start_offset, unsigned int* point_count, unsigned int* point_array)
	internal static UInt32 hb_ot_layout_get_attach_points (hb_face_t face, UInt32 glyph, UInt32 start_offset, UInt32* point_count, UInt32* point_array) =>
		Backend.hb_ot_layout_get_attach_points (NativeHandle.Live (face, "Face"), glyph, start_offset, point_count, point_array);

	// extern hb_bool_t hb_ot_layout_get_baseline(hb_font_t* font, hb_ot_layout_baseline_tag_t baseline_tag, hb_direction_t direction, hb_tag_t script_tag, hb_tag_t language_tag, hb_position_t* coord)
	internal static bool hb_ot_layout_get_baseline (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		Backend.hb_ot_layout_get_baseline (NativeHandle.Live (font, "Font"), baseline_tag, direction, script_tag, language_tag, coord);

	// extern hb_bool_t hb_ot_layout_get_baseline2(hb_font_t* font, hb_ot_layout_baseline_tag_t baseline_tag, hb_direction_t direction, hb_script_t script, hb_language_t language, hb_position_t* coord)
	internal static bool hb_ot_layout_get_baseline2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		Backend.hb_ot_layout_get_baseline2 (NativeHandle.Live (font, "Font"), baseline_tag, direction, script, language, coord);

	// extern void hb_ot_layout_get_baseline_with_fallback(hb_font_t* font, hb_ot_layout_baseline_tag_t baseline_tag, hb_direction_t direction, hb_tag_t script_tag, hb_tag_t language_tag, hb_position_t* coord)
	internal static void hb_ot_layout_get_baseline_with_fallback (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script_tag, UInt32 language_tag, Int32* coord) =>
		Backend.hb_ot_layout_get_baseline_with_fallback (NativeHandle.Live (font, "Font"), baseline_tag, direction, script_tag, language_tag, coord);

	// extern void hb_ot_layout_get_baseline_with_fallback2(hb_font_t* font, hb_ot_layout_baseline_tag_t baseline_tag, hb_direction_t direction, hb_script_t script, hb_language_t language, hb_position_t* coord)
	internal static void hb_ot_layout_get_baseline_with_fallback2 (hb_font_t font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, UInt32 script, IntPtr language, Int32* coord) =>
		Backend.hb_ot_layout_get_baseline_with_fallback2 (NativeHandle.Live (font, "Font"), baseline_tag, direction, script, language, coord);

	// extern hb_bool_t hb_ot_layout_get_font_extents(hb_font_t* font, hb_direction_t direction, hb_tag_t script_tag, hb_tag_t language_tag, hb_font_extents_t* extents)
	internal static bool hb_ot_layout_get_font_extents (hb_font_t font, Direction direction, UInt32 script_tag, UInt32 language_tag, FontExtents* extents) =>
		Backend.hb_ot_layout_get_font_extents (NativeHandle.Live (font, "Font"), direction, script_tag, language_tag, extents);

	// extern hb_bool_t hb_ot_layout_get_font_extents2(hb_font_t* font, hb_direction_t direction, hb_script_t script, hb_language_t language, hb_font_extents_t* extents)
	internal static bool hb_ot_layout_get_font_extents2 (hb_font_t font, Direction direction, UInt32 script, IntPtr language, FontExtents* extents) =>
		Backend.hb_ot_layout_get_font_extents2 (NativeHandle.Live (font, "Font"), direction, script, language, extents);

	// extern hb_ot_layout_glyph_class_t hb_ot_layout_get_glyph_class(hb_face_t* face, hb_codepoint_t glyph)
	internal static OpenTypeLayoutGlyphClass hb_ot_layout_get_glyph_class (hb_face_t face, UInt32 glyph) =>
		Backend.hb_ot_layout_get_glyph_class (NativeHandle.Live (face, "Face"), glyph);

	// extern void hb_ot_layout_get_glyphs_in_class(hb_face_t* face, hb_ot_layout_glyph_class_t klass, hb_set_t* glyphs)
	internal static void hb_ot_layout_get_glyphs_in_class (hb_face_t face, OpenTypeLayoutGlyphClass klass, hb_set_t glyphs) =>
		Backend.hb_ot_layout_get_glyphs_in_class (NativeHandle.Live (face, "Face"), klass, NativeHandle.Live (glyphs, "Set"));

	// extern hb_ot_layout_baseline_tag_t hb_ot_layout_get_horizontal_baseline_tag_for_script(hb_script_t script)
	internal static OpenTypeLayoutBaselineTag hb_ot_layout_get_horizontal_baseline_tag_for_script (UInt32 script) =>
		Backend.hb_ot_layout_get_horizontal_baseline_tag_for_script (script);

	// extern unsigned int hb_ot_layout_get_ligature_carets(hb_font_t* font, hb_direction_t direction, hb_codepoint_t glyph, unsigned int start_offset, unsigned int* caret_count, hb_position_t* caret_array)
	internal static UInt32 hb_ot_layout_get_ligature_carets (hb_font_t font, Direction direction, UInt32 glyph, UInt32 start_offset, UInt32* caret_count, Int32* caret_array) =>
		Backend.hb_ot_layout_get_ligature_carets (NativeHandle.Live (font, "Font"), direction, glyph, start_offset, caret_count, caret_array);

	// extern hb_bool_t hb_ot_layout_get_size_params(hb_face_t* face, unsigned int* design_size, unsigned int* subfamily_id, hb_ot_name_id_t* subfamily_name_id, unsigned int* range_start, unsigned int* range_end)
	internal static bool hb_ot_layout_get_size_params (hb_face_t face, UInt32* design_size, UInt32* subfamily_id, OpenTypeNameId* subfamily_name_id, UInt32* range_start, UInt32* range_end) =>
		Backend.hb_ot_layout_get_size_params (NativeHandle.Live (face, "Face"), design_size, subfamily_id, subfamily_name_id, range_start, range_end);

	// extern hb_bool_t hb_ot_layout_has_glyph_classes(hb_face_t* face)
	internal static bool hb_ot_layout_has_glyph_classes (hb_face_t face) =>
		Backend.hb_ot_layout_has_glyph_classes (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_layout_has_positioning(hb_face_t* face)
	internal static bool hb_ot_layout_has_positioning (hb_face_t face) =>
		Backend.hb_ot_layout_has_positioning (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_layout_has_substitution(hb_face_t* face)
	internal static bool hb_ot_layout_has_substitution (hb_face_t face) =>
		Backend.hb_ot_layout_has_substitution (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_ot_layout_language_find_feature(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, hb_tag_t feature_tag, unsigned int* feature_index)
	internal static bool hb_ot_layout_language_find_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 feature_tag, UInt32* feature_index) =>
		Backend.hb_ot_layout_language_find_feature (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, feature_tag, feature_index);

	// extern unsigned int hb_ot_layout_language_get_feature_indexes(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, unsigned int start_offset, unsigned int* feature_count, unsigned int* feature_indexes)
	internal static UInt32 hb_ot_layout_language_get_feature_indexes (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_indexes) =>
		Backend.hb_ot_layout_language_get_feature_indexes (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, start_offset, feature_count, feature_indexes);

	// extern unsigned int hb_ot_layout_language_get_feature_tags(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, unsigned int start_offset, unsigned int* feature_count, hb_tag_t* feature_tags)
	internal static UInt32 hb_ot_layout_language_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		Backend.hb_ot_layout_language_get_feature_tags (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, start_offset, feature_count, feature_tags);

	// extern hb_bool_t hb_ot_layout_language_get_required_feature(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, unsigned int* feature_index, hb_tag_t* feature_tag)
	internal static bool hb_ot_layout_language_get_required_feature (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index, UInt32* feature_tag) =>
		Backend.hb_ot_layout_language_get_required_feature (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, feature_index, feature_tag);

	// extern hb_bool_t hb_ot_layout_language_get_required_feature_index(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_index, unsigned int* feature_index)
	internal static bool hb_ot_layout_language_get_required_feature_index (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_index, UInt32* feature_index) =>
		Backend.hb_ot_layout_language_get_required_feature_index (NativeHandle.Live (face, "Face"), table_tag, script_index, language_index, feature_index);

	// extern hb_bool_t hb_ot_layout_lookup_collect_glyph_alternates(hb_face_t* face, unsigned int lookup_index, hb_map_t* alternate_count, hb_map_t* alternate_glyphs)
	internal static bool hb_ot_layout_lookup_collect_glyph_alternates (hb_face_t face, UInt32 lookup_index, hb_map_t alternate_count, hb_map_t alternate_glyphs) =>
		Backend.hb_ot_layout_lookup_collect_glyph_alternates (NativeHandle.Live (face, "Face"), lookup_index, NativeHandle.Live (alternate_count, "Map"), NativeHandle.Live (alternate_glyphs, "Map"));

	// extern void hb_ot_layout_lookup_collect_glyphs(hb_face_t* face, hb_tag_t table_tag, unsigned int lookup_index, hb_set_t* glyphs_before, hb_set_t* glyphs_input, hb_set_t* glyphs_after, hb_set_t* glyphs_output)
	internal static void hb_ot_layout_lookup_collect_glyphs (hb_face_t face, UInt32 table_tag, UInt32 lookup_index, hb_set_t glyphs_before, hb_set_t glyphs_input, hb_set_t glyphs_after, hb_set_t glyphs_output) =>
		Backend.hb_ot_layout_lookup_collect_glyphs (NativeHandle.Live (face, "Face"), table_tag, lookup_index, NativeHandle.Live (glyphs_before, "Set"), NativeHandle.Live (glyphs_input, "Set"), NativeHandle.Live (glyphs_after, "Set"), NativeHandle.Live (glyphs_output, "Set"));

	// extern unsigned int hb_ot_layout_lookup_get_glyph_alternates(hb_face_t* face, unsigned int lookup_index, hb_codepoint_t glyph, unsigned int start_offset, unsigned int* alternate_count, hb_codepoint_t* alternate_glyphs)
	internal static UInt32 hb_ot_layout_lookup_get_glyph_alternates (hb_face_t face, UInt32 lookup_index, UInt32 glyph, UInt32 start_offset, UInt32* alternate_count, UInt32* alternate_glyphs) =>
		Backend.hb_ot_layout_lookup_get_glyph_alternates (NativeHandle.Live (face, "Face"), lookup_index, glyph, start_offset, alternate_count, alternate_glyphs);

	// extern hb_position_t hb_ot_layout_lookup_get_optical_bound(hb_font_t* font, unsigned int lookup_index, hb_direction_t direction, hb_codepoint_t glyph)
	internal static Int32 hb_ot_layout_lookup_get_optical_bound (hb_font_t font, UInt32 lookup_index, Direction direction, UInt32 glyph) =>
		Backend.hb_ot_layout_lookup_get_optical_bound (NativeHandle.Live (font, "Font"), lookup_index, direction, glyph);

	// extern void hb_ot_layout_lookup_substitute_closure(hb_face_t* face, unsigned int lookup_index, hb_set_t* glyphs)
	internal static void hb_ot_layout_lookup_substitute_closure (hb_face_t face, UInt32 lookup_index, hb_set_t glyphs) =>
		Backend.hb_ot_layout_lookup_substitute_closure (NativeHandle.Live (face, "Face"), lookup_index, NativeHandle.Live (glyphs, "Set"));

	// extern hb_bool_t hb_ot_layout_lookup_would_substitute(hb_face_t* face, unsigned int lookup_index, const hb_codepoint_t* glyphs, unsigned int glyphs_length, hb_bool_t zero_context)
	internal static bool hb_ot_layout_lookup_would_substitute (hb_face_t face, UInt32 lookup_index, UInt32* glyphs, UInt32 glyphs_length, bool zero_context) =>
		Backend.hb_ot_layout_lookup_would_substitute (NativeHandle.Live (face, "Face"), lookup_index, glyphs, glyphs_length, zero_context);

	// extern void hb_ot_layout_lookups_substitute_closure(hb_face_t* face, const hb_set_t* lookups, hb_set_t* glyphs)
	internal static void hb_ot_layout_lookups_substitute_closure (hb_face_t face, hb_set_t lookups, hb_set_t glyphs) =>
		Backend.hb_ot_layout_lookups_substitute_closure (NativeHandle.Live (face, "Face"), NativeHandle.Live (lookups, "Set"), NativeHandle.Live (glyphs, "Set"));

	// extern unsigned int hb_ot_layout_script_get_language_tags(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int start_offset, unsigned int* language_count, hb_tag_t* language_tags)
	internal static UInt32 hb_ot_layout_script_get_language_tags (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 start_offset, UInt32* language_count, UInt32* language_tags) =>
		Backend.hb_ot_layout_script_get_language_tags (NativeHandle.Live (face, "Face"), table_tag, script_index, start_offset, language_count, language_tags);

	// extern hb_bool_t hb_ot_layout_script_select_language(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_count, const hb_tag_t* language_tags, unsigned int* language_index)
	internal static bool hb_ot_layout_script_select_language (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index) =>
		Backend.hb_ot_layout_script_select_language (NativeHandle.Live (face, "Face"), table_tag, script_index, language_count, language_tags, language_index);

	// extern hb_bool_t hb_ot_layout_script_select_language2(hb_face_t* face, hb_tag_t table_tag, unsigned int script_index, unsigned int language_count, const hb_tag_t* language_tags, unsigned int* language_index, hb_tag_t* chosen_language)
	internal static bool hb_ot_layout_script_select_language2 (hb_face_t face, UInt32 table_tag, UInt32 script_index, UInt32 language_count, UInt32* language_tags, UInt32* language_index, UInt32* chosen_language) =>
		Backend.hb_ot_layout_script_select_language2 (NativeHandle.Live (face, "Face"), table_tag, script_index, language_count, language_tags, language_index, chosen_language);

	// extern hb_bool_t hb_ot_layout_table_find_feature_variations(hb_face_t* face, hb_tag_t table_tag, const int* coords, unsigned int num_coords, unsigned int* variations_index)
	internal static bool hb_ot_layout_table_find_feature_variations (hb_face_t face, UInt32 table_tag, Int32* coords, UInt32 num_coords, UInt32* variations_index) =>
		Backend.hb_ot_layout_table_find_feature_variations (NativeHandle.Live (face, "Face"), table_tag, coords, num_coords, variations_index);

	// extern hb_bool_t hb_ot_layout_table_find_script(hb_face_t* face, hb_tag_t table_tag, hb_tag_t script_tag, unsigned int* script_index)
	internal static bool hb_ot_layout_table_find_script (hb_face_t face, UInt32 table_tag, UInt32 script_tag, UInt32* script_index) =>
		Backend.hb_ot_layout_table_find_script (NativeHandle.Live (face, "Face"), table_tag, script_tag, script_index);

	// extern unsigned int hb_ot_layout_table_get_feature_tags(hb_face_t* face, hb_tag_t table_tag, unsigned int start_offset, unsigned int* feature_count, hb_tag_t* feature_tags)
	internal static UInt32 hb_ot_layout_table_get_feature_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* feature_count, UInt32* feature_tags) =>
		Backend.hb_ot_layout_table_get_feature_tags (NativeHandle.Live (face, "Face"), table_tag, start_offset, feature_count, feature_tags);

	// extern unsigned int hb_ot_layout_table_get_lookup_count(hb_face_t* face, hb_tag_t table_tag)
	internal static UInt32 hb_ot_layout_table_get_lookup_count (hb_face_t face, UInt32 table_tag) =>
		Backend.hb_ot_layout_table_get_lookup_count (NativeHandle.Live (face, "Face"), table_tag);

	// extern unsigned int hb_ot_layout_table_get_script_tags(hb_face_t* face, hb_tag_t table_tag, unsigned int start_offset, unsigned int* script_count, hb_tag_t* script_tags)
	internal static UInt32 hb_ot_layout_table_get_script_tags (hb_face_t face, UInt32 table_tag, UInt32 start_offset, UInt32* script_count, UInt32* script_tags) =>
		Backend.hb_ot_layout_table_get_script_tags (NativeHandle.Live (face, "Face"), table_tag, start_offset, script_count, script_tags);

	// extern hb_bool_t hb_ot_layout_table_select_script(hb_face_t* face, hb_tag_t table_tag, unsigned int script_count, const hb_tag_t* script_tags, unsigned int* script_index, hb_tag_t* chosen_script)
	internal static bool hb_ot_layout_table_select_script (hb_face_t face, UInt32 table_tag, UInt32 script_count, UInt32* script_tags, UInt32* script_index, UInt32* chosen_script) =>
		Backend.hb_ot_layout_table_select_script (NativeHandle.Live (face, "Face"), table_tag, script_count, script_tags, script_index, chosen_script);

	// extern hb_language_t hb_ot_tag_to_language(hb_tag_t tag)
	internal static IntPtr hb_ot_tag_to_language (UInt32 tag) =>
		Backend.hb_ot_tag_to_language (tag);

	// extern hb_script_t hb_ot_tag_to_script(hb_tag_t tag)
	internal static UInt32 hb_ot_tag_to_script (UInt32 tag) =>
		Backend.hb_ot_tag_to_script (tag);

	// extern void hb_ot_tags_from_script_and_language(hb_script_t script, hb_language_t language, unsigned int* script_count, hb_tag_t* script_tags, unsigned int* language_count, hb_tag_t* language_tags)
	internal static void hb_ot_tags_from_script_and_language (UInt32 script, IntPtr language, UInt32* script_count, UInt32* script_tags, UInt32* language_count, UInt32* language_tags) =>
		Backend.hb_ot_tags_from_script_and_language (script, language, script_count, script_tags, language_count, language_tags);

	// extern void hb_ot_tags_to_script_and_language(hb_tag_t script_tag, hb_tag_t language_tag, hb_script_t* script, hb_language_t* language)
	internal static void hb_ot_tags_to_script_and_language (UInt32 script_tag, UInt32 language_tag, UInt32* script, IntPtr* language) =>
		Backend.hb_ot_tags_to_script_and_language (script_tag, language_tag, script, language);

	#endregion

}
