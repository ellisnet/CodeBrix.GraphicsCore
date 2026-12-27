using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxFontTests : GfxTest
{
	[Theory]
	[InlineData(GfxTextEncoding.Utf8)]
	[InlineData(GfxTextEncoding.Utf16)]
	[InlineData(GfxTextEncoding.Utf32)]
	public void count_glyphs_returns_the_correct_number_of_glyphs_for_ascii(GfxTextEncoding encoding)
	{
		//Arrange
		using var font = new GfxFont();

		var bytes = StringUtilities.GetEncodedText("a", encoding);
		//Act
		var count = font.CountGlyphs(bytes, encoding);
		//Assert
		count.Should().Be(1);
	}

	[Theory]
	[InlineData(GfxTextEncoding.Utf8)]
	[InlineData(GfxTextEncoding.Utf16)]
	[InlineData(GfxTextEncoding.Utf32)]
	public void count_glyphs_returns_the_correct_number_of_glyphs_for_unicode(GfxTextEncoding encoding)
	{
		//Arrange
		using var font = new GfxFont();

		var bytes = StringUtilities.GetEncodedText("ä", encoding);
		//Act
		var count = font.CountGlyphs(bytes, encoding);
		//Assert
		count.Should().Be(1);
	}

	[Fact]
	public unsafe void unichar_count_returns_correct_count()
	{
		//Arrange
		var text = new uint[] { 79 };
		var count = text.Length * sizeof(uint);

		//Act
		using var font = new GfxFont();

		//Assert
		fixed (uint* t = text)
		{
			font.CountGlyphs((IntPtr)t, count, GfxTextEncoding.Utf32).Should().Be(1);

			var glyphs = font.GetGlyphs((IntPtr)t, count, GfxTextEncoding.Utf32);
			glyphs.Should().ContainSingle();
		}
	}

	[Fact]
	public void count_glyphs_returns_the_correct_number_of_glyphs_for_emtpty_string()
	{
		//Act
		using var font = new GfxFont();

		//Assert
		font.CountGlyphs("").Should().Be(0);
	}

	[Fact]
	public void count_glyphs_succeeds_for_null_pointer_zero_length()
	{
		//Act
		using var font = new GfxFont();

		//Assert
		font.CountGlyphs(IntPtr.Zero, 0, GfxTextEncoding.Utf16).Should().Be(0);
	}

	[Fact]
	public void count_glyphs_throws_for_null_pointer()
	{
		//Act
		using var font = new GfxFont();

		//Assert
		FluentActions.Invoking(() => font.CountGlyphs(IntPtr.Zero, 123, GfxTextEncoding.Utf16)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Theory]
	[InlineData(1)]
	[InlineData(3)]
	public unsafe void text_methods_reject_incomplete_glyph_ids(int length)
	{
		//Arrange
		using var font = new GfxFont();
		using var path = new GfxPath();
		//Act
		var text = new byte[length];

		//Assert
		FluentActions.Invoking(() => font.CountGlyphs(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetGlyphs(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetGlyphs(text, GfxTextEncoding.GlyphId, new ushort[1])).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.MeasureText(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetGlyphPositions(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetGlyphOffsets(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetGlyphWidths(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetTextPath(text, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetTextPath(text, GfxTextEncoding.GlyphId, new GfxPoint[1])).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.GetTextPathOnPath(text, GfxTextEncoding.GlyphId, path)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");

		fixed (byte* ptr = text)
		{
			var address = (IntPtr)ptr;
			FluentActions.Invoking(() => font.CountGlyphs(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetGlyphs(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.MeasureText(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetGlyphPositions(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetGlyphOffsets(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetGlyphWidths(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetTextPath(address, length, GfxTextEncoding.GlyphId)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetTextPath(address, length, GfxTextEncoding.GlyphId, new GfxPoint[1])).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.GetTextPathOnPath(address, length, GfxTextEncoding.GlyphId, path)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		}
	}

	[Theory]
	[InlineData(GfxTextEncoding.Utf8)]
	[InlineData(GfxTextEncoding.Utf16)]
	[InlineData(GfxTextEncoding.Utf32)]
	[InlineData(GfxTextEncoding.GlyphId)]
	public unsafe void text_methods_reject_negative_byte_length(GfxTextEncoding encoding)
	{
		//Arrange
		using var font = new GfxFont();
		byte text = 0;
		//Act
		var address = (IntPtr)(&text);

		//Assert
		FluentActions.Invoking(() => font.CountGlyphs(address, -2, encoding)).Should().ThrowExactly<ArgumentOutOfRangeException>().WithParameterName("length");
		FluentActions.Invoking(() => font.GetGlyphs(address, -2, encoding)).Should().ThrowExactly<ArgumentOutOfRangeException>().WithParameterName("length");
		FluentActions.Invoking(() => font.MeasureText(address, -2, encoding)).Should().ThrowExactly<ArgumentOutOfRangeException>().WithParameterName("length");
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void plain_glyphs_returns_the_correct_number_of_characters()
	{
		//Arrange
		const string text = "Hello World!";

		//Act
		var font = new GfxFont();

		//Assert
		font.CountGlyphs(text).Should().Be(text.Length);
		font.GetGlyphs(text).Length.Should().Be(text.Length);
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.MatchCharacter)]
	[Fact]
	public void unicode_glyphs_returns_the_correct_number_of_characters()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		const string text = "🚀";
		var emojiChar = StringUtilities.GetUnicodeCharacterCode(text, GfxTextEncoding.Utf32);

		//Act
		var typeface = GfxFontManager.Default.MatchCharacter(emojiChar);
		//Act + Assert
		typeface.Should().NotBeNull();

		using var font = new GfxFont();
		font.Typeface = typeface;

		font.CountGlyphs(text).Should().Be(1);
		font.GetGlyphs(text).Should().ContainSingle();
		((int)font.GetGlyphs(text)[0]).Should().NotBe(0);
	}

	[Fact]
	public void contains_text_is_correct()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		const string text = "A";

		var font = new GfxFont();
		//Act
		font.Typeface = GfxTypeface.Default;

		//Assert
		font.ContainsGlyphs(text).Should().BeTrue();
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.MatchCharacter)]
	[Fact]
	public void contains_unicode_text_is_correct()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		const string text = "🚀";
		var emojiChar = StringUtilities.GetUnicodeCharacterCode(text, GfxTextEncoding.Utf32);

		var font = new GfxFont();

		//Act
		// use the default typeface (which shouldn't have the emojis)
		font.Typeface = GfxTypeface.Default;

		//Act + Assert
		font.ContainsGlyphs(text).Should().BeFalse();

		// find a font with the character
		var typeface = GfxFontManager.Default.MatchCharacter(emojiChar);
		typeface.Should().NotBeNull();
		font.Typeface = typeface;

		font.ContainsGlyphs(text).Should().BeTrue();
	}

	[Fact]
	public void can_measure_bad_unicode_text()
	{
		//Arrange
		var font = new GfxFont();

		//Act
		var width = font.MeasureText("\ud83c", out var rect);

		//Assert
		width.Should().Be(0);
		rect.Should().Be(GfxRect.Empty);
	}

	[Fact]
	public void measure_text_measures_the_text()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		//Act
		var width = font.MeasureText("Hello World!");

		//Assert
		(width > 0).Should().BeTrue();
	}

	[Fact]
	public void measure_text_measures_the_text_for_bytes()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		var text8 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf8);
		var width8 = font.MeasureText(text8, GfxTextEncoding.Utf8);

		var text16 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf16);
		var width16 = font.MeasureText(text16, GfxTextEncoding.Utf16);

		var text32 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf32);
		//Act
		var width32 = font.MeasureText(text32, GfxTextEncoding.Utf32);

		//Assert
		(width8 > 0).Should().BeTrue();
		width16.Should().Be(width8);
		width32.Should().Be(width8);
	}

	[Fact]
	public void measure_text_returns_the_bounds()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		//Act
		var width = font.MeasureText("Hello World!", out var bounds);

		//Assert
		(width > 0).Should().BeTrue();
		bounds.Should().NotBe(GfxRect.Empty);
	}

	[Fact]
	public void measure_text_returns_the_bounds_for_bytes()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		var text8 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf8);
		var width8 = font.MeasureText(text8, GfxTextEncoding.Utf8, out var bounds8);

		var text16 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf16);
		var width16 = font.MeasureText(text16, GfxTextEncoding.Utf16, out var bounds16);

		var text32 = StringUtilities.GetEncodedText("Hello World!", GfxTextEncoding.Utf32);
		//Act
		var width32 = font.MeasureText(text32, GfxTextEncoding.Utf32, out var bounds32);

		//Assert
		(width8 > 0).Should().BeTrue();
		width16.Should().Be(width8);
		width32.Should().Be(width8);

		bounds8.Should().NotBe(GfxRect.Empty);
		bounds16.Should().Be(bounds8);
		bounds32.Should().Be(bounds8);
	}

	[Fact]
	public void measure_text_measures_the_text_for_glyphs()
	{
		//Arrange
		var font = new GfxFont();
		var expectedWidth = font.MeasureText("Hello World!");

		var glyphs = font.GetGlyphs("Hello World!");
		//Act
		var width = font.MeasureText(glyphs);

		//Assert
		width.Should().Be(expectedWidth);
	}

	[Fact]
	public void measure_text_returns_the_bounds_for_glyphs()
	{
		//Arrange
		var font = new GfxFont();
		var expectedWidth = font.MeasureText("Hello World!", out var expectedBounds);

		var glyphs = font.GetGlyphs("Hello World!");
		//Act
		var width = font.MeasureText(glyphs, out var bounds);

		//Assert
		width.Should().Be(expectedWidth);
		bounds.Should().Be(expectedBounds);
	}

	[Fact]
	public void measure_text_succeeds_for_empty_string()
	{
		//Act
		var font = new GfxFont();

		//Assert
		font.MeasureText("").Should().Be(0);
	}

	[Fact]
	public void measure_text_succeeds_for_null_pointer_zero_length()
	{
		//Act
		var font = new GfxFont();

		//Assert
		font.MeasureText(IntPtr.Zero, 0, GfxTextEncoding.Utf16).Should().Be(0);
	}

	[Fact]
	public void measure_text_throws_for_null_pointer()
	{
		//Act
		var font = new GfxFont();

		//Assert
		FluentActions.Invoking(() => font.MeasureText(IntPtr.Zero, 123, GfxTextEncoding.Utf16)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void get_glyph_widths_returns_the_correct_amount()
	{
		//Arrange
		var font = new GfxFont();

		//Act
		var widths = font.GetGlyphWidths("Hello World!", out var bounds);

		//Assert
		bounds.Length.Should().Be(widths.Length);
	}

	[Fact]
	public void get_glyph_widths_are_correct()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		SkipOnPlatform(IsBrowser, "WASM has no system fonts for glyph width measurement");

		var font = new GfxFont(GfxTypeface.Default);

		//Act
		var widths = font.GetGlyphWidths("Hello World!", out var bounds);

		//Assert
		// make sure the 'l' glyphs are the same width
		(widths[2] > 0).Should().BeTrue();
		(widths[2] == widths[3]).Should().BeTrue();
		(widths[2] == widths[9]).Should().BeTrue();

		// make sure the 'l' bounds are the same size
		bounds[2].IsEmpty.Should().BeFalse();
		(bounds[2] == bounds[3]).Should().BeTrue();
		(bounds[2] == bounds[9]).Should().BeTrue();

		// make sure the 'l' and 'W' glyphs are NOT the same width
		(widths[2] != widths[6]).Should().BeTrue();

		// make sure the 'l' and 'W' bounds are NOT the same width
		(bounds[2] != bounds[6]).Should().BeTrue();
	}

	[Fact]
	public unsafe void text_intercepts_are_found_correctly()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var text = "|";

		var font = new GfxFont(GfxTypeface.Default);
		font.Size = 100;

		var blob = GfxTextBlob.Create(text, font, new GfxPoint(50, 100));

		//Act
		var widths = blob.GetIntercepts(0, 100);
		//Act + Assert
		widths.Length.Should().Be(2);

		var diff = widths[1] - widths[0];

		var textPath = font.GetTextPath(text, GfxPoint.Empty);
		var pathWidth = textPath.TightBounds.Width;

		((double)diff).Should().BeApproximately((double)pathWidth, 0.01);
	}

	[Fact]
	public void get_text_path_succeeds_for_empty_string()
	{
		//Arrange
		var font = new GfxFont();

		//Act
		var path = font.GetTextPath("");

		//Assert
		path.Should().NotBeNull();
		path.PointCount.Should().Be(0);
	}

	[Fact]
	public void get_text_path_with_positions_produces_non_empty_path()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont();
		var text = "AV";
		//Act
		var glyphCount = font.CountGlyphs(text);
		//Act + Assert
		(glyphCount > 0).Should().BeTrue();

		var positions = new GfxPoint[glyphCount];
		for (var i = 0; i < glyphCount; i++)
			positions[i] = new GfxPoint(i * 20, 0);

		var path = font.GetTextPath(text, positions);

		path.Should().NotBeNull();
		(path.PointCount > 0).Should().BeTrue();
		path.Bounds.IsEmpty.Should().BeFalse();
	}

	[Fact]
	public void get_text_path_with_positions_matches_expected_bounds()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont();
		var text = "A";

		// Get path at origin
		var originPath = font.GetTextPath(text, GfxPoint.Empty);

		// Get path at offset position
		var positions = new GfxPoint[] { new GfxPoint(100, 50) };
		//Act
		var posPath = font.GetTextPath(text, positions);

		//Assert
		originPath.Should().NotBeNull();
		posPath.Should().NotBeNull();
		(originPath.PointCount > 0).Should().BeTrue();
		(posPath.PointCount > 0).Should().BeTrue();

		// The positioned path should be offset from the origin path
		(posPath.Bounds.Left > originPath.Bounds.Left + 50).Should().BeTrue();
	}

	[Theory]
	[InlineData(GfxTextEncoding.Utf8, "ä", 2)]
	[InlineData(GfxTextEncoding.Utf8, "a", 1)]
	[InlineData(GfxTextEncoding.Utf16, "ä", 2)]
	[InlineData(GfxTextEncoding.Utf16, "a", 2)]
	[InlineData(GfxTextEncoding.Utf32, "ä", 4)]
	[InlineData(GfxTextEncoding.Utf32, "a", 4)]
	[InlineData(GfxTextEncoding.GlyphId, "ä", 2)]
	[InlineData(GfxTextEncoding.GlyphId, "a", 2)]
	public void break_text_returns_the_correct_number_of_bytes(GfxTextEncoding encoding, string text, int expectedRead)
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		// get bytes
		var bytes = encoding == GfxTextEncoding.GlyphId
			? GetGlyphBytes(text)
			: StringUtilities.GetEncodedText(text, encoding);

		//Act
		var read = font.BreakText(bytes, encoding, 50.0f, out var measured);
		//Act + Assert
		read.Should().Be(expectedRead);
		(measured > 0).Should().BeTrue();

		byte[] GetGlyphBytes(string text)
		{
			var glyphs = font.GetGlyphs(text);
			var bytes = new byte[Buffer.ByteLength(glyphs)];
			Buffer.BlockCopy(glyphs, 0, bytes, 0, bytes.Length);
			return bytes;
		}
	}

	[Fact]
	public void break_text_succeeds_for_empty_string()
	{
		//Act
		var font = new GfxFont();

		//Assert
		font.BreakText("", 50.0f).Should().Be(0);
	}

	[Fact]
	public void break_text_succeeds_for_null_pointer_zero_length()
	{
		//Act
		var font = new GfxFont();

		//Assert
		font.BreakText(IntPtr.Zero, 0, GfxTextEncoding.Utf8, 50.0f).Should().Be(0);
	}

	[Fact]
	public void break_text_throws_for_null_pointer()
	{
		//Act
		var font = new GfxFont();

		//Assert
		FluentActions.Invoking(() => font.BreakText(IntPtr.Zero, 123, GfxTextEncoding.Utf8, 50.0f)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Theory]
	[InlineData(1, 0)]
	[InlineData(3, 50)]
	[InlineData(5, float.MaxValue)]
	public void break_text_rejects_incomplete_glyph_ids(int length, float maxWidth)
	{
		//Arrange
		using var font = new GfxFont { Size = 0 };
		//Act
		var text = new byte[length];

		//Assert
		FluentActions.Invoking(() => font.BreakText(text, GfxTextEncoding.GlyphId, maxWidth)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		FluentActions.Invoking(() => font.BreakText(text, GfxTextEncoding.GlyphId, maxWidth, out _)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
	}

	[Theory]
	[InlineData(1)]
	[InlineData(3)]
	public unsafe void break_text_rejects_incomplete_glyph_ids_from_pointer(int length)
	{
		//Arrange
		using var font = new GfxFont { Size = 0 };
		//Act
		var text = new byte[length];
		//Assert
		fixed (byte* ptr = text)
		{
			var address = (IntPtr)ptr;
			FluentActions.Invoking(() => font.BreakText(address, length, GfxTextEncoding.GlyphId, 50)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
			FluentActions.Invoking(() => font.BreakText(address, length, GfxTextEncoding.GlyphId, 50, out _)).Should().ThrowExactly<ArgumentException>().WithParameterName("text");
		}
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(-2)]
	public unsafe void break_text_rejects_negative_byte_length(int length)
	{
		//Arrange
		using var font = new GfxFont { Size = 0 };
		byte text = 0;
		//Act
		var address = (IntPtr)(&text);

		//Assert
		FluentActions.Invoking(() => font.BreakText(address, length, GfxTextEncoding.GlyphId, 50)).Should().ThrowExactly<ArgumentOutOfRangeException>().WithParameterName("length");
	}

	[Theory]
	[InlineData(0)]
	[InlineData(2)]
	[InlineData(6)]
	public unsafe void break_text_accepts_complete_glyph_ids(int length)
	{
		//Arrange
		using var font = new GfxFont { Size = 0 };
		//Act
		var text = new byte[length];

		//Assert
		font.BreakText(text, GfxTextEncoding.GlyphId, 50, out var measured).Should().Be(length);
		measured.Should().Be(0);
		fixed (byte* ptr = text)
		{
			font.BreakText((IntPtr)ptr, length, GfxTextEncoding.GlyphId, 50).Should().Be(length);
		}
	}

	[Fact]
	public void break_text_returns_the_correct_number_of_characters()
	{
		//Act
		var font = new GfxFont();

		//Assert
		font.BreakText("ä", 50.0f).Should().Be(1);
		font.BreakText("ä", 50.0f).Should().Be(1);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(1 << 17)]
	public void break_text_width_is_equal_to_measure_text_width(int textSize)
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		if (textSize >= 0)
			font.Size = textSize;

		var text =
			"The ultimate measure of a man is not where he stands in moments of comfort " +
			"and convenience, but where he stands at times of challenge and controversy.";
		var length = text.Length;

		var width = font.MeasureText(text);

		//Act
		var length2 = font.BreakText(text, width, out var mm);

		//Assert
		length2.Should().Be(length);
		mm.Should().Be(width);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(1 << 17)]
	public void break_text_handles_long_text(int textSize)
	{
		//Arrange
		SkipWhenNoDefaultFont();
		var font = new GfxFont(GfxTypeface.Default);

		if (textSize >= 0)
			font.Size = textSize;

		var text = string.Concat(Enumerable.Repeat('a', 1024));

		var width = font.MeasureText(text);

		//Act
		var length = font.BreakText(text, width, out var mm);

		//Assert
		length.Should().Be(1024);
		mm.Should().Be(width);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(0)]
	[InlineData(1 << 17)]
	public void break_text_has_correct_logic(int textSize)
	{
		//Arrange
		var font = new GfxFont();

		if (textSize >= 0)
			font.Size = textSize;

		var text = "sdfkljAKLDFJKEWkldfjlk#$%&sdfs.dsj";
		var length = text.Length;
		var width = font.MeasureText(text);

		var mm = 0f;
		var nn = 0L;
		//Act
		var step = Math.Max(width / 10f, 1f);
		//Assert
		for (float w = 0; w <= width; w += step)
		{
			var n = font.BreakText(text, w, out var m);

			(n <= length).Should().BeTrue();
			(m <= width).Should().BeTrue();

			if (n == 0)
			{
				m.Should().Be(0);
			}
			else if (n == nn)
			{
				m.Should().Be(mm);
			}
			else
			{
				(n > nn).Should().BeTrue();
				(m > mm).Should().BeTrue();
			}
			nn = n;
			mm = m;
		}
	}

	[Theory]
	[InlineData("Distortable.ttf")]
	[InlineData("Funkster.ttf")]
	[InlineData("HangingS.ttf")]
	[InlineData("ReallyBigA.ttf")]
	[InlineData("Roboto2-Regular_NoEmbed.ttf")]
	[InlineData("上田雅美.ttf")]
	public void can_set_typefaces_without_crashing(string fontfile)
	{
		//Arrange
		using var font = new GfxFont();
		using var typeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, fontfile));

		//Act
		font.Typeface = typeface;

		//Assert
		if (typeface == null || string.IsNullOrEmpty(typeface?.FamilyName))
		{
			var result = font.Typeface;
			(result == null || ReferenceEquals(result, typeface) || string.IsNullOrEmpty(result?.FamilyName)).Should().BeTrue();
		}
		else
		{
			font.Typeface.Should().BeSameAs(typeface);
		}
	}

	// m132 empty typeface behavior — `new GfxFont(null)` and
	// `font.Typeface = null` produce the empty typeface; `new GfxFont()`
	// is wrapped in the managed binding to use GfxTypeface.Default so
	// the parameterless ctor stays useful for text measurement.

	[Fact]
	public void default_font_typeface_is_default()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		//Act
		using var font = new GfxFont();
		//Assert
		font.Typeface.Should().NotBeNull();
		font.Typeface.IsEmpty.Should().BeFalse();
		font.Typeface.Should().BeSameAs(GfxTypeface.Default);
	}

	[Fact]
	public void font_with_null_typeface_is_empty()
	{
		//Act
		using var font = new GfxFont(null);
		//Assert
		font.Typeface.Should().NotBeNull();
		font.Typeface.IsEmpty.Should().BeTrue();
	}

	[Fact]
	public void font_typeface_set_null_returns_empty()
	{
		//Arrange
		using var font = new GfxFont(GfxTypeface.Default);
		//Act
		font.Typeface = null;
		//Assert
		font.Typeface.Should().NotBeNull();
		font.Typeface.IsEmpty.Should().BeTrue();
	}

	[Fact]
	public void font_typeface_set_null_does_not_crash_on_measure()
	{
		//Arrange
		using var font = new GfxFont(GfxTypeface.Default);
		//Act
		font.Typeface = null;
		//Act + Assert
		font.Handle.Should().NotBe(IntPtr.Zero);
		var width = font.MeasureText("Hello");
		width.Should().Be(0);
	}

	[Fact]
	public void font_with_default_can_measure()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		using var font = new GfxFont(GfxTypeface.Default);
		//Act
		var width = font.MeasureText("Hello World!");
		//Assert
		(width > 0).Should().BeTrue();
	}

	[Fact]
	public void glyph_paths_given_to_the_callback_stay_valid()
	{
		//Arrange
		using var typeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, "InterVariable.ttf"));
		using var font = new GfxFont(typeface, 40);
		var glyphs = font.GetGlyphs("ABC");
		var kept = new List<(GfxPath Path, GfxMatrix Matrix)>();

		//Act
		font.GetGlyphPaths(glyphs, (path, matrix) => kept.Add((path, matrix)));

		//Assert
		kept.Should().HaveCount(3);
		kept.All(glyph => glyph.Path.OwnsHandle).Should().BeTrue();
		for (var i = 0; i < glyphs.Length; i++)
		{
			using var expected = font.GetGlyphPath(glyphs[i]);
			expected.IsEmpty.Should().BeFalse();
			using var path = kept[i].Path;
			path.Transform(kept[i].Matrix);
			path.ToSvgPathData().Should().Be(expected.ToSvgPathData());
		}
	}

	[Fact]
	public void changing_a_glyph_path_in_the_callback_leaves_the_glyph_alone()
	{
		//Arrange
		using var typeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, "InterVariable.ttf"));
		using var font = new GfxFont(typeface, 40);
		var glyphs = font.GetGlyphs("A");
		using var before = font.GetGlyphPath(glyphs[0]);

		//Act
		font.GetGlyphPaths(glyphs, (path, _) =>
		{
			path.Transform(GfxMatrix.CreateScale(3, 3));
			path.FillType = GfxPathFillType.InverseEvenOdd;
			path.Dispose();
		});

		//Assert
		using var after = font.GetGlyphPath(glyphs[0]);
		before.IsEmpty.Should().BeFalse();
		after.ToSvgPathData().Should().Be(before.ToSvgPathData());
		after.FillType.Should().Be(before.FillType);
	}
}
