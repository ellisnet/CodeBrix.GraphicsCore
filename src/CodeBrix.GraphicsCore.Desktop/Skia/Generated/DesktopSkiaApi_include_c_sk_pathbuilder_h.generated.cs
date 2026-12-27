using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_pathbuilder_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_pathbuilder_add_arc (sk_pathbuilder_t builder, GfxRect* rect, Single startAngle, Single sweepAngle) =>
		Native.sk_pathbuilder_add_arc (builder, rect, startAngle, sweepAngle);

	internal override void sk_pathbuilder_add_circle (sk_pathbuilder_t builder, Single x, Single y, Single radius, GfxPathDirection dir) =>
		Native.sk_pathbuilder_add_circle (builder, x, y, radius, dir);

	internal override void sk_pathbuilder_add_oval (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		Native.sk_pathbuilder_add_oval (builder, rect, dir);

	internal override void sk_pathbuilder_add_path (sk_pathbuilder_t builder, sk_path_t other, GfxPathAddMode add_mode) =>
		Native.sk_pathbuilder_add_path (builder, other, add_mode);

	internal override void sk_pathbuilder_add_path_matrix (sk_pathbuilder_t builder, sk_path_t other, GfxMatrix* matrix, GfxPathAddMode add_mode) =>
		Native.sk_pathbuilder_add_path_matrix (builder, other, matrix, add_mode);

	internal override void sk_pathbuilder_add_path_offset (sk_pathbuilder_t builder, sk_path_t other, Single dx, Single dy, GfxPathAddMode add_mode) =>
		Native.sk_pathbuilder_add_path_offset (builder, other, dx, dy, add_mode);

	internal override void sk_pathbuilder_add_poly (sk_pathbuilder_t builder, GfxPoint* points, Int32 count, bool close) =>
		Native.sk_pathbuilder_add_poly (builder, points, count, close);

	internal override void sk_pathbuilder_add_rect (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		Native.sk_pathbuilder_add_rect (builder, rect, dir);

	internal override void sk_pathbuilder_add_rect_start (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir, UInt32 startIndex) =>
		Native.sk_pathbuilder_add_rect_start (builder, rect, dir, startIndex);

	internal override void sk_pathbuilder_add_rounded_rect (sk_pathbuilder_t builder, GfxRect* rect, Single rx, Single ry, GfxPathDirection dir) =>
		Native.sk_pathbuilder_add_rounded_rect (builder, rect, rx, ry, dir);

	internal override void sk_pathbuilder_add_rrect (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir) =>
		Native.sk_pathbuilder_add_rrect (builder, rect, dir);

	internal override void sk_pathbuilder_add_rrect_start (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir, UInt32 start) =>
		Native.sk_pathbuilder_add_rrect_start (builder, rect, dir, start);

	internal override void sk_pathbuilder_arc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		Native.sk_pathbuilder_arc_to (builder, rx, ry, xAxisRotate, largeArc, sweep, x, y);

	internal override void sk_pathbuilder_arc_to_with_oval (sk_pathbuilder_t builder, GfxRect* oval, Single startAngle, Single sweepAngle, bool forceMoveTo) =>
		Native.sk_pathbuilder_arc_to_with_oval (builder, oval, startAngle, sweepAngle, forceMoveTo);

	internal override void sk_pathbuilder_arc_to_with_points (sk_pathbuilder_t builder, Single x1, Single y1, Single x2, Single y2, Single radius) =>
		Native.sk_pathbuilder_arc_to_with_points (builder, x1, y1, x2, y2, radius);

	internal override void sk_pathbuilder_close (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_close (builder);

	internal override void sk_pathbuilder_conic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single w) =>
		Native.sk_pathbuilder_conic_to (builder, x0, y0, x1, y1, w);

	internal override void sk_pathbuilder_cubic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single x2, Single y2) =>
		Native.sk_pathbuilder_cubic_to (builder, x0, y0, x1, y1, x2, y2);

	internal override void sk_pathbuilder_delete (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_delete (builder);

	internal override sk_path_t sk_pathbuilder_detach_path (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_detach_path (builder);

	internal override GfxPathFillType sk_pathbuilder_get_filltype (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_get_filltype (builder);

	internal override void sk_pathbuilder_line_to (sk_pathbuilder_t builder, Single x, Single y) =>
		Native.sk_pathbuilder_line_to (builder, x, y);

	internal override void sk_pathbuilder_move_to (sk_pathbuilder_t builder, Single x, Single y) =>
		Native.sk_pathbuilder_move_to (builder, x, y);

	internal override sk_pathbuilder_t sk_pathbuilder_new () =>
		Native.sk_pathbuilder_new ();

	internal override sk_pathbuilder_t sk_pathbuilder_new_from_path (sk_path_t path) =>
		Native.sk_pathbuilder_new_from_path (path);

	internal override void sk_pathbuilder_quad_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1) =>
		Native.sk_pathbuilder_quad_to (builder, x0, y0, x1, y1);

	internal override void sk_pathbuilder_rarc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		Native.sk_pathbuilder_rarc_to (builder, rx, ry, xAxisRotate, largeArc, sweep, x, y);

	internal override void sk_pathbuilder_rconic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single w) =>
		Native.sk_pathbuilder_rconic_to (builder, dx0, dy0, dx1, dy1, w);

	internal override void sk_pathbuilder_rcubic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single dx2, Single dy2) =>
		Native.sk_pathbuilder_rcubic_to (builder, dx0, dy0, dx1, dy1, dx2, dy2);

	internal override void sk_pathbuilder_reset (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_reset (builder);

	internal override void sk_pathbuilder_reverse_add_path (sk_pathbuilder_t builder, sk_path_t other) =>
		Native.sk_pathbuilder_reverse_add_path (builder, other);

	internal override void sk_pathbuilder_rline_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		Native.sk_pathbuilder_rline_to (builder, dx, dy);

	internal override void sk_pathbuilder_rmove_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		Native.sk_pathbuilder_rmove_to (builder, dx, dy);

	internal override void sk_pathbuilder_rquad_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1) =>
		Native.sk_pathbuilder_rquad_to (builder, dx0, dy0, dx1, dy1);

	internal override void sk_pathbuilder_set_filltype (sk_pathbuilder_t builder, GfxPathFillType filltype) =>
		Native.sk_pathbuilder_set_filltype (builder, filltype);

	internal override sk_path_t sk_pathbuilder_snapshot_path (sk_pathbuilder_t builder) =>
		Native.sk_pathbuilder_snapshot_path (builder);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_arc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_arc (sk_pathbuilder_t builder, GfxRect* rect, Single startAngle, Single sweepAngle);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_circle")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_circle (sk_pathbuilder_t builder, Single x, Single y, Single radius, GfxPathDirection dir);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_oval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_oval (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_path (sk_pathbuilder_t builder, sk_path_t other, GfxPathAddMode add_mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_path_matrix (sk_pathbuilder_t builder, sk_path_t other, GfxMatrix* matrix, GfxPathAddMode add_mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path_offset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_path_offset (sk_pathbuilder_t builder, sk_path_t other, Single dx, Single dy, GfxPathAddMode add_mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_poly")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_poly (sk_pathbuilder_t builder, GfxPoint* points, Int32 count, [MarshalAs (UnmanagedType.I1)] bool close);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_rect (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rect_start")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_rect_start (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir, UInt32 startIndex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rounded_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_rounded_rect (sk_pathbuilder_t builder, GfxRect* rect, Single rx, Single ry, GfxPathDirection dir);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rrect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_rrect (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rrect_start")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_add_rrect_start (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir, UInt32 start);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_arc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to_with_oval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_arc_to_with_oval (sk_pathbuilder_t builder, GfxRect* oval, Single startAngle, Single sweepAngle, [MarshalAs (UnmanagedType.I1)] bool forceMoveTo);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to_with_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_arc_to_with_points (sk_pathbuilder_t builder, Single x1, Single y1, Single x2, Single y2, Single radius);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_close")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_close (sk_pathbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_conic_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_conic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single w);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_cubic_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_cubic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single x2, Single y2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_delete (sk_pathbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_detach_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_t sk_pathbuilder_detach_path (sk_pathbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_get_filltype")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPathFillType sk_pathbuilder_get_filltype (sk_pathbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_line_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_line_to (sk_pathbuilder_t builder, Single x, Single y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_move_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_move_to (sk_pathbuilder_t builder, Single x, Single y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pathbuilder_t sk_pathbuilder_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_new_from_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_pathbuilder_t sk_pathbuilder_new_from_path (sk_path_t path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_quad_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_quad_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rarc_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rarc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rconic_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rconic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single w);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rcubic_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rcubic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single dx2, Single dy2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_reset (sk_pathbuilder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_reverse_add_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_reverse_add_path (sk_pathbuilder_t builder, sk_path_t other);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rline_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rline_to (sk_pathbuilder_t builder, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rmove_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rmove_to (sk_pathbuilder_t builder, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rquad_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_rquad_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_set_filltype")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_pathbuilder_set_filltype (sk_pathbuilder_t builder, GfxPathFillType filltype);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_snapshot_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_t sk_pathbuilder_snapshot_path (sk_pathbuilder_t builder);
	}
}
