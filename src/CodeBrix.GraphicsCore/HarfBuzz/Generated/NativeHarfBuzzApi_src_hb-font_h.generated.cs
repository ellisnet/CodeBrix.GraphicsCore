using System;
using hb_face_t = System.IntPtr;
using hb_font_funcs_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-font_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_font_add_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_add_glyph_origin_for_direction));

	internal virtual void hb_font_changed (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_changed));

	internal virtual hb_font_t hb_font_create (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_font_create));

	internal virtual hb_font_t hb_font_create_sub_font (hb_font_t parent) =>
		throw NativeBackend.NotSupported (nameof (hb_font_create_sub_font));

	internal virtual void hb_font_destroy (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_destroy));

	internal virtual hb_font_funcs_t hb_font_funcs_create () =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_create));

	internal virtual void hb_font_funcs_destroy (hb_font_funcs_t ffuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_destroy));

	internal virtual hb_font_funcs_t hb_font_funcs_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_get_empty));

	internal virtual bool hb_font_funcs_is_immutable (hb_font_funcs_t ffuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_is_immutable));

	internal virtual void hb_font_funcs_make_immutable (hb_font_funcs_t ffuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_make_immutable));

	internal virtual hb_font_funcs_t hb_font_funcs_reference (hb_font_funcs_t ffuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_reference));

	internal virtual void hb_font_funcs_set_font_h_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_font_h_extents_func));

	internal virtual void hb_font_funcs_set_font_v_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_font_v_extents_func));

	internal virtual void hb_font_funcs_set_glyph_contour_point_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_contour_point_func));

	internal virtual void hb_font_funcs_set_glyph_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_extents_func));

	internal virtual void hb_font_funcs_set_glyph_from_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_from_name_func));

	internal virtual void hb_font_funcs_set_glyph_h_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_h_advance_func));

	internal virtual void hb_font_funcs_set_glyph_h_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_h_advances_func));

	internal virtual void hb_font_funcs_set_glyph_h_kerning_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_h_kerning_func));

	internal virtual void hb_font_funcs_set_glyph_h_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_h_origin_func));

	internal virtual void hb_font_funcs_set_glyph_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_name_func));

	internal virtual void hb_font_funcs_set_glyph_v_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_v_advance_func));

	internal virtual void hb_font_funcs_set_glyph_v_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_v_advances_func));

	internal virtual void hb_font_funcs_set_glyph_v_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_glyph_v_origin_func));

	internal virtual void hb_font_funcs_set_nominal_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_nominal_glyph_func));

	internal virtual void hb_font_funcs_set_nominal_glyphs_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_nominal_glyphs_func));

	internal virtual void hb_font_funcs_set_variation_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_funcs_set_variation_glyph_func));

	internal virtual hb_font_t hb_font_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_empty));

	internal virtual void hb_font_get_extents_for_direction (hb_font_t font, Direction direction, FontExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_extents_for_direction));

	internal virtual hb_face_t hb_font_get_face (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_face));

	internal virtual bool hb_font_get_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph));

	internal virtual void hb_font_get_glyph_advance_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_advance_for_direction));

	internal virtual void hb_font_get_glyph_advances_for_direction (hb_font_t font, Direction direction, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_advances_for_direction));

	internal virtual bool hb_font_get_glyph_contour_point (hb_font_t font, UInt32 glyph, UInt32 point_index, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_contour_point));

	internal virtual bool hb_font_get_glyph_contour_point_for_origin (hb_font_t font, UInt32 glyph, UInt32 point_index, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_contour_point_for_origin));

	internal virtual bool hb_font_get_glyph_extents (hb_font_t font, UInt32 glyph, GlyphExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_extents));

	internal virtual bool hb_font_get_glyph_extents_for_origin (hb_font_t font, UInt32 glyph, Direction direction, GlyphExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_extents_for_origin));

	internal virtual bool hb_font_get_glyph_from_name (hb_font_t font, String name, Int32 len, UInt32* glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_from_name));

	internal virtual Int32 hb_font_get_glyph_h_advance (hb_font_t font, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_h_advance));

	internal virtual void hb_font_get_glyph_h_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_h_advances));

	internal virtual Int32 hb_font_get_glyph_h_kerning (hb_font_t font, UInt32 left_glyph, UInt32 right_glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_h_kerning));

	internal virtual bool hb_font_get_glyph_h_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_h_origin));

	internal virtual bool hb_font_get_glyph_h_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_h_origins));

	internal virtual void hb_font_get_glyph_kerning_for_direction (hb_font_t font, UInt32 first_glyph, UInt32 second_glyph, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_kerning_for_direction));

	internal virtual bool hb_font_get_glyph_name (hb_font_t font, UInt32 glyph, void* name, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_name));

	internal virtual void hb_font_get_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_origin_for_direction));

	internal virtual Int32 hb_font_get_glyph_v_advance (hb_font_t font, UInt32 glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_v_advance));

	internal virtual void hb_font_get_glyph_v_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_v_advances));

	internal virtual bool hb_font_get_glyph_v_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_v_origin));

	internal virtual bool hb_font_get_glyph_v_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_glyph_v_origins));

	internal virtual bool hb_font_get_h_extents (hb_font_t font, FontExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_h_extents));

	internal virtual bool hb_font_get_nominal_glyph (hb_font_t font, UInt32 unicode, UInt32* glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_nominal_glyph));

	internal virtual UInt32 hb_font_get_nominal_glyphs (hb_font_t font, UInt32 count, UInt32* first_unicode, UInt32 unicode_stride, UInt32* first_glyph, UInt32 glyph_stride) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_nominal_glyphs));

	internal virtual hb_font_t hb_font_get_parent (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_parent));

	internal virtual void hb_font_get_ppem (hb_font_t font, UInt32* x_ppem, UInt32* y_ppem) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_ppem));

	internal virtual Single hb_font_get_ptem (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_ptem));

	internal virtual void hb_font_get_scale (hb_font_t font, Int32* x_scale, Int32* y_scale) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_scale));

	internal virtual UInt32 hb_font_get_serial (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_serial));

	internal virtual void hb_font_get_synthetic_bold (hb_font_t font, Single* x_embolden, Single* y_embolden, Boolean* in_place) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_synthetic_bold));

	internal virtual Single hb_font_get_synthetic_slant (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_synthetic_slant));

	internal virtual bool hb_font_get_v_extents (hb_font_t font, FontExtents* extents) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_v_extents));

	internal virtual Single* hb_font_get_var_coords_design (hb_font_t font, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_var_coords_design));

	internal virtual Int32* hb_font_get_var_coords_normalized (hb_font_t font, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_var_coords_normalized));

	internal virtual UInt32 hb_font_get_var_named_instance (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_var_named_instance));

	internal virtual bool hb_font_get_variation_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_get_variation_glyph));

	internal virtual bool hb_font_glyph_from_string (hb_font_t font, String s, Int32 len, UInt32* glyph) =>
		throw NativeBackend.NotSupported (nameof (hb_font_glyph_from_string));

	internal virtual void hb_font_glyph_to_string (hb_font_t font, UInt32 glyph, void* s, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_font_glyph_to_string));

	internal virtual bool hb_font_is_immutable (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_is_immutable));

	internal virtual bool hb_font_is_synthetic (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_is_synthetic));

	internal virtual void** hb_font_list_funcs () =>
		throw NativeBackend.NotSupported (nameof (hb_font_list_funcs));

	internal virtual void hb_font_make_immutable (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_make_immutable));

	internal virtual hb_font_t hb_font_reference (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_font_reference));

	internal virtual void hb_font_set_funcs (hb_font_t font, hb_font_funcs_t klass, void* font_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_funcs));

	internal virtual void hb_font_set_funcs_data (hb_font_t font, void* font_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_funcs_data));

	internal virtual bool hb_font_set_funcs_using (hb_font_t font, void* name) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_funcs_using));

	internal virtual void hb_font_set_parent (hb_font_t font, hb_font_t parent) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_parent));

	internal virtual void hb_font_set_ppem (hb_font_t font, UInt32 x_ppem, UInt32 y_ppem) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_ppem));

	internal virtual void hb_font_set_ptem (hb_font_t font, Single ptem) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_ptem));

	internal virtual void hb_font_set_scale (hb_font_t font, Int32 x_scale, Int32 y_scale) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_scale));

	internal virtual void hb_font_set_synthetic_bold (hb_font_t font, Single x_embolden, Single y_embolden, bool in_place) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_synthetic_bold));

	internal virtual void hb_font_set_synthetic_slant (hb_font_t font, Single slant) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_synthetic_slant));

	internal virtual void hb_font_set_var_coords_design (hb_font_t font, Single* coords, UInt32 coords_length) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_var_coords_design));

	internal virtual void hb_font_set_var_coords_normalized (hb_font_t font, Int32* coords, UInt32 coords_length) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_var_coords_normalized));

	internal virtual void hb_font_set_var_named_instance (hb_font_t font, UInt32 instance_index) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_var_named_instance));

	internal virtual void hb_font_set_variation (hb_font_t font, UInt32 tag, Single value) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_variation));

	internal virtual void hb_font_set_variations (hb_font_t font, Variation* variations, UInt32 variations_length) =>
		throw NativeBackend.NotSupported (nameof (hb_font_set_variations));

	internal virtual void hb_font_subtract_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		throw NativeBackend.NotSupported (nameof (hb_font_subtract_glyph_origin_for_direction));
}
