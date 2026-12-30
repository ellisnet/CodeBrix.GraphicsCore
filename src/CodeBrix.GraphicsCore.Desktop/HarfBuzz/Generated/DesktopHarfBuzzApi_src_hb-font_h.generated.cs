using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_face_t = System.IntPtr;
using hb_font_funcs_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-font_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void hb_font_add_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_add_glyph_origin_for_direction (font, glyph, direction, x, y);

	internal override void hb_font_changed (hb_font_t font) =>
		Native.hb_font_changed (font);

	internal override hb_font_t hb_font_create (hb_face_t face) =>
		Native.hb_font_create (face);

	internal override hb_font_t hb_font_create_sub_font (hb_font_t parent) =>
		Native.hb_font_create_sub_font (parent);

	internal override void hb_font_destroy (hb_font_t font) =>
		Native.hb_font_destroy (font);

	internal override hb_font_funcs_t hb_font_funcs_create () =>
		Native.hb_font_funcs_create ();

	internal override void hb_font_funcs_destroy (hb_font_funcs_t ffuncs) =>
		Native.hb_font_funcs_destroy (ffuncs);

	internal override hb_font_funcs_t hb_font_funcs_get_empty () =>
		Native.hb_font_funcs_get_empty ();

	internal override bool hb_font_funcs_is_immutable (hb_font_funcs_t ffuncs) =>
		Native.hb_font_funcs_is_immutable (ffuncs);

	internal override void hb_font_funcs_make_immutable (hb_font_funcs_t ffuncs) =>
		Native.hb_font_funcs_make_immutable (ffuncs);

	internal override hb_font_funcs_t hb_font_funcs_reference (hb_font_funcs_t ffuncs) =>
		Native.hb_font_funcs_reference (ffuncs);

	internal override void hb_font_funcs_set_font_h_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_font_h_extents_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_font_v_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_font_v_extents_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_contour_point_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_contour_point_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_extents_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_from_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_from_name_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_h_advance_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_h_advances_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_kerning_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_h_kerning_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_h_origin_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_name_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_v_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_v_advance_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_v_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_v_advances_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_v_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_glyph_v_origin_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_nominal_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_nominal_glyph_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_nominal_glyphs_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_nominal_glyphs_func (ffuncs, func, user_data, destroy);

	internal override void hb_font_funcs_set_variation_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_font_funcs_set_variation_glyph_func (ffuncs, func, user_data, destroy);

	internal override hb_font_t hb_font_get_empty () =>
		Native.hb_font_get_empty ();

	internal override void hb_font_get_extents_for_direction (hb_font_t font, Direction direction, FontExtents* extents) =>
		Native.hb_font_get_extents_for_direction (font, direction, extents);

	internal override hb_face_t hb_font_get_face (hb_font_t font) =>
		Native.hb_font_get_face (font);

	internal override bool hb_font_get_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		Native.hb_font_get_glyph (font, unicode, variation_selector, glyph);

	internal override void hb_font_get_glyph_advance_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_advance_for_direction (font, glyph, direction, x, y);

	internal override void hb_font_get_glyph_advances_for_direction (hb_font_t font, Direction direction, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Native.hb_font_get_glyph_advances_for_direction (font, direction, count, first_glyph, glyph_stride, first_advance, advance_stride);

	internal override bool hb_font_get_glyph_contour_point (hb_font_t font, UInt32 glyph, UInt32 point_index, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_contour_point (font, glyph, point_index, x, y);

	internal override bool hb_font_get_glyph_contour_point_for_origin (hb_font_t font, UInt32 glyph, UInt32 point_index, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_contour_point_for_origin (font, glyph, point_index, direction, x, y);

	internal override bool hb_font_get_glyph_extents (hb_font_t font, UInt32 glyph, GlyphExtents* extents) =>
		Native.hb_font_get_glyph_extents (font, glyph, extents);

	internal override bool hb_font_get_glyph_extents_for_origin (hb_font_t font, UInt32 glyph, Direction direction, GlyphExtents* extents) =>
		Native.hb_font_get_glyph_extents_for_origin (font, glyph, direction, extents);

	internal override bool hb_font_get_glyph_from_name (hb_font_t font, String name, Int32 len, UInt32* glyph) =>
		Native.hb_font_get_glyph_from_name (font, name, len, glyph);

	internal override Int32 hb_font_get_glyph_h_advance (hb_font_t font, UInt32 glyph) =>
		Native.hb_font_get_glyph_h_advance (font, glyph);

	internal override void hb_font_get_glyph_h_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Native.hb_font_get_glyph_h_advances (font, count, first_glyph, glyph_stride, first_advance, advance_stride);

	internal override Int32 hb_font_get_glyph_h_kerning (hb_font_t font, UInt32 left_glyph, UInt32 right_glyph) =>
		Native.hb_font_get_glyph_h_kerning (font, left_glyph, right_glyph);

	internal override bool hb_font_get_glyph_h_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_h_origin (font, glyph, x, y);

	internal override bool hb_font_get_glyph_h_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		Native.hb_font_get_glyph_h_origins (font, count, first_glyph, glyph_stride, first_x, x_stride, first_y, y_stride);

	internal override void hb_font_get_glyph_kerning_for_direction (hb_font_t font, UInt32 first_glyph, UInt32 second_glyph, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_kerning_for_direction (font, first_glyph, second_glyph, direction, x, y);

	internal override bool hb_font_get_glyph_name (hb_font_t font, UInt32 glyph, void* name, UInt32 size) =>
		Native.hb_font_get_glyph_name (font, glyph, name, size);

	internal override void hb_font_get_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_origin_for_direction (font, glyph, direction, x, y);

	internal override Int32 hb_font_get_glyph_v_advance (hb_font_t font, UInt32 glyph) =>
		Native.hb_font_get_glyph_v_advance (font, glyph);

	internal override void hb_font_get_glyph_v_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Native.hb_font_get_glyph_v_advances (font, count, first_glyph, glyph_stride, first_advance, advance_stride);

	internal override bool hb_font_get_glyph_v_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		Native.hb_font_get_glyph_v_origin (font, glyph, x, y);

	internal override bool hb_font_get_glyph_v_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		Native.hb_font_get_glyph_v_origins (font, count, first_glyph, glyph_stride, first_x, x_stride, first_y, y_stride);

	internal override bool hb_font_get_h_extents (hb_font_t font, FontExtents* extents) =>
		Native.hb_font_get_h_extents (font, extents);

	internal override bool hb_font_get_nominal_glyph (hb_font_t font, UInt32 unicode, UInt32* glyph) =>
		Native.hb_font_get_nominal_glyph (font, unicode, glyph);

	internal override UInt32 hb_font_get_nominal_glyphs (hb_font_t font, UInt32 count, UInt32* first_unicode, UInt32 unicode_stride, UInt32* first_glyph, UInt32 glyph_stride) =>
		Native.hb_font_get_nominal_glyphs (font, count, first_unicode, unicode_stride, first_glyph, glyph_stride);

	internal override hb_font_t hb_font_get_parent (hb_font_t font) =>
		Native.hb_font_get_parent (font);

	internal override void hb_font_get_ppem (hb_font_t font, UInt32* x_ppem, UInt32* y_ppem) =>
		Native.hb_font_get_ppem (font, x_ppem, y_ppem);

	internal override Single hb_font_get_ptem (hb_font_t font) =>
		Native.hb_font_get_ptem (font);

	internal override void hb_font_get_scale (hb_font_t font, Int32* x_scale, Int32* y_scale) =>
		Native.hb_font_get_scale (font, x_scale, y_scale);

	internal override UInt32 hb_font_get_serial (hb_font_t font) =>
		Native.hb_font_get_serial (font);

	internal override void hb_font_get_synthetic_bold (hb_font_t font, Single* x_embolden, Single* y_embolden, Boolean* in_place) =>
		Native.hb_font_get_synthetic_bold (font, x_embolden, y_embolden, in_place);

	internal override Single hb_font_get_synthetic_slant (hb_font_t font) =>
		Native.hb_font_get_synthetic_slant (font);

	internal override bool hb_font_get_v_extents (hb_font_t font, FontExtents* extents) =>
		Native.hb_font_get_v_extents (font, extents);

	internal override Single* hb_font_get_var_coords_design (hb_font_t font, UInt32* length) =>
		Native.hb_font_get_var_coords_design (font, length);

	internal override Int32* hb_font_get_var_coords_normalized (hb_font_t font, UInt32* length) =>
		Native.hb_font_get_var_coords_normalized (font, length);

	internal override UInt32 hb_font_get_var_named_instance (hb_font_t font) =>
		Native.hb_font_get_var_named_instance (font);

	internal override bool hb_font_get_variation_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		Native.hb_font_get_variation_glyph (font, unicode, variation_selector, glyph);

	internal override bool hb_font_glyph_from_string (hb_font_t font, String s, Int32 len, UInt32* glyph) =>
		Native.hb_font_glyph_from_string (font, s, len, glyph);

	internal override void hb_font_glyph_to_string (hb_font_t font, UInt32 glyph, void* s, UInt32 size) =>
		Native.hb_font_glyph_to_string (font, glyph, s, size);

	internal override bool hb_font_is_immutable (hb_font_t font) =>
		Native.hb_font_is_immutable (font);

	internal override bool hb_font_is_synthetic (hb_font_t font) =>
		Native.hb_font_is_synthetic (font);

	internal override void** hb_font_list_funcs () =>
		Native.hb_font_list_funcs ();

	internal override void hb_font_make_immutable (hb_font_t font) =>
		Native.hb_font_make_immutable (font);

	internal override hb_font_t hb_font_reference (hb_font_t font) =>
		Native.hb_font_reference (font);

	internal override void hb_font_set_funcs (hb_font_t font, hb_font_funcs_t klass, void* font_data, void* destroy) =>
		Native.hb_font_set_funcs (font, klass, font_data, destroy);

	internal override void hb_font_set_funcs_data (hb_font_t font, void* font_data, void* destroy) =>
		Native.hb_font_set_funcs_data (font, font_data, destroy);

	internal override bool hb_font_set_funcs_using (hb_font_t font, void* name) =>
		Native.hb_font_set_funcs_using (font, name);

	internal override void hb_font_set_parent (hb_font_t font, hb_font_t parent) =>
		Native.hb_font_set_parent (font, parent);

	internal override void hb_font_set_ppem (hb_font_t font, UInt32 x_ppem, UInt32 y_ppem) =>
		Native.hb_font_set_ppem (font, x_ppem, y_ppem);

	internal override void hb_font_set_ptem (hb_font_t font, Single ptem) =>
		Native.hb_font_set_ptem (font, ptem);

	internal override void hb_font_set_scale (hb_font_t font, Int32 x_scale, Int32 y_scale) =>
		Native.hb_font_set_scale (font, x_scale, y_scale);

	internal override void hb_font_set_synthetic_bold (hb_font_t font, Single x_embolden, Single y_embolden, bool in_place) =>
		Native.hb_font_set_synthetic_bold (font, x_embolden, y_embolden, in_place);

	internal override void hb_font_set_synthetic_slant (hb_font_t font, Single slant) =>
		Native.hb_font_set_synthetic_slant (font, slant);

	internal override void hb_font_set_var_coords_design (hb_font_t font, Single* coords, UInt32 coords_length) =>
		Native.hb_font_set_var_coords_design (font, coords, coords_length);

	internal override void hb_font_set_var_coords_normalized (hb_font_t font, Int32* coords, UInt32 coords_length) =>
		Native.hb_font_set_var_coords_normalized (font, coords, coords_length);

	internal override void hb_font_set_var_named_instance (hb_font_t font, UInt32 instance_index) =>
		Native.hb_font_set_var_named_instance (font, instance_index);

	internal override void hb_font_set_variation (hb_font_t font, UInt32 tag, Single value) =>
		Native.hb_font_set_variation (font, tag, value);

	internal override void hb_font_set_variations (hb_font_t font, Variation* variations, UInt32 variations_length) =>
		Native.hb_font_set_variations (font, variations, variations_length);

	internal override void hb_font_subtract_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Native.hb_font_subtract_glyph_origin_for_direction (font, glyph, direction, x, y);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_add_glyph_origin_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_add_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_changed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_changed (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_t hb_font_create (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_create_sub_font")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_t hb_font_create_sub_font (hb_font_t parent);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_destroy (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_funcs_t hb_font_funcs_create ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_destroy (hb_font_funcs_t ffuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_funcs_t hb_font_funcs_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_funcs_is_immutable (hb_font_funcs_t ffuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_make_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_make_immutable (hb_font_funcs_t ffuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_funcs_t hb_font_funcs_reference (hb_font_funcs_t ffuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_font_h_extents_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_font_h_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_font_v_extents_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_font_v_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_contour_point_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_contour_point_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_extents_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_from_name_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_from_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_advance_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_h_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_advances_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_h_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_kerning_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_h_kerning_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_origin_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_h_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_name_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_advance_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_v_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_advances_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_v_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_origin_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_glyph_v_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_nominal_glyph_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_nominal_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_nominal_glyphs_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_nominal_glyphs_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_variation_glyph_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_funcs_set_variation_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_t hb_font_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_extents_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_extents_for_direction (hb_font_t font, Direction direction, FontExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_face")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_font_get_face (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_advance_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_advance_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_advances_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_advances_for_direction (hb_font_t font, Direction direction, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_contour_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_contour_point (hb_font_t font, UInt32 glyph, UInt32 point_index, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_contour_point_for_origin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_contour_point_for_origin (hb_font_t font, UInt32 glyph, UInt32 point_index, Direction direction, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_extents")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_extents (hb_font_t font, UInt32 glyph, GlyphExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_extents_for_origin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_extents_for_origin (hb_font_t font, UInt32 glyph, Direction direction, GlyphExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_from_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_from_name (hb_font_t font, [MarshalAs (UnmanagedType.LPUTF8Str)] String name, Int32 len, UInt32* glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_advance")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_font_get_glyph_h_advance (hb_font_t font, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_advances")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_h_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_kerning")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_font_get_glyph_h_kerning (hb_font_t font, UInt32 left_glyph, UInt32 right_glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_origin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_h_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_origins")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_h_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_kerning_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_kerning_for_direction (hb_font_t font, UInt32 first_glyph, UInt32 second_glyph, Direction direction, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_name (hb_font_t font, UInt32 glyph, /* char */ void* name, UInt32 size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_origin_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_advance")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_font_get_glyph_v_advance (hb_font_t font, UInt32 glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_advances")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_glyph_v_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_origin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_v_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_origins")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_glyph_v_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_h_extents")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_h_extents (hb_font_t font, FontExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_nominal_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_nominal_glyph (hb_font_t font, UInt32 unicode, UInt32* glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_nominal_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_font_get_nominal_glyphs (hb_font_t font, UInt32 count, UInt32* first_unicode, UInt32 unicode_stride, UInt32* first_glyph, UInt32 glyph_stride);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_parent")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_t hb_font_get_parent (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_ppem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_ppem (hb_font_t font, UInt32* x_ppem, UInt32* y_ppem);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_ptem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single hb_font_get_ptem (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_scale")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_scale (hb_font_t font, Int32* x_scale, Int32* y_scale);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_serial")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_font_get_serial (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_synthetic_bold")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_get_synthetic_bold (hb_font_t font, Single* x_embolden, Single* y_embolden, Boolean* in_place);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_synthetic_slant")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single hb_font_get_synthetic_slant (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_v_extents")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_v_extents (hb_font_t font, FontExtents* extents);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_coords_design")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single* hb_font_get_var_coords_design (hb_font_t font, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_coords_normalized")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32* hb_font_get_var_coords_normalized (hb_font_t font, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_named_instance")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_font_get_var_named_instance (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_variation_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_get_variation_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_glyph_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_glyph_from_string (hb_font_t font, [MarshalAs (UnmanagedType.LPUTF8Str)] String s, Int32 len, UInt32* glyph);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_glyph_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_glyph_to_string (hb_font_t font, UInt32 glyph, /* char */ void* s, UInt32 size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_is_immutable (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_is_synthetic")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_is_synthetic (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_list_funcs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void** hb_font_list_funcs ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_make_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_make_immutable (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_font_t hb_font_reference (hb_font_t font);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_funcs (hb_font_t font, hb_font_funcs_t klass, void* font_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_funcs_data (hb_font_t font, void* font_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs_using")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_font_set_funcs_using (hb_font_t font, /* char */ void* name);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_parent")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_parent (hb_font_t font, hb_font_t parent);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_ppem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_ppem (hb_font_t font, UInt32 x_ppem, UInt32 y_ppem);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_ptem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_ptem (hb_font_t font, Single ptem);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_scale")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_scale (hb_font_t font, Int32 x_scale, Int32 y_scale);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_synthetic_bold")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_synthetic_bold (hb_font_t font, Single x_embolden, Single y_embolden, [MarshalAs (UnmanagedType.I1)] bool in_place);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_synthetic_slant")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_synthetic_slant (hb_font_t font, Single slant);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_coords_design")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_var_coords_design (hb_font_t font, Single* coords, UInt32 coords_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_coords_normalized")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_var_coords_normalized (hb_font_t font, Int32* coords, UInt32 coords_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_named_instance")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_var_named_instance (hb_font_t font, UInt32 instance_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_variation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_variation (hb_font_t font, UInt32 tag, Single value);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_variations")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_set_variations (hb_font_t font, Variation* variations, UInt32 variations_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_subtract_glyph_origin_for_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_font_subtract_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);
	}
}
