using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_opbuilder_t = System.IntPtr;
using sk_path_iterator_t = System.IntPtr;
using sk_path_rawiterator_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_pathmeasure_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_path_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_opbuilder_add (sk_opbuilder_t builder, sk_path_t path, GfxPathOp op) =>
		Native.sk_opbuilder_add (builder, path, op);

	internal override void sk_opbuilder_destroy (sk_opbuilder_t builder) =>
		Native.sk_opbuilder_destroy (builder);

	internal override sk_opbuilder_t sk_opbuilder_new () =>
		Native.sk_opbuilder_new ();

	internal override bool sk_opbuilder_resolve (sk_opbuilder_t builder, sk_path_t result) =>
		Native.sk_opbuilder_resolve (builder, result);

	internal override sk_path_t sk_path_clone (sk_path_t cpath) =>
		Native.sk_path_clone (cpath);

	internal override void sk_path_compute_tight_bounds (sk_path_t param0, GfxRect* param1) =>
		Native.sk_path_compute_tight_bounds (param0, param1);

	internal override bool sk_path_contains (sk_path_t cpath, Single x, Single y) =>
		Native.sk_path_contains (cpath, x, y);

	internal override Int32 sk_path_convert_conic_to_quads (GfxPoint* p0, GfxPoint* p1, GfxPoint* p2, Single w, GfxPoint* pts, Int32 pow2) =>
		Native.sk_path_convert_conic_to_quads (p0, p1, p2, w, pts, pow2);

	internal override Int32 sk_path_count_points (sk_path_t cpath) =>
		Native.sk_path_count_points (cpath);

	internal override Int32 sk_path_count_verbs (sk_path_t cpath) =>
		Native.sk_path_count_verbs (cpath);

	internal override sk_path_iterator_t sk_path_create_iter (sk_path_t cpath, Int32 forceClose) =>
		Native.sk_path_create_iter (cpath, forceClose);

	internal override sk_path_rawiterator_t sk_path_create_rawiter (sk_path_t cpath) =>
		Native.sk_path_create_rawiter (cpath);

	internal override void sk_path_delete (sk_path_t param0) =>
		Native.sk_path_delete (param0);

	internal override void sk_path_get_bounds (sk_path_t param0, GfxRect* param1) =>
		Native.sk_path_get_bounds (param0, param1);

	internal override GfxPathFillType sk_path_get_filltype (sk_path_t param0) =>
		Native.sk_path_get_filltype (param0);

	internal override bool sk_path_get_last_point (sk_path_t cpath, GfxPoint* point) =>
		Native.sk_path_get_last_point (cpath, point);

	internal override void sk_path_get_point (sk_path_t cpath, Int32 index, GfxPoint* point) =>
		Native.sk_path_get_point (cpath, index, point);

	internal override Int32 sk_path_get_points (sk_path_t cpath, GfxPoint* points, Int32 max) =>
		Native.sk_path_get_points (cpath, points, max);

	internal override UInt32 sk_path_get_segment_masks (sk_path_t cpath) =>
		Native.sk_path_get_segment_masks (cpath);

	internal override bool sk_path_is_convex (sk_path_t cpath) =>
		Native.sk_path_is_convex (cpath);

	internal override bool sk_path_is_line (sk_path_t cpath, GfxPoint* line) =>
		Native.sk_path_is_line (cpath, line);

	internal override bool sk_path_is_oval (sk_path_t cpath, GfxRect* bounds) =>
		Native.sk_path_is_oval (cpath, bounds);

	internal override bool sk_path_is_rect (sk_path_t cpath, GfxRect* rect, Byte* isClosed, GfxPathDirection* direction) =>
		Native.sk_path_is_rect (cpath, rect, isClosed, direction);

	internal override bool sk_path_is_rrect (sk_path_t cpath, sk_rrect_t bounds) =>
		Native.sk_path_is_rrect (cpath, bounds);

	internal override Single sk_path_iter_conic_weight (sk_path_iterator_t iterator) =>
		Native.sk_path_iter_conic_weight (iterator);

	internal override void sk_path_iter_destroy (sk_path_iterator_t iterator) =>
		Native.sk_path_iter_destroy (iterator);

	internal override Int32 sk_path_iter_is_close_line (sk_path_iterator_t iterator) =>
		Native.sk_path_iter_is_close_line (iterator);

	internal override Int32 sk_path_iter_is_closed_contour (sk_path_iterator_t iterator) =>
		Native.sk_path_iter_is_closed_contour (iterator);

	internal override GfxPathVerb sk_path_iter_next (sk_path_iterator_t iterator, GfxPoint* points) =>
		Native.sk_path_iter_next (iterator, points);

	internal override sk_path_t sk_path_new () =>
		Native.sk_path_new ();

	internal override bool sk_path_parse_svg_string (sk_path_t cpath, String str) =>
		Native.sk_path_parse_svg_string (cpath, str);

	internal override Single sk_path_rawiter_conic_weight (sk_path_rawiterator_t iterator) =>
		Native.sk_path_rawiter_conic_weight (iterator);

	internal override void sk_path_rawiter_destroy (sk_path_rawiterator_t iterator) =>
		Native.sk_path_rawiter_destroy (iterator);

	internal override GfxPathVerb sk_path_rawiter_next (sk_path_rawiterator_t iterator, GfxPoint* points) =>
		Native.sk_path_rawiter_next (iterator, points);

	internal override GfxPathVerb sk_path_rawiter_peek (sk_path_rawiterator_t iterator) =>
		Native.sk_path_rawiter_peek (iterator);

	internal override void sk_path_reset (sk_path_t cpath) =>
		Native.sk_path_reset (cpath);

	internal override void sk_path_rewind (sk_path_t cpath) =>
		Native.sk_path_rewind (cpath);

	internal override void sk_path_set_filltype (sk_path_t param0, GfxPathFillType param1) =>
		Native.sk_path_set_filltype (param0, param1);

	internal override void sk_path_to_svg_string (sk_path_t cpath, sk_string_t str) =>
		Native.sk_path_to_svg_string (cpath, str);

	internal override void sk_path_transform (sk_path_t cpath, GfxMatrix* cmatrix) =>
		Native.sk_path_transform (cpath, cmatrix);

	internal override void sk_path_transform_to_dest (sk_path_t cpath, GfxMatrix* cmatrix, sk_path_t destination) =>
		Native.sk_path_transform_to_dest (cpath, cmatrix, destination);

	internal override void sk_pathmeasure_destroy (sk_pathmeasure_t pathMeasure) =>
		Native.sk_pathmeasure_destroy (pathMeasure);

	internal override Single sk_pathmeasure_get_length (sk_pathmeasure_t pathMeasure) =>
		Native.sk_pathmeasure_get_length (pathMeasure);

	internal override bool sk_pathmeasure_get_matrix (sk_pathmeasure_t pathMeasure, Single distance, GfxMatrix* matrix, GfxPathMeasureMatrixFlags flags) =>
		Native.sk_pathmeasure_get_matrix (pathMeasure, distance, matrix, flags);

	internal override bool sk_pathmeasure_get_pos_tan (sk_pathmeasure_t pathMeasure, Single distance, GfxPoint* position, GfxPoint* tangent) =>
		Native.sk_pathmeasure_get_pos_tan (pathMeasure, distance, position, tangent);

	internal override bool sk_pathmeasure_get_segment (sk_pathmeasure_t pathMeasure, Single start, Single stop, sk_pathbuilder_t dst, bool startWithMoveTo) =>
		Native.sk_pathmeasure_get_segment (pathMeasure, start, stop, dst, startWithMoveTo);

	internal override bool sk_pathmeasure_is_closed (sk_pathmeasure_t pathMeasure) =>
		Native.sk_pathmeasure_is_closed (pathMeasure);

	internal override sk_pathmeasure_t sk_pathmeasure_new () =>
		Native.sk_pathmeasure_new ();

	internal override sk_pathmeasure_t sk_pathmeasure_new_with_path (sk_path_t path, bool forceClosed, Single resScale) =>
		Native.sk_pathmeasure_new_with_path (path, forceClosed, resScale);

	internal override bool sk_pathmeasure_next_contour (sk_pathmeasure_t pathMeasure) =>
		Native.sk_pathmeasure_next_contour (pathMeasure);

	internal override void sk_pathmeasure_set_path (sk_pathmeasure_t pathMeasure, sk_path_t path, bool forceClosed) =>
		Native.sk_pathmeasure_set_path (pathMeasure, path, forceClosed);

	internal override bool sk_pathop_as_winding (sk_path_t path, sk_path_t result) =>
		Native.sk_pathop_as_winding (path, result);

	internal override bool sk_pathop_op (sk_path_t one, sk_path_t two, GfxPathOp op, sk_path_t result) =>
		Native.sk_pathop_op (one, two, op, result);

	internal override bool sk_pathop_simplify (sk_path_t path, sk_path_t result) =>
		Native.sk_pathop_simplify (path, result);

	internal override bool sk_pathop_tight_bounds (sk_path_t path, GfxRect* result) =>
		Native.sk_pathop_tight_bounds (path, result);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_opbuilder_add")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_opbuilder_add (sk_opbuilder_t builder, sk_path_t path, GfxPathOp op);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_opbuilder_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_opbuilder_destroy (sk_opbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_opbuilder_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_opbuilder_t sk_opbuilder_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_opbuilder_resolve")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_opbuilder_resolve (sk_opbuilder_t builder, sk_path_t result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_clone")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_t sk_path_clone (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_compute_tight_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_compute_tight_bounds (sk_path_t param0, GfxRect* param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_contains")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_contains (sk_path_t cpath, Single x, Single y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_convert_conic_to_quads")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_convert_conic_to_quads (GfxPoint* p0, GfxPoint* p1, GfxPoint* p2, Single w, GfxPoint* pts, Int32 pow2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_count_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_count_points (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_count_verbs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_count_verbs (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_create_iter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_iterator_t sk_path_create_iter (sk_path_t cpath, Int32 forceClose);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_create_rawiter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_rawiterator_t sk_path_create_rawiter (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_delete (sk_path_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_get_bounds (sk_path_t param0, GfxRect* param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_filltype")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPathFillType sk_path_get_filltype (sk_path_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_last_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_get_last_point (sk_path_t cpath, GfxPoint* point);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_get_point (sk_path_t cpath, Int32 index, GfxPoint* point);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_get_points (sk_path_t cpath, GfxPoint* points, Int32 max);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_get_segment_masks")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_path_get_segment_masks (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_is_convex")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_is_convex (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_is_line")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_is_line (sk_path_t cpath, GfxPoint* line);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_is_oval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_is_oval (sk_path_t cpath, GfxRect* bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_is_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_is_rect (sk_path_t cpath, GfxRect* rect, Byte* isClosed, GfxPathDirection* direction);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_is_rrect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_is_rrect (sk_path_t cpath, sk_rrect_t bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_iter_conic_weight")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_path_iter_conic_weight (sk_path_iterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_iter_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_iter_destroy (sk_path_iterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_iter_is_close_line")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_iter_is_close_line (sk_path_iterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_iter_is_closed_contour")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_path_iter_is_closed_contour (sk_path_iterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_iter_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPathVerb sk_path_iter_next (sk_path_iterator_t iterator, GfxPoint* points);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_t sk_path_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_parse_svg_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_path_parse_svg_string (sk_path_t cpath, [MarshalAs (UnmanagedType.LPUTF8Str)] String str);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_rawiter_conic_weight")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_path_rawiter_conic_weight (sk_path_rawiterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_rawiter_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_rawiter_destroy (sk_path_rawiterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_rawiter_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPathVerb sk_path_rawiter_next (sk_path_rawiterator_t iterator, GfxPoint* points);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_rawiter_peek")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPathVerb sk_path_rawiter_peek (sk_path_rawiterator_t iterator);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_reset (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_rewind")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_rewind (sk_path_t cpath);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_set_filltype")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_set_filltype (sk_path_t param0, GfxPathFillType param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_to_svg_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_to_svg_string (sk_path_t cpath, sk_string_t str);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_transform")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_transform (sk_path_t cpath, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_transform_to_dest")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_transform_to_dest (sk_path_t cpath, GfxMatrix* cmatrix, sk_path_t destination);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathmeasure_destroy (sk_pathmeasure_t pathMeasure);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_get_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_pathmeasure_get_length (sk_pathmeasure_t pathMeasure);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_get_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathmeasure_get_matrix (sk_pathmeasure_t pathMeasure, Single distance, GfxMatrix* matrix, GfxPathMeasureMatrixFlags flags);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_get_pos_tan")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathmeasure_get_pos_tan (sk_pathmeasure_t pathMeasure, Single distance, GfxPoint* position, GfxPoint* tangent);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_get_segment")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathmeasure_get_segment (sk_pathmeasure_t pathMeasure, Single start, Single stop, sk_pathbuilder_t dst, [MarshalAs (UnmanagedType.I1)] bool startWithMoveTo);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_is_closed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathmeasure_is_closed (sk_pathmeasure_t pathMeasure);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pathmeasure_t sk_pathmeasure_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_new_with_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pathmeasure_t sk_pathmeasure_new_with_path (sk_path_t path, [MarshalAs (UnmanagedType.I1)] bool forceClosed, Single resScale);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_next_contour")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathmeasure_next_contour (sk_pathmeasure_t pathMeasure);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathmeasure_set_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathmeasure_set_path (sk_pathmeasure_t pathMeasure, sk_path_t path, [MarshalAs (UnmanagedType.I1)] bool forceClosed);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathop_as_winding")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathop_as_winding (sk_path_t path, sk_path_t result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathop_op")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathop_op (sk_path_t one, sk_path_t two, GfxPathOp op, sk_path_t result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathop_simplify")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathop_simplify (sk_path_t path, sk_path_t result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathop_tight_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_pathop_tight_bounds (sk_path_t path, GfxRect* result);
	}
}
