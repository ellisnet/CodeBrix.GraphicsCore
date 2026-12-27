using System;
using sk_path_t = System.IntPtr;
using sk_region_cliperator_t = System.IntPtr;
using sk_region_iterator_t = System.IntPtr;
using sk_region_spanerator_t = System.IntPtr;
using sk_region_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_region_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_region_cliperator_delete (sk_region_cliperator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_cliperator_delete));

	internal virtual bool sk_region_cliperator_done (sk_region_cliperator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_cliperator_done));

	internal virtual sk_region_cliperator_t sk_region_cliperator_new (sk_region_t region, GfxRectI* clip) =>
		throw NativeBackend.NotSupported (nameof (sk_region_cliperator_new));

	internal virtual void sk_region_cliperator_next (sk_region_cliperator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_cliperator_next));

	internal virtual void sk_region_cliperator_rect (sk_region_cliperator_t iter, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_cliperator_rect));

	internal virtual bool sk_region_contains (sk_region_t r, sk_region_t region) =>
		throw NativeBackend.NotSupported (nameof (sk_region_contains));

	internal virtual bool sk_region_contains_point (sk_region_t r, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_region_contains_point));

	internal virtual bool sk_region_contains_rect (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_contains_rect));

	internal virtual void sk_region_delete (sk_region_t r) =>
		throw NativeBackend.NotSupported (nameof (sk_region_delete));

	internal virtual bool sk_region_get_boundary_path (sk_region_t r, sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_region_get_boundary_path));

	internal virtual void sk_region_get_bounds (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_get_bounds));

	internal virtual bool sk_region_intersects (sk_region_t r, sk_region_t src) =>
		throw NativeBackend.NotSupported (nameof (sk_region_intersects));

	internal virtual bool sk_region_intersects_rect (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_intersects_rect));

	internal virtual bool sk_region_is_complex (sk_region_t r) =>
		throw NativeBackend.NotSupported (nameof (sk_region_is_complex));

	internal virtual bool sk_region_is_empty (sk_region_t r) =>
		throw NativeBackend.NotSupported (nameof (sk_region_is_empty));

	internal virtual bool sk_region_is_rect (sk_region_t r) =>
		throw NativeBackend.NotSupported (nameof (sk_region_is_rect));

	internal virtual void sk_region_iterator_delete (sk_region_iterator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_delete));

	internal virtual bool sk_region_iterator_done (sk_region_iterator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_done));

	internal virtual sk_region_iterator_t sk_region_iterator_new (sk_region_t region) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_new));

	internal virtual void sk_region_iterator_next (sk_region_iterator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_next));

	internal virtual void sk_region_iterator_rect (sk_region_iterator_t iter, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_rect));

	internal virtual bool sk_region_iterator_rewind (sk_region_iterator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_iterator_rewind));

	internal virtual sk_region_t sk_region_new () =>
		throw NativeBackend.NotSupported (nameof (sk_region_new));

	internal virtual bool sk_region_op (sk_region_t r, sk_region_t region, GfxRegionOperation op) =>
		throw NativeBackend.NotSupported (nameof (sk_region_op));

	internal virtual bool sk_region_op_rect (sk_region_t r, GfxRectI* rect, GfxRegionOperation op) =>
		throw NativeBackend.NotSupported (nameof (sk_region_op_rect));

	internal virtual bool sk_region_quick_contains (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_quick_contains));

	internal virtual bool sk_region_quick_reject (sk_region_t r, sk_region_t region) =>
		throw NativeBackend.NotSupported (nameof (sk_region_quick_reject));

	internal virtual bool sk_region_quick_reject_rect (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_quick_reject_rect));

	internal virtual bool sk_region_set_empty (sk_region_t r) =>
		throw NativeBackend.NotSupported (nameof (sk_region_set_empty));

	internal virtual bool sk_region_set_path (sk_region_t r, sk_path_t t, sk_region_t clip) =>
		throw NativeBackend.NotSupported (nameof (sk_region_set_path));

	internal virtual bool sk_region_set_rect (sk_region_t r, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_region_set_rect));

	internal virtual bool sk_region_set_rects (sk_region_t r, GfxRectI* rects, Int32 count) =>
		throw NativeBackend.NotSupported (nameof (sk_region_set_rects));

	internal virtual bool sk_region_set_region (sk_region_t r, sk_region_t region) =>
		throw NativeBackend.NotSupported (nameof (sk_region_set_region));

	internal virtual void sk_region_spanerator_delete (sk_region_spanerator_t iter) =>
		throw NativeBackend.NotSupported (nameof (sk_region_spanerator_delete));

	internal virtual sk_region_spanerator_t sk_region_spanerator_new (sk_region_t region, Int32 y, Int32 left, Int32 right) =>
		throw NativeBackend.NotSupported (nameof (sk_region_spanerator_new));

	internal virtual bool sk_region_spanerator_next (sk_region_spanerator_t iter, Int32* left, Int32* right) =>
		throw NativeBackend.NotSupported (nameof (sk_region_spanerator_next));

	internal virtual void sk_region_translate (sk_region_t r, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_region_translate));
}
