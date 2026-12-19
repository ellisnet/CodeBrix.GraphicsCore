using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBColorTests : HBTests
{
	// Construction

	[Fact]
	public void constructor_from_components_roundtrips ()
	{
		//Act
		var color = new HBColor (0xAA, 0xBB, 0xCC, 0xFF);

		//Assert
		color.Red.Should().Be((byte)0xAA);
		color.Green.Should().Be((byte)0xBB);
		color.Blue.Should().Be((byte)0xCC);
		color.Alpha.Should().Be((byte)0xFF);
	}

	[Fact]
	public void constructor_from_raw_value_preserves_layout ()
	{
		//Act
		// hb_color_t layout: 0xBBGGRRAA
		var color = new HBColor (0xCCBBAA_FFu);

		//Assert
		color.Red.Should().Be((byte)0xAA);
		color.Green.Should().Be((byte)0xBB);
		color.Blue.Should().Be((byte)0xCC);
		color.Alpha.Should().Be((byte)0xFF);
		color.Value.Should().Be(0xCCBBAA_FFu);
	}

	[Fact]
	public void component_constructor_produces_correct_raw_value ()
	{
		//Act
		var color = new HBColor (0xAA, 0xBB, 0xCC, 0xFF);

		//Assert
		// Verify raw uint layout: 0xBBGGRRAA
		color.Value.Should().Be(0xCCBBAA_FFu);
	}

	// Well-known colors

	[Fact]
	public void opaque_black ()
	{
		//Act
		var color = new HBColor (0, 0, 0, 255);

		//Assert
		color.Red.Should().Be((byte)0);
		color.Green.Should().Be((byte)0);
		color.Blue.Should().Be((byte)0);
		color.Alpha.Should().Be((byte)255);
		color.Value.Should().Be(0x000000_FFu);
	}

	[Fact]
	public void opaque_white ()
	{
		//Act
		var color = new HBColor (255, 255, 255, 255);

		//Assert
		color.Red.Should().Be((byte)255);
		color.Green.Should().Be((byte)255);
		color.Blue.Should().Be((byte)255);
		color.Alpha.Should().Be((byte)255);
		color.Value.Should().Be(0xFFFFFF_FFu);
	}

	[Fact]
	public void transparent_black ()
	{
		//Act
		var color = new HBColor (0, 0, 0, 0);

		//Assert
		color.Red.Should().Be((byte)0);
		color.Green.Should().Be((byte)0);
		color.Blue.Should().Be((byte)0);
		color.Alpha.Should().Be((byte)0);
		color.Value.Should().Be(0x00000000u);
	}

	[Fact]
	public void pure_red_is_distinct_from_pure_blue ()
	{
		//Arrange
		var red = new HBColor (255, 0, 0, 255);
		//Act
		var blue = new HBColor (0, 0, 255, 255);

		//Assert
		blue.Value.Should().NotBe(red.Value);
		red.Red.Should().Be((byte)255);
		red.Blue.Should().Be((byte)0);
		blue.Red.Should().Be((byte)0);
		blue.Blue.Should().Be((byte)255);
	}

	// Operators

	[Fact]
	public void implicit_conversion_to_uint ()
	{
		//Arrange
		var color = new HBColor (0xAA, 0xBB, 0xCC, 0xFF);
		//Act
		uint value = color;

		//Assert
		value.Should().Be(color.Value);
	}

	[Fact]
	public void explicit_conversion_from_uint ()
	{
		//Arrange
		uint raw = 0xCCBBAA_FFu;
		//Act
		var color = (HBColor)raw;

		//Assert
		color.Red.Should().Be((byte)0xAA);
		color.Green.Should().Be((byte)0xBB);
		color.Blue.Should().Be((byte)0xCC);
		color.Alpha.Should().Be((byte)0xFF);
	}

	// Equality

	[Fact]
	public void equal_colors_are_equal ()
	{
		//Arrange
		var a = new HBColor (10, 20, 30, 40);
		//Act
		var b = new HBColor (10, 20, 30, 40);

		//Assert
		(a == b).Should().BeTrue();
		(a != b).Should().BeFalse();
		a.Equals (b).Should().BeTrue();
		a.Equals ((object)b).Should().BeTrue();
		b.GetHashCode ().Should().Be(a.GetHashCode ());
	}

	[Fact]
	public void different_colors_are_not_equal ()
	{
		//Arrange
		var a = new HBColor (10, 20, 30, 40);
		//Act
		var b = new HBColor (10, 20, 30, 41);

		//Assert
		(a == b).Should().BeFalse();
		(a != b).Should().BeTrue();
		a.Equals (b).Should().BeFalse();
	}

	[Fact]
	public void not_equal_to_null ()
	{
		//Act
		var color = new HBColor (1, 2, 3, 4);

		//Assert
		color.Equals (null).Should().BeFalse();
	}

	// ToString

	[Fact]
	public void to_string_formats_as_argb_hex ()
	{
		//Act
		var color = new HBColor (0xAA, 0xBB, 0xCC, 0xFF);

		//Assert
		color.ToString ().Should().Be("#FFAABBCC");
	}

	[Fact]
	public void to_string_pads_with_zeros ()
	{
		//Act
		var color = new HBColor (0, 0, 0, 0);

		//Assert
		color.ToString ().Should().Be("#00000000");
	}
}
