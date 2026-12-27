using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxPixmapTests : GfxTest
{
	[Fact]
	public void can_scale_pixels()
	{
		//Arrange
		var srcInfo = new GfxImageInfo(200, 200);
		var dstInfo = new GfxImageInfo(100, 100);

		var srcBmp = new GfxBitmap(srcInfo);
		var dstBmp = new GfxBitmap(dstInfo);

		//Act
		using (var canvas = new GfxCanvas(srcBmp))
		using (var paint = new GfxPaint { Color = GfxColors.Green })
		{
			canvas.Clear(GfxColors.Blue);
			canvas.DrawRect(new GfxRect(0, 0, 100, 200), paint);
		}

		//Act + Assert
		srcBmp.GetPixel(75, 75).Should().Be(GfxColors.Green);
		srcBmp.GetPixel(175, 175).Should().Be(GfxColors.Blue);

		var srcPix = srcBmp.PeekPixels();
		var dstPix = dstBmp.PeekPixels();

		srcPix.ScalePixels(dstPix, new GfxSamplingOptions(GfxCubicResampler.Mitchell)).Should().BeTrue();

		dstBmp.GetPixel(25, 25).Should().Be(GfxColors.Green);
		dstBmp.GetPixel(75, 75).Should().Be(GfxColors.Blue);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void read_pixel_succeeds()
	{
		//Arrange
		var info = new GfxImageInfo(10, 10);

		var ptr1 = Marshal.AllocCoTaskMem(info.BytesSize);
		var pix1 = new GfxPixmap(info, ptr1);

		var ptr2 = Marshal.AllocCoTaskMem(info.BytesSize);

		//Act
		var result = pix1.ReadPixels(info, ptr2, info.RowBytes);

		//Assert
		result.Should().BeTrue();
	}

	[Fact]
	public void with_methods_do_not_modify_source()
	{
		//Arrange
		var info = new GfxImageInfo(100, 30, GfxColorType.Rgb565, GfxAlphaType.Unpremul);
		//Act
		var pixmap = new GfxPixmap(info, (IntPtr)123);

		//Act + Assert
		pixmap.ColorType.Should().Be(GfxColorType.Rgb565);
		pixmap.GetPixels().Should().Be((IntPtr)123);

		var copy = pixmap.WithColorType(GfxColorType.Gray8);

		pixmap.ColorType.Should().Be(GfxColorType.Rgb565);
		pixmap.GetPixels().Should().Be((IntPtr)123);
		copy.ColorType.Should().Be(GfxColorType.Gray8);
		copy.GetPixels().Should().Be((IntPtr)123);
	}

	[Fact]
	public void read_pixel_copies_data()
	{
		//Act
		var info = new GfxImageInfo(10, 10);

		//Assert
		using (var bmp1 = new GfxBitmap(info))
		using (var pix1 = bmp1.PeekPixels())
		using (var bmp2 = new GfxBitmap(info))
		using (var pix2 = bmp2.PeekPixels())
		{
			bmp1.Erase(GfxColors.Blue);
			bmp1.Erase(GfxColors.Green);

			Marshal.ReadInt64(pix2.GetPixels()).Should().NotBe(Marshal.ReadInt64(pix1.GetPixels()));

			var result = pix1.ReadPixels(pix2);

			result.Should().BeTrue();

			Marshal.ReadInt64(pix2.GetPixels()).Should().Be(Marshal.ReadInt64(pix1.GetPixels()));
		}
	}

	[Fact]
	public void swizzle_swaps_red_and_blue()
	{
		//Act
		var info = new GfxImageInfo(10, 10);

		//Assert
		using (var bmp = new GfxBitmap(info))
		{
			bmp.Erase(GfxColors.Red);

			bmp.PeekPixels().GetPixelColor(0, 0).Should().Be(GfxColors.Red);

			GfxSwizzle.SwapRedBlue(bmp.GetPixels(out var length), info.Width * info.Height);

			bmp.PeekPixels().GetPixelColor(0, 0).Should().Be(GfxColors.Blue);
		}
	}

	[Fact]
	public void erase_with_color()
	{
		//Arrange
		var info = new GfxImageInfo(1, 1);

		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(GfxColors.Red);

		//Assert
		pixmap.GetPixelColor(0, 0).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void erase_with_color_f()
	{
		//Arrange
		var info = new GfxImageInfo(1, 1);

		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(new GfxColorF(1, 0, 0));

		//Assert
		pixmap.GetPixelColor(0, 0).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void encode_with_png_encoder()
	{
		//Arrange
		var bitmap = CreateTestBitmap();
		var pixmap = bitmap.PeekPixels();

		//Act
		var data = pixmap.Encode(GfxPngEncoderOptions.Default);

		//Act + Assert
		data.Should().NotBeNull();

		var codec = GfxCodec.Create(data);

		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Png);
	}

	[Fact]
	public void encode_with_jpeg_encoder()
	{
		//Arrange
		var bitmap = CreateTestBitmap();
		var pixmap = bitmap.PeekPixels();

		//Act
		var data = pixmap.Encode(GfxJpegEncoderOptions.Default);

		//Act + Assert
		data.Should().NotBeNull();

		var codec = GfxCodec.Create(data);

		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Jpeg);
	}

	[Fact]
	public void encode_with_webp_encoder()
	{
		//Arrange
		var bitmap = CreateTestBitmap();
		var pixmap = bitmap.PeekPixels();

		//Act
		var data = pixmap.Encode(GfxWebpEncoderOptions.Default);

		//Act + Assert
		data.Should().NotBeNull();

		var codec = GfxCodec.Create(data);

		codec.EncodedFormat.Should().Be(GfxEncodedImageFormat.Webp);
	}

	[Fact]
	public void mismatching_color_types_throw()
	{
		//Arrange
		var info = new GfxImageInfo(1, 1, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		//Act
		using var pixmap = bmp.PeekPixels();

		//Assert
		FluentActions.Invoking(() => pixmap.GetPixelSpan<ushort>()).Should().ThrowExactly<ArgumentException>();
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void byte_works_for_everything(GfxColorType colortype)
	{
		//Arrange
		var info = new GfxImageInfo(1, 1, colortype);
		using var bmp = new GfxBitmap(info);
		//Act
		using var pixmap = bmp.PeekPixels();

		//Assert
		(pixmap?.GetPixelSpan<byte>().Length ?? 0).Should().Be(info.BytesSize);
	}

	[Theory]
	[InlineData(0x00000000)]
	[InlineData(0xFF000000)]
	[InlineData(0xFFFF0000)]
	[InlineData(0xFF00FF00)]
	[InlineData(0xFF0000FF)]
	[InlineData(0xFFFFFFFF)]
	public void get_pixel_span_reads_values_correctly(uint color)
	{
		//Arrange
		var rgb888 = (GfxColor)color;

		var info = new GfxImageInfo(1, 1, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Act + Assert
		// no need for swizzle
		pixmap.GetPixelColor(0, 0).Should().Be(rgb888);

		// swizzle for some CPU endianness
		if (BitConverter.IsLittleEndian)
			rgb888 = new GfxColor(rgb888.Blue, rgb888.Green, rgb888.Red, rgb888.Alpha);

		pixmap.GetPixelSpan<GfxColor>()[0].Should().Be(rgb888);
		((GfxColor)pixmap.GetPixelSpan<uint>()[0]).Should().Be(rgb888);
	}

	[Theory]
	[InlineData(0x00000000, 0x0000)]
	[InlineData(0xFF000000, 0x0000)]
	[InlineData(0xFFFF0000, 0xF800)]
	[InlineData(0xFF00FF00, 0x07E0)]
	[InlineData(0xFF0000FF, 0x001F)]
	[InlineData(0xFFFFFFFF, 0xFFFF)]
	public void get_pixel_span_reads565_correctly(uint rgb888, ushort rgb565)
	{
		//Arrange
		var info = new GfxImageInfo(1, 1, GfxColorType.Rgb565);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Assert
		pixmap.GetPixelSpan<ushort>()[0].Should().Be(rgb565);
	}

	[Theory]
	[InlineData(0x00000000, 0)]
	[InlineData(0xFF000000, 0)]
	[InlineData(0xFFFF0000, 54)]
	[InlineData(0xFF00FF00, 182)]
	[InlineData(0xFF0000FF, 18)]
	[InlineData(0xFFFFFFFF, 255)]
	public void get_pixel_span_reads_gray8_correctly(uint rgb888, byte gray8)
	{
		//Arrange
		var info = new GfxImageInfo(1, 1, GfxColorType.Gray8);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Assert
		pixmap.GetPixelSpan<byte>()[0].Should().Be(gray8);
	}

	[Theory]
	// Rgb565 => 2 bytes per pixel
	[InlineData(GfxColorType.Rgb565, 1, 1, 0, 0, 0)]
	[InlineData(GfxColorType.Rgb565, 2, 2, 0, 0, 0)]
	[InlineData(GfxColorType.Rgb565, 2, 2, 1, 0, 2)]
	[InlineData(GfxColorType.Rgb565, 2, 2, 0, 1, 4)]
	[InlineData(GfxColorType.Rgb565, 2, 2, 1, 1, 6)]
	// Rgba8888 => 4 bytes per pixel
	[InlineData(GfxColorType.Rgba8888, 1, 1, 0, 0, 0)]
	[InlineData(GfxColorType.Rgba8888, 2, 2, 0, 0, 0)]
	[InlineData(GfxColorType.Rgba8888, 2, 2, 1, 0, 4)]
	[InlineData(GfxColorType.Rgba8888, 2, 2, 0, 1, 8)]
	[InlineData(GfxColorType.Rgba8888, 2, 2, 1, 1, 12)]
	public void get_pixel_bytes_offset_is_correct(GfxColorType ct, int w, int h, int x, int y, int offset)
	{
		//Act
		var info = new GfxImageInfo(w, h, ct);
		//Assert
		info.GetPixelBytesOffset(x, y, info.RowBytes).Should().Be(offset);
	}

	[Theory]
	// the offset must honor a stride that is larger than the packed width
	// Rgba8888 (4 bpp), 2px wide, but a 16-byte stride (8 bytes of padding)
	[InlineData(GfxColorType.Rgba8888, 2, 16, 0, 0, 0)]
	[InlineData(GfxColorType.Rgba8888, 2, 16, 1, 0, 4)]
	[InlineData(GfxColorType.Rgba8888, 2, 16, 0, 1, 16)]
	[InlineData(GfxColorType.Rgba8888, 2, 16, 1, 1, 20)]
	public void get_pixel_bytes_offset_honors_stride(GfxColorType ct, int w, int rowBytes, int x, int y, int offset)
	{
		//Act
		var info = new GfxImageInfo(w, 4, ct);
		//Assert
		info.GetPixelBytesOffset(x, y, rowBytes).Should().Be(offset);
	}

	[Theory]
	[InlineData(0x00000000)]
	[InlineData(0xFF000000)]
	[InlineData(0xFFFF0000)]
	[InlineData(0xFF00FF00)]
	[InlineData(0xFF0000FF)]
	[InlineData(0xFFFFFFFF)]
	public void get_pixel_span_with_offset_reads_values_correctly(uint color)
	{
		//Arrange
		var rgb888 = (GfxColor)color;

		// swizzle for some CPU endianness
		var rawRgb888 = rgb888;
		if (BitConverter.IsLittleEndian)
			rawRgb888 = new GfxColor(rgb888.Blue, rgb888.Green, rgb888.Red, rgb888.Alpha);

		var info = new GfxImageInfo(3, 3, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Assert
		for (var x = 0; x < info.Width; x++)
		{
			for (var y = 0; y < info.Height; y++)
			{
				var expectedLength = (info.Width * info.Height) - (y * info.Width + x);

				// no need for swizzle
				pixmap.GetPixelColor(x, y).Should().Be(rgb888);

				// may need a swizzle
				var colors = pixmap.GetPixelSpan<GfxColor>(x, y);
				colors.Length.Should().Be(expectedLength);
				colors[0].Should().Be(rawRgb888);

				var uints = pixmap.GetPixelSpan<uint>(x, y);
				uints.Length.Should().Be(expectedLength);
				((GfxColor)uints[0]).Should().Be(rawRgb888);
			}
		}
	}

	[Theory]
	[InlineData(0x00000000, 0x0000)]
	[InlineData(0xFF000000, 0x0000)]
	[InlineData(0xFFFF0000, 0xF800)]
	[InlineData(0xFF00FF00, 0x07E0)]
	[InlineData(0xFF0000FF, 0x001F)]
	[InlineData(0xFFFFFFFF, 0xFFFF)]
	public void get_pixel_span_with_offset_reads565_correctly(uint rgb888, ushort rgb565)
	{
		//Arrange
		var info = new GfxImageInfo(3, 3, GfxColorType.Rgb565);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Assert
		for (var x = 0; x < info.Width; x++)
		{
			for (var y = 0; y < info.Height; y++)
			{
				var expectedLength = (info.Width * info.Height) - (y * info.Width + x);

				var ushorts = pixmap.GetPixelSpan<ushort>(x, y);
				ushorts.Length.Should().Be(expectedLength);
				ushorts[0].Should().Be(rgb565);
			}
		}
	}

	[Theory]
	[InlineData(0x00000000, 0)]
	[InlineData(0xFF000000, 0)]
	[InlineData(0xFFFF0000, 54)]
	[InlineData(0xFF00FF00, 182)]
	[InlineData(0xFF0000FF, 18)]
	[InlineData(0xFFFFFFFF, 255)]
	public void get_pixel_span_with_offset_reads_gray8_correctly(uint rgb888, byte gray8)
	{
		//Arrange
		var info = new GfxImageInfo(3, 3, GfxColorType.Gray8);
		using var bmp = new GfxBitmap(info);
		using var pixmap = bmp.PeekPixels();

		//Act
		pixmap.Erase(rgb888);

		//Assert
		for (var x = 0; x < info.Width; x++)
		{
			for (var y = 0; y < info.Height; y++)
			{
				var expectedLength = (info.Width * info.Height) - (y * info.Width + x);

				var bytes = pixmap.GetPixelSpan<byte>(x, y);
				bytes.Length.Should().Be(expectedLength);
				bytes[0].Should().Be(gray8);
			}
		}
	}

	[Fact]
	public void get_pixel_span_with_offset_works_for_non_square_pixmaps()
	{
		//Arrange
		// Use a non-square pixmap to expose the bug where Width and Height were swapped
		var info = new GfxImageInfo(10, 5);
		using var bmp = new GfxBitmap(info);
		using var canvas = new GfxCanvas(bmp);

		canvas.Clear(GfxColors.Red);

		//Act
		using var pixmap = bmp.PeekPixels();

		//Assert
		// Verify offset calculation produces correct span lengths for all positions
		for (var y = 0; y < info.Height; y++)
		{
			for (var x = 0; x < info.Width; x++)
			{
				var span = pixmap.GetPixelSpan<GfxColor>(x, y);

				// The span should start at pixel (x, y) and extend to end
				var expectedLength = info.Width * info.Height - (y * info.Width + x);
				span.Length.Should().Be(expectedLength);
			}
		}
	}

	[Fact]
	public void get_pixel_span_with_offset_returns_correct_pixel_for_non_square()
	{
		//Arrange
		// Create a wide pixmap and draw distinct colors in known positions
		var info = new GfxImageInfo(8, 3);
		using var bmp = new GfxBitmap(info);
		using var canvas = new GfxCanvas(bmp);
		canvas.Clear(GfxColors.Transparent);

		// Draw colored rectangles in specific rows
		using var paint = new GfxPaint();
		paint.Color = GfxColors.Red;
		canvas.DrawRect(0, 0, 8, 1, paint);
		paint.Color = GfxColors.Green;
		canvas.DrawRect(0, 1, 8, 1, paint);
		paint.Color = GfxColors.Blue;
		canvas.DrawRect(0, 2, 8, 1, paint);

		using var pixmap = bmp.PeekPixels();

		// Verify that GetPixelSpan at different rows returns data matching that row's color
		// by checking that span[0] matches what GetPixelColor reports at that position
		var spanRow0 = pixmap.GetPixelSpan<GfxColor>(0, 0);
		var spanRow1 = pixmap.GetPixelSpan<GfxColor>(0, 1);
		//Act
		var spanRow2 = pixmap.GetPixelSpan<GfxColor>(0, 2);

		//Act + Assert
		// All pixels in each row should have the same raw value
		// Compare within the same span to verify offset is pointing to the right row
		spanRow0[3].Should().Be(spanRow0[0]); // same row, same color
		spanRow1[5].Should().Be(spanRow1[0]); // same row, same color
		spanRow2[7].Should().Be(spanRow2[0]); // same row, same color

		// Different rows should have different colors
		spanRow1[0].Should().NotBe(spanRow0[0]);
		spanRow2[0].Should().NotBe(spanRow1[0]);
		spanRow2[0].Should().NotBe(spanRow0[0]);

		// Verify mid-row access: GetPixelSpan(4, 1) should give same first pixel as
		// GetPixelSpan(0, 1) offset by 4 (same row)
		var spanMidRow1 = pixmap.GetPixelSpan<GfxColor>(4, 1);
		spanMidRow1[0].Should().Be(spanRow1[4]);
	}

	[Fact]
	public void get_pixel_span_handles_stride_correctly()
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		for (int y = 0; y < 4; y++)
		{
			for (int x = 0; x < 4; x++)
			{
				bmp.SetPixel(x, y, x < 2 && y < 2 ? GfxColors.White : GfxColors.Black);
			}
		}

		using var pixmap = bmp.PeekPixels();
		//Act
		var span = pixmap.GetPixelSpan<GfxColor>();
		//Act + Assert
		span.Length.Should().Be(16);

		using GfxBitmap roi = new();
		bool ok = bmp.ExtractSubset(roi, new GfxRectI(0, 0, 2, 2));
		ok.Should().BeTrue();

		using var roiPixmap = roi.PeekPixels();

		// the subset shares the parent buffer, so its stride is the parent's
		// row bytes; the span must reach the last valid pixel of the last row
		(roiPixmap.RowBytes > roiPixmap.Info.Width * roiPixmap.BytesPerPixel).Should().BeTrue();

		var roiSpan = roiPixmap.GetPixelSpan<GfxColor>();
		roiSpan.Length.Should().Be(6);

		// both pixels in the subset's first row are white
		var white = roiPixmap.GetPixelColor(0, 0);
		roiSpan[0].Should().Be(white);
		roiSpan[1].Should().Be(white);

		// row 1 of the subset starts at the stride offset
		var stridePixels = roiPixmap.RowBytes / roiPixmap.BytesPerPixel;
		var roiSpanRow1 = roiPixmap.GetPixelSpan<GfxColor>(0, 1);
		roiSpanRow1[0].Should().Be(roiSpan[stridePixels]);
	}

	// Bgra8888 stores bytes as B, G, R, A; reinterpreting those bytes as a
	// little-endian GfxColor (0xAARRGGBB) reproduces the logical color exactly,
	// so the span contents can be compared without any channel swizzle.
	private static GfxColor UniqueColor(int x, int y) =>
		new GfxColor((byte)(x + 1), (byte)(y + 1), 0xAB, 0xFF);

	private static GfxBitmap CreateUniquePixelBitmap(int width, int height)
	{
		var bmp = new GfxBitmap(new GfxImageInfo(width, height, GfxColorType.Bgra8888, GfxAlphaType.Unpremul));
		for (var y = 0; y < height; y++)
			for (var x = 0; x < width; x++)
				bmp.SetPixel(x, y, UniqueColor(x, y));
		return bmp;
	}

	[Theory]
	[InlineData(0, 0, 3, 2)]   // origin (0, 0)
	[InlineData(3, 2, 7, 5)]   // interior origin, non-square
	[InlineData(2, 0, 5, 3)]   // top edge, non-zero x
	[InlineData(0, 3, 3, 6)]   // left edge, non-zero y
	[InlineData(5, 4, 8, 6)]   // bottom-right, touches the parent's last row/col
	public void get_pixel_span_returns_exact_subset_pixels(int left, int top, int right, int bottom)
	{
		//Arrange
		// every parent pixel has a unique colour encoding its (x, y), so reading
		// the wrong row or column (the original bug) produces a wrong colour
		using var bmp = CreateUniquePixelBitmap(8, 6);

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(left, top, right, bottom)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();

		// the subset is narrower than the parent, so its stride must differ
		(pixmap.RowBytes > pixmap.Width * pixmap.BytesPerPixel).Should().BeTrue();

		for (var y = 0; y < pixmap.Height; y++)
		{
			for (var x = 0; x < pixmap.Width; x++)
			{
				var expected = UniqueColor(left + x, top + y);

				// the typed span at (x, y) must point at exactly the parent pixel
				var fromSpan = pixmap.GetPixelSpan<GfxColor>(x, y)[0];
				fromSpan.Should().Be(expected);

				// cross-check against the independent logical accessor
				pixmap.GetPixelColor(x, y).Should().Be(expected);
			}
		}

		// the full span's first element is the subset's top-left pixel
		pixmap.GetPixelSpan<GfxColor>()[0].Should().Be(UniqueColor(left, top));
	}

	[Fact]
	public void get_pixel_span_handles_non_square_subset()
	{
		//Arrange
		// distinct dimensions so a Width/Height swap would be caught
		var info = new GfxImageInfo(6, 4, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		using (var canvas = new GfxCanvas(bmp))
			canvas.Clear(GfxColors.Red);

		//Act
		// non-square, non-square subset
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(0, 0, 3, 2)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();
		pixmap.Width.Should().Be(3);
		pixmap.Height.Should().Be(2);
		(pixmap.RowBytes > pixmap.Width * pixmap.BytesPerPixel).Should().BeTrue();

		var rowLength = pixmap.RowBytes / pixmap.BytesPerPixel;

		// length = (Height - 1) * rowLength + Width
		var span = pixmap.GetPixelSpan<GfxColor>();
		span.Length.Should().Be((2 - 1) * rowLength + 3);

		// offset of (2, 1) = 1 * rowLength + 2
		var spanX2Y1 = pixmap.GetPixelSpan<GfxColor>(2, 1);
		spanX2Y1.Length.Should().Be(span.Length - (rowLength + 2));
	}

	[Fact]
	public void get_pixel_span_handles_bottom_right_subset()
	{
		//Arrange
		// a subset whose last row is the parent's last row: a naively padded
		// last row would read past the end of the parent buffer
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		using (var canvas = new GfxCanvas(bmp))
			canvas.Clear(GfxColors.Blue);
		bmp.SetPixel(3, 3, GfxColors.Green);

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(2, 2, 4, 4)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();
		var rowLength = pixmap.RowBytes / pixmap.BytesPerPixel;

		// length stops at the last valid pixel of the last row
		var span = pixmap.GetPixelSpan<GfxColor>();
		span.Length.Should().Be((2 - 1) * rowLength + 2);

		// the last valid pixel (1, 1) is the green parent pixel (3, 3)
		var green = pixmap.GetPixelColor(1, 1);
		span[span.Length - 1].Should().Be(green);
		green.Should().Be(GfxColors.Green);
	}

	[Fact]
	public void get_pixel_span_byte_branch_handles_subset_stride()
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(0, 0, 2, 2)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();

		// (Height - 1) * RowBytes + Width * BytesPerPixel = 1 * 16 + 2 * 4
		var span = pixmap.GetPixelSpan<byte>();
		span.Length.Should().Be(24);

		// offset for row 1 is one full stride
		var row1 = pixmap.GetPixelSpan<byte>(0, 1);
		row1.Length.Should().Be(span.Length - pixmap.RowBytes);

		// the last valid pixel must reduce to exactly one pixel of bytes,
		// proving the byte-branch offset never reads past the parent buffer
		var lastByte = pixmap.GetPixelSpan<byte>(pixmap.Width - 1, pixmap.Height - 1);
		lastByte.Length.Should().Be(pixmap.BytesPerPixel);
	}

	[Fact]
	public void get_pixel_span_handles_subset_for_high_bit_shift_color_type()
	{
		//Arrange
		// RgbaF32 is 16 bytes per pixel (shift 4) - the largest multiplier
		// and the most relevant to the offset overflow surface
		var info = new GfxImageInfo(4, 4, GfxColorType.RgbaF32);
		using var bmp = new GfxBitmap(info);

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(0, 0, 2, 2)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();
		pixmap.BytesPerPixel.Should().Be(16);
		(pixmap.RowBytes > pixmap.Width * pixmap.BytesPerPixel).Should().BeTrue();

		// typed: the last valid pixel reduces to exactly one element
		var rowLength = pixmap.RowBytes / pixmap.BytesPerPixel;
		var span = pixmap.GetPixelSpan<GfxColorF>();
		span.Length.Should().Be((2 - 1) * rowLength + 2);
		var lastTyped = pixmap.GetPixelSpan<GfxColorF>(pixmap.Width - 1, pixmap.Height - 1);
		lastTyped.Length.Should().Be(1);

		// byte: the last valid pixel reduces to exactly BytesPerPixel
		var lastByte = pixmap.GetPixelSpan<byte>(pixmap.Width - 1, pixmap.Height - 1);
		lastByte.Length.Should().Be(pixmap.BytesPerPixel);
	}

	[Fact]
	public void get_pixel_span_handles_subset_for_multi_byte_color_type()
	{
		//Arrange
		// Rgb565 is 2 bytes per pixel, exercising a different bpp/shift
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgb565);
		using var bmp = new GfxBitmap(info);
		using (var canvas = new GfxCanvas(bmp))
			canvas.Clear(GfxColors.Red);

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(0, 0, 2, 2)).Should().BeTrue();

		using var pixmap = roi.PeekPixels();
		(pixmap.RowBytes > pixmap.Width * pixmap.BytesPerPixel).Should().BeTrue();

		var rowLength = pixmap.RowBytes / pixmap.BytesPerPixel;
		var span = pixmap.GetPixelSpan<ushort>();
		span.Length.Should().Be((2 - 1) * rowLength + 2);
	}

	[Theory]
	[InlineData(-1, 0)]
	[InlineData(0, -1)]
	[InlineData(0, 4)]
	[InlineData(4, 0)]
	public void get_pixel_span_throws_for_out_of_range_coordinates(int x, int y)
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);
		//Act
		using var pixmap = bmp.PeekPixels();

		//Assert
		FluentActions.Invoking(() => pixmap.GetPixelSpan<GfxColor>(x, y)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => pixmap.GetPixelSpan(x, y)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public unsafe void get_pixel_span_typed_throws_for_stride_not_multiple_of_element()
	{
		//Arrange
		// a stride that is not a whole number of pixels cannot be represented
		// by a typed span, but the byte overload must still work
		var info = new GfxImageInfo(1, 2, GfxColorType.Rgba8888);
		var rowBytes = info.Width * info.BytesPerPixel + 1; // 5
		//Act
		var buffer = Marshal.AllocCoTaskMem(rowBytes * info.Height);
		//Assert
		try
		{
			using var pixmap = new GfxPixmap(info, buffer, rowBytes);

			// byte overload works with any stride
			var bytes = pixmap.GetPixelSpan<byte>(0, 1);
			(pixmap.GetPixelSpan<byte>().Length - bytes.Length).Should().Be(rowBytes);

			// typed overload cannot represent the fractional stride
			FluentActions.Invoking(() => pixmap.GetPixelSpan<GfxColor>()).Should().ThrowExactly<ArgumentException>();
		}
		finally
		{
			Marshal.FreeCoTaskMem(buffer);
		}
	}

	[Fact]
	public unsafe void get_pixel_span_typed_allows_stride_not_multiple_of_element_for_single_row()
	{
		//Arrange
		// a single-row pixmap never crosses the stride padding, so even a
		// stride that is not a whole number of pixels is representable as a
		// typed span of exactly Width elements
		var info = new GfxImageInfo(1, 1, GfxColorType.Rgba8888);
		var rowBytes = info.Width * info.BytesPerPixel + 1; // 5
		//Act
		var buffer = Marshal.AllocCoTaskMem(rowBytes * info.Height);
		//Assert
		try
		{
			using var pixmap = new GfxPixmap(info, buffer, rowBytes);

			var span = pixmap.GetPixelSpan<GfxColor>();
			span.Length.Should().Be(info.Width);

			var atOrigin = pixmap.GetPixelSpan<GfxColor>(0, 0);
			atOrigin.Length.Should().Be(info.Width);
		}
		finally
		{
			Marshal.FreeCoTaskMem(buffer);
		}
	}

	[Fact]
	public void get_pixel_span_returns_empty_for_empty_pixmap()
	{
		//Act
		using var pixmap = new GfxPixmap();
		//Assert
		pixmap.Info.IsEmpty.Should().BeTrue();

		// an empty pixmap returns an empty span rather than throwing, and the
		// empty short-circuit wins even over out-of-range coordinates
		pixmap.GetPixelSpan<byte>().IsEmpty.Should().BeTrue();
		pixmap.GetPixelSpan<byte>(0, 0).IsEmpty.Should().BeTrue();
		pixmap.GetPixelSpan<byte>(-1, 5).IsEmpty.Should().BeTrue();
		pixmap.GetPixelSpan<GfxColor>(0, 0).IsEmpty.Should().BeTrue();
		pixmap.GetPixelSpan<GfxColor>(-1, 5).IsEmpty.Should().BeTrue();
	}

	[Fact]
	public unsafe void get_pixel_span_returns_empty_for_unknown_color_type()
	{
		//Act
		// a non-empty buffer with an unknown color type has no pixel size, so
		// it returns an empty span rather than throwing
		var info = new GfxImageInfo(4, 4, GfxColorType.Unknown);
		//Act + Assert
		info.IsEmpty.Should().BeFalse();
		info.BytesPerPixel.Should().Be(0);

		var buffer = Marshal.AllocCoTaskMem(64);
		try
		{
			using var pixmap = new GfxPixmap(info, buffer);

			pixmap.GetPixelSpan<byte>(0, 0).IsEmpty.Should().BeTrue();
			pixmap.GetPixelSpan<byte>(2, 3).IsEmpty.Should().BeTrue();
			pixmap.GetPixelSpan<byte>(-1, 99).IsEmpty.Should().BeTrue();
		}
		finally
		{
			Marshal.FreeCoTaskMem(buffer);
		}
	}

	// A pixmap produced by ExtractSubset points into the source pixmap's pixel
	// memory (native sk_pixmap_extract_subset does not copy). It must therefore
	// root the ultimate pixel owner for its whole lifetime, exactly like the
	// pixmaps returned by PeekPixels do (via pixelSource). Regression test for
	// the missing managed root (use-after-free under GC pressure).
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static GfxPixmap MakeSubsetPixmap(out WeakReference weakBitmap)
	{
		var bmp = new GfxBitmap(new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul));
		bmp.Erase(GfxColors.Red);
		using var src = bmp.PeekPixels();
		var subset = src.ExtractSubset(new GfxRectI(0, 0, 32, 32));
		weakBitmap = new WeakReference(bmp);
		return subset;
	}

	[Fact]
	public void extract_subset_keeps_pixel_source_alive()
	{
		//Arrange
		var subset = MakeSubsetPixmap(out var weakBitmap);

		//Act
		CollectGarbage();

		//Act + Assert
		weakBitmap.IsAlive.Should().BeTrue("The source GfxBitmap was collected while an ExtractSubset pixmap pointing into its pixels was still alive.");

		GC.KeepAlive(subset);
		subset.Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static GfxPixmap MakeWithColorTypePixmap(out WeakReference weakBitmap)
	{
		var bmp = new GfxBitmap(new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul));
		bmp.Erase(GfxColors.Red);
		using var src = bmp.PeekPixels();
		var recolored = src.WithColorType(GfxColorType.Bgra8888);
		weakBitmap = new WeakReference(bmp);
		return recolored;
	}

	[Fact]
	public void with_color_type_keeps_pixel_source_alive()
	{
		//Arrange
		var recolored = MakeWithColorTypePixmap(out var weakBitmap);

		//Act
		CollectGarbage();

		//Act + Assert
		weakBitmap.IsAlive.Should().BeTrue("The source GfxBitmap was collected while a WithColorType pixmap pointing into its pixels was still alive.");

		GC.KeepAlive(recolored);
		recolored.Dispose();
	}
}
