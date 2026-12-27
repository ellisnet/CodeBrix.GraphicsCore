using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_region_new () =>
		HandleTable.Own (new S.SKRegion ());

	internal override void sk_region_delete (IntPtr r) =>
		HandleTable.Release (r);

	internal override bool sk_region_contains (IntPtr r, IntPtr region) =>
		Region (r).Contains (Region (region));

	internal override bool sk_region_contains_point (IntPtr r, int x, int y) =>
		Region (r).Contains (x, y);

	internal override bool sk_region_contains_rect (IntPtr r, GfxRectI* rect) =>
		Region (r).Contains (*(S.SKRectI*)rect);

	internal override bool sk_region_get_boundary_path (IntPtr r, IntPtr path) =>
		Fill (path, Region (r).GetBoundaryPath ());

	internal override void sk_region_get_bounds (IntPtr r, GfxRectI* rect) =>
		*(S.SKRectI*)rect = Region (r).Bounds;

	internal override bool sk_region_intersects (IntPtr r, IntPtr src) =>
		Region (r).Intersects (Region (src));

	internal override bool sk_region_intersects_rect (IntPtr r, GfxRectI* rect) =>
		Region (r).Intersects (*(S.SKRectI*)rect);

	internal override bool sk_region_is_complex (IntPtr r) =>
		Region (r).IsComplex;

	internal override bool sk_region_is_empty (IntPtr r) =>
		Region (r).IsEmpty;

	internal override bool sk_region_is_rect (IntPtr r) =>
		Region (r).IsRect;

	internal override bool sk_region_op (IntPtr r, IntPtr region, GfxRegionOperation op) =>
		Region (r).Op (Region (region), (S.SKRegionOperation)op);

	internal override bool sk_region_op_rect (IntPtr r, GfxRectI* rect, GfxRegionOperation op) =>
		Region (r).Op (*(S.SKRectI*)rect, (S.SKRegionOperation)op);

	internal override bool sk_region_quick_contains (IntPtr r, GfxRectI* rect) =>
		Region (r).QuickContains (*(S.SKRectI*)rect);

	internal override bool sk_region_quick_reject (IntPtr r, IntPtr region) =>
		Region (r).QuickReject (Region (region));

	internal override bool sk_region_quick_reject_rect (IntPtr r, GfxRectI* rect) =>
		Region (r).QuickReject (*(S.SKRectI*)rect);

	internal override bool sk_region_set_empty (IntPtr r)
	{
		Region (r).SetEmpty ();
		return false; // what Skia returns for an empty region
	}

	internal override bool sk_region_set_path (IntPtr r, IntPtr t, IntPtr clip) =>
		Region (r).SetPath (Path (t), Region (clip));

	internal override bool sk_region_set_rect (IntPtr r, GfxRectI* rect) =>
		Region (r).SetRect (*(S.SKRectI*)rect);

	internal override bool sk_region_set_rects (IntPtr r, GfxRectI* rects, int count) =>
		Region (r).SetRects (new ReadOnlySpan<S.SKRectI> (rects, count));

	internal override bool sk_region_set_region (IntPtr r, IntPtr region) =>
		Region (r).SetRegion (Region (region));

	internal override void sk_region_translate (IntPtr r, int x, int y) =>
		Region (r).Translate (x, y);

	internal override IntPtr sk_region_iterator_new (IntPtr region) =>
		HandleTable.Own (new RegionRects (Region (region).CreateRectIterator ()));

	internal override void sk_region_iterator_delete (IntPtr iter) =>
		HandleTable.Release (iter);

	internal override bool sk_region_iterator_done (IntPtr iter) =>
		HandleTable.Get<RegionRects> (iter).Done;

	internal override void sk_region_iterator_next (IntPtr iter) =>
		HandleTable.Get<RegionRects> (iter).Next ();

	internal override void sk_region_iterator_rect (IntPtr iter, GfxRectI* rect) =>
		*(S.SKRectI*)rect = HandleTable.Get<RegionRects> (iter).Rect;

	internal override IntPtr sk_region_cliperator_new (IntPtr region, GfxRectI* clip) =>
		HandleTable.Own (new RegionRects (Region (region).CreateClipIterator (*(S.SKRectI*)clip)));

	internal override void sk_region_cliperator_delete (IntPtr iter) =>
		HandleTable.Release (iter);

	internal override bool sk_region_cliperator_done (IntPtr iter) =>
		HandleTable.Get<RegionRects> (iter).Done;

	internal override void sk_region_cliperator_next (IntPtr iter) =>
		HandleTable.Get<RegionRects> (iter).Next ();

	internal override IntPtr sk_region_spanerator_new (IntPtr region, int y, int left, int right) =>
		HandleTable.Own (Region (region).CreateSpanIterator (y, left, right));

	internal override void sk_region_spanerator_delete (IntPtr iter) =>
		HandleTable.Release (iter);

	internal override bool sk_region_spanerator_next (IntPtr iter, int* left, int* right) =>
		HandleTable.Get<S.SKRegion.SpanIterator> (iter).Next (out *left, out *right);

	/// <summary>
	/// The rectangles of a region. Skia's iterators stand on a rectangle and have functions to read it and to go on;
	/// SkiaSharp's do both in one method, so this reads one ahead.
	/// </summary>
	private sealed class RegionRects : IDisposable
	{
		private readonly S.SKObject iterator;
		private S.SKRectI rect;

		public RegionRects (S.SKObject iterator)
		{
			this.iterator = iterator;
			Next ();
		}

		public bool Done { get; private set; }

		public S.SKRectI Rect => rect;

		public void Next () =>
			Done = !(iterator is S.SKRegion.RectIterator all ? all.Next (out rect) : ((S.SKRegion.ClipIterator)iterator).Next (out rect));

		public void Dispose () => iterator.Dispose ();
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_region_cliperator_rect (IntPtr iter, GfxRectI* rect) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool sk_region_iterator_rewind (IntPtr iter) =>
		throw NotOnAndroid.Operation ();
}
