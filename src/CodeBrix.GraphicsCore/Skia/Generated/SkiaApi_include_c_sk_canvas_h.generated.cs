using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_canvas.h

	// void sk_canvas_clear(sk_canvas_t* ccanvas, sk_color_t color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color);

	// void sk_canvas_clear_color4f(sk_canvas_t* ccanvas, sk_color4f_t color)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clear_color4f (sk_canvas_t ccanvas, SKColorF color);

	// void sk_canvas_clip_path_with_operation(sk_canvas_t* ccanvas, const sk_path_t* cpath, sk_clipop_t op, bool doAA)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_path_with_operation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clip_path_with_operation (sk_canvas_t ccanvas, sk_path_t cpath, SKClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

	// void sk_canvas_clip_rect_with_operation(sk_canvas_t* ccanvas, const sk_rect_t* crect, sk_clipop_t op, bool doAA)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_rect_with_operation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clip_rect_with_operation (sk_canvas_t ccanvas, SKRect* crect, SKClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

	// void sk_canvas_clip_region(sk_canvas_t* ccanvas, const sk_region_t* region, sk_clipop_t op)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_region")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clip_region (sk_canvas_t ccanvas, sk_region_t region, SKClipOperation op);

	// void sk_canvas_clip_rrect_with_operation(sk_canvas_t* ccanvas, const sk_rrect_t* crect, sk_clipop_t op, bool doAA)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clip_rrect_with_operation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_clip_rrect_with_operation (sk_canvas_t ccanvas, sk_rrect_t crect, SKClipOperation op, [MarshalAs (UnmanagedType.I1)] bool doAA);

	// void sk_canvas_concat(sk_canvas_t* ccanvas, const sk_matrix44_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_concat")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_concat (sk_canvas_t ccanvas, SKMatrix44* cmatrix);

	// void sk_canvas_destroy(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_destroy (sk_canvas_t ccanvas);

	// void sk_canvas_discard(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_discard")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_discard (sk_canvas_t ccanvas);

	// void sk_canvas_draw_annotation(sk_canvas_t* t, const sk_rect_t* rect, const char* key, sk_data_t* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_annotation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_annotation (sk_canvas_t t, SKRect* rect, /* char */ void* key, sk_data_t value);

	// void sk_canvas_draw_arc(sk_canvas_t* ccanvas, const sk_rect_t* oval, float startAngle, float sweepAngle, bool useCenter, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_arc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_arc (sk_canvas_t ccanvas, SKRect* oval, Single startAngle, Single sweepAngle, [MarshalAs (UnmanagedType.I1)] bool useCenter, sk_paint_t paint);

	// void sk_canvas_draw_atlas(sk_canvas_t* ccanvas, const sk_image_t* atlas, const sk_rsxform_t* xform, const sk_rect_t* tex, const sk_color_t* colors, int count, sk_blendmode_t mode, const sk_sampling_options_t* sampling, const sk_rect_t* cullRect, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_atlas")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_atlas (sk_canvas_t ccanvas, sk_image_t atlas, SKRotationScaleMatrix* xform, SKRect* tex, UInt32* colors, Int32 count, SKBlendMode mode, SKSamplingOptions* sampling, SKRect* cullRect, sk_paint_t paint);

	// void sk_canvas_draw_circle(sk_canvas_t* ccanvas, float cx, float cy, float rad, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_circle")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_circle (sk_canvas_t ccanvas, Single cx, Single cy, Single rad, sk_paint_t cpaint);

	// void sk_canvas_draw_color(sk_canvas_t* ccanvas, sk_color_t color, sk_blendmode_t cmode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_color (sk_canvas_t ccanvas, UInt32 color, SKBlendMode cmode);

	// void sk_canvas_draw_color4f(sk_canvas_t* ccanvas, sk_color4f_t color, sk_blendmode_t cmode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_color4f")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_color4f (sk_canvas_t ccanvas, SKColorF color, SKBlendMode cmode);

	// void sk_canvas_draw_drawable(sk_canvas_t* ccanvas, sk_drawable_t* cdrawable, const sk_matrix_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_drawable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_drawable (sk_canvas_t ccanvas, sk_drawable_t cdrawable, SKMatrix* cmatrix);

	// void sk_canvas_draw_drrect(sk_canvas_t* ccanvas, const sk_rrect_t* outer, const sk_rrect_t* inner, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_drrect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_drrect (sk_canvas_t ccanvas, sk_rrect_t outer, sk_rrect_t inner, sk_paint_t paint);

	// void sk_canvas_draw_image(sk_canvas_t* ccanvas, const sk_image_t* cimage, float x, float y, const sk_sampling_options_t* sampling, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_image (sk_canvas_t ccanvas, sk_image_t cimage, Single x, Single y, SKSamplingOptions* sampling, sk_paint_t cpaint);

	// void sk_canvas_draw_image_lattice(sk_canvas_t* ccanvas, const sk_image_t* image, const sk_lattice_t* lattice, const sk_rect_t* dst, sk_filter_mode_t mode, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_lattice")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_image_lattice (sk_canvas_t ccanvas, sk_image_t image, SKLatticeInternal* lattice, SKRect* dst, SKFilterMode mode, sk_paint_t paint);

	// void sk_canvas_draw_image_nine(sk_canvas_t* ccanvas, const sk_image_t* image, const sk_irect_t* center, const sk_rect_t* dst, sk_filter_mode_t mode, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_nine")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_image_nine (sk_canvas_t ccanvas, sk_image_t image, SKRectI* center, SKRect* dst, SKFilterMode mode, sk_paint_t paint);

	// void sk_canvas_draw_image_rect(sk_canvas_t* ccanvas, const sk_image_t* cimage, const sk_rect_t* csrcR, const sk_rect_t* cdstR, const sk_sampling_options_t* sampling, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_image_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_image_rect (sk_canvas_t ccanvas, sk_image_t cimage, SKRect* csrcR, SKRect* cdstR, SKSamplingOptions* sampling, sk_paint_t cpaint);

	// void sk_canvas_draw_line(sk_canvas_t* ccanvas, float x0, float y0, float x1, float y1, sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_line")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_line (sk_canvas_t ccanvas, Single x0, Single y0, Single x1, Single y1, sk_paint_t cpaint);

	// void sk_canvas_draw_link_destination_annotation(sk_canvas_t* t, const sk_rect_t* rect, sk_data_t* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_link_destination_annotation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_link_destination_annotation (sk_canvas_t t, SKRect* rect, sk_data_t value);

	// void sk_canvas_draw_mesh(sk_canvas_t* ccanvas, const sk_mesh_t* mesh, sk_blender_t* blender, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_mesh")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_mesh (sk_canvas_t ccanvas, sk_mesh_t mesh, sk_blender_t blender, sk_paint_t paint);

	// void sk_canvas_draw_named_destination_annotation(sk_canvas_t* t, const sk_point_t* point, sk_data_t* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_named_destination_annotation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_named_destination_annotation (sk_canvas_t t, SKPoint* point, sk_data_t value);

	// void sk_canvas_draw_oval(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_oval")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_oval (sk_canvas_t ccanvas, SKRect* crect, sk_paint_t cpaint);

	// void sk_canvas_draw_paint(sk_canvas_t* ccanvas, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_paint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_paint (sk_canvas_t ccanvas, sk_paint_t cpaint);

	// void sk_canvas_draw_patch(sk_canvas_t* ccanvas, const sk_point_t* cubics, const sk_color_t* colors, const sk_point_t* texCoords, sk_blendmode_t mode, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_patch")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_patch (sk_canvas_t ccanvas, SKPoint* cubics, UInt32* colors, SKPoint* texCoords, SKBlendMode mode, sk_paint_t paint);

	// void sk_canvas_draw_path(sk_canvas_t* ccanvas, const sk_path_t* cpath, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_path")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_path (sk_canvas_t ccanvas, sk_path_t cpath, sk_paint_t cpaint);

	// void sk_canvas_draw_picture(sk_canvas_t* ccanvas, const sk_picture_t* cpicture, const sk_matrix_t* cmatrix, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_picture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_picture (sk_canvas_t ccanvas, sk_picture_t cpicture, SKMatrix* cmatrix, sk_paint_t cpaint);

	// void sk_canvas_draw_point(sk_canvas_t* ccanvas, float x, float y, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_point")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_point (sk_canvas_t ccanvas, Single x, Single y, sk_paint_t cpaint);

	// void sk_canvas_draw_points(sk_canvas_t* ccanvas, sk_point_mode_t pointMode, size_t count, const sk_point_t[-1] points, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_points")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_points (sk_canvas_t ccanvas, SKPointMode pointMode, /* size_t */ IntPtr count, SKPoint* points, sk_paint_t cpaint);

	// void sk_canvas_draw_rect(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_rect (sk_canvas_t ccanvas, SKRect* crect, sk_paint_t cpaint);

	// void sk_canvas_draw_region(sk_canvas_t* ccanvas, const sk_region_t* cregion, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_region")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_region (sk_canvas_t ccanvas, sk_region_t cregion, sk_paint_t cpaint);

	// void sk_canvas_draw_round_rect(sk_canvas_t* ccanvas, const sk_rect_t* crect, float rx, float ry, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_round_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_round_rect (sk_canvas_t ccanvas, SKRect* crect, Single rx, Single ry, sk_paint_t cpaint);

	// void sk_canvas_draw_rrect(sk_canvas_t* ccanvas, const sk_rrect_t* crect, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_rrect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_rrect (sk_canvas_t ccanvas, sk_rrect_t crect, sk_paint_t cpaint);

	// void sk_canvas_draw_simple_text(sk_canvas_t* ccanvas, const void* text, size_t byte_length, sk_text_encoding_t encoding, float x, float y, const sk_font_t* cfont, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_simple_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_simple_text (sk_canvas_t ccanvas, void* text, /* size_t */ IntPtr byte_length, SKTextEncoding encoding, Single x, Single y, sk_font_t cfont, sk_paint_t cpaint);

	// void sk_canvas_draw_text_blob(sk_canvas_t* ccanvas, sk_textblob_t* text, float x, float y, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_text_blob")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_text_blob (sk_canvas_t ccanvas, sk_textblob_t text, Single x, Single y, sk_paint_t cpaint);

	// void sk_canvas_draw_url_annotation(sk_canvas_t* t, const sk_rect_t* rect, sk_data_t* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_url_annotation")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_url_annotation (sk_canvas_t t, SKRect* rect, sk_data_t value);

	// void sk_canvas_draw_vertices(sk_canvas_t* ccanvas, const sk_vertices_t* vertices, sk_blendmode_t mode, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_draw_vertices")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_draw_vertices (sk_canvas_t ccanvas, sk_vertices_t vertices, SKBlendMode mode, sk_paint_t paint);

	// bool sk_canvas_get_device_clip_bounds(sk_canvas_t* ccanvas, sk_irect_t* cbounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_device_clip_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_canvas_get_device_clip_bounds (sk_canvas_t ccanvas, SKRectI* cbounds);

	// bool sk_canvas_get_local_clip_bounds(sk_canvas_t* ccanvas, sk_rect_t* cbounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_local_clip_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_canvas_get_local_clip_bounds (sk_canvas_t ccanvas, SKRect* cbounds);

	// void sk_canvas_get_matrix(sk_canvas_t* ccanvas, sk_matrix44_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_get_matrix (sk_canvas_t ccanvas, SKMatrix44* cmatrix);

	// int sk_canvas_get_save_count(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_save_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_canvas_get_save_count (sk_canvas_t ccanvas);

	// bool sk_canvas_is_clip_empty(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_is_clip_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_canvas_is_clip_empty (sk_canvas_t ccanvas);

	// bool sk_canvas_is_clip_rect(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_is_clip_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_canvas_is_clip_rect (sk_canvas_t ccanvas);

	// sk_canvas_t* sk_canvas_new_from_bitmap(const sk_bitmap_t* bitmap)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_new_from_bitmap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_canvas_new_from_bitmap (sk_bitmap_t bitmap);

	// sk_canvas_t* sk_canvas_new_from_raster(const sk_imageinfo_t* cinfo, void* pixels, size_t rowBytes, const sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_new_from_raster")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_canvas_new_from_raster (SKImageInfoNative* cinfo, void* pixels, /* size_t */ IntPtr rowBytes, sk_surfaceprops_t props);

	// bool sk_canvas_quick_reject(sk_canvas_t* ccanvas, const sk_rect_t* crect)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_quick_reject")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_canvas_quick_reject (sk_canvas_t ccanvas, SKRect* crect);

	// void sk_canvas_reset_matrix(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_reset_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_reset_matrix (sk_canvas_t ccanvas);

	// void sk_canvas_restore(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_restore")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_restore (sk_canvas_t ccanvas);

	// void sk_canvas_restore_to_count(sk_canvas_t* ccanvas, int saveCount)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_restore_to_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_restore_to_count (sk_canvas_t ccanvas, Int32 saveCount);

	// void sk_canvas_rotate_degrees(sk_canvas_t* ccanvas, float degrees)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_rotate_degrees")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_rotate_degrees (sk_canvas_t ccanvas, Single degrees);

	// void sk_canvas_rotate_radians(sk_canvas_t* ccanvas, float radians)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_rotate_radians")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_rotate_radians (sk_canvas_t ccanvas, Single radians);

	// int sk_canvas_save(sk_canvas_t* ccanvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_canvas_save (sk_canvas_t ccanvas);

	// int sk_canvas_save_layer(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save_layer")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_canvas_save_layer (sk_canvas_t ccanvas, SKRect* crect, sk_paint_t cpaint);

	// int sk_canvas_save_layer_rec(sk_canvas_t* ccanvas, const sk_canvas_savelayerrec_t* crec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_save_layer_rec")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_canvas_save_layer_rec (sk_canvas_t ccanvas, SKCanvasSaveLayerRecNative* crec);

	// void sk_canvas_scale(sk_canvas_t* ccanvas, float sx, float sy)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_scale")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_scale (sk_canvas_t ccanvas, Single sx, Single sy);

	// void sk_canvas_set_matrix(sk_canvas_t* ccanvas, const sk_matrix44_t* cmatrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_set_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_set_matrix (sk_canvas_t ccanvas, SKMatrix44* cmatrix);

	// void sk_canvas_skew(sk_canvas_t* ccanvas, float sx, float sy)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_skew")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_skew (sk_canvas_t ccanvas, Single sx, Single sy);

	// void sk_canvas_translate(sk_canvas_t* ccanvas, float dx, float dy)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_translate")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_canvas_translate (sk_canvas_t ccanvas, Single dx, Single dy);

	// sk_surface_t* sk_get_surface(sk_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_get_surface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_get_surface (sk_canvas_t canvas);

	// void sk_nodraw_canvas_destroy(sk_nodraw_canvas_t* t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nodraw_canvas_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nodraw_canvas_destroy (sk_nodraw_canvas_t t);

	// sk_nodraw_canvas_t* sk_nodraw_canvas_new(int width, int height)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nodraw_canvas_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_nodraw_canvas_t sk_nodraw_canvas_new (Int32 width, Int32 height);

	// void sk_nway_canvas_add_canvas(sk_nway_canvas_t* t, sk_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_add_canvas")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nway_canvas_add_canvas (sk_nway_canvas_t t, sk_canvas_t canvas);

	// void sk_nway_canvas_destroy(sk_nway_canvas_t* t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nway_canvas_destroy (sk_nway_canvas_t t);

	// sk_nway_canvas_t* sk_nway_canvas_new(int width, int height)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_nway_canvas_t sk_nway_canvas_new (Int32 width, Int32 height);

	// void sk_nway_canvas_remove_all(sk_nway_canvas_t* t)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_remove_all")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nway_canvas_remove_all (sk_nway_canvas_t t);

	// void sk_nway_canvas_remove_canvas(sk_nway_canvas_t* t, sk_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nway_canvas_remove_canvas")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nway_canvas_remove_canvas (sk_nway_canvas_t t, sk_canvas_t canvas);

	// void sk_overdraw_canvas_destroy(sk_overdraw_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_overdraw_canvas_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_overdraw_canvas_destroy (sk_overdraw_canvas_t canvas);

	// sk_overdraw_canvas_t* sk_overdraw_canvas_new(sk_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_overdraw_canvas_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_overdraw_canvas_t sk_overdraw_canvas_new (sk_canvas_t canvas);

	#endregion

}
