using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using gr_direct_context_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_mesh_index_buffer_t = System.IntPtr;
using sk_mesh_t = System.IntPtr;
using sk_mesh_vertex_buffer_t = System.IntPtr;
using sk_meshspecification_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_mesh.h

	// void sk_mesh_delete(sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_mesh_delete (sk_mesh_t mesh);

	// void sk_mesh_get_bounds(const sk_mesh_t* mesh, sk_rect_t* bounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_mesh_get_bounds (sk_mesh_t mesh, SKRect* bounds);

	// size_t sk_mesh_get_index_count(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_index_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_get_index_count (sk_mesh_t mesh);

	// size_t sk_mesh_get_index_offset(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_index_offset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_get_index_offset (sk_mesh_t mesh);

	// bool sk_mesh_get_is_valid(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_is_valid")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_mesh_get_is_valid (sk_mesh_t mesh);

	// sk_mesh_mode_t sk_mesh_get_mode(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_mode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKMeshMode sk_mesh_get_mode (sk_mesh_t mesh);

	// size_t sk_mesh_get_vertex_count(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_vertex_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_get_vertex_count (sk_mesh_t mesh);

	// size_t sk_mesh_get_vertex_offset(const sk_mesh_t* mesh)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_vertex_offset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_get_vertex_offset (sk_mesh_t mesh);

	// sk_mesh_index_buffer_t* sk_mesh_index_buffer_copy(const sk_mesh_index_buffer_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_index_buffer_t sk_mesh_index_buffer_copy (sk_mesh_index_buffer_t buffer);

	// size_t sk_mesh_index_buffer_get_size(const sk_mesh_index_buffer_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_index_buffer_get_size (sk_mesh_index_buffer_t buffer);

	// sk_mesh_index_buffer_t* sk_mesh_index_buffer_make(const void* data, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_index_buffer_t sk_mesh_index_buffer_make (void* data, /* size_t */ IntPtr size);

	// bool sk_mesh_index_buffer_update(sk_mesh_index_buffer_t* buffer, gr_direct_context_t* context, const void* data, size_t offset, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_update")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_mesh_index_buffer_update (sk_mesh_index_buffer_t buffer, gr_direct_context_t context, void* data, /* size_t */ IntPtr offset, /* size_t */ IntPtr size);

	// sk_mesh_t* sk_mesh_make(sk_meshspecification_t* spec, const sk_mesh_make_args_t* args, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_t sk_mesh_make (sk_meshspecification_t spec, SKMeshMakeArgsNative* args, sk_string_t error);

	// sk_mesh_t* sk_mesh_make_indexed(sk_meshspecification_t* spec, const sk_mesh_make_indexed_args_t* args, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_make_indexed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_t sk_mesh_make_indexed (sk_meshspecification_t spec, SKMeshMakeIndexedArgsNative* args, sk_string_t error);

	// sk_mesh_vertex_buffer_t* sk_mesh_vertex_buffer_copy(const sk_mesh_vertex_buffer_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_copy (sk_mesh_vertex_buffer_t buffer);

	// size_t sk_mesh_vertex_buffer_get_size(const sk_mesh_vertex_buffer_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_mesh_vertex_buffer_get_size (sk_mesh_vertex_buffer_t buffer);

	// sk_mesh_vertex_buffer_t* sk_mesh_vertex_buffer_make(const void* data, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_make (void* data, /* size_t */ IntPtr size);

	// bool sk_mesh_vertex_buffer_update(sk_mesh_vertex_buffer_t* buffer, gr_direct_context_t* context, const void* data, size_t offset, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_update")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_mesh_vertex_buffer_update (sk_mesh_vertex_buffer_t buffer, gr_direct_context_t context, void* data, /* size_t */ IntPtr offset, /* size_t */ IntPtr size);

	// void sk_meshspecification_get_child_from_index(const sk_meshspecification_t* spec, int index, sk_runtimeeffect_child_t* cchild)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_child_from_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_get_child_from_index (sk_meshspecification_t spec, Int32 index, SKRuntimeEffectChildNative* cchild);

	// void sk_meshspecification_get_child_name(const sk_meshspecification_t* spec, int index, sk_string_t* name)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_child_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_get_child_name (sk_meshspecification_t spec, Int32 index, sk_string_t name);

	// size_t sk_meshspecification_get_children_size(const sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_children_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_meshspecification_get_children_size (sk_meshspecification_t spec);

	// sk_colorspace_t* sk_meshspecification_get_colorspace(const sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_colorspace")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorspace_t sk_meshspecification_get_colorspace (sk_meshspecification_t spec);

	// size_t sk_meshspecification_get_stride(const sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_stride")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_meshspecification_get_stride (sk_meshspecification_t spec);

	// size_t sk_meshspecification_get_uniform_byte_size(const sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_byte_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_meshspecification_get_uniform_byte_size (sk_meshspecification_t spec);

	// void sk_meshspecification_get_uniform_from_index(const sk_meshspecification_t* spec, int index, sk_runtimeeffect_uniform_t* cuniform)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_from_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_get_uniform_from_index (sk_meshspecification_t spec, Int32 index, SKRuntimeEffectUniformNative* cuniform);

	// void sk_meshspecification_get_uniform_name(const sk_meshspecification_t* spec, int index, sk_string_t* name)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_name")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_get_uniform_name (sk_meshspecification_t spec, Int32 index, sk_string_t name);

	// size_t sk_meshspecification_get_uniforms_size(const sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniforms_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_meshspecification_get_uniforms_size (sk_meshspecification_t spec);

	// sk_meshspecification_t* sk_meshspecification_make(const sk_meshspecification_attribute_t* attributes, size_t attributeCount, size_t vertexStride, const sk_meshspecification_varying_t* varyings, size_t varyingCount, const sk_string_t* vs, const sk_string_t* fs, sk_colorspace_t* cs, sk_alphatype_t at, sk_string_t* error)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_meshspecification_t sk_meshspecification_make (SKMeshSpecificationAttributeNative* attributes, /* size_t */ IntPtr attributeCount, /* size_t */ IntPtr vertexStride, SKMeshSpecificationVaryingNative* varyings, /* size_t */ IntPtr varyingCount, sk_string_t vs, sk_string_t fs, sk_colorspace_t cs, SKAlphaType at, sk_string_t error);

	// void sk_meshspecification_ref(sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_ref (sk_meshspecification_t spec);

	// void sk_meshspecification_unref(sk_meshspecification_t* spec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_meshspecification_unref (sk_meshspecification_t spec);

	#endregion

}
