using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_opbuilder_t = System.IntPtr;
using sk_path_iterator_t = System.IntPtr;
using sk_path_rawiterator_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_pathmeasure_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_path.h

	// void sk_opbuilder_add(sk_opbuilder_t* builder, const sk_path_t* path, sk_pathop_t op)
	internal static void sk_opbuilder_add (sk_opbuilder_t builder, sk_path_t path, GfxPathOp op) =>
		Backend.sk_opbuilder_add (NativeHandle.Live (builder, "GfxPath.OpBuilder"), NativeHandle.Live (path, "GfxPath"), op);

	// void sk_opbuilder_destroy(sk_opbuilder_t* builder)
	internal static void sk_opbuilder_destroy (sk_opbuilder_t builder) =>
		Backend.sk_opbuilder_destroy (builder);

	// sk_opbuilder_t* sk_opbuilder_new()
	internal static sk_opbuilder_t sk_opbuilder_new () =>
		Backend.sk_opbuilder_new ();

	// bool sk_opbuilder_resolve(sk_opbuilder_t* builder, sk_path_t* result)
	internal static bool sk_opbuilder_resolve (sk_opbuilder_t builder, sk_path_t result) =>
		Backend.sk_opbuilder_resolve (NativeHandle.Live (builder, "GfxPath.OpBuilder"), NativeHandle.Live (result, "GfxPath"));

	// sk_path_t* sk_path_clone(const sk_path_t* cpath)
	internal static sk_path_t sk_path_clone (sk_path_t cpath) =>
		Backend.sk_path_clone (NativeHandle.Live (cpath, "GfxPath"));

	// void sk_path_compute_tight_bounds(const sk_path_t*, sk_rect_t*)
	internal static void sk_path_compute_tight_bounds (sk_path_t param0, GfxRect* param1) =>
		Backend.sk_path_compute_tight_bounds (NativeHandle.Live (param0, "GfxPath"), param1);

	// bool sk_path_contains(const sk_path_t* cpath, float x, float y)
	internal static bool sk_path_contains (sk_path_t cpath, Single x, Single y) =>
		Backend.sk_path_contains (NativeHandle.Live (cpath, "GfxPath"), x, y);

	// int sk_path_convert_conic_to_quads(const sk_point_t* p0, const sk_point_t* p1, const sk_point_t* p2, float w, sk_point_t* pts, int pow2)
	internal static Int32 sk_path_convert_conic_to_quads (GfxPoint* p0, GfxPoint* p1, GfxPoint* p2, Single w, GfxPoint* pts, Int32 pow2) =>
		Backend.sk_path_convert_conic_to_quads (p0, p1, p2, w, pts, pow2);

	// int sk_path_count_points(const sk_path_t* cpath)
	internal static Int32 sk_path_count_points (sk_path_t cpath) =>
		Backend.sk_path_count_points (NativeHandle.Live (cpath, "GfxPath"));

	// int sk_path_count_verbs(const sk_path_t* cpath)
	internal static Int32 sk_path_count_verbs (sk_path_t cpath) =>
		Backend.sk_path_count_verbs (NativeHandle.Live (cpath, "GfxPath"));

	// sk_path_iterator_t* sk_path_create_iter(sk_path_t* cpath, int forceClose)
	internal static sk_path_iterator_t sk_path_create_iter (sk_path_t cpath, Int32 forceClose) =>
		Backend.sk_path_create_iter (NativeHandle.Live (cpath, "GfxPath"), forceClose);

	// sk_path_rawiterator_t* sk_path_create_rawiter(sk_path_t* cpath)
	internal static sk_path_rawiterator_t sk_path_create_rawiter (sk_path_t cpath) =>
		Backend.sk_path_create_rawiter (NativeHandle.Live (cpath, "GfxPath"));

	// void sk_path_delete(sk_path_t*)
	internal static void sk_path_delete (sk_path_t param0) =>
		Backend.sk_path_delete (param0);

	// void sk_path_get_bounds(const sk_path_t*, sk_rect_t*)
	internal static void sk_path_get_bounds (sk_path_t param0, GfxRect* param1) =>
		Backend.sk_path_get_bounds (NativeHandle.Live (param0, "GfxPath"), param1);

	// sk_path_filltype_t sk_path_get_filltype(sk_path_t*)
	internal static GfxPathFillType sk_path_get_filltype (sk_path_t param0) =>
		Backend.sk_path_get_filltype (NativeHandle.Live (param0, "GfxPath"));

	// bool sk_path_get_last_point(const sk_path_t* cpath, sk_point_t* point)
	internal static bool sk_path_get_last_point (sk_path_t cpath, GfxPoint* point) =>
		Backend.sk_path_get_last_point (NativeHandle.Live (cpath, "GfxPath"), point);

	// void sk_path_get_point(const sk_path_t* cpath, int index, sk_point_t* point)
	internal static void sk_path_get_point (sk_path_t cpath, Int32 index, GfxPoint* point) =>
		Backend.sk_path_get_point (NativeHandle.Live (cpath, "GfxPath"), index, point);

	// int sk_path_get_points(const sk_path_t* cpath, sk_point_t* points, int max)
	internal static Int32 sk_path_get_points (sk_path_t cpath, GfxPoint* points, Int32 max) =>
		Backend.sk_path_get_points (NativeHandle.Live (cpath, "GfxPath"), points, max);

	// uint32_t sk_path_get_segment_masks(sk_path_t* cpath)
	internal static UInt32 sk_path_get_segment_masks (sk_path_t cpath) =>
		Backend.sk_path_get_segment_masks (NativeHandle.Live (cpath, "GfxPath"));

	// bool sk_path_is_convex(const sk_path_t* cpath)
	internal static bool sk_path_is_convex (sk_path_t cpath) =>
		Backend.sk_path_is_convex (NativeHandle.Live (cpath, "GfxPath"));

	// bool sk_path_is_line(sk_path_t* cpath, sk_point_t[2] line = 2)
	internal static bool sk_path_is_line (sk_path_t cpath, GfxPoint* line) =>
		Backend.sk_path_is_line (NativeHandle.Live (cpath, "GfxPath"), line);

	// bool sk_path_is_oval(sk_path_t* cpath, sk_rect_t* bounds)
	internal static bool sk_path_is_oval (sk_path_t cpath, GfxRect* bounds) =>
		Backend.sk_path_is_oval (NativeHandle.Live (cpath, "GfxPath"), bounds);

	// bool sk_path_is_rect(sk_path_t* cpath, sk_rect_t* rect, bool* isClosed, sk_path_direction_t* direction)
	internal static bool sk_path_is_rect (sk_path_t cpath, GfxRect* rect, Byte* isClosed, GfxPathDirection* direction) =>
		Backend.sk_path_is_rect (NativeHandle.Live (cpath, "GfxPath"), rect, isClosed, direction);

	// bool sk_path_is_rrect(sk_path_t* cpath, sk_rrect_t* bounds)
	internal static bool sk_path_is_rrect (sk_path_t cpath, sk_rrect_t bounds) =>
		Backend.sk_path_is_rrect (NativeHandle.Live (cpath, "GfxPath"), bounds);

	// float sk_path_iter_conic_weight(sk_path_iterator_t* iterator)
	internal static Single sk_path_iter_conic_weight (sk_path_iterator_t iterator) =>
		Backend.sk_path_iter_conic_weight (NativeHandle.Live (iterator, "GfxPath.Iterator"));

	// void sk_path_iter_destroy(sk_path_iterator_t* iterator)
	internal static void sk_path_iter_destroy (sk_path_iterator_t iterator) =>
		Backend.sk_path_iter_destroy (iterator);

	// int sk_path_iter_is_close_line(sk_path_iterator_t* iterator)
	internal static Int32 sk_path_iter_is_close_line (sk_path_iterator_t iterator) =>
		Backend.sk_path_iter_is_close_line (NativeHandle.Live (iterator, "GfxPath.Iterator"));

	// int sk_path_iter_is_closed_contour(sk_path_iterator_t* iterator)
	internal static Int32 sk_path_iter_is_closed_contour (sk_path_iterator_t iterator) =>
		Backend.sk_path_iter_is_closed_contour (NativeHandle.Live (iterator, "GfxPath.Iterator"));

	// sk_path_verb_t sk_path_iter_next(sk_path_iterator_t* iterator, sk_point_t[4] points = 4)
	internal static GfxPathVerb sk_path_iter_next (sk_path_iterator_t iterator, GfxPoint* points) =>
		Backend.sk_path_iter_next (NativeHandle.Live (iterator, "GfxPath.Iterator"), points);

	// sk_path_t* sk_path_new()
	internal static sk_path_t sk_path_new () =>
		Backend.sk_path_new ();

	// bool sk_path_parse_svg_string(sk_path_t* cpath, const char* str)
	internal static bool sk_path_parse_svg_string (sk_path_t cpath, String str) =>
		Backend.sk_path_parse_svg_string (NativeHandle.Live (cpath, "GfxPath"), str);

	// float sk_path_rawiter_conic_weight(sk_path_rawiterator_t* iterator)
	internal static Single sk_path_rawiter_conic_weight (sk_path_rawiterator_t iterator) =>
		Backend.sk_path_rawiter_conic_weight (NativeHandle.Live (iterator, "GfxPath.RawIterator"));

	// void sk_path_rawiter_destroy(sk_path_rawiterator_t* iterator)
	internal static void sk_path_rawiter_destroy (sk_path_rawiterator_t iterator) =>
		Backend.sk_path_rawiter_destroy (iterator);

	// sk_path_verb_t sk_path_rawiter_next(sk_path_rawiterator_t* iterator, sk_point_t[4] points = 4)
	internal static GfxPathVerb sk_path_rawiter_next (sk_path_rawiterator_t iterator, GfxPoint* points) =>
		Backend.sk_path_rawiter_next (NativeHandle.Live (iterator, "GfxPath.RawIterator"), points);

	// sk_path_verb_t sk_path_rawiter_peek(sk_path_rawiterator_t* iterator)
	internal static GfxPathVerb sk_path_rawiter_peek (sk_path_rawiterator_t iterator) =>
		Backend.sk_path_rawiter_peek (NativeHandle.Live (iterator, "GfxPath.RawIterator"));

	// void sk_path_reset(sk_path_t* cpath)
	internal static void sk_path_reset (sk_path_t cpath) =>
		Backend.sk_path_reset (NativeHandle.Live (cpath, "GfxPath"));

	// void sk_path_rewind(sk_path_t* cpath)
	internal static void sk_path_rewind (sk_path_t cpath) =>
		Backend.sk_path_rewind (NativeHandle.Live (cpath, "GfxPath"));

	// void sk_path_set_filltype(sk_path_t*, sk_path_filltype_t)
	internal static void sk_path_set_filltype (sk_path_t param0, GfxPathFillType param1) =>
		Backend.sk_path_set_filltype (NativeHandle.Live (param0, "GfxPath"), param1);

	// void sk_path_to_svg_string(const sk_path_t* cpath, sk_string_t* str)
	internal static void sk_path_to_svg_string (sk_path_t cpath, sk_string_t str) =>
		Backend.sk_path_to_svg_string (NativeHandle.Live (cpath, "GfxPath"), NativeHandle.Live (str, "GfxString"));

	// void sk_path_transform(sk_path_t* cpath, const sk_matrix_t* cmatrix)
	internal static void sk_path_transform (sk_path_t cpath, GfxMatrix* cmatrix) =>
		Backend.sk_path_transform (NativeHandle.Live (cpath, "GfxPath"), cmatrix);

	// void sk_path_transform_to_dest(const sk_path_t* cpath, const sk_matrix_t* cmatrix, sk_path_t* destination)
	internal static void sk_path_transform_to_dest (sk_path_t cpath, GfxMatrix* cmatrix, sk_path_t destination) =>
		Backend.sk_path_transform_to_dest (NativeHandle.Live (cpath, "GfxPath"), cmatrix, NativeHandle.Live (destination, "GfxPath"));

	// void sk_pathmeasure_destroy(sk_pathmeasure_t* pathMeasure)
	internal static void sk_pathmeasure_destroy (sk_pathmeasure_t pathMeasure) =>
		Backend.sk_pathmeasure_destroy (pathMeasure);

	// float sk_pathmeasure_get_length(sk_pathmeasure_t* pathMeasure)
	internal static Single sk_pathmeasure_get_length (sk_pathmeasure_t pathMeasure) =>
		Backend.sk_pathmeasure_get_length (NativeHandle.Live (pathMeasure, "GfxPathMeasure"));

	// bool sk_pathmeasure_get_matrix(sk_pathmeasure_t* pathMeasure, float distance, sk_matrix_t* matrix, sk_pathmeasure_matrixflags_t flags)
	internal static bool sk_pathmeasure_get_matrix (sk_pathmeasure_t pathMeasure, Single distance, GfxMatrix* matrix, GfxPathMeasureMatrixFlags flags) =>
		Backend.sk_pathmeasure_get_matrix (NativeHandle.Live (pathMeasure, "GfxPathMeasure"), distance, matrix, flags);

	// bool sk_pathmeasure_get_pos_tan(sk_pathmeasure_t* pathMeasure, float distance, sk_point_t* position, sk_vector_t* tangent)
	internal static bool sk_pathmeasure_get_pos_tan (sk_pathmeasure_t pathMeasure, Single distance, GfxPoint* position, GfxPoint* tangent) =>
		Backend.sk_pathmeasure_get_pos_tan (NativeHandle.Live (pathMeasure, "GfxPathMeasure"), distance, position, tangent);

	// bool sk_pathmeasure_get_segment(sk_pathmeasure_t* pathMeasure, float start, float stop, sk_pathbuilder_t* dst, bool startWithMoveTo)
	internal static bool sk_pathmeasure_get_segment (sk_pathmeasure_t pathMeasure, Single start, Single stop, sk_pathbuilder_t dst, bool startWithMoveTo) =>
		Backend.sk_pathmeasure_get_segment (NativeHandle.Live (pathMeasure, "GfxPathMeasure"), start, stop, NativeHandle.Live (dst, "GfxPathBuilder"), startWithMoveTo);

	// bool sk_pathmeasure_is_closed(sk_pathmeasure_t* pathMeasure)
	internal static bool sk_pathmeasure_is_closed (sk_pathmeasure_t pathMeasure) =>
		Backend.sk_pathmeasure_is_closed (NativeHandle.Live (pathMeasure, "GfxPathMeasure"));

	// sk_pathmeasure_t* sk_pathmeasure_new()
	internal static sk_pathmeasure_t sk_pathmeasure_new () =>
		Backend.sk_pathmeasure_new ();

	// sk_pathmeasure_t* sk_pathmeasure_new_with_path(const sk_path_t* path, bool forceClosed, float resScale)
	internal static sk_pathmeasure_t sk_pathmeasure_new_with_path (sk_path_t path, bool forceClosed, Single resScale) =>
		Backend.sk_pathmeasure_new_with_path (NativeHandle.Live (path, "GfxPath"), forceClosed, resScale);

	// bool sk_pathmeasure_next_contour(sk_pathmeasure_t* pathMeasure)
	internal static bool sk_pathmeasure_next_contour (sk_pathmeasure_t pathMeasure) =>
		Backend.sk_pathmeasure_next_contour (NativeHandle.Live (pathMeasure, "GfxPathMeasure"));

	// void sk_pathmeasure_set_path(sk_pathmeasure_t* pathMeasure, const sk_path_t* path, bool forceClosed)
	internal static void sk_pathmeasure_set_path (sk_pathmeasure_t pathMeasure, sk_path_t path, bool forceClosed) =>
		Backend.sk_pathmeasure_set_path (NativeHandle.Live (pathMeasure, "GfxPathMeasure"), path, forceClosed);

	// bool sk_pathop_as_winding(const sk_path_t* path, sk_path_t* result)
	internal static bool sk_pathop_as_winding (sk_path_t path, sk_path_t result) =>
		Backend.sk_pathop_as_winding (NativeHandle.Live (path, "GfxPath"), NativeHandle.Live (result, "GfxPath"));

	// bool sk_pathop_op(const sk_path_t* one, const sk_path_t* two, sk_pathop_t op, sk_path_t* result)
	internal static bool sk_pathop_op (sk_path_t one, sk_path_t two, GfxPathOp op, sk_path_t result) =>
		Backend.sk_pathop_op (NativeHandle.Live (one, "GfxPath"), NativeHandle.Live (two, "GfxPath"), op, NativeHandle.Live (result, "GfxPath"));

	// bool sk_pathop_simplify(const sk_path_t* path, sk_path_t* result)
	internal static bool sk_pathop_simplify (sk_path_t path, sk_path_t result) =>
		Backend.sk_pathop_simplify (NativeHandle.Live (path, "GfxPath"), NativeHandle.Live (result, "GfxPath"));

	// bool sk_pathop_tight_bounds(const sk_path_t* path, sk_rect_t* result)
	internal static bool sk_pathop_tight_bounds (sk_path_t path, GfxRect* result) =>
		Backend.sk_pathop_tight_bounds (NativeHandle.Live (path, "GfxPath"), result);

	#endregion

}
