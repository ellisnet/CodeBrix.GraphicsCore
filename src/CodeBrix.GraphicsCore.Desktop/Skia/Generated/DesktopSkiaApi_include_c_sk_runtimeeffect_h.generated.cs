using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_flattenable_t = System.IntPtr;
using sk_runtimeeffect_t = System.IntPtr;
using sk_shader_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_runtimeeffect_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_runtimeeffect_get_child_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		Native.sk_runtimeeffect_get_child_from_index (effect, index, cchild);

	internal override void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectChildNative* cchild) =>
		Native.sk_runtimeeffect_get_child_from_name (effect, name, len, cchild);

	internal override void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Native.sk_runtimeeffect_get_child_name (effect, index, name);

	internal override IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect) =>
		Native.sk_runtimeeffect_get_children_size (effect);

	internal override IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect) =>
		Native.sk_runtimeeffect_get_uniform_byte_size (effect);

	internal override void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		Native.sk_runtimeeffect_get_uniform_from_index (effect, index, cuniform);

	internal override void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, void* name, IntPtr len, GfxRuntimeEffectUniformNative* cuniform) =>
		Native.sk_runtimeeffect_get_uniform_from_name (effect, name, len, cuniform);

	internal override void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name) =>
		Native.sk_runtimeeffect_get_uniform_name (effect, index, name);

	internal override IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect) =>
		Native.sk_runtimeeffect_get_uniforms_size (effect);

	internal override sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Native.sk_runtimeeffect_make_blender (effect, uniforms, children, childCount);

	internal override sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount) =>
		Native.sk_runtimeeffect_make_color_filter (effect, uniforms, children, childCount);

	internal override sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error) =>
		Native.sk_runtimeeffect_make_for_blender (sksl, error);

	internal override sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error) =>
		Native.sk_runtimeeffect_make_for_color_filter (sksl, error);

	internal override sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error) =>
		Native.sk_runtimeeffect_make_for_shader (sksl, error);

	internal override sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, IntPtr childCount, GfxMatrix* localMatrix) =>
		Native.sk_runtimeeffect_make_shader (effect, uniforms, children, childCount, localMatrix);

	internal override void sk_runtimeeffect_unref (sk_runtimeeffect_t effect) =>
		Native.sk_runtimeeffect_unref (effect);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_from_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_child_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectChildNative* cchild);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_from_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, /* char */ void* name, /* size_t */ IntPtr len, GfxRuntimeEffectChildNative* cchild);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_children_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_byte_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_from_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, GfxRuntimeEffectUniformNative* cuniform);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_from_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, /* char */ void* name, /* size_t */ IntPtr len, GfxRuntimeEffectUniformNative* cuniform);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniforms_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_color_filter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_color_filter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_runtimeeffect_unref (sk_runtimeeffect_t effect);
	}
}
