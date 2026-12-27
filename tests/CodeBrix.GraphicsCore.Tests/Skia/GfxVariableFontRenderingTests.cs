using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxVariableFontRenderingTests : GfxTest
{
	private static string DistortableFontPath =>
		Path.Combine (PathToFonts, "Distortable.ttf");

	private static byte[] RenderTextToBitmapBytes (GfxTypeface typeface, string text, float fontSize, int width = 256, int height = 64)
	{
		using var bmp = new GfxBitmap (new GfxImageInfo (width, height));
		using var canvas = new GfxCanvas (bmp);
		using var font = new GfxFont (typeface, fontSize);
		using var paint = new GfxPaint { Color = GfxColors.Black, IsAntialias = true };

		canvas.Clear (GfxColors.White);
		canvas.DrawText (text, 10, height / 2 + fontSize / 3, GfxTextAlign.Left, font, paint);
		canvas.Flush ();

		return bmp.Bytes;
	}

	private static int CountDifferingPixelBytes (byte[] a, byte[] b)
	{
		if (a.Length != b.Length)
			return Math.Max (a.Length, b.Length);

		int count = 0;
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] != b[i])
				count++;
		}

		return count;
	}

	private static bool PixelsDiffer (byte[] a, byte[] b) =>
		CountDifferingPixelBytes (a, b) > 0;

	[Fact]
	public void different_weight_variation_produces_different_rendering ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		// Clone with min weight
		var minPosition = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Min }
		};
		using var minTypeface = baseTypeface.Clone (minPosition);
		minTypeface.Should().NotBeNull();

		// Clone with max weight
		var maxPosition = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Max }
		};
		using var maxTypeface = baseTypeface.Clone (maxPosition);
		maxTypeface.Should().NotBeNull();

		var text = "Hello Variable";

		var minPixels = RenderTextToBitmapBytes (minTypeface, text, 32);
		var maxPixels = RenderTextToBitmapBytes (maxTypeface, text, 32);

		PixelsDiffer (minPixels, maxPixels).Should().BeTrue("Rendering with min and max variation values should produce different pixel output.");
	}

	[Fact]
	public void variation_position_is_preserved_after_clone ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var targetValue = axes[0].Min;
		var position = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = targetValue }
		};
		using var cloned = baseTypeface.Clone (position);
		cloned.Should().NotBeNull();

		// Verify the cloned typeface reports the expected variation position
		var clonedPosition = cloned.VariationDesignPosition;
		clonedPosition.Should().NotBeEmpty();
		clonedPosition[0].Value.Should().Be(targetValue);

		// And render with it to confirm it produces distinct output from the max
		var maxPosition = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Max }
		};
		using var maxTypeface = baseTypeface.Clone (maxPosition);

		var minPixels = RenderTextToBitmapBytes (cloned, "Hello Variable", 32);
		var maxPixels = RenderTextToBitmapBytes (maxTypeface, "Hello Variable", 32);

		PixelsDiffer (minPixels, maxPixels).Should().BeTrue("Cloned typeface at min should render differently from max.");
	}

	[Fact]
	public void increasing_variation_changes_ink_coverage ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var axis = axes[0];

		// Sum all pixel intensity deltas from white to measure total ink coverage
		long SumInkIntensity (byte[] pixels)
		{
			// Each pixel is 4 bytes (BGRA). Sum (255 - channel) for color channels.
			long total = 0;
			for (int i = 0; i < pixels.Length; i += 4)
			{
				total += (255 - pixels[i]) + (255 - pixels[i + 1]) + (255 - pixels[i + 2]);
			}
			return total;
		}

		var minPos = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axis.Tag, Value = axis.Min }
		};
		using var minTypeface = baseTypeface.Clone (minPos);
		var minPixels = RenderTextToBitmapBytes (minTypeface, "Hello Variable", 32);

		var maxPos = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axis.Tag, Value = axis.Max }
		};
		using var maxTypeface = baseTypeface.Clone (maxPos);
		var maxPixels = RenderTextToBitmapBytes (maxTypeface, "Hello Variable", 32);

		var minInk = SumInkIntensity (minPixels);
		var maxInk = SumInkIntensity (maxPixels);

		// Different variation values should produce measurably different ink coverage
		maxInk.Should().NotBe(minInk);
	}

	[Fact]
	public void cloned_variation_preserves_position_in_rendering ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var midValue = (axes[0].Min + axes[0].Max) / 2;
		var position = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = midValue }
		};

		// Clone twice with the same value
		using var clone1 = baseTypeface.Clone (position);
		using var clone2 = baseTypeface.Clone (position);
		clone1.Should().NotBeNull();
		clone2.Should().NotBeNull();

		var text = "Consistent";
		var pixels1 = RenderTextToBitmapBytes (clone1, text, 32);
		var pixels2 = RenderTextToBitmapBytes (clone2, text, 32);

		PixelsDiffer (pixels1, pixels2).Should().BeFalse("Two clones with the same variation value should render identically.");
	}

	[Fact]
	public void multiple_intermediate_values_produce_distinct_renderings ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var axis = axes[0];
		var step = (axis.Max - axis.Min) / 4;

		// Pick 3 distinct points along the axis
		var values = new[] { axis.Min, axis.Min + step * 2, axis.Max };
		var renderings = new byte[values.Length][];

		for (int i = 0; i < values.Length; i++)
		{
			var pos = new[] {
				new GfxFontVariationPositionCoordinate { Axis = axis.Tag, Value = values[i] }
			};
			using var typeface = baseTypeface.Clone (pos);
			typeface.Should().NotBeNull();
			renderings[i] = RenderTextToBitmapBytes (typeface, "Variation", 36);
		}

		// Each rendering should differ from the others
		PixelsDiffer (renderings[0], renderings[1]).Should().BeTrue("Min and mid variation should render differently.");
		PixelsDiffer (renderings[1], renderings[2]).Should().BeTrue("Mid and max variation should render differently.");
		PixelsDiffer (renderings[0], renderings[2]).Should().BeTrue("Min and max variation should render differently.");
	}

	[Fact]
	public void static_font_rendering_unaffected_by_variation_attempt ()
	{
		//Act
		using var staticTypeface = GfxTypeface.FromFile (Path.Combine (PathToFonts, "content-font.ttf"));
		//Act + Assert
		staticTypeface.Should().NotBeNull();

		// Verify this is a static font with no axes
		var axes = staticTypeface.VariationDesignParameters;
		axes.Should().BeEmpty();

		// Render with the static font
		var text = "Static";
		var pixels = RenderTextToBitmapBytes (staticTypeface, text, 32);

		// Attempting to clone a static font with variation should return a usable typeface
		var position = new[] {
			new GfxFontVariationPositionCoordinate { Axis = GfxFourByteTag.Parse ("wght"), Value = 700 }
		};
		using var cloned = staticTypeface.Clone (position);
		cloned.Should().NotBeNull();

		var clonedPixels = RenderTextToBitmapBytes (cloned, text, 32);
		// For a static font, the output should be the same regardless of variation
		PixelsDiffer (pixels, clonedPixels).Should().BeFalse("Static font rendering should not change with variation parameters.");
	}

	[Fact]
	public void variation_does_not_affect_glyph_count ()
	{
		//Act
		using var baseTypeface = GfxTypeface.FromFile (DistortableFontPath);
		//Act + Assert
		baseTypeface.Should().NotBeNull();

		var axes = baseTypeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var minPos = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Min }
		};
		using var minTypeface = baseTypeface.Clone (minPos);

		var maxPos = new[] {
			new GfxFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Max }
		};
		using var maxTypeface = baseTypeface.Clone (maxPos);

		using var minFont = new GfxFont (minTypeface, 32);
		using var maxFont = new GfxFont (maxTypeface, 32);

		var text = "Hello";

		// Glyph count should be the same regardless of variation
		maxFont.CountGlyphs (text).Should().Be(minFont.CountGlyphs (text));
	}
}
