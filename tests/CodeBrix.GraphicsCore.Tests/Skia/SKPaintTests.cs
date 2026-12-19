using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKPaintTests : SKTest
{
	public SKPaintTests(ITestOutputHelper output)
		: base(output)
	{
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void stroke_property_values_are_correct()
	{
		//Arrange
		var paint = new SKPaint();

		//Act
		paint.IsStroke = true;
		//Act + Assert
		paint.IsStroke.Should().BeTrue();
		paint.Style.Should().Be(SKPaintStyle.Stroke);

		paint.IsStroke = false;
		paint.IsStroke.Should().BeFalse();
		paint.Style.Should().Be(SKPaintStyle.Fill);
	}

	[Fact]
	public void get_fill_path_is_working()
	{
		//Arrange
		var paint = new SKPaint();

		var rect = new SKRect(10, 10, 30, 30);

		using var builder = new SKPathBuilder();
		builder.AddRect(rect);
		var path = builder.Detach();

		//Act
		var fillPath = paint.GetFillPath(path);

		//Assert
		fillPath.Should().NotBeNull();
		fillPath.Bounds.Should().Be(rect);
		fillPath.PointCount.Should().Be(4);
	}

	[Fact]
	public void get_fill_path_is_working_with_line()
	{
		//Arrange
		var paint = new SKPaint();

		var thinRect = SKRect.Create(20, 10, 0, 20);
		var rect = SKRect.Create(10, 10, 20, 20);

		using var builder = new SKPathBuilder();
		builder.MoveTo(20, 10);
		builder.LineTo(20, 30);
		var path = builder.Detach();

		//Act
		var fillPath = paint.GetFillPath(path);

		//Act + Assert
		fillPath.Should().NotBeNull();
		fillPath.Bounds.Should().Be(thinRect);
		fillPath.PointCount.Should().Be(2);

		paint.StrokeWidth = 20;
		paint.IsStroke = true;
		var fillPath2 = paint.GetFillPath(path);

		fillPath2.Should().NotBeNull();
		fillPath2.Bounds.Should().Be(rect);
		fillPath2.PointCount.Should().Be(4 + 1); // +1 because the last point is the same as the first
		fillPath2.Points.Distinct().Count().Should().Be(4);
	}

	// Test for issue #276
	[Fact]
	public void non_anti_aliased_text_on_scaled_canvas_is_correct()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		SkipOnPlatform(IsAndroid, "TODO: figure out why the font has changed");
		//Act
		SkipOnPlatform(IsBrowser, "WASM text rendering produces slightly different pixel values");

		//Assert
		using (var bitmapAA = new SKBitmap(new SKImageInfo(200, 200)))
		using (var bitmapNoAA = new SKBitmap(new SKImageInfo(200, 200)))
		{
			using (var canvas = new SKCanvas(bitmapAA))
			using (var tf = SKTypeface.FromFamilyName(DefaultFontFamily))
			using (var paint = new SKPaint { IsAntialias = true })
			using (var font = new SKFont { Size = 50, Typeface = tf })
			{
				canvas.Clear(SKColors.White);
				canvas.Scale(1, 2);
					canvas.DrawText("Skia", 10, 60, SKTextAlign.Left, font, paint);

				try
				{
					bitmapAA.GetPixel(49, 92).Should().Be(SKColors.Black);
					bitmapAA.GetPixel(73, 63).Should().Be(SKColors.White);
					bitmapAA.GetPixel(100, 89).Should().Be(SKColors.Black);
				}
				catch
				{
					WriteOutput(bitmapAA, "Bitmap with AA");

					throw;
				}
			}

			using (var canvas = new SKCanvas(bitmapNoAA))
			using (var tf = SKTypeface.FromFamilyName(DefaultFontFamily))
			using (var paint = new SKPaint { })
			using (var font = new SKFont { Size = 50, Typeface = tf })
			{
				canvas.Clear(SKColors.White);
				canvas.Scale(1, 2);
				canvas.DrawText("Skia", 10, 60, SKTextAlign.Left, font, paint);

				try
				{
					bitmapNoAA.GetPixel(49, 92).Should().Be(SKColors.Black);
					bitmapNoAA.GetPixel(73, 63).Should().Be(SKColors.White);
					bitmapNoAA.GetPixel(100, 89).Should().Be(SKColors.Black);
				}
				catch
				{
					WriteOutput(bitmapAA, "Bitmap with AA");
					WriteOutput(bitmapNoAA, "Bitmap WITHOUT AA");

					throw;
				}
			}
		}
	}
	[Fact]
	public void clone()
	{
		//Act + Assert
		using var paint = new SKPaint();
		using var clonedPaint = paint.Clone();
		using var clonedPaint2 = paint.Clone();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void get_fast_bounds_with_blur_outsets_by_three_sigma()
	{
		//Arrange
		const float sigma = 4.5f;
		using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, sigma);
		using var paint = new SKPaint { MaskFilter = blur };

		//Act
		var src = new SKRect(10, 20, 110, 120);
		//Act + Assert
		paint.GetFastBounds(src, out var bounds).Should().BeTrue();

		// A fill paint adds no stroke inflation, so the blur mask filter outsets the
		// source rect by 3 * sigma on every edge.
		var pad = 3f * sigma;
		bounds.Left.Should().BeApproximately(src.Left - pad, 0.001f);
		bounds.Top.Should().BeApproximately(src.Top - pad, 0.001f);
		bounds.Right.Should().BeApproximately(src.Right + pad, 0.001f);
		bounds.Bottom.Should().BeApproximately(src.Bottom + pad, 0.001f);
	}

	[Fact]
	public void get_fast_bounds_fill_with_no_effects_returns_source()
	{
		//Arrange
		using var paint = new SKPaint();

		//Act
		var src = new SKRect(10, 20, 110, 120);
		//Assert
		paint.GetFastBounds(src, out var bounds).Should().BeTrue();

		// Filling with no geometry-affecting effects cannot grow the bounds.
		bounds.Should().Be(src);
	}

	[Fact]
	public void get_fast_bounds_stroke_outsets_by_half_stroke_width()
	{
		//Arrange
		const float strokeWidth = 12f;
		using var paint = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			StrokeWidth = strokeWidth,
			StrokeJoin = SKStrokeJoin.Round,
			StrokeCap = SKStrokeCap.Round,
		};

		//Act
		var src = new SKRect(10, 20, 110, 120);
		//Act + Assert
		paint.GetFastBounds(src, out var bounds).Should().BeTrue();

		// Round join and round cap give an inflation multiplier of 1, so the rect
		// outsets by strokeWidth / 2 on every edge.
		var pad = strokeWidth / 2f;
		bounds.Left.Should().BeApproximately(src.Left - pad, 0.001f);
		bounds.Top.Should().BeApproximately(src.Top - pad, 0.001f);
		bounds.Right.Should().BeApproximately(src.Right + pad, 0.001f);
		bounds.Bottom.Should().BeApproximately(src.Bottom + pad, 0.001f);
	}

	[Fact]
	public void get_fast_bounds_composes_stroke_and_blur()
	{
		//Arrange
		const float sigma = 5f;
		const float strokeWidth = 8f;
		using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, sigma);
		using var paint = new SKPaint
		{
			Style = SKPaintStyle.Stroke,
			StrokeWidth = strokeWidth,
			StrokeJoin = SKStrokeJoin.Round,
			StrokeCap = SKStrokeCap.Round,
			MaskFilter = blur,
		};

		//Act
		var src = new SKRect(20, 20, 120, 120);
		//Act + Assert
		paint.GetFastBounds(src, out var bounds).Should().BeTrue();

		// The paint composes effects: the stroke inflates by strokeWidth / 2, then the
		// blur outsets that result by 3 * sigma.
		var pad = (strokeWidth / 2f) + (3f * sigma);
		bounds.Left.Should().BeApproximately(src.Left - pad, 0.001f);
		bounds.Top.Should().BeApproximately(src.Top - pad, 0.001f);
		bounds.Right.Should().BeApproximately(src.Right + pad, 0.001f);
		bounds.Bottom.Should().BeApproximately(src.Bottom + pad, 0.001f);
	}

	[Fact]
	public void get_fast_bounds_does_not_modify_source()
	{
		//Arrange
		using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5f);
		using var paint = new SKPaint { MaskFilter = blur };

		var src = new SKRect(10, 10, 60, 60);
		//Act
		var original = src;

		//Assert
		paint.GetFastBounds(src, out _).Should().BeTrue();

		src.Should().Be(original);
	}

	[Fact]
	public void get_fast_bounds_returns_true_for_simple_paints()
	{
		//Arrange
		var src = new SKRect(0, 0, 50, 50);

		//Act
		using var fill = new SKPaint();
		//Act + Assert
		fill.GetFastBounds(src, out _).Should().BeTrue();

		using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 6f);
		using var blurred = new SKPaint { MaskFilter = blur };
		blurred.GetFastBounds(src, out _).Should().BeTrue();

		using var stroked = new SKPaint { Style = SKPaintStyle.Stroke, StrokeWidth = 4 };
		stroked.GetFastBounds(src, out _).Should().BeTrue();
	}

	[Fact]
	public void get_fast_bounds_matches_native_api()
	{
		//Arrange
		const float sigma = 3.25f;
		using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, sigma);
		using var paint = new SKPaint { MaskFilter = blur };

		//Act
		var src = new SKRect(5, 15, 95, 135);

		//Act + Assert
		paint.GetFastBounds(src, out var managed).Should().BeTrue();

		SKRect native;
		unsafe
		{
			SkiaApi.sk_paint_compute_fast_bounds(paint.Handle, &src, &native);
		}

		managed.Should().Be(native);
	}
}
