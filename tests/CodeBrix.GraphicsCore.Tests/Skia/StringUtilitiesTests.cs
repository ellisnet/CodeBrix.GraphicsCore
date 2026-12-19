using System;
using System.Text;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class StringUtilitiesTests : SKTest
{
	private static Encoding GetEncoding (SKTextEncoding encoding) =>
		encoding switch {
			SKTextEncoding.Utf8 => Encoding.UTF8,
			SKTextEncoding.Utf16 => Encoding.Unicode,
			SKTextEncoding.Utf32 => Encoding.UTF32,
			_ => throw new System.ArgumentOutOfRangeException (nameof (encoding)),
		};

	// The original (pre-optimization) semantics: append a single '\0' char to a
	// non-empty string, then encode. This is the behaviour the fast path must match
	// byte-for-byte.
	private static byte[] Reference (string text, SKTextEncoding encoding, bool addNull)
	{
		if (!string.IsNullOrEmpty (text) && addNull)
			text += "\0";
		if (string.IsNullOrEmpty (text))
			return new byte[0];
		return GetEncoding (encoding).GetBytes (text);
	}

	[Theory]
	[InlineData (SKTextEncoding.Utf8)]
	[InlineData (SKTextEncoding.Utf16)]
	[InlineData (SKTextEncoding.Utf32)]
	public void add_null_matches_reference_across_inputs (SKTextEncoding encoding)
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
	[InlineData (SKTextEncoding.Utf8, 1)]
	[InlineData (SKTextEncoding.Utf16, 2)]
	[InlineData (SKTextEncoding.Utf32, 4)]
	public void add_null_appends_exactly_one_null_character (SKTextEncoding encoding, int nullByteCount)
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
	[InlineData (SKTextEncoding.Utf8)]
	[InlineData (SKTextEncoding.Utf16)]
	[InlineData (SKTextEncoding.Utf32)]
	public void empty_and_null_never_append_null (SKTextEncoding encoding)
	{
		//Assert
		StringUtilities.GetEncodedText (null, encoding, true).Should().BeEmpty();
		StringUtilities.GetEncodedText ("", encoding, true).Should().BeEmpty();
	}

	[Theory]
	[InlineData ("A", SKTextEncoding.Utf8, 'A')]
	[InlineData ("A", SKTextEncoding.Utf16, 'A')]
	[InlineData ("A", SKTextEncoding.Utf32, 'A')]
	[InlineData ("ä", SKTextEncoding.Utf16, 'ä')]
	[InlineData ("ä", SKTextEncoding.Utf32, 'ä')]
	[InlineData ("年", SKTextEncoding.Utf16, '年')]
	[InlineData ("年", SKTextEncoding.Utf32, '年')]
	[InlineData ("🚀", SKTextEncoding.Utf32, 0x1F680)]
	public void get_unicode_character_code_returns_expected_code_point (string character, SKTextEncoding encoding, int expected)
	{
		//Act
		var actual = StringUtilities.GetUnicodeCharacterCode (character, encoding);
		//Assert
		actual.Should().Be(expected);
	}

	[Theory]
	[InlineData (SKTextEncoding.Utf8)]
	[InlineData (SKTextEncoding.Utf16)]
	[InlineData (SKTextEncoding.Utf32)]
	public void get_unicode_character_code_throws_on_null (SKTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode (null, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex.ParamName.Should().Be("character");
	}

	[Theory]
	[InlineData ("", SKTextEncoding.Utf8)]
	[InlineData ("", SKTextEncoding.Utf16)]
	[InlineData ("", SKTextEncoding.Utf32)]
	[InlineData ("AB", SKTextEncoding.Utf8)]
	[InlineData ("AB", SKTextEncoding.Utf16)]
	[InlineData ("AB", SKTextEncoding.Utf32)]
	[InlineData ("ä", SKTextEncoding.Utf8)]
	[InlineData ("年", SKTextEncoding.Utf8)]
	[InlineData ("🚀", SKTextEncoding.Utf8)]
	[InlineData ("🚀", SKTextEncoding.Utf16)]
	[InlineData ("🚀A", SKTextEncoding.Utf32)]
	public void get_unicode_character_code_throws_on_multiple_or_wide_characters (string character, SKTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode (character, encoding)).Should().ThrowExactly<ArgumentException>().Which;
		ex.ParamName.Should().Be("character");
	}

	[Theory]
	[InlineData (SKTextEncoding.GlyphId)]
	[InlineData ((SKTextEncoding)999)]
	public void get_unicode_character_code_throws_on_unsupported_encoding (SKTextEncoding encoding)
	{
		//Assert
		var ex = FluentActions.Invoking(() => StringUtilities.GetUnicodeCharacterCode ("A", encoding)).Should().ThrowExactly<ArgumentOutOfRangeException>().Which;
		ex.ParamName.Should().Be("encoding");
	}

	[Theory]
	[InlineData (SKTextEncoding.Utf8)]
	[InlineData (SKTextEncoding.Utf16)]
	[InlineData (SKTextEncoding.Utf32)]
	public void get_string_throws_on_null_byte_array (SKTextEncoding encoding)
	{
		//Assert
		var ex1 = FluentActions.Invoking(() => StringUtilities.GetString ((byte[])null, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex1.ParamName.Should().Be("data");

		var ex2 = FluentActions.Invoking(() => StringUtilities.GetString ((byte[])null, 0, 0, encoding)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex2.ParamName.Should().Be("data");
	}
}
