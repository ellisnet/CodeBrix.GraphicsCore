#nullable enable
using System;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Provides methods for encoding images and animated sequences to the WebP format.</summary>
/// <remarks><![CDATA[
/// ## Remarks
///
/// `GfxWebpEncoder` provides static methods for encoding a single <xref:CodeBrix.GraphicsCore.Skia.GfxPixmap> to WebP data, as well as encoding multi-frame animated WebP sequences from a span of <xref:CodeBrix.GraphicsCore.Skia.GfxWebpEncoderFrame> values.
///
/// Encoding options such as quality and compression method are specified via <xref:CodeBrix.GraphicsCore.Skia.GfxWebpEncoderOptions>.
///
/// ## Examples
///
/// Encoding a bitmap to a WebP file:
///
/// ```csharp
/// using var bitmap = new GfxBitmap(200, 200);
/// using var canvas = new GfxCanvas(bitmap);
/// canvas.DrawColor(GfxColors.CornflowerBlue);
///
/// using var pixmap = bitmap.PeekPixels();
/// using var data = GfxWebpEncoder.Encode(pixmap, GfxWebpEncoderOptions.Default);
/// File.WriteAllBytes("output.webp", data.ToArray());
/// ```
/// ]]></remarks>
public static unsafe class GfxWebpEncoder
{
	// single-frame encoding

	/// <summary>Encodes the specified pixel data to WebP format and writes the result to the specified stream.</summary>
	/// <param name="dst">The stream to which the encoded WebP data is written.</param>
	/// <param name="src">The pixel data to encode.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns><see langword="true" /> if encoding succeeded; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public static bool Encode (GfxWStream dst, GfxPixmap src, GfxWebpEncoderOptions options)
	{
		_ = dst ?? throw new ArgumentNullException (nameof (dst));
		_ = src ?? throw new ArgumentNullException (nameof (src));

		var result = SkiaApi.sk_webpencoder_encode (dst.Handle, src.Handle, &options);
		GC.KeepAlive (dst);
		GC.KeepAlive (src);
		return result;
	}

	/// <summary>Encodes the specified pixel data to WebP format and writes the result to the specified managed stream.</summary>
	/// <param name="dst">The managed stream to which the encoded WebP data is written.</param>
	/// <param name="src">The pixel data to encode.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns><see langword="true" /> if encoding succeeded; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public static bool Encode (Stream dst, GfxPixmap src, GfxWebpEncoderOptions options)
	{
		_ = dst ?? throw new ArgumentNullException (nameof (dst));
		_ = src ?? throw new ArgumentNullException (nameof (src));

		using var wrapped = new GfxManagedWStream (dst);
		return Encode (wrapped, src, options);
	}

	/// <summary>Encodes the specified pixel data to the WebP format and returns the result as <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />.</summary>
	/// <param name="src">The pixel data to encode.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> containing the encoded WebP data, or <see langword="null" /> if encoding failed.</returns>
	/// <remarks></remarks>
	public static GfxData? Encode (GfxPixmap src, GfxWebpEncoderOptions options)
	{
		_ = src ?? throw new ArgumentNullException (nameof (src));

		using var stream = new GfxDynamicMemoryWStream ();
		var result = Encode (stream, src, options);
		return result ? stream.DetachAsData () : null;
	}

	// animated encoding

	/// <summary>Encodes the specified frames as an animated WebP and writes the result to the specified stream.</summary>
	/// <param name="dst">The stream to which the encoded animated WebP data is written.</param>
	/// <param name="frames">A read-only span of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWebpEncoderFrame" /> values describing each frame of the animation.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns><see langword="true" /> if encoding succeeded; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool EncodeAnimated (GfxWStream dst, ReadOnlySpan<GfxWebpEncoderFrame> frames, GfxWebpEncoderOptions options)
	{
		_ = dst ?? throw new ArgumentNullException (nameof (dst));

		using var nativeFrames = Utils.RentArray<GfxWebpEncoderFrameNative> (frames.Length);
		for (var i = 0; i < frames.Length; i++) {
			var pixmap = frames[i].Pixmap ?? throw new ArgumentNullException ($"frames[{i}].Pixmap");
			nativeFrames.Span[i] = new GfxWebpEncoderFrameNative {
				pixmap = pixmap.Handle,
				duration = (int)frames[i].Duration.TotalMilliseconds,
			};
		}

		fixed (GfxWebpEncoderFrameNative* f = nativeFrames.Span) {
			var result = SkiaApi.sk_webpencoder_encode_animated (dst.Handle, f, frames.Length, &options);
			GC.KeepAlive (dst);
			return result;
		}
	}

	/// <summary>Encodes the specified frames as an animated WebP and writes the result to the specified managed stream.</summary>
	/// <param name="dst">The managed stream to which the encoded animated WebP data is written.</param>
	/// <param name="frames">A read-only span of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWebpEncoderFrame" /> values describing each frame of the animation.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns><see langword="true" /> if encoding succeeded; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool EncodeAnimated (Stream dst, ReadOnlySpan<GfxWebpEncoderFrame> frames, GfxWebpEncoderOptions options)
	{
		_ = dst ?? throw new ArgumentNullException (nameof (dst));

		using var wrapped = new GfxManagedWStream (dst);
		return EncodeAnimated (wrapped, frames, options);
	}

	/// <summary>Encodes the specified frames as an animated WebP and returns the result as <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />.</summary>
	/// <param name="frames">A read-only span of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWebpEncoderFrame" /> values describing each frame of the animation.</param>
	/// <param name="options">The WebP encoder options, such as quality and compression method.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> containing the encoded animated WebP data, or <see langword="null" /> if encoding failed.</returns>
	/// <remarks />
	public static GfxData? EncodeAnimated (ReadOnlySpan<GfxWebpEncoderFrame> frames, GfxWebpEncoderOptions options)
	{
		using var stream = new GfxDynamicMemoryWStream ();
		var result = EncodeAnimated (stream, frames, options);
		return result ? stream.DetachAsData () : null;
	}
}
