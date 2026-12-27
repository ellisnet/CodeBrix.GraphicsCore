using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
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

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_picture_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override IntPtr sk_picture_approximate_bytes_used (sk_picture_t picture) =>
		Native.sk_picture_approximate_bytes_used (picture);

	internal override Int32 sk_picture_approximate_op_count (sk_picture_t picture, bool nested) =>
		Native.sk_picture_approximate_op_count (picture, nested);

	internal override sk_picture_t sk_picture_deserialize_from_data (sk_data_t data) =>
		Native.sk_picture_deserialize_from_data (data);

	internal override sk_picture_t sk_picture_deserialize_from_memory (void* buffer, IntPtr length) =>
		Native.sk_picture_deserialize_from_memory (buffer, length);

	internal override sk_picture_t sk_picture_deserialize_from_stream (sk_stream_t stream) =>
		Native.sk_picture_deserialize_from_stream (stream);

	internal override void sk_picture_get_cull_rect (sk_picture_t param0, GfxRect* param1) =>
		Native.sk_picture_get_cull_rect (param0, param1);

	internal override sk_canvas_t sk_picture_get_recording_canvas (sk_picture_recorder_t crec) =>
		Native.sk_picture_get_recording_canvas (crec);

	internal override UInt32 sk_picture_get_unique_id (sk_picture_t param0) =>
		Native.sk_picture_get_unique_id (param0);

	internal override sk_shader_t sk_picture_make_shader (sk_picture_t src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode mode, GfxMatrix* localMatrix, GfxRect* tile) =>
		Native.sk_picture_make_shader (src, tmx, tmy, mode, localMatrix, tile);

	internal override void sk_picture_playback (sk_picture_t picture, sk_canvas_t canvas) =>
		Native.sk_picture_playback (picture, canvas);

	internal override sk_canvas_t sk_picture_recorder_begin_recording (sk_picture_recorder_t param0, GfxRect* param1) =>
		Native.sk_picture_recorder_begin_recording (param0, param1);

	internal override sk_canvas_t sk_picture_recorder_begin_recording_with_bbh_factory (sk_picture_recorder_t param0, GfxRect* param1, sk_bbh_factory_t param2) =>
		Native.sk_picture_recorder_begin_recording_with_bbh_factory (param0, param1, param2);

	internal override void sk_picture_recorder_delete (sk_picture_recorder_t param0) =>
		Native.sk_picture_recorder_delete (param0);

	internal override sk_picture_t sk_picture_recorder_end_recording (sk_picture_recorder_t param0) =>
		Native.sk_picture_recorder_end_recording (param0);

	internal override sk_drawable_t sk_picture_recorder_end_recording_as_drawable (sk_picture_recorder_t param0) =>
		Native.sk_picture_recorder_end_recording_as_drawable (param0);

	internal override sk_picture_recorder_t sk_picture_recorder_new () =>
		Native.sk_picture_recorder_new ();

	internal override void sk_picture_ref (sk_picture_t param0) =>
		Native.sk_picture_ref (param0);

	internal override sk_data_t sk_picture_serialize_to_data (sk_picture_t picture) =>
		Native.sk_picture_serialize_to_data (picture);

	internal override void sk_picture_serialize_to_stream (sk_picture_t picture, sk_wstream_t stream) =>
		Native.sk_picture_serialize_to_stream (picture, stream);

	internal override void sk_picture_unref (sk_picture_t param0) =>
		Native.sk_picture_unref (param0);

	internal override void sk_rtree_factory_delete (sk_rtree_factory_t param0) =>
		Native.sk_rtree_factory_delete (param0);

	internal override sk_rtree_factory_t sk_rtree_factory_new () =>
		Native.sk_rtree_factory_new ();

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_approximate_bytes_used")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_picture_approximate_bytes_used (sk_picture_t picture);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_approximate_op_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_picture_approximate_op_count (sk_picture_t picture, [MarshalAs (UnmanagedType.I1)] bool nested);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_t sk_picture_deserialize_from_data (sk_data_t data);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_memory")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_t sk_picture_deserialize_from_memory (void* buffer, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_t sk_picture_deserialize_from_stream (sk_stream_t stream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_cull_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_get_cull_rect (sk_picture_t param0, GfxRect* param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_recording_canvas")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_picture_get_recording_canvas (sk_picture_recorder_t crec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_unique_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_picture_get_unique_id (sk_picture_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_make_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_picture_make_shader (sk_picture_t src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode mode, GfxMatrix* localMatrix, GfxRect* tile);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_playback")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_playback (sk_picture_t picture, sk_canvas_t canvas);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_begin_recording")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_picture_recorder_begin_recording (sk_picture_recorder_t param0, GfxRect* param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_begin_recording_with_bbh_factory")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_picture_recorder_begin_recording_with_bbh_factory (sk_picture_recorder_t param0, GfxRect* param1, sk_bbh_factory_t param2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_recorder_delete (sk_picture_recorder_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_end_recording")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_t sk_picture_recorder_end_recording (sk_picture_recorder_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_end_recording_as_drawable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_drawable_t sk_picture_recorder_end_recording_as_drawable (sk_picture_recorder_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_recorder_t sk_picture_recorder_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_ref (sk_picture_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_serialize_to_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_picture_serialize_to_data (sk_picture_t picture);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_serialize_to_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_serialize_to_stream (sk_picture_t picture, sk_wstream_t stream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_picture_unref (sk_picture_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rtree_factory_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rtree_factory_delete (sk_rtree_factory_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rtree_factory_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_rtree_factory_t sk_rtree_factory_new ();
	}
}
