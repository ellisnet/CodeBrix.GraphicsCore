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
	internal static void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color) =>
		Backend.sk_canvas_clear (NativeHandle.Live (ccanvas, "GfxCanvas"), color);

	// void sk_canvas_clear_color4f(sk_canvas_t* ccanvas, sk_color4f_t color)
	internal static void sk_canvas_clear_color4f (sk_canvas_t ccanvas, GfxColorF color) =>
		Backend.sk_canvas_clear_color4f (NativeHandle.Live (ccanvas, "GfxCanvas"), color);

	// void sk_canvas_clip_path_with_operation(sk_canvas_t* ccanvas, const sk_path_t* cpath, sk_clipop_t op, bool doAA)
	internal static void sk_canvas_clip_path_with_operation (sk_canvas_t ccanvas, sk_path_t cpath, GfxClipOperation op, bool doAA) =>
		Backend.sk_canvas_clip_path_with_operation (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (cpath, "GfxPath"), op, doAA);

	// void sk_canvas_clip_rect_with_operation(sk_canvas_t* ccanvas, const sk_rect_t* crect, sk_clipop_t op, bool doAA)
	internal static void sk_canvas_clip_rect_with_operation (sk_canvas_t ccanvas, GfxRect* crect, GfxClipOperation op, bool doAA) =>
		Backend.sk_canvas_clip_rect_with_operation (NativeHandle.Live (ccanvas, "GfxCanvas"), crect, op, doAA);

	// void sk_canvas_clip_region(sk_canvas_t* ccanvas, const sk_region_t* region, sk_clipop_t op)
	internal static void sk_canvas_clip_region (sk_canvas_t ccanvas, sk_region_t region, GfxClipOperation op) =>
		Backend.sk_canvas_clip_region (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (region, "GfxRegion"), op);

	// void sk_canvas_clip_rrect_with_operation(sk_canvas_t* ccanvas, const sk_rrect_t* crect, sk_clipop_t op, bool doAA)
	internal static void sk_canvas_clip_rrect_with_operation (sk_canvas_t ccanvas, sk_rrect_t crect, GfxClipOperation op, bool doAA) =>
		Backend.sk_canvas_clip_rrect_with_operation (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (crect, "GfxRoundRect"), op, doAA);

	// void sk_canvas_concat(sk_canvas_t* ccanvas, const sk_matrix44_t* cmatrix)
	internal static void sk_canvas_concat (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Backend.sk_canvas_concat (NativeHandle.Live (ccanvas, "GfxCanvas"), cmatrix);

	// void sk_canvas_destroy(sk_canvas_t* ccanvas)
	internal static void sk_canvas_destroy (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_destroy (ccanvas);

	// void sk_canvas_discard(sk_canvas_t* ccanvas)
	internal static void sk_canvas_discard (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_discard (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// void sk_canvas_draw_annotation(sk_canvas_t* t, const sk_rect_t* rect, const char* key, sk_data_t* value)
	internal static void sk_canvas_draw_annotation (sk_canvas_t t, GfxRect* rect, void* key, sk_data_t value) =>
		Backend.sk_canvas_draw_annotation (NativeHandle.Live (t, "GfxCanvas"), rect, key, value);

	// void sk_canvas_draw_arc(sk_canvas_t* ccanvas, const sk_rect_t* oval, float startAngle, float sweepAngle, bool useCenter, const sk_paint_t* paint)
	internal static void sk_canvas_draw_arc (sk_canvas_t ccanvas, GfxRect* oval, Single startAngle, Single sweepAngle, bool useCenter, sk_paint_t paint) =>
		Backend.sk_canvas_draw_arc (NativeHandle.Live (ccanvas, "GfxCanvas"), oval, startAngle, sweepAngle, useCenter, NativeHandle.Live (paint, "GfxPaint"));

	// void sk_canvas_draw_atlas(sk_canvas_t* ccanvas, const sk_image_t* atlas, const sk_rsxform_t* xform, const sk_rect_t* tex, const sk_color_t* colors, int count, sk_blendmode_t mode, const sk_sampling_options_t* sampling, const sk_rect_t* cullRect, const sk_paint_t* paint)
	internal static void sk_canvas_draw_atlas (sk_canvas_t ccanvas, sk_image_t atlas, GfxRotationScaleMatrix* xform, GfxRect* tex, UInt32* colors, Int32 count, GfxBlendMode mode, GfxSamplingOptions* sampling, GfxRect* cullRect, sk_paint_t paint) =>
		Backend.sk_canvas_draw_atlas (NativeHandle.Live (ccanvas, "GfxCanvas"), atlas, xform, tex, colors, count, mode, sampling, cullRect, paint);

	// void sk_canvas_draw_circle(sk_canvas_t* ccanvas, float cx, float cy, float rad, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_circle (sk_canvas_t ccanvas, Single cx, Single cy, Single rad, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_circle (NativeHandle.Live (ccanvas, "GfxCanvas"), cx, cy, rad, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_color(sk_canvas_t* ccanvas, sk_color_t color, sk_blendmode_t cmode)
	internal static void sk_canvas_draw_color (sk_canvas_t ccanvas, UInt32 color, GfxBlendMode cmode) =>
		Backend.sk_canvas_draw_color (NativeHandle.Live (ccanvas, "GfxCanvas"), color, cmode);

	// void sk_canvas_draw_color4f(sk_canvas_t* ccanvas, sk_color4f_t color, sk_blendmode_t cmode)
	internal static void sk_canvas_draw_color4f (sk_canvas_t ccanvas, GfxColorF color, GfxBlendMode cmode) =>
		Backend.sk_canvas_draw_color4f (NativeHandle.Live (ccanvas, "GfxCanvas"), color, cmode);

	// void sk_canvas_draw_drawable(sk_canvas_t* ccanvas, sk_drawable_t* cdrawable, const sk_matrix_t* cmatrix)
	internal static void sk_canvas_draw_drawable (sk_canvas_t ccanvas, sk_drawable_t cdrawable, GfxMatrix* cmatrix) =>
		Backend.sk_canvas_draw_drawable (NativeHandle.Live (ccanvas, "GfxCanvas"), cdrawable, cmatrix);

	// void sk_canvas_draw_drrect(sk_canvas_t* ccanvas, const sk_rrect_t* outer, const sk_rrect_t* inner, const sk_paint_t* paint)
	internal static void sk_canvas_draw_drrect (sk_canvas_t ccanvas, sk_rrect_t outer, sk_rrect_t inner, sk_paint_t paint) =>
		Backend.sk_canvas_draw_drrect (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (outer, "GfxRoundRect"), NativeHandle.Live (inner, "GfxRoundRect"), NativeHandle.Live (paint, "GfxPaint"));

	// void sk_canvas_draw_image(sk_canvas_t* ccanvas, const sk_image_t* cimage, float x, float y, const sk_sampling_options_t* sampling, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_image (sk_canvas_t ccanvas, sk_image_t cimage, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_image (NativeHandle.Live (ccanvas, "GfxCanvas"), cimage, x, y, sampling, cpaint);

	// void sk_canvas_draw_image_lattice(sk_canvas_t* ccanvas, const sk_image_t* image, const sk_lattice_t* lattice, const sk_rect_t* dst, sk_filter_mode_t mode, const sk_paint_t* paint)
	internal static void sk_canvas_draw_image_lattice (sk_canvas_t ccanvas, sk_image_t image, GfxLatticeInternal* lattice, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		Backend.sk_canvas_draw_image_lattice (NativeHandle.Live (ccanvas, "GfxCanvas"), image, lattice, dst, mode, paint);

	// void sk_canvas_draw_image_nine(sk_canvas_t* ccanvas, const sk_image_t* image, const sk_irect_t* center, const sk_rect_t* dst, sk_filter_mode_t mode, const sk_paint_t* paint)
	internal static void sk_canvas_draw_image_nine (sk_canvas_t ccanvas, sk_image_t image, GfxRectI* center, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		Backend.sk_canvas_draw_image_nine (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (image, "GfxImage"), center, dst, mode, paint);

	// void sk_canvas_draw_image_rect(sk_canvas_t* ccanvas, const sk_image_t* cimage, const sk_rect_t* csrcR, const sk_rect_t* cdstR, const sk_sampling_options_t* sampling, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_image_rect (sk_canvas_t ccanvas, sk_image_t cimage, GfxRect* csrcR, GfxRect* cdstR, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_image_rect (NativeHandle.Live (ccanvas, "GfxCanvas"), cimage, csrcR, cdstR, sampling, cpaint);

	// void sk_canvas_draw_line(sk_canvas_t* ccanvas, float x0, float y0, float x1, float y1, sk_paint_t* cpaint)
	internal static void sk_canvas_draw_line (sk_canvas_t ccanvas, Single x0, Single y0, Single x1, Single y1, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_line (NativeHandle.Live (ccanvas, "GfxCanvas"), x0, y0, x1, y1, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_link_destination_annotation(sk_canvas_t* t, const sk_rect_t* rect, sk_data_t* value)
	internal static void sk_canvas_draw_link_destination_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		Backend.sk_canvas_draw_link_destination_annotation (NativeHandle.Live (t, "GfxCanvas"), rect, value);

	// void sk_canvas_draw_mesh(sk_canvas_t* ccanvas, const sk_mesh_t* mesh, sk_blender_t* blender, const sk_paint_t* paint)
	internal static void sk_canvas_draw_mesh (sk_canvas_t ccanvas, sk_mesh_t mesh, sk_blender_t blender, sk_paint_t paint) =>
		Backend.sk_canvas_draw_mesh (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (mesh, "GfxMesh"), blender, NativeHandle.Live (paint, "GfxPaint"));

	// void sk_canvas_draw_named_destination_annotation(sk_canvas_t* t, const sk_point_t* point, sk_data_t* value)
	internal static void sk_canvas_draw_named_destination_annotation (sk_canvas_t t, GfxPoint* point, sk_data_t value) =>
		Backend.sk_canvas_draw_named_destination_annotation (NativeHandle.Live (t, "GfxCanvas"), point, value);

	// void sk_canvas_draw_oval(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_oval (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_oval (NativeHandle.Live (ccanvas, "GfxCanvas"), crect, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_paint(sk_canvas_t* ccanvas, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_paint (sk_canvas_t ccanvas, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_paint (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_patch(sk_canvas_t* ccanvas, const sk_point_t* cubics, const sk_color_t* colors, const sk_point_t* texCoords, sk_blendmode_t mode, const sk_paint_t* paint)
	internal static void sk_canvas_draw_patch (sk_canvas_t ccanvas, GfxPoint* cubics, UInt32* colors, GfxPoint* texCoords, GfxBlendMode mode, sk_paint_t paint) =>
		Backend.sk_canvas_draw_patch (NativeHandle.Live (ccanvas, "GfxCanvas"), cubics, colors, texCoords, mode, NativeHandle.Live (paint, "GfxPaint"));

	// void sk_canvas_draw_path(sk_canvas_t* ccanvas, const sk_path_t* cpath, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_path (sk_canvas_t ccanvas, sk_path_t cpath, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_path (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (cpath, "GfxPath"), NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_picture(sk_canvas_t* ccanvas, const sk_picture_t* cpicture, const sk_matrix_t* cmatrix, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_picture (sk_canvas_t ccanvas, sk_picture_t cpicture, GfxMatrix* cmatrix, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_picture (NativeHandle.Live (ccanvas, "GfxCanvas"), cpicture, cmatrix, cpaint);

	// void sk_canvas_draw_point(sk_canvas_t* ccanvas, float x, float y, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_point (sk_canvas_t ccanvas, Single x, Single y, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_point (NativeHandle.Live (ccanvas, "GfxCanvas"), x, y, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_points(sk_canvas_t* ccanvas, sk_point_mode_t pointMode, size_t count, const sk_point_t[-1] points, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_points (sk_canvas_t ccanvas, GfxPointMode pointMode, IntPtr count, GfxPoint* points, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_points (NativeHandle.Live (ccanvas, "GfxCanvas"), pointMode, count, points, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_rect(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_rect (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_rect (NativeHandle.Live (ccanvas, "GfxCanvas"), crect, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_region(sk_canvas_t* ccanvas, const sk_region_t* cregion, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_region (sk_canvas_t ccanvas, sk_region_t cregion, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_region (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (cregion, "GfxRegion"), NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_round_rect(sk_canvas_t* ccanvas, const sk_rect_t* crect, float rx, float ry, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_round_rect (sk_canvas_t ccanvas, GfxRect* crect, Single rx, Single ry, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_round_rect (NativeHandle.Live (ccanvas, "GfxCanvas"), crect, rx, ry, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_rrect(sk_canvas_t* ccanvas, const sk_rrect_t* crect, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_rrect (sk_canvas_t ccanvas, sk_rrect_t crect, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_rrect (NativeHandle.Live (ccanvas, "GfxCanvas"), NativeHandle.Live (crect, "GfxRoundRect"), NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_simple_text(sk_canvas_t* ccanvas, const void* text, size_t byte_length, sk_text_encoding_t encoding, float x, float y, const sk_font_t* cfont, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_simple_text (sk_canvas_t ccanvas, void* text, IntPtr byte_length, GfxTextEncoding encoding, Single x, Single y, sk_font_t cfont, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_simple_text (NativeHandle.Live (ccanvas, "GfxCanvas"), text, byte_length, encoding, x, y, NativeHandle.Live (cfont, "GfxFont"), NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_text_blob(sk_canvas_t* ccanvas, sk_textblob_t* text, float x, float y, const sk_paint_t* cpaint)
	internal static void sk_canvas_draw_text_blob (sk_canvas_t ccanvas, sk_textblob_t text, Single x, Single y, sk_paint_t cpaint) =>
		Backend.sk_canvas_draw_text_blob (NativeHandle.Live (ccanvas, "GfxCanvas"), text, x, y, NativeHandle.Live (cpaint, "GfxPaint"));

	// void sk_canvas_draw_url_annotation(sk_canvas_t* t, const sk_rect_t* rect, sk_data_t* value)
	internal static void sk_canvas_draw_url_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		Backend.sk_canvas_draw_url_annotation (NativeHandle.Live (t, "GfxCanvas"), rect, value);

	// void sk_canvas_draw_vertices(sk_canvas_t* ccanvas, const sk_vertices_t* vertices, sk_blendmode_t mode, const sk_paint_t* paint)
	internal static void sk_canvas_draw_vertices (sk_canvas_t ccanvas, sk_vertices_t vertices, GfxBlendMode mode, sk_paint_t paint) =>
		Backend.sk_canvas_draw_vertices (NativeHandle.Live (ccanvas, "GfxCanvas"), vertices, mode, NativeHandle.Live (paint, "GfxPaint"));

	// bool sk_canvas_get_device_clip_bounds(sk_canvas_t* ccanvas, sk_irect_t* cbounds)
	internal static bool sk_canvas_get_device_clip_bounds (sk_canvas_t ccanvas, GfxRectI* cbounds) =>
		Backend.sk_canvas_get_device_clip_bounds (NativeHandle.Live (ccanvas, "GfxCanvas"), cbounds);

	// bool sk_canvas_get_local_clip_bounds(sk_canvas_t* ccanvas, sk_rect_t* cbounds)
	internal static bool sk_canvas_get_local_clip_bounds (sk_canvas_t ccanvas, GfxRect* cbounds) =>
		Backend.sk_canvas_get_local_clip_bounds (NativeHandle.Live (ccanvas, "GfxCanvas"), cbounds);

	// void sk_canvas_get_matrix(sk_canvas_t* ccanvas, sk_matrix44_t* cmatrix)
	internal static void sk_canvas_get_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Backend.sk_canvas_get_matrix (NativeHandle.Live (ccanvas, "GfxCanvas"), cmatrix);

	// int sk_canvas_get_save_count(sk_canvas_t* ccanvas)
	internal static Int32 sk_canvas_get_save_count (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_get_save_count (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// bool sk_canvas_is_clip_empty(sk_canvas_t* ccanvas)
	internal static bool sk_canvas_is_clip_empty (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_is_clip_empty (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// bool sk_canvas_is_clip_rect(sk_canvas_t* ccanvas)
	internal static bool sk_canvas_is_clip_rect (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_is_clip_rect (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// sk_canvas_t* sk_canvas_new_from_bitmap(const sk_bitmap_t* bitmap)
	internal static sk_canvas_t sk_canvas_new_from_bitmap (sk_bitmap_t bitmap) =>
		Backend.sk_canvas_new_from_bitmap (NativeHandle.Live (bitmap, "GfxBitmap"));

	// sk_canvas_t* sk_canvas_new_from_raster(const sk_imageinfo_t* cinfo, void* pixels, size_t rowBytes, const sk_surfaceprops_t* props)
	internal static sk_canvas_t sk_canvas_new_from_raster (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, sk_surfaceprops_t props) =>
		Backend.sk_canvas_new_from_raster (cinfo, pixels, rowBytes, NativeHandle.Live (props, "GfxSurfaceProperties"));

	// bool sk_canvas_quick_reject(sk_canvas_t* ccanvas, const sk_rect_t* crect)
	internal static bool sk_canvas_quick_reject (sk_canvas_t ccanvas, GfxRect* crect) =>
		Backend.sk_canvas_quick_reject (NativeHandle.Live (ccanvas, "GfxCanvas"), crect);

	// void sk_canvas_reset_matrix(sk_canvas_t* ccanvas)
	internal static void sk_canvas_reset_matrix (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_reset_matrix (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// void sk_canvas_restore(sk_canvas_t* ccanvas)
	internal static void sk_canvas_restore (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_restore (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// void sk_canvas_restore_to_count(sk_canvas_t* ccanvas, int saveCount)
	internal static void sk_canvas_restore_to_count (sk_canvas_t ccanvas, Int32 saveCount) =>
		Backend.sk_canvas_restore_to_count (NativeHandle.Live (ccanvas, "GfxCanvas"), saveCount);

	// void sk_canvas_rotate_degrees(sk_canvas_t* ccanvas, float degrees)
	internal static void sk_canvas_rotate_degrees (sk_canvas_t ccanvas, Single degrees) =>
		Backend.sk_canvas_rotate_degrees (NativeHandle.Live (ccanvas, "GfxCanvas"), degrees);

	// void sk_canvas_rotate_radians(sk_canvas_t* ccanvas, float radians)
	internal static void sk_canvas_rotate_radians (sk_canvas_t ccanvas, Single radians) =>
		Backend.sk_canvas_rotate_radians (NativeHandle.Live (ccanvas, "GfxCanvas"), radians);

	// int sk_canvas_save(sk_canvas_t* ccanvas)
	internal static Int32 sk_canvas_save (sk_canvas_t ccanvas) =>
		Backend.sk_canvas_save (NativeHandle.Live (ccanvas, "GfxCanvas"));

	// int sk_canvas_save_layer(sk_canvas_t* ccanvas, const sk_rect_t* crect, const sk_paint_t* cpaint)
	internal static Int32 sk_canvas_save_layer (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		Backend.sk_canvas_save_layer (NativeHandle.Live (ccanvas, "GfxCanvas"), crect, cpaint);

	// int sk_canvas_save_layer_rec(sk_canvas_t* ccanvas, const sk_canvas_savelayerrec_t* crec)
	internal static Int32 sk_canvas_save_layer_rec (sk_canvas_t ccanvas, GfxCanvasSaveLayerRecNative* crec) =>
		Backend.sk_canvas_save_layer_rec (NativeHandle.Live (ccanvas, "GfxCanvas"), crec);

	// void sk_canvas_scale(sk_canvas_t* ccanvas, float sx, float sy)
	internal static void sk_canvas_scale (sk_canvas_t ccanvas, Single sx, Single sy) =>
		Backend.sk_canvas_scale (NativeHandle.Live (ccanvas, "GfxCanvas"), sx, sy);

	// void sk_canvas_set_matrix(sk_canvas_t* ccanvas, const sk_matrix44_t* cmatrix)
	internal static void sk_canvas_set_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		Backend.sk_canvas_set_matrix (NativeHandle.Live (ccanvas, "GfxCanvas"), cmatrix);

	// void sk_canvas_skew(sk_canvas_t* ccanvas, float sx, float sy)
	internal static void sk_canvas_skew (sk_canvas_t ccanvas, Single sx, Single sy) =>
		Backend.sk_canvas_skew (NativeHandle.Live (ccanvas, "GfxCanvas"), sx, sy);

	// void sk_canvas_translate(sk_canvas_t* ccanvas, float dx, float dy)
	internal static void sk_canvas_translate (sk_canvas_t ccanvas, Single dx, Single dy) =>
		Backend.sk_canvas_translate (NativeHandle.Live (ccanvas, "GfxCanvas"), dx, dy);

	// sk_surface_t* sk_get_surface(sk_canvas_t* canvas)
	internal static sk_surface_t sk_get_surface (sk_canvas_t canvas) =>
		Backend.sk_get_surface (NativeHandle.Live (canvas, "GfxCanvas"));

	// void sk_nodraw_canvas_destroy(sk_nodraw_canvas_t* t)
	internal static void sk_nodraw_canvas_destroy (sk_nodraw_canvas_t t) =>
		Backend.sk_nodraw_canvas_destroy (t);

	// sk_nodraw_canvas_t* sk_nodraw_canvas_new(int width, int height)
	internal static sk_nodraw_canvas_t sk_nodraw_canvas_new (Int32 width, Int32 height) =>
		Backend.sk_nodraw_canvas_new (width, height);

	// void sk_nway_canvas_add_canvas(sk_nway_canvas_t* t, sk_canvas_t* canvas)
	internal static void sk_nway_canvas_add_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		Backend.sk_nway_canvas_add_canvas (NativeHandle.Live (t, "GfxNWayCanvas"), canvas);

	// void sk_nway_canvas_destroy(sk_nway_canvas_t* t)
	internal static void sk_nway_canvas_destroy (sk_nway_canvas_t t) =>
		Backend.sk_nway_canvas_destroy (t);

	// sk_nway_canvas_t* sk_nway_canvas_new(int width, int height)
	internal static sk_nway_canvas_t sk_nway_canvas_new (Int32 width, Int32 height) =>
		Backend.sk_nway_canvas_new (width, height);

	// void sk_nway_canvas_remove_all(sk_nway_canvas_t* t)
	internal static void sk_nway_canvas_remove_all (sk_nway_canvas_t t) =>
		Backend.sk_nway_canvas_remove_all (NativeHandle.Live (t, "GfxNWayCanvas"));

	// void sk_nway_canvas_remove_canvas(sk_nway_canvas_t* t, sk_canvas_t* canvas)
	internal static void sk_nway_canvas_remove_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		Backend.sk_nway_canvas_remove_canvas (NativeHandle.Live (t, "GfxNWayCanvas"), canvas);

	// void sk_overdraw_canvas_destroy(sk_overdraw_canvas_t* canvas)
	internal static void sk_overdraw_canvas_destroy (sk_overdraw_canvas_t canvas) =>
		Backend.sk_overdraw_canvas_destroy (canvas);

	// sk_overdraw_canvas_t* sk_overdraw_canvas_new(sk_canvas_t* canvas)
	internal static sk_overdraw_canvas_t sk_overdraw_canvas_new (sk_canvas_t canvas) =>
		Backend.sk_overdraw_canvas_new (NativeHandle.Live (canvas, "GfxCanvas"));

	#endregion

}
