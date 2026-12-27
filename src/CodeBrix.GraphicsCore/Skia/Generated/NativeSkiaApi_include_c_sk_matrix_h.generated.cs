using System;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_matrix_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_matrix_concat (GfxMatrix* result, GfxMatrix* first, GfxMatrix* second) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_concat));

	internal virtual void sk_matrix_map_points (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_points));

	internal virtual Single sk_matrix_map_radius (GfxMatrix* matrix, Single radius) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_radius));

	internal virtual void sk_matrix_map_rect (GfxMatrix* matrix, GfxRect* dest, GfxRect* source) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_rect));

	internal virtual void sk_matrix_map_vector (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_vector));

	internal virtual void sk_matrix_map_vectors (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_vectors));

	internal virtual void sk_matrix_map_xy (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_map_xy));

	internal virtual void sk_matrix_post_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_post_concat));

	internal virtual void sk_matrix_pre_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_pre_concat));

	internal virtual bool sk_matrix_try_invert (GfxMatrix* matrix, GfxMatrix* result) =>
		throw NativeBackend.NotSupported (nameof (sk_matrix_try_invert));
}
