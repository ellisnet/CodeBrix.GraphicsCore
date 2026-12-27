using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_flattenable_t = System.IntPtr;
using sk_runtimeeffect_t = System.IntPtr;
using sk_shader_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_runtimeeffect.h

	// void sk_runtimeeffect_get_child_from_index(const sk_runtimeeffect_t* effect, int index, sk_runtimeeffect_child_t* cchild)
	internal static void sk_runtimeeffect_get_child_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		Backend.sk_runtimeeffect_get_child_from_index (effect, index, cchild);

	// void sk_runtimeeffect_get_child_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_child_t* cchild)
	internal static void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectChildNative* cchild) =>
		Backend.sk_runtimeeffect_get_child_from_name (effect, name, len, cchild);

	// void sk_runtimeeffect_get_child_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	internal static void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Backend.sk_runtimeeffect_get_child_name (effect, index, name);

	// size_t sk_runtimeeffect_get_children_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_children_size (effect);

	// size_t sk_runtimeeffect_get_uniform_byte_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_uniform_byte_size (effect);

	// void sk_runtimeeffect_get_uniform_from_index(const sk_runtimeeffect_t* effect, int index, sk_runtimeeffect_uniform_t* cuniform)
	internal static void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		Backend.sk_runtimeeffect_get_uniform_from_index (effect, index, cuniform);

	// void sk_runtimeeffect_get_uniform_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_uniform_t* cuniform)
	internal static void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectUniformNative* cuniform) =>
		Backend.sk_runtimeeffect_get_uniform_from_name (effect, name, len, cuniform);

	// void sk_runtimeeffect_get_uniform_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	internal static void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Backend.sk_runtimeeffect_get_uniform_name (effect, index, name);

	// size_t sk_runtimeeffect_get_uniforms_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_uniforms_size (effect);

	// sk_blender_t* sk_runtimeeffect_make_blender(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	internal static sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Backend.sk_runtimeeffect_make_blender (effect, uniforms, children, childCount);

	// sk_colorfilter_t* sk_runtimeeffect_make_color_filter(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	internal static sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Backend.sk_runtimeeffect_make_color_filter (effect, uniforms, children, childCount);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_blender(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_blender (sksl, error);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_color_filter(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_color_filter (sksl, error);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_shader(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_shader (sksl, error);

	// sk_shader_t* sk_runtimeeffect_make_shader(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount, const sk_matrix_t* localMatrix)
	internal static sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount, GfxMatrix* localMatrix) =>
		Backend.sk_runtimeeffect_make_shader (effect, uniforms, children, childCount, localMatrix);

	// void sk_runtimeeffect_unref(sk_runtimeeffect_t* effect)
	internal static void sk_runtimeeffect_unref (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_unref (effect);

	#endregion

}
