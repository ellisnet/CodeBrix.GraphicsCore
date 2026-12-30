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
	internal static void sk_mesh_delete (sk_mesh_t mesh) =>
		Backend.sk_mesh_delete (mesh);

	// void sk_mesh_get_bounds(const sk_mesh_t* mesh, sk_rect_t* bounds)
	internal static void sk_mesh_get_bounds (sk_mesh_t mesh, GfxRect* bounds) =>
		Backend.sk_mesh_get_bounds (NativeHandle.Live (mesh, "GfxMesh"), bounds);

	// size_t sk_mesh_get_index_count(const sk_mesh_t* mesh)
	internal static IntPtr sk_mesh_get_index_count (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_index_count (NativeHandle.Live (mesh, "GfxMesh"));

	// size_t sk_mesh_get_index_offset(const sk_mesh_t* mesh)
	internal static IntPtr sk_mesh_get_index_offset (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_index_offset (NativeHandle.Live (mesh, "GfxMesh"));

	// bool sk_mesh_get_is_valid(const sk_mesh_t* mesh)
	internal static bool sk_mesh_get_is_valid (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_is_valid (NativeHandle.Live (mesh, "GfxMesh"));

	// sk_mesh_mode_t sk_mesh_get_mode(const sk_mesh_t* mesh)
	internal static GfxMeshMode sk_mesh_get_mode (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_mode (NativeHandle.Live (mesh, "GfxMesh"));

	// size_t sk_mesh_get_vertex_count(const sk_mesh_t* mesh)
	internal static IntPtr sk_mesh_get_vertex_count (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_vertex_count (NativeHandle.Live (mesh, "GfxMesh"));

	// size_t sk_mesh_get_vertex_offset(const sk_mesh_t* mesh)
	internal static IntPtr sk_mesh_get_vertex_offset (sk_mesh_t mesh) =>
		Backend.sk_mesh_get_vertex_offset (NativeHandle.Live (mesh, "GfxMesh"));

	// sk_mesh_index_buffer_t* sk_mesh_index_buffer_copy(const sk_mesh_index_buffer_t* buffer)
	internal static sk_mesh_index_buffer_t sk_mesh_index_buffer_copy (sk_mesh_index_buffer_t buffer) =>
		Backend.sk_mesh_index_buffer_copy (buffer);

	// size_t sk_mesh_index_buffer_get_size(const sk_mesh_index_buffer_t* buffer)
	internal static IntPtr sk_mesh_index_buffer_get_size (sk_mesh_index_buffer_t buffer) =>
		Backend.sk_mesh_index_buffer_get_size (NativeHandle.Live (buffer, "GfxMeshIndexBuffer"));

	// sk_mesh_index_buffer_t* sk_mesh_index_buffer_make(const void* data, size_t size)
	internal static sk_mesh_index_buffer_t sk_mesh_index_buffer_make (void* data, IntPtr size) =>
		Backend.sk_mesh_index_buffer_make (data, size);

	// bool sk_mesh_index_buffer_update(sk_mesh_index_buffer_t* buffer, gr_direct_context_t* context, const void* data, size_t offset, size_t size)
	internal static bool sk_mesh_index_buffer_update (sk_mesh_index_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		Backend.sk_mesh_index_buffer_update (NativeHandle.Live (buffer, "GfxMeshIndexBuffer"), context, data, offset, size);

	// sk_mesh_t* sk_mesh_make(sk_meshspecification_t* spec, const sk_mesh_make_args_t* args, sk_string_t* error)
	internal static sk_mesh_t sk_mesh_make (sk_meshspecification_t spec, GfxMeshMakeArgsNative* args, sk_string_t error) =>
		Backend.sk_mesh_make (spec, args, error);

	// sk_mesh_t* sk_mesh_make_indexed(sk_meshspecification_t* spec, const sk_mesh_make_indexed_args_t* args, sk_string_t* error)
	internal static sk_mesh_t sk_mesh_make_indexed (sk_meshspecification_t spec, GfxMeshMakeIndexedArgsNative* args, sk_string_t error) =>
		Backend.sk_mesh_make_indexed (spec, args, error);

	// sk_mesh_vertex_buffer_t* sk_mesh_vertex_buffer_copy(const sk_mesh_vertex_buffer_t* buffer)
	internal static sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_copy (sk_mesh_vertex_buffer_t buffer) =>
		Backend.sk_mesh_vertex_buffer_copy (buffer);

	// size_t sk_mesh_vertex_buffer_get_size(const sk_mesh_vertex_buffer_t* buffer)
	internal static IntPtr sk_mesh_vertex_buffer_get_size (sk_mesh_vertex_buffer_t buffer) =>
		Backend.sk_mesh_vertex_buffer_get_size (NativeHandle.Live (buffer, "GfxMeshVertexBuffer"));

	// sk_mesh_vertex_buffer_t* sk_mesh_vertex_buffer_make(const void* data, size_t size)
	internal static sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_make (void* data, IntPtr size) =>
		Backend.sk_mesh_vertex_buffer_make (data, size);

	// bool sk_mesh_vertex_buffer_update(sk_mesh_vertex_buffer_t* buffer, gr_direct_context_t* context, const void* data, size_t offset, size_t size)
	internal static bool sk_mesh_vertex_buffer_update (sk_mesh_vertex_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		Backend.sk_mesh_vertex_buffer_update (NativeHandle.Live (buffer, "GfxMeshVertexBuffer"), context, data, offset, size);

	// void sk_meshspecification_get_child_from_index(const sk_meshspecification_t* spec, int index, sk_runtimeeffect_child_t* cchild)
	internal static void sk_meshspecification_get_child_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		Backend.sk_meshspecification_get_child_from_index (NativeHandle.Live (spec, "GfxMeshSpecification"), index, cchild);

	// void sk_meshspecification_get_child_name(const sk_meshspecification_t* spec, int index, sk_string_t* name)
	internal static void sk_meshspecification_get_child_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		Backend.sk_meshspecification_get_child_name (NativeHandle.Live (spec, "GfxMeshSpecification"), index, NativeHandle.Live (name, "GfxString"));

	// size_t sk_meshspecification_get_children_size(const sk_meshspecification_t* spec)
	internal static IntPtr sk_meshspecification_get_children_size (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_get_children_size (NativeHandle.Live (spec, "GfxMeshSpecification"));

	// sk_colorspace_t* sk_meshspecification_get_colorspace(const sk_meshspecification_t* spec)
	internal static sk_colorspace_t sk_meshspecification_get_colorspace (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_get_colorspace (NativeHandle.Live (spec, "GfxMeshSpecification"));

	// size_t sk_meshspecification_get_stride(const sk_meshspecification_t* spec)
	internal static IntPtr sk_meshspecification_get_stride (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_get_stride (NativeHandle.Live (spec, "GfxMeshSpecification"));

	// size_t sk_meshspecification_get_uniform_byte_size(const sk_meshspecification_t* spec)
	internal static IntPtr sk_meshspecification_get_uniform_byte_size (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_get_uniform_byte_size (NativeHandle.Live (spec, "GfxMeshSpecification"));

	// void sk_meshspecification_get_uniform_from_index(const sk_meshspecification_t* spec, int index, sk_runtimeeffect_uniform_t* cuniform)
	internal static void sk_meshspecification_get_uniform_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		Backend.sk_meshspecification_get_uniform_from_index (NativeHandle.Live (spec, "GfxMeshSpecification"), index, cuniform);

	// void sk_meshspecification_get_uniform_name(const sk_meshspecification_t* spec, int index, sk_string_t* name)
	internal static void sk_meshspecification_get_uniform_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		Backend.sk_meshspecification_get_uniform_name (NativeHandle.Live (spec, "GfxMeshSpecification"), index, NativeHandle.Live (name, "GfxString"));

	// size_t sk_meshspecification_get_uniforms_size(const sk_meshspecification_t* spec)
	internal static IntPtr sk_meshspecification_get_uniforms_size (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_get_uniforms_size (NativeHandle.Live (spec, "GfxMeshSpecification"));

	// sk_meshspecification_t* sk_meshspecification_make(const sk_meshspecification_attribute_t* attributes, size_t attributeCount, size_t vertexStride, const sk_meshspecification_varying_t* varyings, size_t varyingCount, const sk_string_t* vs, const sk_string_t* fs, sk_colorspace_t* cs, sk_alphatype_t at, sk_string_t* error)
	internal static sk_meshspecification_t sk_meshspecification_make (GfxMeshSpecificationAttributeNative* attributes, IntPtr attributeCount, IntPtr vertexStride, GfxMeshSpecificationVaryingNative* varyings, IntPtr varyingCount, sk_string_t vs, sk_string_t fs, sk_colorspace_t cs, GfxAlphaType at, sk_string_t error) =>
		Backend.sk_meshspecification_make (attributes, attributeCount, vertexStride, varyings, varyingCount, NativeHandle.Live (vs, "GfxString"), NativeHandle.Live (fs, "GfxString"), cs, at, error);

	// void sk_meshspecification_ref(sk_meshspecification_t* spec)
	internal static void sk_meshspecification_ref (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_ref (spec);

	// void sk_meshspecification_unref(sk_meshspecification_t* spec)
	internal static void sk_meshspecification_unref (sk_meshspecification_t spec) =>
		Backend.sk_meshspecification_unref (spec);

	#endregion

}
