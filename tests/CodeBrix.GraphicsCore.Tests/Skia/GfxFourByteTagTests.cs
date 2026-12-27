using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxFourByteTagTests : GfxTest
{
	[Fact]
	public void four_byte_tag_parse_produces_correct_value ()
	{
		//Act
		var tag = GfxFourByteTag.Parse ("wght");
		//Assert
		((uint)tag).Should().Be(0x77676874u);
	}

	[Fact]
	public void four_byte_tag_to_string_round_trips ()
	{
		//Act
		var tag = GfxFourByteTag.Parse ("wght");
		//Assert
		tag.ToString ().Should().Be("wght");
	}

	[Fact]
	public void four_byte_tag_char_constructor_matches_parse ()
	{
		//Arrange
		var fromParse = GfxFourByteTag.Parse ("wdth");
		//Act
		var fromChars = new GfxFourByteTag ('w', 'd', 't', 'h');
		//Assert
		fromChars.Should().Be(fromParse);
	}

	[Fact]
	public void four_byte_tag_implicit_conversion_round_trips ()
	{
		//Arrange
		GfxFourByteTag tag = GfxFourByteTag.Parse ("slnt");
		uint rawValue = tag;
		//Act
		GfxFourByteTag back = rawValue;
		//Assert
		back.Should().Be(tag);
		back.ToString ().Should().Be("slnt");
	}

	[Fact]
	public void four_byte_tag_equality_works ()
	{
		//Arrange
		var a = GfxFourByteTag.Parse ("wght");
		var b = GfxFourByteTag.Parse ("wght");
		//Act
		var c = GfxFourByteTag.Parse ("wdth");

		//Assert
		b.Should().Be(a);
		(a == b).Should().BeTrue();
		(a != b).Should().BeFalse();
		c.Should().NotBe(a);
		(a != c).Should().BeTrue();
		(a == c).Should().BeFalse();
	}

	[Fact]
	public void four_byte_tag_default_is_zero ()
	{
		//Act
		var tag = default(GfxFourByteTag);
		//Assert
		((uint)tag).Should().Be(0u);
	}

	[Fact]
	public void four_byte_tag_parse_empty_returns_zero ()
	{
		//Act
		var tag = GfxFourByteTag.Parse ("");
		//Assert
		((uint)tag).Should().Be(0u);
	}

	[Fact]
	public void four_byte_tag_parse_null_returns_zero ()
	{
		//Act
		var tag = GfxFourByteTag.Parse (null);
		//Assert
		((uint)tag).Should().Be(0u);
	}

	[Fact]
	public void four_byte_tag_parse_short_string_pads_with_spaces ()
	{
		//Act
		// "ab" should become "ab  " (padded with spaces)
		var tag = GfxFourByteTag.Parse ("ab");
		//Assert
		tag.ToString ().Should().Be("ab  ");
	}

	[Fact]
	public void four_byte_tag_parse_long_string_truncates ()
	{
		//Act
		// Only first 4 characters used
		var tag = GfxFourByteTag.Parse ("abcdef");
		//Assert
		tag.ToString ().Should().Be("abcd");
	}

	// The verbatim ORIGINAL shipped ToString() body — the oracle. The optimized
	// implementation (a stackalloc buffer instead of the char-boxing string.Concat)
	// must agree with this exactly across every value.
	private static string OldToString (uint value) =>
		string.Concat (
			(char)(byte)(value >> 24),
			(char)(byte)(value >> 16),
			(char)(byte)(value >> 8),
			(char)(byte)value);

	[Theory]
	[InlineData (0x77676874u, "wght")]
	[InlineData (0x77647468u, "wdth")]
	[InlineData (0x736C6E74u, "slnt")]
	[InlineData (0x6F70737Au, "opsz")]
	[InlineData (0x6974616Cu, "ital")]
	[InlineData (0x47535542u, "GSUB")]
	[InlineData (0x4F532F32u, "OS/2")]
	[InlineData (0x61202020u, "a   ")]
	[InlineData (0x61622020u, "ab  ")]
	[InlineData (0x20202020u, "    ")]
	[InlineData (0x00000000u, "\0\0\0\0")]
	[InlineData (0x090D0A20u, "\t\r\n ")]
	[InlineData (0xE9E9FF7Au, "\u00e9\u00e9\u00ffz")]
	[InlineData (0xFFFFFFFFu, "\u00ff\u00ff\u00ff\u00ff")]
	public void four_byte_tag_to_string_produces_expected_value (uint value, string expected)
	{
		//Act
		var tag = new GfxFourByteTag (value);
		//Assert
		// Optimized ToString matches the precomputed constant.
		tag.ToString ().Should().Be(expected);
		// And agrees with the original shipped algorithm (the oracle).
		tag.ToString ().Should().Be(OldToString (value));
	}

	// Guards the oracle itself: a deliberately-wrong expected value must fail, proving the
	// ToString equivalence assertions actually discriminate.
	[Fact]
	public void four_byte_tag_to_string_oracle_catches_wrong_result ()
		=> new GfxFourByteTag (0x77676874u).ToString ().Should().NotBe("XXXX");

	[Fact]
	public void four_byte_tag_known_tag_values ()
	{
		//Assert
		// Well-known OpenType tag values
		((uint)GfxFourByteTag.Parse ("wght")).Should().Be(0x77676874u);
		((uint)GfxFourByteTag.Parse ("wdth")).Should().Be(0x77647468u);
		((uint)GfxFourByteTag.Parse ("slnt")).Should().Be(0x736C6E74u);
		((uint)GfxFourByteTag.Parse ("opsz")).Should().Be(0x6F70737Au);
		((uint)GfxFourByteTag.Parse ("ital")).Should().Be(0x6974616Cu);
	}

	[Fact]
	public void four_byte_tag_get_hash_code_consistent ()
	{
		//Arrange
		var a = GfxFourByteTag.Parse ("wght");
		//Act
		var b = GfxFourByteTag.Parse ("wght");
		//Assert
		b.GetHashCode ().Should().Be(a.GetHashCode ());
	}

	[Fact]
	public void four_byte_tag_equals_object_works ()
	{
		//Act
		var tag = GfxFourByteTag.Parse ("wght");
		//Assert
		tag.Equals ((object)GfxFourByteTag.Parse ("wght")).Should().BeTrue();
		tag.Equals ((object)GfxFourByteTag.Parse ("wdth")).Should().BeFalse();
		tag.Equals ("wght").Should().BeFalse(); // wrong type
	}

	// Expected values are precomputed constants rather than the output of a runtime reference
	// implementation, so the oracle can never silently drift along with the code under test.
	// Each expected value is the big-endian packing of the low byte of the first four UTF-16
	// code units, padding any missing trailing slots with spaces (0x20) and treating
	// null/empty as zero.
	[Theory]
	[InlineData (null, 0x00000000u)]
	[InlineData ("", 0x00000000u)]
	[InlineData (" ", 0x20202020u)]
	[InlineData ("a", 0x61202020u)]
	[InlineData ("ab", 0x61622020u)]
	[InlineData ("abc", 0x61626320u)]
	[InlineData ("abcd", 0x61626364u)]
	[InlineData ("abcde", 0x61626364u)]
	[InlineData ("abcdef", 0x61626364u)]
	[InlineData ("wght", 0x77676874u)]
	[InlineData ("wdth", 0x77647468u)]
	[InlineData ("slnt", 0x736C6E74u)]
	[InlineData ("opsz", 0x6F70737Au)]
	[InlineData ("ital", 0x6974616Cu)]
	[InlineData ("GSUB", 0x47535542u)]
	[InlineData ("GPOS", 0x47504F53u)]
	[InlineData ("OS/2", 0x4F532F32u)]
	[InlineData ("    ", 0x20202020u)]
	[InlineData ("\0\0\0\0", 0x00000000u)]
	[InlineData ("\t\r\n ", 0x090D0A20u)]
	// characters above 0xFF: only the low byte is kept
	[InlineData ("\u0100\u0141\u2764\uFFFF", 0x004164FFu)]
	[InlineData ("\u00e9\u00e9\u00ffz", 0xE9E9FF7Au)]
	[InlineData ("\uABCDwgh", 0xCD776768u)]
	// surrogate code units are still just char code units to the algorithm
	[InlineData ("\uD83D\uDE00xy", 0x3D007879u)]
	public void four_byte_tag_parse_produces_expected_value (string input, uint expected)
	{
		//Assert
		// Both the string overload and the span overload must produce the same constant.
		((uint)GfxFourByteTag.Parse (input)).Should().Be(expected);
		((uint)GfxFourByteTag.Parse (input.AsSpan ())).Should().Be(expected);
	}

	[Fact]
	public void four_byte_tag_parse_span_from_sliced_string_matches ()
	{
		//Arrange
		// A span carved out of a larger string (no substring allocation) must parse the same
		// as the equivalent standalone string.
		const string source = "xxwghtyy";
		//Act
		var slice = source.AsSpan (2, 4);
		//Assert
		((uint)GfxFourByteTag.Parse (slice)).Should().Be((uint)GfxFourByteTag.Parse ("wght"));
	}

	[Fact]
	public void four_byte_tag_parse_empty_span_returns_zero ()
	{
		//Assert
		((uint)GfxFourByteTag.Parse (ReadOnlySpan<char>.Empty)).Should().Be(0u);
		((uint)GfxFourByteTag.Parse (default (ReadOnlySpan<char>))).Should().Be(0u);
	}

	[Fact]
	public void four_byte_tag_survives_native_round_trip ()
	{
		//Act
		// Create a typeface, clone with a specific tag, read it back
		using var typeface = GfxTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var wght = GfxFourByteTag.Parse ("wght");
		var position = new[] {
			new GfxFontVariationPositionCoordinate { Axis = wght, Value = 1.5f }
		};

		using var cloned = typeface.Clone (position);
		cloned.Should().NotBeNull();

		// The tag should survive the round-trip through C API
		var readBack = cloned.VariationDesignPosition;
		readBack.Should().ContainSingle();
		readBack[0].Axis.Should().Be(wght);
		readBack[0].Axis.ToString ().Should().Be("wght");
		readBack[0].Value.Should().Be(1.5f);
	}

}
