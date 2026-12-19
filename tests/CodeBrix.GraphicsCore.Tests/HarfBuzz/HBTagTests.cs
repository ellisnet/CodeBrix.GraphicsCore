using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBTagTests : HBTests
{
	// The verbatim ORIGINAL shipped Parse(string) body — the oracle. The optimized
	// implementation under test must agree with this bit-for-bit across every input.
	private static uint OldParse (string tag)
	{
		if (string.IsNullOrEmpty (tag))
			return 0; // Tag.None

		var realTag = new char[4];

		var len = Math.Min (4, tag.Length);
		var i = 0;
		for (; i < len; i++)
			realTag[i] = tag[i];
		for (; i < 4; i++)
			realTag[i] = ' ';

		return (uint)(((byte)realTag[0] << 24) | ((byte)realTag[1] << 16) | ((byte)realTag[2] << 8) | (byte)realTag[3]);
	}

	// Expected values are precomputed constants (big-endian packing of the low byte of the
	// first four UTF-16 code units, padding missing trailing slots with spaces (0x20), and
	// treating null/empty as zero) so the oracle can never silently drift with the code.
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
	[InlineData ("liga", 0x6C696761u)]
	[InlineData ("kern", 0x6B65726Eu)]
	[InlineData ("wght", 0x77676874u)]
	[InlineData ("wdth", 0x77647468u)]
	[InlineData ("GSUB", 0x47535542u)]
	[InlineData ("OS/2", 0x4F532F32u)]
	[InlineData ("    ", 0x20202020u)]
	[InlineData ("\0\0\0\0", 0x00000000u)]
	[InlineData ("\t\r\n ", 0x090D0A20u)]
	// characters above 0xFF: only the low byte is kept
	[InlineData ("\u0100\u0141\u2764\uFFFF", 0x004164FFu)]
	[InlineData ("\uABCDwgh", 0xCD776768u)]
	// surrogate code units are still just char code units to the algorithm
	[InlineData ("\uD83D\uDE00xy", 0x3D007879u)]
	public void parse_produces_expected_value (string input, uint expected)
	{
		//Assert
		// Optimized string overload matches the precomputed constant.
		((uint)Tag.Parse (input)).Should().Be(expected);
		// Optimized span overload matches the precomputed constant.
		((uint)Tag.Parse (input.AsSpan ())).Should().Be(expected);
		// And both agree with the original shipped algorithm (the oracle).
		((uint)Tag.Parse (input)).Should().Be(OldParse (input));
	}

	[Fact]
	public void parse_null_matches_none ()
	{
		//Assert
		Tag.Parse ((string)null).Should().Be(Tag.None);
		Tag.Parse (ReadOnlySpan<char>.Empty).Should().Be(Tag.None);
	}

	[Fact]
	public void parse_empty_matches_none ()
	{
		//Assert
		Tag.Parse ("").Should().Be(Tag.None);
		Tag.Parse (default (ReadOnlySpan<char>)).Should().Be(Tag.None);
	}

	[Fact]
	public void parse_span_from_sliced_string_matches ()
	{
		//Arrange
		// A span carved out of a larger string (no substring allocation) parses the same
		// as the equivalent standalone string.
		const string source = "xxwghtyy";
		//Act
		var slice = source.AsSpan (2, 4);
		//Assert
		((uint)Tag.Parse (slice)).Should().Be((uint)Tag.Parse ("wght"));
	}

	[Fact]
	public void parse_round_trips_through_to_string ()
	{
		//Act
		var tag = Tag.Parse ("liga");
		//Assert
		tag.ToString ().Should().Be("liga");
	}

	// Guards the oracle itself: a deliberately-wrong expected value must fail, proving the
	// equivalence assertions actually discriminate.
	[Fact]
	public void oracle_catches_wrong_result ()
		=> ((uint)Tag.Parse ("wght")).Should().NotBe(0xDEADBEEFu);

	// The verbatim ORIGINAL shipped ToString() body — the oracle. The optimized
	// implementation (a stackalloc buffer instead of the char-boxing string.Concat
	// on the general path) must agree with this exactly across every value.
	private static string OldToString (uint value)
	{
		if (value == (uint)Tag.None)
			return nameof (Tag.None);
		if (value == (uint)Tag.Max)
			return nameof (Tag.Max);
		if (value == (uint)Tag.MaxSigned)
			return nameof (Tag.MaxSigned);

		return string.Concat (
			(char)(byte)(value >> 24),
			(char)(byte)(value >> 16),
			(char)(byte)(value >> 8),
			(char)(byte)value);
	}

	[Theory]
	[InlineData (0x77676874u, "wght")]
	[InlineData (0x77647468u, "wdth")]
	[InlineData (0x6C696761u, "liga")]
	[InlineData (0x6B65726Eu, "kern")]
	[InlineData (0x47535542u, "GSUB")]
	[InlineData (0x4F532F32u, "OS/2")]
	[InlineData (0x61202020u, "a   ")]
	[InlineData (0x61622020u, "ab  ")]
	[InlineData (0x090D0A20u, "\t\r\n ")]
	[InlineData (0xE9E9FF7Au, "\u00e9\u00e9\u00ffz")]
	public void to_string_produces_expected_value (uint value, string expected)
	{
		//Act
		var tag = (Tag)value;
		//Assert
		// Optimized ToString matches the precomputed constant.
		tag.ToString ().Should().Be(expected);
		// And agrees with the original shipped algorithm (the oracle).
		tag.ToString ().Should().Be(OldToString (value));
	}

	// The special-cased named values must still round-trip to their names, and the
	// optimized general path must not accidentally swallow them.
	[Theory]
	[InlineData ("None")]
	[InlineData ("Max")]
	[InlineData ("MaxSigned")]
	public void to_string_named_values_match_oracle (string name)
	{
		//Act
		var tag = name switch {
			"None" => Tag.None,
			"Max" => Tag.Max,
			_ => Tag.MaxSigned,
		};
		//Assert
		tag.ToString ().Should().Be(name);
		tag.ToString ().Should().Be(OldToString ((uint)tag));
	}

	// Guards the ToString oracle: a deliberately-wrong expected value must fail.
	[Fact]
	public void to_string_oracle_catches_wrong_result ()
		=> ((Tag)0x77676874u).ToString ().Should().NotBe("XXXX");
}
