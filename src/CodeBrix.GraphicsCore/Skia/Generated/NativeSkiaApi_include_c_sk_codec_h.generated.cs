using System;
using sk_codec_t = System.IntPtr;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_codec_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_codec_destroy (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_destroy));

	internal virtual GfxEncodedImageFormat sk_codec_get_encoded_format (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_encoded_format));

	internal virtual Int32 sk_codec_get_frame_count (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_frame_count));

	internal virtual void sk_codec_get_frame_info (sk_codec_t codec, GfxCodecFrameInfo* frameInfo) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_frame_info));

	internal virtual bool sk_codec_get_frame_info_for_index (sk_codec_t codec, Int32 index, GfxCodecFrameInfo* frameInfo) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_frame_info_for_index));

	internal virtual void sk_codec_get_info (sk_codec_t codec, GfxImageInfoNative* info) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_info));

	internal virtual GfxEncodedOrigin sk_codec_get_origin (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_origin));

	internal virtual GfxCodecResult sk_codec_get_pixels (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_pixels));

	internal virtual Int32 sk_codec_get_repetition_count (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_repetition_count));

	internal virtual void sk_codec_get_scaled_dimensions (sk_codec_t codec, Single desiredScale, GfxSizeI* dimensions) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_scaled_dimensions));

	internal virtual GfxCodecScanlineOrder sk_codec_get_scanline_order (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_scanline_order));

	internal virtual Int32 sk_codec_get_scanlines (sk_codec_t codec, void* dst, Int32 countLines, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_scanlines));

	internal virtual bool sk_codec_get_valid_subset (sk_codec_t codec, GfxRectI* desiredSubset) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_get_valid_subset));

	internal virtual GfxCodecResult sk_codec_incremental_decode (sk_codec_t codec, Int32* rowsDecoded) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_incremental_decode));

	internal virtual IntPtr sk_codec_min_buffered_bytes_needed () =>
		throw NativeBackend.NotSupported (nameof (sk_codec_min_buffered_bytes_needed));

	internal virtual sk_codec_t sk_codec_new_from_data (sk_data_t data) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_new_from_data));

	internal virtual sk_codec_t sk_codec_new_from_stream (sk_stream_t stream, GfxCodecResult* result) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_new_from_stream));

	internal virtual Int32 sk_codec_next_scanline (sk_codec_t codec) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_next_scanline));

	internal virtual Int32 sk_codec_output_scanline (sk_codec_t codec, Int32 inputScanline) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_output_scanline));

	internal virtual bool sk_codec_skip_scanlines (sk_codec_t codec, Int32 countLines) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_skip_scanlines));

	internal virtual GfxCodecResult sk_codec_start_incremental_decode (sk_codec_t codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_start_incremental_decode));

	internal virtual GfxCodecResult sk_codec_start_scanline_decode (sk_codec_t codec, GfxImageInfoNative* info, GfxCodecOptionsInternal* options) =>
		throw NativeBackend.NotSupported (nameof (sk_codec_start_scanline_decode));
}
