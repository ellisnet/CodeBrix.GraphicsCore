using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-unicode.h

	// extern hb_unicode_combining_class_t hb_unicode_combining_class(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	internal static UnicodeCombiningClass hb_unicode_combining_class (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Backend.hb_unicode_combining_class (NativeHandle.Live (ufuncs, "UnicodeFunctions"), unicode);

	// extern hb_bool_t hb_unicode_compose(hb_unicode_funcs_t* ufuncs, hb_codepoint_t a, hb_codepoint_t b, hb_codepoint_t* ab)
	internal static bool hb_unicode_compose (hb_unicode_funcs_t ufuncs, UInt32 a, UInt32 b, UInt32* ab) =>
		Backend.hb_unicode_compose (NativeHandle.Live (ufuncs, "UnicodeFunctions"), a, b, ab);

	// extern hb_bool_t hb_unicode_decompose(hb_unicode_funcs_t* ufuncs, hb_codepoint_t ab, hb_codepoint_t* a, hb_codepoint_t* b)
	internal static bool hb_unicode_decompose (hb_unicode_funcs_t ufuncs, UInt32 ab, UInt32* a, UInt32* b) =>
		Backend.hb_unicode_decompose (NativeHandle.Live (ufuncs, "UnicodeFunctions"), ab, a, b);

	// extern hb_unicode_funcs_t* hb_unicode_funcs_create(hb_unicode_funcs_t* parent)
	internal static hb_unicode_funcs_t hb_unicode_funcs_create (hb_unicode_funcs_t parent) =>
		Backend.hb_unicode_funcs_create (NativeHandle.Live (parent, "UnicodeFunctions"));

	// extern void hb_unicode_funcs_destroy(hb_unicode_funcs_t* ufuncs)
	internal static void hb_unicode_funcs_destroy (hb_unicode_funcs_t ufuncs) =>
		Backend.hb_unicode_funcs_destroy (ufuncs);

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_default()
	internal static hb_unicode_funcs_t hb_unicode_funcs_get_default () =>
		Backend.hb_unicode_funcs_get_default ();

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_empty()
	internal static hb_unicode_funcs_t hb_unicode_funcs_get_empty () =>
		Backend.hb_unicode_funcs_get_empty ();

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_parent(hb_unicode_funcs_t* ufuncs)
	internal static hb_unicode_funcs_t hb_unicode_funcs_get_parent (hb_unicode_funcs_t ufuncs) =>
		Backend.hb_unicode_funcs_get_parent (NativeHandle.Live (ufuncs, "UnicodeFunctions"));

	// extern hb_bool_t hb_unicode_funcs_is_immutable(hb_unicode_funcs_t* ufuncs)
	internal static bool hb_unicode_funcs_is_immutable (hb_unicode_funcs_t ufuncs) =>
		Backend.hb_unicode_funcs_is_immutable (NativeHandle.Live (ufuncs, "UnicodeFunctions"));

	// extern void hb_unicode_funcs_make_immutable(hb_unicode_funcs_t* ufuncs)
	internal static void hb_unicode_funcs_make_immutable (hb_unicode_funcs_t ufuncs) =>
		Backend.hb_unicode_funcs_make_immutable (NativeHandle.Live (ufuncs, "UnicodeFunctions"));

	// extern hb_unicode_funcs_t* hb_unicode_funcs_reference(hb_unicode_funcs_t* ufuncs)
	internal static hb_unicode_funcs_t hb_unicode_funcs_reference (hb_unicode_funcs_t ufuncs) =>
		Backend.hb_unicode_funcs_reference (ufuncs);

	// extern void hb_unicode_funcs_set_combining_class_func(hb_unicode_funcs_t* ufuncs, hb_unicode_combining_class_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_combining_class_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_combining_class_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern void hb_unicode_funcs_set_compose_func(hb_unicode_funcs_t* ufuncs, hb_unicode_compose_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_compose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_compose_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern void hb_unicode_funcs_set_decompose_func(hb_unicode_funcs_t* ufuncs, hb_unicode_decompose_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_decompose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_decompose_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern void hb_unicode_funcs_set_general_category_func(hb_unicode_funcs_t* ufuncs, hb_unicode_general_category_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_general_category_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_general_category_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern void hb_unicode_funcs_set_mirroring_func(hb_unicode_funcs_t* ufuncs, hb_unicode_mirroring_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_mirroring_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_mirroring_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern void hb_unicode_funcs_set_script_func(hb_unicode_funcs_t* ufuncs, hb_unicode_script_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_unicode_funcs_set_script_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Backend.hb_unicode_funcs_set_script_func (NativeHandle.Live (ufuncs, "UnicodeFunctions"), func, user_data, destroy);

	// extern hb_unicode_general_category_t hb_unicode_general_category(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	internal static UnicodeGeneralCategory hb_unicode_general_category (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Backend.hb_unicode_general_category (NativeHandle.Live (ufuncs, "UnicodeFunctions"), unicode);

	// extern hb_codepoint_t hb_unicode_mirroring(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	internal static UInt32 hb_unicode_mirroring (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Backend.hb_unicode_mirroring (NativeHandle.Live (ufuncs, "UnicodeFunctions"), unicode);

	// extern hb_script_t hb_unicode_script(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	internal static UInt32 hb_unicode_script (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Backend.hb_unicode_script (NativeHandle.Live (ufuncs, "UnicodeFunctions"), unicode);

	#endregion

}
