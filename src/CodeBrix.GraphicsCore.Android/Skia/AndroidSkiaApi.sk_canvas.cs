using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_canvas_new_from_bitmap (IntPtr bitmap) =>
		HandleTable.Own (new S.SKCanvas (Bitmap (bitmap)));

	internal override IntPtr sk_nodraw_canvas_new (int width, int height) =>
		HandleTable.Own (new S.SKNoDrawCanvas (width, height));

	internal override IntPtr sk_nway_canvas_new (int width, int height) =>
		HandleTable.Own (new S.SKNWayCanvas (width, height));

	internal override IntPtr sk_overdraw_canvas_new (IntPtr canvas) =>
		HandleTable.Own (new S.SKOverdrawCanvas (Canvas (canvas)));

	internal override void sk_canvas_destroy (IntPtr ccanvas) =>
		HandleTable.Release (ccanvas);

	internal override void sk_nway_canvas_add_canvas (IntPtr t, IntPtr canvas) =>
		((S.SKNWayCanvas)Canvas (t)).AddCanvas (Canvas (canvas));

	internal override void sk_nway_canvas_remove_all (IntPtr t) =>
		((S.SKNWayCanvas)Canvas (t)).RemoveAll ();

	internal override void sk_nway_canvas_remove_canvas (IntPtr t, IntPtr canvas) =>
		((S.SKNWayCanvas)Canvas (t)).RemoveCanvas (Canvas (canvas));

	internal override void sk_canvas_clear (IntPtr ccanvas, uint color) =>
		Canvas (ccanvas).Clear (new S.SKColor (color));

	internal override void sk_canvas_clear_color4f (IntPtr ccanvas, GfxColorF color) =>
		Canvas (ccanvas).Clear (*(S.SKColorF*)&color);

	internal override void sk_canvas_discard (IntPtr ccanvas) =>
		Canvas (ccanvas).Discard ();

	internal override int sk_canvas_save (IntPtr ccanvas) =>
		Canvas (ccanvas).Save ();

	internal override int sk_canvas_save_layer (IntPtr ccanvas, GfxRect* crect, IntPtr cpaint) =>
		crect == null ? Canvas (ccanvas, cpaint).SaveLayer (Paint (cpaint)) : Canvas (ccanvas, cpaint).SaveLayer (*(S.SKRect*)crect, Paint (cpaint));

	internal override int sk_canvas_save_layer_rec (IntPtr ccanvas, GfxCanvasSaveLayerRecNative* crec)
	{
		S.SKCanvasSaveLayerRec rec = new S.SKCanvasSaveLayerRec {
			Bounds = crec->fBounds == null ? null : *(S.SKRect*)crec->fBounds,
			Paint = Paint (crec->fPaint),
			Backdrop = ImageFilter (crec->fBackdrop),
			Flags = (S.SKCanvasSaveLayerRecFlags)crec->fFlags,
		};
		return Canvas (ccanvas, crec->fPaint, crec->fBackdrop).SaveLayer (in rec);
	}

	internal override void sk_canvas_restore (IntPtr ccanvas) =>
		Canvas (ccanvas).Restore ();

	internal override void sk_canvas_restore_to_count (IntPtr ccanvas, int saveCount) =>
		Canvas (ccanvas).RestoreToCount (saveCount);

	internal override int sk_canvas_get_save_count (IntPtr ccanvas) =>
		Canvas (ccanvas).SaveCount;

	internal override void sk_canvas_translate (IntPtr ccanvas, float dx, float dy) =>
		Canvas (ccanvas).Translate (dx, dy);

	internal override void sk_canvas_scale (IntPtr ccanvas, float sx, float sy) =>
		Canvas (ccanvas).Scale (sx, sy);

	internal override void sk_canvas_rotate_degrees (IntPtr ccanvas, float degrees) =>
		Canvas (ccanvas).RotateDegrees (degrees);

	internal override void sk_canvas_rotate_radians (IntPtr ccanvas, float radians) =>
		Canvas (ccanvas).RotateRadians (radians);

	internal override void sk_canvas_skew (IntPtr ccanvas, float sx, float sy) =>
		Canvas (ccanvas).Skew (sx, sy);

	internal override void sk_canvas_concat (IntPtr ccanvas, GfxMatrix44* cmatrix) =>
		Canvas (ccanvas).Concat (in *(S.SKMatrix44*)cmatrix);

	internal override void sk_canvas_set_matrix (IntPtr ccanvas, GfxMatrix44* cmatrix) =>
		Canvas (ccanvas).SetMatrix (in *(S.SKMatrix44*)cmatrix);

	internal override void sk_canvas_get_matrix (IntPtr ccanvas, GfxMatrix44* cmatrix) =>
		*(S.SKMatrix44*)cmatrix = Canvas (ccanvas).TotalMatrix44;

	internal override void sk_canvas_reset_matrix (IntPtr ccanvas) =>
		Canvas (ccanvas).ResetMatrix ();

	internal override void sk_canvas_clip_path_with_operation (IntPtr ccanvas, IntPtr cpath, GfxClipOperation op, bool doAA) =>
		Canvas (ccanvas).ClipPath (Path (cpath), (S.SKClipOperation)op, doAA);

	internal override void sk_canvas_clip_rect_with_operation (IntPtr ccanvas, GfxRect* crect, GfxClipOperation op, bool doAA) =>
		Canvas (ccanvas).ClipRect (*(S.SKRect*)crect, (S.SKClipOperation)op, doAA);

	internal override void sk_canvas_clip_region (IntPtr ccanvas, IntPtr region, GfxClipOperation op) =>
		Canvas (ccanvas).ClipRegion (Region (region), (S.SKClipOperation)op);

	internal override void sk_canvas_clip_rrect_with_operation (IntPtr ccanvas, IntPtr crect, GfxClipOperation op, bool doAA) =>
		Canvas (ccanvas).ClipRoundRect (RoundRect (crect), (S.SKClipOperation)op, doAA);

	internal override bool sk_canvas_get_device_clip_bounds (IntPtr ccanvas, GfxRectI* cbounds) =>
		Canvas (ccanvas).GetDeviceClipBounds (out *(S.SKRectI*)cbounds);

	internal override bool sk_canvas_get_local_clip_bounds (IntPtr ccanvas, GfxRect* cbounds) =>
		Canvas (ccanvas).GetLocalClipBounds (out *(S.SKRect*)cbounds);

	internal override bool sk_canvas_is_clip_empty (IntPtr ccanvas) =>
		Canvas (ccanvas).IsClipEmpty;

	internal override bool sk_canvas_is_clip_rect (IntPtr ccanvas) =>
		Canvas (ccanvas).IsClipRect;

	internal override bool sk_canvas_quick_reject (IntPtr ccanvas, GfxRect* crect) =>
		Canvas (ccanvas).QuickReject (*(S.SKRect*)crect);

	internal override void sk_canvas_draw_annotation (IntPtr t, GfxRect* rect, void* key, IntPtr value) =>
		Canvas (t).DrawAnnotation (*(S.SKRect*)rect, Marshal.PtrToStringUTF8 ((IntPtr)key), Data (value));

	internal override void sk_canvas_draw_arc (IntPtr ccanvas, GfxRect* oval, float startAngle, float sweepAngle, bool useCenter, IntPtr paint) =>
		Canvas (ccanvas, paint).DrawArc (*(S.SKRect*)oval, startAngle, sweepAngle, useCenter, Paint (paint));

	internal override void sk_canvas_draw_atlas (IntPtr ccanvas, IntPtr atlas, GfxRotationScaleMatrix* xform, GfxRect* tex, uint* colors, int count, GfxBlendMode mode, GfxSamplingOptions* sampling, GfxRect* cullRect, IntPtr paint)
	{
		S.SKRect[] sprites = Array<S.SKRect> (tex, count);
		S.SKRotationScaleMatrix[] transforms = Array<S.SKRotationScaleMatrix> (xform, count);
		S.SKColor[] tints = Array<S.SKColor> (colors, count);
		if (cullRect == null)
			Canvas (ccanvas, atlas, paint).DrawAtlas (Image (atlas), sprites, transforms, tints, (S.SKBlendMode)mode, *(S.SKSamplingOptions*)sampling, Paint (paint));
		else
			Canvas (ccanvas, atlas, paint).DrawAtlas (Image (atlas), sprites, transforms, tints, (S.SKBlendMode)mode, *(S.SKSamplingOptions*)sampling, *(S.SKRect*)cullRect, Paint (paint));
	}

	internal override void sk_canvas_draw_circle (IntPtr ccanvas, float cx, float cy, float rad, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawCircle (cx, cy, rad, Paint (cpaint));

	internal override void sk_canvas_draw_color (IntPtr ccanvas, uint color, GfxBlendMode cmode) =>
		Canvas (ccanvas).DrawColor (new S.SKColor (color), (S.SKBlendMode)cmode);

	internal override void sk_canvas_draw_color4f (IntPtr ccanvas, GfxColorF color, GfxBlendMode cmode) =>
		Canvas (ccanvas).DrawColor (*(S.SKColorF*)&color, (S.SKBlendMode)cmode);

	internal override void sk_canvas_draw_drawable (IntPtr ccanvas, IntPtr cdrawable, GfxMatrix* cmatrix)
	{
		S.SKMatrix matrix = cmatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)cmatrix;
		Canvas (ccanvas, cdrawable).DrawDrawable (Drawable (cdrawable), in matrix);
	}

	internal override void sk_canvas_draw_drrect (IntPtr ccanvas, IntPtr outer, IntPtr inner, IntPtr paint) =>
		Canvas (ccanvas, paint).DrawRoundRectDifference (RoundRect (outer), RoundRect (inner), Paint (paint));

	internal override void sk_canvas_draw_image (IntPtr ccanvas, IntPtr cimage, float x, float y, GfxSamplingOptions* sampling, IntPtr cpaint) =>
		Canvas (ccanvas, cimage, cpaint).DrawImage (Image (cimage), x, y, *(S.SKSamplingOptions*)sampling, Paint (cpaint));

	internal override void sk_canvas_draw_image_nine (IntPtr ccanvas, IntPtr image, GfxRectI* center, GfxRect* dst, GfxFilterMode mode, IntPtr paint) =>
		Canvas (ccanvas, image, paint).DrawImageNinePatch (Image (image), *(S.SKRectI*)center, *(S.SKRect*)dst, (S.SKFilterMode)mode, Paint (paint));

	internal override void sk_canvas_draw_image_rect (IntPtr ccanvas, IntPtr cimage, GfxRect* csrcR, GfxRect* cdstR, GfxSamplingOptions* sampling, IntPtr cpaint)
	{
		if (csrcR == null)
			Canvas (ccanvas, cimage, cpaint).DrawImage (Image (cimage), *(S.SKRect*)cdstR, *(S.SKSamplingOptions*)sampling, Paint (cpaint));
		else
			Canvas (ccanvas, cimage, cpaint).DrawImage (Image (cimage), *(S.SKRect*)csrcR, *(S.SKRect*)cdstR, *(S.SKSamplingOptions*)sampling, Paint (cpaint));
	}

	internal override void sk_canvas_draw_line (IntPtr ccanvas, float x0, float y0, float x1, float y1, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawLine (x0, y0, x1, y1, Paint (cpaint));

	internal override void sk_canvas_draw_link_destination_annotation (IntPtr t, GfxRect* rect, IntPtr value) =>
		Canvas (t).DrawLinkDestinationAnnotation (*(S.SKRect*)rect, Data (value));

	internal override void sk_canvas_draw_named_destination_annotation (IntPtr t, GfxPoint* point, IntPtr value) =>
		Canvas (t).DrawNamedDestinationAnnotation (*(S.SKPoint*)point, Data (value));

	internal override void sk_canvas_draw_oval (IntPtr ccanvas, GfxRect* crect, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawOval (*(S.SKRect*)crect, Paint (cpaint));

	internal override void sk_canvas_draw_paint (IntPtr ccanvas, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawPaint (Paint (cpaint));

	internal override void sk_canvas_draw_patch (IntPtr ccanvas, GfxPoint* cubics, uint* colors, GfxPoint* texCoords, GfxBlendMode mode, IntPtr paint) =>
		Canvas (ccanvas, paint).DrawPatch (Array<S.SKPoint> (cubics, 12), Array<S.SKColor> (colors, 4), Array<S.SKPoint> (texCoords, 4), (S.SKBlendMode)mode, Paint (paint));

	internal override void sk_canvas_draw_path (IntPtr ccanvas, IntPtr cpath, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawPath (Path (cpath), Paint (cpaint));

	internal override void sk_canvas_draw_picture (IntPtr ccanvas, IntPtr cpicture, GfxMatrix* cmatrix, IntPtr cpaint)
	{
		if (cmatrix == null)
			Canvas (ccanvas, cpicture, cpaint).DrawPicture (Picture (cpicture), Paint (cpaint));
		else
			Canvas (ccanvas, cpicture, cpaint).DrawPicture (Picture (cpicture), in *(S.SKMatrix*)cmatrix, Paint (cpaint));
	}

	internal override void sk_canvas_draw_point (IntPtr ccanvas, float x, float y, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawPoint (x, y, Paint (cpaint));

	internal override void sk_canvas_draw_points (IntPtr ccanvas, GfxPointMode pointMode, IntPtr count, GfxPoint* points, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawPoints ((S.SKPointMode)pointMode, Array<S.SKPoint> (points, Size (count)), Paint (cpaint));

	internal override void sk_canvas_draw_rect (IntPtr ccanvas, GfxRect* crect, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawRect (*(S.SKRect*)crect, Paint (cpaint));

	internal override void sk_canvas_draw_region (IntPtr ccanvas, IntPtr cregion, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawRegion (Region (cregion), Paint (cpaint));

	internal override void sk_canvas_draw_round_rect (IntPtr ccanvas, GfxRect* crect, float rx, float ry, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawRoundRect (*(S.SKRect*)crect, rx, ry, Paint (cpaint));

	internal override void sk_canvas_draw_rrect (IntPtr ccanvas, IntPtr crect, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawRoundRect (RoundRect (crect), Paint (cpaint));

	internal override void sk_canvas_draw_text_blob (IntPtr ccanvas, IntPtr text, float x, float y, IntPtr cpaint) =>
		Canvas (ccanvas, cpaint).DrawText (TextBlob (text), x, y, Paint (cpaint));

	internal override void sk_canvas_draw_url_annotation (IntPtr t, GfxRect* rect, IntPtr value) =>
		Canvas (t).DrawUrlAnnotation (*(S.SKRect*)rect, Data (value));

	internal override void sk_canvas_draw_vertices (IntPtr ccanvas, IntPtr vertices, GfxBlendMode mode, IntPtr paint) =>
		Canvas (ccanvas, paint).DrawVertices (Vertices (vertices), (S.SKBlendMode)mode, Paint (paint));

	internal override void sk_canvas_draw_mesh (IntPtr ccanvas, IntPtr mesh, IntPtr blender, IntPtr paint) =>
		Canvas (ccanvas, mesh, blender, paint).DrawMesh (Mesh (mesh), Blender (blender), Paint (paint));

	internal override void sk_canvas_draw_image_lattice (IntPtr ccanvas, IntPtr image, GfxLatticeInternal* lattice, GfxRect* dst, GfxFilterMode mode, IntPtr paint)
	{
		int cells = (lattice->fXCount + 1) * (lattice->fYCount + 1);
		S.SKLattice copy = new S.SKLattice {
			XDivs = Array<int> (lattice->fXDivs, lattice->fXCount),
			YDivs = Array<int> (lattice->fYDivs, lattice->fYCount),
			RectTypes = Array<S.SKLatticeRectType> (lattice->fRectTypes, cells),
			Bounds = lattice->fBounds == null ? null : *(S.SKRectI*)lattice->fBounds,
			Colors = Array<S.SKColor> (lattice->fColors, cells),
		};
		Canvas (ccanvas, image, paint).DrawImageLattice (Image (image), copy, *(S.SKRect*)dst, (S.SKFilterMode)mode, Paint (paint));
	}

	// The native function lends the surface: the caller gets no reference. Without a handle of its own the surface was disposed, and so is its canvas.
	internal override IntPtr sk_get_surface (IntPtr canvas) =>
		HandleTable.Find (Canvas (canvas).Surface);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_canvas_draw_simple_text (IntPtr ccanvas, void* text, IntPtr byte_length, GfxTextEncoding encoding, float x, float y, IntPtr cfont, IntPtr cpaint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr sk_canvas_new_from_raster (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, IntPtr props) =>
		throw NotOnAndroid.Operation ();

	internal override void sk_nodraw_canvas_destroy (IntPtr t) =>
		HandleTable.Release (t);

	internal override void sk_nway_canvas_destroy (IntPtr t) =>
		HandleTable.Release (t);

	internal override void sk_overdraw_canvas_destroy (IntPtr canvas) =>
		HandleTable.Release (canvas);
}
