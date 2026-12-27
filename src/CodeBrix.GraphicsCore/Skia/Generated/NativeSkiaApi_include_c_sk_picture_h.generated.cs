using System;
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

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_picture_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual IntPtr sk_picture_approximate_bytes_used (sk_picture_t picture) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_approximate_bytes_used));

	internal virtual Int32 sk_picture_approximate_op_count (sk_picture_t picture, bool nested) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_approximate_op_count));

	internal virtual sk_picture_t sk_picture_deserialize_from_data (sk_data_t data) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_deserialize_from_data));

	internal virtual sk_picture_t sk_picture_deserialize_from_memory (void* buffer, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_deserialize_from_memory));

	internal virtual sk_picture_t sk_picture_deserialize_from_stream (sk_stream_t stream) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_deserialize_from_stream));

	internal virtual void sk_picture_get_cull_rect (sk_picture_t param0, GfxRect* param1) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_get_cull_rect));

	internal virtual sk_canvas_t sk_picture_get_recording_canvas (sk_picture_recorder_t crec) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_get_recording_canvas));

	internal virtual UInt32 sk_picture_get_unique_id (sk_picture_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_get_unique_id));

	internal virtual sk_shader_t sk_picture_make_shader (sk_picture_t src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode mode, GfxMatrix* localMatrix, GfxRect* tile) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_make_shader));

	internal virtual void sk_picture_playback (sk_picture_t picture, sk_canvas_t canvas) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_playback));

	internal virtual sk_canvas_t sk_picture_recorder_begin_recording (sk_picture_recorder_t param0, GfxRect* param1) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_begin_recording));

	internal virtual sk_canvas_t sk_picture_recorder_begin_recording_with_bbh_factory (sk_picture_recorder_t param0, GfxRect* param1, sk_bbh_factory_t param2) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_begin_recording_with_bbh_factory));

	internal virtual void sk_picture_recorder_delete (sk_picture_recorder_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_delete));

	internal virtual sk_picture_t sk_picture_recorder_end_recording (sk_picture_recorder_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_end_recording));

	internal virtual sk_drawable_t sk_picture_recorder_end_recording_as_drawable (sk_picture_recorder_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_end_recording_as_drawable));

	internal virtual sk_picture_recorder_t sk_picture_recorder_new () =>
		throw NativeBackend.NotSupported (nameof (sk_picture_recorder_new));

	internal virtual void sk_picture_ref (sk_picture_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_ref));

	internal virtual sk_data_t sk_picture_serialize_to_data (sk_picture_t picture) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_serialize_to_data));

	internal virtual void sk_picture_serialize_to_stream (sk_picture_t picture, sk_wstream_t stream) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_serialize_to_stream));

	internal virtual void sk_picture_unref (sk_picture_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_picture_unref));

	internal virtual void sk_rtree_factory_delete (sk_rtree_factory_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_rtree_factory_delete));

	internal virtual sk_rtree_factory_t sk_rtree_factory_new () =>
		throw NativeBackend.NotSupported (nameof (sk_rtree_factory_new));
}
