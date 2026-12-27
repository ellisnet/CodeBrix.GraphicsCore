using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using gr_direct_context_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_mesh_index_buffer_t = System.IntPtr;
using sk_mesh_t = System.IntPtr;
using sk_mesh_vertex_buffer_t = System.IntPtr;
using sk_meshspecification_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_mesh_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_mesh_delete (sk_mesh_t mesh) =>
		Native.sk_mesh_delete (mesh);

	internal override void sk_mesh_get_bounds (sk_mesh_t mesh, GfxRect* bounds) =>
		Native.sk_mesh_get_bounds (mesh, bounds);

	internal override IntPtr sk_mesh_get_index_count (sk_mesh_t mesh) =>
		Native.sk_mesh_get_index_count (mesh);

	internal override IntPtr sk_mesh_get_index_offset (sk_mesh_t mesh) =>
		Native.sk_mesh_get_index_offset (mesh);

	internal override bool sk_mesh_get_is_valid (sk_mesh_t mesh) =>
		Native.sk_mesh_get_is_valid (mesh);

	internal override GfxMeshMode sk_mesh_get_mode (sk_mesh_t mesh) =>
		Native.sk_mesh_get_mode (mesh);

	internal override IntPtr sk_mesh_get_vertex_count (sk_mesh_t mesh) =>
		Native.sk_mesh_get_vertex_count (mesh);

	internal override IntPtr sk_mesh_get_vertex_offset (sk_mesh_t mesh) =>
		Native.sk_mesh_get_vertex_offset (mesh);

	internal override sk_mesh_index_buffer_t sk_mesh_index_buffer_copy (sk_mesh_index_buffer_t buffer) =>
		Native.sk_mesh_index_buffer_copy (buffer);

	internal override IntPtr sk_mesh_index_buffer_get_size (sk_mesh_index_buffer_t buffer) =>
		Native.sk_mesh_index_buffer_get_size (buffer);

	internal override sk_mesh_index_buffer_t sk_mesh_index_buffer_make (void* data, IntPtr size) =>
		Native.sk_mesh_index_buffer_make (data, size);

	internal override bool sk_mesh_index_buffer_update (sk_mesh_index_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		Native.sk_mesh_index_buffer_update (buffer, context, data, offset, size);

	internal override sk_mesh_t sk_mesh_make (sk_meshspecification_t spec, GfxMeshMakeArgsNative* args, sk_string_t error) =>
		Native.sk_mesh_make (spec, args, error);

	internal override sk_mesh_t sk_mesh_make_indexed (sk_meshspecification_t spec, GfxMeshMakeIndexedArgsNative* args, sk_string_t error) =>
		Native.sk_mesh_make_indexed (spec, args, error);

	internal override sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_copy (sk_mesh_vertex_buffer_t buffer) =>
		Native.sk_mesh_vertex_buffer_copy (buffer);

	internal override IntPtr sk_mesh_vertex_buffer_get_size (sk_mesh_vertex_buffer_t buffer) =>
		Native.sk_mesh_vertex_buffer_get_size (buffer);

	internal override sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_make (void* data, IntPtr size) =>
		Native.sk_mesh_vertex_buffer_make (data, size);

	internal override bool sk_mesh_vertex_buffer_update (sk_mesh_vertex_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		Native.sk_mesh_vertex_buffer_update (buffer, context, data, offset, size);

	internal override void sk_meshspecification_get_child_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		Native.sk_meshspecification_get_child_from_index (spec, index, cchild);

	internal override void sk_meshspecification_get_child_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		Native.sk_meshspecification_get_child_name (spec, index, name);

	internal override IntPtr sk_meshspecification_get_children_size (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_get_children_size (spec);

	internal override sk_colorspace_t sk_meshspecification_get_colorspace (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_get_colorspace (spec);

	internal override IntPtr sk_meshspecification_get_stride (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_get_stride (spec);

	internal override IntPtr sk_meshspecification_get_uniform_byte_size (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_get_uniform_byte_size (spec);

	internal override void sk_meshspecification_get_uniform_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		Native.sk_meshspecification_get_uniform_from_index (spec, index, cuniform);

	internal override void sk_meshspecification_get_uniform_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		Native.sk_meshspecification_get_uniform_name (spec, index, name);

	internal override IntPtr sk_meshspecification_get_uniforms_size (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_get_uniforms_size (spec);

	internal override sk_meshspecification_t sk_meshspecification_make (GfxMeshSpecificationAttributeNative* attributes, IntPtr attributeCount, IntPtr vertexStride, GfxMeshSpecificationVaryingNative* varyings, IntPtr varyingCount, sk_string_t vs, sk_string_t fs, sk_colorspace_t cs, GfxAlphaType at, sk_string_t error) =>
		Native.sk_meshspecification_make (attributes, attributeCount, vertexStride, varyings, varyingCount, vs, fs, cs, at, error);

	internal override void sk_meshspecification_ref (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_ref (spec);

	internal override void sk_meshspecification_unref (sk_meshspecification_t spec) =>
		Native.sk_meshspecification_unref (spec);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_mesh_delete (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_mesh_get_bounds (sk_mesh_t mesh, GfxRect* bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_index_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_get_index_count (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_index_offset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_get_index_offset (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_mesh_get_is_valid (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_mode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxMeshMode sk_mesh_get_mode (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_vertex_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_get_vertex_count (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_get_vertex_offset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_get_vertex_offset (sk_mesh_t mesh);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_index_buffer_t sk_mesh_index_buffer_copy (sk_mesh_index_buffer_t buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_index_buffer_get_size (sk_mesh_index_buffer_t buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_index_buffer_t sk_mesh_index_buffer_make (void* data, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_index_buffer_update")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_mesh_index_buffer_update (sk_mesh_index_buffer_t buffer, gr_direct_context_t context, void* data, /* size_t */ IntPtr offset, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_t sk_mesh_make (sk_meshspecification_t spec, GfxMeshMakeArgsNative* args, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_make_indexed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_t sk_mesh_make_indexed (sk_meshspecification_t spec, GfxMeshMakeIndexedArgsNative* args, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_copy (sk_mesh_vertex_buffer_t buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_mesh_vertex_buffer_get_size (sk_mesh_vertex_buffer_t buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_make (void* data, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_mesh_vertex_buffer_update")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_mesh_vertex_buffer_update (sk_mesh_vertex_buffer_t buffer, gr_direct_context_t context, void* data, /* size_t */ IntPtr offset, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_child_from_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_get_child_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectChildNative* cchild);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_child_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_get_child_name (sk_meshspecification_t spec, Int32 index, sk_string_t name);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_children_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_meshspecification_get_children_size (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_colorspace")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_meshspecification_get_colorspace (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_stride")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_meshspecification_get_stride (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_byte_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_meshspecification_get_uniform_byte_size (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_from_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_get_uniform_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectUniformNative* cuniform);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniform_name")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_get_uniform_name (sk_meshspecification_t spec, Int32 index, sk_string_t name);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_get_uniforms_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_meshspecification_get_uniforms_size (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_meshspecification_t sk_meshspecification_make (GfxMeshSpecificationAttributeNative* attributes, /* size_t */ IntPtr attributeCount, /* size_t */ IntPtr vertexStride, GfxMeshSpecificationVaryingNative* varyings, /* size_t */ IntPtr varyingCount, sk_string_t vs, sk_string_t fs, sk_colorspace_t cs, GfxAlphaType at, sk_string_t error);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_ref (sk_meshspecification_t spec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_meshspecification_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_meshspecification_unref (sk_meshspecification_t spec);
	}
}
