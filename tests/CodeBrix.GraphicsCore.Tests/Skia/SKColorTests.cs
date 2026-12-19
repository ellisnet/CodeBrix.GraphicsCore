using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using SKOtherColor = System.Tuple<float, float, float>;
using ToOtherColor = System.Tuple<CodeBrix.GraphicsCore.Skia.SKColor, System.Tuple<float, float, float>, string>;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKColorTests : SKTest
{
	private const int Precision = 2;

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void color_with_component()
	{
		//Act
		var color = new SKColor();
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
			new ToOtherColor(new SKColor(000, 000, 000), new SKOtherColor(000f, 000.0f, 000.0f), "Black"),
			new ToOtherColor(new SKColor(255, 000, 000), new SKOtherColor(000f, 100.0f, 050.0f), "Red"),
			new ToOtherColor(new SKColor(255, 255, 000), new SKOtherColor(060f, 100.0f, 050.0f), "Yellow"),
			new ToOtherColor(new SKColor(255, 255, 255), new SKOtherColor(000f, 000.0f, 100.0f), "White"),
			new ToOtherColor(new SKColor(128, 128, 128), new SKOtherColor(000f, 000.0f, 050.2f), "Gray"),
			new ToOtherColor(new SKColor(128, 128, 000), new SKOtherColor(060f, 100.0f, 025.1f), "Olive"),
			new ToOtherColor(new SKColor(000, 128, 000), new SKOtherColor(120f, 100.0f, 025.1f), "Green"),
			new ToOtherColor(new SKColor(000, 000, 128), new SKOtherColor(240f, 100.0f, 025.1f), "Navy"),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			SKColor rgb = item.Item1;
			SKOtherColor other = item.Item2;

			// to HSL
			float h, s, l;
			rgb.ToHsl(out h, out s, out l);

			((double)h).Should().BeApproximately((double)other.Item1, 0.01);
			((double)s).Should().BeApproximately((double)other.Item2, 0.01);
			((double)l).Should().BeApproximately((double)other.Item3, 0.01);

			// to RGB
			SKColor back = SKColor.FromHsl(other.Item1, other.Item2, other.Item3);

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
			new ToOtherColor(new SKColor(000, 000, 000), new SKOtherColor(000f, 000.0f, 000.0f), "Black"),
			new ToOtherColor(new SKColor(255, 000, 000), new SKOtherColor(000f, 100.0f, 100.0f), "Red"),
			new ToOtherColor(new SKColor(255, 255, 000), new SKOtherColor(060f, 100.0f, 100.0f), "Yellow"),
			new ToOtherColor(new SKColor(255, 255, 255), new SKOtherColor(000f, 000.0f, 100.0f), "White"),
			new ToOtherColor(new SKColor(128, 128, 128), new SKOtherColor(000f, 000.0f, 050.2f), "Gray"),
			new ToOtherColor(new SKColor(128, 128, 000), new SKOtherColor(060f, 100.0f, 050.2f), "Olive"),
			new ToOtherColor(new SKColor(000, 128, 000), new SKOtherColor(120f, 100.0f, 050.2f), "Green"),
			new ToOtherColor(new SKColor(000, 000, 128), new SKOtherColor(240f, 100.0f, 050.2f), "Navy"),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			SKColor rgb = item.Item1;
			SKOtherColor other = item.Item2;

			// to HSV
			float h, s, v;
			rgb.ToHsv(out h, out s, out v);

			((double)h).Should().BeApproximately((double)other.Item1, 0.01);
			((double)s).Should().BeApproximately((double)other.Item2, 0.01);
			((double)v).Should().BeApproximately((double)other.Item3, 0.01);

			// to RGB
			SKColor back = SKColor.FromHsv(other.Item1, other.Item2, other.Item3);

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
		var tuples = new List<Tuple<string, SKColor>> {
			new Tuple<string, SKColor>("#ABC", (SKColor)0xFFAABBCC),
			new Tuple<string, SKColor>("#ABCD", (SKColor)0xAABBCCDD),
			new Tuple<string, SKColor>("#ABCDEF", (SKColor)0xFFABCDEF),
			new Tuple<string, SKColor>("#AAABACAD", (SKColor)0xAAABACAD),
			new Tuple<string, SKColor>("#A1C", (SKColor)0xFFAA11CC),
			new Tuple<string, SKColor>("#A2C3", (SKColor)0xAA22CC33),
			new Tuple<string, SKColor>("#A4C5E6", (SKColor)0xFFA4C5E6),
			new Tuple<string, SKColor>("#A7A8A9A0", (SKColor)0xA7A8A9A0),
			new Tuple<string, SKColor>("ABC", (SKColor)0xFFAABBCC),
			new Tuple<string, SKColor>("ABCD", (SKColor)0xAABBCCDD),
			new Tuple<string, SKColor>("ABCDEF", (SKColor)0xFFABCDEF),
			new Tuple<string, SKColor>("AAABACAD", (SKColor)0xAAABACAD),
			new Tuple<string, SKColor>("A1C", (SKColor)0xFFAA11CC),
			new Tuple<string, SKColor>("A2C3", (SKColor)0xAA22CC33),
			new Tuple<string, SKColor>("A4C5E6", (SKColor)0xFFA4C5E6),
			new Tuple<string, SKColor>("A7A8A9A0", (SKColor)0xA7A8A9A0),
		};

		//Assert
		foreach (var item in tuples)
		{
			// values
			string hex = item.Item1;
			SKColor other = item.Item2;

			SKColor color = SKColor.Parse(hex);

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

			SKColor color;
			var result = SKColor.TryParse(hex, out color);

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
		SKColor.TryParse(hex, out var color).Should().BeTrue(hex);
		color.Should().Be((SKColor)expected);
	}

	[Theory]
	[InlineData("#abc", "#ABC")]
	[InlineData("#abcd", "#ABCD")]
	[InlineData("#abcdef", "#ABCDEF")]
	[InlineData("#aabbccdd", "#AABBCCDD")]
	public void hex_parsing_is_case_insensitive(string lower, string upper)
	{
		//Assert
		SKColor.TryParse(lower, out var lowerColor).Should().BeTrue(lower);
		SKColor.TryParse(upper, out var upperColor).Should().BeTrue(upper);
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
		SKColor.TryParse(hex, out var color).Should().BeFalse();
		color.Should().Be(SKColor.Empty);
		FluentActions.Invoking(() => SKColor.Parse(hex)).Should().ThrowExactly<ArgumentException>();
	}

	[Theory]
	[InlineData("Red")]
	[InlineData("Blue")]
	[InlineData("Transparent")]
	public void named_colors_are_not_parsed(string name)
	{
		//Assert
		// SKColor.TryParse only understands hex strings; named colors are not supported.
		SKColor.TryParse(name, out var color).Should().BeFalse(name);
		color.Should().Be(SKColor.Empty);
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
		SKColor.TryParse(hex, out var color).Should().BeFalse(hex);
		color.Should().Be(SKColor.Empty);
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
		SKColor.TryParse(hex.AsSpan(), out var spanColor).Should().BeTrue(hex);
		spanColor.Should().Be((SKColor)expected);

		// ReadOnlySpan<char> Parse
		SKColor.Parse(hex.AsSpan()).Should().Be((SKColor)expected);

		// and it agrees with the string overload
		SKColor.TryParse(hex, out var stringColor).Should().BeTrue(hex);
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
		SKColor.TryParse(slice, out var color).Should().BeTrue();
		color.Should().Be((SKColor)0xFF1A2B3C);
	}

	[Fact]
	public void parse_span_rejects_invalid_and_empty()
	{
		//Assert
		SKColor.TryParse("nope".AsSpan(), out var color).Should().BeFalse();
		color.Should().Be(SKColor.Empty);

		SKColor.TryParse(ReadOnlySpan<char>.Empty, out color).Should().BeFalse();
		color.Should().Be(SKColor.Empty);

		FluentActions.Invoking(() => SKColor.Parse("nope".AsSpan())).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void premultiplied_colors_have_correct_bit_shift()
	{
		//Arrange
		var isARGB =
			IsWindows || IsLinux;

		//Act
		var color = (SKColor)0x12345678;

		//Act + Assert
		color.Should().Be(new SKColor(0x34, 0x56, 0x78, 0x12));

		SKPMColor pmcolor;
		if (isARGB) {
			pmcolor = (SKPMColor)0x12345678;
		} else {
			pmcolor = (SKPMColor)0x12785634;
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
			SKImageInfo.PlatformColorAlphaShift.Should().Be(24);
			SKImageInfo.PlatformColorRedShift.Should().Be(16);
			SKImageInfo.PlatformColorGreenShift.Should().Be(8);
			SKImageInfo.PlatformColorBlueShift.Should().Be(0);
		} else {
			// ABGR
			SKImageInfo.PlatformColorAlphaShift.Should().Be(24);
			SKImageInfo.PlatformColorRedShift.Should().Be(0);
			SKImageInfo.PlatformColorGreenShift.Should().Be(8);
			SKImageInfo.PlatformColorBlueShift.Should().Be(16);
		}
	}

	[Fact]
	public void make_sure_colors_are_not_broken()
	{
		//Arrange
		var color = new SKColor(100, 0, 0, 100);

		var paint = new SKPaint();
		//Act
		paint.Color = color;

		//Assert
		paint.Color.Should().Be(color);
	}

	[Fact]
	public void get_hash_code_is_consistent()
	{
		//Arrange
		var color1 = new SKColor(100, 0, 0, 100);
		//Act
		var color2 = new SKColor(100, 0, 0, 100);

		//Assert
		color2.GetHashCode().Should().Be(color1.GetHashCode());
	}

	[Obsolete]
	[Fact]
	public void can_pre_multiply_arrays()
	{
		//Arrange
		var colors = new SKColor[] { 0x33008200, 0x33008200, 0x33008200, 0x33008200, 0x33008200 };
		var pmcolors = new SKPMColor[] { 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00 };

		//Act
		var pm = SKPMColor.PreMultiply(colors);

		//Assert
		pm.Should().Equal(pmcolors);
	}

	[Obsolete]
	[Fact]
	public void can_un_preultiply_arrays()
	{
		//Arrange
		var colors = new SKColor[] { 0x33008200, 0x33008200, 0x33008200, 0x33008200, 0x33008200 };
		var pmcolors = new SKPMColor[] { 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00, 0x33001A00 };

		//Act
		var upm = SKPMColor.UnPreMultiply(pmcolors);

		//Assert
		upm.Should().Equal(colors);
	}
}
