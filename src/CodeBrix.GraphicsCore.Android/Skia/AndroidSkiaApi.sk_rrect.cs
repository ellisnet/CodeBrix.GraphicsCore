using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_rrect_new () =>
		HandleTable.Own (new S.SKRoundRect ());

	internal override IntPtr sk_rrect_new_copy (IntPtr rrect) =>
		HandleTable.Own (new S.SKRoundRect (RoundRect (rrect)));

	internal override void sk_rrect_delete (IntPtr rrect) =>
		HandleTable.Release (rrect);

	internal override bool sk_rrect_contains (IntPtr rrect, GfxRect* rect) =>
		RoundRect (rrect).Contains (*(S.SKRect*)rect);

	internal override float sk_rrect_get_height (IntPtr rrect) =>
		RoundRect (rrect).Height;

	internal override float sk_rrect_get_width (IntPtr rrect) =>
		RoundRect (rrect).Width;

	internal override void sk_rrect_get_radii (IntPtr rrect, GfxRoundRectCorner corner, GfxPoint* radii) =>
		*(S.SKPoint*)radii = RoundRect (rrect).GetRadii ((S.SKRoundRectCorner)corner);

	internal override void sk_rrect_get_rect (IntPtr rrect, GfxRect* rect) =>
		*(S.SKRect*)rect = RoundRect (rrect).Rect;

	internal override GfxRoundRectType sk_rrect_get_type (IntPtr rrect) =>
		(GfxRoundRectType)RoundRect (rrect).Type;

	internal override bool sk_rrect_is_valid (IntPtr rrect) =>
		RoundRect (rrect).IsValid;

	internal override void sk_rrect_inset (IntPtr rrect, float dx, float dy) =>
		RoundRect (rrect).Deflate (dx, dy);

	internal override void sk_rrect_outset (IntPtr rrect, float dx, float dy) =>
		RoundRect (rrect).Inflate (dx, dy);

	internal override void sk_rrect_offset (IntPtr rrect, float dx, float dy) =>
		RoundRect (rrect).Offset (dx, dy);

	internal override void sk_rrect_set_empty (IntPtr rrect) =>
		RoundRect (rrect).SetEmpty ();

	internal override void sk_rrect_set_nine_patch (IntPtr rrect, GfxRect* rect, float leftRad, float topRad, float rightRad, float bottomRad) =>
		RoundRect (rrect).SetNinePatch (*(S.SKRect*)rect, leftRad, topRad, rightRad, bottomRad);

	internal override void sk_rrect_set_oval (IntPtr rrect, GfxRect* rect) =>
		RoundRect (rrect).SetOval (*(S.SKRect*)rect);

	internal override void sk_rrect_set_rect (IntPtr rrect, GfxRect* rect) =>
		RoundRect (rrect).SetRect (*(S.SKRect*)rect);

	internal override void sk_rrect_set_rect_xy (IntPtr rrect, GfxRect* rect, float xRad, float yRad) =>
		RoundRect (rrect).SetRect (*(S.SKRect*)rect, xRad, yRad);

	internal override void sk_rrect_set_rect_radii (IntPtr rrect, GfxRect* rect, GfxPoint* radii) =>
		RoundRect (rrect).SetRectRadii (*(S.SKRect*)rect, new ReadOnlySpan<S.SKPoint> (radii, 4));

	internal override bool sk_rrect_transform (IntPtr rrect, GfxMatrix* matrix, IntPtr dest)
	{
		if (!RoundRect (rrect).TryTransform (*(S.SKMatrix*)matrix, out S.SKRoundRect transformed)) return false;
		HandleTable.Replace (dest, transformed);
		return true;
	}
}
