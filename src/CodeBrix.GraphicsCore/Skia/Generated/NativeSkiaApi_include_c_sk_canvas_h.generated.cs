using System;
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

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_canvas_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clear));

	internal virtual void sk_canvas_clear_color4f (sk_canvas_t ccanvas, GfxColorF color) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clear_color4f));

	internal virtual void sk_canvas_clip_path_with_operation (sk_canvas_t ccanvas, sk_path_t cpath, GfxClipOperation op, bool doAA) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clip_path_with_operation));

	internal virtual void sk_canvas_clip_rect_with_operation (sk_canvas_t ccanvas, GfxRect* crect, GfxClipOperation op, bool doAA) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clip_rect_with_operation));

	internal virtual void sk_canvas_clip_region (sk_canvas_t ccanvas, sk_region_t region, GfxClipOperation op) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clip_region));

	internal virtual void sk_canvas_clip_rrect_with_operation (sk_canvas_t ccanvas, sk_rrect_t crect, GfxClipOperation op, bool doAA) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_clip_rrect_with_operation));

	internal virtual void sk_canvas_concat (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_concat));

	internal virtual void sk_canvas_destroy (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_destroy));

	internal virtual void sk_canvas_discard (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_discard));

	internal virtual void sk_canvas_draw_annotation (sk_canvas_t t, GfxRect* rect, void* key, sk_data_t value) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_annotation));

	internal virtual void sk_canvas_draw_arc (sk_canvas_t ccanvas, GfxRect* oval, Single startAngle, Single sweepAngle, bool useCenter, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_arc));

	internal virtual void sk_canvas_draw_atlas (sk_canvas_t ccanvas, sk_image_t atlas, GfxRotationScaleMatrix* xform, GfxRect* tex, UInt32* colors, Int32 count, GfxBlendMode mode, GfxSamplingOptions* sampling, GfxRect* cullRect, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_atlas));

	internal virtual void sk_canvas_draw_circle (sk_canvas_t ccanvas, Single cx, Single cy, Single rad, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_circle));

	internal virtual void sk_canvas_draw_color (sk_canvas_t ccanvas, UInt32 color, GfxBlendMode cmode) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_color));

	internal virtual void sk_canvas_draw_color4f (sk_canvas_t ccanvas, GfxColorF color, GfxBlendMode cmode) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_color4f));

	internal virtual void sk_canvas_draw_drawable (sk_canvas_t ccanvas, sk_drawable_t cdrawable, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_drawable));

	internal virtual void sk_canvas_draw_drrect (sk_canvas_t ccanvas, sk_rrect_t outer, sk_rrect_t inner, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_drrect));

	internal virtual void sk_canvas_draw_image (sk_canvas_t ccanvas, sk_image_t cimage, Single x, Single y, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_image));

	internal virtual void sk_canvas_draw_image_lattice (sk_canvas_t ccanvas, sk_image_t image, GfxLatticeInternal* lattice, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_image_lattice));

	internal virtual void sk_canvas_draw_image_nine (sk_canvas_t ccanvas, sk_image_t image, GfxRectI* center, GfxRect* dst, GfxFilterMode mode, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_image_nine));

	internal virtual void sk_canvas_draw_image_rect (sk_canvas_t ccanvas, sk_image_t cimage, GfxRect* csrcR, GfxRect* cdstR, GfxSamplingOptions* sampling, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_image_rect));

	internal virtual void sk_canvas_draw_line (sk_canvas_t ccanvas, Single x0, Single y0, Single x1, Single y1, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_line));

	internal virtual void sk_canvas_draw_link_destination_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_link_destination_annotation));

	internal virtual void sk_canvas_draw_mesh (sk_canvas_t ccanvas, sk_mesh_t mesh, sk_blender_t blender, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_mesh));

	internal virtual void sk_canvas_draw_named_destination_annotation (sk_canvas_t t, GfxPoint* point, sk_data_t value) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_named_destination_annotation));

	internal virtual void sk_canvas_draw_oval (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_oval));

	internal virtual void sk_canvas_draw_paint (sk_canvas_t ccanvas, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_paint));

	internal virtual void sk_canvas_draw_patch (sk_canvas_t ccanvas, GfxPoint* cubics, UInt32* colors, GfxPoint* texCoords, GfxBlendMode mode, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_patch));

	internal virtual void sk_canvas_draw_path (sk_canvas_t ccanvas, sk_path_t cpath, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_path));

	internal virtual void sk_canvas_draw_picture (sk_canvas_t ccanvas, sk_picture_t cpicture, GfxMatrix* cmatrix, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_picture));

	internal virtual void sk_canvas_draw_point (sk_canvas_t ccanvas, Single x, Single y, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_point));

	internal virtual void sk_canvas_draw_points (sk_canvas_t ccanvas, GfxPointMode pointMode, IntPtr count, GfxPoint* points, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_points));

	internal virtual void sk_canvas_draw_rect (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_rect));

	internal virtual void sk_canvas_draw_region (sk_canvas_t ccanvas, sk_region_t cregion, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_region));

	internal virtual void sk_canvas_draw_round_rect (sk_canvas_t ccanvas, GfxRect* crect, Single rx, Single ry, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_round_rect));

	internal virtual void sk_canvas_draw_rrect (sk_canvas_t ccanvas, sk_rrect_t crect, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_rrect));

	internal virtual void sk_canvas_draw_simple_text (sk_canvas_t ccanvas, void* text, IntPtr byte_length, GfxTextEncoding encoding, Single x, Single y, sk_font_t cfont, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_simple_text));

	internal virtual void sk_canvas_draw_text_blob (sk_canvas_t ccanvas, sk_textblob_t text, Single x, Single y, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_text_blob));

	internal virtual void sk_canvas_draw_url_annotation (sk_canvas_t t, GfxRect* rect, sk_data_t value) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_url_annotation));

	internal virtual void sk_canvas_draw_vertices (sk_canvas_t ccanvas, sk_vertices_t vertices, GfxBlendMode mode, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_draw_vertices));

	internal virtual bool sk_canvas_get_device_clip_bounds (sk_canvas_t ccanvas, GfxRectI* cbounds) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_get_device_clip_bounds));

	internal virtual bool sk_canvas_get_local_clip_bounds (sk_canvas_t ccanvas, GfxRect* cbounds) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_get_local_clip_bounds));

	internal virtual void sk_canvas_get_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_get_matrix));

	internal virtual Int32 sk_canvas_get_save_count (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_get_save_count));

	internal virtual bool sk_canvas_is_clip_empty (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_is_clip_empty));

	internal virtual bool sk_canvas_is_clip_rect (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_is_clip_rect));

	internal virtual sk_canvas_t sk_canvas_new_from_bitmap (sk_bitmap_t bitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_new_from_bitmap));

	internal virtual sk_canvas_t sk_canvas_new_from_raster (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_new_from_raster));

	internal virtual bool sk_canvas_quick_reject (sk_canvas_t ccanvas, GfxRect* crect) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_quick_reject));

	internal virtual void sk_canvas_reset_matrix (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_reset_matrix));

	internal virtual void sk_canvas_restore (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_restore));

	internal virtual void sk_canvas_restore_to_count (sk_canvas_t ccanvas, Int32 saveCount) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_restore_to_count));

	internal virtual void sk_canvas_rotate_degrees (sk_canvas_t ccanvas, Single degrees) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_rotate_degrees));

	internal virtual void sk_canvas_rotate_radians (sk_canvas_t ccanvas, Single radians) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_rotate_radians));

	internal virtual Int32 sk_canvas_save (sk_canvas_t ccanvas) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_save));

	internal virtual Int32 sk_canvas_save_layer (sk_canvas_t ccanvas, GfxRect* crect, sk_paint_t cpaint) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_save_layer));

	internal virtual Int32 sk_canvas_save_layer_rec (sk_canvas_t ccanvas, GfxCanvasSaveLayerRecNative* crec) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_save_layer_rec));

	internal virtual void sk_canvas_scale (sk_canvas_t ccanvas, Single sx, Single sy) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_scale));

	internal virtual void sk_canvas_set_matrix (sk_canvas_t ccanvas, GfxMatrix44* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_set_matrix));

	internal virtual void sk_canvas_skew (sk_canvas_t ccanvas, Single sx, Single sy) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_skew));

	internal virtual void sk_canvas_translate (sk_canvas_t ccanvas, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_canvas_translate));

	internal virtual sk_surface_t sk_get_surface (sk_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_get_surface));

	internal virtual void sk_nodraw_canvas_destroy (sk_nodraw_canvas_t t) =>
		throw NativeBackend.NotSupported (nameof (sk_nodraw_canvas_destroy));

	internal virtual sk_nodraw_canvas_t sk_nodraw_canvas_new (Int32 width, Int32 height) =>
		throw NativeBackend.NotSupported (nameof (sk_nodraw_canvas_new));

	internal virtual void sk_nway_canvas_add_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_nway_canvas_add_canvas));

	internal virtual void sk_nway_canvas_destroy (sk_nway_canvas_t t) =>
		throw NativeBackend.NotSupported (nameof (sk_nway_canvas_destroy));

	internal virtual sk_nway_canvas_t sk_nway_canvas_new (Int32 width, Int32 height) =>
		throw NativeBackend.NotSupported (nameof (sk_nway_canvas_new));

	internal virtual void sk_nway_canvas_remove_all (sk_nway_canvas_t t) =>
		throw NativeBackend.NotSupported (nameof (sk_nway_canvas_remove_all));

	internal virtual void sk_nway_canvas_remove_canvas (sk_nway_canvas_t t, sk_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_nway_canvas_remove_canvas));

	internal virtual void sk_overdraw_canvas_destroy (sk_overdraw_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_overdraw_canvas_destroy));

	internal virtual sk_overdraw_canvas_t sk_overdraw_canvas_new (sk_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_overdraw_canvas_new));
}
