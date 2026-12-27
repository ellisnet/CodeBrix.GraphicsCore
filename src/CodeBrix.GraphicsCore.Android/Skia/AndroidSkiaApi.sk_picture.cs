using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_picture_recorder_new () =>
		HandleTable.Own (new S.SKPictureRecorder ());

	internal override void sk_picture_recorder_delete (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override IntPtr sk_picture_recorder_begin_recording (IntPtr param0, GfxRect* param1) =>
		HandleTable.Lend (PictureRecorder (param0).BeginRecording (*(S.SKRect*)param1), param0);

	internal override IntPtr sk_picture_recorder_begin_recording_with_bbh_factory (IntPtr param0, GfxRect* param1, IntPtr param2) =>
		HandleTable.Lend (PictureRecorder (param0).BeginRecording (*(S.SKRect*)param1, useRTree: param2 != IntPtr.Zero), param0);

	// SkiaSharp makes the factory itself, so the main library's is only a sign that one is wanted.
	internal override IntPtr sk_rtree_factory_new () =>
		HandleTable.Own (new object ());

	internal override void sk_rtree_factory_delete (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override IntPtr sk_picture_get_recording_canvas (IntPtr crec) =>
		HandleTable.Lend (PictureRecorder (crec).RecordingCanvas, crec);

	internal override IntPtr sk_picture_recorder_end_recording (IntPtr param0) =>
		Holding (HandleTable.Own (PictureRecorder (param0), static recorder => recorder.EndRecording ()), param0);

	internal override IntPtr sk_picture_recorder_end_recording_as_drawable (IntPtr param0) =>
		Holding (HandleTable.Own (PictureRecorder (param0).EndRecordingAsDrawable ()), param0);

	internal override IntPtr sk_picture_approximate_bytes_used (IntPtr picture) =>
		Picture (picture).ApproximateBytesUsed;

	internal override int sk_picture_approximate_op_count (IntPtr picture, bool nested) =>
		Picture (picture).GetApproximateOperationCount (nested);

	internal override IntPtr sk_picture_deserialize_from_data (IntPtr data) =>
		HandleTable.Own (S.SKPicture.Deserialize (Data (data)));

	internal override IntPtr sk_picture_deserialize_from_memory (void* buffer, IntPtr length) =>
		HandleTable.Own (S.SKPicture.Deserialize ((IntPtr)buffer, Size (length)));

	internal override IntPtr sk_picture_deserialize_from_stream (IntPtr stream) =>
		HandleTable.Own (S.SKPicture.Deserialize (Stream (stream)));

	internal override IntPtr sk_picture_serialize_to_data (IntPtr picture) =>
		HandleTable.Own (Picture (picture).Serialize ());

	internal override void sk_picture_serialize_to_stream (IntPtr picture, IntPtr stream) =>
		Picture (picture).Serialize (WStream (stream));

	internal override void sk_picture_get_cull_rect (IntPtr param0, GfxRect* param1) =>
		*(S.SKRect*)param1 = Picture (param0).CullRect;

	internal override uint sk_picture_get_unique_id (IntPtr param0) =>
		Picture (param0).UniqueId;

	internal override void sk_picture_playback (IntPtr picture, IntPtr canvas) =>
		Picture (picture).Playback (Canvas (canvas, picture));

	internal override IntPtr sk_picture_make_shader (IntPtr src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode mode, GfxMatrix* localMatrix, GfxRect* tile)
	{
		S.SKPicture picture = Picture (src);
		// Without a tile, Skia takes the picture's bounds.
		S.SKRect tileRect = tile == null ? picture.CullRect : *(S.SKRect*)tile;
		return Holding (HandleTable.Own (localMatrix == null
			? picture.ToShader ((S.SKShaderTileMode)tmx, (S.SKShaderTileMode)tmy, (S.SKFilterMode)mode, tileRect)
			: picture.ToShader ((S.SKShaderTileMode)tmx, (S.SKShaderTileMode)tmy, (S.SKFilterMode)mode, *(S.SKMatrix*)localMatrix, tileRect)), src);
	}

	internal override void sk_picture_ref (IntPtr param0) =>
		HandleTable.AddReference (param0);

	internal override void sk_picture_unref (IntPtr param0) =>
		HandleTable.Release (param0);
}
