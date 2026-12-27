using System;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxAsyncReadPixelsTests : GfxTest
{
	private const int SrcSize = 8;
	private const int OffsetX = 2;
	private const int OffsetY = 1;
	private const int DstSize = 4; // srcRect = (2,1)..(6,5), read 1:1 (no rescale)

	// A distinct colour per pixel so any stride/offset/padding mistake is caught.
	private static GfxColor PatternColor(int x, int y) => new GfxColor((byte)x, (byte)y, (byte)((x * 16) + y), 255);

	private static GfxBitmap CreatePatternBitmap(int size)
	{
		var bmp = new GfxBitmap(new GfxImageInfo(size, size, GfxColorType.Rgba8888, GfxAlphaType.Premul));
		for (var y = 0; y < size; y++)
			for (var x = 0; x < size; x++)
				bmp.SetPixel(x, y, PatternColor(x, y));
		return bmp;
	}

	private static void AssertMatchesPattern(byte[] pixels, int rowBytes, int width, int height, int offsetX, int offsetY)
	{
		for (var oy = 0; oy < height; oy++)
		{
			for (var ox = 0; ox < width; ox++)
			{
				var expected = PatternColor(offsetX + ox, offsetY + oy);
				var o = (oy * rowBytes) + (ox * 4);
				pixels[o + 0].Should().Be(expected.Red);
				pixels[o + 1].Should().Be(expected.Green);
				pixels[o + 2].Should().Be(expected.Blue);
				pixels[o + 3].Should().Be(expected.Alpha);
			}
		}
	}

	private static void AssertBitmapMatchesPattern(GfxBitmap bmp, int width, int height, int offsetX, int offsetY)
	{
		for (var oy = 0; oy < height; oy++)
			for (var ox = 0; ox < width; ox++)
				bmp.GetPixel(ox, oy).Should().Be(PatternColor(offsetX + ox, offsetY + oy));
	}

	private static GfxImageInfo DstInfo => new GfxImageInfo(DstSize, DstSize, GfxColorType.Rgba8888, GfxAlphaType.Premul);
	private static GfxRectI OffsetRect => new GfxRectI(OffsetX, OffsetY, OffsetX + DstSize, OffsetY + DstSize);

	// ---- Deterministic padding-strip unit test (real GPU/raster RGBA reads are never padded) ----

	[Fact]
	public void copy_rows_strips_source_padding()
	{
		//Arrange
		const int width = 4, height = 3, bpp = 4;
		const int packed = width * bpp;    // 16
		const int srcStride = packed + 4;  // 20 -> 4 bytes of padding per row

		var src = new byte[srcStride * height];
		for (var y = 0; y < height; y++)
		{
			for (var x = 0; x < width; x++)
			{
				var o = (y * srcStride) + (x * bpp);
				src[o + 0] = (byte)x;
				src[o + 1] = (byte)y;
				src[o + 2] = (byte)((x * 16) + y);
				src[o + 3] = 255;
			}
			for (var p = packed; p < srcStride; p++)
				src[(y * srcStride) + p] = 0xEE; // poison the padding
		}

		var dst = new byte[packed * height];
		//Act
		GfxImageReadPixelsResult.CopyRows(src, srcStride, dst, packed, height);

		//Assert
		for (var y = 0; y < height; y++)
		{
			for (var x = 0; x < width; x++)
			{
				var o = (y * packed) + (x * bpp);
				dst[o + 0].Should().Be((byte)x);
				dst[o + 1].Should().Be((byte)y);
				dst[o + 2].Should().Be((byte)((x * 16) + y));
				dst[o + 3].Should().Be((byte)255);
			}
		}
		dst.Should().NotContain((byte)0xEE); // padding did not leak through
	}

	[Fact]
	public void copy_rows_without_padding_is_exact()
	{
		//Arrange
		const int stride = 8, height = 3;
		var src = new byte[stride * height];
		for (var i = 0; i < src.Length; i++)
			src[i] = (byte)(i + 1);

		var dst = new byte[stride * height];
		//Act
		GfxImageReadPixelsResult.CopyRows(src, stride, dst, stride, height);

		//Assert
		dst.Should().Equal(src);
	}

	// ---- Per-pixel correctness with an OFFSET srcRect (via a raster GfxImage; read is synchronous) ----

	[Fact]
	public void get_plane_data_matches_pattern_at_offset()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		var done = false;
		byte[] raw = null;
		//Act
		var rowBytes = 0;
		//Act + Assert
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			done = true;
			r.PlaneCount.Should().Be(1);
			rowBytes = r.GetPlaneRowBytes(0);
			(rowBytes >= DstInfo.RowBytes).Should().BeTrue(); // stride is at least the packed width
			raw = r.GetPlaneData(0).ToArray();         // raw view: length includes any padding
		});

		done.Should().BeTrue();
		AssertMatchesPattern(raw, rowBytes, DstSize, DstSize, OffsetX, OffsetY);
	}

	[Fact]
	public void copy_plane_to_matches_pattern_at_offset()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		var done = false;
		byte[] packed = null;
		//Act
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			done = true;
			packed = new byte[DstInfo.BytesSize];
			r.CopyPlaneTo(0, packed);
		});

		//Act + Assert
		done.Should().BeTrue();
		AssertMatchesPattern(packed, DstInfo.RowBytes, DstSize, DstSize, OffsetX, OffsetY);
	}

	[Fact]
	public void to_array_matches_pattern_at_offset_and_is_tightly_packed()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		var done = false;
		byte[] packed = null;
		//Act
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			done = true;
			packed = r.ToArray();
		});

		//Act + Assert
		done.Should().BeTrue();
		packed.Length.Should().Be(DstInfo.BytesSize);
		AssertMatchesPattern(packed, DstInfo.RowBytes, DstSize, DstSize, OffsetX, OffsetY);
	}

	[Fact]
	public void to_image_matches_pattern_at_offset_and_outlives_callback()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		GfxImage result = null;
		//Act
		image.RequestReadPixels(DstInfo, OffsetRect, r => result = r.ToImage());

		//Assert
		result.Should().NotBeNull();
		using (result)
		{
			result.Width.Should().Be(DstSize);
			result.Height.Should().Be(DstSize);
			using var outBmp = GfxBitmap.FromImage(result);
			AssertBitmapMatchesPattern(outBmp, DstSize, DstSize, OffsetX, OffsetY);
		}
	}

	[Fact]
	public void to_bitmap_matches_pattern_at_offset_and_outlives_callback()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		GfxBitmap result = null;
		//Act
		image.RequestReadPixels(DstInfo, OffsetRect, r => result = r.ToBitmap());

		//Act + Assert
		result.Should().NotBeNull();
		using (result)
			AssertBitmapMatchesPattern(result, DstSize, DstSize, OffsetX, OffsetY);
	}

	// ---- CopyPlaneTo destination-size edge cases ----

	[Fact]
	public void copy_plane_to_exact_destination_succeeds()
	{
		//Act + Assert
		using var bmp = CreatePatternBitmap(SrcSize);
		using var image = GfxImage.FromBitmap(bmp);

		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			var exact = new byte[DstInfo.BytesSize];
			r.CopyPlaneTo(0, exact);
			AssertMatchesPattern(exact, DstInfo.RowBytes, DstSize, DstSize, OffsetX, OffsetY);
		});
	}

	[Fact]
	public void copy_plane_to_too_small_destination_throws()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		//Act
		using var image = GfxImage.FromBitmap(bmp);

		//Assert
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			FluentActions.Invoking(() => r.CopyPlaneTo(0, new byte[DstInfo.BytesSize - 1])).Should().ThrowExactly<ArgumentException>();
			FluentActions.Invoking(() => r.CopyPlaneTo(0, Span<byte>.Empty)).Should().ThrowExactly<ArgumentException>();
		});
	}

	[Fact]
	public void copy_plane_to_oversized_destination_copies_prefix_and_leaves_tail()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		//Act
		using var image = GfxImage.FromBitmap(bmp);

		//Assert
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			const int tail = 8;
			var big = new byte[DstInfo.BytesSize + tail];
			for (var i = 0; i < big.Length; i++)
				big[i] = 0xAB;

			r.CopyPlaneTo(0, big);

			AssertMatchesPattern(big, DstInfo.RowBytes, DstSize, DstSize, OffsetX, OffsetY);
			for (var i = DstInfo.BytesSize; i < big.Length; i++)
				((int)big[i]).Should().Be(0xAB); // trailing bytes untouched
		});
	}

	[Fact]
	public void accessors_throw_for_invalid_plane_index()
	{
		//Arrange
		using var bmp = CreatePatternBitmap(SrcSize);
		//Act
		using var image = GfxImage.FromBitmap(bmp);

		//Assert
		image.RequestReadPixels(DstInfo, OffsetRect, r =>
		{
			foreach (var bad in new[] { -1, 1, 99 })
			{
				FluentActions.Invoking(() => r.GetPlaneRowBytes(bad)).Should().ThrowExactly<ArgumentOutOfRangeException>();
				FluentActions.Invoking(() => { r.GetPlaneData(bad); }).Should().ThrowExactly<ArgumentOutOfRangeException>();
				FluentActions.Invoking(() => r.CopyPlaneTo(bad, new byte[DstInfo.BytesSize])).Should().ThrowExactly<ArgumentOutOfRangeException>();
				FluentActions.Invoking(() => r.ToArray(bad)).Should().ThrowExactly<ArgumentOutOfRangeException>();
			}
		});
	}

	[Fact]
	public void request_read_pixels_throws_for_null_callback()
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888, GfxAlphaType.Premul);
		using var surface = GfxSurface.Create(info);
		//Act
		using var image = GfxImage.FromBitmap(CreatePatternBitmap(4));

		//Assert
		FluentActions.Invoking(() => surface.RequestReadPixels(info, new GfxRectI(0, 0, 4, 4), null)).Should().ThrowExactly<ArgumentNullException>();
		FluentActions.Invoking(() => image.RequestReadPixels(info, new GfxRectI(0, 0, 4, 4), null)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void request_read_pixels_invokes_callback_with_null_on_failure()
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888, GfxAlphaType.Premul);
		using var surface = GfxSurface.Create(info);
		surface.Canvas.Clear(GfxColors.Red);
		surface.Flush();

		var called = false;
		GfxImageReadPixelsResult captured = null;
		//Act
		surface.RequestReadPixels(info, new GfxRectI(0, 0, 1000, 1000), r =>
		{
			called = true;
			captured = r;
		});

		//Assert
		called.Should().BeTrue();    // raster failure delivered synchronously
		captured.Should().BeNull();
	}

	// ---- Using the result after the callback returned must throw cleanly, never crash ----

	[Fact]
	public void all_members_throw_after_callback_returns()
	{
		//Arrange
		var info = new GfxImageInfo(4, 4, GfxColorType.Rgba8888, GfxAlphaType.Premul);
		using var surface = GfxSurface.Create(info);
		surface.Canvas.Clear(GfxColors.Red);
		surface.Flush();

		GfxImageReadPixelsResult escaped = null;
		//Act
		surface.RequestReadPixels(info, new GfxRectI(0, 0, 4, 4), r => escaped = r);

		//Act + Assert
		escaped.Should().NotBeNull();
		FluentActions.Invoking(() => { _ = escaped.PlaneCount; }).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => escaped.GetPlaneRowBytes(0)).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => { escaped.GetPlaneData(0); }).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => escaped.CopyPlaneTo(0, new byte[info.BytesSize])).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => escaped.ToArray()).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => escaped.ToImage()).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => escaped.ToBitmap()).Should().ThrowExactly<ObjectDisposedException>();

		// Dispose is idempotent / safe to call again.
		escaped.Dispose();
		escaped.Dispose();
	}
}
