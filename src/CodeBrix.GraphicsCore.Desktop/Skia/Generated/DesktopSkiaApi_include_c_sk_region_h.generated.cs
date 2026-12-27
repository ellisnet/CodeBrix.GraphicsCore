using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_path_t = System.IntPtr;
using sk_region_cliperator_t = System.IntPtr;
using sk_region_iterator_t = System.IntPtr;
using sk_region_spanerator_t = System.IntPtr;
using sk_region_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_region_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_region_cliperator_delete (sk_region_cliperator_t iter) =>
		Native.sk_region_cliperator_delete (iter);

	internal override bool sk_region_cliperator_done (sk_region_cliperator_t iter) =>
		Native.sk_region_cliperator_done (iter);

	internal override sk_region_cliperator_t sk_region_cliperator_new (sk_region_t region, GfxRectI* clip) =>
		Native.sk_region_cliperator_new (region, clip);

	internal override void sk_region_cliperator_next (sk_region_cliperator_t iter) =>
		Native.sk_region_cliperator_next (iter);

	internal override void sk_region_cliperator_rect (sk_region_cliperator_t iter, GfxRectI* rect) =>
		Native.sk_region_cliperator_rect (iter, rect);

	internal override bool sk_region_contains (sk_region_t r, sk_region_t region) =>
		Native.sk_region_contains (r, region);

	internal override bool sk_region_contains_point (sk_region_t r, Int32 x, Int32 y) =>
		Native.sk_region_contains_point (r, x, y);

	internal override bool sk_region_contains_rect (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_contains_rect (r, rect);

	internal override void sk_region_delete (sk_region_t r) =>
		Native.sk_region_delete (r);

	internal override bool sk_region_get_boundary_path (sk_region_t r, sk_path_t path) =>
		Native.sk_region_get_boundary_path (r, path);

	internal override void sk_region_get_bounds (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_get_bounds (r, rect);

	internal override bool sk_region_intersects (sk_region_t r, sk_region_t src) =>
		Native.sk_region_intersects (r, src);

	internal override bool sk_region_intersects_rect (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_intersects_rect (r, rect);

	internal override bool sk_region_is_complex (sk_region_t r) =>
		Native.sk_region_is_complex (r);

	internal override bool sk_region_is_empty (sk_region_t r) =>
		Native.sk_region_is_empty (r);

	internal override bool sk_region_is_rect (sk_region_t r) =>
		Native.sk_region_is_rect (r);

	internal override void sk_region_iterator_delete (sk_region_iterator_t iter) =>
		Native.sk_region_iterator_delete (iter);

	internal override bool sk_region_iterator_done (sk_region_iterator_t iter) =>
		Native.sk_region_iterator_done (iter);

	internal override sk_region_iterator_t sk_region_iterator_new (sk_region_t region) =>
		Native.sk_region_iterator_new (region);

	internal override void sk_region_iterator_next (sk_region_iterator_t iter) =>
		Native.sk_region_iterator_next (iter);

	internal override void sk_region_iterator_rect (sk_region_iterator_t iter, GfxRectI* rect) =>
		Native.sk_region_iterator_rect (iter, rect);

	internal override bool sk_region_iterator_rewind (sk_region_iterator_t iter) =>
		Native.sk_region_iterator_rewind (iter);

	internal override sk_region_t sk_region_new () =>
		Native.sk_region_new ();

	internal override bool sk_region_op (sk_region_t r, sk_region_t region, GfxRegionOperation op) =>
		Native.sk_region_op (r, region, op);

	internal override bool sk_region_op_rect (sk_region_t r, GfxRectI* rect, GfxRegionOperation op) =>
		Native.sk_region_op_rect (r, rect, op);

	internal override bool sk_region_quick_contains (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_quick_contains (r, rect);

	internal override bool sk_region_quick_reject (sk_region_t r, sk_region_t region) =>
		Native.sk_region_quick_reject (r, region);

	internal override bool sk_region_quick_reject_rect (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_quick_reject_rect (r, rect);

	internal override bool sk_region_set_empty (sk_region_t r) =>
		Native.sk_region_set_empty (r);

	internal override bool sk_region_set_path (sk_region_t r, sk_path_t t, sk_region_t clip) =>
		Native.sk_region_set_path (r, t, clip);

	internal override bool sk_region_set_rect (sk_region_t r, GfxRectI* rect) =>
		Native.sk_region_set_rect (r, rect);

	internal override bool sk_region_set_rects (sk_region_t r, GfxRectI* rects, Int32 count) =>
		Native.sk_region_set_rects (r, rects, count);

	internal override bool sk_region_set_region (sk_region_t r, sk_region_t region) =>
		Native.sk_region_set_region (r, region);

	internal override void sk_region_spanerator_delete (sk_region_spanerator_t iter) =>
		Native.sk_region_spanerator_delete (iter);

	internal override sk_region_spanerator_t sk_region_spanerator_new (sk_region_t region, Int32 y, Int32 left, Int32 right) =>
		Native.sk_region_spanerator_new (region, y, left, right);

	internal override bool sk_region_spanerator_next (sk_region_spanerator_t iter, Int32* left, Int32* right) =>
		Native.sk_region_spanerator_next (iter, left, right);

	internal override void sk_region_translate (sk_region_t r, Int32 x, Int32 y) =>
		Native.sk_region_translate (r, x, y);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_cliperator_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_cliperator_delete (sk_region_cliperator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_cliperator_done")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_cliperator_done (sk_region_cliperator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_cliperator_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_region_cliperator_t sk_region_cliperator_new (sk_region_t region, GfxRectI* clip);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_cliperator_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_cliperator_next (sk_region_cliperator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_cliperator_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_cliperator_rect (sk_region_cliperator_t iter, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_contains")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_contains (sk_region_t r, sk_region_t region);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_contains_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_contains_point (sk_region_t r, Int32 x, Int32 y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_contains_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_contains_rect (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_delete (sk_region_t r);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_get_boundary_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_get_boundary_path (sk_region_t r, sk_path_t path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_get_bounds (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_intersects")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_intersects (sk_region_t r, sk_region_t src);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_intersects_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_intersects_rect (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_is_complex")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_is_complex (sk_region_t r);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_is_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_is_empty (sk_region_t r);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_is_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_is_rect (sk_region_t r);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_iterator_delete (sk_region_iterator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_done")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_iterator_done (sk_region_iterator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_region_iterator_t sk_region_iterator_new (sk_region_t region);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_iterator_next (sk_region_iterator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_iterator_rect (sk_region_iterator_t iter, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_iterator_rewind")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_iterator_rewind (sk_region_iterator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_region_t sk_region_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_op")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_op (sk_region_t r, sk_region_t region, GfxRegionOperation op);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_op_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_op_rect (sk_region_t r, GfxRectI* rect, GfxRegionOperation op);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_quick_contains")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_quick_contains (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_quick_reject")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_quick_reject (sk_region_t r, sk_region_t region);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_quick_reject_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_quick_reject_rect (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_set_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_set_empty (sk_region_t r);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_set_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_set_path (sk_region_t r, sk_path_t t, sk_region_t clip);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_set_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_set_rect (sk_region_t r, GfxRectI* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_set_rects")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_set_rects (sk_region_t r, GfxRectI* rects, Int32 count);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_set_region")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_set_region (sk_region_t r, sk_region_t region);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_spanerator_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_spanerator_delete (sk_region_spanerator_t iter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_spanerator_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_region_spanerator_t sk_region_spanerator_new (sk_region_t region, Int32 y, Int32 left, Int32 right);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_spanerator_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_region_spanerator_next (sk_region_spanerator_t iter, Int32* left, Int32* right);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_region_translate")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_region_translate (sk_region_t r, Int32 x, Int32 y);
	}
}
