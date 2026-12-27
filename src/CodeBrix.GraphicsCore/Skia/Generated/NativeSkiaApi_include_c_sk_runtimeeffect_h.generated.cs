using System;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_flattenable_t = System.IntPtr;
using sk_runtimeeffect_t = System.IntPtr;
using sk_shader_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_runtimeeffect_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_runtimeeffect_get_child_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_child_from_index));

	internal virtual void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectChildNative* cchild) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_child_from_name));

	internal virtual void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_child_name));

	internal virtual IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_children_size));

	internal virtual IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_uniform_byte_size));

	internal virtual void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_uniform_from_index));

	internal virtual void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectUniformNative* cuniform) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_uniform_from_name));

	internal virtual void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_uniform_name));

	internal virtual IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_get_uniforms_size));

	internal virtual sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_blender));

	internal virtual sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_color_filter));

	internal virtual sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_for_blender));

	internal virtual sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_for_color_filter));

	internal virtual sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_for_shader));

	internal virtual sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_make_shader));

	internal virtual void sk_runtimeeffect_unref (sk_runtimeeffect_t effect) =>
		throw NativeBackend.NotSupported (nameof (sk_runtimeeffect_unref));
}
