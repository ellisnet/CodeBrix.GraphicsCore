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
	internal static void sk_pathbuilder_add_arc (sk_pathbuilder_t builder, GfxRect* rect, Single startAngle, Single sweepAngle) =>
		Backend.sk_pathbuilder_add_arc (NativeHandle.Live (builder, "GfxPathBuilder"), rect, startAngle, sweepAngle);

	// void sk_pathbuilder_add_circle(sk_pathbuilder_t* builder, float x, float y, float radius, sk_path_direction_t dir)
	internal static void sk_pathbuilder_add_circle (sk_pathbuilder_t builder, Single x, Single y, Single radius, GfxPathDirection dir) =>
		Backend.sk_pathbuilder_add_circle (NativeHandle.Live (builder, "GfxPathBuilder"), x, y, radius, dir);

	// void sk_pathbuilder_add_oval(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir)
	internal static void sk_pathbuilder_add_oval (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		Backend.sk_pathbuilder_add_oval (NativeHandle.Live (builder, "GfxPathBuilder"), rect, dir);

	// void sk_pathbuilder_add_path(sk_pathbuilder_t* builder, const sk_path_t* other, sk_path_add_mode_t add_mode)
	internal static void sk_pathbuilder_add_path (sk_pathbuilder_t builder, sk_path_t other, GfxPathAddMode add_mode) =>
		Backend.sk_pathbuilder_add_path (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (other, "GfxPath"), add_mode);

	// void sk_pathbuilder_add_path_matrix(sk_pathbuilder_t* builder, const sk_path_t* other, sk_matrix_t* matrix, sk_path_add_mode_t add_mode)
	internal static void sk_pathbuilder_add_path_matrix (sk_pathbuilder_t builder, sk_path_t other, GfxMatrix* matrix, GfxPathAddMode add_mode) =>
		Backend.sk_pathbuilder_add_path_matrix (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (other, "GfxPath"), matrix, add_mode);

	// void sk_pathbuilder_add_path_offset(sk_pathbuilder_t* builder, const sk_path_t* other, float dx, float dy, sk_path_add_mode_t add_mode)
	internal static void sk_pathbuilder_add_path_offset (sk_pathbuilder_t builder, sk_path_t other, Single dx, Single dy, GfxPathAddMode add_mode) =>
		Backend.sk_pathbuilder_add_path_offset (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (other, "GfxPath"), dx, dy, add_mode);

	// void sk_pathbuilder_add_poly(sk_pathbuilder_t* builder, const sk_point_t* points, int count, bool close)
	internal static void sk_pathbuilder_add_poly (sk_pathbuilder_t builder, GfxPoint* points, Int32 count, bool close) =>
		Backend.sk_pathbuilder_add_poly (NativeHandle.Live (builder, "GfxPathBuilder"), points, count, close);

	// void sk_pathbuilder_add_rect(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir)
	internal static void sk_pathbuilder_add_rect (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		Backend.sk_pathbuilder_add_rect (NativeHandle.Live (builder, "GfxPathBuilder"), rect, dir);

	// void sk_pathbuilder_add_rect_start(sk_pathbuilder_t* builder, const sk_rect_t* rect, sk_path_direction_t dir, uint32_t startIndex)
	internal static void sk_pathbuilder_add_rect_start (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir, UInt32 startIndex) =>
		Backend.sk_pathbuilder_add_rect_start (NativeHandle.Live (builder, "GfxPathBuilder"), rect, dir, startIndex);

	// void sk_pathbuilder_add_rounded_rect(sk_pathbuilder_t* builder, const sk_rect_t* rect, float rx, float ry, sk_path_direction_t dir)
	internal static void sk_pathbuilder_add_rounded_rect (sk_pathbuilder_t builder, GfxRect* rect, Single rx, Single ry, GfxPathDirection dir) =>
		Backend.sk_pathbuilder_add_rounded_rect (NativeHandle.Live (builder, "GfxPathBuilder"), rect, rx, ry, dir);

	// void sk_pathbuilder_add_rrect(sk_pathbuilder_t* builder, const sk_rrect_t* rect, sk_path_direction_t dir)
	internal static void sk_pathbuilder_add_rrect (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir) =>
		Backend.sk_pathbuilder_add_rrect (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (rect, "GfxRoundRect"), dir);

	// void sk_pathbuilder_add_rrect_start(sk_pathbuilder_t* builder, const sk_rrect_t* rect, sk_path_direction_t dir, uint32_t start)
	internal static void sk_pathbuilder_add_rrect_start (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir, UInt32 start) =>
		Backend.sk_pathbuilder_add_rrect_start (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (rect, "GfxRoundRect"), dir, start);

	// void sk_pathbuilder_arc_to(sk_pathbuilder_t* builder, float rx, float ry, float xAxisRotate, sk_path_arc_size_t largeArc, sk_path_direction_t sweep, float x, float y)
	internal static void sk_pathbuilder_arc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		Backend.sk_pathbuilder_arc_to (NativeHandle.Live (builder, "GfxPathBuilder"), rx, ry, xAxisRotate, largeArc, sweep, x, y);

	// void sk_pathbuilder_arc_to_with_oval(sk_pathbuilder_t* builder, const sk_rect_t* oval, float startAngle, float sweepAngle, bool forceMoveTo)
	internal static void sk_pathbuilder_arc_to_with_oval (sk_pathbuilder_t builder, GfxRect* oval, Single startAngle, Single sweepAngle, bool forceMoveTo) =>
		Backend.sk_pathbuilder_arc_to_with_oval (NativeHandle.Live (builder, "GfxPathBuilder"), oval, startAngle, sweepAngle, forceMoveTo);

	// void sk_pathbuilder_arc_to_with_points(sk_pathbuilder_t* builder, float x1, float y1, float x2, float y2, float radius)
	internal static void sk_pathbuilder_arc_to_with_points (sk_pathbuilder_t builder, Single x1, Single y1, Single x2, Single y2, Single radius) =>
		Backend.sk_pathbuilder_arc_to_with_points (NativeHandle.Live (builder, "GfxPathBuilder"), x1, y1, x2, y2, radius);

	// void sk_pathbuilder_close(sk_pathbuilder_t* builder)
	internal static void sk_pathbuilder_close (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_close (NativeHandle.Live (builder, "GfxPathBuilder"));

	// void sk_pathbuilder_conic_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1, float w)
	internal static void sk_pathbuilder_conic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single w) =>
		Backend.sk_pathbuilder_conic_to (NativeHandle.Live (builder, "GfxPathBuilder"), x0, y0, x1, y1, w);

	// void sk_pathbuilder_cubic_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1, float x2, float y2)
	internal static void sk_pathbuilder_cubic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single x2, Single y2) =>
		Backend.sk_pathbuilder_cubic_to (NativeHandle.Live (builder, "GfxPathBuilder"), x0, y0, x1, y1, x2, y2);

	// void sk_pathbuilder_delete(sk_pathbuilder_t* builder)
	internal static void sk_pathbuilder_delete (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_delete (builder);

	// sk_path_t* sk_pathbuilder_detach_path(sk_pathbuilder_t* builder)
	internal static sk_path_t sk_pathbuilder_detach_path (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_detach_path (NativeHandle.Live (builder, "GfxPathBuilder"));

	// sk_path_filltype_t sk_pathbuilder_get_filltype(const sk_pathbuilder_t* builder)
	internal static GfxPathFillType sk_pathbuilder_get_filltype (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_get_filltype (NativeHandle.Live (builder, "GfxPathBuilder"));

	// void sk_pathbuilder_line_to(sk_pathbuilder_t* builder, float x, float y)
	internal static void sk_pathbuilder_line_to (sk_pathbuilder_t builder, Single x, Single y) =>
		Backend.sk_pathbuilder_line_to (NativeHandle.Live (builder, "GfxPathBuilder"), x, y);

	// void sk_pathbuilder_move_to(sk_pathbuilder_t* builder, float x, float y)
	internal static void sk_pathbuilder_move_to (sk_pathbuilder_t builder, Single x, Single y) =>
		Backend.sk_pathbuilder_move_to (NativeHandle.Live (builder, "GfxPathBuilder"), x, y);

	// sk_pathbuilder_t* sk_pathbuilder_new()
	internal static sk_pathbuilder_t sk_pathbuilder_new () =>
		Backend.sk_pathbuilder_new ();

	// sk_pathbuilder_t* sk_pathbuilder_new_from_path(const sk_path_t* path)
	internal static sk_pathbuilder_t sk_pathbuilder_new_from_path (sk_path_t path) =>
		Backend.sk_pathbuilder_new_from_path (NativeHandle.Live (path, "GfxPath"));

	// void sk_pathbuilder_quad_to(sk_pathbuilder_t* builder, float x0, float y0, float x1, float y1)
	internal static void sk_pathbuilder_quad_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1) =>
		Backend.sk_pathbuilder_quad_to (NativeHandle.Live (builder, "GfxPathBuilder"), x0, y0, x1, y1);

	// void sk_pathbuilder_rarc_to(sk_pathbuilder_t* builder, float rx, float ry, float xAxisRotate, sk_path_arc_size_t largeArc, sk_path_direction_t sweep, float x, float y)
	internal static void sk_pathbuilder_rarc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		Backend.sk_pathbuilder_rarc_to (NativeHandle.Live (builder, "GfxPathBuilder"), rx, ry, xAxisRotate, largeArc, sweep, x, y);

	// void sk_pathbuilder_rconic_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1, float w)
	internal static void sk_pathbuilder_rconic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single w) =>
		Backend.sk_pathbuilder_rconic_to (NativeHandle.Live (builder, "GfxPathBuilder"), dx0, dy0, dx1, dy1, w);

	// void sk_pathbuilder_rcubic_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1, float dx2, float dy2)
	internal static void sk_pathbuilder_rcubic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single dx2, Single dy2) =>
		Backend.sk_pathbuilder_rcubic_to (NativeHandle.Live (builder, "GfxPathBuilder"), dx0, dy0, dx1, dy1, dx2, dy2);

	// void sk_pathbuilder_reset(sk_pathbuilder_t* builder)
	internal static void sk_pathbuilder_reset (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_reset (NativeHandle.Live (builder, "GfxPathBuilder"));

	// void sk_pathbuilder_reverse_add_path(sk_pathbuilder_t* builder, const sk_path_t* other)
	internal static void sk_pathbuilder_reverse_add_path (sk_pathbuilder_t builder, sk_path_t other) =>
		Backend.sk_pathbuilder_reverse_add_path (NativeHandle.Live (builder, "GfxPathBuilder"), NativeHandle.Live (other, "GfxPath"));

	// void sk_pathbuilder_rline_to(sk_pathbuilder_t* builder, float dx, float dy)
	internal static void sk_pathbuilder_rline_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		Backend.sk_pathbuilder_rline_to (NativeHandle.Live (builder, "GfxPathBuilder"), dx, dy);

	// void sk_pathbuilder_rmove_to(sk_pathbuilder_t* builder, float dx, float dy)
	internal static void sk_pathbuilder_rmove_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		Backend.sk_pathbuilder_rmove_to (NativeHandle.Live (builder, "GfxPathBuilder"), dx, dy);

	// void sk_pathbuilder_rquad_to(sk_pathbuilder_t* builder, float dx0, float dy0, float dx1, float dy1)
	internal static void sk_pathbuilder_rquad_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1) =>
		Backend.sk_pathbuilder_rquad_to (NativeHandle.Live (builder, "GfxPathBuilder"), dx0, dy0, dx1, dy1);

	// void sk_pathbuilder_set_filltype(sk_pathbuilder_t* builder, sk_path_filltype_t filltype)
	internal static void sk_pathbuilder_set_filltype (sk_pathbuilder_t builder, GfxPathFillType filltype) =>
		Backend.sk_pathbuilder_set_filltype (NativeHandle.Live (builder, "GfxPathBuilder"), filltype);

	// sk_path_t* sk_pathbuilder_snapshot_path(sk_pathbuilder_t* builder)
	internal static sk_path_t sk_pathbuilder_snapshot_path (sk_pathbuilder_t builder) =>
		Backend.sk_pathbuilder_snapshot_path (NativeHandle.Live (builder, "GfxPathBuilder"));

	#endregion

}
