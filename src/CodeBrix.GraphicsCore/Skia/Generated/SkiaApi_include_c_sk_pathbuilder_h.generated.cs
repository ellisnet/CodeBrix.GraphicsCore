using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_pathbuilder.h

	// void sk_pathbuilder_add_arc(sk_pathbuilder_t* builder, const sk_rect_t* rect, float startAngle, float sweepAngle)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_arc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_arc (sk_pathbuilder_t builder, SKRect* rect, Single startAngle, Single sweepAngle);

	// void sk_pathbuilder_add_circle(sk_pathbuilder_t* builder, float x, float y, float radius, sk_path_direction_t dir)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_circle")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_circle (sk_pathbuilder_t builder, Single x, Single y, Single radius, SKPathDirection dir);

	// void sk_pathbuilder_add_oval(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_oval")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_oval (sk_pathbuilder_t builder, SKRect* rect, SKPathDirection dir);

	// void sk_pathbuilder_add_path(sk_pathbuilder_t* builder, const sk_path_t* other, sk_path_add_mode_t add_mode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_path (sk_pathbuilder_t builder, sk_path_t other, SKPathAddMode add_mode);

	// void sk_pathbuilder_add_path_matrix(sk_pathbuilder_t* builder, const sk_path_t* other, sk_matrix_t* matrix, sk_path_add_mode_t add_mode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_path_matrix (sk_pathbuilder_t builder, sk_path_t other, SKMatrix* matrix, SKPathAddMode add_mode);

	// void sk_pathbuilder_add_path_offset(sk_pathbuilder_t* builder, const sk_path_t* other, float dx, float dy, sk_path_add_mode_t add_mode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_path_offset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_path_offset (sk_pathbuilder_t builder, sk_path_t other, Single dx, Single dy, SKPathAddMode add_mode);

	// void sk_pathbuilder_add_poly(sk_pathbuilder_t* builder, const sk_point_t* points, int count, bool close)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_poly")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_poly (sk_pathbuilder_t builder, SKPoint* points, Int32 count, [MarshalAs (UnmanagedType.I1)] bool close);

	// void sk_pathbuilder_add_rect(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_rect (sk_pathbuilder_t builder, SKRect* rect, SKPathDirection dir);

	// void sk_pathbuilder_add_rect_start(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir, uint32_t startIndex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rect_start")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_rect_start (sk_pathbuilder_t builder, SKRect* rect, SKPathDirection dir, UInt32 startIndex);

	// void sk_pathbuilder_add_rounded_rect(sk_pathbuilder_t* builder, const sk_rect_t* rect, float rx, float ry, sk_path_direction_t dir)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rounded_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_rounded_rect (sk_pathbuilder_t builder, SKRect* rect, Single rx, Single ry, SKPathDirection dir);

	// void sk_pathbuilder_add_rrect(sk_pathbuilder_t* builder, const sk_rrect_t* rect, sk_path_direction_t dir)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rrect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_rrect (sk_pathbuilder_t builder, sk_rrect_t rect, SKPathDirection dir);

	// void sk_pathbuilder_add_rrect_start(sk_pathbuilder_t* builder, const sk_rrect_t* rect, sk_path_direction_t dir, uint32_t start)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_add_rrect_start")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_add_rrect_start (sk_pathbuilder_t builder, sk_rrect_t rect, SKPathDirection dir, UInt32 start);

	// void sk_pathbuilder_arc_to(sk_pathbuilder_t* builder, float rx, float ry, float xAxisRotate, sk_path_arc_size_t largeArc, sk_path_direction_t sweep, float x, float y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_arc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, SKPathArcSize largeArc, SKPathDirection sweep, Single x, Single y);

	// void sk_pathbuilder_arc_to_with_oval(sk_pathbuilder_t* builder, const sk_rect_t* oval, float startAngle, float sweepAngle, bool forceMoveTo)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to_with_oval")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_arc_to_with_oval (sk_pathbuilder_t builder, SKRect* oval, Single startAngle, Single sweepAngle, [MarshalAs (UnmanagedType.I1)] bool forceMoveTo);

	// void sk_pathbuilder_arc_to_with_points(sk_pathbuilder_t* builder, float x1, float y1, float x2, float y2, float radius)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_arc_to_with_points")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_arc_to_with_points (sk_pathbuilder_t builder, Single x1, Single y1, Single x2, Single y2, Single radius);

	// void sk_pathbuilder_close(sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_close")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_close (sk_pathbuilder_t builder);

	// void sk_pathbuilder_conic_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1, float w)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_conic_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_conic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single w);

	// void sk_pathbuilder_cubic_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1, float x2, float y2)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_cubic_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_cubic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single x2, Single y2);

	// void sk_pathbuilder_delete(sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_delete (sk_pathbuilder_t builder);

	// sk_path_t* sk_pathbuilder_detach_path(sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_detach_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_path_t sk_pathbuilder_detach_path (sk_pathbuilder_t builder);

	// sk_path_filltype_t sk_pathbuilder_get_filltype(const sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_get_filltype")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKPathFillType sk_pathbuilder_get_filltype (sk_pathbuilder_t builder);

	// void sk_pathbuilder_line_to(sk_pathbuilder_t* builder, float x, float y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_line_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_line_to (sk_pathbuilder_t builder, Single x, Single y);

	// void sk_pathbuilder_move_to(sk_pathbuilder_t* builder, float x, float y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_move_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_move_to (sk_pathbuilder_t builder, Single x, Single y);

	// sk_pathbuilder_t* sk_pathbuilder_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_pathbuilder_t sk_pathbuilder_new ();

	// sk_pathbuilder_t* sk_pathbuilder_new_from_path(const sk_path_t* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_new_from_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_pathbuilder_t sk_pathbuilder_new_from_path (sk_path_t path);

	// void sk_pathbuilder_quad_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_quad_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_quad_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1);

	// void sk_pathbuilder_rarc_to(sk_pathbuilder_t* builder, float rx, float ry, float xAxisRotate, sk_path_arc_size_t largeArc, sk_path_direction_t sweep, float x, float y)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rarc_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rarc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, SKPathArcSize largeArc, SKPathDirection sweep, Single x, Single y);

	// void sk_pathbuilder_rconic_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1, float w)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rconic_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rconic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single w);

	// void sk_pathbuilder_rcubic_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1, float dx2, float dy2)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rcubic_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rcubic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single dx2, Single dy2);

	// void sk_pathbuilder_reset(sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_reset (sk_pathbuilder_t builder);

	// void sk_pathbuilder_reverse_add_path(sk_pathbuilder_t* builder, const sk_path_t* other)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_reverse_add_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_reverse_add_path (sk_pathbuilder_t builder, sk_path_t other);

	// void sk_pathbuilder_rline_to(sk_pathbuilder_t* builder, float dx, float dy)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rline_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rline_to (sk_pathbuilder_t builder, Single dx, Single dy);

	// void sk_pathbuilder_rmove_to(sk_pathbuilder_t* builder, float dx, float dy)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rmove_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rmove_to (sk_pathbuilder_t builder, Single dx, Single dy);

	// void sk_pathbuilder_rquad_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_rquad_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_rquad_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1);

	// void sk_pathbuilder_set_filltype(sk_pathbuilder_t* builder, sk_path_filltype_t filltype)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_set_filltype")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_pathbuilder_set_filltype (sk_pathbuilder_t builder, SKPathFillType filltype);

	// sk_path_t* sk_pathbuilder_snapshot_path(sk_pathbuilder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_pathbuilder_snapshot_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_path_t sk_pathbuilder_snapshot_path (sk_pathbuilder_t builder);

	#endregion

}
