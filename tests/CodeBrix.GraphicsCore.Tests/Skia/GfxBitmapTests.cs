using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxBitmapTests : GfxTest
{
	public GfxBitmapTests(ITestOutputHelper output)
		: base(output)
	{
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void can_copy_to_is_correct(GfxColorType colorType)
	{
		//Arrange
		using var bmp = CreateTestBitmap();

		//Act
		var canCopy = bmp.CanCopyTo(colorType);

		//Assert
		if (colorType == GfxColorType.Unknown)
			canCopy.Should().BeFalse();
		else
			canCopy.Should().BeTrue();
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void copy_to_succeeds(GfxColorType colorType)
	{
		//Arrange
		if (colorType == GfxColorType.Bgr101010xXR || colorType == GfxColorType.Bgra10101010XR)
			Assert.Skip("The Bgr101010xXR and Bgra10101010XR do not support getting pixel colors.");

		var alphaType = colorType.GetAlphaType();

		using var bmp = CreateTestBitmap();

		//Act
		using var copy = bmp.Copy(colorType);

		//Assert
		if (colorType == GfxColorType.Unknown)
		{
			copy.Should().BeNull();
		}
		else
		{
			copy.Should().NotBeNull();
			copy.ColorType.Should().Be(colorType);
			copy.AlphaType.Should().Be(alphaType);

			var color = copy.GetPixel(10, 10);
			color.Should().NotBe(GfxColors.Empty);
			if (colorType == GfxColorType.Gray8)
				AssertSimilarColor(0xFF353535, color, tolerance: 1);
			else if (colorType == GfxColorType.Alpha8 || colorType == GfxColorType.AlphaF16 || colorType == GfxColorType.Alpha16)
				color.Should().Be((GfxColor)0xFF000000);
			else
				color.Should().Be((GfxColor)0xFFFF0000);
		}
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void copy_with_alpha_to_succeeds(GfxColorType colorType)
	{
		//Arrange
		if (colorType == GfxColorType.Bgr101010xXR || colorType == GfxColorType.Bgra10101010XR)
			Assert.Skip("The Bgr101010xXR and Bgra10101010XR do not support getting pixel colors.");

		var alphaType = colorType.GetAlphaType();

		using var bmp = CreateTestBitmap(170);

		//Act
		using var copy = bmp.Copy(colorType);

		//Assert
		if (colorType == GfxColorType.Unknown)
		{
			copy.Should().BeNull();
		}
		else
		{
			copy.Should().NotBeNull();
			copy.ColorType.Should().Be(colorType);
			copy.AlphaType.Should().Be(alphaType);

			var color = copy.GetPixel(10, 10);
			color.Should().NotBe(GfxColors.Empty);

			if (colorType == GfxColorType.Gray8)
			{
				AssertSimilarColor((GfxColor)0xFF232323, color, tolerance: 1);
			}
			else if (alphaType == GfxAlphaType.Opaque)
			{
				(color.Red > color.Green).Should().BeTrue();
				(color.Red > color.Blue).Should().BeTrue();
				((int)color.Alpha).Should().Be(255);
			}
			else if (colorType == GfxColorType.Alpha8 || colorType == GfxColorType.Alpha16)
			{
				color.Should().Be((GfxColor)0xAA000000);
			}
			else if (colorType == GfxColorType.AlphaF16)
			{
				// rounding
				color.Should().Be((GfxColor)0xA9000000);
			}
			else if (colorType == GfxColorType.Srgba8888)
			{
				// SRGB processing
				color.Should().Be((GfxColor)0xAAFE0000);
			}
			else if (colorType == GfxColorType.Rgba10x6)
			{
				// alpha % is included
				color.Should().Be((GfxColor)0xAAAA0000);
			}
			else
			{
				color.Should().Be((GfxColor)0xAAFF0000);
			}
		}
	}

	[Fact]
	public void does_not_crash_when_decoding_invalid_path()
	{
		//Act
		var path = Path.Combine(PathToImages, "file-does-not-exist.png");

		//Assert
		GfxBitmap.Decode(path).Should().BeNull();
	}

	[Fact]
	public void bitmap_copy_to_alpha8_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap();

		//Act
		var alpha8 = bmp.Copy(GfxColorType.Alpha8);

		//Assert
		alpha8.GetPixel(10, 10).Should().Be(GfxColors.Black);
		alpha8.GetPixel(30, 10).Should().Be(GfxColors.Black);
		alpha8.GetPixel(10, 30).Should().Be(GfxColors.Black);
		alpha8.GetPixel(30, 30).Should().Be(GfxColors.Black);
		alpha8.ColorType.Should().Be(GfxColorType.Alpha8);
	}

	[Fact]
	public void bitmap_with_alpha_copy_to_alpha8_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap(127);

		//Act
		var alpha8 = bmp.Copy(GfxColorType.Alpha8);

		//Assert
		alpha8.GetPixel(10, 10).Should().Be(GfxColors.Black.WithAlpha(127));
		alpha8.GetPixel(30, 10).Should().Be(GfxColors.Black.WithAlpha(127));
		alpha8.GetPixel(10, 30).Should().Be(GfxColors.Black.WithAlpha(127));
		alpha8.GetPixel(30, 30).Should().Be(GfxColors.Black.WithAlpha(127));
		alpha8.ColorType.Should().Be(GfxColorType.Alpha8);
	}

	[Fact]
	public void bitmap_copy_to_argb4444_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap();

		//Act
		var argb4444 = bmp.Copy(GfxColorType.Argb4444);

		//Assert
		argb4444.GetPixel(10, 10).Should().Be((GfxColor)0xffff0000);
		argb4444.GetPixel(30, 10).Should().Be((GfxColor)0xff008800);
		argb4444.GetPixel(10, 30).Should().Be((GfxColor)0xff0000ff);
		argb4444.GetPixel(30, 30).Should().Be((GfxColor)0xffffff00);
		argb4444.ColorType.Should().Be(GfxColorType.Argb4444);
	}

	[Fact]
	public void bitmap_with_alpha_copy_to_argb4444_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap(127);

		//Act
		var argb4444 = bmp.Copy(GfxColorType.Argb4444);

		//Assert
		argb4444.GetPixel(10, 10).Should().Be((GfxColor)0x77ff0000);
		argb4444.GetPixel(30, 10).Should().Be((GfxColor)0x77009200);
		argb4444.GetPixel(10, 30).Should().Be((GfxColor)0x770000ff);
		argb4444.GetPixel(30, 30).Should().Be((GfxColor)0x77ffff00);
		argb4444.ColorType.Should().Be(GfxColorType.Argb4444);
	}

	[Fact]
	public void bitmap_copy_to_rgb565_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap();

		//Act
		var rgb565 = bmp.Copy(GfxColorType.Rgb565);

		//Assert
		rgb565.GetPixel(10, 10).Should().Be((GfxColor)0xffff0000);
		rgb565.GetPixel(31, 10).Should().Be((GfxColor)0xff008200);
		rgb565.GetPixel(10, 30).Should().Be((GfxColor)0xff0000ff);
		rgb565.GetPixel(30, 30).Should().Be((GfxColor)0xffffff00);
		rgb565.ColorType.Should().Be(GfxColorType.Rgb565);
	}

	[Fact]
	public void bitmap_with_alpha_copy_to_rgb565_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap(127);

		//Act
		var rgb565 = bmp.Copy(GfxColorType.Rgb565);

		//Assert
		rgb565.GetPixel(10, 10).Should().Be((GfxColor)0xff7b0000);
		rgb565.GetPixel(31, 10).Should().Be((GfxColor)0xff004100);
		rgb565.GetPixel(10, 30).Should().Be((GfxColor)0xff00007b);
		rgb565.GetPixel(30, 30).Should().Be((GfxColor)0xff7b7d00);
		rgb565.ColorType.Should().Be(GfxColorType.Rgb565);
	}

	[Fact]
	public void bitmap_copy_to_rgba_f16_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap();

		//Act
		var rgbaF16 = bmp.Copy(GfxColorType.RgbaF16);

		//Assert
		rgbaF16.GetPixel(10, 10).Should().Be((GfxColor)0xffff0000);
		rgbaF16.GetPixel(30, 10).Should().Be((GfxColor)0xff008000);
		rgbaF16.GetPixel(10, 30).Should().Be((GfxColor)0xff0000ff);
		rgbaF16.GetPixel(30, 30).Should().Be((GfxColor)0xffffff00);
		rgbaF16.ColorType.Should().Be(GfxColorType.RgbaF16);
	}

	[Fact]
	public void bitmap_with_alpha_copy_to_rgba_f16_preserves_data()
	{
		//Arrange
		var bmp = CreateTestBitmap(127);

		//Act
		var rgbaF16 = bmp.Copy(GfxColorType.RgbaF16);

		//Assert
		rgbaF16.GetPixel(10, 10).Should().Be((GfxColor)0x7fff0000);
		rgbaF16.GetPixel(30, 10).Should().Be((GfxColor)0x7f008100);
		rgbaF16.GetPixel(10, 30).Should().Be((GfxColor)0x7f0000ff);
		rgbaF16.GetPixel(30, 30).Should().Be((GfxColor)0x7fffff00);
		rgbaF16.ColorType.Should().Be(GfxColorType.RgbaF16);
	}

	[Fact]
	public void bitmap_copy_to_invalid_is_null()
	{
		//Arrange
		var bmp = CreateTestBitmap();

		ValidateTestBitmap(bmp);
		//Act
		ValidateTestBitmap(bmp.Copy(GfxImageInfo.PlatformColorType));

		//Assert
		bmp.Copy(GfxColorType.Unknown).Should().BeNull();
	}

	[Fact]
	public void release_bitmap_pixels_was_invoked()
	{
		//Act
		bool released = false;

		//Act + Assert
		var onRelease = new GfxBitmapReleaseDelegate((addr, ctx) =>
		{
			Marshal.FreeCoTaskMem(addr);
			released = true;
			ctx.Should().Be("RELEASING!");
		});

		using (var bitmap = new GfxBitmap())
		{
			var info = new GfxImageInfo(1, 1);
			var pixels = Marshal.AllocCoTaskMem(info.BytesSize);

			bitmap.InstallPixels(info, pixels, info.RowBytes, onRelease, "RELEASING!");
		}

		released.Should().BeTrue("The GfxBitmapReleaseDelegate was not called.");
	}

	[Fact]
	public void image_create_does_not_throw()
	{
		//Act
		var info = new GfxImageInfo(1, 1);
		//Assert
		using (var image = GfxImage.Create(info))
		{
			image.IsTextureBacked.Should().BeFalse();
			image.ToRasterImage().Should().Be(image);
		}
	}

	[Fact]
	public void release_bitmap_pixels_with_null_delegate()
	{
		//Act + Assert
		var info = new GfxImageInfo(1, 1);
		var pixels = Marshal.AllocCoTaskMem(info.BytesSize);

		using (var bitmap = new GfxBitmap())
		{
			bitmap.InstallPixels(info, pixels, info.RowBytes);
		}

		Marshal.FreeCoTaskMem(pixels);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void bitmap_and_pixmap_are_valid()
	{
		//Act
		var info = new GfxImageInfo(10, 10);
		//Assert
		using (var bitmap = new GfxBitmap(info))
		{
			bitmap.Width.Should().Be(10);
			bitmap.Height.Should().Be(10);

			var pixmap = bitmap.PeekPixels();
			pixmap.Should().NotBeNull();

			pixmap.Width.Should().Be(10);
			pixmap.Height.Should().Be(10);

			(bitmap.GetPixels() != IntPtr.Zero).Should().BeTrue();
			(pixmap.GetPixels() != IntPtr.Zero).Should().BeTrue();
			pixmap.GetPixels().Should().Be(bitmap.GetPixels());
		}
	}


	public static IEnumerable<object[]> GetSamplingData()
	{
		yield return new object[] { new GfxSamplingOptions(GfxFilterMode.Nearest, GfxMipmapMode.None) };
		yield return new object[] { new GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.None) };
		yield return new object[] { new GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.Linear) };
		yield return new object[] { new GfxSamplingOptions(GfxCubicResampler.CatmullRom) };
		yield return new object[] { new GfxSamplingOptions(GfxCubicResampler.Mitchell) };
	}

	[Theory]
	[MemberData(nameof(GetSamplingData))]
	public void bitmap_resizes(GfxSamplingOptions sampling)
	{
		//Arrange
		var srcInfo = new GfxImageInfo(200, 200);
		var dstInfo = new GfxImageInfo(100, 100);

		var srcBmp = new GfxBitmap(srcInfo);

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

		var dstBmp = srcBmp.Resize(dstInfo, sampling);
		dstBmp.Should().NotBeNull();

		dstBmp.GetPixel(25, 25).Should().Be(GfxColors.Green);
		dstBmp.GetPixel(75, 75).Should().Be(GfxColors.Blue);
	}

	[Theory]
	[InlineData(-1, -1)]
	[InlineData(0, 0)]
	[InlineData(-1, 10)]
	[InlineData(10, -1)]
	[InlineData(0, 10)]
	[InlineData(10, 0)]
	public void bitmap_does_not_crash_on_invalid_resizes(int width, int hight)
	{
		//Arrange
		using var bitmap = CreateTestBitmap();

		var newInfo = bitmap.Info;
		newInfo.Width = width;
		newInfo.Height = hight;

		//Act
		using var newBitmap = bitmap.Resize(newInfo, new GfxSamplingOptions(GfxCubicResampler.Mitchell));

		//Assert
		newBitmap.Should().BeNull();
	}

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

		//Assert
		srcBmp.GetPixel(75, 75).Should().Be(GfxColors.Green);
		srcBmp.GetPixel(175, 175).Should().Be(GfxColors.Blue);

		srcBmp.ScalePixels(dstBmp, new GfxSamplingOptions(GfxCubicResampler.Mitchell)).Should().BeTrue();

		dstBmp.GetPixel(25, 25).Should().Be(GfxColors.Green);
		dstBmp.GetPixel(75, 75).Should().Be(GfxColors.Blue);
	}

	[Fact]
	public void swizzle_red_blue_test()
	{
		//Act
		var info = new GfxImageInfo(1, 1);

		//Assert
		using (var bmp = new GfxBitmap(info))
		{
			bmp.Erase((uint)0xFACEB004);

			((uint)bmp.GetPixel(0, 0)).Should().Be((uint)0xFACEB004);

			GfxSwizzle.SwapRedBlue(bmp.GetPixels(), bmp.GetPixels(), 1);

			((uint)bmp.GetPixel(0, 0)).Should().Be((uint)0xFA04B0CE);
		}
	}

	[Fact]
	public void can_create_using_row_bytes()
	{
		//Arrange
		using var src = CreateTestBitmap();

		var xOffset = 19 * src.BytesPerPixel;
		var yOffset = 19 * src.RowBytes;
		var offset = yOffset + xOffset;

		using var bmp = new GfxBitmap();
		//Act
		bmp.InstallPixels(new GfxImageInfo(2, 2), src.GetPixels() + offset, src.RowBytes);

		//Assert
		bmp.Width.Should().Be(2);
		bmp.Height.Should().Be(2);

		bmp.GetPixel(0, 0).Should().Be(GfxColors.Red);
		bmp.GetPixel(1, 0).Should().Be(GfxColors.Green);
		bmp.GetPixel(0, 1).Should().Be(GfxColors.Blue);
		bmp.GetPixel(1, 1).Should().Be(GfxColors.Yellow);
	}

	[Fact]
	public void pixels_property_reads_the_colors()
	{
		//Arrange
		using var bitmap = CreateTestBitmap();
		//Act
		var pixels = bitmap.Pixels;

		//Assert
		for (var i = 0; i < pixels.Length; i++)
		{
			var x = i % 40;
			var y = i / 40;

			if (x < 20)
			{
				if (y < 20)
					pixels[i].Should().Be(GfxColors.Red);
				else
					pixels[i].Should().Be(GfxColors.Blue);
			}
			else
			{
				if (y < 20)
					pixels[i].Should().Be(GfxColors.Green);
				else
					pixels[i].Should().Be(GfxColors.Yellow);
			}
		}
	}

	[Fact]
	public void incorrect_pixel_size_throws_when_writing()
	{
		//Arrange
		GfxColor[] sourcePixels;
		using (var sourceBitmap = CreateTestBitmap())
		{
			sourcePixels = sourceBitmap.Pixels;
		}

		//Act
		using var bitmap = new GfxBitmap(20, 40);
		//Assert
		var ex = FluentActions.Invoking(() => bitmap.Pixels = sourcePixels).Should().ThrowExactly<ArgumentException>().Which;
		ex.ParamName.Should().Be("value");
		ex.Message.Should().Contain("800");
	}

	[Fact]
	public void pixels_property_writes_the_colors()
	{
		//Arrange
		GfxColor[] sourcePixels;
		using (var sourceBitmap = CreateTestBitmap())
		{
			sourcePixels = sourceBitmap.Pixels;
		}

		using var bitmap = new GfxBitmap(40, 40);
		bitmap.Pixels = sourcePixels;
		//Act
		var pixels = bitmap.Pixels;

		//Assert
		pixels.Should().Equal(sourcePixels);
	}

	[Fact]
	public void incorrect_pixel_location_throws_when_writing_pixel()
	{
		//Act
		using var bitmap = new GfxBitmap(20, 40);
		//Assert
		var ex = FluentActions.Invoking(() => bitmap.SetPixel(10, 100, GfxColors.Red)).Should().ThrowExactly<ArgumentOutOfRangeException>().Which;
		ex.ParamName.Should().Be("y");
	}

	[Fact]
	public void set_pixel_writes_the_color()
	{
		//Arrange
		GfxColor[] expectedPixels =
		{
			GfxColors.Red, GfxColors.Red, GfxColors.Red, GfxColors.Red,
			GfxColors.Red, GfxColors.Red, GfxColors.Green, GfxColors.Red,
			GfxColors.Red, GfxColors.Blue, GfxColors.Red, GfxColors.Red,
			GfxColors.Red, GfxColors.Red, GfxColors.Red, GfxColors.Red
		};

		using var bitmap = new GfxBitmap(4, 4);
		bitmap.Erase(GfxColors.Red);

		bitmap.SetPixel(1, 1, GfxColors.Red);
		bitmap.SetPixel(2, 1, GfxColors.Green);
		//Act
		bitmap.SetPixel(1, 2, GfxColors.Blue);

		//Assert
		bitmap.Pixels.Should().Equal(expectedPixels);
	}

	[Fact]
	public void get_pixel_span_has_correct_length()
	{
		//Arrange
		using var bmp = CreateTestBitmap();

		//Act
		var totalBytes = bmp.Info.BytesSize;

		//Assert
		bmp.GetPixelSpan().Length.Should().Be(totalBytes);
	}

	[Theory]
	[InlineData(0, 0, 40 * 40 * 4)]
	[InlineData(0, 20, 40 * 20 * 4)]
	[InlineData(39, 39, 4)]
	public void get_pixel_span_xy_has_correct_length(int x, int y, int expectedLength)
	{
		//Arrange
		using var bmp = CreateTestBitmap();
		//Act
		var span = bmp.GetPixelSpan(x, y);
		//Assert
		span.Length.Should().Be(expectedLength);
	}

	[Fact]
	public void get_pixel_span_xy_uses_stride_for_subset()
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

		//Act
		using GfxBitmap roi = new();
		//Act + Assert
		bmp.ExtractSubset(roi, new GfxRectI(0, 0, 2, 2)).Should().BeTrue();

		// the subset shares the parent buffer, so its stride is the parent's row bytes
		(roi.RowBytes > roi.Info.Width * roi.BytesPerPixel).Should().BeTrue();

		// the offset for row 1 must use the actual stride, not Width * bpp
		var full = roi.GetPixelSpan();
		var row1 = roi.GetPixelSpan(0, 1);
		(full.Length - row1.Length).Should().Be(roi.RowBytes);

		// the offset must also land on the correct pixel data
		var firstColor = MemoryMarshal.Cast<byte, GfxColor>(roi.GetPixelSpan(0, 0))[0];
		var row1Color = MemoryMarshal.Cast<byte, GfxColor>(row1)[0];
		firstColor.Should().Be(roi.GetPixel(0, 0));
		row1Color.Should().Be(roi.GetPixel(0, 1));

		// a non-zero x must offset by the column within the row (x * bpp)
		var col1 = roi.GetPixelSpan(1, 0);
		(full.Length - col1.Length).Should().Be(roi.BytesPerPixel);
		MemoryMarshal.Cast<byte, GfxColor>(col1)[0].Should().Be(roi.GetPixel(1, 0));

		// the last valid pixel of the subset must offset by both stride and column
		var last = roi.GetPixelSpan(1, 1);
		MemoryMarshal.Cast<byte, GfxColor>(last)[0].Should().Be(roi.GetPixel(1, 1));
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
		//Assert
		bmp.ExtractSubset(roi, new GfxRectI(left, top, right, bottom)).Should().BeTrue();

		// the subset is narrower than the parent, so its stride must differ
		(roi.RowBytes > roi.Info.Width * roi.BytesPerPixel).Should().BeTrue();

		for (var y = 0; y < roi.Height; y++)
		{
			for (var x = 0; x < roi.Width; x++)
			{
				var expected = UniqueColor(left + x, top + y);

				// the byte span at (x, y) must point at exactly the parent pixel
				var fromSpan = MemoryMarshal.Cast<byte, GfxColor>(roi.GetPixelSpan(x, y))[0];
				fromSpan.Should().Be(expected);

				// cross-check against the independent logical accessor
				roi.GetPixel(x, y).Should().Be(expected);
			}
		}
	}

	[Fact]
	public void get_pixel_span_handles_bottom_right_subset()
	{
		//Arrange
		// the native byte count must already exclude trailing row padding so the
		// full-image span does not read past the end of the parent buffer
		var info = new GfxImageInfo(10, 10, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);

		//Act
		using GfxBitmap roi = new();
		//Assert
		bmp.ExtractSubset(roi, new GfxRectI(9, 9, 10, 10)).Should().BeTrue();

		roi.Width.Should().Be(1);
		roi.Height.Should().Be(1);

		// a single pixel: exactly BytesPerPixel, never Height * RowBytes
		roi.GetPixelSpan().Length.Should().Be(roi.BytesPerPixel);
		roi.GetPixelSpan(0, 0).Length.Should().Be(roi.BytesPerPixel);
	}

	[Fact]
	public void get_pixel_span_last_pixel_of_subset_has_single_pixel_length()
	{
		//Arrange
		// a non-square, multi-row, multi-column subset: the span at the last
		// valid pixel must reduce to exactly one pixel, proving the offset uses
		// the real stride and column and never overruns the parent buffer
		var info = new GfxImageInfo(8, 6, GfxColorType.Rgba8888);
		using var bmp = new GfxBitmap(info);

		//Act
		using GfxBitmap roi = new();
		//Assert
		bmp.ExtractSubset(roi, new GfxRectI(5, 4, 8, 6)).Should().BeTrue();

		roi.Width.Should().Be(3);
		roi.Height.Should().Be(2);
		(roi.RowBytes > roi.Info.Width * roi.BytesPerPixel).Should().BeTrue();

		// an interior non-zero (x, y) and the extreme (Width-1, Height-1) both
		// reduce to exactly one pixel
		roi.GetPixelSpan(roi.Width - 1, roi.Height - 1).Length.Should().Be(roi.BytesPerPixel);
	}

	[Theory]
	[InlineData(-1, 0)]
	[InlineData(0, -1)]
	[InlineData(0, 40)]
	[InlineData(40, 0)]
	public void get_pixel_span_throws_for_out_of_range_coordinates(int x, int y)
	{
		//Act
		using var bmp = CreateTestBitmap();
		//Assert
		FluentActions.Invoking(() => bmp.GetPixelSpan(x, y)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void get_pixel_span_returns_empty_for_empty_bitmap()
	{
		//Act
		using var bmp = new GfxBitmap();
		//Assert
		bmp.Info.IsEmpty.Should().BeTrue();

		// an empty bitmap returns an empty span rather than throwing,
		// matching GfxPixmap.GetPixelSpan<T>; the empty short-circuit wins
		// even over out-of-range coordinates
		bmp.GetPixelSpan().Length.Should().Be(0);
		bmp.GetPixelSpan(0, 0).Length.Should().Be(0);
		bmp.GetPixelSpan(-1, 5).Length.Should().Be(0);
	}

	[Fact]
	public void get_pixel_span_returns_empty_for_unknown_color_type()
	{
		//Act
		// a non-empty buffer with an unknown color type has no pixel size, so
		// it returns an empty span rather than throwing, matching GfxPixmap
		using var bmp = new GfxBitmap(new GfxImageInfo(4, 4, GfxColorType.Unknown));
		//Assert
		bmp.Info.IsEmpty.Should().BeFalse();
		bmp.Info.BytesPerPixel.Should().Be(0);

		bmp.GetPixelSpan(0, 0).Length.Should().Be(0);
		bmp.GetPixelSpan(2, 3).Length.Should().Be(0);
		bmp.GetPixelSpan(-1, 99).Length.Should().Be(0);
	}
}
