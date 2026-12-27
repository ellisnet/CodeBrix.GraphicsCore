using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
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

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_paint_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override bool sk_paint_can_compute_fast_bounds (sk_paint_t cpaint) =>
		Native.sk_paint_can_compute_fast_bounds (cpaint);

	internal override sk_paint_t sk_paint_clone (sk_paint_t param0) =>
		Native.sk_paint_clone (param0);

	internal override void sk_paint_compute_fast_bounds (sk_paint_t cpaint, GfxRect* orig, GfxRect* storage) =>
		Native.sk_paint_compute_fast_bounds (cpaint, orig, storage);

	internal override void sk_paint_delete (sk_paint_t param0) =>
		Native.sk_paint_delete (param0);

	internal override sk_blender_t sk_paint_get_blender (sk_paint_t cpaint) =>
		Native.sk_paint_get_blender (cpaint);

	internal override GfxBlendMode sk_paint_get_blendmode (sk_paint_t param0) =>
		Native.sk_paint_get_blendmode (param0);

	internal override UInt32 sk_paint_get_color (sk_paint_t param0) =>
		Native.sk_paint_get_color (param0);

	internal override void sk_paint_get_color4f (sk_paint_t paint, GfxColorF* color) =>
		Native.sk_paint_get_color4f (paint, color);

	internal override sk_colorfilter_t sk_paint_get_colorfilter (sk_paint_t param0) =>
		Native.sk_paint_get_colorfilter (param0);

	internal override bool sk_paint_get_fill_path (sk_paint_t cpaint, sk_path_t src, sk_pathbuilder_t dst, GfxRect* cullRect, GfxMatrix* cmatrix) =>
		Native.sk_paint_get_fill_path (cpaint, src, dst, cullRect, cmatrix);

	internal override sk_imagefilter_t sk_paint_get_imagefilter (sk_paint_t param0) =>
		Native.sk_paint_get_imagefilter (param0);

	internal override sk_maskfilter_t sk_paint_get_maskfilter (sk_paint_t param0) =>
		Native.sk_paint_get_maskfilter (param0);

	internal override sk_path_effect_t sk_paint_get_path_effect (sk_paint_t cpaint) =>
		Native.sk_paint_get_path_effect (cpaint);

	internal override sk_shader_t sk_paint_get_shader (sk_paint_t param0) =>
		Native.sk_paint_get_shader (param0);

	internal override GfxStrokeCap sk_paint_get_stroke_cap (sk_paint_t param0) =>
		Native.sk_paint_get_stroke_cap (param0);

	internal override GfxStrokeJoin sk_paint_get_stroke_join (sk_paint_t param0) =>
		Native.sk_paint_get_stroke_join (param0);

	internal override Single sk_paint_get_stroke_miter (sk_paint_t param0) =>
		Native.sk_paint_get_stroke_miter (param0);

	internal override Single sk_paint_get_stroke_width (sk_paint_t param0) =>
		Native.sk_paint_get_stroke_width (param0);

	internal override GfxPaintStyle sk_paint_get_style (sk_paint_t param0) =>
		Native.sk_paint_get_style (param0);

	internal override bool sk_paint_is_antialias (sk_paint_t param0) =>
		Native.sk_paint_is_antialias (param0);

	internal override bool sk_paint_is_dither (sk_paint_t param0) =>
		Native.sk_paint_is_dither (param0);

	internal override sk_paint_t sk_paint_new () =>
		Native.sk_paint_new ();

	internal override void sk_paint_reset (sk_paint_t param0) =>
		Native.sk_paint_reset (param0);

	internal override void sk_paint_set_antialias (sk_paint_t param0, bool param1) =>
		Native.sk_paint_set_antialias (param0, param1);

	internal override void sk_paint_set_blender (sk_paint_t paint, sk_blender_t blender) =>
		Native.sk_paint_set_blender (paint, blender);

	internal override void sk_paint_set_blendmode (sk_paint_t param0, GfxBlendMode param1) =>
		Native.sk_paint_set_blendmode (param0, param1);

	internal override void sk_paint_set_color (sk_paint_t param0, UInt32 param1) =>
		Native.sk_paint_set_color (param0, param1);

	internal override void sk_paint_set_color4f (sk_paint_t paint, GfxColorF* color, sk_colorspace_t colorspace) =>
		Native.sk_paint_set_color4f (paint, color, colorspace);

	internal override void sk_paint_set_colorfilter (sk_paint_t param0, sk_colorfilter_t param1) =>
		Native.sk_paint_set_colorfilter (param0, param1);

	internal override void sk_paint_set_dither (sk_paint_t param0, bool param1) =>
		Native.sk_paint_set_dither (param0, param1);

	internal override void sk_paint_set_imagefilter (sk_paint_t param0, sk_imagefilter_t param1) =>
		Native.sk_paint_set_imagefilter (param0, param1);

	internal override void sk_paint_set_maskfilter (sk_paint_t param0, sk_maskfilter_t param1) =>
		Native.sk_paint_set_maskfilter (param0, param1);

	internal override void sk_paint_set_path_effect (sk_paint_t cpaint, sk_path_effect_t effect) =>
		Native.sk_paint_set_path_effect (cpaint, effect);

	internal override void sk_paint_set_shader (sk_paint_t param0, sk_shader_t param1) =>
		Native.sk_paint_set_shader (param0, param1);

	internal override void sk_paint_set_stroke_cap (sk_paint_t param0, GfxStrokeCap param1) =>
		Native.sk_paint_set_stroke_cap (param0, param1);

	internal override void sk_paint_set_stroke_join (sk_paint_t param0, GfxStrokeJoin param1) =>
		Native.sk_paint_set_stroke_join (param0, param1);

	internal override void sk_paint_set_stroke_miter (sk_paint_t param0, Single miter) =>
		Native.sk_paint_set_stroke_miter (param0, miter);

	internal override void sk_paint_set_stroke_width (sk_paint_t param0, Single width) =>
		Native.sk_paint_set_stroke_width (param0, width);

	internal override void sk_paint_set_style (sk_paint_t param0, GfxPaintStyle param1) =>
		Native.sk_paint_set_style (param0, param1);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_can_compute_fast_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_paint_can_compute_fast_bounds (sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_clone")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_paint_t sk_paint_clone (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_compute_fast_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_compute_fast_bounds (sk_paint_t cpaint, GfxRect* orig, GfxRect* storage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_delete (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_blender_t sk_paint_get_blender (sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_blendmode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxBlendMode sk_paint_get_blendmode (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_paint_get_color (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_get_color4f (sk_paint_t paint, GfxColorF* color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_colorfilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_paint_get_colorfilter (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_fill_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_paint_get_fill_path (sk_paint_t cpaint, sk_path_t src, sk_pathbuilder_t dst, GfxRect* cullRect, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_imagefilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_paint_get_imagefilter (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_maskfilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_paint_get_maskfilter (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_path_effect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_paint_get_path_effect (sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_paint_get_shader (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_cap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxStrokeCap sk_paint_get_stroke_cap (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_join")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxStrokeJoin sk_paint_get_stroke_join (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_miter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_paint_get_stroke_miter (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_stroke_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_paint_get_stroke_width (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_get_style")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxPaintStyle sk_paint_get_style (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_is_antialias")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_paint_is_antialias (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_is_dither")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_paint_is_dither (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_paint_t sk_paint_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_reset (sk_paint_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_antialias")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_antialias (sk_paint_t param0, [MarshalAs (UnmanagedType.I1)] bool param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_blender (sk_paint_t paint, sk_blender_t blender);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_blendmode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_blendmode (sk_paint_t param0, GfxBlendMode param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_color (sk_paint_t param0, UInt32 param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_color4f (sk_paint_t paint, GfxColorF* color, sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_colorfilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_colorfilter (sk_paint_t param0, sk_colorfilter_t param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_dither")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_dither (sk_paint_t param0, [MarshalAs (UnmanagedType.I1)] bool param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_imagefilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_imagefilter (sk_paint_t param0, sk_imagefilter_t param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_maskfilter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_maskfilter (sk_paint_t param0, sk_maskfilter_t param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_path_effect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_path_effect (sk_paint_t cpaint, sk_path_effect_t effect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_shader (sk_paint_t param0, sk_shader_t param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_cap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_stroke_cap (sk_paint_t param0, GfxStrokeCap param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_join")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_stroke_join (sk_paint_t param0, GfxStrokeJoin param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_miter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_stroke_miter (sk_paint_t param0, Single miter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_stroke_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_stroke_width (sk_paint_t param0, Single width);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_paint_set_style")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_paint_set_style (sk_paint_t param0, GfxPaintStyle param1);
	}
}
