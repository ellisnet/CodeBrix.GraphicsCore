using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using GfxOtherColor = System.Tuple<float, float, float>;
using ToOtherColor = System.Tuple<CodeBrix.GraphicsCore.Skia.GfxColor, System.Tuple<float, float, float>, string>;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxColorTests : GfxTest
{
	private const int Precision = 2;

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void color_with_component()
	{
		//Act
		var color = new GfxColor();
		//Act + Assert
		((int)color.Red).Should().Be(0);
		((int)color.Green).Should().Be(0);
		((int)color.Blue).Should().Be(0);
		((int)color.Alpha).Should().Be(0);

		var red = color.WithRed(255);
		((int)red.Red).Should().Be(255);
		((int)red.Green).Should().Be(0);
		((int)red.Blue).Should().Be(0);
		((int)red.Alpha).Should().Be(0);

		var green = color.WithGreen(255);
		((int)green.Red).Should().Be(0);
		((int)green.Green).Should().Be(255);
		((int)green.Blue).Should().Be(0);
		((int)green.Alpha).Should().Be(0);

		var blue = color.WithBlue(255);
		((int)blue.Red).Should().Be(0);
		((int)blue.Green).Should().Be(0);
		((int)blue.Blue).Should().Be(255);
		((int)blue.Alpha).Should().Be(0);

		var alpha = color.WithAlpha(255);
		((int)alpha.Red).Should().Be(0);
		((int)alpha.Green).Should().Be(0);
		((int)alpha.Blue).Should().Be(0);
		((int)alpha.Alpha).Should().Be(255);
	}

	[Fact]
	public void color_rgb_to_hsl()
	{
		//Act
		var tuples = new List<ToOtherColor> {
			new ToOtherColor(new GfxColor(000, 000, 000), new GfxOtherColor(000f, 000.0f, 000.0f), "Black"),
			new ToOtherColor(new GfxColor(255, 000, 000), new GfxOtherColor(000f, 100.0f, 050.0f), "Red"),
			new ToOtherColor(new GfxColor(255, 255, 000), new GfxOtherColor(060f, 100.0f, 050.0f), "Yellow"),
			new ToOtherColor(new GfxColor(255, 255, 255), new GfxOtherColor(000f, 000.0f, 100.0f), "White"),
			new ToOtherColor(new GfxColor(128, 128, 128), new GfxOtherColor(000f, 000.0f, 050.2f), "Gray"),
			new ToOtherColor(new GfxColor(128, 128, 000), new GfxOtherColor(060f, 100.0f, 025.1f), "Olive"),
			new ToOtherColor(new GfxColor(000, 128, 000), new GfxOtherColor(120f, 100.0f, 025.1f), "Green"),
			new ToOtherColor(new GfxColor(000, 000, 128), new GfxOtherColor(240f, 100.0f, 025.1f), "Navy"),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			GfxColor rgb = item.Item1;
			GfxOtherColor other = item.Item2;

			// to HSL
			float h, s, l;
			rgb.ToHsl(out h, out s, out l);

			((double)h).Should().BeApproximately((double)other.Item1, 0.01);
			((double)s).Should().BeApproximately((double)other.Item2, 0.01);
			((double)l).Should().BeApproximately((double)other.Item3, 0.01);

			// to RGB
			GfxColor back = GfxColor.FromHsl(other.Item1, other.Item2, other.Item3);

			back.Red.Should().Be(rgb.Red);
			back.Green.Should().Be(rgb.Green);
			back.Blue.Should().Be(rgb.Blue);
			back.Alpha.Should().Be(rgb.Alpha);
		}
	}

	[Fact]
	public void color_rgb_to_hsv()
	{
		//Act
		var tuples = new List<ToOtherColor> {
			new ToOtherColor(new GfxColor(000, 000, 000), new GfxOtherColor(000f, 000.0f, 000.0f), "Black"),
			new ToOtherColor(new GfxColor(255, 000, 000), new GfxOtherColor(000f, 100.0f, 100.0f), "Red"),
			new ToOtherColor(new GfxColor(255, 255, 000), new GfxOtherColor(060f, 100.0f, 100.0f), "Yellow"),
			new ToOtherColor(new GfxColor(255, 255, 255), new GfxOtherColor(000f, 000.0f, 100.0f), "White"),
			new ToOtherColor(new GfxColor(128, 128, 128), new GfxOtherColor(000f, 000.0f, 050.2f), "Gray"),
			new ToOtherColor(new GfxColor(128, 128, 000), new GfxOtherColor(060f, 100.0f, 050.2f), "Olive"),
			new ToOtherColor(new GfxColor(000, 128, 000), new GfxOtherColor(120f, 100.0f, 050.2f), "Green"),
			new ToOtherColor(new GfxColor(000, 000, 128), new GfxOtherColor(240f, 100.0f, 050.2f), "Navy"),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			GfxColor rgb = item.Item1;
			GfxOtherColor other = item.Item2;

			// to HSV
			float h, s, v;
			rgb.ToHsv(out h, out s, out v);

			((double)h).Should().BeApproximately((double)other.Item1, 0.01);
			((double)s).Should().BeApproximately((double)other.Item2, 0.01);
			((double)v).Should().BeApproximately((double)other.Item3, 0.01);

			// to RGB
			GfxColor back = GfxColor.FromHsv(other.Item1, other.Item2, other.Item3);

			back.Red.Should().Be(rgb.Red);
			back.Green.Should().Be(rgb.Green);
			back.Blue.Should().Be(rgb.Blue);
			back.Alpha.Should().Be(rgb.Alpha);
		}
	}

	[Fact]
	public void hex_to_color()
	{
		//Act
		var tuples = new List<Tuple<string, GfxColor>> {
			new Tuple<string, GfxColor>("#ABC", (GfxColor)0xFFAABBCC),
			new Tuple<string, GfxColor>("#ABCD", (GfxColor)0xAABBCCDD),
			new Tuple<string, GfxColor>("#ABCDEF", (GfxColor)0xFFABCDEF),
			new Tuple<string, GfxColor>("#AAABACAD", (GfxColor)0xAAABACAD),
			new Tuple<string, GfxColor>("#A1C", (GfxColor)0xFFAA11CC),
			new Tuple<string, GfxColor>("#A2C3", (GfxColor)0xAA22CC33),
			new Tuple<string, GfxColor>("#A4C5E6", (GfxColor)0xFFA4C5E6),
			new Tuple<string, GfxColor>("#A7A8A9A0", (GfxColor)0xA7A8A9A0),
			new Tuple<string, GfxColor>("ABC", (GfxColor)0xFFAABBCC),
			new Tuple<string, GfxColor>("ABCD", (GfxColor)0xAABBCCDD),
			new Tuple<string, GfxColor>("ABCDEF", (GfxColor)0xFFABCDEF),
			new Tuple<string, GfxColor>("AAABACAD", (GfxColor)0xAAABACAD),
			new Tuple<string, GfxColor>("A1C", (GfxColor)0xFFAA11CC),
			new Tuple<string, GfxColor>("A2C3", (GfxColor)0xAA22CC33),
			new Tuple<string, GfxColor>("A4C5E6", (GfxColor)0xFFA4C5E6),
			new Tuple<string, GfxColor>("A7A8A9A0", (GfxColor)0xA7A8A9A0),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			string hex = item.Item1;
			GfxColor other = item.Item2;

			GfxColor color = GfxColor.Parse(hex);

			color.Should().Be(other);
		}
	}

	[Fact]
	public void invalid_hex_to_color()
	{
		//Act
		var tuples = new List<string> {
			"#ABCDE",
			"#123456ug",
			"12sd",
			"11111111111111",
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			string hex = item;

			GfxColor color;
			var result = GfxColor.TryParse(hex, out color);

			result.Should().BeFalse(hex);
		}
	}

	[Theory]
	[InlineData("  #ABC  ", 0xFFAABBCC)]
	[InlineData("\t#A2C3\n", 0xAA22CC33)]
	[InlineData("  ABCDEF  ", 0xFFABCDEF)]
	[InlineData(" #AAABACAD ", 0xAAABACAD)]
	public void hex_with_whitespace_is_trimmed(string hex, uint expected)
	{
		//Assert
		GfxColor.TryParse(hex, out var color).Should().BeTrue(hex);
		color.Should().Be((GfxColor)expected);
	}

	[Theory]
	[InlineData("#abc", "#ABC")]
	[InlineData("#abcd", "#ABCD")]
	[InlineData("#abcdef", "#ABCDEF")]
	[InlineData("#aabbccdd", "#AABBCCDD")]
	public void hex_parsing_is_case_insensitive(string lower, string upper)
	{
		//Assert
		GfxColor.TryParse(lower, out var lowerColor).Should().BeTrue(lower);
		GfxColor.TryParse(upper, out var upperColor).Should().BeTrue(upper);
		lowerColor.Should().Be(upperColor);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("#")]
	public void null_or_empty_hex_fails_to_parse(string hex)
	{
		//Assert
		GfxColor.TryParse(hex, out var color).Should().BeFalse();
		color.Should().Be(GfxColor.Empty);
		FluentActions.Invoking(() => GfxColor.Parse(hex)).Should().ThrowExactly<ArgumentException>();
	}

	[Theory]
	[InlineData("Red")]
	[InlineData("Blue")]
	[InlineData("Transparent")]
	public void named_colors_are_not_parsed(string name)
	{
		//Assert
		// GfxColor.TryParse only understands hex strings; named colors are not supported.
		GfxColor.TryParse(name, out var color).Should().BeFalse(name);
		color.Should().Be(GfxColor.Empty);
	}

	[Theory]
	[InlineData("# 12345")]
	[InlineData("#  ABCD")]
	[InlineData("# 1234567")]
	[InlineData("#12 345")]
	public void whitespace_inside_hex_is_rejected(string hex)
	{
		//Assert
		// Only whitespace surrounding the whole value is trimmed. Whitespace between the
		// '#' and the digits (or anywhere inside the value) is not valid hex and is rejected.
		GfxColor.TryParse(hex, out var color).Should().BeFalse(hex);
		color.Should().Be(GfxColor.Empty);
	}

	[Theory]
	[InlineData("#ABC", 0xFFAABBCC)]
	[InlineData("ABCDEF", 0xFFABCDEF)]
	[InlineData("#A7A8A9A0", 0xA7A8A9A0)]
	[InlineData("  #a4C5e6  ", 0xFFA4C5E6)]
	public void parse_span_overload_matches_string(string hex, uint expected)
	{
		//Assert
		// ReadOnlySpan<char> TryParse
		GfxColor.TryParse(hex.AsSpan(), out var spanColor).Should().BeTrue(hex);
		spanColor.Should().Be((GfxColor)expected);

		// ReadOnlySpan<char> Parse
		GfxColor.Parse(hex.AsSpan()).Should().Be((GfxColor)expected);

		// and it agrees with the string overload
		GfxColor.TryParse(hex, out var stringColor).Should().BeTrue(hex);
		spanColor.Should().Be(stringColor);
	}

	[Fact]
	public void parse_span_works_on_slice_without_allocating()
	{
		//Arrange
		// A color embedded in a larger buffer can be parsed from a slice, no substring needed.
		var buffer = "color: #1a2b3c;".AsSpan();
		//Act
		var slice = buffer.Slice(7, 7); // "#1a2b3c"

		//Assert
		GfxColor.TryParse(slice, out var color).Should().BeTrue();
		color.Should().Be((GfxColor)0xFF1A2B3C);
	}

	[Fact]
	public void parse_span_rejects_invalid_and_empty()
	{
		//Assert
		GfxColor.TryParse("nope".AsSpan(), out var color).Should().BeFalse();
		color.Should().Be(GfxColor.Empty);

		GfxColor.TryParse(ReadOnlySpan<char>.Empty, out color).Should().BeFalse();
		color.Should().Be(GfxColor.Empty);

		FluentActions.Invoking(() => GfxColor.Parse("nope".AsSpan())).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void premultiplied_colors_have_correct_bit_shift()
	{
		//Arrange
		var isARGB =
			IsWindows || IsLinux;

		//Act
		var color = (GfxColor)0x12345678;

		//Act + Assert
		color.Should().Be(new GfxColor(0x34, 0x56, 0x78, 0x12));

		GfxPMColor pmcolor;
		if (isARGB) {
			pmcolor = (GfxPMColor)0x12345678;
		} else {
			pmcolor = (GfxPMColor)0x12785634;
		}

		((int)color.Alpha).Should().Be(0x12);
		((int)pmcolor.Alpha).Should().Be(0x12);

		((int)color.Red).Should().Be(0x34);
		((int)pmcolor.Red).Should().Be(0x34);

		((int)color.Green).Should().Be(0x56);
		((int)pmcolor.Green).Should().Be(0x56);

		((int)color.Blue).Should().Be(0x78);
		((int)pmcolor.Blue).Should().Be(0x78);

		if (isARGB) {
			// ARGB
			GfxImageInfo.PlatformColorAlphaShift.Should().Be(24);
			GfxImageInfo.PlatformColorRedShift.Should().Be(16);
			GfxImageInfo.PlatformColorGreenShift.Should().Be(8);
			GfxImageInfo.PlatformColorBlueShift.Should().Be(0);
		} else {
			// ABGR
			GfxImageInfo.PlatformColorAlphaShift.Should().Be(24);
			GfxImageInfo.PlatformColorRedShift.Should().Be(0);
			GfxImageInfo.PlatformColorGreenShift.Should().Be(8);
			GfxImageInfo.PlatformColorBlueShift.Should().Be(16);
		}
	}

	[Fact]
	public void make_sure_colors_are_not_broken()
	{
		//Arrange
		var color = new GfxColor(100, 0, 0, 100);

		var paint = new GfxPaint();
		//Act
		paint.Color = color;

		//Assert
		paint.Color.Should().Be(color);
	}

	[Fact]
	public void get_hash_code_is_consistent()
	{
		//Arrange
		var color1 = new GfxColor(100, 0, 0, 100);
		//Act
		var color2 = new GfxColor(100, 0, 0, 100);

		//Assert
		color2.GetHashCode().Should().Be(color1.GetHashCode());
	}

	[Obsolete]
	[Fact]
	public void can_pre_multiply_arrays()
	{
		//Arrange
		var colors = new GfxColor[] { 0x33008200, 0x33008200, 0x33008200, 0x33008200, 0x33008200 };
		var pmcolors = new GfxPMColor[] { 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00 };

		//Act
		var pm = GfxPMColor.PreMultiply(colors);

		//Assert
		pm.Should().Equal(pmcolors);
	}

	[Obsolete]
	[Fact]
	public void can_un_preultiply_arrays()
	{
		//Arrange
		var colors = new GfxColor[] { 0x33008200, 0x33008200, 0x33008200, 0x33008200, 0x33008200 };
		var pmcolors = new GfxPMColor[] { 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00 };

		//Act
		var upm = GfxPMColor.UnPreMultiply(pmcolors);

		//Assert
		upm.Should().Equal(colors);
	}
}
