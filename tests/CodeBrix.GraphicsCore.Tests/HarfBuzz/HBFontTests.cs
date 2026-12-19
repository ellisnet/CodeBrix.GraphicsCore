using System;
using System.Buffers;
using System.IO;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HbFontTests : HBTests
{
	// Variable font helpers
	private (Face face, Font font) CreateVariableFontPair ()
	{
		using var blob = Blob.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		var face = new Face (blob, 0);
		var font = new Font (face);
		return (face, font);
	}

	private (Face face, Font font) CreateMultiAxisFontPair ()
	{
		using var blob = Blob.FromFile (Path.Combine (PathToFonts, "InterVariable.ttf"));
		var face = new Face (blob, 0);
		var font = new Font (face);
		return (face, font);
	}

	// US2: Set Font Variation Values

	[Fact]
	public void can_set_variations ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axes = face.VariationAxisInfos;
			axes.Should().NotBeEmpty();

			var variations = new Variation[] {
				new Variation { Tag = axes[0].Tag, Value = axes[0].DefaultValue }
			};
			font.SetVariations (variations);
		}
	}

	[Fact]
	public void can_set_multiple_variations_simultaneously ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axes = face.VariationAxisInfos;
			axes.Should().NotBeEmpty();

			// Set all axes to their min values
			var variations = new Variation[axes.Length];
			for (int i = 0; i < axes.Length; i++) {
				variations[i] = new Variation { Tag = axes[i].Tag, Value = axes[i].MinValue };
			}
			font.SetVariations (variations);

			// Verify the coords were applied
			var coords = font.VariationCoordsNormalized;
			coords.Length.Should().Be(axes.Length);
		}
	}

	[Fact]
	public void can_set_var_coords_design ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axisCount = face.VariationAxisCount;
			(axisCount > 0).Should().BeTrue();

			var coords = new float[axisCount];
			var axes = face.VariationAxisInfos;
			for (int i = 0; i < axisCount; i++)
				coords[i] = axes[i].DefaultValue;

			font.SetVariationCoordsDesign (coords);
		}
	}

	[Fact]
	public void set_variations_on_static_font_does_not_throw ()
	{
		//Act + Assert
		using var face = new Face (Blob, 0);
		using var font = new Font (face);
		var variations = new Variation[] {
			new Variation { Tag = Tag.Parse ("wght"), Value = 400 }
		};
		font.SetVariations (variations); // Should not throw
	}

	// US3: Named Instances

	[Fact]
	public void can_set_var_named_instance ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var count = face.NamedInstanceCount;
			(count > 0).Should().BeTrue();
			font.SetVariationNamedInstance (0); // Should not throw
		}
	}

	// US4: Normalized Coordinates

	[Fact]
	public void can_set_and_get_normalized_coords ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axisCount = face.VariationAxisCount;
			(axisCount > 0).Should().BeTrue();

			// Set normalized coords (HarfBuzz uses 16.16 fixed point: 16384 = 1.0)
			var coords = new int[axisCount];
			coords[0] = 8192; // 0.5 in normalized space
			font.SetVariationCoordsNormalized (coords);

			var result = font.VariationCoordsNormalized;
			result.Length.Should().Be(axisCount);
			result[0].Should().Be(8192);
		}
	}

	[Fact]
	public void span_get_variation_coords_normalized_matches_property ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axisCount = face.VariationAxisCount;
			(axisCount > 0).Should().BeTrue();

			var coords = new int[axisCount];
			coords[0] = 8192;
			font.SetVariationCoordsNormalized (coords);

			var propertyResult = font.VariationCoordsNormalized;
			var spanBuffer = new int[axisCount];
			var written = font.GetVariationCoordsNormalized (spanBuffer);

			written.Should().Be(propertyResult.Length);
			for (int i = 0; i < propertyResult.Length; i++)
				spanBuffer[i].Should().Be(propertyResult[i]);
		}
	}

	[Fact]
	public void span_get_variation_coords_normalized_returns_written_count_when_buffer_small ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axisCount = face.VariationAxisCount;
			(axisCount > 0).Should().BeTrue();

			var coords = new int[axisCount];
			coords[0] = 4096;
			font.SetVariationCoordsNormalized (coords);

			// Pass an empty buffer — should return 0 (nothing written)
			var emptyBuffer = new int[0];
			var written = font.GetVariationCoordsNormalized (emptyBuffer);
			written.Should().Be(0);

			// Pass a full buffer — should return axis count
			var fullBuffer = new int[axisCount];
			var fullWritten = font.GetVariationCoordsNormalized (fullBuffer);
			fullWritten.Should().Be(axisCount);

			// Pass an oversized buffer — should still return axis count
			var overBuffer = new int[axisCount + 5];
			var overWritten = font.GetVariationCoordsNormalized (overBuffer);
			overWritten.Should().Be(axisCount);
		}
	}

	[Fact]
	public void span_get_variation_coords_normalized_with_undersized_buffer ()
	{
		//Act
		var (face, font) = CreateMultiAxisFontPair ();
		//Assert
		using (face)
		using (font) {
			var axisCount = face.VariationAxisCount;
			(axisCount >= 2).Should().BeTrue($"Need multi-axis font, got {axisCount}");

			var coords = new int[axisCount];
			coords[0] = 4096;
			font.SetVariationCoordsNormalized (coords);

			// Pass a buffer with 1 slot when there are multiple axes
			var buf1 = new int[1];
			var written = font.GetVariationCoordsNormalized (buf1);
			written.Should().Be(1);
		}
	}

	[Fact]
	public void set_variation_coords_design_affects_normalized_coords ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			var axes = face.VariationAxisInfos;
			axes.Should().NotBeEmpty();

			// Set design coords to min value
			var designCoords = new float[axes.Length];
			designCoords[0] = axes[0].MinValue;
			font.SetVariationCoordsDesign (designCoords);

			// Normalized coords should now be non-zero (unless min == default)
			var normalized = font.VariationCoordsNormalized;
			normalized.Length.Should().Be(axes.Length);

			// Now set to max and verify it's different
			designCoords[0] = axes[0].MaxValue;
			font.SetVariationCoordsDesign (designCoords);
			var normalized2 = font.VariationCoordsNormalized;

			if (axes[0].MinValue != axes[0].MaxValue)
				normalized2[0].Should().NotBe(normalized[0]);
		}
	}

	[Fact]
	public void negative_instance_index_throws_for_set_variation_named_instance ()
	{
		//Act
		var (face, font) = CreateVariableFontPair ();
		//Assert
		using (face)
		using (font) {
			FluentActions.Invoking(() => font.SetVariationNamedInstance (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		}
	}

	[Fact]
	public void normalized_coords_are_empty_for_static_font ()
	{
		//Arrange
		using var face = new Face (Blob, 0);
		using var font = new Font (face);
		//Act
		var coords = font.VariationCoordsNormalized;
		//Assert
		coords.Should().BeEmpty();
	}

	[Fact]
	public void span_normalized_coords_returns_zero_for_static_font ()
	{
		//Arrange
		using var face = new Face (Blob, 0);
		using var font = new Font (face);
		var buffer = new int[4];
		//Act
		var length = font.GetVariationCoordsNormalized (buffer);
		//Assert
		length.Should().Be(0);
	}

	[Fact]
	public void should_have_default_supported_shapers()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.SupportedShapers.Should().Equal(new[] { "ot" });
		}
	}

	[Fact]
	public void should_get_glyph_by_unicode()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyph('A', out var glyph).Should().BeTrue();
			glyph.Should().Be(42u);
		}
	}

	[Fact]
	public void should_have_default_scale()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.GetScale(out var xScale, out var yScale);
			(((int, int))(xScale, yScale)).Should().Be((2048, 2048));
		}
	}

	[Fact]
	public void should_get_horizontal_glyph_origin()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetHorizontalGlyphOrigin(49, out var xOrigin, out var yOrigin);
			(((int, int))(xOrigin, yOrigin)).Should().Be((0, 0));
		}
	}

	[Fact]
	public void should_get_vertical_glyph_origin()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetVerticalGlyphOrigin(49, out var xOrigin, out var yOrigin).Should().BeTrue();
			(((int, int))(xOrigin, yOrigin)).Should().Be((557, 1991));
		}
	}

	[Fact]
	public void should_get_horizontal_glyph_advance()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.GetHorizontalGlyphAdvance(49).Should().Be(1114);
		}
	}

	[Fact]
	public void should_get_vertical_glyph_advance()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.GetVerticalGlyphAdvance(49).Should().Be(-2961);
		}
	}

	[Fact]
	public void should_get_horizontal_glyph_advances()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var advances = font.GetHorizontalGlyphAdvances(new[] { 49u, 50u, 51u });
			var expected = new [] { 1114, 514, 602 };

			advances.Should().Equal(expected);
		}
	}

	[Fact]
	public void should_get_vertical_glyph_advances()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var advances = font.GetVerticalGlyphAdvances(new[] { 49u, 50u, 51u });
			var expected = new [] { -2961, -2961, -2961 };

			advances.Should().Equal(expected);
		}
	}

	[Fact]
	public void should_get_glyph_name()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyphName(49, out var name);

			name.Should().Be("H");
		}
	}

	[Fact]
	public void should_get_glyph_from_name()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyphFromName("H", out var glyph);

			glyph.Should().Be(49u);
		}
	}

	[Fact]
	public void should_get_glyph_from_string()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyphFromString("H", out var glyph).Should().BeTrue();
			glyph.Should().Be(49u);
		}
	}

	[Fact]
	public void should_convert_glyph_to_string()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var s = font.GlyphToString(49);

			s.Should().Be("H");
		}
	}

	[Fact]
	public void glyph_to_string_is_correct_with_delegate()
	{
		//Arrange
		// get an array and fill it with things
		var pool = ArrayPool<byte>.Shared;
		var buffer = pool.Rent(Font.NameBufferLength);
		for (int i = 0; i < buffer.Length; i++)
			buffer[i] = (byte)i;
		//Act
		pool.Return(buffer);

		//Assert
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var s = font.GlyphToString(49);

			s.Should().Be("H");
		}
	}

	[Fact]
	public void should_get_glyph_contour_point_for_origin()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyphContourPointForOrigin(49, 0, Direction.LeftToRight, out _, out _).Should().BeFalse();
		}
	}

	[Fact]
	public void should_get_glyph_contour_point()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.TryGetGlyphContourPoint(49, 0, out _, out _).Should().BeFalse();
		}
	}

	[Fact]
	public void should_get_glyph_advance_for_direction()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			font.GetGlyphAdvanceForDirection(49, Direction.LeftToRight, out var x, out _);

			x.Should().Be(1114);
		}
	}

	[Fact]
	public void should_get_horizontal_glyph_kerning()
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var kerning = font.GetHorizontalGlyphKerning(49, 50);

			kerning.Should().Be(0);
		}
	}

	[Theory]
	[InlineData(OpenTypeMetricsTag.UnderlineOffset, -60)]
	[InlineData(OpenTypeMetricsTag.UnderlineSize, 9)]
	[InlineData(OpenTypeMetricsTag.StrikeoutOffset, 1049)]
	[InlineData(OpenTypeMetricsTag.StrikeoutSize, 209)]
	public void should_get_open_type_metrics(OpenTypeMetricsTag tag, int expected)
	{
		using (var face = new Face(Blob, 0))
		using (var font = new Font(face))
		{
			var result = font.OpenTypeMetrics.TryGetPosition(tag, out var position);

			result.Should().BeTrue();

			position.Should().Be(expected);
		}
	}
}
