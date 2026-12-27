using System;
using System.Linq;
using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

public class HBBatchFontFuncsTests : HBTests
{
	private const string Text = "Wide, iii and MMM glyphs";

	[Theory]
	[InlineData(Direction.LeftToRight)]
	[InlineData(Direction.RightToLeft)]
	[InlineData(Direction.TopToBottom)]
	[InlineData(Direction.BottomToTop)]
	public void batch_delegates_shape_text_like_the_font_itself(Direction direction)
	{
		//Arrange
		using var font = new Font(Font);
		using var functions = new FontFunctions();
		functions.SetNominalGlyphsDelegate((_, _, count, codepoints, glyphs) =>
		{
			for (var i = 0; i < (int)count; i++)
			{
				if (!Font.TryGetNominalGlyph(codepoints[i], out glyphs[i]))
					return (uint)i;
			}
			return count;
		});
		functions.SetHorizontalGlyphAdvancesDelegate((_, _, _, glyphs, advances) => Font.GetHorizontalGlyphAdvances(glyphs).CopyTo(advances));
		functions.SetVerticalGlyphAdvancesDelegate((_, _, _, glyphs, advances) => Font.GetVerticalGlyphAdvances(glyphs).CopyTo(advances));
		font.SetFontFunctions(functions);

		//Act
		using var expected = Shape(Font, Text, direction);
		using var actual = Shape(font, Text, direction);

		//Assert
		actual.GlyphInfos.Should().Equal(expected.GlyphInfos);
		actual.GlyphPositions.Should().Equal(expected.GlyphPositions);
		expected.GlyphInfos.Select(info => info.Codepoint).Distinct().Count().Should().BeGreaterThan(5);
	}

	[Theory]
	[InlineData(Direction.LeftToRight)]
	[InlineData(Direction.TopToBottom)]
	public void batch_delegates_see_and_set_every_glyph(Direction direction)
	{
		//Arrange
		// More characters than fit into a small buffer on the stack.
		var text = string.Concat(Enumerable.Repeat("abcd", 100));
		using var font = new Font(Font);
		using var functions = new FontFunctions();
		var lengthsAreRight = true;
		functions.SetNominalGlyphsDelegate((_, _, count, codepoints, glyphs) =>
		{
			lengthsAreRight &= codepoints.Length == count && glyphs.Length == count;
			codepoints.CopyTo(glyphs);
			return count;
		});
		GlyphAdvancesDelegate advance = (_, _, count, glyphs, advances) =>
		{
			lengthsAreRight &= glyphs.Length == count && advances.Length == count;
			for (var i = 0; i < glyphs.Length; i++)
				advances[i] = (int)glyphs[i] * 10;
		};
		functions.SetHorizontalGlyphAdvancesDelegate(advance);
		functions.SetVerticalGlyphAdvancesDelegate(advance);
		font.SetFontFunctions(functions);

		//Act
		using var buffer = Shape(font, text, direction);

		//Assert
		var advancesFound = buffer.GlyphPositions.Select(position => direction == Direction.LeftToRight ? position.XAdvance : position.YAdvance);
		buffer.GlyphInfos.Select(info => info.Codepoint).Should().Equal(text.Select(c => (uint)c));
		advancesFound.Should().Equal(text.Select(c => c * 10));
		lengthsAreRight.Should().BeTrue();
	}

	[Fact]
	public void batch_delegate_can_stop_at_a_missing_glyph()
	{
		//Arrange
		using var font = new Font(Font);
		using var functions = new FontFunctions();
		functions.SetNominalGlyphsDelegate((_, _, count, codepoints, glyphs) =>
		{
			for (var i = 0; i < (int)count; i++)
			{
				if (codepoints[i] == 'x')
					return (uint)i;
				glyphs[i] = codepoints[i] + 1;
			}
			return count;
		});
		font.SetFontFunctions(functions);

		//Act
		using var buffer = Shape(font, "abxcd", Direction.LeftToRight);

		//Assert
		buffer.GlyphInfos.Select(info => info.Codepoint).Should().Equal('b', 'c', 0u, 'd', 'e');
	}

	private static Buffer Shape(Font font, string text, Direction direction)
	{
		var buffer = new Buffer();
		buffer.AddUtf8(text);
		buffer.GuessSegmentProperties();
		buffer.Direction = direction;
		font.Shape(buffer);
		return buffer;
	}
}
