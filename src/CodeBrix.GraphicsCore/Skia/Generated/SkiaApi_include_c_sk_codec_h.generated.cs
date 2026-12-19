using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_codec_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_codec.h

	// void sk_codec_destroy(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_codec_destroy (sk_codec_t codec);

	// sk_encoded_image_format_t sk_codec_get_encoded_format(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_encoded_format")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKEncodedImageFormat sk_codec_get_encoded_format (sk_codec_t codec);

	// int sk_codec_get_frame_count(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_codec_get_frame_count (sk_codec_t codec);

	// void sk_codec_get_frame_info(sk_codec_t* codec, sk_codec_frameinfo_t* frameInfo)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_info")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_codec_get_frame_info (sk_codec_t codec, SKCodecFrameInfo* frameInfo);

	// bool sk_codec_get_frame_info_for_index(sk_codec_t* codec, int index, sk_codec_frameinfo_t* frameInfo)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_frame_info_for_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_codec_get_frame_info_for_index (sk_codec_t codec, Int32 index, SKCodecFrameInfo* frameInfo);

	// void sk_codec_get_info(sk_codec_t* codec, sk_imageinfo_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_info")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_codec_get_info (sk_codec_t codec, SKImageInfoNative* info);

	// sk_encodedorigin_t sk_codec_get_origin(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_origin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKEncodedOrigin sk_codec_get_origin (sk_codec_t codec);

	// sk_codec_result_t sk_codec_get_pixels(sk_codec_t* codec, const sk_imageinfo_t* info, void* pixels, size_t rowBytes, const sk_codec_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_pixels")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKCodecResult sk_codec_get_pixels (sk_codec_t codec, SKImageInfoNative* info, void* pixels, /* size_t */ IntPtr rowBytes, SKCodecOptionsInternal* options);

	// int sk_codec_get_repetition_count(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_repetition_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_codec_get_repetition_count (sk_codec_t codec);

	// void sk_codec_get_scaled_dimensions(sk_codec_t* codec, float desiredScale, sk_isize_t* dimensions)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scaled_dimensions")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_codec_get_scaled_dimensions (sk_codec_t codec, Single desiredScale, SKSizeI* dimensions);

	// sk_codec_scanline_order_t sk_codec_get_scanline_order(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scanline_order")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKCodecScanlineOrder sk_codec_get_scanline_order (sk_codec_t codec);

	// int sk_codec_get_scanlines(sk_codec_t* codec, void* dst, int countLines, size_t rowBytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_scanlines")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_codec_get_scanlines (sk_codec_t codec, void* dst, Int32 countLines, /* size_t */ IntPtr rowBytes);

	// bool sk_codec_get_valid_subset(sk_codec_t* codec, sk_irect_t* desiredSubset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_get_valid_subset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_codec_get_valid_subset (sk_codec_t codec, SKRectI* desiredSubset);

	// sk_codec_result_t sk_codec_incremental_decode(sk_codec_t* codec, int* rowsDecoded)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_incremental_decode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKCodecResult sk_codec_incremental_decode (sk_codec_t codec, Int32* rowsDecoded);

	// size_t sk_codec_min_buffered_bytes_needed()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_min_buffered_bytes_needed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_codec_min_buffered_bytes_needed ();

	// sk_codec_t* sk_codec_new_from_data(sk_data_t* data)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_new_from_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_codec_t sk_codec_new_from_data (sk_data_t data);

	// sk_codec_t* sk_codec_new_from_stream(sk_stream_t* stream, sk_codec_result_t* result)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_new_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_codec_t sk_codec_new_from_stream (sk_stream_t stream, SKCodecResult* result);

	// int sk_codec_next_scanline(sk_codec_t* codec)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_next_scanline")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_codec_next_scanline (sk_codec_t codec);

	// int sk_codec_output_scanline(sk_codec_t* codec, int inputScanline)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_output_scanline")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_codec_output_scanline (sk_codec_t codec, Int32 inputScanline);

	// bool sk_codec_skip_scanlines(sk_codec_t* codec, int countLines)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_skip_scanlines")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_codec_skip_scanlines (sk_codec_t codec, Int32 countLines);

	// sk_codec_result_t sk_codec_start_incremental_decode(sk_codec_t* codec, const sk_imageinfo_t* info, void* pixels, size_t rowBytes, const sk_codec_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_start_incremental_decode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKCodecResult sk_codec_start_incremental_decode (sk_codec_t codec, SKImageInfoNative* info, void* pixels, /* size_t */ IntPtr rowBytes, SKCodecOptionsInternal* options);

	// sk_codec_result_t sk_codec_start_scanline_decode(sk_codec_t* codec, const sk_imageinfo_t* info, const sk_codec_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_codec_start_scanline_decode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKCodecResult sk_codec_start_scanline_decode (sk_codec_t codec, SKImageInfoNative* info, SKCodecOptionsInternal* options);

	#endregion

}
