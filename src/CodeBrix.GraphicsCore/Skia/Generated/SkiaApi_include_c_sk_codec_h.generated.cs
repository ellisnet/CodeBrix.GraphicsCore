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
	internal static void sk_codec_destroy (sk_codec_t codec) =>
		Backend.sk_codec_destroy (codec);

	// sk_encoded_image_format_t sk_codec_get_encoded_format(sk_codec_t* codec)
	internal static GfxEncodedImageFormat sk_codec_get_encoded_format (sk_codec_t codec) =>
		Backend.sk_codec_get_encoded_format (codec);

	// int sk_codec_get_frame_count(sk_codec_t* codec)
	internal static Int32 sk_codec_get_frame_count (sk_codec_t codec) =>
		Backend.sk_codec_get_frame_count (codec);

	// void sk_codec_get_frame_info(sk_codec_t* codec, sk_codec_frameinfo_t* frameInfo)
	internal static void sk_codec_get_frame_info (sk_codec_t codec, GfxCodecFrameInfo* frameInfo) =>
		Backend.sk_codec_get_frame_info (codec, frameInfo);

	// bool sk_codec_get_frame_info_for_index(sk_codec_t* codec, int index, sk_codec_frameinfo_t* frameInfo)
	internal static bool sk_codec_get_frame_info_for_index (sk_codec_t codec, Int32 index, GfxCodecFrameInfo* frameInfo) =>
		Backend.sk_codec_get_frame_info_for_index (codec, index, frameInfo);

	// void sk_codec_get_info(sk_codec_t* codec, sk_imageinfo_t* info)
	internal static void sk_codec_get_info (sk_codec_t codec, GfxImageInfoNative* info) =>
		Backend.sk_codec_get_info (codec, info);

	// sk_encodedorigin_t sk_codec_get_origin(sk_codec_t* codec)
	internal static GfxEncodedOrigin sk_codec_get_origin (sk_codec_t codec) =>
		Backend.sk_codec_get_origin (codec);

	// sk_codec_result_t sk_codec_get_pixels(sk_codec_t* codec, const sk_imageinfo_t* info, void* pixels, size_t rowBytes, const sk_codec_options_t* options)
	internal static GfxCodecResult sk_codec_get_pixels (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		Backend.sk_codec_get_pixels (codec, info, pixels, rowBytes, options);

	// int sk_codec_get_repetition_count(sk_codec_t* codec)
	internal static Int32 sk_codec_get_repetition_count (sk_codec_t codec) =>
		Backend.sk_codec_get_repetition_count (codec);

	// void sk_codec_get_scaled_dimensions(sk_codec_t* codec, float desiredScale, sk_isize_t* dimensions)
	internal static void sk_codec_get_scaled_dimensions (sk_codec_t codec, Single desiredScale, GfxSizeI* dimensions) =>
		Backend.sk_codec_get_scaled_dimensions (codec, desiredScale, dimensions);

	// sk_codec_scanline_order_t sk_codec_get_scanline_order(sk_codec_t* codec)
	internal static GfxCodecScanlineOrder sk_codec_get_scanline_order (sk_codec_t codec) =>
		Backend.sk_codec_get_scanline_order (codec);

	// int sk_codec_get_scanlines(sk_codec_t* codec, void* dst, int countLines, size_t rowBytes)
	internal static Int32 sk_codec_get_scanlines (sk_codec_t codec, void* dst, Int32 countLines, IntPtr rowBytes) =>
		Backend.sk_codec_get_scanlines (codec, dst, countLines, rowBytes);

	// bool sk_codec_get_valid_subset(sk_codec_t* codec, sk_irect_t* desiredSubset)
	internal static bool sk_codec_get_valid_subset (sk_codec_t codec, GfxRectI* desiredSubset) =>
		Backend.sk_codec_get_valid_subset (codec, desiredSubset);

	// sk_codec_result_t sk_codec_incremental_decode(sk_codec_t* codec, int* rowsDecoded)
	internal static GfxCodecResult sk_codec_incremental_decode (sk_codec_t codec, Int32* rowsDecoded) =>
		Backend.sk_codec_incremental_decode (codec, rowsDecoded);

	// size_t sk_codec_min_buffered_bytes_needed()
	internal static IntPtr sk_codec_min_buffered_bytes_needed () =>
		Backend.sk_codec_min_buffered_bytes_needed ();

	// sk_codec_t* sk_codec_new_from_data(sk_data_t* data)
	internal static sk_codec_t sk_codec_new_from_data (sk_data_t data) =>
		Backend.sk_codec_new_from_data (data);

	// sk_codec_t* sk_codec_new_from_stream(sk_stream_t* stream, sk_codec_result_t* result)
	internal static sk_codec_t sk_codec_new_from_stream (sk_stream_t stream, GfxCodecResult* result) =>
		Backend.sk_codec_new_from_stream (stream, result);

	// int sk_codec_next_scanline(sk_codec_t* codec)
	internal static Int32 sk_codec_next_scanline (sk_codec_t codec) =>
		Backend.sk_codec_next_scanline (codec);

	// int sk_codec_output_scanline(sk_codec_t* codec, int inputScanline)
	internal static Int32 sk_codec_output_scanline (sk_codec_t codec, Int32 inputScanline) =>
		Backend.sk_codec_output_scanline (codec, inputScanline);

	// bool sk_codec_skip_scanlines(sk_codec_t* codec, int countLines)
	internal static bool sk_codec_skip_scanlines (sk_codec_t codec, Int32 countLines) =>
		Backend.sk_codec_skip_scanlines (codec, countLines);

	// sk_codec_result_t sk_codec_start_incremental_decode(sk_codec_t* codec, const sk_imageinfo_t* info, void* pixels, size_t rowBytes, const sk_codec_options_t* options)
	internal static GfxCodecResult sk_codec_start_incremental_decode (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		Backend.sk_codec_start_incremental_decode (codec, info, pixels, rowBytes, options);

	// sk_codec_result_t sk_codec_start_scanline_decode(sk_codec_t* codec, const sk_imageinfo_t* info, const sk_codec_options_t* options)
	internal static GfxCodecResult sk_codec_start_scanline_decode (sk_codec_t codec, GfxImageInfoNative* info, GfxCodecOptionsInternal* options) =>
		Backend.sk_codec_start_scanline_decode (codec, info, options);

	#endregion

}
