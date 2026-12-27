using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_bitmap_t = System.IntPtr;
using sk_blender_t = System.IntPtr;
using sk_canvas_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_drawable_t = System.IntPtr;
using sk_font_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_mesh_t = System.IntPtr;
using sk_nodraw_canvas_t = System.IntPtr;
using sk_nway_canvas_t = System.IntPtr;
using sk_overdraw_canvas_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_path_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_region_t = System.IntPtr;
using sk_rrect_t = System.IntPtr;
using sk_surface_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;
using sk_textblob_t = System.IntPtr;
using sk_vertices_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_canvas_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color) =>
		Native.sk_canvas_clear (ccanvas, color);

	internal override void sk_canvas_clear_color4f (sk_canvas_t ccanvas, GfxColorF color) =>
		Native.sk_canvas_clear_color4f (ccanvas, color);

	internal override void sk_canvas_clip_path_with_operation (sk_canvas_t ccanvas, sk_path_t cpath, GfxClipOperation op, bool doAA) =>
		Native.sk_canvas_clip_path_with_operation (ccanvas, cpath, op, doAA);

	internal override void sk_canvas_clip_rect_with_operation (sk_canvas_t ccanvas, GfxRect* crect, GfxClipOperation op, bool doAA) =>
		Native.sk_canvas_clip_rect_with_operation (ccanvas, crect, op, doAA);

	internal override void sk_canvas_clip_region (sk_canvas_t ccanvas, sk_region_t region, GfxClipOperation op) =>
		Native.sk_canvas_clip_region (ccanvas, region, op);

	internal override void sk_canvas_clip_rrect_with_operation (sk_canvas_t ccanvas, sk_rrect_t crect, GfxClipOperation op, bool doAA) =>
		Native.sk_canvas_clip_rrect_with_operation (ccanvas, crect, op, doAA);

	internal override void sk_canvas_concat (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Native.sk_canvas_concat (ccanvas, cmatrix);

	internal override void sk_canvas_destroy (sk_canvas_t ccanvas) =>
		Native.sk_canvas_destroy (ccanvas);

	internal override void sk_canvas_discard (sk_canvas_t ccanvas) =>
		Native.sk_canvas_discard (ccanvas);

	internal override void sk_canvas_draw_annotation (sk_canvas_t t, GfxRect* rect, void* key, sk_data_t value) =>
		Native.sk_canvas_draw_annotation (t, rect, key, value);

	internal override void sk_canvas_draw_arc (sk_canvas_t ccanvas, GfxRect* oval, Single startAngle, Single sweepAngle, bool useCenter, sk_paint_t paint) =>
		Native.sk_canvas_draw_arc (ccanvas, oval, startAngle, sweepAngle, useCenter, paint);

	internal override void sk_canvas_draw_atlas (sk_canvas_t ccanvas, sk_image_t atlas, GfxRotationScaleMatrix* xform, GfxRect* tex, UInt32* colors, Int32 count, GfxBlendMode mode, GfxSamplingOptions* sampling, GfxRect* cullRect, sk_paint_t paint) =>
		Native.sk_canvas_draw_atlas (ccanvas, atlas, xform, tex, colors, count, mode, sampling, cullRect, paint);

	internal override void sk_canvas_draw_circle (sk_canvas_t ccanvas, Single cx, Single cy, Single rad, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_circle (ccanvas, cx, cy, rad, cpaint);

	internal override void sk_canvas_draw_color (sk_canvas_t ccanvas, UInt32 color, GfxBlendMode cmode) =>
		Native.sk_canvas_draw_color (ccanvas, color, cmode);

	internal override void sk_canvas_draw_color4f (sk_canvas_t ccanvas, GfxColorF color, GfxBlendMode cmode) =>
		Native.sk_canvas_draw_color4f (ccanvas, color, cmode);

	internal override void sk_canvas_draw_drawable (sk_canvas_t ccanvas, sk_drawable_t cdrawable, GfxMatrix* cmatrix) =>
		Native.sk_canvas_draw_drawable (ccanvas, cdrawable, cmatrix);

	internal override void sk_canvas_draw_drrect (sk_canvas_t ccanvas, sk_rrect_t outer, sk_rrect_t inner, sk_paint_t paint) =>
		Native.sk_canvas_draw_drrect (ccanvas, outer, inner, paint);

	internal override void sk_canvas_draw_image (sk_canvas_t ccanvas, sk_image_t cimage, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_image (ccanvas, cimage, x, y, sampling, cpaint);

	internal override void sk_canvas_draw_image_lattice (sk_canvas_t ccanvas, sk_image_t image, GfxLatticeInternal* lattice, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		Native.sk_canvas_draw_image_lattice (ccanvas, image, lattice, dst, mode, paint);

	internal override void sk_canvas_draw_image_nine (sk_canvas_t ccanvas, sk_image_t image, GfxRectI* center, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		Native.sk_canvas_draw_image_nine (ccanvas, image, center, dst, mode, paint);

	internal override void sk_canvas_draw_image_rect (sk_canvas_t ccanvas, sk_image_t cimage, GfxRect* csrcR, GfxRect* cdstR, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_image_rect (ccanvas, cimage, csrcR, cdstR, sampling, cpaint);

	internal override void sk_canvas_draw_line (sk_canvas_t ccanvas, Single x0, Single y0, Single x1, Single y1, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_line (ccanvas, x0, y0, x1, y1, cpaint);

	internal override void sk_canvas_draw_link_destination_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		Native.sk_canvas_draw_link_destination_annotation (t, rect, value);

	internal override void sk_canvas_draw_mesh (sk_canvas_t ccanvas, sk_mesh_t mesh, sk_blender_t blender, sk_paint_t paint) =>
		Native.sk_canvas_draw_mesh (ccanvas, mesh, blender, paint);

	internal override void sk_canvas_draw_named_destination_annotation (sk_canvas_t t, GfxPoint* point, sk_data_t value) =>
		Native.sk_canvas_draw_named_destination_annotation (t, point, value);

	internal override void sk_canvas_draw_oval (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_oval (ccanvas, crect, cpaint);

	internal override void sk_canvas_draw_paint (sk_canvas_t ccanvas, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_paint (ccanvas, cpaint);

	internal override void sk_canvas_draw_patch (sk_canvas_t ccanvas, GfxPoint* cubics, UInt32* colors, GfxPoint* texCoords, GfxBlendMode mode, sk_paint_t paint) =>
		Native.sk_canvas_draw_patch (ccanvas, cubics, colors, texCoords, mode, paint);

	internal override void sk_canvas_draw_path (sk_canvas_t ccanvas, sk_path_t cpath, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_path (ccanvas, cpath, cpaint);

	internal override void sk_canvas_draw_picture (sk_canvas_t ccanvas, sk_picture_t cpicture, GfxMatrix* cmatrix, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_picture (ccanvas, cpicture, cmatrix, cpaint);

	internal override void sk_canvas_draw_point (sk_canvas_t ccanvas, Single x, Single y, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_point (ccanvas, x, y, cpaint);

	internal override void sk_canvas_draw_points (sk_canvas_t ccanvas, GfxPointMode pointMode, IntPtr count, GfxPoint* points, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_points (ccanvas, pointMode, count, points, cpaint);

	internal override void sk_canvas_draw_rect (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_rect (ccanvas, crect, cpaint);

	internal override void sk_canvas_draw_region (sk_canvas_t ccanvas, sk_region_t cregion, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_region (ccanvas, cregion, cpaint);

	internal override void sk_canvas_draw_round_rect (sk_canvas_t ccanvas, GfxRect* crect, Single rx, Single ry, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_round_rect (ccanvas, crect, rx, ry, cpaint);

	internal override void sk_canvas_draw_rrect (sk_canvas_t ccanvas, sk_rrect_t crect, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_rrect (ccanvas, crect, cpaint);

	internal override void sk_canvas_draw_simple_text (sk_canvas_t ccanvas, void* text, IntPtr byte_length, GfxTextEncoding encoding, Single x, Single y, sk_font_t cfont, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_simple_text (ccanvas, text, byte_length, encoding, x, y, cfont, cpaint);

	internal override void sk_canvas_draw_text_blob (sk_canvas_t ccanvas, sk_textblob_t text, Single x, Single y, sk_paint_t cpaint) =>
		Native.sk_canvas_draw_text_blob (ccanvas, text, x, y, cpaint);

	internal override void sk_canvas_draw_url_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		Native.sk_canvas_draw_url_annotation (t, rect, value);

	internal override void sk_canvas_draw_vertices (sk_canvas_t ccanvas, sk_vertices_t vertices, GfxBlendMode mode, sk_paint_t paint) =>
		Native.sk_canvas_draw_vertices (ccanvas, vertices, mode, paint);

	internal override bool sk_canvas_get_device_clip_bounds (sk_canvas_t ccanvas, GfxRectI* cbounds) =>
		Native.sk_canvas_get_device_clip_bounds (ccanvas, cbounds);

	internal override bool sk_canvas_get_local_clip_bounds (sk_canvas_t ccanvas, GfxRect* cbounds) =>
		Native.sk_canvas_get_local_clip_bounds (ccanvas, cbounds);

	internal override void sk_canvas_get_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Native.sk_canvas_get_matrix (ccanvas, cmatrix);

	internal override Int32 sk_canvas_get_save_count (sk_canvas_t ccanvas) =>
		Native.sk_canvas_get_save_count (ccanvas);

	internal override bool sk_canvas_is_clip_empty (sk_canvas_t ccanvas) =>
		Native.sk_canvas_is_clip_empty (ccanvas);

	internal override bool sk_canvas_is_clip_rect (sk_canvas_t ccanvas) =>
		Native.sk_canvas_is_clip_rect (ccanvas);

	internal override sk_canvas_t sk_canvas_new_from_bitmap (sk_bitmap_t bitmap) =>
		Native.sk_canvas_new_from_bitmap (bitmap);

	internal override sk_canvas_t sk_canvas_new_from_raster (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, sk_surfaceprops_t props) =>
		Native.sk_canvas_new_from_raster (cinfo, pixels, rowBytes, props);

	internal override bool sk_canvas_quick_reject (sk_canvas_t ccanvas, GfxRect* crect) =>
		Native.sk_canvas_quick_reject (ccanvas, crect);

	internal override void sk_canvas_reset_matrix (sk_canvas_t ccanvas) =>
		Native.sk_canvas_reset_matrix (ccanvas);

	internal override void sk_canvas_restore (sk_canvas_t ccanvas) =>
		Native.sk_canvas_restore (ccanvas);

	internal override void sk_canvas_restore_to_count (sk_canvas_t ccanvas, Int32 saveCount) =>
		Native.sk_canvas_restore_to_count (ccanvas, saveCount);

	internal override void sk_canvas_rotate_degrees (sk_canvas_t ccanvas, Single degrees) =>
		Native.sk_canvas_rotate_degrees (ccanvas, degrees);

	internal override void sk_canvas_rotate_radians (sk_canvas_t ccanvas, Single radians) =>
		Native.sk_canvas_rotate_radians (ccanvas, radians);

	internal override Int32 sk_canvas_save (sk_canvas_t ccanvas) =>
		Native.sk_canvas_save (ccanvas);

	internal override Int32 sk_canvas_save_layer (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Native.sk_canvas_save_layer (ccanvas, crect, cpaint);

	internal override Int32 sk_canvas_save_layer_rec (sk_canvas_t ccanvas, GfxCanvasSaveLayerRecNative* crec) =>
		Native.sk_canvas_save_layer_rec (ccanvas, crec);

	internal override void sk_canvas_scale (sk_canvas_t ccanvas, Single sx, Single sy) =>
		Native.sk_canvas_scale (ccanvas, sx, sy);

	internal override void sk_canvas_set_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Native.sk_canvas_set_matrix (ccanvas, cmatrix);

	internal override void sk_canvas_skew (sk_canvas_t ccanvas, Single sx, Single sy) =>
		Native.sk_canvas_skew (ccanvas, sx, sy);

	internal override void sk_canvas_translate (sk_canvas_t ccanvas, Single dx, Single dy) =>
		Native.sk_canvas_translate (ccanvas, dx, dy);

	internal override sk_surface_t sk_get_surface (sk_canvas_t canvas) =>
		Native.sk_get_surface (canvas);

	internal override void sk_nodraw_canvas_destroy (sk_nodraw_canvas_t t) =>
		Native.sk_nodraw_canvas_destroy (t);

	internal override sk_nodraw_canvas_t sk_nodraw_canvas_new (Int32 width, Int32 height) =>
		Native.sk_nodraw_canvas_new (width, height);

	internal override void sk_nway_canvas_add_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		Native.sk_nway_canvas_add_canvas (t, canvas);

	internal override void sk_nway_canvas_destroy (sk_nway_canvas_t t) =>
		Native.sk_nway_canvas_destroy (t);

	internal override sk_nway_canvas_t sk_nway_canvas_new (Int32 width, Int32 height) =>
		Native.sk_nway_canvas_new (width, height);

	internal override void sk_nway_canvas_remove_all (sk_nway_canvas_t t) =>
		Native.sk_nway_canvas_remove_all (t);

	internal override void sk_nway_canvas_remove_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		Native.sk_nway_canvas_remove_canvas (t, canvas);

	internal override void sk_overdraw_canvas_destroy (sk_overdraw_canvas_t canvas) =>
		Native.sk_overdraw_canvas_destroy (canvas);

	internal override sk_overdraw_canvas_t sk_overdraw_canvas_new (sk_canvas_t canvas) =>
		Native.sk_overdraw_canvas_new (canvas);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clear_color4f (sk_canvas_t ccanvas, GfxColorF color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_path_with_operation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clip_path_with_operation (sk_canvas_t ccanvas, sk_path_t cpath, GfxClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_rect_with_operation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clip_rect_with_operation (sk_canvas_t ccanvas, GfxRect* crect, GfxClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_region")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clip_region (sk_canvas_t ccanvas, sk_region_t region, GfxClipOperation op);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_rrect_with_operation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_clip_rrect_with_operation (sk_canvas_t ccanvas, sk_rrect_t crect, GfxClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_concat")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_concat (sk_canvas_t ccanvas, GfxMatrix44* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_destroy (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_discard")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_discard (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_annotation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_annotation (sk_canvas_t t, GfxRect* rect, /* char */ void* key, sk_data_t value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_arc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_arc (sk_canvas_t ccanvas, GfxRect* oval, Single startAngle, Single sweepAngle, [MarshalAs (UnmanagedType.I1)] bool useCenter, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_atlas")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_atlas (sk_canvas_t ccanvas, sk_image_t atlas, GfxRotationScaleMatrix* xform, GfxRect* tex, UInt32* colors, Int32 count, GfxBlendMode mode, GfxSamplingOptions* sampling, GfxRect* cullRect, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_circle")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_circle (sk_canvas_t ccanvas, Single cx, Single cy, Single rad, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_color (sk_canvas_t ccanvas, UInt32 color, GfxBlendMode cmode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_color4f (sk_canvas_t ccanvas, GfxColorF color, GfxBlendMode cmode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_drawable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_drawable (sk_canvas_t ccanvas, sk_drawable_t cdrawable, GfxMatrix* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_drrect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_drrect (sk_canvas_t ccanvas, sk_rrect_t outer, sk_rrect_t inner, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_image (sk_canvas_t ccanvas, sk_image_t cimage, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_lattice")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_image_lattice (sk_canvas_t ccanvas, sk_image_t image, GfxLatticeInternal* lattice, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_nine")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_image_nine (sk_canvas_t ccanvas, sk_image_t image, GfxRectI* center, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_image_rect (sk_canvas_t ccanvas, sk_image_t cimage, GfxRect* csrcR, GfxRect* cdstR, GfxSamplingOptions* sampling, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_line")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_line (sk_canvas_t ccanvas, Single x0, Single y0, Single x1, Single y1, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_link_destination_annotation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_link_destination_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_mesh")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_mesh (sk_canvas_t ccanvas, sk_mesh_t mesh, sk_blender_t blender, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_named_destination_annotation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_named_destination_annotation (sk_canvas_t t, GfxPoint* point, sk_data_t value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_oval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_oval (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_paint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_paint (sk_canvas_t ccanvas, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_patch")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_patch (sk_canvas_t ccanvas, GfxPoint* cubics, UInt32* colors, GfxPoint* texCoords, GfxBlendMode mode, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_path (sk_canvas_t ccanvas, sk_path_t cpath, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_picture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_picture (sk_canvas_t ccanvas, sk_picture_t cpicture, GfxMatrix* cmatrix, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_point (sk_canvas_t ccanvas, Single x, Single y, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_points (sk_canvas_t ccanvas, GfxPointMode pointMode, /* size_t */ IntPtr count, GfxPoint* points, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_rect (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_region")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_region (sk_canvas_t ccanvas, sk_region_t cregion, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_round_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_round_rect (sk_canvas_t ccanvas, GfxRect* crect, Single rx, Single ry, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_rrect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_rrect (sk_canvas_t ccanvas, sk_rrect_t crect, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_simple_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_simple_text (sk_canvas_t ccanvas, void* text, /* size_t */ IntPtr byte_length, GfxTextEncoding encoding, Single x, Single y, sk_font_t cfont, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_text_blob")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_text_blob (sk_canvas_t ccanvas, sk_textblob_t text, Single x, Single y, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_url_annotation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_url_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_vertices")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_draw_vertices (sk_canvas_t ccanvas, sk_vertices_t vertices, GfxBlendMode mode, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_device_clip_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_canvas_get_device_clip_bounds (sk_canvas_t ccanvas, GfxRectI* cbounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_local_clip_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_canvas_get_local_clip_bounds (sk_canvas_t ccanvas, GfxRect* cbounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_get_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_save_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_canvas_get_save_count (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_is_clip_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_canvas_is_clip_empty (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_is_clip_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_canvas_is_clip_rect (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_new_from_bitmap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_canvas_new_from_bitmap (sk_bitmap_t bitmap);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_new_from_raster")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_canvas_new_from_raster (GfxImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes, sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_quick_reject")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_canvas_quick_reject (sk_canvas_t ccanvas, GfxRect* crect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_reset_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_reset_matrix (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_restore")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_restore (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_restore_to_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_restore_to_count (sk_canvas_t ccanvas, Int32 saveCount);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_rotate_degrees")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_rotate_degrees (sk_canvas_t ccanvas, Single degrees);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_rotate_radians")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_rotate_radians (sk_canvas_t ccanvas, Single radians);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_canvas_save (sk_canvas_t ccanvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save_layer")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_canvas_save_layer (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save_layer_rec")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_canvas_save_layer_rec (sk_canvas_t ccanvas, GfxCanvasSaveLayerRecNative* crec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_scale")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_scale (sk_canvas_t ccanvas, Single sx, Single sy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_set_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_set_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_skew")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_skew (sk_canvas_t ccanvas, Single sx, Single sy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_translate")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_canvas_translate (sk_canvas_t ccanvas, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_get_surface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_get_surface (sk_canvas_t canvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nodraw_canvas_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nodraw_canvas_destroy (sk_nodraw_canvas_t t);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nodraw_canvas_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_nodraw_canvas_t sk_nodraw_canvas_new (Int32 width, Int32 height);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_add_canvas")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nway_canvas_add_canvas (sk_nway_canvas_t t, sk_canvas_t canvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nway_canvas_destroy (sk_nway_canvas_t t);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_nway_canvas_t sk_nway_canvas_new (Int32 width, Int32 height);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_remove_all")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nway_canvas_remove_all (sk_nway_canvas_t t);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_remove_canvas")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nway_canvas_remove_canvas (sk_nway_canvas_t t, sk_canvas_t canvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_overdraw_canvas_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_overdraw_canvas_destroy (sk_overdraw_canvas_t canvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_overdraw_canvas_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_overdraw_canvas_t sk_overdraw_canvas_new (sk_canvas_t canvas);
	}
}
