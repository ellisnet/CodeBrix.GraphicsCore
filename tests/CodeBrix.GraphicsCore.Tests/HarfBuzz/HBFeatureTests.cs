using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBFeatureTests : HBTests
{
	[Fact]
	public void should_create_feature_from_string()
	{
		//Act
		var feature = Feature.Parse("Kern");

		//Assert
		feature.Tag.Should().Be(Tag.Parse("Kern"));
	}

	[Fact]
	public void to_string_is_correct()
	{
		//Act
		var feature = Feature.Parse("Kern");

		//Assert
		feature.ToString().Should().Be("Kern");
	}

	[Theory]
	[InlineData('k', 'e', 'r', 'n', 1u, 0u, uint.MaxValue)]
	[InlineData('l', 'i', 'g', 'a', 0u, 0u, uint.MaxValue)]
	[InlineData('a', 'a', 'l', 't', 2u, 0u, uint.MaxValue)]
	[InlineData('s', 'm', 'c', 'p', 1u, 3u, 5u)]
	[InlineData('o', 'n', 'u', 'm', 1u, 2u, 10u)]
	[InlineData('c', 'a', 'l', 't', 0u, 0u, 100u)]
	[InlineData('d', 'l', 'i', 'g', 5u, 1u, 2u)]
	[InlineData('s', 's', '0', '1', 1u, 0u, uint.MaxValue)]
	public void to_string_matches_native_marshalled_path(char c1, char c2, char c3, char c4, uint value, uint start, uint end)
	{
		//Act
		var feature = new Feature(new Tag(c1, c2, c3, c4), value, start, end);

		//Assert
		// The managed stackalloc path must produce byte-for-byte the same string as the
		// original AllocHGlobal/FreeHGlobal implementation.
		feature.ToString().Should().Be(OriginalToString(feature));
	}

	[Theory]
	[InlineData(0u)]
	[InlineData(uint.MaxValue)]
	[InlineData(0x7fffffffu)]
	[InlineData(0xc3a96c61u)]
	[InlineData(0xe9ff8081u)]
	[InlineData(0x61006263u)]
	[InlineData(0x20202020u)]
	[InlineData(0x6b65726eu)]
	public void to_string_preserves_native_decoding_for_raw_tags(uint tag)
	{
		//Act
		var features = new[] {
			new Feature(tag, 1, 0, uint.MaxValue),
			new Feature(tag, 0, 0, uint.MaxValue),
			new Feature(tag, uint.MaxValue, uint.MaxValue, 1),
			new Feature(tag, 2, 4, 5),
		};

		//Assert
		foreach (var feature in features)
			feature.ToString().Should().Be(OriginalToString(feature));
	}

	[Fact]
	public void to_string_round_trips_through_parse()
	{
		//Arrange
		var feature = new Feature(new Tag('k', 'e', 'r', 'n'), 1, 0, uint.MaxValue);

		//Act
		var str = feature.ToString();

		//Assert
		Feature.TryParse(str, out var parsed).Should().BeTrue();
		parsed.Tag.Should().Be(feature.Tag);
		parsed.Value.Should().Be(feature.Value);
		parsed.Start.Should().Be(feature.Start);
		parsed.End.Should().Be(feature.End);
	}

	[Fact]
	public void should_throw_from_unknown_string()
	{
		//Assert
		Feature.TryParse("", out var script).Should().BeFalse();
		script.Tag.Should().Be(Tag.None);
		FluentActions.Invoking(() => Feature.Parse("")).Should().ThrowExactly<FormatException>();
	}

	// Verbatim copy of the ORIGINAL shipped ToString() body — the oracle the managed
	// fast path must match exactly.
	private static unsafe string OriginalToString(Feature feature)
	{
		const int MaxFeatureStringSize = 128;
		var f = &feature;
		var buffer = Marshal.AllocHGlobal(MaxFeatureStringSize);
		HarfBuzzApi.hb_feature_to_string(f, (void*)buffer, MaxFeatureStringSize);
		// Not PtrToStringAnsi, as in the original: that is the code page of the system on Windows, and HarfBuzz gives UTF-8.
		var str = Marshal.PtrToStringUTF8(buffer);
		Marshal.FreeHGlobal(buffer);
		return str;
	}
}
