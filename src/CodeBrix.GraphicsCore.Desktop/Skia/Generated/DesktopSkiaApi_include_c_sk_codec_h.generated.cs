using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_codec_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_codec_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_codec_destroy (sk_codec_t codec) =>
		Native.sk_codec_destroy (codec);

	internal override GfxEncodedImageFormat sk_codec_get_encoded_format (sk_codec_t codec) =>
		Native.sk_codec_get_encoded_format (codec);

	internal override Int32 sk_codec_get_frame_count (sk_codec_t codec) =>
		Native.sk_codec_get_frame_count (codec);

	internal override void sk_codec_get_frame_info (sk_codec_t codec, GfxCodecFrameInfo* frameInfo) =>
		Native.sk_codec_get_frame_info (codec, frameInfo);

	internal override bool sk_codec_get_frame_info_for_index (sk_codec_t codec, Int32 index, GfxCodecFrameInfo* frameInfo) =>
		Native.sk_codec_get_frame_info_for_index (codec, index, frameInfo);

	internal override void sk_codec_get_info (sk_codec_t codec, GfxImageInfoNative* info) =>
		Native.sk_codec_get_info (codec, info);

	internal override GfxEncodedOrigin sk_codec_get_origin (sk_codec_t codec) =>
		Native.sk_codec_get_origin (codec);

	internal override GfxCodecResult sk_codec_get_pixels (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		Native.sk_codec_get_pixels (codec, info, pixels, rowBytes, options);

	internal override Int32 sk_codec_get_repetition_count (sk_codec_t codec) =>
		Native.sk_codec_get_repetition_count (codec);

	internal override void sk_codec_get_scaled_dimensions (sk_codec_t codec, Single desiredScale, GfxSizeI* dimensions) =>
		Native.sk_codec_get_scaled_dimensions (codec, desiredScale, dimensions);

	internal override GfxCodecScanlineOrder sk_codec_get_scanline_order (sk_codec_t codec) =>
		Native.sk_codec_get_scanline_order (codec);

	internal override Int32 sk_codec_get_scanlines (sk_codec_t codec, void* dst, Int32 countLines, IntPtr rowBytes) =>
		Native.sk_codec_get_scanlines (codec, dst, countLines, rowBytes);

	internal override bool sk_codec_get_valid_subset (sk_codec_t codec, GfxRectI* desiredSubset) =>
		Native.sk_codec_get_valid_subset (codec, desiredSubset);

	internal override GfxCodecResult sk_codec_incremental_decode (sk_codec_t codec, Int32* rowsDecoded) =>
		Native.sk_codec_incremental_decode (codec, rowsDecoded);

	internal override IntPtr sk_codec_min_buffered_bytes_needed () =>
		Native.sk_codec_min_buffered_bytes_needed ();

	internal override sk_codec_t sk_codec_new_from_data (sk_data_t data) =>
		Native.sk_codec_new_from_data (data);

	internal override sk_codec_t sk_codec_new_from_stream (sk_stream_t stream, GfxCodecResult* result) =>
		Native.sk_codec_new_from_stream (stream, result);

	internal override Int32 sk_codec_next_scanline (sk_codec_t codec) =>
		Native.sk_codec_next_scanline (codec);

	internal override Int32 sk_codec_output_scanline (sk_codec_t codec, Int32 inputScanline) =>
		Native.sk_codec_output_scanline (codec, inputScanline);

	internal override bool sk_codec_skip_scanlines (sk_codec_t codec, Int32 countLines) =>
		Native.sk_codec_skip_scanlines (codec, countLines);

	internal override GfxCodecResult sk_codec_start_incremental_decode (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		Native.sk_codec_start_incremental_decode (codec, info, pixels, rowBytes, options);

	internal override GfxCodecResult sk_codec_start_scanline_decode (sk_codec_t codec, GfxImageInfoNative* info, GfxCodecOptionsInternal* options) =>
		Native.sk_codec_start_scanline_decode (codec, info, options);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_codec_destroy (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_encoded_format")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxEncodedImageFormat sk_codec_get_encoded_format (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_codec_get_frame_count (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_info")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_codec_get_frame_info (sk_codec_t codec, GfxCodecFrameInfo* frameInfo);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_info_for_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_codec_get_frame_info_for_index (sk_codec_t codec, Int32 index, GfxCodecFrameInfo* frameInfo);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_info")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_codec_get_info (sk_codec_t codec, GfxImageInfoNative* info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_origin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxEncodedOrigin sk_codec_get_origin (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_pixels")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxCodecResult sk_codec_get_pixels (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, /* size_t */ IntPtr rowBytes, GfxCodecOptionsInternal* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_repetition_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_codec_get_repetition_count (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scaled_dimensions")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_codec_get_scaled_dimensions (sk_codec_t codec, Single desiredScale, GfxSizeI* dimensions);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scanline_order")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxCodecScanlineOrder sk_codec_get_scanline_order (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scanlines")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_codec_get_scanlines (sk_codec_t codec, void* dst, Int32 countLines, /* size_t */ IntPtr rowBytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_valid_subset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_codec_get_valid_subset (sk_codec_t codec, GfxRectI* desiredSubset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_incremental_decode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxCodecResult sk_codec_incremental_decode (sk_codec_t codec, Int32* rowsDecoded);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_min_buffered_bytes_needed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_codec_min_buffered_bytes_needed ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_new_from_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_codec_t sk_codec_new_from_data (sk_data_t data);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_new_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_codec_t sk_codec_new_from_stream (sk_stream_t stream, GfxCodecResult* result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_next_scanline")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_codec_next_scanline (sk_codec_t codec);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_output_scanline")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_codec_output_scanline (sk_codec_t codec, Int32 inputScanline);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_skip_scanlines")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_codec_skip_scanlines (sk_codec_t codec, Int32 countLines);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_start_incremental_decode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxCodecResult sk_codec_start_incremental_decode (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, /* size_t */ IntPtr rowBytes, GfxCodecOptionsInternal* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_start_scanline_decode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxCodecResult sk_codec_start_scanline_decode (sk_codec_t codec, GfxImageInfoNative* info, GfxCodecOptionsInternal* options);
	}
}
