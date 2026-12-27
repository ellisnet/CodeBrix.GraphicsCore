using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_path_create_iter (IntPtr cpath, int forceClose) =>
		HandleTable.Own (Path (cpath).CreateIterator (forceClose != 0));

	internal override void sk_path_iter_destroy (IntPtr iterator) =>
		HandleTable.Release (iterator);

	internal override GfxPathVerb sk_path_iter_next (IntPtr iterator, GfxPoint* points) =>
		(GfxPathVerb)HandleTable.Get<S.SKPath.Iterator> (iterator).Next (new Span<S.SKPoint> (points, 4));

	internal override float sk_path_iter_conic_weight (IntPtr iterator) =>
		HandleTable.Get<S.SKPath.Iterator> (iterator).ConicWeight ();

	internal override int sk_path_iter_is_close_line (IntPtr iterator) =>
		HandleTable.Get<S.SKPath.Iterator> (iterator).IsCloseLine () ? 1 : 0;

	internal override int sk_path_iter_is_closed_contour (IntPtr iterator) =>
		HandleTable.Get<S.SKPath.Iterator> (iterator).IsCloseContour () ? 1 : 0;

	internal override IntPtr sk_path_create_rawiter (IntPtr cpath) =>
		HandleTable.Own (Path (cpath).CreateRawIterator ());

	internal override void sk_path_rawiter_destroy (IntPtr iterator) =>
		HandleTable.Release (iterator);

	internal override GfxPathVerb sk_path_rawiter_next (IntPtr iterator, GfxPoint* points) =>
		(GfxPathVerb)HandleTable.Get<S.SKPath.RawIterator> (iterator).Next (new Span<S.SKPoint> (points, 4));

	internal override GfxPathVerb sk_path_rawiter_peek (IntPtr iterator) =>
		(GfxPathVerb)HandleTable.Get<S.SKPath.RawIterator> (iterator).Peek ();

	internal override float sk_path_rawiter_conic_weight (IntPtr iterator) =>
		HandleTable.Get<S.SKPath.RawIterator> (iterator).ConicWeight ();

	internal override IntPtr sk_opbuilder_new () =>
		HandleTable.Own (new S.SKPath.OpBuilder ());

	internal override void sk_opbuilder_destroy (IntPtr builder) =>
		HandleTable.Release (builder);

	internal override void sk_opbuilder_add (IntPtr builder, IntPtr path, GfxPathOp op) =>
		HandleTable.Get<S.SKPath.OpBuilder> (builder).Add (Path (path), (S.SKPathOp)op);

	internal override bool sk_opbuilder_resolve (IntPtr builder, IntPtr result) =>
		HandleTable.Get<S.SKPath.OpBuilder> (builder).Resolve (Path (result));

	internal override IntPtr sk_pathmeasure_new () =>
		HandleTable.Own (new S.SKPathMeasure ());

	internal override IntPtr sk_pathmeasure_new_with_path (IntPtr path, bool forceClosed, float resScale) =>
		HandleTable.Own (new S.SKPathMeasure (Path (path), forceClosed, resScale));

	internal override void sk_pathmeasure_destroy (IntPtr pathMeasure) =>
		HandleTable.Release (pathMeasure);

	internal override void sk_pathmeasure_set_path (IntPtr pathMeasure, IntPtr path, bool forceClosed) =>
		PathMeasure (pathMeasure).SetPath (Path (path), forceClosed);

	internal override float sk_pathmeasure_get_length (IntPtr pathMeasure) =>
		PathMeasure (pathMeasure).Length;

	internal override bool sk_pathmeasure_is_closed (IntPtr pathMeasure) =>
		PathMeasure (pathMeasure).IsClosed;

	internal override bool sk_pathmeasure_next_contour (IntPtr pathMeasure) =>
		PathMeasure (pathMeasure).NextContour ();

	internal override bool sk_pathmeasure_get_matrix (IntPtr pathMeasure, float distance, GfxMatrix* matrix, GfxPathMeasureMatrixFlags flags) =>
		PathMeasure (pathMeasure).GetMatrix (distance, out *(S.SKMatrix*)matrix, (S.SKPathMeasureMatrixFlags)flags);

	internal override bool sk_pathmeasure_get_pos_tan (IntPtr pathMeasure, float distance, GfxPoint* position, GfxPoint* tangent)
	{
		bool found = PathMeasure (pathMeasure).GetPositionAndTangent (distance, out S.SKPoint foundPosition, out S.SKPoint foundTangent);
		if (found && position != null) *(S.SKPoint*)position = foundPosition;
		if (found && tangent != null) *(S.SKPoint*)tangent = foundTangent;
		return found;
	}

	internal override bool sk_pathmeasure_get_segment (IntPtr pathMeasure, float start, float stop, IntPtr dst, bool startWithMoveTo) =>
		PathMeasure (pathMeasure).GetSegment (start, stop, PathBuilder (dst), startWithMoveTo);

	private static S.SKPathMeasure PathMeasure (IntPtr handle) => HandleTable.Get<S.SKPathMeasure> (handle);

	internal override bool sk_path_get_last_point (IntPtr cpath, GfxPoint* point)
	{
		S.SKPath path = Path (cpath);
		*(S.SKPoint*)point = path.LastPoint;
		return path.PointCount > 0;
	}

	internal override int sk_path_get_points (IntPtr cpath, GfxPoint* points, int max)
	{
		S.SKPath path = Path (cpath);
		if (points == null || max == 0) return path.PointCount;
		S.SKPoint[] copy = new S.SKPoint[max];
		int count = path.GetPoints (copy, max);
		copy.AsSpan (0, Math.Min (count, max)).CopyTo (new Span<S.SKPoint> (points, max));
		return count;
	}

	internal override bool sk_path_is_line (IntPtr cpath, GfxPoint* line)
	{
		S.SKPoint[] ends = Path (cpath).GetLine ();
		if (ends != null && line != null) ends.CopyTo (new Span<S.SKPoint> (line, 2));
		return ends != null;
	}

	internal override bool sk_path_is_oval (IntPtr cpath, GfxRect* bounds)
	{
		S.SKPath path = Path (cpath);
		if (!path.IsOval) return false;
		if (bounds != null) *(S.SKRect*)bounds = path.GetOvalBounds ();
		return true;
	}

	internal override bool sk_path_is_rect (IntPtr cpath, GfxRect* rect, byte* isClosed, GfxPathDirection* direction)
	{
		S.SKPath path = Path (cpath);
		if (!path.IsRect) return false;
		S.SKRect found = path.GetRect (out bool closed, out S.SKPathDirection foundDirection);
		if (rect != null) *(S.SKRect*)rect = found;
		if (isClosed != null) *isClosed = closed ? (byte)1 : (byte)0;
		if (direction != null) *direction = (GfxPathDirection)foundDirection;
		return true;
	}

	internal override bool sk_path_is_rrect (IntPtr cpath, IntPtr bounds)
	{
		S.SKRoundRect found = Path (cpath).GetRoundRect ();
		if (found == null) return false;
		if (bounds != IntPtr.Zero) HandleTable.Replace (bounds, found);
		return true;
	}

	internal override int sk_path_convert_conic_to_quads (GfxPoint* p0, GfxPoint* p1, GfxPoint* p2, float w, GfxPoint* pts, int pow2)
	{
		S.SKPoint[] found = new S.SKPoint[(2 * (1 << pow2)) + 1];
		int count = S.SKPath.ConvertConicToQuads (*(S.SKPoint*)p0, *(S.SKPoint*)p1, *(S.SKPoint*)p2, w, found, pow2);
		found.CopyTo (new Span<S.SKPoint> (pts, found.Length));
		return count;
	}

	internal override bool sk_path_parse_svg_string (IntPtr cpath, string str) =>
		Fill (cpath, S.SKPath.ParseSvgPathData (str));

	internal override void sk_path_to_svg_string (IntPtr cpath, IntPtr str) =>
		HandleTable.Get<NativeText> (str).Set (Path (cpath).ToSvgPathData ());

	internal override IntPtr sk_path_new () =>
		HandleTable.Own (new S.SKPath ());

	internal override IntPtr sk_path_clone (IntPtr cpath) =>
		HandleTable.Own (new S.SKPath (Path (cpath)));

	internal override void sk_path_delete (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override int sk_path_count_verbs (IntPtr cpath) =>
		Path (cpath).VerbCount;

	internal override int sk_path_count_points (IntPtr cpath) =>
		Path (cpath).PointCount;

	internal override bool sk_path_contains (IntPtr cpath, float x, float y) =>
		Path (cpath).Contains (x, y);

	internal override void sk_path_get_bounds (IntPtr param0, GfxRect* param1) =>
		*(S.SKRect*)param1 = Path (param0).Bounds;

	internal override void sk_path_compute_tight_bounds (IntPtr param0, GfxRect* param1) =>
		*(S.SKRect*)param1 = Path (param0).ComputeTightBounds ();

	internal override GfxPathFillType sk_path_get_filltype (IntPtr param0) =>
		(GfxPathFillType)Path (param0).FillType;

	internal override void sk_path_set_filltype (IntPtr param0, GfxPathFillType param1) =>
		Path (param0).FillType = (S.SKPathFillType)param1;

	internal override void sk_path_get_point (IntPtr cpath, int index, GfxPoint* point) =>
		*(S.SKPoint*)point = Path (cpath).GetPoint (index);

	internal override uint sk_path_get_segment_masks (IntPtr cpath) =>
		(uint)Path (cpath).SegmentMasks;

	internal override bool sk_path_is_convex (IntPtr cpath) =>
		Path (cpath).IsConvex;

	internal override void sk_path_reset (IntPtr cpath) =>
		Path (cpath).Reset ();

	internal override void sk_path_transform (IntPtr cpath, GfxMatrix* cmatrix) =>
		Path (cpath).Transform (in *(S.SKMatrix*)cmatrix);

	internal override void sk_path_transform_to_dest (IntPtr cpath, GfxMatrix* cmatrix, IntPtr destination) =>
		Path (cpath).Transform (in *(S.SKMatrix*)cmatrix, Path (destination));

	internal override bool sk_pathop_op (IntPtr one, IntPtr two, GfxPathOp op, IntPtr result) =>
		Path (one).Op (Path (two), (S.SKPathOp)op, Path (result));

	internal override bool sk_pathop_simplify (IntPtr path, IntPtr result) =>
		Path (path).Simplify (Path (result));

	internal override bool sk_pathop_as_winding (IntPtr path, IntPtr result) =>
		Path (path).ToWinding (Path (result));

	internal override bool sk_pathop_tight_bounds (IntPtr path, GfxRect* result) =>
		Path (path).GetTightBounds (out *(S.SKRect*)result);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_path_rewind (IntPtr cpath) =>
		throw NotOnAndroid.Operation ();
}
