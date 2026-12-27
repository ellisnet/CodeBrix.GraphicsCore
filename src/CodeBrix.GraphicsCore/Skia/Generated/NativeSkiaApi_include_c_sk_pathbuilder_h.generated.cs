using System;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_pathbuilder_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_pathbuilder_add_arc (sk_pathbuilder_t builder, GfxRect* rect, Single startAngle, Single sweepAngle) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_arc));

	internal virtual void sk_pathbuilder_add_circle (sk_pathbuilder_t builder, Single x, Single y, Single radius, GfxPathDirection dir) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_circle));

	internal virtual void sk_pathbuilder_add_oval (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_oval));

	internal virtual void sk_pathbuilder_add_path (sk_pathbuilder_t builder, sk_path_t other, GfxPathAddMode add_mode) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_path));

	internal virtual void sk_pathbuilder_add_path_matrix (sk_pathbuilder_t builder, sk_path_t other, GfxMatrix* matrix, GfxPathAddMode add_mode) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_path_matrix));

	internal virtual void sk_pathbuilder_add_path_offset (sk_pathbuilder_t builder, sk_path_t other, Single dx, Single dy, GfxPathAddMode add_mode) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_path_offset));

	internal virtual void sk_pathbuilder_add_poly (sk_pathbuilder_t builder, GfxPoint* points, Int32 count, bool close) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_poly));

	internal virtual void sk_pathbuilder_add_rect (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_rect));

	internal virtual void sk_pathbuilder_add_rect_start (sk_pathbuilder_t builder, GfxRect* rect, GfxPathDirection dir, UInt32 startIndex) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_rect_start));

	internal virtual void sk_pathbuilder_add_rounded_rect (sk_pathbuilder_t builder, GfxRect* rect, Single rx, Single ry, GfxPathDirection dir) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_rounded_rect));

	internal virtual void sk_pathbuilder_add_rrect (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_rrect));

	internal virtual void sk_pathbuilder_add_rrect_start (sk_pathbuilder_t builder, sk_rrect_t rect, GfxPathDirection dir, UInt32 start) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_add_rrect_start));

	internal virtual void sk_pathbuilder_arc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_arc_to));

	internal virtual void sk_pathbuilder_arc_to_with_oval (sk_pathbuilder_t builder, GfxRect* oval, Single startAngle, Single sweepAngle, bool forceMoveTo) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_arc_to_with_oval));

	internal virtual void sk_pathbuilder_arc_to_with_points (sk_pathbuilder_t builder, Single x1, Single y1, Single x2, Single y2, Single radius) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_arc_to_with_points));

	internal virtual void sk_pathbuilder_close (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_close));

	internal virtual void sk_pathbuilder_conic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single w) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_conic_to));

	internal virtual void sk_pathbuilder_cubic_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1, Single x2, Single y2) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_cubic_to));

	internal virtual void sk_pathbuilder_delete (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_delete));

	internal virtual sk_path_t sk_pathbuilder_detach_path (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_detach_path));

	internal virtual GfxPathFillType sk_pathbuilder_get_filltype (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_get_filltype));

	internal virtual void sk_pathbuilder_line_to (sk_pathbuilder_t builder, Single x, Single y) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_line_to));

	internal virtual void sk_pathbuilder_move_to (sk_pathbuilder_t builder, Single x, Single y) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_move_to));

	internal virtual sk_pathbuilder_t sk_pathbuilder_new () =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_new));

	internal virtual sk_pathbuilder_t sk_pathbuilder_new_from_path (sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_new_from_path));

	internal virtual void sk_pathbuilder_quad_to (sk_pathbuilder_t builder, Single x0, Single y0, Single x1, Single y1) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_quad_to));

	internal virtual void sk_pathbuilder_rarc_to (sk_pathbuilder_t builder, Single rx, Single ry, Single xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, Single x, Single y) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rarc_to));

	internal virtual void sk_pathbuilder_rconic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single w) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rconic_to));

	internal virtual void sk_pathbuilder_rcubic_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1, Single dx2, Single dy2) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rcubic_to));

	internal virtual void sk_pathbuilder_reset (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_reset));

	internal virtual void sk_pathbuilder_reverse_add_path (sk_pathbuilder_t builder, sk_path_t other) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_reverse_add_path));

	internal virtual void sk_pathbuilder_rline_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rline_to));

	internal virtual void sk_pathbuilder_rmove_to (sk_pathbuilder_t builder, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rmove_to));

	internal virtual void sk_pathbuilder_rquad_to (sk_pathbuilder_t builder, Single dx0, Single dy0, Single dx1, Single dy1) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_rquad_to));

	internal virtual void sk_pathbuilder_set_filltype (sk_pathbuilder_t builder, GfxPathFillType filltype) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_set_filltype));

	internal virtual sk_path_t sk_pathbuilder_snapshot_path (sk_pathbuilder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_pathbuilder_snapshot_path));
}
