using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxPaintTests : GfxTest
{
	public GfxPaintTests(ITestOutputHelper output)
		: base(output)
	{
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void stroke_property_values_are_correct()
	{
		//Arrange
		var paint = new GfxPaint();

		//Act
		paint.IsStroke = true;
		//Act + Assert
		paint.IsStroke.Should().BeTrue();
		paint.Style.Should().Be(GfxPaintStyle.Stroke);

		paint.IsStroke = false;
		paint.IsStroke.Should().BeFalse();
		paint.Style.Should().Be(GfxPaintStyle.Fill);
	}

	[Fact]
	public void get_fill_path_is_working()
	{
		//Arrange
		var paint = new GfxPaint();

		var rect = new GfxRect(10, 10, 30, 30);

		using var builder = new GfxPathBuilder();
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
		var paint = new GfxPaint();

		var thinRect = GfxRect.Create(20, 10, 0, 20);
		var rect = GfxRect.Create(10, 10, 20, 20);

		using var builder = new GfxPathBuilder();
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
		using (var bitmapAA = new GfxBitmap(new GfxImageInfo(200, 200)))
		using (var bitmapNoAA = new GfxBitmap(new GfxImageInfo(200, 200)))
		{
			using (var canvas = new GfxCanvas(bitmapAA))
			using (var tf = GfxTypeface.FromFamilyName(DefaultFontFamily))
			using (var paint = new GfxPaint { IsAntialias = true })
			using (var font = new GfxFont { Size = 50, Typeface = tf })
			{
				canvas.Clear(GfxColors.White);
				canvas.Scale(1, 2);
					canvas.DrawText("Skia", 10, 60, GfxTextAlign.Left, font, paint);

				try
				{
					bitmapAA.GetPixel(49, 92).Should().Be(GfxColors.Black);
					bitmapAA.GetPixel(73, 63).Should().Be(GfxColors.White);
					bitmapAA.GetPixel(100, 89).Should().Be(GfxColors.Black);
				}
				catch
				{
					WriteOutput(bitmapAA, "Bitmap with AA");

					throw;
				}
			}

			using (var canvas = new GfxCanvas(bitmapNoAA))
			using (var tf = GfxTypeface.FromFamilyName(DefaultFontFamily))
			using (var paint = new GfxPaint { })
			using (var font = new GfxFont { Size = 50, Typeface = tf })
			{
				canvas.Clear(GfxColors.White);
				canvas.Scale(1, 2);
				canvas.DrawText("Skia", 10, 60, GfxTextAlign.Left, font, paint);

				try
				{
					bitmapNoAA.GetPixel(49, 92).Should().Be(GfxColors.Black);
					bitmapNoAA.GetPixel(73, 63).Should().Be(GfxColors.White);
					bitmapNoAA.GetPixel(100, 89).Should().Be(GfxColors.Black);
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
		using var paint = new GfxPaint();
		using var clonedPaint = paint.Clone();
		using var clonedPaint2 = paint.Clone();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void get_fast_bounds_with_blur_outsets_by_three_sigma()
	{
		//Arrange
		const float sigma = 4.5f;
		using var blur = GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, sigma);
		using var paint = new GfxPaint { MaskFilter = blur };

		//Act
		var src = new GfxRect(10, 20, 110, 120);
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
		using var paint = new GfxPaint();

		//Act
		var src = new GfxRect(10, 20, 110, 120);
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
		using var paint = new GfxPaint
		{
			Style = GfxPaintStyle.Stroke,
			StrokeWidth = strokeWidth,
			StrokeJoin = GfxStrokeJoin.Round,
			StrokeCap = GfxStrokeCap.Round,
		};

		//Act
		var src = new GfxRect(10, 20, 110, 120);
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
		using var blur = GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, sigma);
		using var paint = new GfxPaint
		{
			Style = GfxPaintStyle.Stroke,
			StrokeWidth = strokeWidth,
			StrokeJoin = GfxStrokeJoin.Round,
			StrokeCap = GfxStrokeCap.Round,
			MaskFilter = blur,
		};

		//Act
		var src = new GfxRect(20, 20, 120, 120);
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
		using var blur = GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, 5f);
		using var paint = new GfxPaint { MaskFilter = blur };

		var src = new GfxRect(10, 10, 60, 60);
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
		var src = new GfxRect(0, 0, 50, 50);

		//Act
		using var fill = new GfxPaint();
		//Act + Assert
		fill.GetFastBounds(src, out _).Should().BeTrue();

		using var blur = GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, 6f);
		using var blurred = new GfxPaint { MaskFilter = blur };
		blurred.GetFastBounds(src, out _).Should().BeTrue();

		using var stroked = new GfxPaint { Style = GfxPaintStyle.Stroke, StrokeWidth = 4 };
		stroked.GetFastBounds(src, out _).Should().BeTrue();
	}

	[Fact]
	public void get_fast_bounds_matches_native_api()
	{
		//Arrange
		const float sigma = 3.25f;
		using var blur = GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, sigma);
		using var paint = new GfxPaint { MaskFilter = blur };

		//Act
		var src = new GfxRect(5, 15, 95, 135);

		//Act + Assert
		paint.GetFastBounds(src, out var managed).Should().BeTrue();

		GfxRect native;
		unsafe
		{
			SkiaApi.sk_paint_compute_fast_bounds(paint.Handle, &src, &native);
		}

		managed.Should().Be(native);
	}
}
