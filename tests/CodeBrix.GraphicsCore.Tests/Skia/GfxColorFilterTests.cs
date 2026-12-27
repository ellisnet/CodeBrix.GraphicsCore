using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxColorFilterTests : GfxTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void static_srgb_to_linear_is_returned_as_the_static_instance()
	{
		//Arrange
		var expected = GfxColorFilter.CreateSrgbToLinearGamma();
		//Act
		var handle = SkiaApi.sk_colorfilter_new_srgb_to_linear_gamma();
		//Assert
		try
		{
			var cs = GfxColorFilter.GetObject(handle);
			cs.Should().BeSameAs(expected);
			cs.IgnorePublicDispose.Should().BeTrue();
		}
		finally
		{
			SkiaApi.sk_refcnt_safe_unref(handle);
		}
	}

	[Fact]
	public void static_linear_to_srgb_is_returned_as_the_static_instance()
	{
		//Arrange
		var expected = GfxColorFilter.CreateLinearToSrgbGamma();
		//Act
		var handle = SkiaApi.sk_colorfilter_new_linear_to_srgb_gamma();
		//Assert
		try
		{
			var cs = GfxColorFilter.GetObject(handle);
			cs.Should().BeSameAs(expected);
			cs.IgnorePublicDispose.Should().BeTrue();
		}
		finally
		{
			SkiaApi.sk_refcnt_safe_unref(handle);
		}
	}

	[Theory]
	[InlineData(-1, 0)]
	[InlineData(-0.5f, 0)]
	[InlineData(0, 0)]
	[InlineData(0.5f, -1)]
	[InlineData(1, 1)]
	[InlineData(1.5f, 1)]
	public void lerp_returns_correct_filter(float weight, int returned)
	{
		//Arrange
		using var first = GfxColorFilter.CreateBlendMode(GfxColors.Red, GfxBlendMode.SrcOver);
		using var second = GfxColorFilter.CreateBlendMode(GfxColors.Blue, GfxBlendMode.SrcOver);
		var filters = new[] { first, second };

		//Act
		using var lerp = GfxColorFilter.CreateLerp(weight, first, second);

		//Assert
		Array.IndexOf(filters, lerp).Should().Be(returned);
	}

	[Fact]
	public void create_overdraw_with_valid_colors_returns_filter()
	{
		//Arrange
		var colors = new GfxColor[]
		{
			new GfxColor(0x00000000),
			new GfxColor(0x5A3F0099),
			new GfxColor(0x5A2D8F0F),
			new GfxColor(0x5ABFBF00),
			new GfxColor(0x5ABF6600),
			new GfxColor(0x5AFF0000)
		};

		//Act
		using var filter = GfxColorFilter.CreateOverdraw(colors);

		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void create_overdraw_with_wrong_length_throws()
	{
		//Act
		var colors = new GfxColor[] { GfxColors.Red, GfxColors.Blue };

		//Assert
		FluentActions.Invoking(() => GfxColorFilter.CreateOverdraw(colors)).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void create_overdraw_with_null_array_throws()
	{
		//Act
		GfxColor[] colors = null;

		//Assert
		FluentActions.Invoking(() => GfxColorFilter.CreateOverdraw(colors)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void create_overdraw_span_overload_works()
	{
		//Arrange
		var colors = new GfxColor[]
		{
			new GfxColor(0x00000000),
			new GfxColor(0x5A3F0099),
			new GfxColor(0x5A2D8F0F),
			new GfxColor(0x5ABFBF00),
			new GfxColor(0x5ABF6600),
			new GfxColor(0x5AFF0000)
		};

		using var filter1 = GfxColorFilter.CreateOverdraw(colors);
		//Act
		using var filter2 = GfxColorFilter.CreateOverdraw(colors.AsSpan());

		//Assert
		filter1.Should().NotBeNull();
		filter2.Should().NotBeNull();
	}

	[Fact]
	public void overdraw_filter_renders_correctly()
	{
		//Arrange
		var overdrawColors = new GfxColor[]
		{
			new GfxColor(0x00000000), // transparent - 0 draws
			new GfxColor(0x5A3F0099), // blue - 1 draw
			new GfxColor(0x5A2D8F0F), // green - 2 draws
			new GfxColor(0x5ABFBF00), // yellow - 3 draws
			new GfxColor(0x5ABF6600), // orange - 4 draws
			new GfxColor(0x5AFF0000)  // red - 5+ draws
		};

		//Act
		using var filter = GfxColorFilter.CreateOverdraw(overdrawColors);
		//Act + Assert
		filter.Should().NotBeNull();

		// Create a surface to capture overdraw counts
		var info = new GfxImageInfo(100, 100);
		using var surface = GfxSurface.Create(info);
		surface.Should().NotBeNull();
		
		using var canvas = surface.Canvas;
		canvas.Clear(GfxColors.Transparent);

		// Wrap in overdraw canvas - this tracks draw counts per pixel
		using var overdrawCanvas = new GfxOverdrawCanvas(canvas);
		using var paint = new GfxPaint();

		// Draw at different locations with known overdraw counts
		// Area at (10, 10) - drawn once
		overdrawCanvas.DrawRect(new GfxRect(10, 10, 30, 30), paint);

		// Area at (50, 10) - drawn twice (overlapping)
		overdrawCanvas.DrawRect(new GfxRect(50, 10, 70, 30), paint);
		overdrawCanvas.DrawRect(new GfxRect(50, 10, 70, 30), paint);

		// Area at (10, 50) - drawn three times
		for (int i = 0; i < 3; i++)
			overdrawCanvas.DrawRect(new GfxRect(10, 50, 30, 70), paint);

		// Now the surface alpha channel has overdraw counts
		// Apply the overdraw color filter to visualize
		using var snapshot = surface.Snapshot();
		snapshot.Should().NotBeNull();
		
		using var resultSurface = GfxSurface.Create(info);
		resultSurface.Should().NotBeNull();
		
		using var resultCanvas = resultSurface.Canvas;
		using var filterPaint = new GfxPaint { ColorFilter = filter };
		
		// Use modern DrawImage overload with GfxSamplingOptions
		resultCanvas.DrawImage(snapshot, 0, 0, GfxSamplingOptions.Default, filterPaint);

		// Read pixels and verify the filter was applied
		using var pixmap = resultSurface.PeekPixels();
		pixmap.Should().NotBeNull();

		// Verify that pixels are not all transparent (filter was applied)
		var pixel1 = pixmap.GetPixelColor(20, 20); // 1 draw - should be blue-ish
		var pixel2 = pixmap.GetPixelColor(60, 20); // 2 draws - should be green-ish
		var pixel3 = pixmap.GetPixelColor(20, 60); // 3 draws - should be yellow-ish

		// Verify colors are not transparent (filter is working)
		pixel1.Should().NotBe(GfxColors.Transparent);
		pixel2.Should().NotBe(GfxColors.Transparent);
		pixel3.Should().NotBe(GfxColors.Transparent);
		
		// Verify the colors are different from each other (overdraw mapping works)
		pixel2.Should().NotBe(pixel1);
		pixel3.Should().NotBe(pixel2);
	}
}
