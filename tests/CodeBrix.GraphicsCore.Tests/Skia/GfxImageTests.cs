using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxImageTests : GfxTest
{

	[Fact]
	public void test_not_lazy_image()
	{
		//Act
		var bitmap = CreateTestBitmap();
		//Act + Assert
		bitmap.Should().NotBeNull();

		var image = GfxImage.FromBitmap(bitmap);
		image.Should().NotBeNull();

		image.IsLazyGenerated.Should().BeFalse();
	}

	[Fact]
	public void immutable_bitmaps_are_not_copied()
	{
		//Arrange
		// create "pixel data"
		var pixelData = new GfxBitmap(100, 100);
		pixelData.Erase(GfxColors.Red);

		// create text bitmap
		var bitmap = new GfxBitmap();
		bitmap.InstallPixels(pixelData.PeekPixels());

		// mark it as immutable
		bitmap.SetImmutable();

		//Act
		// create an image
		var image = GfxImage.FromBitmap(bitmap);
		//Act + Assert
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(GfxColors.Red);

		// modify the "pixel data"
		pixelData.Erase(GfxColors.Blue);

		// ensure that the pixels are modified
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(GfxColors.Blue);
	}

	[Fact]
	public void mutable_bitmaps_are_copied()
	{
		//Arrange
		var bitmap = new GfxBitmap(100, 100);
		bitmap.Erase(GfxColors.Red);

		//Act
		var image = GfxImage.FromBitmap(bitmap);
		//Act + Assert
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(GfxColors.Red);

		bitmap.Erase(GfxColors.Blue);
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void release_image_pixels_was_invoked()
	{
		//Act
		bool released = false;

		//Act + Assert
		var onRelease = new GfxImageRasterReleaseDelegate((addr, ctx) =>
		{
			Marshal.FreeCoTaskMem(addr);
			released = true;
			ctx.Should().Be("RELEASING!");
		});

		var info = new GfxImageInfo(1, 1);
		var pixels = Marshal.AllocCoTaskMem(info.BytesSize);

		using (var pixmap = new GfxPixmap(info, pixels))
		using (var image = GfxImage.FromPixels(pixmap, onRelease, "RELEASING!"))
		{
			image.IsTextureBacked.Should().BeFalse();
			var raster = image.ToRasterImage();
			raster.Should().BeSameAs(image);
		}

		released.Should().BeTrue("The GfxImageRasterReleaseDelegate was not called.");
	}

	[Fact]
	public void does_not_crash_when_decoding_invalid_path()
	{
		//Act
		var path = Path.Combine(PathToImages, "file-does-not-exist.png");

		//Assert
		GfxImage.FromEncodedData(path).Should().BeNull();
	}

	[Fact]
	public void test_from_pixel_copy_int_ptr()
	{
		using (var bmp = CreateTestBitmap())
		using (var image = GfxImage.FromPixelCopy(bmp.Info, bmp.GetPixels(out var length)))
		{
			ValidateTestPixmap(image.PeekPixels());
		}
	}

	[Fact]
	public void test_from_pixel_copy_byte_array()
	{
		using (var bmp = CreateTestBitmap())
		{
			var px = bmp.GetPixels(out var length);
			var dst = new byte[(int)length];
			Marshal.Copy(px, dst, 0, (int)length);
			using (var image = GfxImage.FromPixelCopy(bmp.Info, dst))
			{
				ValidateTestPixmap(image.PeekPixels());
			}
		}
	}

	[Fact]
	public void from_pixel_copy_managed_buffers_match_data_backed_images()
	{
		//Act
		var cases = new[] {
			(new GfxImageInfo(3, 2, GfxColorType.Bgra8888, GfxAlphaType.Premul), 12, 24),
			(new GfxImageInfo(3, 2, GfxColorType.Rgba8888, GfxAlphaType.Unpremul), 20, 40),
			(new GfxImageInfo(3, 2, GfxColorType.Gray8, GfxAlphaType.Opaque), 3, 6),
			(new GfxImageInfo(3, 2, GfxColorType.Bgra8888, GfxAlphaType.Premul), 12, 23),
			(new GfxImageInfo(3, 2, GfxColorType.Bgra8888, GfxAlphaType.Premul), 11, 24),
			(GfxImageInfo.Empty, 0, 0),
		};

		//Assert
		foreach (var (info, rowBytes, length) in cases)
		{
			var pixels = new byte[length];
			for (var i = 0; i < pixels.Length; i++)
				pixels[i] = (byte)(i * 17 + 3);

			using var data = GfxData.CreateCopy(pixels);
			using var expected = GfxImage.FromPixels(info, data, rowBytes);
			using var actualArray = GfxImage.FromPixelCopy(info, pixels, rowBytes);
			using var actualSpan = GfxImage.FromPixelCopy(info, pixels.AsSpan(), rowBytes);
			pixels.AsSpan().Fill(0);

			(actualArray is null).Should().Be(expected is null);
			(actualSpan is null).Should().Be(expected is null);

			if (expected is not null)
			{
				using var expectedPixels = expected.PeekPixels();
				using var arrayPixels = actualArray.PeekPixels();
				using var spanPixels = actualSpan.PeekPixels();
				expectedPixels.GetPixelSpan().SequenceEqual(arrayPixels.GetPixelSpan()).Should().BeTrue();
				expectedPixels.GetPixelSpan().SequenceEqual(spanPixels.GetPixelSpan()).Should().BeTrue();
			}
		}
	}

	[Fact]
	public void from_pixel_copy_byte_array_preserves_null_validation()
	{
		//Act
		var info = new GfxImageInfo(1, 1);
		//Assert
		FluentActions.Invoking(() => GfxImage.FromPixelCopy(info, (byte[])null)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void test_from_pixel_copy_stream()
	{
		using (var bmp = CreateTestBitmap())
		{
			var px = bmp.GetPixels(out var length);
			var dst = new byte[(int)length];
			Marshal.Copy(px, dst, 0, (int)length);
			using (var stream = new MemoryStream(dst))
			using (var image = GfxImage.FromPixelCopy(bmp.Info, stream))
			{
				ValidateTestPixmap(image.PeekPixels());
			}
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
	public void can_scale_pixels(GfxSamplingOptions sampling)
	{
		//Arrange
		var srcInfo = new GfxImageInfo(200, 200);
		var dstInfo = new GfxImageInfo(100, 100);

		var srcSurface = GfxSurface.Create(srcInfo);
		var dstBmp = new GfxBitmap(dstInfo);

		using (var paint = new GfxPaint { Color = GfxColors.Green })
		{
			srcSurface.Canvas.Clear(GfxColors.Blue);
			srcSurface.Canvas.DrawRect(new GfxRect(0, 0, 100, 200), paint);
		}

		var srcImage = srcSurface.Snapshot();
		var srcPix = srcImage.PeekPixels();
		//Act
		var dstPix = dstBmp.PeekPixels();

		//Assert
		srcPix.GetPixelColor(75, 75).Should().Be(GfxColors.Green);
		srcPix.GetPixelColor(175, 175).Should().Be(GfxColors.Blue);

		srcImage.ScalePixels(dstPix, sampling).Should().BeTrue();

		dstBmp.GetPixel(25, 25).Should().Be(GfxColors.Green);
		dstBmp.GetPixel(75, 75).Should().Be(GfxColors.Blue);
	}

	[Fact]
	public void encoding_does_not_keep_reference()
	{
		//Arrange
		var bitmap = CreateTestBitmap();
		//Act
		var image = GfxImage.FromBitmap(bitmap);

		//Act + Assert
		image.EncodedData.Should().BeNull();

		var result = image.Encode();
		result.Should().NotBeNull();
		result.GetReferenceCount().Should().Be(1);
	}

	[Fact]
	public void data_created_by_image_expires_after_finalizers()
	{
		//Arrange
		SkipOnMono();

		var bitmap = CreateTestBitmap();
		var image = GfxImage.FromBitmap(bitmap);

		DoEncode(out var handle, out var weakData);

		CollectGarbage();

		//Act
		GfxHandleDictionaryTestHelpers.AssertCollected(handle, weakData);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		void DoEncode(out IntPtr dataHandle, out WeakReference dataRef)
		{
			var result = image.Encode();
			result.Should().NotBeNull();
			result.GetReferenceCount().Should().Be(1);

			GfxHandleDictionaryTestHelpers.Track(result, out dataHandle, out dataRef);
		}
	}

	[Fact]
	public void from_picture_does_not_crash()
	{
		//Act + Assert
		using var picture = CreateTestPicture();

		using var image = GfxImage.FromPicture(picture, new GfxSizeI(40, 40));

		using var data = image.Encode(GfxEncodedImageFormat.Png, 100);
		using var bmp = GfxBitmap.Decode(data);
		
		ValidateTestBitmap(bmp);
	}
}
