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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_can_compute_fast_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_paint_can_compute_fast_bounds (sk_paint_t cpaint);

	// sk_paint_t* sk_paint_clone(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_clone")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_paint_t sk_paint_clone (sk_paint_t param0);

	// void sk_paint_compute_fast_bounds(const sk_paint_t* cpaint, const sk_rect_t* orig, sk_rect_t* storage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_compute_fast_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_compute_fast_bounds (sk_paint_t cpaint, SKRect* orig, SKRect* storage);

	// void sk_paint_delete(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_delete (sk_paint_t param0);

	// sk_blender_t* sk_paint_get_blender(sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_blender")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_blender_t sk_paint_get_blender (sk_paint_t cpaint);

	// sk_blendmode_t sk_paint_get_blendmode(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_blendmode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKBlendMode sk_paint_get_blendmode (sk_paint_t param0);

	// sk_color_t sk_paint_get_color(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_paint_get_color (sk_paint_t param0);

	// void sk_paint_get_color4f(const sk_paint_t* paint, sk_color4f_t* color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_get_color4f (sk_paint_t paint, SKColorF* color);

	// sk_colorfilter_t* sk_paint_get_colorfilter(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_colorfilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_paint_get_colorfilter (sk_paint_t param0);

	// bool sk_paint_get_fill_path(const sk_paint_t* cpaint, const sk_path_t* src, sk_pathbuilder_t* dst, const sk_rect_t* cullRect, const sk_matrix_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_fill_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_paint_get_fill_path (sk_paint_t cpaint, sk_path_t src, sk_pathbuilder_t dst, SKRect* cullRect, SKMatrix* cmatrix);

	// sk_imagefilter_t* sk_paint_get_imagefilter(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_imagefilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_imagefilter_t sk_paint_get_imagefilter (sk_paint_t param0);

	// sk_maskfilter_t* sk_paint_get_maskfilter(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_maskfilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_paint_get_maskfilter (sk_paint_t param0);

	// sk_path_effect_t* sk_paint_get_path_effect(sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_path_effect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_path_effect_t sk_paint_get_path_effect (sk_paint_t cpaint);

	// sk_shader_t* sk_paint_get_shader(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_paint_get_shader (sk_paint_t param0);

	// sk_stroke_cap_t sk_paint_get_stroke_cap(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_cap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKStrokeCap sk_paint_get_stroke_cap (sk_paint_t param0);

	// sk_stroke_join_t sk_paint_get_stroke_join(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_join")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKStrokeJoin sk_paint_get_stroke_join (sk_paint_t param0);

	// float sk_paint_get_stroke_miter(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_miter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_paint_get_stroke_miter (sk_paint_t param0);

	// float sk_paint_get_stroke_width(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_width")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_paint_get_stroke_width (sk_paint_t param0);

	// sk_paint_style_t sk_paint_get_style(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_style")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKPaintStyle sk_paint_get_style (sk_paint_t param0);

	// bool sk_paint_is_antialias(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_is_antialias")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_paint_is_antialias (sk_paint_t param0);

	// bool sk_paint_is_dither(const sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_is_dither")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_paint_is_dither (sk_paint_t param0);

	// sk_paint_t* sk_paint_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_paint_t sk_paint_new ();

	// void sk_paint_reset(sk_paint_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_reset (sk_paint_t param0);

	// void sk_paint_set_antialias(sk_paint_t*, bool)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_antialias")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_antialias (sk_paint_t param0, [MarshalAs (UnmanagedType.I1)] bool param1);

	// void sk_paint_set_blender(sk_paint_t* paint, sk_blender_t* blender)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_blender")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_blender (sk_paint_t paint, sk_blender_t blender);

	// void sk_paint_set_blendmode(sk_paint_t*, sk_blendmode_t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_blendmode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_blendmode (sk_paint_t param0, SKBlendMode param1);

	// void sk_paint_set_color(sk_paint_t*, sk_color_t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_color (sk_paint_t param0, UInt32 param1);

	// void sk_paint_set_color4f(sk_paint_t* paint, sk_color4f_t* color, sk_colorspace_t* colorspace)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_color4f (sk_paint_t paint, SKColorF* color, sk_colorspace_t colorspace);

	// void sk_paint_set_colorfilter(sk_paint_t*, sk_colorfilter_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_colorfilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_colorfilter (sk_paint_t param0, sk_colorfilter_t param1);

	// void sk_paint_set_dither(sk_paint_t*, bool)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_dither")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_dither (sk_paint_t param0, [MarshalAs (UnmanagedType.I1)] bool param1);

	// void sk_paint_set_imagefilter(sk_paint_t*, sk_imagefilter_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_imagefilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_imagefilter (sk_paint_t param0, sk_imagefilter_t param1);

	// void sk_paint_set_maskfilter(sk_paint_t*, sk_maskfilter_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_maskfilter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_maskfilter (sk_paint_t param0, sk_maskfilter_t param1);

	// void sk_paint_set_path_effect(sk_paint_t* cpaint, sk_path_effect_t* effect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_path_effect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_path_effect (sk_paint_t cpaint, sk_path_effect_t effect);

	// void sk_paint_set_shader(sk_paint_t*, sk_shader_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_shader (sk_paint_t param0, sk_shader_t param1);

	// void sk_paint_set_stroke_cap(sk_paint_t*, sk_stroke_cap_t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_cap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_stroke_cap (sk_paint_t param0, SKStrokeCap param1);

	// void sk_paint_set_stroke_join(sk_paint_t*, sk_stroke_join_t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_join")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_stroke_join (sk_paint_t param0, SKStrokeJoin param1);

	// void sk_paint_set_stroke_miter(sk_paint_t*, float miter)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_miter")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_stroke_miter (sk_paint_t param0, Single miter);

	// void sk_paint_set_stroke_width(sk_paint_t*, float width)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_width")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_stroke_width (sk_paint_t param0, Single width);

	// void sk_paint_set_style(sk_paint_t*, sk_paint_style_t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_style")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_paint_set_style (sk_paint_t param0, SKPaintStyle param1);

	#endregion

}
