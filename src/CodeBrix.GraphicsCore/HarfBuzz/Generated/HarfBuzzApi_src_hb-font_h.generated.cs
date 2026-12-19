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
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_add_glyph_origin_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_add_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

	// extern void hb_font_changed(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_changed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_changed (hb_font_t font);

	// extern hb_font_t* hb_font_create(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_t hb_font_create (hb_face_t face);

	// extern hb_font_t* hb_font_create_sub_font(hb_font_t* parent)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_create_sub_font")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_t hb_font_create_sub_font (hb_font_t parent);

	// extern void hb_font_destroy(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_destroy (hb_font_t font);

	// extern hb_font_funcs_t* hb_font_funcs_create()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_funcs_t hb_font_funcs_create ();

	// extern void hb_font_funcs_destroy(hb_font_funcs_t* ffuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_destroy (hb_font_funcs_t ffuncs);

	// extern hb_font_funcs_t* hb_font_funcs_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_funcs_t hb_font_funcs_get_empty ();

	// extern hb_bool_t hb_font_funcs_is_immutable(hb_font_funcs_t* ffuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_funcs_is_immutable (hb_font_funcs_t ffuncs);

	// extern void hb_font_funcs_make_immutable(hb_font_funcs_t* ffuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_make_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_make_immutable (hb_font_funcs_t ffuncs);

	// extern hb_font_funcs_t* hb_font_funcs_reference(hb_font_funcs_t* ffuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_funcs_t hb_font_funcs_reference (hb_font_funcs_t ffuncs);

	// extern void hb_font_funcs_set_font_h_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_font_h_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_font_h_extents_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_font_h_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_font_v_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_font_v_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_font_v_extents_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_font_v_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_contour_point_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_contour_point_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_contour_point_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_contour_point_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_extents_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_extents_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_extents_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_extents_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_from_name_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_from_name_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_from_name_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_from_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_h_advance_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_advance_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_advance_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_h_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_h_advances_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_advances_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_advances_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_h_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_h_kerning_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_kerning_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_kerning_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_h_kerning_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_h_origin_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_h_origin_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_h_origin_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_h_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_name_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_name_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_name_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_name_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_v_advance_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_advance_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_advance_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_v_advance_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_v_advances_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_advances_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_advances_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_v_advances_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_glyph_v_origin_func(hb_font_funcs_t* ffuncs, hb_font_get_glyph_v_origin_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_glyph_v_origin_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_glyph_v_origin_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_nominal_glyph_func(hb_font_funcs_t* ffuncs, hb_font_get_nominal_glyph_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_nominal_glyph_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_nominal_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_nominal_glyphs_func(hb_font_funcs_t* ffuncs, hb_font_get_nominal_glyphs_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_nominal_glyphs_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_nominal_glyphs_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern void hb_font_funcs_set_variation_glyph_func(hb_font_funcs_t* ffuncs, hb_font_get_variation_glyph_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_funcs_set_variation_glyph_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_funcs_set_variation_glyph_func (hb_font_funcs_t ffuncs, void* func, void* user_data, void* destroy);

	// extern hb_font_t* hb_font_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_t hb_font_get_empty ();

	// extern void hb_font_get_extents_for_direction(hb_font_t* font, hb_direction_t direction, hb_font_extents_t* extents)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_extents_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_extents_for_direction (hb_font_t font, Direction direction, FontExtents* extents);

	// extern hb_face_t* hb_font_get_face(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_face")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_font_get_face (hb_font_t font);

	// extern hb_bool_t hb_font_get_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t variation_selector, hb_codepoint_t* glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph);

	// extern void hb_font_get_glyph_advance_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_advance_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_advance_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

	// extern void hb_font_get_glyph_advances_for_direction(hb_font_t* font, hb_direction_t direction, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_advances_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_advances_for_direction (hb_font_t font, Direction direction, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

	// extern hb_bool_t hb_font_get_glyph_contour_point(hb_font_t* font, hb_codepoint_t glyph, unsigned int point_index, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_contour_point")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_contour_point (hb_font_t font, UInt32 glyph, UInt32 point_index, Int32* x, Int32* y);

	// extern hb_bool_t hb_font_get_glyph_contour_point_for_origin(hb_font_t* font, hb_codepoint_t glyph, unsigned int point_index, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_contour_point_for_origin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_contour_point_for_origin (hb_font_t font, UInt32 glyph, UInt32 point_index, Direction direction, Int32* x, Int32* y);

	// extern hb_bool_t hb_font_get_glyph_extents(hb_font_t* font, hb_codepoint_t glyph, hb_glyph_extents_t* extents)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_extents")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_extents (hb_font_t font, UInt32 glyph, GlyphExtents* extents);

	// extern hb_bool_t hb_font_get_glyph_extents_for_origin(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_glyph_extents_t* extents)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_extents_for_origin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_extents_for_origin (hb_font_t font, UInt32 glyph, Direction direction, GlyphExtents* extents);

	// extern hb_bool_t hb_font_get_glyph_from_name(hb_font_t* font, const char* name, int len, hb_codepoint_t* glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_from_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_from_name (hb_font_t font, [MarshalAs (UnmanagedType.LPStr)] String name, Int32 len, UInt32* glyph);

	// extern hb_position_t hb_font_get_glyph_h_advance(hb_font_t* font, hb_codepoint_t glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_advance")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 hb_font_get_glyph_h_advance (hb_font_t font, UInt32 glyph);

	// extern void hb_font_get_glyph_h_advances(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_advances")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_h_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

	// extern hb_position_t hb_font_get_glyph_h_kerning(hb_font_t* font, hb_codepoint_t left_glyph, hb_codepoint_t right_glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_kerning")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 hb_font_get_glyph_h_kerning (hb_font_t font, UInt32 left_glyph, UInt32 right_glyph);

	// extern hb_bool_t hb_font_get_glyph_h_origin(hb_font_t* font, hb_codepoint_t glyph, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_origin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_h_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y);

	// extern hb_bool_t hb_font_get_glyph_h_origins(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_x, unsigned int x_stride, hb_position_t* first_y, unsigned int y_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_h_origins")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_h_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride);

	// extern void hb_font_get_glyph_kerning_for_direction(hb_font_t* font, hb_codepoint_t first_glyph, hb_codepoint_t second_glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_kerning_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_kerning_for_direction (hb_font_t font, UInt32 first_glyph, UInt32 second_glyph, Direction direction, Int32* x, Int32* y);

	// extern hb_bool_t hb_font_get_glyph_name(hb_font_t* font, hb_codepoint_t glyph, char* name, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_name (hb_font_t font, UInt32 glyph, /* char */ void* name, UInt32 size);

	// extern void hb_font_get_glyph_origin_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_origin_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

	// extern hb_position_t hb_font_get_glyph_v_advance(hb_font_t* font, hb_codepoint_t glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_advance")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 hb_font_get_glyph_v_advance (hb_font_t font, UInt32 glyph);

	// extern void hb_font_get_glyph_v_advances(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_advance, unsigned int advance_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_advances")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_glyph_v_advances (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_advance, UInt32 advance_stride);

	// extern hb_bool_t hb_font_get_glyph_v_origin(hb_font_t* font, hb_codepoint_t glyph, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_origin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_v_origin (hb_font_t font, UInt32 glyph, Int32* x, Int32* y);

	// extern hb_bool_t hb_font_get_glyph_v_origins(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_glyph, unsigned int glyph_stride, hb_position_t* first_x, unsigned int x_stride, hb_position_t* first_y, unsigned int y_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_glyph_v_origins")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_glyph_v_origins (hb_font_t font, UInt32 count, UInt32* first_glyph, UInt32 glyph_stride, Int32* first_x, UInt32 x_stride, Int32* first_y, UInt32 y_stride);

	// extern hb_bool_t hb_font_get_h_extents(hb_font_t* font, hb_font_extents_t* extents)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_h_extents")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_h_extents (hb_font_t font, FontExtents* extents);

	// extern hb_bool_t hb_font_get_nominal_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t* glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_nominal_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_nominal_glyph (hb_font_t font, UInt32 unicode, UInt32* glyph);

	// extern unsigned int hb_font_get_nominal_glyphs(hb_font_t* font, unsigned int count, const hb_codepoint_t* first_unicode, unsigned int unicode_stride, hb_codepoint_t* first_glyph, unsigned int glyph_stride)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_nominal_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_font_get_nominal_glyphs (hb_font_t font, UInt32 count, UInt32* first_unicode, UInt32 unicode_stride, UInt32* first_glyph, UInt32 glyph_stride);

	// extern hb_font_t* hb_font_get_parent(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_parent")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_t hb_font_get_parent (hb_font_t font);

	// extern void hb_font_get_ppem(hb_font_t* font, unsigned int* x_ppem, unsigned int* y_ppem)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_ppem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_ppem (hb_font_t font, UInt32* x_ppem, UInt32* y_ppem);

	// extern float hb_font_get_ptem(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_ptem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single hb_font_get_ptem (hb_font_t font);

	// extern void hb_font_get_scale(hb_font_t* font, int* x_scale, int* y_scale)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_scale")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_scale (hb_font_t font, Int32* x_scale, Int32* y_scale);

	// extern unsigned int hb_font_get_serial(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_serial")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_font_get_serial (hb_font_t font);

	// extern void hb_font_get_synthetic_bold(hb_font_t* font, float* x_embolden, float* y_embolden, hb_bool_t* in_place)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_synthetic_bold")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_get_synthetic_bold (hb_font_t font, Single* x_embolden, Single* y_embolden, Boolean* in_place);

	// extern float hb_font_get_synthetic_slant(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_synthetic_slant")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single hb_font_get_synthetic_slant (hb_font_t font);

	// extern hb_bool_t hb_font_get_v_extents(hb_font_t* font, hb_font_extents_t* extents)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_v_extents")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_v_extents (hb_font_t font, FontExtents* extents);

	// extern const float* hb_font_get_var_coords_design(hb_font_t* font, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_coords_design")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single* hb_font_get_var_coords_design (hb_font_t font, UInt32* length);

	// extern const int* hb_font_get_var_coords_normalized(hb_font_t* font, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_coords_normalized")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32* hb_font_get_var_coords_normalized (hb_font_t font, UInt32* length);

	// extern unsigned int hb_font_get_var_named_instance(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_var_named_instance")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_font_get_var_named_instance (hb_font_t font);

	// extern hb_bool_t hb_font_get_variation_glyph(hb_font_t* font, hb_codepoint_t unicode, hb_codepoint_t variation_selector, hb_codepoint_t* glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_get_variation_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_get_variation_glyph (hb_font_t font, UInt32 unicode, UInt32 variation_selector, UInt32* glyph);

	// extern hb_bool_t hb_font_glyph_from_string(hb_font_t* font, const char* s, int len, hb_codepoint_t* glyph)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_glyph_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_glyph_from_string (hb_font_t font, [MarshalAs (UnmanagedType.LPStr)] String s, Int32 len, UInt32* glyph);

	// extern void hb_font_glyph_to_string(hb_font_t* font, hb_codepoint_t glyph, char* s, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_glyph_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_glyph_to_string (hb_font_t font, UInt32 glyph, /* char */ void* s, UInt32 size);

	// extern hb_bool_t hb_font_is_immutable(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_is_immutable (hb_font_t font);

	// extern hb_bool_t hb_font_is_synthetic(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_is_synthetic")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_is_synthetic (hb_font_t font);

	// extern const char** hb_font_list_funcs()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_list_funcs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void** hb_font_list_funcs ();

	// extern void hb_font_make_immutable(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_make_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_make_immutable (hb_font_t font);

	// extern hb_font_t* hb_font_reference(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_font_t hb_font_reference (hb_font_t font);

	// extern void hb_font_set_funcs(hb_font_t* font, hb_font_funcs_t* klass, void* font_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_funcs (hb_font_t font, hb_font_funcs_t klass, void* font_data, void* destroy);

	// extern void hb_font_set_funcs_data(hb_font_t* font, void* font_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_funcs_data (hb_font_t font, void* font_data, void* destroy);

	// extern hb_bool_t hb_font_set_funcs_using(hb_font_t* font, const char* name)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_funcs_using")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_font_set_funcs_using (hb_font_t font, /* char */ void* name);

	// extern void hb_font_set_parent(hb_font_t* font, hb_font_t* parent)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_parent")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_parent (hb_font_t font, hb_font_t parent);

	// extern void hb_font_set_ppem(hb_font_t* font, unsigned int x_ppem, unsigned int y_ppem)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_ppem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_ppem (hb_font_t font, UInt32 x_ppem, UInt32 y_ppem);

	// extern void hb_font_set_ptem(hb_font_t* font, float ptem)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_ptem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_ptem (hb_font_t font, Single ptem);

	// extern void hb_font_set_scale(hb_font_t* font, int x_scale, int y_scale)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_scale")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_scale (hb_font_t font, Int32 x_scale, Int32 y_scale);

	// extern void hb_font_set_synthetic_bold(hb_font_t* font, float x_embolden, float y_embolden, hb_bool_t in_place)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_synthetic_bold")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_synthetic_bold (hb_font_t font, Single x_embolden, Single y_embolden, [MarshalAs (UnmanagedType.I1)] bool in_place);

	// extern void hb_font_set_synthetic_slant(hb_font_t* font, float slant)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_synthetic_slant")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_synthetic_slant (hb_font_t font, Single slant);

	// extern void hb_font_set_var_coords_design(hb_font_t* font, const float* coords, unsigned int coords_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_coords_design")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_var_coords_design (hb_font_t font, Single* coords, UInt32 coords_length);

	// extern void hb_font_set_var_coords_normalized(hb_font_t* font, const int* coords, unsigned int coords_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_coords_normalized")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_var_coords_normalized (hb_font_t font, Int32* coords, UInt32 coords_length);

	// extern void hb_font_set_var_named_instance(hb_font_t* font, unsigned int instance_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_var_named_instance")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_var_named_instance (hb_font_t font, UInt32 instance_index);

	// extern void hb_font_set_variation(hb_font_t* font, hb_tag_t tag, float value)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_variation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_variation (hb_font_t font, UInt32 tag, Single value);

	// extern void hb_font_set_variations(hb_font_t* font, const hb_variation_t* variations, unsigned int variations_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_set_variations")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_set_variations (hb_font_t font, Variation* variations, UInt32 variations_length);

	// extern void hb_font_subtract_glyph_origin_for_direction(hb_font_t* font, hb_codepoint_t glyph, hb_direction_t direction, hb_position_t* x, hb_position_t* y)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_font_subtract_glyph_origin_for_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_font_subtract_glyph_origin_for_direction (hb_font_t font, UInt32 glyph, Direction direction, Int32* x, Int32* y);

	#endregion

}
