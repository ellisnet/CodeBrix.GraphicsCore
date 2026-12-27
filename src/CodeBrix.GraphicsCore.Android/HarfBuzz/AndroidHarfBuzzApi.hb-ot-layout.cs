using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_collect_features (IntPtr face, uint table_tag, uint* scripts, uint* languages, uint* features, IntPtr feature_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_collect_features_map (IntPtr face, uint table_tag, uint script_index, uint language_index, IntPtr feature_map) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_collect_lookups (IntPtr face, uint table_tag, uint* scripts, uint* languages, uint* features, IntPtr lookup_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_feature_get_characters (IntPtr face, uint table_tag, uint feature_index, uint start_offset, uint* char_count, uint* characters) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_feature_get_lookups (IntPtr face, uint table_tag, uint feature_index, uint start_offset, uint* lookup_count, uint* lookup_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_feature_get_name_ids (IntPtr face, uint table_tag, uint feature_index, OpenTypeNameId* label_id, OpenTypeNameId* tooltip_id, OpenTypeNameId* sample_id, uint* num_named_parameters, OpenTypeNameId* first_param_id) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_feature_with_variations_get_lookups (IntPtr face, uint table_tag, uint feature_index, uint variations_index, uint start_offset, uint* lookup_count, uint* lookup_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_get_attach_points (IntPtr face, uint glyph, uint start_offset, uint* point_count, uint* point_array) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_get_baseline (IntPtr font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, uint script_tag, uint language_tag, int* coord) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_get_baseline2 (IntPtr font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, uint script, IntPtr language, int* coord) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_get_baseline_with_fallback (IntPtr font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, uint script_tag, uint language_tag, int* coord) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_get_baseline_with_fallback2 (IntPtr font, OpenTypeLayoutBaselineTag baseline_tag, Direction direction, uint script, IntPtr language, int* coord) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_get_font_extents (IntPtr font, Direction direction, uint script_tag, uint language_tag, FontExtents* extents) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_get_font_extents2 (IntPtr font, Direction direction, uint script, IntPtr language, FontExtents* extents) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override OpenTypeLayoutGlyphClass hb_ot_layout_get_glyph_class (IntPtr face, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_get_glyphs_in_class (IntPtr face, OpenTypeLayoutGlyphClass klass, IntPtr glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override OpenTypeLayoutBaselineTag hb_ot_layout_get_horizontal_baseline_tag_for_script (uint script) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_get_ligature_carets (IntPtr font, Direction direction, uint glyph, uint start_offset, uint* caret_count, int* caret_array) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_get_size_params (IntPtr face, uint* design_size, uint* subfamily_id, OpenTypeNameId* subfamily_name_id, uint* range_start, uint* range_end) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_has_glyph_classes (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_has_positioning (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_has_substitution (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_language_find_feature (IntPtr face, uint table_tag, uint script_index, uint language_index, uint feature_tag, uint* feature_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_language_get_feature_indexes (IntPtr face, uint table_tag, uint script_index, uint language_index, uint start_offset, uint* feature_count, uint* feature_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_language_get_feature_tags (IntPtr face, uint table_tag, uint script_index, uint language_index, uint start_offset, uint* feature_count, uint* feature_tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_language_get_required_feature (IntPtr face, uint table_tag, uint script_index, uint language_index, uint* feature_index, uint* feature_tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_language_get_required_feature_index (IntPtr face, uint table_tag, uint script_index, uint language_index, uint* feature_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_lookup_collect_glyph_alternates (IntPtr face, uint lookup_index, IntPtr alternate_count, IntPtr alternate_glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_lookup_collect_glyphs (IntPtr face, uint table_tag, uint lookup_index, IntPtr glyphs_before, IntPtr glyphs_input, IntPtr glyphs_after, IntPtr glyphs_output) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_lookup_get_glyph_alternates (IntPtr face, uint lookup_index, uint glyph, uint start_offset, uint* alternate_count, uint* alternate_glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_layout_lookup_get_optical_bound (IntPtr font, uint lookup_index, Direction direction, uint glyph) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_lookup_substitute_closure (IntPtr face, uint lookup_index, IntPtr glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_lookup_would_substitute (IntPtr face, uint lookup_index, uint* glyphs, uint glyphs_length, bool zero_context) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_layout_lookups_substitute_closure (IntPtr face, IntPtr lookups, IntPtr glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_script_get_language_tags (IntPtr face, uint table_tag, uint script_index, uint start_offset, uint* language_count, uint* language_tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_script_select_language (IntPtr face, uint table_tag, uint script_index, uint language_count, uint* language_tags, uint* language_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_script_select_language2 (IntPtr face, uint table_tag, uint script_index, uint language_count, uint* language_tags, uint* language_index, uint* chosen_language) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_table_find_feature_variations (IntPtr face, uint table_tag, int* coords, uint num_coords, uint* variations_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_table_find_script (IntPtr face, uint table_tag, uint script_tag, uint* script_index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_table_get_feature_tags (IntPtr face, uint table_tag, uint start_offset, uint* feature_count, uint* feature_tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_table_get_lookup_count (IntPtr face, uint table_tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_layout_table_get_script_tags (IntPtr face, uint table_tag, uint start_offset, uint* script_count, uint* script_tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_ot_layout_table_select_script (IntPtr face, uint table_tag, uint script_count, uint* script_tags, uint* script_index, uint* chosen_script) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_ot_tag_to_language (uint tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_tag_to_script (uint tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_tags_from_script_and_language (uint script, IntPtr language, uint* script_count, uint* script_tags, uint* language_count, uint* language_tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_tags_to_script_and_language (uint script_tag, uint language_tag, uint* script, IntPtr* language) =>
		throw NotOnAndroid.Operation ();
}
