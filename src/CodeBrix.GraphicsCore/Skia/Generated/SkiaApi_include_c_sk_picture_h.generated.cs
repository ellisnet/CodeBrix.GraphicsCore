using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_bbh_factory_t = System.IntPtr;
using sk_canvas_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_drawable_t = System.IntPtr;
using sk_picture_recorder_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_rtree_factory_t = System.IntPtr;
using sk_shader_t = System.IntPtr;
using sk_stream_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_picture.h

	// size_t sk_picture_approximate_bytes_used(const sk_picture_t* picture)
	internal static IntPtr sk_picture_approximate_bytes_used (sk_picture_t picture) =>
		Backend.sk_picture_approximate_bytes_used (NativeHandle.Live (picture, "GfxPicture"));

	// int sk_picture_approximate_op_count(const sk_picture_t* picture, bool nested)
	internal static Int32 sk_picture_approximate_op_count (sk_picture_t picture, bool nested) =>
		Backend.sk_picture_approximate_op_count (NativeHandle.Live (picture, "GfxPicture"), nested);

	// sk_picture_t* sk_picture_deserialize_from_data(sk_data_t* data)
	internal static sk_picture_t sk_picture_deserialize_from_data (sk_data_t data) =>
		Backend.sk_picture_deserialize_from_data (data);

	// sk_picture_t* sk_picture_deserialize_from_memory(void* buffer, size_t length)
	internal static sk_picture_t sk_picture_deserialize_from_memory (void* buffer, IntPtr length) =>
		Backend.sk_picture_deserialize_from_memory (buffer, length);

	// sk_picture_t* sk_picture_deserialize_from_stream(sk_stream_t* stream)
	internal static sk_picture_t sk_picture_deserialize_from_stream (sk_stream_t stream) =>
		Backend.sk_picture_deserialize_from_stream (stream);

	// void sk_picture_get_cull_rect(sk_picture_t*, sk_rect_t*)
	internal static void sk_picture_get_cull_rect (sk_picture_t param0, GfxRect* param1) =>
		Backend.sk_picture_get_cull_rect (NativeHandle.Live (param0, "GfxPicture"), param1);

	// sk_canvas_t* sk_picture_get_recording_canvas(sk_picture_recorder_t* crec)
	internal static sk_canvas_t sk_picture_get_recording_canvas (sk_picture_recorder_t crec) =>
		Backend.sk_picture_get_recording_canvas (NativeHandle.Live (crec, "GfxPictureRecorder"));

	// uint32_t sk_picture_get_unique_id(sk_picture_t*)
	internal static UInt32 sk_picture_get_unique_id (sk_picture_t param0) =>
		Backend.sk_picture_get_unique_id (NativeHandle.Live (param0, "GfxPicture"));

	// sk_shader_t* sk_picture_make_shader(sk_picture_t* src, sk_shader_tilemode_t tmx, sk_shader_tilemode_t tmy, sk_filter_mode_t mode, const sk_matrix_t* localMatrix, const sk_rect_t* tile)
	internal static sk_shader_t sk_picture_make_shader (sk_picture_t src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode mode, GfxMatrix* localMatrix, GfxRect* tile) =>
		Backend.sk_picture_make_shader (NativeHandle.Live (src, "GfxPicture"), tmx, tmy, mode, localMatrix, tile);

	// void sk_picture_playback(const sk_picture_t* picture, sk_canvas_t* canvas)
	internal static void sk_picture_playback (sk_picture_t picture, sk_canvas_t canvas) =>
		Backend.sk_picture_playback (NativeHandle.Live (picture, "GfxPicture"), NativeHandle.Live (canvas, "GfxCanvas"));

	// sk_canvas_t* sk_picture_recorder_begin_recording(sk_picture_recorder_t*, const sk_rect_t*)
	internal static sk_canvas_t sk_picture_recorder_begin_recording (sk_picture_recorder_t param0, GfxRect* param1) =>
		Backend.sk_picture_recorder_begin_recording (NativeHandle.Live (param0, "GfxPictureRecorder"), param1);

	// sk_canvas_t* sk_picture_recorder_begin_recording_with_bbh_factory(sk_picture_recorder_t*, const sk_rect_t*, sk_bbh_factory_t*)
	internal static sk_canvas_t sk_picture_recorder_begin_recording_with_bbh_factory (sk_picture_recorder_t param0, GfxRect* param1, sk_bbh_factory_t param2) =>
		Backend.sk_picture_recorder_begin_recording_with_bbh_factory (NativeHandle.Live (param0, "GfxPictureRecorder"), param1, param2);

	// void sk_picture_recorder_delete(sk_picture_recorder_t*)
	internal static void sk_picture_recorder_delete (sk_picture_recorder_t param0) =>
		Backend.sk_picture_recorder_delete (param0);

	// sk_picture_t* sk_picture_recorder_end_recording(sk_picture_recorder_t*)
	internal static sk_picture_t sk_picture_recorder_end_recording (sk_picture_recorder_t param0) =>
		Backend.sk_picture_recorder_end_recording (NativeHandle.Live (param0, "GfxPictureRecorder"));

	// sk_drawable_t* sk_picture_recorder_end_recording_as_drawable(sk_picture_recorder_t*)
	internal static sk_drawable_t sk_picture_recorder_end_recording_as_drawable (sk_picture_recorder_t param0) =>
		Backend.sk_picture_recorder_end_recording_as_drawable (NativeHandle.Live (param0, "GfxPictureRecorder"));

	// sk_picture_recorder_t* sk_picture_recorder_new()
	internal static sk_picture_recorder_t sk_picture_recorder_new () =>
		Backend.sk_picture_recorder_new ();

	// void sk_picture_ref(sk_picture_t*)
	internal static void sk_picture_ref (sk_picture_t param0) =>
		Backend.sk_picture_ref (param0);

	// sk_data_t* sk_picture_serialize_to_data(const sk_picture_t* picture)
	internal static sk_data_t sk_picture_serialize_to_data (sk_picture_t picture) =>
		Backend.sk_picture_serialize_to_data (NativeHandle.Live (picture, "GfxPicture"));

	// void sk_picture_serialize_to_stream(const sk_picture_t* picture, sk_wstream_t* stream)
	internal static void sk_picture_serialize_to_stream (sk_picture_t picture, sk_wstream_t stream) =>
		Backend.sk_picture_serialize_to_stream (NativeHandle.Live (picture, "GfxPicture"), NativeHandle.Live (stream, "GfxWStream"));

	// void sk_picture_unref(sk_picture_t*)
	internal static void sk_picture_unref (sk_picture_t param0) =>
		Backend.sk_picture_unref (param0);

	// void sk_rtree_factory_delete(sk_rtree_factory_t*)
	internal static void sk_rtree_factory_delete (sk_rtree_factory_t param0) =>
		Backend.sk_rtree_factory_delete (param0);

	// sk_rtree_factory_t* sk_rtree_factory_new()
	internal static sk_rtree_factory_t sk_rtree_factory_new () =>
		Backend.sk_rtree_factory_new ();

	#endregion

}
