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
		Backend.sk_runtimeeffect_get_child_from_index (NativeHandle.Live (effect, "GfxRuntimeEffect"), index, cchild);

	// void sk_runtimeeffect_get_child_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_child_t* cchild)
	internal static void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectChildNative* cchild) =>
		Backend.sk_runtimeeffect_get_child_from_name (NativeHandle.Live (effect, "GfxRuntimeEffect"), name, len, cchild);

	// void sk_runtimeeffect_get_child_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	internal static void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Backend.sk_runtimeeffect_get_child_name (NativeHandle.Live (effect, "GfxRuntimeEffect"), index, NativeHandle.Live (name, "GfxString"));

	// size_t sk_runtimeeffect_get_children_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_children_size (NativeHandle.Live (effect, "GfxRuntimeEffect"));

	// size_t sk_runtimeeffect_get_uniform_byte_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_uniform_byte_size (NativeHandle.Live (effect, "GfxRuntimeEffect"));

	// void sk_runtimeeffect_get_uniform_from_index(const sk_runtimeeffect_t* effect, int index, sk_runtimeeffect_uniform_t* cuniform)
	internal static void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		Backend.sk_runtimeeffect_get_uniform_from_index (NativeHandle.Live (effect, "GfxRuntimeEffect"), index, cuniform);

	// void sk_runtimeeffect_get_uniform_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_uniform_t* cuniform)
	internal static void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectUniformNative* cuniform) =>
		Backend.sk_runtimeeffect_get_uniform_from_name (NativeHandle.Live (effect, "GfxRuntimeEffect"), name, len, cuniform);

	// void sk_runtimeeffect_get_uniform_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	internal static void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Backend.sk_runtimeeffect_get_uniform_name (NativeHandle.Live (effect, "GfxRuntimeEffect"), index, NativeHandle.Live (name, "GfxString"));

	// size_t sk_runtimeeffect_get_uniforms_size(const sk_runtimeeffect_t* effect)
	internal static IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_get_uniforms_size (NativeHandle.Live (effect, "GfxRuntimeEffect"));

	// sk_blender_t* sk_runtimeeffect_make_blender(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	internal static sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Backend.sk_runtimeeffect_make_blender (NativeHandle.Live (effect, "GfxRuntimeEffect"), uniforms, children, childCount);

	// sk_colorfilter_t* sk_runtimeeffect_make_color_filter(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	internal static sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Backend.sk_runtimeeffect_make_color_filter (NativeHandle.Live (effect, "GfxRuntimeEffect"), uniforms, children, childCount);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_blender(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_blender (NativeHandle.Live (sksl, "GfxString"), NativeHandle.Live (error, "GfxString"));

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_color_filter(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_color_filter (NativeHandle.Live (sksl, "GfxString"), NativeHandle.Live (error, "GfxString"));

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_shader(sk_string_t* sksl, sk_string_t* error)
	internal static sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error) =>
		Backend.sk_runtimeeffect_make_for_shader (NativeHandle.Live (sksl, "GfxString"), NativeHandle.Live (error, "GfxString"));

	// sk_shader_t* sk_runtimeeffect_make_shader(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount, const sk_matrix_t* localMatrix)
	internal static sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount, GfxMatrix* localMatrix) =>
		Backend.sk_runtimeeffect_make_shader (NativeHandle.Live (effect, "GfxRuntimeEffect"), uniforms, children, childCount, localMatrix);

	// void sk_runtimeeffect_unref(sk_runtimeeffect_t* effect)
	internal static void sk_runtimeeffect_unref (sk_runtimeeffect_t effect) =>
		Backend.sk_runtimeeffect_unref (effect);

	#endregion

}
