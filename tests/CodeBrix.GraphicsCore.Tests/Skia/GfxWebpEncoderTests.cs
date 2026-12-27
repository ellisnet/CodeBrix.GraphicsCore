using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxWebpEncoderTests : GfxTest
{
	private static GfxBitmap CreateColorBitmap(GfxColor color, int width = 40, int height = 40)
	{
		var bmp = new GfxBitmap(width, height);
		bmp.Erase(color);
		return bmp;
	}

	[Fact]
	public void encode_animated_webp_returns_data()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Blue);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(100)),
			new(pix2, TimeSpan.FromMilliseconds(200)),
		];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);

		//Assert
		data.Should().NotBeNull();
		(data.Size > 0).Should().BeTrue();
	}

	[Fact]
	public void encode_animated_webp_to_stream()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Green);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(100)),
			new(pix2, TimeSpan.FromMilliseconds(200)),
		];

		using var stream = new MemoryStream();
		//Act
		var result = GfxWebpEncoder.EncodeAnimated(stream, frames, GfxWebpEncoderOptions.Default);

		//Assert
		result.Should().BeTrue();
		(stream.Length > 0).Should().BeTrue();
	}

	[Fact]
	public void encode_animated_webp_with_w_stream()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Blue);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(100)),
			new(pix2, TimeSpan.FromMilliseconds(200)),
		];

		using var wstream = new GfxDynamicMemoryWStream();
		//Act
		var result = GfxWebpEncoder.EncodeAnimated(wstream, frames, GfxWebpEncoderOptions.Default);

		//Act + Assert
		result.Should().BeTrue();

		using var data = wstream.DetachAsData();
		data.Should().NotBeNull();
		(data.Size > 0).Should().BeTrue();
	}

	[Fact]
	public void encode_animated_webp_round_trip()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Blue);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(150)),
			new(pix2, TimeSpan.FromMilliseconds(250)),
		];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
		(codec.FrameCount >= 2).Should().BeTrue($"Expected at least 2 frames, got {codec.FrameCount}");

		var frameInfo = codec.FrameInfo;
		(frameInfo.Length >= 2).Should().BeTrue($"Expected at least 2 frame infos, got {frameInfo.Length}");
		frameInfo[0].Duration.Should().Be(150);
		frameInfo[1].Duration.Should().Be(250);
	}

	[Fact]
	public void encode_animated_webp_with_lossless_compression()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Green);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(100)),
			new(pix2, TimeSpan.FromMilliseconds(100)),
		];

		var options = new GfxWebpEncoderOptions(GfxWebpEncoderCompression.Lossless, 75);
		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, options);

		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
		(codec.FrameCount >= 2).Should().BeTrue($"Expected at least 2 frames, got {codec.FrameCount}");
	}

	[Fact]
	public void encode_animated_webp_with_null_w_stream_throws()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		using var pix = bmp.PeekPixels();

		//Act
		GfxWebpEncoderFrame[] frames = [new(pix, TimeSpan.FromMilliseconds(100))];

		//Assert
		FluentActions.Invoking(() =>
			GfxWebpEncoder.EncodeAnimated((GfxWStream)null!, frames, GfxWebpEncoderOptions.Default)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void encode_animated_webp_with_null_stream_throws()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		using var pix = bmp.PeekPixels();

		//Act
		GfxWebpEncoderFrame[] frames = [new(pix, TimeSpan.FromMilliseconds(100))];

		//Assert
		FluentActions.Invoking(() =>
			GfxWebpEncoder.EncodeAnimated((Stream)null!, frames, GfxWebpEncoderOptions.Default)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void encode_animated_webp_frame_with_null_pixmap_throws()
		=> FluentActions.Invoking(() =>
			new GfxWebpEncoderFrame((GfxPixmap)null!, TimeSpan.FromMilliseconds(100))).Should().ThrowExactly<ArgumentNullException>();

	[Fact]
	public void encode_animated_webp_single_frame()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		using var pix = bmp.PeekPixels();

		GfxWebpEncoderFrame[] frames = [new(pix, TimeSpan.FromMilliseconds(500))];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
	}

	[Fact]
	public void encode_animated_webp_frame_duration_preserved()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		using var pix = bmp.PeekPixels();

		//Act
		var frame = new GfxWebpEncoderFrame(pix, TimeSpan.FromMilliseconds(300));
		//Assert
		frame.Duration.Should().Be(TimeSpan.FromMilliseconds(300));
		frame.Pixmap.Should().BeSameAs(pix);
	}

	[Fact]
	public void encode_animated_webp_preserves_image_dimensions()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Blue);
		using var pix1 = bmp1.PeekPixels();
		using var pix2 = bmp2.PeekPixels();

		GfxWebpEncoderFrame[] frames =
		[
			new(pix1, TimeSpan.FromMilliseconds(100)),
			new(pix2, TimeSpan.FromMilliseconds(100)),
		];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.Info.Width.Should().Be(bmp1.Width);
		codec.Info.Height.Should().Be(bmp1.Height);
	}

	// Single-frame encoding via GfxWebpEncoder

	[Fact]
	public void encode_single_frame_returns_data()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Green);
		using var pix = bmp.PeekPixels();

		//Act
		var data = GfxWebpEncoder.Encode(pix, GfxWebpEncoderOptions.Default);

		//Act + Assert
		data.Should().NotBeNull();
		(data.Size > 0).Should().BeTrue();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
	}

	[Fact]
	public void encode_single_frame_to_stream()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Blue);
		using var pix = bmp.PeekPixels();

		using var stream = new MemoryStream();
		//Act
		var result = GfxWebpEncoder.Encode(stream, pix, GfxWebpEncoderOptions.Default);

		//Assert
		result.Should().BeTrue();
		(stream.Length > 0).Should().BeTrue();
	}

	[Fact]
	public void encode_single_frame_with_w_stream()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		using var pix = bmp.PeekPixels();

		using var wstream = new GfxDynamicMemoryWStream();
		//Act
		var result = GfxWebpEncoder.Encode(wstream, pix, GfxWebpEncoderOptions.Default);

		//Act + Assert
		result.Should().BeTrue();

		using var data = wstream.DetachAsData();
		data.Should().NotBeNull();
		(data.Size > 0).Should().BeTrue();
	}

	[Fact]
	public void encode_single_frame_with_null_pixmap_throws()
		=> FluentActions.Invoking(() =>
			GfxWebpEncoder.Encode((GfxPixmap)null!, GfxWebpEncoderOptions.Default)).Should().ThrowExactly<ArgumentNullException>();

	[Fact]
	public void encode_single_frame_with_null_w_stream_throws()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		//Act
		using var pix = bmp.PeekPixels();

		//Assert
		FluentActions.Invoking(() =>
			GfxWebpEncoder.Encode((GfxWStream)null!, pix, GfxWebpEncoderOptions.Default)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void encode_single_frame_with_null_stream_throws()
	{
		//Arrange
		using var bmp = CreateColorBitmap(GfxColors.Red);
		//Act
		using var pix = bmp.PeekPixels();

		//Assert
		FluentActions.Invoking(() =>
			GfxWebpEncoder.Encode((Stream)null!, pix, GfxWebpEncoderOptions.Default)).Should().ThrowExactly<ArgumentNullException>();
	}

	// GfxWebpEncoderFrame constructor overloads

	[Fact]
	public void frame_from_bitmap_encodes()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Red);
		using var bmp2 = CreateColorBitmap(GfxColors.Blue);

		GfxWebpEncoderFrame[] frames =
		[
			new(bmp1, TimeSpan.FromMilliseconds(100)),
			new(bmp2, TimeSpan.FromMilliseconds(200)),
		];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
		(codec.FrameCount >= 2).Should().BeTrue();
	}

	[Fact]
	public void frame_from_image_encodes()
	{
		//Arrange
		using var bmp1 = CreateColorBitmap(GfxColors.Green);
		using var bmp2 = CreateColorBitmap(GfxColors.Yellow);
		using var img1 = GfxImage.FromBitmap(bmp1);
		using var img2 = GfxImage.FromBitmap(bmp2);

		GfxWebpEncoderFrame[] frames =
		[
			new(img1, TimeSpan.FromMilliseconds(150)),
			new(img2, TimeSpan.FromMilliseconds(250)),
		];

		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, GfxWebpEncoderOptions.Default);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
		(codec.FrameCount >= 2).Should().BeTrue();
	}

	[Fact]
	public void frame_from_null_bitmap_throws()
		=> FluentActions.Invoking(() =>
			new GfxWebpEncoderFrame((GfxBitmap)null!, TimeSpan.FromMilliseconds(100))).Should().ThrowExactly<ArgumentNullException>();

	[Fact]
	public void frame_from_null_image_throws()
		=> FluentActions.Invoking(() =>
			new GfxWebpEncoderFrame((GfxImage)null!, TimeSpan.FromMilliseconds(100))).Should().ThrowExactly<ArgumentNullException>();

	// Full round-trip: encode → decode → validate pixels and durations

	[Fact]
	public void full_round_trip_validates_pixels_and_durations()
	{
		//Arrange
		var size = 40;
		GfxColor[] colors = [GfxColors.Red, GfxColors.Green, GfxColors.Blue];
		int[] durationsMs = [100, 200, 300];

		// encode
		var srcBitmaps = new GfxBitmap[colors.Length];
		var frames = new GfxWebpEncoderFrame[colors.Length];
		for (var i = 0; i < colors.Length; i++)
		{
			srcBitmaps[i] = CreateColorBitmap(colors[i], size, size);
			frames[i] = new GfxWebpEncoderFrame(srcBitmaps[i], TimeSpan.FromMilliseconds(durationsMs[i]));
		}

		var options = new GfxWebpEncoderOptions(GfxWebpEncoderCompression.Lossless, 75);
		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, options);
		//Act + Assert
		data.Should().NotBeNull();

		// decode
		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
		codec.FrameCount.Should().Be(colors.Length);
		codec.Info.Width.Should().Be(size);
		codec.Info.Height.Should().Be(size);

		// validate each frame's duration and pixel content
		var frameInfos = codec.FrameInfo;
		frameInfos.Length.Should().Be(colors.Length);

		for (var i = 0; i < colors.Length; i++)
		{
			// duration
			frameInfos[i].Duration.Should().Be(durationsMs[i]);

			// decode frame pixels
			var info = new GfxImageInfo(size, size, GfxColorType.Rgba8888, GfxAlphaType.Premul);
			using var decoded = new GfxBitmap(info);
			var result = codec.GetPixels(info, decoded.GetPixels(), new GfxCodecOptions(i));
			result.Should().Be(GfxCodecResult.Success);

			// compare center pixel to expected color (lossless should be exact)
			var actual = decoded.GetPixel(size / 2, size / 2);
			actual.Red.Should().Be(colors[i].Red);
			actual.Green.Should().Be(colors[i].Green);
			actual.Blue.Should().Be(colors[i].Blue);
		}

		// cleanup source bitmaps
		foreach (var bmp in srcBitmaps)
			bmp.Dispose();
	}

	[Fact]
	public void lossy_round_trip_preserves_approximate_colors()
	{
		//Arrange
		var size = 40;
		GfxColor[] colors = [GfxColors.Red, GfxColors.Blue];
		int[] durationsMs = [150, 250];

		var frames = new GfxWebpEncoderFrame[colors.Length];
		var srcBitmaps = new GfxBitmap[colors.Length];
		for (var i = 0; i < colors.Length; i++)
		{
			srcBitmaps[i] = CreateColorBitmap(colors[i], size, size);
			frames[i] = new GfxWebpEncoderFrame(srcBitmaps[i], TimeSpan.FromMilliseconds(durationsMs[i]));
		}

		var options = new GfxWebpEncoderOptions(GfxWebpEncoderCompression.Lossy, 100);
		//Act
		var data = GfxWebpEncoder.EncodeAnimated(frames, options);
		//Act + Assert
		data.Should().NotBeNull();

		using var codec = GfxCodec.Create(data);
		codec.Should().NotBeNull();
		codec.FrameCount.Should().Be(colors.Length);

		var frameInfos = codec.FrameInfo;
		for (var i = 0; i < colors.Length; i++)
		{
			frameInfos[i].Duration.Should().Be(durationsMs[i]);

			var info = new GfxImageInfo(size, size, GfxColorType.Rgba8888, GfxAlphaType.Premul);
			using var decoded = new GfxBitmap(info);
			codec.GetPixels(info, decoded.GetPixels(), new GfxCodecOptions(i));

			// lossy at q100 should be close but not necessarily exact
			var actual = decoded.GetPixel(size / 2, size / 2);
			actual.Red.Should().BeInRange((byte)Math.Max(0, colors[i].Red - 10), (byte)Math.Min(255, colors[i].Red + 10));
			actual.Green.Should().BeInRange((byte)Math.Max(0, colors[i].Green - 10), (byte)Math.Min(255, colors[i].Green + 10));
			actual.Blue.Should().BeInRange((byte)Math.Max(0, colors[i].Blue - 10), (byte)Math.Min(255, colors[i].Blue + 10));
		}

		foreach (var bmp in srcBitmaps)
			bmp.Dispose();
	}
}
