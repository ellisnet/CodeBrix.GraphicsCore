using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKImageInfoTests : SKTest
{
	[Fact]
	public void methods_do_not_modify_source()
	{
		//Act
		var info = new SKImageInfo(100, 30, SKColorType.Rgb565, SKAlphaType.Unpremul);

		//Act + Assert
		info.ColorType.Should().Be(SKColorType.Rgb565);

		var copy = info.WithColorType(SKColorType.Gray8);

		info.ColorType.Should().Be(SKColorType.Rgb565);
		copy.ColorType.Should().Be(SKColorType.Gray8);
	}

	[Fact]
	public void bytes_size_throws_on_int32_overflow()
	{
		//Act
		// Width*Height*BytesPerPixel = 65536*65536*4 = 17179869184, which wraps to 0
		// as int32. Without the overflow check, downstream callers (SKImage.Create,
		// SKCodec.GetPixels) would allocate a zero-sized buffer that native code
		// then writes ~17 GB into. Guard with checked() so this throws instead.
		var info = new SKImageInfo(65536, 65536, SKColorType.Bgra8888);

		//Assert
		FluentActions.Invoking(() => info.BytesSize).Should().ThrowExactly<OverflowException>();

		// The 64-bit variant still returns the correct value.
		info.BytesSize64.Should().Be(17179869184L);
	}

	[Fact]
	public void row_bytes_throws_on_int32_overflow()
	{
		//Act
		// Width=2^30, BytesPerPixel=4 -> RowBytes mathematical product = 2^32,
		// which wraps to 0 as int32. Must throw rather than silently corrupt.
		var info = new SKImageInfo(1 << 30, 1, SKColorType.Bgra8888);

		//Assert
		FluentActions.Invoking(() => info.RowBytes).Should().ThrowExactly<OverflowException>();

		info.RowBytes64.Should().Be(1L << 32);
	}

	[Fact]
	public void bytes_size_is_exact_for_large_but_valid_dimensions()
	{
		//Act
		// Just under the int32 boundary - must compute exactly, not throw.
		// 23170*23170*4 = 2147395600 < int.MaxValue.
		var info = new SKImageInfo(23170, 23170, SKColorType.Bgra8888);

		//Assert
		info.BytesSize.Should().Be(2147395600);
		info.BytesSize64.Should().Be(2147395600L);
	}
}

public class SKRectTests : SKTest
{
	[Fact]
	public void has_correct_properties()
	{
		//Act
		var rect = new SKRect(15, 25, 55, 75);

		//Assert
		rect.Left.Should().Be(15f);
		rect.Top.Should().Be(25f);
		rect.Right.Should().Be(55f);
		rect.Bottom.Should().Be(75f);

		rect.Width.Should().Be(40f);
		rect.Height.Should().Be(50f);

		rect.MidX.Should().Be(35f);
		rect.MidY.Should().Be(50f);
	}

	[Fact]
	public void offsets_correctly()
	{
		//Arrange
		var expected = new SKRect(25, 30, 65, 80);

		var rect1 = new SKRect(15, 25, 55, 75);
		rect1.Location = new SKPoint(25, 30);

		var rect2 = new SKRect(15, 25, 55, 75);
		//Act
		rect2.Offset (10, 5);

		//Assert
		rect1.Should().Be(expected);
		rect2.Should().Be(expected);
	}

	[Fact]
	public void inflates_correctly()
	{
		//Act
		var rect = new SKRect(15, 25, 55, 75);

		//Act + Assert
		rect.Left.Should().Be(15f);
		rect.Top.Should().Be(25f);
		rect.Right.Should().Be(55f);
		rect.Bottom.Should().Be(75f);

		rect.Inflate(10, 20);

		rect.Left.Should().Be(5f);
		rect.Top.Should().Be(5f);
		rect.Right.Should().Be(65f);
		rect.Bottom.Should().Be(95f);
	}

	[Fact]
	public void standardize_correctly()
	{
		//Act
		var rect = new SKRect(5, 5, 15, 15);
		//Act + Assert
		rect.Width.Should().Be(10);
		rect.Height.Should().Be(10);

		rect.Standardized.Should().Be(rect);

		var negW = new SKRect(15, 5, 5, 15);
		negW.Width.Should().Be(-10);
		negW.Height.Should().Be(10);
		negW.Standardized.Should().Be(rect);

		var negH = new SKRect(5, 15, 15, 5);
		negH.Width.Should().Be(10);
		negH.Height.Should().Be(-10);
		negH.Standardized.Should().Be(rect);

		var negWH = new SKRect(15, 15, 5, 5);
		negWH.Width.Should().Be(-10);
		negWH.Height.Should().Be(-10);
		negWH.Standardized.Should().Be(rect);
	}

	[Theory]
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 5, 10, /*result:*/ 5 + 5, 5 + 0, 10, 20)] // tall image in a square frame
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 10, 5, /*result:*/ 5 + 0, 5 + 5, 20, 10)] // wide image in a square frame
	public void aspect_fit_is_correct(float rX, float rY, float rW, float rH, float sW, float sH, float eX, float eY, float eW, float eH)
	{
		//Arrange
		var expected = SKRect.Create(eX, eY, eW, eH);

		var bigRect = SKRect.Create(rX, rY, rW, rH);
		var imageSize = new SKSize(sW, sH);

		//Act
		var fit = bigRect.AspectFit(imageSize);

		//Assert
		fit.Should().Be(expected);
	}

	[Theory]
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 5, 10, /*result:*/ 5 + 0, 5 - 10, 20, 40)] // tall image in a square frame
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 10, 5, /*result:*/ 5 - 10, 5 + 0, 40, 20)] // wide image in a square frame
	[InlineData(/*frame:*/ 0, 0, 1024, 767, /*size:*/ 1024, 1024, /*result:*/ 0, -128.5f, 1024, 1024)] // #2562
	public void aspect_fill_is_correct(float rX, float rY, float rW, float rH, float sW, float sH, float eX, float eY, float eW, float eH)
	{
		//Arrange
		var expected = SKRect.Create(eX, eY, eW, eH);

		var bigRect = SKRect.Create(rX, rY, rW, rH);
		var imageSize = new SKSize(sW, sH);

		//Act
		var fit = bigRect.AspectFill(imageSize);

		//Assert
		fit.Should().Be(expected);
	}
}

public class SKRectITests : SKTest
{
	[Theory]
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 5, 10, /*result:*/ 5 + 5, 5 + 0, 10, 20)] // tall image in a square frame
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 10, 5, /*result:*/ 5 + 0, 5 + 5, 20, 10)] // wide image in a square frame
	public void aspect_fit_is_correct(int rX, int rY, int rW, int rH, int sW, int sH, int eX, int eY, int eW, int eH)
	{
		//Arrange
		var expected = SKRectI.Create(eX, eY, eW, eH);

		var bigRect = SKRectI.Create(rX, rY, rW, rH);
		var imageSize = new SKSizeI(sW, sH);

		//Act
		var fit = bigRect.AspectFit(imageSize);

		//Assert
		fit.Should().Be(expected);
	}

	[Theory]
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 5, 10, /*result:*/ 5 + 0, 5 - 10, 20, 40)] // tall image in a square frame
	[InlineData(/*frame:*/ 5, 5, 20, 20, /*size:*/ 10, 5, /*result:*/ 5 - 10, 5 + 0, 40, 20)] // wide image in a square frame
	[InlineData(/*frame:*/ 0, 0, 1024, 767, /*size:*/ 1024, 1024, /*result:*/ 0, -129f, 1024, 1024)] // #2562
	public void aspect_fill_is_correct(int rX, int rY, int rW, int rH, int sW, int sH, int eX, int eY, int eW, int eH)
	{
		//Arrange
		var expected = SKRectI.Create(eX, eY, eW, eH);

		var bigRect = SKRectI.Create(rX, rY, rW, rH);
		var imageSize = new SKSizeI(sW, sH);

		//Act
		var fit = bigRect.AspectFill(imageSize);

		//Assert
		fit.Should().Be(expected);
	}

	[Fact]
	public void ceiling_works_as_expected()
	{
		//Assert
		SKRectI.Ceiling(new SKRect(5.5f, 5.5f, 20.5f, 20.5f)).Should().Be(new SKRectI(6, 6, 21, 21));
		SKRectI.Ceiling(new SKRect(5.5f, 5.5f, 20.5f, 20.5f), true).Should().Be(new SKRectI(5, 5, 21, 21));
		SKRectI.Ceiling(new SKRect(5.4f, 5.6f, 20.4f, 20.6f)).Should().Be(new SKRectI(6, 6, 21, 21));
		SKRectI.Ceiling(new SKRect(5.4f, 5.6f, 20.4f, 20.6f), true).Should().Be(new SKRectI(5, 5, 21, 21));
		SKRectI.Ceiling(new SKRect(20.4f, 20.6f, 5.4f, 5.6f)).Should().Be(new SKRectI(21, 21, 6, 6));
		SKRectI.Ceiling(new SKRect(20.4f, 20.6f, 5.4f, 5.6f), true).Should().Be(new SKRectI(21, 21, 5, 5));
	}

	[Fact]
	public void floor_works_as_expected()
	{
		//Assert
		SKRectI.Floor(new SKRect(5.5f, 5.5f, 20.5f, 20.5f)).Should().Be(new SKRectI(5, 5, 20, 20));
		SKRectI.Floor(new SKRect(5.5f, 5.5f, 20.5f, 20.5f), true).Should().Be(new SKRectI(6, 6, 20, 20));
		SKRectI.Floor(new SKRect(5.4f, 5.6f, 20.4f, 20.6f)).Should().Be(new SKRectI(5, 5, 20, 20));
		SKRectI.Floor(new SKRect(5.4f, 5.6f, 20.4f, 20.6f), true).Should().Be(new SKRectI(6, 6, 20, 20));
		SKRectI.Floor(new SKRect(20.4f, 20.6f, 5.4f, 5.6f)).Should().Be(new SKRectI(20, 20, 5, 5));
		SKRectI.Floor(new SKRect(20.4f, 20.6f, 5.4f, 5.6f), true).Should().Be(new SKRectI(20, 20, 6, 6));
	}

	[Fact]
	public void round_works_as_expected()
	{
		//Assert
		SKRectI.Round(new SKRect(5.51f, 5.51f, 20.51f, 20.51f)).Should().Be(new SKRectI(6, 6, 21, 21));
		SKRectI.Round(new SKRect(5.41f, 5.61f, 20.41f, 20.61f)).Should().Be(new SKRectI(5, 6, 20, 21));
		SKRectI.Round(new SKRect(20.41f, 20.61f, 5.41f, 5.61f)).Should().Be(new SKRectI(20, 21, 5, 6));
	}
}
