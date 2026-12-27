using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override bool sk_paint_can_compute_fast_bounds (IntPtr cpaint) =>
		Paint (cpaint).GetFastBounds (S.SKRect.Empty, out _);

	internal override void sk_paint_compute_fast_bounds (IntPtr cpaint, GfxRect* orig, GfxRect* storage) =>
		Paint (cpaint).GetFastBounds (*(S.SKRect*)orig, out *(S.SKRect*)storage);

	internal override IntPtr sk_paint_get_blender (IntPtr cpaint) =>
		Holding (HandleTable.Own (Paint (cpaint), static paint => paint.Blender), cpaint);

	internal override GfxBlendMode sk_paint_get_blendmode (IntPtr param0) =>
		(GfxBlendMode)Paint (param0).BlendMode;

	internal override uint sk_paint_get_color (IntPtr param0) =>
		(uint)Paint (param0).Color;

	internal override void sk_paint_get_color4f (IntPtr paint, GfxColorF* color) =>
		*(S.SKColorF*)color = Paint (paint).ColorF;

	internal override IntPtr sk_paint_get_colorfilter (IntPtr param0) =>
		Holding (HandleTable.Own (Paint (param0), static paint => paint.ColorFilter), param0);

	internal override bool sk_paint_get_fill_path (IntPtr cpaint, IntPtr src, IntPtr dst, GfxRect* cullRect, GfxMatrix* cmatrix)
	{
		S.SKMatrix matrix = cmatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)cmatrix;
		return cullRect == null
			? Paint (cpaint).GetFillPath (Path (src), PathBuilder (dst), matrix)
			: Paint (cpaint).GetFillPath (Path (src), PathBuilder (dst), *(S.SKRect*)cullRect, matrix);
	}

	internal override IntPtr sk_paint_get_imagefilter (IntPtr param0) =>
		Holding (HandleTable.Own (Paint (param0), static paint => paint.ImageFilter), param0);

	internal override IntPtr sk_paint_get_maskfilter (IntPtr param0) =>
		Holding (HandleTable.Own (Paint (param0), static paint => paint.MaskFilter), param0);

	internal override IntPtr sk_paint_get_path_effect (IntPtr cpaint) =>
		HandleTable.Own (Paint (cpaint), static paint => paint.PathEffect);

	internal override IntPtr sk_paint_get_shader (IntPtr param0) =>
		Holding (HandleTable.Own (Paint (param0), static paint => paint.Shader), param0);

	internal override GfxStrokeCap sk_paint_get_stroke_cap (IntPtr param0) =>
		(GfxStrokeCap)Paint (param0).StrokeCap;

	internal override GfxStrokeJoin sk_paint_get_stroke_join (IntPtr param0) =>
		(GfxStrokeJoin)Paint (param0).StrokeJoin;

	internal override float sk_paint_get_stroke_miter (IntPtr param0) =>
		Paint (param0).StrokeMiter;

	internal override float sk_paint_get_stroke_width (IntPtr param0) =>
		Paint (param0).StrokeWidth;

	internal override GfxPaintStyle sk_paint_get_style (IntPtr param0) =>
		(GfxPaintStyle)Paint (param0).Style;

	internal override bool sk_paint_is_antialias (IntPtr param0) =>
		Paint (param0).IsAntialias;

	internal override bool sk_paint_is_dither (IntPtr param0) =>
		Paint (param0).IsDither;

	internal override void sk_paint_set_blender (IntPtr paint, IntPtr blender) =>
		Paint (paint, blender).Blender = Blender (blender);

	internal override void sk_paint_set_blendmode (IntPtr param0, GfxBlendMode param1) =>
		Paint (param0).BlendMode = (S.SKBlendMode)param1;

	internal override void sk_paint_set_color (IntPtr param0, uint param1) =>
		Paint (param0).Color = new S.SKColor (param1);

	internal override void sk_paint_set_color4f (IntPtr paint, GfxColorF* color, IntPtr colorspace) =>
		Paint (paint).SetColor (*(S.SKColorF*)color, ColorSpace (colorspace));

	internal override void sk_paint_set_colorfilter (IntPtr param0, IntPtr param1) =>
		Paint (param0, param1).ColorFilter = ColorFilter (param1);

	internal override void sk_paint_set_dither (IntPtr param0, bool param1) =>
		Paint (param0).IsDither = param1;

	internal override void sk_paint_set_imagefilter (IntPtr param0, IntPtr param1) =>
		Paint (param0, param1).ImageFilter = ImageFilter (param1);

	internal override void sk_paint_set_maskfilter (IntPtr param0, IntPtr param1) =>
		Paint (param0, param1).MaskFilter = MaskFilter (param1);

	internal override void sk_paint_set_path_effect (IntPtr cpaint, IntPtr effect) =>
		Paint (cpaint).PathEffect = PathEffect (effect);

	internal override void sk_paint_set_shader (IntPtr param0, IntPtr param1) =>
		Paint (param0, param1).Shader = Shader (param1);

	internal override void sk_paint_set_stroke_cap (IntPtr param0, GfxStrokeCap param1) =>
		Paint (param0).StrokeCap = (S.SKStrokeCap)param1;

	internal override void sk_paint_set_stroke_join (IntPtr param0, GfxStrokeJoin param1) =>
		Paint (param0).StrokeJoin = (S.SKStrokeJoin)param1;

	internal override void sk_paint_set_stroke_miter (IntPtr param0, float miter) =>
		Paint (param0).StrokeMiter = miter;

	internal override void sk_paint_set_stroke_width (IntPtr param0, float width) =>
		Paint (param0).StrokeWidth = width;

	internal override void sk_paint_set_style (IntPtr param0, GfxPaintStyle param1) =>
		Paint (param0).Style = (S.SKPaintStyle)param1;

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr sk_paint_clone (IntPtr param0) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_paint_delete (IntPtr param0) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr sk_paint_new () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_paint_reset (IntPtr param0) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_paint_set_antialias (IntPtr param0, bool param1) =>
		throw NotOnAndroid.Operation ();
}
