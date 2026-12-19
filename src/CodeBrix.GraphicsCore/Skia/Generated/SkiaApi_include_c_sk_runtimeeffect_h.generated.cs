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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_from_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_child_from_index (sk_runtimeeffect_t effect, Int32 index, SKRuntimeEffectChildNative* cchild);

	// void sk_runtimeeffect_get_child_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_child_t* cchild)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_from_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_child_from_name (sk_runtimeeffect_t effect, /* char */ void* name, /* size_t */ IntPtr len, SKRuntimeEffectChildNative* cchild);

	// void sk_runtimeeffect_get_child_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_child_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_child_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name);

	// size_t sk_runtimeeffect_get_children_size(const sk_runtimeeffect_t* effect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_children_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_children_size (sk_runtimeeffect_t effect);

	// size_t sk_runtimeeffect_get_uniform_byte_size(const sk_runtimeeffect_t* effect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_byte_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_uniform_byte_size (sk_runtimeeffect_t effect);

	// void sk_runtimeeffect_get_uniform_from_index(const sk_runtimeeffect_t* effect, int index, sk_runtimeeffect_uniform_t* cuniform)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_from_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_uniform_from_index (sk_runtimeeffect_t effect, Int32 index, SKRuntimeEffectUniformNative* cuniform);

	// void sk_runtimeeffect_get_uniform_from_name(const sk_runtimeeffect_t* effect, const char* name, size_t len, sk_runtimeeffect_uniform_t* cuniform)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_from_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_uniform_from_name (sk_runtimeeffect_t effect, /* char */ void* name, /* size_t */ IntPtr len, SKRuntimeEffectUniformNative* cuniform);

	// void sk_runtimeeffect_get_uniform_name(const sk_runtimeeffect_t* effect, int index, sk_string_t* name)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniform_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_get_uniform_name (sk_runtimeeffect_t effect, Int32 index, sk_string_t name);

	// size_t sk_runtimeeffect_get_uniforms_size(const sk_runtimeeffect_t* effect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_get_uniforms_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_runtimeeffect_get_uniforms_size (sk_runtimeeffect_t effect);

	// sk_blender_t* sk_runtimeeffect_make_blender(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_blender")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_blender_t sk_runtimeeffect_make_blender (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount);

	// sk_colorfilter_t* sk_runtimeeffect_make_color_filter(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_color_filter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_runtimeeffect_make_color_filter (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_blender(sk_string_t* sksl, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_blender")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_blender (sk_string_t sksl, sk_string_t error);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_color_filter(sk_string_t* sksl, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_color_filter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_color_filter (sk_string_t sksl, sk_string_t error);

	// sk_runtimeeffect_t* sk_runtimeeffect_make_for_shader(sk_string_t* sksl, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_for_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_runtimeeffect_t sk_runtimeeffect_make_for_shader (sk_string_t sksl, sk_string_t error);

	// sk_shader_t* sk_runtimeeffect_make_shader(sk_runtimeeffect_t* effect, sk_data_t* uniforms, sk_flattenable_t** children, size_t childCount, const sk_matrix_t* localMatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_make_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_runtimeeffect_make_shader (sk_runtimeeffect_t effect, sk_data_t uniforms, sk_flattenable_t* children, /* size_t */ IntPtr childCount, SKMatrix* localMatrix);

	// void sk_runtimeeffect_unref(sk_runtimeeffect_t* effect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_runtimeeffect_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_runtimeeffect_unref (sk_runtimeeffect_t effect);

	#endregion

}
