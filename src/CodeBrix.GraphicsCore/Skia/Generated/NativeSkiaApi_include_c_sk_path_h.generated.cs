using System;
using sk_opbuilder_t = System.IntPtr;
using sk_path_iterator_t = System.IntPtr;
using sk_path_rawiterator_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_pathmeasure_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_path_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_opbuilder_add (sk_opbuilder_t builder, sk_path_t path, GfxPathOp op) =>
		throw NativeBackend.NotSupported (nameof (sk_opbuilder_add));

	internal virtual void sk_opbuilder_destroy (sk_opbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_opbuilder_destroy));

	internal virtual sk_opbuilder_t sk_opbuilder_new () =>
		throw NativeBackend.NotSupported (nameof (sk_opbuilder_new));

	internal virtual bool sk_opbuilder_resolve (sk_opbuilder_t builder, sk_path_t result) =>
		throw NativeBackend.NotSupported (nameof (sk_opbuilder_resolve));

	internal virtual sk_path_t sk_path_clone (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_clone));

	internal virtual void sk_path_compute_tight_bounds (sk_path_t param0, GfxRect* param1) =>
		throw NativeBackend.NotSupported (nameof (sk_path_compute_tight_bounds));

	internal virtual bool sk_path_contains (sk_path_t cpath, Single x, Single y) =>
		throw NativeBackend.NotSupported (nameof (sk_path_contains));

	internal virtual Int32 sk_path_convert_conic_to_quads (GfxPoint* p0, GfxPoint* p1, GfxPoint* p2, Single w, GfxPoint* pts, Int32 pow2) =>
		throw NativeBackend.NotSupported (nameof (sk_path_convert_conic_to_quads));

	internal virtual Int32 sk_path_count_points (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_count_points));

	internal virtual Int32 sk_path_count_verbs (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_count_verbs));

	internal virtual sk_path_iterator_t sk_path_create_iter (sk_path_t cpath, Int32 forceClose) =>
		throw NativeBackend.NotSupported (nameof (sk_path_create_iter));

	internal virtual sk_path_rawiterator_t sk_path_create_rawiter (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_create_rawiter));

	internal virtual void sk_path_delete (sk_path_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_path_delete));

	internal virtual void sk_path_get_bounds (sk_path_t param0, GfxRect* param1) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_bounds));

	internal virtual GfxPathFillType sk_path_get_filltype (sk_path_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_filltype));

	internal virtual bool sk_path_get_last_point (sk_path_t cpath, GfxPoint* point) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_last_point));

	internal virtual void sk_path_get_point (sk_path_t cpath, Int32 index, GfxPoint* point) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_point));

	internal virtual Int32 sk_path_get_points (sk_path_t cpath, GfxPoint* points, Int32 max) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_points));

	internal virtual UInt32 sk_path_get_segment_masks (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_get_segment_masks));

	internal virtual bool sk_path_is_convex (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_is_convex));

	internal virtual bool sk_path_is_line (sk_path_t cpath, GfxPoint* line) =>
		throw NativeBackend.NotSupported (nameof (sk_path_is_line));

	internal virtual bool sk_path_is_oval (sk_path_t cpath, GfxRect* bounds) =>
		throw NativeBackend.NotSupported (nameof (sk_path_is_oval));

	internal virtual bool sk_path_is_rect (sk_path_t cpath, GfxRect* rect, Byte* isClosed, GfxPathDirection* direction) =>
		throw NativeBackend.NotSupported (nameof (sk_path_is_rect));

	internal virtual bool sk_path_is_rrect (sk_path_t cpath, sk_rrect_t bounds) =>
		throw NativeBackend.NotSupported (nameof (sk_path_is_rrect));

	internal virtual Single sk_path_iter_conic_weight (sk_path_iterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_iter_conic_weight));

	internal virtual void sk_path_iter_destroy (sk_path_iterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_iter_destroy));

	internal virtual Int32 sk_path_iter_is_close_line (sk_path_iterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_iter_is_close_line));

	internal virtual Int32 sk_path_iter_is_closed_contour (sk_path_iterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_iter_is_closed_contour));

	internal virtual GfxPathVerb sk_path_iter_next (sk_path_iterator_t iterator, GfxPoint* points) =>
		throw NativeBackend.NotSupported (nameof (sk_path_iter_next));

	internal virtual sk_path_t sk_path_new () =>
		throw NativeBackend.NotSupported (nameof (sk_path_new));

	internal virtual bool sk_path_parse_svg_string (sk_path_t cpath, String str) =>
		throw NativeBackend.NotSupported (nameof (sk_path_parse_svg_string));

	internal virtual Single sk_path_rawiter_conic_weight (sk_path_rawiterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_rawiter_conic_weight));

	internal virtual void sk_path_rawiter_destroy (sk_path_rawiterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_rawiter_destroy));

	internal virtual GfxPathVerb sk_path_rawiter_next (sk_path_rawiterator_t iterator, GfxPoint* points) =>
		throw NativeBackend.NotSupported (nameof (sk_path_rawiter_next));

	internal virtual GfxPathVerb sk_path_rawiter_peek (sk_path_rawiterator_t iterator) =>
		throw NativeBackend.NotSupported (nameof (sk_path_rawiter_peek));

	internal virtual void sk_path_reset (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_reset));

	internal virtual void sk_path_rewind (sk_path_t cpath) =>
		throw NativeBackend.NotSupported (nameof (sk_path_rewind));

	internal virtual void sk_path_set_filltype (sk_path_t param0, GfxPathFillType param1) =>
		throw NativeBackend.NotSupported (nameof (sk_path_set_filltype));

	internal virtual void sk_path_to_svg_string (sk_path_t cpath, sk_string_t str) =>
		throw NativeBackend.NotSupported (nameof (sk_path_to_svg_string));

	internal virtual void sk_path_transform (sk_path_t cpath, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_path_transform));

	internal virtual void sk_path_transform_to_dest (sk_path_t cpath, GfxMatrix* cmatrix, sk_path_t destination) =>
		throw NativeBackend.NotSupported (nameof (sk_path_transform_to_dest));

	internal virtual void sk_pathmeasure_destroy (sk_pathmeasure_t pathMeasure) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_destroy));

	internal virtual Single sk_pathmeasure_get_length (sk_pathmeasure_t pathMeasure) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_get_length));

	internal virtual bool sk_pathmeasure_get_matrix (sk_pathmeasure_t pathMeasure, Single distance, GfxMatrix* matrix, GfxPathMeasureMatrixFlags flags) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_get_matrix));

	internal virtual bool sk_pathmeasure_get_pos_tan (sk_pathmeasure_t pathMeasure, Single distance, GfxPoint* position, GfxPoint* tangent) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_get_pos_tan));

	internal virtual bool sk_pathmeasure_get_segment (sk_pathmeasure_t pathMeasure, Single start, Single stop, sk_pathbuilder_t dst, bool startWithMoveTo) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_get_segment));

	internal virtual bool sk_pathmeasure_is_closed (sk_pathmeasure_t pathMeasure) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_is_closed));

	internal virtual sk_pathmeasure_t sk_pathmeasure_new () =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_new));

	internal virtual sk_pathmeasure_t sk_pathmeasure_new_with_path (sk_path_t path, bool forceClosed, Single resScale) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_new_with_path));

	internal virtual bool sk_pathmeasure_next_contour (sk_pathmeasure_t pathMeasure) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_next_contour));

	internal virtual void sk_pathmeasure_set_path (sk_pathmeasure_t pathMeasure, sk_path_t path, bool forceClosed) =>
		throw NativeBackend.NotSupported (nameof (sk_pathmeasure_set_path));

	internal virtual bool sk_pathop_as_winding (sk_path_t path, sk_path_t result) =>
		throw NativeBackend.NotSupported (nameof (sk_pathop_as_winding));

	internal virtual bool sk_pathop_op (sk_path_t one, sk_path_t two, GfxPathOp op, sk_path_t result) =>
		throw NativeBackend.NotSupported (nameof (sk_pathop_op));

	internal virtual bool sk_pathop_simplify (sk_path_t path, sk_path_t result) =>
		throw NativeBackend.NotSupported (nameof (sk_pathop_simplify));

	internal virtual bool sk_pathop_tight_bounds (sk_path_t path, GfxRect* result) =>
		throw NativeBackend.NotSupported (nameof (sk_pathop_tight_bounds));
}
