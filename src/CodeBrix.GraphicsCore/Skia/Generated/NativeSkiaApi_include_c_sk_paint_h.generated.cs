using System;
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

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_paint_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual bool sk_paint_can_compute_fast_bounds (sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_can_compute_fast_bounds));

	internal virtual sk_paint_t sk_paint_clone (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_clone));

	internal virtual void sk_paint_compute_fast_bounds (sk_paint_t cpaint, GfxRect* orig, GfxRect* storage) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_compute_fast_bounds));

	internal virtual void sk_paint_delete (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_delete));

	internal virtual sk_blender_t sk_paint_get_blender (sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_blender));

	internal virtual GfxBlendMode sk_paint_get_blendmode (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_blendmode));

	internal virtual UInt32 sk_paint_get_color (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_color));

	internal virtual void sk_paint_get_color4f (sk_paint_t paint, GfxColorF* color) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_color4f));

	internal virtual sk_colorfilter_t sk_paint_get_colorfilter (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_colorfilter));

	internal virtual bool sk_paint_get_fill_path (sk_paint_t cpaint, sk_path_t src, sk_pathbuilder_t dst, GfxRect* cullRect, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_fill_path));

	internal virtual sk_imagefilter_t sk_paint_get_imagefilter (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_imagefilter));

	internal virtual sk_maskfilter_t sk_paint_get_maskfilter (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_maskfilter));

	internal virtual sk_path_effect_t sk_paint_get_path_effect (sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_path_effect));

	internal virtual sk_shader_t sk_paint_get_shader (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_shader));

	internal virtual GfxStrokeCap sk_paint_get_stroke_cap (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_stroke_cap));

	internal virtual GfxStrokeJoin sk_paint_get_stroke_join (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_stroke_join));

	internal virtual Single sk_paint_get_stroke_miter (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_stroke_miter));

	internal virtual Single sk_paint_get_stroke_width (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_stroke_width));

	internal virtual GfxPaintStyle sk_paint_get_style (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_get_style));

	internal virtual bool sk_paint_is_antialias (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_is_antialias));

	internal virtual bool sk_paint_is_dither (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_is_dither));

	internal virtual sk_paint_t sk_paint_new () =>
		throw NativeBackend.NotSupported (nameof (sk_paint_new));

	internal virtual void sk_paint_reset (sk_paint_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_reset));

	internal virtual void sk_paint_set_antialias (sk_paint_t param0, bool param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_antialias));

	internal virtual void sk_paint_set_blender (sk_paint_t paint, sk_blender_t blender) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_blender));

	internal virtual void sk_paint_set_blendmode (sk_paint_t param0, GfxBlendMode param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_blendmode));

	internal virtual void sk_paint_set_color (sk_paint_t param0, UInt32 param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_color));

	internal virtual void sk_paint_set_color4f (sk_paint_t paint, GfxColorF* color, sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_color4f));

	internal virtual void sk_paint_set_colorfilter (sk_paint_t param0, sk_colorfilter_t param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_colorfilter));

	internal virtual void sk_paint_set_dither (sk_paint_t param0, bool param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_dither));

	internal virtual void sk_paint_set_imagefilter (sk_paint_t param0, sk_imagefilter_t param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_imagefilter));

	internal virtual void sk_paint_set_maskfilter (sk_paint_t param0, sk_maskfilter_t param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_maskfilter));

	internal virtual void sk_paint_set_path_effect (sk_paint_t cpaint, sk_path_effect_t effect) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_path_effect));

	internal virtual void sk_paint_set_shader (sk_paint_t param0, sk_shader_t param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_shader));

	internal virtual void sk_paint_set_stroke_cap (sk_paint_t param0, GfxStrokeCap param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_stroke_cap));

	internal virtual void sk_paint_set_stroke_join (sk_paint_t param0, GfxStrokeJoin param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_stroke_join));

	internal virtual void sk_paint_set_stroke_miter (sk_paint_t param0, Single miter) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_stroke_miter));

	internal virtual void sk_paint_set_stroke_width (sk_paint_t param0, Single width) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_stroke_width));

	internal virtual void sk_paint_set_style (sk_paint_t param0, GfxPaintStyle param1) =>
		throw NativeBackend.NotSupported (nameof (sk_paint_set_style));
}
