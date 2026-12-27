using System;
using System.Text;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class StringUtilitiesTests : GfxTest
{
	private static Encoding GetEncoding (GfxTextEncoding encoding) =>
		encoding switch {
			GfxTextEncoding.Utf8 => Encoding.UTF8,
			GfxTextEncoding.Utf16 => Encoding.Unicode,
			GfxTextEncoding.Utf32 => Encoding.UTF32,
			_ => throw new System.ArgumentOutOfRangeException (nameof (encoding)),
		};

	// The original (pre-optimization) semantics: append a single '\0' char to a
	// non-empty string, then encode. This is the behaviour the fast path must match
	// byte-for-byte.
	private static byte[] Reference (string text, GfxTextEncoding encoding, bool addNull)
	{
		if (!string.IsNullOrEmpty (text) && addNull)
			text += "\0";
		if (string.IsNullOrEmpty (text))
			return new byte[0];
		return GetEncoding (encoding).GetBytes (text);
	}

	[Theory]
	[InlineData (GfxTextEncoding.Utf8)]
	[InlineData (GfxTextEncoding.Utf16)]
	[InlineData (GfxTextEncoding.Utf32)]
	public void add_null_matches_reference_across_inputs (GfxTextEncoding encoding)
	{
		//Act
		var inputs = new[] {
			null, "", "A", "Hello", "Arial", "Segoe UI Symbol",
			"https://example.com/annotation/link",
			"café", "naïve", "日本語", "😀", "a😀b",
			"\u0000embedded", "trailing\u0000", "mixed \u0000 null",
			"\uD83D\uDE00", // valid surrogate pair
			"\uD83D",       // lone high surrogate
			"\uDE00",       // lone low surrogate
			"x\uD83Dy",     // isolated surrogate in the middle
			"\uFEFFbom",
			new string ('z', 1000),
		};

		//Assert
		foreach (var text in inputs) {
			foreach (var addNull in new[] { true, false }) {
				var expected = Reference (text, encoding, addNull);
				var actual = StringUtilities.GetEncodedText (text, encoding, addNull);
				actual.Should().Equal(expected);
			}
		}
	}

	[Theory]
	[InlineData (GfxTextEncoding.Utf8, 1)]
	[InlineData (GfxTextEncoding.Utf16, 2)]
	[InlineData (GfxTextEncoding.Utf32, 4)]
	public void add_null_appends_exactly_one_null_character (GfxTextEncoding encoding, int nullByteCount)
	{
		//Arrange
		var withNull = StringUtilities.GetEncodedText ("Arial", encoding, true);
		//Act
		var withoutNull = StringUtilities.GetEncodedText ("Arial", encoding, false);

		//Assert
		// The only difference is the trailing null character.
		withNull.Length.Should().Be(withoutNull.Length + nullByteCount);
		for (var i = 0; i < withoutNull.Length; i++)
			withNull[i].Should().Be(withoutNull[i]);
		for (var i = withoutNull.Length; i < withNull.Length; i++)
			((int)withNull[i]).Should().Be(0);
	}

	[Theory]
	[InlineData (GfxTextEncoding.Utf8)]
	[InlineData (GfxTextEncoding.Utf16)]
	[InlineData (GfxTextEncoding.Utf32)]
	public void empty_and_null_never_append_null (GfxTextEncoding encoding)
	{
		//Assert
		StringUtilities.GetEncodedText (null, encoding, true).Should().BeEmpty();
		StringUtilities.GetEncodedText ("", encoding, true).Should().BeEmpty();
	}

	[Theory]
	[InlineData ("A", GfxTextEncoding.Utf8, 'A')]
	[InlineData ("A", GfxTextEncoding.Utf16, 'A')]
	[InlineData ("A", GfxTextEncoding.Utf32, 'A')]
	[InlineData ("ä", GfxTextEncoding.Utf16, 'ä')]
	[InlineData ("ä", GfxTextEncoding.Utf32, 'ä')]
	[InlineData ("年", GfxTextEncoding.Utf16, '年')]
	[InlineData ("年", GfxTextEncoding.Utf32, '年')]
	[InlineData ("🚀", GfxTextEncoding.Utf32, 0x1F680)]
	public void get_unicode_character_code_returns_expected_code_point (string character, GfxTextEncoding encoding, int expected)
	{
		//Act
		var actual = StringUtilities.GetUnicodeCharacterCode (character, encoding);
		//Assert
		actual.Should().Be(expected);
	}

	[Theory]
	[InlineData (GfxTextEncoding.Utf8)]
	[InlineData (GfxTextEncoding.Utf16)]
	[InlineData (GfxTextEncoding.Utf32)]
	public void get_unicode_character_code_throws_on_null (GfxTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode (null, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex.ParamName.Should().Be("character");
	}

	[Theory]
	[InlineData ("", GfxTextEncoding.Utf8)]
	[InlineData ("", GfxTextEncoding.Utf16)]
	[InlineData ("", GfxTextEncoding.Utf32)]
	[InlineData ("AB", GfxTextEncoding.Utf8)]
	[InlineData ("AB", GfxTextEncoding.Utf16)]
	[InlineData ("AB", GfxTextEncoding.Utf32)]
	[InlineData ("ä", GfxTextEncoding.Utf8)]
	[InlineData ("年", GfxTextEncoding.Utf8)]
	[InlineData ("🚀", GfxTextEncoding.Utf8)]
	[InlineData ("🚀", GfxTextEncoding.Utf16)]
	[InlineData ("🚀A", GfxTextEncoding.Utf32)]
	public void get_unicode_character_code_throws_on_multiple_or_wide_characters (string character, GfxTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode (character, encoding)).Should().ThrowExactly<ArgumentException>().Which;
		ex.ParamName.Should().Be("character");
	}

	[Theory]
	[InlineData (GfxTextEncoding.GlyphId)]
	[InlineData ((GfxTextEncoding)999)]
	public void get_unicode_character_code_throws_on_unsupported_encoding (GfxTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode ("A", encoding)).Should().ThrowExactly<ArgumentOutOfRangeException>().Which;
		ex.ParamName.Should().Be("encoding");
	}

	[Theory]
	[InlineData (GfxTextEncoding.Utf8)]
	[InlineData (GfxTextEncoding.Utf16)]
	[InlineData (GfxTextEncoding.Utf32)]
	public void get_string_throws_on_null_byte_array (GfxTextEncoding encoding)
	{
		//Assert
		var ex1 = FluentActions.Invoking(() => StringUtilities.GetString ((byte[])null, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex1.ParamName.Should().Be("data");

		var ex2 = FluentActions.Invoking(() => StringUtilities.GetString ((byte[])null, 0, 0, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex2.ParamName.Should().Be("data");
	}
}
