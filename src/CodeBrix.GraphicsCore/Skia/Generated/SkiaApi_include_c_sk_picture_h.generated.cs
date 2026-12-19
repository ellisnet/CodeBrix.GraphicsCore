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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_approximate_bytes_used")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_picture_approximate_bytes_used (sk_picture_t picture);

	// int sk_picture_approximate_op_count(const sk_picture_t* picture, bool nested)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_approximate_op_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_picture_approximate_op_count (sk_picture_t picture, [MarshalAs (UnmanagedType.I1)] bool nested);

	// sk_picture_t* sk_picture_deserialize_from_data(sk_data_t* data)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_t sk_picture_deserialize_from_data (sk_data_t data);

	// sk_picture_t* sk_picture_deserialize_from_memory(void* buffer, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_memory")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_t sk_picture_deserialize_from_memory (void* buffer, /* size_t */ IntPtr length);

	// sk_picture_t* sk_picture_deserialize_from_stream(sk_stream_t* stream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_deserialize_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_t sk_picture_deserialize_from_stream (sk_stream_t stream);

	// void sk_picture_get_cull_rect(sk_picture_t*, sk_rect_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_cull_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_get_cull_rect (sk_picture_t param0, SKRect* param1);

	// sk_canvas_t* sk_picture_get_recording_canvas(sk_picture_recorder_t* crec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_recording_canvas")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_picture_get_recording_canvas (sk_picture_recorder_t crec);

	// uint32_t sk_picture_get_unique_id(sk_picture_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_get_unique_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_picture_get_unique_id (sk_picture_t param0);

	// sk_shader_t* sk_picture_make_shader(sk_picture_t* src, sk_shader_tilemode_t tmx, sk_shader_tilemode_t tmy, sk_filter_mode_t mode, const sk_matrix_t* localMatrix, const sk_rect_t* tile)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_make_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_shader_t sk_picture_make_shader (sk_picture_t src, SKShaderTileMode tmx, SKShaderTileMode tmy, SKFilterMode mode, SKMatrix* localMatrix, SKRect* tile);

	// void sk_picture_playback(const sk_picture_t* picture, sk_canvas_t* canvas)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_playback")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_playback (sk_picture_t picture, sk_canvas_t canvas);

	// sk_canvas_t* sk_picture_recorder_begin_recording(sk_picture_recorder_t*, const sk_rect_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_begin_recording")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_picture_recorder_begin_recording (sk_picture_recorder_t param0, SKRect* param1);

	// sk_canvas_t* sk_picture_recorder_begin_recording_with_bbh_factory(sk_picture_recorder_t*, const sk_rect_t*, sk_bbh_factory_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_begin_recording_with_bbh_factory")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_picture_recorder_begin_recording_with_bbh_factory (sk_picture_recorder_t param0, SKRect* param1, sk_bbh_factory_t param2);

	// void sk_picture_recorder_delete(sk_picture_recorder_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_recorder_delete (sk_picture_recorder_t param0);

	// sk_picture_t* sk_picture_recorder_end_recording(sk_picture_recorder_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_end_recording")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_t sk_picture_recorder_end_recording (sk_picture_recorder_t param0);

	// sk_drawable_t* sk_picture_recorder_end_recording_as_drawable(sk_picture_recorder_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_end_recording_as_drawable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_drawable_t sk_picture_recorder_end_recording_as_drawable (sk_picture_recorder_t param0);

	// sk_picture_recorder_t* sk_picture_recorder_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_recorder_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_recorder_t sk_picture_recorder_new ();

	// void sk_picture_ref(sk_picture_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_ref (sk_picture_t param0);

	// sk_data_t* sk_picture_serialize_to_data(const sk_picture_t* picture)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_serialize_to_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_picture_serialize_to_data (sk_picture_t picture);

	// void sk_picture_serialize_to_stream(const sk_picture_t* picture, sk_wstream_t* stream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_serialize_to_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_serialize_to_stream (sk_picture_t picture, sk_wstream_t stream);

	// void sk_picture_unref(sk_picture_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_picture_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_picture_unref (sk_picture_t param0);

	// void sk_rtree_factory_delete(sk_rtree_factory_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rtree_factory_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_rtree_factory_delete (sk_rtree_factory_t param0);

	// sk_rtree_factory_t* sk_rtree_factory_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rtree_factory_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_rtree_factory_t sk_rtree_factory_new ();

	#endregion

}
