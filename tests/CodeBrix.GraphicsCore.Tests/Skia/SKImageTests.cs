using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKImageTests : SKTest
{

	[Fact]
	public void test_not_lazy_image()
	{
		//Act
		var bitmap = CreateTestBitmap();
		//Act + Assert
		bitmap.Should().NotBeNull();

		var image = SKImage.FromBitmap(bitmap);
		image.Should().NotBeNull();

		image.IsLazyGenerated.Should().BeFalse();
	}

	[Fact]
	public void failed_raster_create_does_not_leak_pixel_buffer()
	{
		//Arrange
		// The leak is measured via System.Diagnostics.Process.PrivateMemorySize64, which is
		// not supported on WASM (no System.Diagnostics.Process), iOS or Mac Catalyst. The fix
		// itself is platform-agnostic and still exercised by the desktop and Android legs.
		SkipOnPlatform(IsBrowser || IsIOS || IsMacCatalyst,
			"System.Diagnostics.Process.PrivateMemorySize64 is not supported on WASM, iOS or Mac Catalyst");

		//Act
		// An Rgba8888 info with an Unknown alpha type has a positive BytesSize but is
		// rejected by Skia, so sk_image_new_raster returns null. SKImage.Create must free
		// the CoTaskMem pixel buffer it allocated, otherwise every failed call leaks it.
		var info = new SKImageInfo(1024, 1024, SKColorType.Rgba8888, SKAlphaType.Unknown);
		//Act + Assert
		(info.BytesSize > 0).Should().BeTrue();

		// sanity: creation really does fail for this info
		SKImage.Create(info).Should().BeNull();

		CollectGarbage();

		using var process = System.Diagnostics.Process.GetCurrentProcess();
		process.Refresh();
		var before = process.PrivateMemorySize64;

		const int count = 200;
		for (var i = 0; i < count; i++)
		{
			var image = SKImage.Create(info);
			image.Should().BeNull();
		}

		CollectGarbage();

		process.Refresh();
		var grownBytes = process.PrivateMemorySize64 - before;
		var allocatedBytes = (long)count * info.BytesSize; // ~400 MB if leaked

		// If the buffer leaks, growth is a large fraction of allocatedBytes. When freed
		// correctly, growth stays near zero. Use a generous threshold to avoid flakiness.
		(grownBytes < allocatedBytes / 4).Should().BeTrue($"Private memory grew {grownBytes / (1024 * 1024)} MB over {count} failed SKImage.Create calls (~{allocatedBytes / (1024 * 1024)} MB allocated) - the pixel buffer is leaking.");
	}

	[Fact]
	public void immutable_bitmaps_are_not_copied()
	{
		//Arrange
		// create "pixel data"
		var pixelData = new SKBitmap(100, 100);
		pixelData.Erase(SKColors.Red);

		// create text bitmap
		var bitmap = new SKBitmap();
		bitmap.InstallPixels(pixelData.PeekPixels());

		// mark it as immutable
		bitmap.SetImmutable();

		//Act
		// create an image
		var image = SKImage.FromBitmap(bitmap);
		//Act + Assert
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(SKColors.Red);

		// modify the "pixel data"
		pixelData.Erase(SKColors.Blue);

		// ensure that the pixels are modified
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(SKColors.Blue);
	}

	[Fact]
	public void mutable_bitmaps_are_copied()
	{
		//Arrange
		var bitmap = new SKBitmap(100, 100);
		bitmap.Erase(SKColors.Red);

		//Act
		var image = SKImage.FromBitmap(bitmap);
		//Act + Assert
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(SKColors.Red);

		bitmap.Erase(SKColors.Blue);
		image.PeekPixels().GetPixelColor(50, 50).Should().Be(SKColors.Red);
	}

	[Fact]
	public void release_image_pixels_was_invoked()
	{
		//Act
		bool released = false;

		//Act + Assert
		var onRelease = new SKImageRasterReleaseDelegate((addr, ctx) =>
		{
			Marshal.FreeCoTaskMem(addr);
			released = true;
			ctx.Should().Be("RELEASING!");
		});

		var info = new SKImageInfo(1, 1);
		var pixels = Marshal.AllocCoTaskMem(info.BytesSize);

		using (var pixmap = new SKPixmap(info, pixels))
		using (var image = SKImage.FromPixels(pixmap, onRelease, "RELEASING!"))
		{
			image.IsTextureBacked.Should().BeFalse();
			var raster = image.ToRasterImage();
			raster.Should().BeSameAs(image);
		}

		released.Should().BeTrue("The SKImageRasterReleaseDelegate was not called.");
	}

	[Fact]
	public void does_not_crash_when_decoding_invalid_path()
	{
		//Act
		var path = Path.Combine(PathToImages, "file-does-not-exist.png");

		//Assert
		SKImage.FromEncodedData(path).Should().BeNull();
	}

	[Fact]
	public void test_from_pixel_copy_int_ptr()
	{
		using (var bmp = CreateTestBitmap())
		using (var image = SKImage.FromPixelCopy(bmp.Info, bmp.GetPixels(out var length)))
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
			using (var image = SKImage.FromPixelCopy(bmp.Info, dst))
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
			(new SKImageInfo(3, 2, SKColorType.Bgra8888, SKAlphaType.Premul), 12, 24),
			(new SKImageInfo(3, 2, SKColorType.Rgba8888, SKAlphaType.Unpremul), 20, 40),
			(new SKImageInfo(3, 2, SKColorType.Gray8, SKAlphaType.Opaque), 3, 6),
			(new SKImageInfo(3, 2, SKColorType.Bgra8888, SKAlphaType.Premul), 12, 23),
			(new SKImageInfo(3, 2, SKColorType.Bgra8888, SKAlphaType.Premul), 11, 24),
			(SKImageInfo.Empty, 0, 0),
		};

		//Assert
		foreach (var (info, rowBytes, length) in cases)
		{
			var pixels = new byte[length];
			for (var i = 0; i < pixels.Length; i++)
				pixels[i] = (byte)(i * 17 + 3);

			using var data = SKData.CreateCopy(pixels);
			using var expected = SKImage.FromPixels(info, data, rowBytes);
			using var actualArray = SKImage.FromPixelCopy(info, pixels, rowBytes);
			using var actualSpan = SKImage.FromPixelCopy(info, pixels.AsSpan(), rowBytes);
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
		var info = new SKImageInfo(1, 1);
		//Assert
		FluentActions.Invoking(() => SKImage.FromPixelCopy(info, (byte[])null)).Should().ThrowExactly<ArgumentNullException>();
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
			using (var image = SKImage.FromPixelCopy(bmp.Info, stream))
			{
				ValidateTestPixmap(image.PeekPixels());
			}
		}
	}

	public static IEnumerable<object[]> GetSamplingData()
	{
		yield return new object[] { new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None) };
		yield return new object[] { new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None) };
		yield return new object[] { new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear) };
		yield return new object[] { new SKSamplingOptions(SKCubicResampler.CatmullRom) };
		yield return new object[] { new SKSamplingOptions(SKCubicResampler.Mitchell) };
	}

	[Theory]
	[MemberData(nameof(GetSamplingData))]
	public void can_scale_pixels(SKSamplingOptions sampling)
	{
		//Arrange
		var srcInfo = new SKImageInfo(200, 200);
		var dstInfo = new SKImageInfo(100, 100);

		var srcSurface = SKSurface.Create(srcInfo);
		var dstBmp = new SKBitmap(dstInfo);

		using (var paint = new SKPaint { Color = SKColors.Green })
		{
			srcSurface.Canvas.Clear(SKColors.Blue);
			srcSurface.Canvas.DrawRect(new SKRect(0, 0, 100, 200), paint);
		}

		var srcImage = srcSurface.Snapshot();
		var srcPix = srcImage.PeekPixels();
		//Act
		var dstPix = dstBmp.PeekPixels();

		//Assert
		srcPix.GetPixelColor(75, 75).Should().Be(SKColors.Green);
		srcPix.GetPixelColor(175, 175).Should().Be(SKColors.Blue);

		srcImage.ScalePixels(dstPix, sampling).Should().BeTrue();

		dstBmp.GetPixel(25, 25).Should().Be(SKColors.Green);
		dstBmp.GetPixel(75, 75).Should().Be(SKColors.Blue);
	}

	[Fact]
	public void encoding_does_not_keep_reference()
	{
		//Arrange
		var bitmap = CreateTestBitmap();
		//Act
		var image = SKImage.FromBitmap(bitmap);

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
		var image = SKImage.FromBitmap(bitmap);

		DoEncode(out var handle, out var weakData);

		CollectGarbage();

		//Act
		SKHandleDictionaryTestHelpers.AssertCollected(handle, weakData);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		void DoEncode(out IntPtr dataHandle, out WeakReference dataRef)
		{
			var result = image.Encode();
			result.Should().NotBeNull();
			result.GetReferenceCount().Should().Be(1);

			SKHandleDictionaryTestHelpers.Track(result, out dataHandle, out dataRef);
		}
	}

	[Fact]
	public void from_picture_does_not_crash()
	{
		//Act + Assert
		using var picture = CreateTestPicture();

		using var image = SKImage.FromPicture(picture, new SKSizeI(40, 40));

		using var data = image.Encode(SKEncodedImageFormat.Png, 100);
		using var bmp = SKBitmap.Decode(data);
		
		ValidateTestBitmap(bmp);
	}
}
