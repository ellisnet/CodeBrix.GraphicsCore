using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using GfxOtherColor = System.Tuple<float, float, float>;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxColorFTests : GfxTest
{
	private const int Precision = 2;

	[Fact]
	public void make_sure_colors_are_not_broken()
	{
		//Arrange
		var color = new GfxColorF(0.4f, 0, 0, 0.6f);

		var paint = new GfxPaint();
		//Act
		paint.ColorF = color;

		//Assert
		paint.ColorF.Should().Be(color);
		paint.Color.Should().Be((GfxColor)color);
	}

	[Fact]
	public void make_sure_colors_with_color_spaces_work()
	{
		//Arrange
		var color = new GfxColorF(0.3f, 0, 0, 0.6f);

		var paint = new GfxPaint();
		//Act
		paint.SetColor(color, GfxColorSpace.CreateSrgbLinear());

		//Assert
		paint.ColorF.Should().NotBe(color);
	}

	[Fact]
	public void color_with_component()
	{
		//Act
		var color = new GfxColorF();
		//Act + Assert
		color.Red.Should().Be(0);
		color.Green.Should().Be(0);
		color.Blue.Should().Be(0);
		color.Alpha.Should().Be(0);

		var red = color.WithRed(0.5f);
		red.Red.Should().Be(0.5f);
		red.Green.Should().Be(0);
		red.Blue.Should().Be(0);
		red.Alpha.Should().Be(0);

		var green = color.WithGreen(0.5f);
		green.Red.Should().Be(0);
		green.Green.Should().Be(0.5f);
		green.Blue.Should().Be(0);
		green.Alpha.Should().Be(0);

		var blue = color.WithBlue(0.5f);
		blue.Red.Should().Be(0);
		blue.Green.Should().Be(0);
		blue.Blue.Should().Be(0.5f);
		blue.Alpha.Should().Be(0);

		var alpha = color.WithAlpha(0.5f);
		alpha.Red.Should().Be(0);
		alpha.Green.Should().Be(0);
		alpha.Blue.Should().Be(0);
		alpha.Alpha.Should().Be(0.5f);
	}

	public static IEnumerable<object[]> GetBasicColorFToColorConversionData()
	{
		// B/W
		yield return new object[] { GfxColors.Black, new GfxColorF(0, 0, 0, 1) };
		yield return new object[] { GfxColors.White, new GfxColorF(1, 1, 1, 1) };
		// R/G/B
		yield return new object[] { GfxColors.Red, new GfxColorF(1, 0, 0, 1) };
		yield return new object[] { GfxColors.Lime, new GfxColorF(0, 1, 0, 1) };
		yield return new object[] { GfxColors.Blue, new GfxColorF(0, 0, 1, 1) };
		// Empty
		yield return new object[] { new GfxColor(0, 0, 0, 0), new GfxColorF(0, 0, 0, 0) };
		yield return new object[] { new GfxColor(0), new GfxColorF(0, 0, 0, 0) };
		yield return new object[] { new GfxColor(), new GfxColorF() };
	}

	[Theory]
	[MemberData(nameof(GetBasicColorFToColorConversionData))]
	public void basic_color_f_to_color_conversion(GfxColor color, GfxColorF colorf)
	{
		//Act
		var fromF = (GfxColor)colorf;

		//Assert
		fromF.Should().Be(color);
	}

	[Theory]
	[MemberData(nameof(GetBasicColorFToColorConversionData))]
	public void basic_color_to_color_f_conversion(GfxColor color, GfxColorF colorf)
	{
		//Act
		var toF = (GfxColorF)color;

		//Assert
		toF.Should().Be(colorf);
	}

	public static IEnumerable<object[]> GetColorRgbToHslData()
	{
		yield return new object[] { new GfxColorF(0.0f, 0.0f, 0.0f), new GfxOtherColor(000f, 000.0f, 000.0f) };
		yield return new object[] { new GfxColorF(1.0f, 0.0f, 0.0f), new GfxOtherColor(000f, 100.0f, 050.0f) };
		yield return new object[] { new GfxColorF(1.0f, 1.0f, 0.0f), new GfxOtherColor(060f, 100.0f, 050.0f) };
		yield return new object[] { new GfxColorF(1.0f, 1.0f, 1.0f), new GfxOtherColor(000f, 000.0f, 100.0f) };
		yield return new object[] { new GfxColorF(0.5f, 0.5f, 0.5f), new GfxOtherColor(000f, 000.0f, 050.0f) };
		yield return new object[] { new GfxColorF(0.5f, 0.5f, 0.0f), new GfxOtherColor(060f, 100.0f, 025.0f) };
		yield return new object[] { new GfxColorF(0.0f, 0.5f, 0.0f), new GfxOtherColor(120f, 100.0f, 025.0f) };
		yield return new object[] { new GfxColorF(0.0f, 0.0f, 0.5f), new GfxOtherColor(240f, 100.0f, 025.0f) };
	}

	[Theory]
	[MemberData(nameof(GetColorRgbToHslData))]
	public void color_rgb_to_hsl(GfxColorF rgb, GfxOtherColor other)
	{
		//Act
		rgb.ToHsl(out var h, out var s, out var l);

		//Assert
		((double)h).Should().BeApproximately((double)other.Item1, 0.01);
		((double)s).Should().BeApproximately((double)other.Item2, 0.01);
		((double)l).Should().BeApproximately((double)other.Item3, 0.01);
	}

	[Theory]
	[MemberData(nameof(GetColorRgbToHslData))]
	public void color_hslto_rgb(GfxColorF rgb, GfxOtherColor other)
	{
		//Act
		var back = GfxColorF.FromHsl(other.Item1, other.Item2, other.Item3);

		//Assert
		((double)back.Red).Should().BeApproximately((double)rgb.Red, 0.01);
		((double)back.Green).Should().BeApproximately((double)rgb.Green, 0.01);
		((double)back.Blue).Should().BeApproximately((double)rgb.Blue, 0.01);
		((double)back.Alpha).Should().BeApproximately((double)rgb.Alpha, 0.01);
	}

	public static IEnumerable<object[]> GetColorRgbToHsvData()
	{
		yield return new object[] { new GfxColorF(0.0f, 0.0f, 0.0f), new GfxOtherColor(000f, 000.0f, 000.0f) };
		yield return new object[] { new GfxColorF(1.0f, 0.0f, 0.0f), new GfxOtherColor(000f, 100.0f, 100.0f) };
		yield return new object[] { new GfxColorF(1.0f, 1.0f, 0.0f), new GfxOtherColor(060f, 100.0f, 100.0f) };
		yield return new object[] { new GfxColorF(1.0f, 1.0f, 1.0f), new GfxOtherColor(000f, 000.0f, 100.0f) };
		yield return new object[] { new GfxColorF(0.5f, 0.5f, 0.5f), new GfxOtherColor(000f, 000.0f, 050.0f) };
		yield return new object[] { new GfxColorF(0.5f, 0.5f, 0.0f), new GfxOtherColor(060f, 100.0f, 050.0f) };
		yield return new object[] { new GfxColorF(0.0f, 0.5f, 0.0f), new GfxOtherColor(120f, 100.0f, 050.0f) };
		yield return new object[] { new GfxColorF(0.0f, 0.0f, 0.5f), new GfxOtherColor(240f, 100.0f, 050.0f) };
	}

	[Theory]
	[MemberData(nameof(GetColorRgbToHsvData))]
	public void color_rgb_to_hsv(GfxColorF rgb, GfxOtherColor other)
	{
		//Act
		rgb.ToHsv(out var h, out var s, out var v);

		//Assert
		((double)h).Should().BeApproximately((double)other.Item1, 0.01);
		((double)s).Should().BeApproximately((double)other.Item2, 0.01);
		((double)v).Should().BeApproximately((double)other.Item3, 0.01);
	}

	[Theory]
	[MemberData(nameof(GetColorRgbToHsvData))]
	public void color_hsvto_rgb(GfxColorF rgb, GfxOtherColor other)
	{
		//Act
		var back = GfxColorF.FromHsv(other.Item1, other.Item2, other.Item3);

		//Assert
		((double)back.Red).Should().BeApproximately((double)rgb.Red, 0.01);
		((double)back.Green).Should().BeApproximately((double)rgb.Green, 0.01);
		((double)back.Blue).Should().BeApproximately((double)rgb.Blue, 0.01);
		((double)back.Alpha).Should().BeApproximately((double)rgb.Alpha, 0.01);
	}

	public static IEnumerable<object[]> GetClampData()
	{
		// base
		yield return new object[] { new GfxColorF(0, 0, 0, 0), new GfxColorF(0, 0, 0, 0) };
		yield return new object[] { new GfxColorF(0, 1, 0, 1), new GfxColorF(0, 1, 0, 1) };
		yield return new object[] { new GfxColorF(0, 0, 1, 1), new GfxColorF(0, 0, 1, 1) };
		yield return new object[] { new GfxColorF(1, 0, 0, 1), new GfxColorF(1, 0, 0, 1) };
		yield return new object[] { new GfxColorF(0, 1, 0, 1), new GfxColorF(0, 1, 0, 1) };
		yield return new object[] { new GfxColorF(1, 1, 1, 1), new GfxColorF(1, 1, 1, 1) };
		// below
		yield return new object[] { new GfxColorF(0, 0, 0, 0), new GfxColorF(0, 0, 0, 0) };
		yield return new object[] { new GfxColorF(0, -0.5f, 0, 1), new GfxColorF(0, 0, 0, 1) };
		yield return new object[] { new GfxColorF(0, 0, -0.5f, 1), new GfxColorF(0, 0, 0, 1) };
		yield return new object[] { new GfxColorF(-0.5f, 0, 0, 1), new GfxColorF(0, 0, 0, 1) };
		yield return new object[] { new GfxColorF(0, -0.5f, 0, 1), new GfxColorF(0, 0, 0, 1) };
		yield return new object[] { new GfxColorF(-0.5f, -0.5f, -0.5f, -0.5f), new GfxColorF(0, 0, 0, 0) };
		// above
		yield return new object[] { new GfxColorF(0, 0, 0, 0), new GfxColorF(0, 0, 0, 0) };
		yield return new object[] { new GfxColorF(0, 1.5f, 0, 1), new GfxColorF(0, 1, 0, 1) };
		yield return new object[] { new GfxColorF(0, 0, 1.5f, 1), new GfxColorF(0, 0, 1, 1) };
		yield return new object[] { new GfxColorF(1.5f, 0, 0, 1), new GfxColorF(1, 0, 0, 1) };
		yield return new object[] { new GfxColorF(0, 1.5f, 0, 1), new GfxColorF(0, 1, 0, 1) };
		yield return new object[] { new GfxColorF(1.5f, 1.5f, 1.5f, 1.5f), new GfxColorF(1, 1, 1, 1) };
	}

	[Theory]
	[MemberData(nameof(GetClampData))]
	public void clamp(GfxColorF before, GfxColorF after)
	{
		//Act
		var clamp = before.Clamp();

		//Assert
		clamp.Should().Be(after);
	}

}
