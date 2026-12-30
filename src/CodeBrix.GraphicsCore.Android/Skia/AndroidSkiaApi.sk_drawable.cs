using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_drawable_unref (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override IntPtr sk_drawable_approximate_bytes_used (IntPtr param0) =>
		Drawable (param0).ApproximateBytesUsed;

	internal override void sk_drawable_draw (IntPtr param0, IntPtr param1, GfxMatrix* param2)
	{
		S.SKMatrix matrix = param2 == null ? S.SKMatrix.Identity : *(S.SKMatrix*)param2;
		Drawable (param0).Draw (Canvas (param1, param0), in matrix);
	}

	internal override void sk_drawable_get_bounds (IntPtr param0, GfxRect* param1) =>
		*(S.SKRect*)param1 = Drawable (param0).Bounds;

	internal override uint sk_drawable_get_generation_id (IntPtr param0) =>
		Drawable (param0).GenerationId;

	internal override IntPtr sk_drawable_new_picture_snapshot (IntPtr param0) =>
		Holding (HandleTable.Own (Drawable (param0), static drawable => Snapshot (drawable)), param0);

	// None when the application's drawable gives none: the empty picture is only for a recording.
	private static S.SKPicture Snapshot (S.SKDrawable drawable)
	{
		S.SKPicture picture = drawable.Snapshot ();
		return drawable is ManagedDrawable { HasNoSnapshot: true } ? null : picture;
	}

	internal override void sk_drawable_notify_drawing_changed (IntPtr param0) =>
		Drawable (param0).NotifyDrawingChanged ();
}
