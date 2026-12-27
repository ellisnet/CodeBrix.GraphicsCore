using System;
using gr_direct_context_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_mesh_index_buffer_t = System.IntPtr;
using sk_mesh_t = System.IntPtr;
using sk_mesh_vertex_buffer_t = System.IntPtr;
using sk_meshspecification_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_mesh_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_mesh_delete (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_delete));

	internal virtual void sk_mesh_get_bounds (sk_mesh_t mesh, GfxRect* bounds) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_bounds));

	internal virtual IntPtr sk_mesh_get_index_count (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_index_count));

	internal virtual IntPtr sk_mesh_get_index_offset (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_index_offset));

	internal virtual bool sk_mesh_get_is_valid (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_is_valid));

	internal virtual GfxMeshMode sk_mesh_get_mode (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_mode));

	internal virtual IntPtr sk_mesh_get_vertex_count (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_vertex_count));

	internal virtual IntPtr sk_mesh_get_vertex_offset (sk_mesh_t mesh) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_get_vertex_offset));

	internal virtual sk_mesh_index_buffer_t sk_mesh_index_buffer_copy (sk_mesh_index_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_index_buffer_copy));

	internal virtual IntPtr sk_mesh_index_buffer_get_size (sk_mesh_index_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_index_buffer_get_size));

	internal virtual sk_mesh_index_buffer_t sk_mesh_index_buffer_make (void* data, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_index_buffer_make));

	internal virtual bool sk_mesh_index_buffer_update (sk_mesh_index_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_index_buffer_update));

	internal virtual sk_mesh_t sk_mesh_make (sk_meshspecification_t spec, GfxMeshMakeArgsNative* args, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_make));

	internal virtual sk_mesh_t sk_mesh_make_indexed (sk_meshspecification_t spec, GfxMeshMakeIndexedArgsNative* args, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_make_indexed));

	internal virtual sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_copy (sk_mesh_vertex_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_vertex_buffer_copy));

	internal virtual IntPtr sk_mesh_vertex_buffer_get_size (sk_mesh_vertex_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_vertex_buffer_get_size));

	internal virtual sk_mesh_vertex_buffer_t sk_mesh_vertex_buffer_make (void* data, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_vertex_buffer_make));

	internal virtual bool sk_mesh_vertex_buffer_update (sk_mesh_vertex_buffer_t buffer, gr_direct_context_t context, void* data, IntPtr offset, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_mesh_vertex_buffer_update));

	internal virtual void sk_meshspecification_get_child_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectChildNative* cchild) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_child_from_index));

	internal virtual void sk_meshspecification_get_child_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_child_name));

	internal virtual IntPtr sk_meshspecification_get_children_size (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_children_size));

	internal virtual sk_colorspace_t sk_meshspecification_get_colorspace (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_colorspace));

	internal virtual IntPtr sk_meshspecification_get_stride (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_stride));

	internal virtual IntPtr sk_meshspecification_get_uniform_byte_size (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_uniform_byte_size));

	internal virtual void sk_meshspecification_get_uniform_from_index (sk_meshspecification_t spec, Int32 index, GfxRuntimeEffectUniformNative* cuniform) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_uniform_from_index));

	internal virtual void sk_meshspecification_get_uniform_name (sk_meshspecification_t spec, Int32 index, sk_string_t name) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_uniform_name));

	internal virtual IntPtr sk_meshspecification_get_uniforms_size (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_get_uniforms_size));

	internal virtual sk_meshspecification_t sk_meshspecification_make (GfxMeshSpecificationAttributeNative* attributes, IntPtr attributeCount, IntPtr vertexStride, GfxMeshSpecificationVaryingNative* varyings, IntPtr varyingCount, sk_string_t vs, sk_string_t fs, sk_colorspace_t cs, GfxAlphaType at, sk_string_t error) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_make));

	internal virtual void sk_meshspecification_ref (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_ref));

	internal virtual void sk_meshspecification_unref (sk_meshspecification_t spec) =>
		throw NativeBackend.NotSupported (nameof (sk_meshspecification_unref));
}
