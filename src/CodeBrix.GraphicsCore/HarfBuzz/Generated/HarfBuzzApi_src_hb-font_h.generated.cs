using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;
using hb_font_funcs_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-font.h

	// extern void hb_font_add_glyph_origin_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static void hb_font_add_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_add_glyph_origin_for_direction (NativeHandle.Live (font, "Font"), glyph, direction, x, y);

	// extern void hb_font_changed(hb_font_t* font)
	internal static void hb_font_changed (hb_font_t font) =>
		Backend.hb_font_changed (NativeHandle.Live (font, "Font"));

	// extern hb_font_t* hb_font_create(hb_face_t* face)
	internal static hb_font_t hb_font_create (hb_face_t face) =>
		Backend.hb_font_create (face);

	// extern hb_font_t* hb_font_create_sub_font(hb_font_t* parent)
	internal static hb_font_t hb_font_create_sub_font (hb_font_t parent) =>
		Backend.hb_font_create_sub_font (NativeHandle.Live (parent, "Font"));

	// extern void hb_font_destroy(hb_font_t* font)
	internal static void hb_font_destroy (hb_font_t font) =>
		Backend.hb_font_destroy (font);

	// extern hb_font_funcs_t* hb_font_funcs_create()
	internal static hb_font_funcs_t hb_font_funcs_create () =>
		Backend.hb_font_funcs_create ();

	// extern void hb_font_funcs_destroy(hb_font_funcs_t* ffuncs)
	internal static void hb_font_funcs_destroy (hb_font_funcs_t ffuncs) =>
		Backend.hb_font_funcs_destroy (ffuncs);

	// extern hb_font_funcs_t* hb_font_funcs_get_empty()
	internal static hb_font_funcs_t hb_font_funcs_get_empty () =>
		Backend.hb_font_funcs_get_empty ();

	// extern hb_bool_t hb_font_funcs_is_immutable(hb_font_funcs_t* ffuncs)
	internal static bool hb_font_funcs_is_immutable (hb_font_funcs_t ffuncs) =>
		Backend.hb_font_funcs_is_immutable (NativeHandle.Live (ffuncs, "FontFunctions"));

	// extern void hb_font_funcs_make_immutable(hb_font_funcs_t* ffuncs)
	internal static void hb_font_funcs_make_immutable (hb_font_funcs_t ffuncs) =>
		Backend.hb_font_funcs_make_immutable (NativeHandle.Live (ffuncs, "FontFunctions"));

	// extern hb_font_funcs_t* hb_font_funcs_reference(hb_font_funcs_t* ffuncs)
	internal static hb_font_funcs_t hb_font_funcs_reference (hb_font_funcs_t ffuncs) =>
		Backend.hb_font_funcs_reference (ffuncs);

	// extern void hb_font_funcs_set_font_h_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_font_h_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_font_h_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_font_h_extents_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_font_v_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_font_v_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_font_v_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_font_v_extents_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_contour_point_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_contour_point_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_contour_point_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_contour_point_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_extents_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_from_name_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_from_name_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_from_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_from_name_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_h_advance_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_advance_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_h_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_h_advance_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_h_advances_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_advances_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_h_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_h_advances_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_h_kerning_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_kerning_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_h_kerning_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_h_kerning_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_h_origin_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_origin_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_h_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_h_origin_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_name_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_name_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_name_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_v_advance_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_advance_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_v_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_v_advance_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_v_advances_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_advances_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_v_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_v_advances_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_glyph_v_origin_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_origin_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_glyph_v_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_glyph_v_origin_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_nominal_glyph_func(hb_font_funcs_t* ffuncs, hb_font_get_nominal_glyph_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_nominal_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_nominal_glyph_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_nominal_glyphs_func(hb_font_funcs_t* ffuncs, hb_font_get_nominal_glyphs_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_nominal_glyphs_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_nominal_glyphs_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern void hb_font_funcs_set_variation_glyph_func(hb_font_funcs_t* ffuncs, hb_font_get_variation_glyph_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_font_funcs_set_variation_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_font_funcs_set_variation_glyph_func (NativeHandle.Live (ffuncs, "FontFunctions"), func, user_data, destroy);

	// extern hb_font_t* hb_font_get_empty()
	internal static hb_font_t hb_font_get_empty () =>
		Backend.hb_font_get_empty ();

	// extern void hb_font_get_extents_for_direction(hb_font_t* font, hb_direction_t direction, hb_font_extents_t* extents)
	internal static void hb_font_get_extents_for_direction (hb_font_t font, Direction direction, FontExtents* extents) =>
		Backend.hb_font_get_extents_for_direction (NativeHandle.Live (font, "Font"), direction, extents);

	// extern hb_face_t* hb_font_get_face(hb_font_t* font)
	internal static hb_face_t hb_font_get_face (hb_font_t font) =>
		Backend.hb_font_get_face (NativeHandle.Live (font, "Font"));

	// extern hb_bool_t hb_font_get_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t variation_selector, hb_codepoint_t* glyph)
	internal static bool hb_font_get_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		Backend.hb_font_get_glyph (NativeHandle.Live (font, "Font"), unicode, variation_selector, glyph);

	// extern void hb_font_get_glyph_advance_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static void hb_font_get_glyph_advance_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_advance_for_direction (NativeHandle.Live (font, "Font"), glyph, direction, x, y);

	// extern void hb_font_get_glyph_advances_for_direction(hb_font_t* font, hb_direction_t direction, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	internal static void hb_font_get_glyph_advances_for_direction (hb_font_t font, Direction direction, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Backend.hb_font_get_glyph_advances_for_direction (NativeHandle.Live (font, "Font"), direction, count, first_glyph, glyph_stride, first_advance, advance_stride);

	// extern hb_bool_t hb_font_get_glyph_contour_point(hb_font_t* font, hb_codepoint_t glyph, unsigned int point_index, hb_position_t* x, hb_position_t* y)
	internal static bool hb_font_get_glyph_contour_point (hb_font_t font, UInt32 glyph, UInt32 point_index, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_contour_point (NativeHandle.Live (font, "Font"), glyph, point_index, x, y);

	// extern hb_bool_t hb_font_get_glyph_contour_point_for_origin(hb_font_t* font, hb_codepoint_t glyph, unsigned int point_index, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static bool hb_font_get_glyph_contour_point_for_origin (hb_font_t font, UInt32 glyph, UInt32 point_index, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_contour_point_for_origin (NativeHandle.Live (font, "Font"), glyph, point_index, direction, x, y);

	// extern hb_bool_t hb_font_get_glyph_extents(hb_font_t* font, hb_codepoint_t glyph, hb_glyph_extents_t* extents)
	internal static bool hb_font_get_glyph_extents (hb_font_t font, UInt32 glyph, GlyphExtents* extents) =>
		Backend.hb_font_get_glyph_extents (NativeHandle.Live (font, "Font"), glyph, extents);

	// extern hb_bool_t hb_font_get_glyph_extents_for_origin(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_glyph_extents_t* extents)
	internal static bool hb_font_get_glyph_extents_for_origin (hb_font_t font, UInt32 glyph, Direction direction, GlyphExtents* extents) =>
		Backend.hb_font_get_glyph_extents_for_origin (NativeHandle.Live (font, "Font"), glyph, direction, extents);

	// extern hb_bool_t hb_font_get_glyph_from_name(hb_font_t* font, const char* name, int len, hb_codepoint_t* glyph)
	internal static bool hb_font_get_glyph_from_name (hb_font_t font, String name, Int32 len, UInt32* glyph) =>
		Backend.hb_font_get_glyph_from_name (NativeHandle.Live (font, "Font"), name, len, glyph);

	// extern hb_position_t hb_font_get_glyph_h_advance(hb_font_t* font, hb_codepoint_t glyph)
	internal static Int32 hb_font_get_glyph_h_advance (hb_font_t font, UInt32 glyph) =>
		Backend.hb_font_get_glyph_h_advance (NativeHandle.Live (font, "Font"), glyph);

	// extern void hb_font_get_glyph_h_advances(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	internal static void hb_font_get_glyph_h_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Backend.hb_font_get_glyph_h_advances (NativeHandle.Live (font, "Font"), count, first_glyph, glyph_stride, first_advance, advance_stride);

	// extern hb_position_t hb_font_get_glyph_h_kerning(hb_font_t* font, hb_codepoint_t left_glyph, hb_codepoint_t right_glyph)
	internal static Int32 hb_font_get_glyph_h_kerning (hb_font_t font, UInt32 left_glyph, UInt32 right_glyph) =>
		Backend.hb_font_get_glyph_h_kerning (NativeHandle.Live (font, "Font"), left_glyph, right_glyph);

	// extern hb_bool_t hb_font_get_glyph_h_origin(hb_font_t* font, hb_codepoint_t glyph, hb_position_t* x, hb_position_t* y)
	internal static bool hb_font_get_glyph_h_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_h_origin (NativeHandle.Live (font, "Font"), glyph, x, y);

	// extern hb_bool_t hb_font_get_glyph_h_origins(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_x, unsigned int x_stride, hb_position_t* first_y, unsigned int y_stride)
	internal static bool hb_font_get_glyph_h_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		Backend.hb_font_get_glyph_h_origins (NativeHandle.Live (font, "Font"), count, first_glyph, glyph_stride, first_x, x_stride, first_y, y_stride);

	// extern void hb_font_get_glyph_kerning_for_direction(hb_font_t* font, hb_codepoint_t first_glyph, hb_codepoint_t second_glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static void hb_font_get_glyph_kerning_for_direction (hb_font_t font, UInt32 first_glyph, UInt32 second_glyph, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_kerning_for_direction (NativeHandle.Live (font, "Font"), first_glyph, second_glyph, direction, x, y);

	// extern hb_bool_t hb_font_get_glyph_name(hb_font_t* font, hb_codepoint_t glyph, char* name, unsigned int size)
	internal static bool hb_font_get_glyph_name (hb_font_t font, UInt32 glyph, void* name, UInt32 size) =>
		Backend.hb_font_get_glyph_name (NativeHandle.Live (font, "Font"), glyph, name, size);

	// extern void hb_font_get_glyph_origin_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static void hb_font_get_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_origin_for_direction (NativeHandle.Live (font, "Font"), glyph, direction, x, y);

	// extern hb_position_t hb_font_get_glyph_v_advance(hb_font_t* font, hb_codepoint_t glyph)
	internal static Int32 hb_font_get_glyph_v_advance (hb_font_t font, UInt32 glyph) =>
		Backend.hb_font_get_glyph_v_advance (NativeHandle.Live (font, "Font"), glyph);

	// extern void hb_font_get_glyph_v_advances(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	internal static void hb_font_get_glyph_v_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride) =>
		Backend.hb_font_get_glyph_v_advances (NativeHandle.Live (font, "Font"), count, first_glyph, glyph_stride, first_advance, advance_stride);

	// extern hb_bool_t hb_font_get_glyph_v_origin(hb_font_t* font, hb_codepoint_t glyph, hb_position_t* x, hb_position_t* y)
	internal static bool hb_font_get_glyph_v_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y) =>
		Backend.hb_font_get_glyph_v_origin (NativeHandle.Live (font, "Font"), glyph, x, y);

	// extern hb_bool_t hb_font_get_glyph_v_origins(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_x, unsigned int x_stride, hb_position_t* first_y, unsigned int y_stride)
	internal static bool hb_font_get_glyph_v_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride) =>
		Backend.hb_font_get_glyph_v_origins (NativeHandle.Live (font, "Font"), count, first_glyph, glyph_stride, first_x, x_stride, first_y, y_stride);

	// extern hb_bool_t hb_font_get_h_extents(hb_font_t* font, hb_font_extents_t* extents)
	internal static bool hb_font_get_h_extents (hb_font_t font, FontExtents* extents) =>
		Backend.hb_font_get_h_extents (NativeHandle.Live (font, "Font"), extents);

	// extern hb_bool_t hb_font_get_nominal_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t* glyph)
	internal static bool hb_font_get_nominal_glyph (hb_font_t font, UInt32 unicode, UInt32* glyph) =>
		Backend.hb_font_get_nominal_glyph (NativeHandle.Live (font, "Font"), unicode, glyph);

	// extern unsigned int hb_font_get_nominal_glyphs(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_unicode, unsigned int unicode_stride, hb_codepoint_t* first_glyph, unsigned int glyph_stride)
	internal static UInt32 hb_font_get_nominal_glyphs (hb_font_t font, UInt32 count, UInt32* first_unicode, UInt32 unicode_stride, UInt32* first_glyph, UInt32 glyph_stride) =>
		Backend.hb_font_get_nominal_glyphs (NativeHandle.Live (font, "Font"), count, first_unicode, unicode_stride, first_glyph, glyph_stride);

	// extern hb_font_t* hb_font_get_parent(hb_font_t* font)
	internal static hb_font_t hb_font_get_parent (hb_font_t font) =>
		Backend.hb_font_get_parent (NativeHandle.Live (font, "Font"));

	// extern void hb_font_get_ppem(hb_font_t* font, unsigned int* x_ppem, unsigned int* y_ppem)
	internal static void hb_font_get_ppem (hb_font_t font, UInt32* x_ppem, UInt32* y_ppem) =>
		Backend.hb_font_get_ppem (NativeHandle.Live (font, "Font"), x_ppem, y_ppem);

	// extern float hb_font_get_ptem(hb_font_t* font)
	internal static Single hb_font_get_ptem (hb_font_t font) =>
		Backend.hb_font_get_ptem (NativeHandle.Live (font, "Font"));

	// extern void hb_font_get_scale(hb_font_t* font, int* x_scale, int* y_scale)
	internal static void hb_font_get_scale (hb_font_t font, Int32* x_scale, Int32* y_scale) =>
		Backend.hb_font_get_scale (NativeHandle.Live (font, "Font"), x_scale, y_scale);

	// extern unsigned int hb_font_get_serial(hb_font_t* font)
	internal static UInt32 hb_font_get_serial (hb_font_t font) =>
		Backend.hb_font_get_serial (NativeHandle.Live (font, "Font"));

	// extern void hb_font_get_synthetic_bold(hb_font_t* font, float* x_embolden, float* y_embolden, hb_bool_t* in_place)
	internal static void hb_font_get_synthetic_bold (hb_font_t font, Single* x_embolden, Single* y_embolden, Boolean* in_place) =>
		Backend.hb_font_get_synthetic_bold (NativeHandle.Live (font, "Font"), x_embolden, y_embolden, in_place);

	// extern float hb_font_get_synthetic_slant(hb_font_t* font)
	internal static Single hb_font_get_synthetic_slant (hb_font_t font) =>
		Backend.hb_font_get_synthetic_slant (NativeHandle.Live (font, "Font"));

	// extern hb_bool_t hb_font_get_v_extents(hb_font_t* font, hb_font_extents_t* extents)
	internal static bool hb_font_get_v_extents (hb_font_t font, FontExtents* extents) =>
		Backend.hb_font_get_v_extents (NativeHandle.Live (font, "Font"), extents);

	// extern const float* hb_font_get_var_coords_design(hb_font_t* font, unsigned int* length)
	internal static Single* hb_font_get_var_coords_design (hb_font_t font, UInt32* length) =>
		Backend.hb_font_get_var_coords_design (NativeHandle.Live (font, "Font"), length);

	// extern const int* hb_font_get_var_coords_normalized(hb_font_t* font, unsigned int* length)
	internal static Int32* hb_font_get_var_coords_normalized (hb_font_t font, UInt32* length) =>
		Backend.hb_font_get_var_coords_normalized (NativeHandle.Live (font, "Font"), length);

	// extern unsigned int hb_font_get_var_named_instance(hb_font_t* font)
	internal static UInt32 hb_font_get_var_named_instance (hb_font_t font) =>
		Backend.hb_font_get_var_named_instance (NativeHandle.Live (font, "Font"));

	// extern hb_bool_t hb_font_get_variation_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t variation_selector, hb_codepoint_t* glyph)
	internal static bool hb_font_get_variation_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph) =>
		Backend.hb_font_get_variation_glyph (NativeHandle.Live (font, "Font"), unicode, variation_selector, glyph);

	// extern hb_bool_t hb_font_glyph_from_string(hb_font_t* font, const char* s, int len, hb_codepoint_t* glyph)
	internal static bool hb_font_glyph_from_string (hb_font_t font, String s, Int32 len, UInt32* glyph) =>
		Backend.hb_font_glyph_from_string (NativeHandle.Live (font, "Font"), s, len, glyph);

	// extern void hb_font_glyph_to_string(hb_font_t* font, hb_codepoint_t glyph, char* s, unsigned int size)
	internal static void hb_font_glyph_to_string (hb_font_t font, UInt32 glyph, void* s, UInt32 size) =>
		Backend.hb_font_glyph_to_string (NativeHandle.Live (font, "Font"), glyph, s, size);

	// extern hb_bool_t hb_font_is_immutable(hb_font_t* font)
	internal static bool hb_font_is_immutable (hb_font_t font) =>
		Backend.hb_font_is_immutable (NativeHandle.Live (font, "Font"));

	// extern hb_bool_t hb_font_is_synthetic(hb_font_t* font)
	internal static bool hb_font_is_synthetic (hb_font_t font) =>
		Backend.hb_font_is_synthetic (NativeHandle.Live (font, "Font"));

	// extern const char** hb_font_list_funcs()
	internal static void** hb_font_list_funcs () =>
		Backend.hb_font_list_funcs ();

	// extern void hb_font_make_immutable(hb_font_t* font)
	internal static void hb_font_make_immutable (hb_font_t font) =>
		Backend.hb_font_make_immutable (NativeHandle.Live (font, "Font"));

	// extern hb_font_t* hb_font_reference(hb_font_t* font)
	internal static hb_font_t hb_font_reference (hb_font_t font) =>
		Backend.hb_font_reference (font);

	// extern void hb_font_set_funcs(hb_font_t* font, hb_font_funcs_t* klass, void* font_data, hb_destroy_func_t destroy)
	internal static void hb_font_set_funcs (hb_font_t font, hb_font_funcs_t klass, void* font_data, void* destroy) =>
		Backend.hb_font_set_funcs (NativeHandle.Live (font, "Font"), klass, font_data, destroy);

	// extern void hb_font_set_funcs_data(hb_font_t* font, void* font_data, hb_destroy_func_t destroy)
	internal static void hb_font_set_funcs_data (hb_font_t font, void* font_data, void* destroy) =>
		Backend.hb_font_set_funcs_data (NativeHandle.Live (font, "Font"), font_data, destroy);

	// extern hb_bool_t hb_font_set_funcs_using(hb_font_t* font, const char* name)
	internal static bool hb_font_set_funcs_using (hb_font_t font, void* name) =>
		Backend.hb_font_set_funcs_using (NativeHandle.Live (font, "Font"), name);

	// extern void hb_font_set_parent(hb_font_t* font, hb_font_t* parent)
	internal static void hb_font_set_parent (hb_font_t font, hb_font_t parent) =>
		Backend.hb_font_set_parent (NativeHandle.Live (font, "Font"), NativeHandle.Live (parent, "Font"));

	// extern void hb_font_set_ppem(hb_font_t* font, unsigned int x_ppem, unsigned int y_ppem)
	internal static void hb_font_set_ppem (hb_font_t font, UInt32 x_ppem, UInt32 y_ppem) =>
		Backend.hb_font_set_ppem (NativeHandle.Live (font, "Font"), x_ppem, y_ppem);

	// extern void hb_font_set_ptem(hb_font_t* font, float ptem)
	internal static void hb_font_set_ptem (hb_font_t font, Single ptem) =>
		Backend.hb_font_set_ptem (NativeHandle.Live (font, "Font"), ptem);

	// extern void hb_font_set_scale(hb_font_t* font, int x_scale, int y_scale)
	internal static void hb_font_set_scale (hb_font_t font, Int32 x_scale, Int32 y_scale) =>
		Backend.hb_font_set_scale (NativeHandle.Live (font, "Font"), x_scale, y_scale);

	// extern void hb_font_set_synthetic_bold(hb_font_t* font, float x_embolden, float y_embolden, hb_bool_t in_place)
	internal static void hb_font_set_synthetic_bold (hb_font_t font, Single x_embolden, Single y_embolden, bool in_place) =>
		Backend.hb_font_set_synthetic_bold (NativeHandle.Live (font, "Font"), x_embolden, y_embolden, in_place);

	// extern void hb_font_set_synthetic_slant(hb_font_t* font, float slant)
	internal static void hb_font_set_synthetic_slant (hb_font_t font, Single slant) =>
		Backend.hb_font_set_synthetic_slant (NativeHandle.Live (font, "Font"), slant);

	// extern void hb_font_set_var_coords_design(hb_font_t* font, const float* coords, unsigned int coords_length)
	internal static void hb_font_set_var_coords_design (hb_font_t font, Single* coords, UInt32 coords_length) =>
		Backend.hb_font_set_var_coords_design (NativeHandle.Live (font, "Font"), coords, coords_length);

	// extern void hb_font_set_var_coords_normalized(hb_font_t* font, const int* coords, unsigned int coords_length)
	internal static void hb_font_set_var_coords_normalized (hb_font_t font, Int32* coords, UInt32 coords_length) =>
		Backend.hb_font_set_var_coords_normalized (NativeHandle.Live (font, "Font"), coords, coords_length);

	// extern void hb_font_set_var_named_instance(hb_font_t* font, unsigned int instance_index)
	internal static void hb_font_set_var_named_instance (hb_font_t font, UInt32 instance_index) =>
		Backend.hb_font_set_var_named_instance (NativeHandle.Live (font, "Font"), instance_index);

	// extern void hb_font_set_variation(hb_font_t* font, hb_tag_t tag, float value)
	internal static void hb_font_set_variation (hb_font_t font, UInt32 tag, Single value) =>
		Backend.hb_font_set_variation (NativeHandle.Live (font, "Font"), tag, value);

	// extern void hb_font_set_variations(hb_font_t* font, const hb_variation_t* variations, unsigned int variations_length)
	internal static void hb_font_set_variations (hb_font_t font, Variation* variations, UInt32 variations_length) =>
		Backend.hb_font_set_variations (NativeHandle.Live (font, "Font"), variations, variations_length);

	// extern void hb_font_subtract_glyph_origin_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	internal static void hb_font_subtract_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y) =>
		Backend.hb_font_subtract_glyph_origin_for_direction (NativeHandle.Live (font, "Font"), glyph, direction, x, y);

	#endregion

}
