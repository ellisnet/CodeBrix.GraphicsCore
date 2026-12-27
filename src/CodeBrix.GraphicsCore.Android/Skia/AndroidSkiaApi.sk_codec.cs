using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_codec_new_from_stream (IntPtr stream, GfxCodecResult* result)
	{
		S.SKCodec codec = S.SKCodec.Create (Stream (stream), out S.SKCodecResult found);
		if (result != null) *result = (GfxCodecResult)found;
		IntPtr handle = HandleTable.Own (codec);
		HandleTable.GiveTo (stream, handle);
		return handle;
	}

	internal override GfxEncodedImageFormat sk_codec_get_encoded_format (IntPtr codec) =>
		(GfxEncodedImageFormat)Codec (codec).EncodedFormat;

	internal override GfxEncodedOrigin sk_codec_get_origin (IntPtr codec) =>
		(GfxEncodedOrigin)Codec (codec).EncodedOrigin;

	internal override int sk_codec_get_frame_count (IntPtr codec) =>
		Codec (codec).FrameCount;

	internal override int sk_codec_get_repetition_count (IntPtr codec) =>
		Codec (codec).RepetitionCount;

	internal override void sk_codec_get_scaled_dimensions (IntPtr codec, float desiredScale, GfxSizeI* dimensions) =>
		*(S.SKSizeI*)dimensions = Codec (codec).GetScaledDimensions (desiredScale);

	internal override GfxCodecScanlineOrder sk_codec_get_scanline_order (IntPtr codec) =>
		(GfxCodecScanlineOrder)Codec (codec).ScanlineOrder;

	internal override int sk_codec_get_scanlines (IntPtr codec, void* dst, int countLines, IntPtr rowBytes) =>
		Codec (codec).GetScanlines ((IntPtr)dst, countLines, Size (rowBytes));

	internal override bool sk_codec_get_valid_subset (IntPtr codec, GfxRectI* desiredSubset) =>
		Codec (codec).GetValidSubset (ref *(S.SKRectI*)desiredSubset);

	internal override GfxCodecResult sk_codec_incremental_decode (IntPtr codec, int* rowsDecoded) =>
		(GfxCodecResult)Codec (codec).IncrementalDecode (out *rowsDecoded);

	internal override IntPtr sk_codec_min_buffered_bytes_needed () =>
		S.SKCodec.MinBufferedBytesNeeded;

	internal override int sk_codec_next_scanline (IntPtr codec) =>
		Codec (codec).NextScanline;

	internal override int sk_codec_output_scanline (IntPtr codec, int inputScanline) =>
		Codec (codec).GetOutputScanline (inputScanline);

	internal override bool sk_codec_skip_scanlines (IntPtr codec, int countLines) =>
		Codec (codec).SkipScanlines (countLines);

	internal override void sk_codec_get_frame_info (IntPtr codec, GfxCodecFrameInfo* frameInfo)
	{
		S.SKCodecFrameInfo[] frames = Codec (codec).FrameInfo;
		frames.CopyTo (new Span<S.SKCodecFrameInfo> (frameInfo, frames.Length));
	}

	internal override bool sk_codec_get_frame_info_for_index (IntPtr codec, int index, GfxCodecFrameInfo* frameInfo) =>
		Codec (codec).GetFrameInfo (index, out *(S.SKCodecFrameInfo*)frameInfo);

	internal override GfxCodecResult sk_codec_start_incremental_decode (IntPtr codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		(GfxCodecResult)Codec (codec).StartIncrementalDecode (ImageInfo (info), (IntPtr)pixels, Size (rowBytes), CodecOptions (options));

	internal override GfxCodecResult sk_codec_start_scanline_decode (IntPtr codec, GfxImageInfoNative* info, GfxCodecOptionsInternal* options) =>
		(GfxCodecResult)Codec (codec).StartScanlineDecode (ImageInfo (info), CodecOptions (options));

	internal override IntPtr sk_codec_new_from_data (IntPtr data) =>
		HandleTable.Own (S.SKCodec.Create (Data (data)));

	internal override void sk_codec_destroy (IntPtr codec) =>
		HandleTable.Release (codec);

	internal override void sk_codec_get_info (IntPtr codec, GfxImageInfoNative* info) =>
		Write (info, Codec (codec), static of => of.Info);

	internal override GfxCodecResult sk_codec_get_pixels (IntPtr codec, GfxImageInfoNative* info, void* pixels, IntPtr rowBytes, GfxCodecOptionsInternal* options) =>
		(GfxCodecResult)Codec (codec).GetPixels (ImageInfo (info), (IntPtr)pixels, Size (rowBytes), CodecOptions (options));

	/// <summary>The options of a decoding operation. SkiaSharp has no memory limit among them.</summary>
	private static S.SKCodecOptions CodecOptions (GfxCodecOptionsInternal* options, [CallerMemberName] string operation = null)
	{
		if (options == null) return S.SKCodecOptions.Default;
		if (options->fMaxDecodeMemory != IntPtr.Zero) throw NotOnAndroid.With ("a memory limit", operation);
		return new S.SKCodecOptions {
			ZeroInitialized = (S.SKZeroInitialized)options->fZeroInitialized,
			Subset = options->fSubset == null ? null : *(S.SKRectI*)options->fSubset,
			FrameIndex = options->fFrameIndex,
			PriorFrame = options->fPriorFrame,
		};
	}
}
