using System;
using System.ComponentModel;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// TODO: `Create(...)` should have overloads that accept a GfxPngChunkReader
// TODO: missing the `QueryYuv8` and `GetYuv8Planes` members

/// <summary>An abstraction layer directly on top of an image codec.</summary>
/// <remarks />
public unsafe class GfxCodec : GfxObject, IGfxSkipObjectRegistration
{
	internal GfxCodec (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCodec" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCodec" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_codec_destroy (Handle);

	/// <summary>Gets the minimum number of bytes that must be buffered in stream input.</summary>
	/// <value>The minimum number of bytes that must be buffered.</value>
	/// <remarks />
	public static int MinBufferedBytesNeeded =>
		(int)SkiaApi.sk_codec_min_buffered_bytes_needed ();

	/// <summary>Gets the image information from the codec.</summary>
	/// <value>The image information.</value>
	/// <remarks />
	public GfxImageInfo Info {
		get {
			GfxImageInfoNative cinfo;
			SkiaApi.sk_codec_get_info (Handle, &cinfo);
			GC.KeepAlive (this);
			return GfxImageInfoNative.ToManaged (ref cinfo);
		}
	}

	/// <summary>Gets the image origin from the codec.</summary>
	/// <value>One of the enumeration values that specifies the image origin.</value>
	/// <remarks />
	public GfxEncodedOrigin EncodedOrigin {
		get {
			var result = SkiaApi.sk_codec_get_origin (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image encoding from the codec.</summary>
	/// <value>One of the enumeration values that specifies the image encoding format.</value>
	/// <remarks />
	public GfxEncodedImageFormat EncodedFormat {
		get {
			var result = SkiaApi.sk_codec_get_encoded_format (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Returns a size that approximately supports the desired scale factor.</summary>
	/// <param name="desiredScale">The desired scale factor.</param>
	/// <returns>Returns a supported size.</returns>
	/// <remarks>The codec may not be able to scale efficiently to the exact scale factor requested, so return a size that approximates that scale. Upscaling is not supported, so the original size will be returned.</remarks>
	public GfxSizeI GetScaledDimensions (float desiredScale)
	{
		GfxSizeI dimensions;
		SkiaApi.sk_codec_get_scaled_dimensions (Handle, desiredScale, &dimensions);
		GC.KeepAlive (this);
		return dimensions;
	}

	/// <summary>Modifies the specified subset to one that can decoded from this codec.</summary>
	/// <param name="desiredSubset">The desired subset of the original bounds, which may be modified to a subset which is supported.</param>
	/// <returns><see langword="true" /> if this codec supports decoding the desired subset; otherwise, <see langword="false" />. The final subset can be used with <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodecOptions.Subset" />.</returns>
	/// <remarks />
	public bool GetValidSubset (ref GfxRectI desiredSubset)
	{
		fixed (GfxRectI* ds = &desiredSubset) {
			var result = SkiaApi.sk_codec_get_valid_subset (Handle, ds);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image data from the codec using the current <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodec.Info" />.</summary>
	/// <value>The image data as a byte array.</value>
	/// <remarks />
	public byte[] Pixels {
		get {
			var result = GetPixels (out var pixels);
			if (result != GfxCodecResult.Success && result != GfxCodecResult.IncompleteInput) {
				throw new Exception (result.ToString ());
			}
			return pixels;
		}
	}

	// frames

	/// <summary>Gets the number of times to repeat, if this image is animated.</summary>
	/// <value>The number of times to repeat the animation.</value>
	/// <remarks><para>For infinite repetition of frames, this will be -1.</para><para>May require reading the stream to find the repetition count. As such, future decoding calls may require a rewind. For single-frame images, this will be 0.</para></remarks>
	public int RepetitionCount {
		get {
			var result = SkiaApi.sk_codec_get_repetition_count (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the number of frames in the encoded image.</summary>
	/// <value>The number of frames in the encoded image.</value>
	/// <remarks>May require reading through the stream to determine info about the frames. As such, future decoding calls may require a rewind. For single-frame images, this will be zero.</remarks>
	public int FrameCount {
		get {
			var result = SkiaApi.sk_codec_get_frame_count (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets information about the frames in the encoded image.</summary>
	/// <value>An array of frame information for all frames in the encoded image.</value>
	/// <remarks>May require reading through the stream to determine info about the frames. As such, future decoding calls may require a rewind. For single-frame images, this will be an empty array.</remarks>
	public GfxCodecFrameInfo[] FrameInfo {
		get {
			var length = SkiaApi.sk_codec_get_frame_count (Handle);
			var info = new GfxCodecFrameInfo[length];
			fixed (GfxCodecFrameInfo* i = info) {
				SkiaApi.sk_codec_get_frame_info (Handle, i);
			}
			GC.KeepAlive (this);
			return info;
		}
	}

	/// <summary>Gets information about a specific frame in the encoded image.</summary>
	/// <param name="index">The index of the frame to retrieve.</param>
	/// <param name="frameInfo">The information about the frame.</param>
	/// <returns><see langword="true" /> if the frame was successfully read; otherwise, <see langword="false" />.</returns>
	/// <remarks>May require reading through the stream to determine info about the frames. As such, future decoding calls may require a rewind.</remarks>
	public bool GetFrameInfo (int index, out GfxCodecFrameInfo frameInfo)
	{
		fixed (GfxCodecFrameInfo* f = &frameInfo) {
			var result = SkiaApi.sk_codec_get_frame_info_for_index (Handle, index, f);
			GC.KeepAlive (this);
			return result;
		}
	}

	// pixels

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="pixels">The memory block with the decoded bitmap.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks />
	public GfxCodecResult GetPixels (out byte[] pixels) =>
		GetPixels (Info, out pixels);

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="info">The description of the desired output format expected by the caller.</param>
	/// <param name="pixels">The memory block with the decoded bitmap.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The specified <xref:CodeBrix.GraphicsCore.Skia.GfxImageInfo>, can either be
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, or a new instance with a different
	/// configuration - which the codec may choose to ignore.
	///
	/// If the specified size is different from the size from
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, then the codec will attempt to scale the
	/// resulting bitmap. If the codec cannot perform this scale, this method will
	/// return <xref:CodeBrix.GraphicsCore.Skia.GfxCodecResult.InvalidScale>.
	/// ]]></format></remarks>
	public GfxCodecResult GetPixels (GfxImageInfo info, out byte[] pixels)
	{
		pixels = new byte[info.BytesSize];
		return GetPixels (info, pixels);
	}

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="info">The description of the desired output format expected by the caller.</param>
	/// <param name="pixels">The memory block to hold the decoded bitmap, with a length of at least <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.BytesSize" />.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The specified <xref:CodeBrix.GraphicsCore.Skia.GfxImageInfo>, can either be
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, or a new instance with a different
	/// configuration - which the codec may choose to ignore.
	///
	/// If the specified size is different from the size from
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, then the codec will attempt to scale the
	/// resulting bitmap. If the codec cannot perform this scale, this method will
	/// return <xref:CodeBrix.GraphicsCore.Skia.GfxCodecResult.InvalidScale>.
	/// ]]></format></remarks>
	public GfxCodecResult GetPixels (GfxImageInfo info, byte[] pixels)
	{
		if (pixels == null)
			throw new ArgumentNullException (nameof (pixels));

		fixed (byte* p = pixels) {
			return GetPixels (info, (IntPtr)p, info.RowBytes, GfxCodecOptions.Default);
		}
	}

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="info">The description of the desired output format expected by the caller.</param>
	/// <param name="pixels">The memory block to hold the decoded bitmap, with a total size of at least <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.BytesSize" />.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The specified <xref:CodeBrix.GraphicsCore.Skia.GfxImageInfo>, can either be
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, or a new instance with a different
	/// configuration - which the codec may choose to ignore.
	///
	/// If the specified size is different from the size from
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, then the codec will attempt to scale the
	/// resulting bitmap. If the codec cannot perform this scale, this method will
	/// return <xref:CodeBrix.GraphicsCore.Skia.GfxCodecResult.InvalidScale>.
	/// ]]></format></remarks>
	public GfxCodecResult GetPixels (GfxImageInfo info, IntPtr pixels) =>
		GetPixels (info, pixels, info.RowBytes, GfxCodecOptions.Default);

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="info">The description of the desired output format expected by the caller.</param>
	/// <param name="pixels">The memory block to hold the decoded bitmap, with a total size of at least <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.BytesSize" />.</param>
	/// <param name="options">The bitmap decoding options.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The specified <xref:CodeBrix.GraphicsCore.Skia.GfxImageInfo>, can either be
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, or a new instance with a different
	/// configuration - which the codec may choose to ignore.
	///
	/// If the specified size is different from the size from
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, then the codec will attempt to scale the
	/// resulting bitmap. If the codec cannot perform this scale, this method will
	/// return <xref:CodeBrix.GraphicsCore.Skia.GfxCodecResult.InvalidScale>.
	/// ]]></format></remarks>
	public GfxCodecResult GetPixels (GfxImageInfo info, IntPtr pixels, GfxCodecOptions options) =>
		GetPixels (info, pixels, info.RowBytes, options);

	/// <summary>Decode the bitmap into the specified memory block.</summary>
	/// <param name="info">The description of the desired output format expected by the caller.</param>
	/// <param name="pixels">The memory block to hold the decoded bitmap, with a total size of at least <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.BytesSize" />.</param>
	/// <param name="rowBytes">The number of bytes in a row, typically <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.RowBytes" />.</param>
	/// <param name="options">The bitmap decoding options.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The specified <xref:CodeBrix.GraphicsCore.Skia.GfxImageInfo>, can either be
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, or a new instance with a different
	/// configuration - which the codec may choose to ignore.
	///
	/// If the specified size is different from the size from
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCodec.Info>, then the codec will attempt to scale the
	/// resulting bitmap. If the codec cannot perform this scale, this method will
	/// return <xref:CodeBrix.GraphicsCore.Skia.GfxCodecResult.InvalidScale>.
	/// ]]></format></remarks>
	public GfxCodecResult GetPixels (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxCodecOptions options)
	{
		if (pixels == IntPtr.Zero)
			throw new ArgumentNullException (nameof (pixels));

		var nInfo = GfxImageInfoNative.FromManaged (ref info);
		var nOptions = new GfxCodecOptionsInternal {
			fZeroInitialized = options.ZeroInitialized,
			fSubset = null,
			fFrameIndex = options.FrameIndex,
			fPriorFrame = options.PriorFrame,
		};
		var subset = default (GfxRectI);
		if (options.HasSubset) {
			subset = options.Subset.Value;
			nOptions.fSubset = &subset;
		}
		var result = SkiaApi.sk_codec_get_pixels (Handle, &nInfo, (void*)pixels, (IntPtr)rowBytes, &nOptions);
		GC.KeepAlive (this);
		return result;
	}

	// incremental (start)

	/// <summary>Prepare for an incremental decode with the specified options.</summary>
	/// <param name="info">The image information of the destination. If the dimensions do not match those of <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodec.Info" />, this implies a scale.</param>
	/// <param name="pixels">The memory to write to. Needs to be large enough to hold the subset, if present, or the full image.</param>
	/// <param name="rowBytes">The stride of the memory to write to.</param>
	/// <param name="options">The decoding options, including if memory is zero initialized and whether to decode a subset.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks />
	public GfxCodecResult StartIncrementalDecode (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxCodecOptions options)
	{
		if (pixels == IntPtr.Zero)
			throw new ArgumentNullException (nameof (pixels));

		var nInfo = GfxImageInfoNative.FromManaged (ref info);
		var nOptions = new GfxCodecOptionsInternal {
			fZeroInitialized = options.ZeroInitialized,
			fSubset = null,
			fFrameIndex = options.FrameIndex,
			fPriorFrame = options.PriorFrame,
		};
		var subset = default (GfxRectI);
		if (options.HasSubset) {
			subset = options.Subset.Value;
			nOptions.fSubset = &subset;
		}

		var result = SkiaApi.sk_codec_start_incremental_decode (Handle, &nInfo, (void*)pixels, (IntPtr)rowBytes, &nOptions);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Prepare for an incremental decode with the specified options.</summary>
	/// <param name="info">The image information of the destination. If the dimensions do not match those of <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodec.Info" />, this implies a scale.</param>
	/// <param name="pixels">The memory to write to. Needs to be large enough to hold the subset, if present, or the full image.</param>
	/// <param name="rowBytes">The stride of the memory to write to.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks />
	public GfxCodecResult StartIncrementalDecode (GfxImageInfo info, IntPtr pixels, int rowBytes)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var result = SkiaApi.sk_codec_start_incremental_decode (Handle, &cinfo, (void*)pixels, (IntPtr)rowBytes, null);
		GC.KeepAlive (this);
		return result;
	}

	// incremental (step)

	/// <summary>Start or continue the incremental decode.</summary>
	/// <param name="rowsDecoded">The total number of lines initialized. Only meaningful if this method returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.IncompleteInput" />.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> if all lines requested in <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCodec.StartIncrementalDecode(CodeBrix.GraphicsCore.Skia.GfxImageInfo,System.IntPtr,System.Int32)" /> have been completely decoded. <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.IncompleteInput" /> otherwise.</returns>
	/// <remarks>Unlike <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCodec.GetPixels(System.Byte[]@)" />, this does not do any filling. This is left up to the caller, since they may be skipping lines or continuing the decode later.</remarks>
	public GfxCodecResult IncrementalDecode (out int rowsDecoded)
	{
		fixed (int* r = &rowsDecoded) {
			var result = SkiaApi.sk_codec_incremental_decode (Handle, r);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Start or continue the incremental decode.</summary>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> if all lines requested in <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCodec.StartIncrementalDecode(CodeBrix.GraphicsCore.Skia.GfxImageInfo,System.IntPtr,System.Int32)" /> have been completely decoded. <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.IncompleteInput" /> otherwise.</returns>
	/// <remarks>Unlike <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCodec.GetPixels(System.Byte[]@)" />, this does not do any filling. This is left up to the caller, since they may be skipping lines or continuing the decode later.</remarks>
	public GfxCodecResult IncrementalDecode ()
	{
		var result = SkiaApi.sk_codec_incremental_decode (Handle, null);
		GC.KeepAlive (this);
		return result;
	}

	// scanline (start)

	/// <summary>Prepare for a scanline decode with the specified options.</summary>
	/// <param name="info">The image information of the destination. If the dimensions do not match those of <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodec.Info" />, this implies a scale.</param>
	/// <param name="options">The decoding options, including if memory is zero initialized and whether to decode a subset.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks>Not all codecs support this.</remarks>
	public GfxCodecResult StartScanlineDecode (GfxImageInfo info, GfxCodecOptions options)
	{
		var nInfo = GfxImageInfoNative.FromManaged (ref info);
		var nOptions = new GfxCodecOptionsInternal {
			fZeroInitialized = options.ZeroInitialized,
			fSubset = null,
			fFrameIndex = options.FrameIndex,
			fPriorFrame = options.PriorFrame,
		};
		var subset = default (GfxRectI);
		if (options.HasSubset) {
			subset = options.Subset.Value;
			nOptions.fSubset = &subset;
		}

		var result = SkiaApi.sk_codec_start_scanline_decode (Handle, &nInfo, &nOptions);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Prepare for a scanline decode.</summary>
	/// <param name="info">The image information of the destination. If the dimensions do not match those of <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCodec.Info" />, this implies a scale.</param>
	/// <returns>Returns <see cref="F:CodeBrix.GraphicsCore.Skia.GfxCodecResult.Success" /> on success, or another value explaining the type of failure.</returns>
	/// <remarks>Not all codecs support this.</remarks>
	public GfxCodecResult StartScanlineDecode (GfxImageInfo info)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var result = SkiaApi.sk_codec_start_scanline_decode (Handle, &cinfo, null);
		GC.KeepAlive (this);
		return result;
	}

	// scanline (step)

	/// <summary>Writes the next set of scanlines into the destination.</summary>
	/// <param name="dst">The memory location to store the scanlines.</param>
	/// <param name="countLines">The number of lines to write.</param>
	/// <param name="rowBytes">The number of bytes per row.</param>
	/// <returns>Returns the number of lines successfully decoded.</returns>
	/// <remarks>If number of lines successfully decoded is less than <paramref name="countLines" />, this will fill the remaining lines with a default value.</remarks>
	public int GetScanlines (IntPtr dst, int countLines, int rowBytes)
	{
		if (dst == IntPtr.Zero)
			throw new ArgumentNullException (nameof (dst));

		var result = SkiaApi.sk_codec_get_scanlines (Handle, (void*)dst, countLines, (IntPtr)rowBytes);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Skip the specified number of scanlines.</summary>
	/// <param name="countLines">The number of scanlines to skip.</param>
	/// <returns>Returns <see langword="true" /> if the scanlines were successfully skipped, otherwise <see langword="false" /> on failure (incomplete input, the number of lines is less than zero, read all the lines).</returns>
	/// <remarks />
	public bool SkipScanlines (int countLines)
	{
		var result = SkiaApi.sk_codec_skip_scanlines (Handle, countLines);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Gets the order in which scanlines will be returned by the scanline decoder.</summary>
	/// <value>One of the enumeration values that specifies the scanline order.</value>
	/// <remarks />
	public GfxCodecScanlineOrder ScanlineOrder {
		get {
			var result = SkiaApi.sk_codec_get_scanline_order (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the y-coordinate of the next row to be returned by the scanline decoder.</summary>
	/// <value>The y-coordinate of the next row to be returned.</value>
	/// <remarks />
	public int NextScanline {
		get {
			var result = SkiaApi.sk_codec_next_scanline (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Returns the output y-coordinate of the row that corresponds to an input y-coordinate.</summary>
	/// <param name="inputScanline">The scanline that is located in the encoded data.</param>
	/// <returns>Returns the output y-coordinate of the row.</returns>
	/// <remarks>This will equal <paramref name="inputScanline" />, except in the case of strangely encoded image types (bottom-up BMPs, interlaced GIFs).</remarks>
	public int GetOutputScanline (int inputScanline)
	{
		var result = SkiaApi.sk_codec_output_scanline (Handle, inputScanline);
		GC.KeepAlive (this);
		return result;
	}

	// create (streams)

	/// <summary>Creates a codec from the specified file.</summary>
	/// <param name="filename">The path to an encoded image on the file system.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks />
	public static GfxCodec Create (string filename) =>
		Create (filename, out var result);

	/// <summary>Creates a codec from the specified file.</summary>
	/// <param name="filename">The path to an encoded image on the file system.</param>
	/// <param name="result">The result of the creation operation.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks />
	public static GfxCodec Create (string filename, out GfxCodecResult result)
	{
		var stream = GfxFileStream.OpenStream (filename);
		if (stream == null) {
			result = GfxCodecResult.InternalError;
			return null;
		}

		return Create (stream, out result);
	}

	/// <summary>Creates a codec from the specified stream.</summary>
	/// <param name="stream">The stream to use when creating the codec.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks>If <see langword="null" /> is returned, the stream is deleted immediately. Otherwise, the codec takes ownership of it, and will delete it when done with it.</remarks>
	public static GfxCodec Create (Stream stream) =>
		Create (stream, out var result);

	/// <summary>Creates a codec from the specified stream.</summary>
	/// <param name="stream">The stream to use when creating the codec.</param>
	/// <param name="result">The result of the creation operation.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks>If <see langword="null" /> is returned, the stream is deleted immediately. Otherwise, the codec takes ownership of it, and will delete it when done with it.</remarks>
	public static GfxCodec Create (Stream stream, out GfxCodecResult result) =>
		Create (WrapManagedStream (stream), out result);

	/// <summary>Creates a codec from the specified stream.</summary>
	/// <param name="stream">The stream to use when creating the codec.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks>If <see langword="null" /> is returned, the stream is deleted immediately. Otherwise, the codec takes ownership of it, and will delete it when done with it.</remarks>
	public static GfxCodec Create (GfxStream stream) =>
		Create (stream, out var result);

	/// <summary>Creates a codec from the specified stream.</summary>
	/// <param name="stream">The stream to use when creating the codec.</param>
	/// <param name="result">The result of the creation operation.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks>If <see langword="null" /> is returned, the stream is deleted immediately. Otherwise, the codec takes ownership of it, and will delete it when done with it.</remarks>
	public static GfxCodec Create (GfxStream stream, out GfxCodecResult result)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));
		if (stream is GfxFileStream filestream && !filestream.IsValid)
			throw new ArgumentException ("File stream was not valid.", nameof(stream));

		if (IsIcon (stream))
			stream = Copy (stream);

		fixed (GfxCodecResult* r = &result) {
			var codec = GetObject (SkiaApi.sk_codec_new_from_stream (stream.Handle, r));
			stream.RevokeOwnership (codec);
			return codec;
		}
	}

	// Skia copies an icon or a cursor out of its stream with the length the stream claims, and goes on without the copy when
	// fewer bytes come: the file was cut short, or a read failed. That ends the process. SkiaSharp has that fault too. A copy
	// made here has the length it claims. The signature is the one Skia looks for (SkIcoCodec::IsIco).
	private static bool IsIcon (GfxStream stream)
	{
		// Without a length Skia reads to the end, and takes what there is.
		if (!stream.HasLength)
			return false;

		var start = new byte[4];
		fixed (byte* s = start) {
			if (stream.Peek ((IntPtr)s, start.Length) > 0)
				return IsIconSignature (start);
		}

		// A file does not peek. Skia reads and goes back as well then, and does without the picture when that fails.
		var position = stream.HasPosition ? stream.Position : 0;
		var isIcon = stream.Read (start, start.Length) == start.Length && IsIconSignature (start);
		if (!stream.HasPosition || !stream.Seek (position))
			stream.Rewind ();
		return isIcon;
	}

	private static bool IsIconSignature (byte[] start) =>
		start[0] == 0 && start[1] == 0 && (start[2] == 1 || start[2] == 2) && start[3] == 0;

	private static GfxMemoryStream Copy (GfxStream stream)
	{
		using var copy = new GfxDynamicMemoryWStream ();
		var buffer = new byte[16384];
		for (int count; (count = stream.Read (buffer, buffer.Length)) > 0;)
			copy.Write (buffer, count);

		// Skia is done with the stream as early.
		stream.DisposeInternal ();
		using var data = copy.DetachAsData ();
		return new GfxMemoryStream (data);
	}

	// create (data)

	/// <summary>Creates a codec from the specified data.</summary>
	/// <param name="data">The data to use when creating the codec.</param>
	/// <returns>Returns the new instance of the codec, or <see langword="null" /> if there was an error.</returns>
	/// <remarks />
	public static GfxCodec Create (GfxData data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		var codec = GetObject (SkiaApi.sk_codec_new_from_data (data.Handle));
		GC.KeepAlive (data);
		return codec;
	}

	// utils

	internal static GfxStream WrapManagedStream (Stream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		// we will need a seekable stream, so buffer it if need be
		if (stream.CanSeek) {
			return new GfxManagedStream (stream, true);
		} else {
			return new GfxFrontBufferedManagedStream (stream, MinBufferedBytesNeeded, true);
		}
	}

	internal static GfxCodec GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxCodec (handle, true);
}
