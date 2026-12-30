using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_imagefilter_t = System.IntPtr;
using sk_maskfilter_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_path_effect_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_pathbuilder_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_paint.h

	// bool sk_paint_can_compute_fast_bounds(const sk_paint_t* cpaint)
	internal static bool sk_paint_can_compute_fast_bounds (sk_paint_t cpaint) =>
		Backend.sk_paint_can_compute_fast_bounds (NativeHandle.Live (cpaint, "GfxPaint"));

	// sk_paint_t* sk_paint_clone(sk_paint_t*)
	internal static sk_paint_t sk_paint_clone (sk_paint_t param0) =>
		Backend.sk_paint_clone (NativeHandle.Live (param0, "GfxPaint"));

	// void sk_paint_compute_fast_bounds(const sk_paint_t* cpaint, const sk_rect_t* orig, sk_rect_t* storage)
	internal static void sk_paint_compute_fast_bounds (sk_paint_t cpaint, GfxRect* orig, GfxRect* storage) =>
		Backend.sk_paint_compute_fast_bounds (NativeHandle.Live (cpaint, "GfxPaint"), orig, storage);

	// void sk_paint_delete(sk_paint_t*)
	internal static void sk_paint_delete (sk_paint_t param0) =>
		Backend.sk_paint_delete (param0);

	// sk_blender_t* sk_paint_get_blender(sk_paint_t* cpaint)
	internal static sk_blender_t sk_paint_get_blender (sk_paint_t cpaint) =>
		Backend.sk_paint_get_blender (NativeHandle.Live (cpaint, "GfxPaint"));

	// sk_blendmode_t sk_paint_get_blendmode(sk_paint_t*)
	internal static GfxBlendMode sk_paint_get_blendmode (sk_paint_t param0) =>
		Backend.sk_paint_get_blendmode (NativeHandle.Live (param0, "GfxPaint"));

	// sk_color_t sk_paint_get_color(const sk_paint_t*)
	internal static UInt32 sk_paint_get_color (sk_paint_t param0) =>
		Backend.sk_paint_get_color (NativeHandle.Live (param0, "GfxPaint"));

	// void sk_paint_get_color4f(const sk_paint_t* paint, sk_color4f_t* color)
	internal static void sk_paint_get_color4f (sk_paint_t paint, GfxColorF* color) =>
		Backend.sk_paint_get_color4f (NativeHandle.Live (paint, "GfxPaint"), color);

	// sk_colorfilter_t* sk_paint_get_colorfilter(sk_paint_t*)
	internal static sk_colorfilter_t sk_paint_get_colorfilter (sk_paint_t param0) =>
		Backend.sk_paint_get_colorfilter (NativeHandle.Live (param0, "GfxPaint"));

	// bool sk_paint_get_fill_path(const sk_paint_t* cpaint, const sk_path_t* src, sk_pathbuilder_t* dst, const sk_rect_t* cullRect, const sk_matrix_t* cmatrix)
	internal static bool sk_paint_get_fill_path (sk_paint_t cpaint, sk_path_t src, sk_pathbuilder_t dst, GfxRect* cullRect, GfxMatrix* cmatrix) =>
		Backend.sk_paint_get_fill_path (NativeHandle.Live (cpaint, "GfxPaint"), NativeHandle.Live (src, "GfxPath"), NativeHandle.Live (dst, "GfxPathBuilder"), cullRect, cmatrix);

	// sk_imagefilter_t* sk_paint_get_imagefilter(sk_paint_t*)
	internal static sk_imagefilter_t sk_paint_get_imagefilter (sk_paint_t param0) =>
		Backend.sk_paint_get_imagefilter (NativeHandle.Live (param0, "GfxPaint"));

	// sk_maskfilter_t* sk_paint_get_maskfilter(sk_paint_t*)
	internal static sk_maskfilter_t sk_paint_get_maskfilter (sk_paint_t param0) =>
		Backend.sk_paint_get_maskfilter (NativeHandle.Live (param0, "GfxPaint"));

	// sk_path_effect_t* sk_paint_get_path_effect(sk_paint_t* cpaint)
	internal static sk_path_effect_t sk_paint_get_path_effect (sk_paint_t cpaint) =>
		Backend.sk_paint_get_path_effect (NativeHandle.Live (cpaint, "GfxPaint"));

	// sk_shader_t* sk_paint_get_shader(sk_paint_t*)
	internal static sk_shader_t sk_paint_get_shader (sk_paint_t param0) =>
		Backend.sk_paint_get_shader (NativeHandle.Live (param0, "GfxPaint"));

	// sk_stroke_cap_t sk_paint_get_stroke_cap(const sk_paint_t*)
	internal static GfxStrokeCap sk_paint_get_stroke_cap (sk_paint_t param0) =>
		Backend.sk_paint_get_stroke_cap (NativeHandle.Live (param0, "GfxPaint"));

	// sk_stroke_join_t sk_paint_get_stroke_join(const sk_paint_t*)
	internal static GfxStrokeJoin sk_paint_get_stroke_join (sk_paint_t param0) =>
		Backend.sk_paint_get_stroke_join (NativeHandle.Live (param0, "GfxPaint"));

	// float sk_paint_get_stroke_miter(const sk_paint_t*)
	internal static Single sk_paint_get_stroke_miter (sk_paint_t param0) =>
		Backend.sk_paint_get_stroke_miter (NativeHandle.Live (param0, "GfxPaint"));

	// float sk_paint_get_stroke_width(const sk_paint_t*)
	internal static Single sk_paint_get_stroke_width (sk_paint_t param0) =>
		Backend.sk_paint_get_stroke_width (NativeHandle.Live (param0, "GfxPaint"));

	// sk_paint_style_t sk_paint_get_style(const sk_paint_t*)
	internal static GfxPaintStyle sk_paint_get_style (sk_paint_t param0) =>
		Backend.sk_paint_get_style (NativeHandle.Live (param0, "GfxPaint"));

	// bool sk_paint_is_antialias(const sk_paint_t*)
	internal static bool sk_paint_is_antialias (sk_paint_t param0) =>
		Backend.sk_paint_is_antialias (NativeHandle.Live (param0, "GfxPaint"));

	// bool sk_paint_is_dither(const sk_paint_t*)
	internal static bool sk_paint_is_dither (sk_paint_t param0) =>
		Backend.sk_paint_is_dither (NativeHandle.Live (param0, "GfxPaint"));

	// sk_paint_t* sk_paint_new()
	internal static sk_paint_t sk_paint_new () =>
		Backend.sk_paint_new ();

	// void sk_paint_reset(sk_paint_t*)
	internal static void sk_paint_reset (sk_paint_t param0) =>
		Backend.sk_paint_reset (NativeHandle.Live (param0, "GfxPaint"));

	// void sk_paint_set_antialias(sk_paint_t*, bool)
	internal static void sk_paint_set_antialias (sk_paint_t param0, bool param1) =>
		Backend.sk_paint_set_antialias (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_blender(sk_paint_t* paint, sk_blender_t* blender)
	internal static void sk_paint_set_blender (sk_paint_t paint, sk_blender_t blender) =>
		Backend.sk_paint_set_blender (NativeHandle.Live (paint, "GfxPaint"), blender);

	// void sk_paint_set_blendmode(sk_paint_t*, sk_blendmode_t)
	internal static void sk_paint_set_blendmode (sk_paint_t param0, GfxBlendMode param1) =>
		Backend.sk_paint_set_blendmode (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_color(sk_paint_t*, sk_color_t)
	internal static void sk_paint_set_color (sk_paint_t param0, UInt32 param1) =>
		Backend.sk_paint_set_color (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_color4f(sk_paint_t* paint, sk_color4f_t* color, sk_colorspace_t* colorspace)
	internal static void sk_paint_set_color4f (sk_paint_t paint, GfxColorF* color, sk_colorspace_t colorspace) =>
		Backend.sk_paint_set_color4f (NativeHandle.Live (paint, "GfxPaint"), color, colorspace);

	// void sk_paint_set_colorfilter(sk_paint_t*, sk_colorfilter_t*)
	internal static void sk_paint_set_colorfilter (sk_paint_t param0, sk_colorfilter_t param1) =>
		Backend.sk_paint_set_colorfilter (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_dither(sk_paint_t*, bool)
	internal static void sk_paint_set_dither (sk_paint_t param0, bool param1) =>
		Backend.sk_paint_set_dither (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_imagefilter(sk_paint_t*, sk_imagefilter_t*)
	internal static void sk_paint_set_imagefilter (sk_paint_t param0, sk_imagefilter_t param1) =>
		Backend.sk_paint_set_imagefilter (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_maskfilter(sk_paint_t*, sk_maskfilter_t*)
	internal static void sk_paint_set_maskfilter (sk_paint_t param0, sk_maskfilter_t param1) =>
		Backend.sk_paint_set_maskfilter (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_path_effect(sk_paint_t* cpaint, sk_path_effect_t* effect)
	internal static void sk_paint_set_path_effect (sk_paint_t cpaint, sk_path_effect_t effect) =>
		Backend.sk_paint_set_path_effect (NativeHandle.Live (cpaint, "GfxPaint"), effect);

	// void sk_paint_set_shader(sk_paint_t*, sk_shader_t*)
	internal static void sk_paint_set_shader (sk_paint_t param0, sk_shader_t param1) =>
		Backend.sk_paint_set_shader (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_stroke_cap(sk_paint_t*, sk_stroke_cap_t)
	internal static void sk_paint_set_stroke_cap (sk_paint_t param0, GfxStrokeCap param1) =>
		Backend.sk_paint_set_stroke_cap (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_stroke_join(sk_paint_t*, sk_stroke_join_t)
	internal static void sk_paint_set_stroke_join (sk_paint_t param0, GfxStrokeJoin param1) =>
		Backend.sk_paint_set_stroke_join (NativeHandle.Live (param0, "GfxPaint"), param1);

	// void sk_paint_set_stroke_miter(sk_paint_t*, float miter)
	internal static void sk_paint_set_stroke_miter (sk_paint_t param0, Single miter) =>
		Backend.sk_paint_set_stroke_miter (NativeHandle.Live (param0, "GfxPaint"), miter);

	// void sk_paint_set_stroke_width(sk_paint_t*, float width)
	internal static void sk_paint_set_stroke_width (sk_paint_t param0, Single width) =>
		Backend.sk_paint_set_stroke_width (NativeHandle.Live (param0, "GfxPaint"), width);

	// void sk_paint_set_style(sk_paint_t*, sk_paint_style_t)
	internal static void sk_paint_set_style (sk_paint_t param0, GfxPaintStyle param1) =>
		Backend.sk_paint_set_style (NativeHandle.Live (param0, "GfxPaint"), param1);

	#endregion

}
