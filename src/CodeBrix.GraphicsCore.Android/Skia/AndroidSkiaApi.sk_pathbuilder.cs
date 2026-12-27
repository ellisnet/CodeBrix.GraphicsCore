using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_pathbuilder_rarc_to (IntPtr builder, float rx, float ry, float xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, float x, float y) =>
		PathBuilder (builder).RArcTo (rx, ry, xAxisRotate, (S.SKPathArcSize)largeArc, (S.SKPathDirection)sweep, x, y);

	internal override void sk_pathbuilder_reverse_add_path (IntPtr builder, IntPtr other) =>
		PathBuilder (builder).ReverseAddPath (Path (other));

	internal override IntPtr sk_pathbuilder_new () =>
		HandleTable.Own (new S.SKPathBuilder ());

	internal override void sk_pathbuilder_delete (IntPtr builder) =>
		HandleTable.Release (builder);

	internal override IntPtr sk_pathbuilder_detach_path (IntPtr builder) =>
		HandleTable.Own (PathBuilder (builder).Detach ());

	internal override void sk_pathbuilder_add_arc (IntPtr builder, GfxRect* rect, float startAngle, float sweepAngle) =>
		PathBuilder (builder).AddArc (*(S.SKRect*)rect, startAngle, sweepAngle);

	internal override void sk_pathbuilder_add_circle (IntPtr builder, float x, float y, float radius, GfxPathDirection dir) =>
		PathBuilder (builder).AddCircle (x, y, radius, (S.SKPathDirection)dir);

	internal override void sk_pathbuilder_add_oval (IntPtr builder, GfxRect* rect, GfxPathDirection dir) =>
		PathBuilder (builder).AddOval (*(S.SKRect*)rect, (S.SKPathDirection)dir);

	internal override void sk_pathbuilder_add_path (IntPtr builder, IntPtr other, GfxPathAddMode add_mode) =>
		PathBuilder (builder).AddPath (Path (other), (S.SKPathAddMode)add_mode);

	internal override void sk_pathbuilder_add_path_matrix (IntPtr builder, IntPtr other, GfxMatrix* matrix, GfxPathAddMode add_mode) =>
		PathBuilder (builder).AddPath (Path (other), in *(S.SKMatrix*)matrix, (S.SKPathAddMode)add_mode);

	internal override void sk_pathbuilder_add_path_offset (IntPtr builder, IntPtr other, float dx, float dy, GfxPathAddMode add_mode) =>
		PathBuilder (builder).AddPath (Path (other), dx, dy, (S.SKPathAddMode)add_mode);

	internal override void sk_pathbuilder_add_poly (IntPtr builder, GfxPoint* points, int count, bool close) =>
		PathBuilder (builder).AddPoly (new ReadOnlySpan<S.SKPoint> (points, count), close);

	internal override void sk_pathbuilder_add_rect (IntPtr builder, GfxRect* rect, GfxPathDirection dir) =>
		PathBuilder (builder).AddRect (*(S.SKRect*)rect, (S.SKPathDirection)dir);

	internal override void sk_pathbuilder_add_rect_start (IntPtr builder, GfxRect* rect, GfxPathDirection dir, uint startIndex) =>
		PathBuilder (builder).AddRect (*(S.SKRect*)rect, (S.SKPathDirection)dir, startIndex);

	internal override void sk_pathbuilder_add_rounded_rect (IntPtr builder, GfxRect* rect, float rx, float ry, GfxPathDirection dir) =>
		PathBuilder (builder).AddRoundRect (*(S.SKRect*)rect, rx, ry, (S.SKPathDirection)dir);

	internal override void sk_pathbuilder_add_rrect (IntPtr builder, IntPtr rect, GfxPathDirection dir) =>
		PathBuilder (builder).AddRoundRect (RoundRect (rect), (S.SKPathDirection)dir);

	internal override void sk_pathbuilder_add_rrect_start (IntPtr builder, IntPtr rect, GfxPathDirection dir, uint start) =>
		PathBuilder (builder).AddRoundRect (RoundRect (rect), (S.SKPathDirection)dir, start);

	internal override void sk_pathbuilder_arc_to (IntPtr builder, float rx, float ry, float xAxisRotate, GfxPathArcSize largeArc, GfxPathDirection sweep, float x, float y) =>
		PathBuilder (builder).ArcTo (rx, ry, xAxisRotate, (S.SKPathArcSize)largeArc, (S.SKPathDirection)sweep, x, y);

	internal override void sk_pathbuilder_arc_to_with_oval (IntPtr builder, GfxRect* oval, float startAngle, float sweepAngle, bool forceMoveTo) =>
		PathBuilder (builder).ArcTo (*(S.SKRect*)oval, startAngle, sweepAngle, forceMoveTo);

	internal override void sk_pathbuilder_arc_to_with_points (IntPtr builder, float x1, float y1, float x2, float y2, float radius) =>
		PathBuilder (builder).ArcTo (x1, y1, x2, y2, radius);

	internal override void sk_pathbuilder_close (IntPtr builder) =>
		PathBuilder (builder).Close ();

	internal override void sk_pathbuilder_conic_to (IntPtr builder, float x0, float y0, float x1, float y1, float w) =>
		PathBuilder (builder).ConicTo (x0, y0, x1, y1, w);

	internal override void sk_pathbuilder_cubic_to (IntPtr builder, float x0, float y0, float x1, float y1, float x2, float y2) =>
		PathBuilder (builder).CubicTo (x0, y0, x1, y1, x2, y2);

	internal override void sk_pathbuilder_line_to (IntPtr builder, float x, float y) =>
		PathBuilder (builder).LineTo (x, y);

	internal override void sk_pathbuilder_move_to (IntPtr builder, float x, float y) =>
		PathBuilder (builder).MoveTo (x, y);

	internal override void sk_pathbuilder_quad_to (IntPtr builder, float x0, float y0, float x1, float y1) =>
		PathBuilder (builder).QuadTo (x0, y0, x1, y1);

	internal override void sk_pathbuilder_rconic_to (IntPtr builder, float dx0, float dy0, float dx1, float dy1, float w) =>
		PathBuilder (builder).RConicTo (dx0, dy0, dx1, dy1, w);

	internal override void sk_pathbuilder_rcubic_to (IntPtr builder, float dx0, float dy0, float dx1, float dy1, float dx2, float dy2) =>
		PathBuilder (builder).RCubicTo (dx0, dy0, dx1, dy1, dx2, dy2);

	internal override void sk_pathbuilder_reset (IntPtr builder) =>
		PathBuilder (builder).Reset ();

	internal override void sk_pathbuilder_rline_to (IntPtr builder, float dx, float dy) =>
		PathBuilder (builder).RLineTo (dx, dy);

	internal override void sk_pathbuilder_rmove_to (IntPtr builder, float dx, float dy) =>
		PathBuilder (builder).RMoveTo (dx, dy);

	internal override void sk_pathbuilder_rquad_to (IntPtr builder, float dx0, float dy0, float dx1, float dy1) =>
		PathBuilder (builder).RQuadTo (dx0, dy0, dx1, dy1);

	internal override void sk_pathbuilder_set_filltype (IntPtr builder, GfxPathFillType filltype) =>
		PathBuilder (builder).FillType = (S.SKPathFillType)filltype;

	internal override GfxPathFillType sk_pathbuilder_get_filltype (IntPtr builder) =>
		(GfxPathFillType)PathBuilder (builder).FillType;

	internal override IntPtr sk_pathbuilder_new_from_path (IntPtr path) =>
		HandleTable.Own (new S.SKPathBuilder (Path (path)));

	internal override IntPtr sk_pathbuilder_snapshot_path (IntPtr builder) =>
		HandleTable.Own (PathBuilder (builder).Snapshot ());
}
