using System.IO;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: SkiaSharp.HarfBuzz.Tests;

// Guards the GfxShaper.Shape glyph-extraction optimization: reading the shaping results through the
// zero-copy buffer.GetGlyphInfoSpan()/GetGlyphPositionSpan() instead of the allocating
// buffer.GlyphInfos/GlyphPositions array getters must produce a byte-for-byte identical
// GfxShaper.Result. These tests pin that equivalence so the two accessors can never silently drift.
public class GfxShaperGlyphExtractionTests : GfxTest
{
	// The zero-copy span accessors must expose exactly the same glyph data as the array getters —
	// this is the invariant the GfxShaper.Shape substitution relies on.
	[Fact]
	public void glyph_span_accessors_match_array_accessors()
	{
		//Arrange
		using var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf"));
		using var shaper = new GfxShaper(tf);
		using var font = new GfxFont { Size = 64, Typeface = tf };
		using var buffer = new Buffer();

		buffer.AddUtf8("متن متن متن");
		buffer.GuessSegmentProperties();

		// Shape in place using the shaper's own font (this is what GfxShaper.Shape does internally).
		shaper.Shape(buffer, font);

		var infoArray = buffer.GlyphInfos;
		var infoSpan = buffer.GetGlyphInfoSpan();
		var posArray = buffer.GlyphPositions;
		//Act
		var posSpan = buffer.GetGlyphPositionSpan();

		//Assert
		(infoArray.Length > 0).Should().BeTrue();
		infoSpan.Length.Should().Be(infoArray.Length);
		posSpan.Length.Should().Be(posArray.Length);

		for (var i = 0; i < infoArray.Length; i++)
		{
			infoSpan[i].Should().Be(infoArray[i]);
			posSpan[i].Should().Be(posArray[i]);
		}
	}

	// The shipped GfxShaper.Shape(Buffer, ...) result must equal, bit-for-bit, an independent oracle
	// computed from the array getters (the pre-optimization data source). Passes trivially before the
	// change (array vs array), must still pass after it (span vs array — proving the data is identical),
	// and turns red if the extraction ever diverges.
	[Theory]
	[InlineData("content-font.ttf", "متن", 0f, 0f)]
	[InlineData("content-font.ttf", "متن", 100f, 200f)]
	[InlineData("content-font.ttf", "متن متن متن", 12.5f, -7.25f)]
	[InlineData("content-font.ttf", " متن ", 3f, 3f)]
	public void shape_result_matches_array_getter_oracle(string fontFile, string text, float xOffset, float yOffset)
	{
		//Arrange
		using var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, fontFile));
		using var shaper = new GfxShaper(tf);
		using var font = new GfxFont { Size = 64, Typeface = tf };
		using var buffer = new Buffer();

		buffer.AddUtf8(text);
		buffer.GuessSegmentProperties();

		// Subject: the shipped extraction (reads the glyph spans after the optimization).
		var result = shaper.Shape(buffer, xOffset, yOffset, font);

		// Oracle: recompute from the SAME now-shaped buffer via the array getters, mirroring the exact
		// arithmetic in GfxShaper.Shape so any behavioural divergence is caught.
		var info = buffer.GlyphInfos;
		var pos = buffer.GlyphPositions;
		var len = buffer.Length;

		const int fontSizeScale = 512; // GfxShaper.FONT_SIZE_SCALE (internal)
		var textSizeY = font.Size / fontSizeScale;
		var textSizeX = textSizeY * font.ScaleX;

		var expectedCodepoints = new uint[len];
		var expectedClusters = new uint[len];
		var expectedPoints = new GfxPoint[len];
		var x = xOffset;
		var y = yOffset;
		for (var i = 0; i < len; i++)
		{
			expectedCodepoints[i] = info[i].Codepoint;
			expectedClusters[i] = info[i].Cluster;
			expectedPoints[i] = new GfxPoint(
				x + pos[i].XOffset * textSizeX,
				y - pos[i].YOffset * textSizeY);
			x += pos[i].XAdvance * textSizeX;
			y += pos[i].YAdvance * textSizeY;
		}
		//Act
		var expectedWidth = x - xOffset;

		//Assert
		(len > 0).Should().BeTrue();
		result.Codepoints.Should().Equal(expectedCodepoints);
		result.Clusters.Should().Equal(expectedClusters);
		result.Points.Should().Equal(expectedPoints);
		result.Width.Should().Be(expectedWidth);
	}

	// The empty-input boundary must remain an empty result (unchanged by the extraction change).
	[Fact]
	public void empty_text_returns_empty_result()
	{
		//Arrange
		using var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf"));
		using var shaper = new GfxShaper(tf);
		using var font = new GfxFont { Size = 64, Typeface = tf };

		//Act
		var result = shaper.Shape(string.Empty, font);

		//Assert
		result.Codepoints.Should().BeEmpty();
		result.Clusters.Should().BeEmpty();
		result.Points.Should().BeEmpty();
		result.Width.Should().Be(0f);
	}
}
