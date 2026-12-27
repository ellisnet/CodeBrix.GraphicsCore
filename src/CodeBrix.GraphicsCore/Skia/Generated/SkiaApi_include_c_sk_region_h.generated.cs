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
		Backend.sk_region_cliperator_done (iter);

	// sk_region_cliperator_t* sk_region_cliperator_new(const sk_region_t* region, const sk_irect_t* clip)
	internal static sk_region_cliperator_t sk_region_cliperator_new (sk_region_t region, GfxRectI* clip) =>
		Backend.sk_region_cliperator_new (region, clip);

	// void sk_region_cliperator_next(sk_region_cliperator_t* iter)
	internal static void sk_region_cliperator_next (sk_region_cliperator_t iter) =>
		Backend.sk_region_cliperator_next (iter);

	// void sk_region_cliperator_rect(const sk_region_cliperator_t* iter, sk_irect_t* rect)
	internal static void sk_region_cliperator_rect (sk_region_cliperator_t iter, GfxRectI* rect) =>
		Backend.sk_region_cliperator_rect (iter, rect);

	// bool sk_region_contains(const sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_contains (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_contains (r, region);

	// bool sk_region_contains_point(const sk_region_t* r, int x, int y)
	internal static bool sk_region_contains_point (sk_region_t r, Int32 x, Int32 y) =>
		Backend.sk_region_contains_point (r, x, y);

	// bool sk_region_contains_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_contains_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_contains_rect (r, rect);

	// void sk_region_delete(sk_region_t* r)
	internal static void sk_region_delete (sk_region_t r) =>
		Backend.sk_region_delete (r);

	// bool sk_region_get_boundary_path(const sk_region_t* r, sk_path_t* path)
	internal static bool sk_region_get_boundary_path (sk_region_t r, sk_path_t path) =>
		Backend.sk_region_get_boundary_path (r, path);

	// void sk_region_get_bounds(const sk_region_t* r, sk_irect_t* rect)
	internal static void sk_region_get_bounds (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_get_bounds (r, rect);

	// bool sk_region_intersects(const sk_region_t* r, const sk_region_t* src)
	internal static bool sk_region_intersects (sk_region_t r, sk_region_t src) =>
		Backend.sk_region_intersects (r, src);

	// bool sk_region_intersects_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_intersects_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_intersects_rect (r, rect);

	// bool sk_region_is_complex(const sk_region_t* r)
	internal static bool sk_region_is_complex (sk_region_t r) =>
		Backend.sk_region_is_complex (r);

	// bool sk_region_is_empty(const sk_region_t* r)
	internal static bool sk_region_is_empty (sk_region_t r) =>
		Backend.sk_region_is_empty (r);

	// bool sk_region_is_rect(const sk_region_t* r)
	internal static bool sk_region_is_rect (sk_region_t r) =>
		Backend.sk_region_is_rect (r);

	// void sk_region_iterator_delete(sk_region_iterator_t* iter)
	internal static void sk_region_iterator_delete (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_delete (iter);

	// bool sk_region_iterator_done(const sk_region_iterator_t* iter)
	internal static bool sk_region_iterator_done (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_done (iter);

	// sk_region_iterator_t* sk_region_iterator_new(const sk_region_t* region)
	internal static sk_region_iterator_t sk_region_iterator_new (sk_region_t region) =>
		Backend.sk_region_iterator_new (region);

	// void sk_region_iterator_next(sk_region_iterator_t* iter)
	internal static void sk_region_iterator_next (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_next (iter);

	// void sk_region_iterator_rect(const sk_region_iterator_t* iter, sk_irect_t* rect)
	internal static void sk_region_iterator_rect (sk_region_iterator_t iter, GfxRectI* rect) =>
		Backend.sk_region_iterator_rect (iter, rect);

	// bool sk_region_iterator_rewind(sk_region_iterator_t* iter)
	internal static bool sk_region_iterator_rewind (sk_region_iterator_t iter) =>
		Backend.sk_region_iterator_rewind (iter);

	// sk_region_t* sk_region_new()
	internal static sk_region_t sk_region_new () =>
		Backend.sk_region_new ();

	// bool sk_region_op(sk_region_t* r, const sk_region_t* region, sk_region_op_t op)
	internal static bool sk_region_op (sk_region_t r, sk_region_t region, GfxRegionOperation op) =>
		Backend.sk_region_op (r, region, op);

	// bool sk_region_op_rect(sk_region_t* r, const sk_irect_t* rect, sk_region_op_t op)
	internal static bool sk_region_op_rect (sk_region_t r, GfxRectI* rect, GfxRegionOperation op) =>
		Backend.sk_region_op_rect (r, rect, op);

	// bool sk_region_quick_contains(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_quick_contains (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_quick_contains (r, rect);

	// bool sk_region_quick_reject(const sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_quick_reject (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_quick_reject (r, region);

	// bool sk_region_quick_reject_rect(const sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_quick_reject_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_quick_reject_rect (r, rect);

	// bool sk_region_set_empty(sk_region_t* r)
	internal static bool sk_region_set_empty (sk_region_t r) =>
		Backend.sk_region_set_empty (r);

	// bool sk_region_set_path(sk_region_t* r, const sk_path_t* t, const sk_region_t* clip)
	internal static bool sk_region_set_path (sk_region_t r, sk_path_t t, sk_region_t clip) =>
		Backend.sk_region_set_path (r, t, clip);

	// bool sk_region_set_rect(sk_region_t* r, const sk_irect_t* rect)
	internal static bool sk_region_set_rect (sk_region_t r, GfxRectI* rect) =>
		Backend.sk_region_set_rect (r, rect);

	// bool sk_region_set_rects(sk_region_t* r, const sk_irect_t* rects, int count)
	internal static bool sk_region_set_rects (sk_region_t r, GfxRectI* rects, Int32 count) =>
		Backend.sk_region_set_rects (r, rects, count);

	// bool sk_region_set_region(sk_region_t* r, const sk_region_t* region)
	internal static bool sk_region_set_region (sk_region_t r, sk_region_t region) =>
		Backend.sk_region_set_region (r, region);

	// void sk_region_spanerator_delete(sk_region_spanerator_t* iter)
	internal static void sk_region_spanerator_delete (sk_region_spanerator_t iter) =>
		Backend.sk_region_spanerator_delete (iter);

	// sk_region_spanerator_t* sk_region_spanerator_new(const sk_region_t* region, int y, int left, int right)
	internal static sk_region_spanerator_t sk_region_spanerator_new (sk_region_t region, Int32 y, Int32 left, Int32 right) =>
		Backend.sk_region_spanerator_new (region, y, left, right);

	// bool sk_region_spanerator_next(sk_region_spanerator_t* iter, int* left, int* right)
	internal static bool sk_region_spanerator_next (sk_region_spanerator_t iter, Int32* left, Int32* right) =>
		Backend.sk_region_spanerator_next (iter, left, right);

	// void sk_region_translate(sk_region_t* r, int x, int y)
	internal static void sk_region_translate (sk_region_t r, Int32 x, Int32 y) =>
		Backend.sk_region_translate (r, x, y);

	#endregion

}
