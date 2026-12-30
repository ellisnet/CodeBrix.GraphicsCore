using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_path_t = System.IntPtr;
using sk_region_cliperator_t = System.IntPtr;
using sk_region_iterator_t = System.IntPtr;
using sk_region_spanerator_t = System.IntPtr;
using sk_region_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_region.h

	// void sk_region_cliperator_delete(sk_region_cliperator_t* iter)
	internal static void sk_region_cliperator_delete (sk_region_cliperator_t iter) =>
		Backend.sk_region_cliperator_delete (iter);

	// bool sk_region_cliperator_done(sk_region_cliperator_t* iter)
	internal static bool sk_region_cliperator_done (sk_region_cliperator_t iter) =>
		Backend.sk_region_cliperator_done (NativeHandle.Live (iter, "GfxRegion.ClipIterator"));

	// sk_region_cliperator_t* sk_region_cliperator_new(const sk_region_t* region, const sk_irect_t* clip)
	internal static sk_region_cliperator_t sk_region_cliperator_new (sk_region_t region, GfxRectI* clip) =>
		Backend.sk_region_cliperator_new (NativeHandle.Live (region, "GfxRegion"), clip);

	// void sk_region_cliperator_next(sk_region_cliperator_t* iter)
	internal static void sk_region_cliperator_next (sk_region_cliperator_t iter) =>
		Backend.sk_region_cliperator_next (NativeHandle.Live (iter, "GfxRegion.ClipIterator"));

	// void sk_region_cliperator_rect(const sk_region_cliperator_t* iter, sk_irect_t* rect)
	internal static void sk_region_cliperator_rect (sk_region_cliperator_t iter, GfxRectI* rect) =>
		Backend.sk_region_cliperator_rect (NativeHandle.Live (iter, "GfxRegion.ClipIterator"), rect);

	// bool sk_region_contains(const sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_contains (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_contains (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (region, "GfxRegion"));

	// bool sk_region_contains_point(const sk_region_t* r, int x, int y)
	internal static bool sk_region_contains_point (sk_region_t r, Int32 x, Int32 y) =>
		Backend.sk_region_contains_point (NativeHandle.Live (r, "GfxRegion"), x, y);

	// bool sk_region_contains_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_contains_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_contains_rect (NativeHandle.Live (r, "GfxRegion"), rect);

	// void sk_region_delete(sk_region_t* r)
	internal static void sk_region_delete (sk_region_t r) =>
		Backend.sk_region_delete (r);

	// bool sk_region_get_boundary_path(const sk_region_t* r, sk_path_t* path)
	internal static bool sk_region_get_boundary_path (sk_region_t r, sk_path_t path) =>
		Backend.sk_region_get_boundary_path (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (path, "GfxPath"));

	// void sk_region_get_bounds(const sk_region_t* r, sk_irect_t* rect)
	internal static void sk_region_get_bounds (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_get_bounds (NativeHandle.Live (r, "GfxRegion"), rect);

	// bool sk_region_intersects(const sk_region_t* r, const sk_region_t* src)
	internal static bool sk_region_intersects (sk_region_t r, sk_region_t src) =>
		Backend.sk_region_intersects (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (src, "GfxRegion"));

	// bool sk_region_intersects_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_intersects_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_intersects_rect (NativeHandle.Live (r, "GfxRegion"), rect);

	// bool sk_region_is_complex(const sk_region_t* r)
	internal static bool sk_region_is_complex (sk_region_t r) =>
		Backend.sk_region_is_complex (NativeHandle.Live (r, "GfxRegion"));

	// bool sk_region_is_empty(const sk_region_t* r)
	internal static bool sk_region_is_empty (sk_region_t r) =>
		Backend.sk_region_is_empty (NativeHandle.Live (r, "GfxRegion"));

	// bool sk_region_is_rect(const sk_region_t* r)
	internal static bool sk_region_is_rect (sk_region_t r) =>
		Backend.sk_region_is_rect (NativeHandle.Live (r, "GfxRegion"));

	// void sk_region_iterator_delete(sk_region_iterator_t* iter)
	internal static void sk_region_iterator_delete (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_delete (iter);

	// bool sk_region_iterator_done(const sk_region_iterator_t* iter)
	internal static bool sk_region_iterator_done (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_done (NativeHandle.Live (iter, "GfxRegion.RectIterator"));

	// sk_region_iterator_t* sk_region_iterator_new(const sk_region_t* region)
	internal static sk_region_iterator_t sk_region_iterator_new (sk_region_t region) =>
		Backend.sk_region_iterator_new (NativeHandle.Live (region, "GfxRegion"));

	// void sk_region_iterator_next(sk_region_iterator_t* iter)
	internal static void sk_region_iterator_next (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_next (NativeHandle.Live (iter, "GfxRegion.RectIterator"));

	// void sk_region_iterator_rect(const sk_region_iterator_t* iter, sk_irect_t* rect)
	internal static void sk_region_iterator_rect (sk_region_iterator_t iter, GfxRectI* rect) =>
		Backend.sk_region_iterator_rect (NativeHandle.Live (iter, "GfxRegion.RectIterator"), rect);

	// bool sk_region_iterator_rewind(sk_region_iterator_t* iter)
	internal static bool sk_region_iterator_rewind (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_rewind (NativeHandle.Live (iter, "GfxRegion.RectIterator"));

	// sk_region_t* sk_region_new()
	internal static sk_region_t sk_region_new () =>
		Backend.sk_region_new ();

	// bool sk_region_op(sk_region_t* r, const sk_region_t* region, sk_region_op_t op)
	internal static bool sk_region_op (sk_region_t r, sk_region_t region, GfxRegionOperation op) =>
		Backend.sk_region_op (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (region, "GfxRegion"), op);

	// bool sk_region_op_rect(sk_region_t* r, const sk_irect_t* rect, sk_region_op_t op)
	internal static bool sk_region_op_rect (sk_region_t r, GfxRectI* rect, GfxRegionOperation op) =>
		Backend.sk_region_op_rect (NativeHandle.Live (r, "GfxRegion"), rect, op);

	// bool sk_region_quick_contains(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_quick_contains (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_quick_contains (NativeHandle.Live (r, "GfxRegion"), rect);

	// bool sk_region_quick_reject(const sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_quick_reject (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_quick_reject (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (region, "GfxRegion"));

	// bool sk_region_quick_reject_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_quick_reject_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_quick_reject_rect (NativeHandle.Live (r, "GfxRegion"), rect);

	// bool sk_region_set_empty(sk_region_t* r)
	internal static bool sk_region_set_empty (sk_region_t r) =>
		Backend.sk_region_set_empty (NativeHandle.Live (r, "GfxRegion"));

	// bool sk_region_set_path(sk_region_t* r, const sk_path_t* t, const sk_region_t* clip)
	internal static bool sk_region_set_path (sk_region_t r, sk_path_t t, sk_region_t clip) =>
		Backend.sk_region_set_path (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (t, "GfxPath"), NativeHandle.Live (clip, "GfxRegion"));

	// bool sk_region_set_rect(sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_set_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_set_rect (NativeHandle.Live (r, "GfxRegion"), rect);

	// bool sk_region_set_rects(sk_region_t* r, const sk_irect_t* rects, int count)
	internal static bool sk_region_set_rects (sk_region_t r, GfxRectI* rects, Int32 count) =>
		Backend.sk_region_set_rects (NativeHandle.Live (r, "GfxRegion"), rects, count);

	// bool sk_region_set_region(sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_set_region (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_set_region (NativeHandle.Live (r, "GfxRegion"), NativeHandle.Live (region, "GfxRegion"));

	// void sk_region_spanerator_delete(sk_region_spanerator_t* iter)
	internal static void sk_region_spanerator_delete (sk_region_spanerator_t iter) =>
		Backend.sk_region_spanerator_delete (iter);

	// sk_region_spanerator_t* sk_region_spanerator_new(const sk_region_t* region, int y, int left, int right)
	internal static sk_region_spanerator_t sk_region_spanerator_new (sk_region_t region, Int32 y, Int32 left, Int32 right) =>
		Backend.sk_region_spanerator_new (NativeHandle.Live (region, "GfxRegion"), y, left, right);

	// bool sk_region_spanerator_next(sk_region_spanerator_t* iter, int* left, int* right)
	internal static bool sk_region_spanerator_next (sk_region_spanerator_t iter, Int32* left, Int32* right) =>
		Backend.sk_region_spanerator_next (NativeHandle.Live (iter, "GfxRegion.SpanIterator"), left, right);

	// void sk_region_translate(sk_region_t* r, int x, int y)
	internal static void sk_region_translate (sk_region_t r, Int32 x, Int32 y) =>
		Backend.sk_region_translate (r, x, y);

	#endregion

}
