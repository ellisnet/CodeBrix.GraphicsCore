using System.IO;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class ColorExtensionsTests : HBTests
{
	// HBColor -> GfxColor

	[Fact]
	public void to_sk_color_preserves_channels ()
	{
		//Arrange
		var hb = new HBColor (0xAA, 0xBB, 0xCC, 0xFF);
		//Act
		var sk = hb.ToGfxColor ();

		//Assert
		sk.Red.Should().Be((byte)0xAA);
		sk.Green.Should().Be((byte)0xBB);
		sk.Blue.Should().Be((byte)0xCC);
		sk.Alpha.Should().Be((byte)0xFF);
	}

	[Fact]
	public void to_sk_color_with_opaque_black ()
	{
		//Arrange
		var hb = new HBColor (0, 0, 0, 255);
		//Act
		var sk = hb.ToGfxColor ();

		//Assert
		sk.Should().Be(CodeBrix.GraphicsCore.Skia.GfxColors.Black);
	}

	[Fact]
	public void to_sk_color_with_opaque_white ()
	{
		//Arrange
		var hb = new HBColor (255, 255, 255, 255);
		//Act
		var sk = hb.ToGfxColor ();

		//Assert
		sk.Should().Be(CodeBrix.GraphicsCore.Skia.GfxColors.White);
	}

	[Fact]
	public void to_sk_color_with_transparent ()
	{
		//Arrange
		var hb = new HBColor (0, 0, 0, 0);
		//Act
		var sk = hb.ToGfxColor ();

		//Assert
		sk.Alpha.Should().Be((byte)0);
	}

	[Fact]
	public void to_sk_color_works_with_real_palette_colors ()
	{
		//Arrange
		using var blob = Blob.FromFile (Path.Combine (PathToFonts, "test_glyphs-COLRv1.ttf"));
		using var face = new Face (blob, 0);
		//Act
		var colors = face.GetPaletteColors (0);
		//Assert
		colors.Should().NotBeEmpty();

		foreach (var hbColor in colors) {
			var skColor = hbColor.ToGfxColor ();

			skColor.Red.Should().Be(hbColor.Red);
			skColor.Green.Should().Be(hbColor.Green);
			skColor.Blue.Should().Be(hbColor.Blue);
			skColor.Alpha.Should().Be(hbColor.Alpha);
		}
	}

	// HBColor -> GfxColorF

	[Fact]
	public void to_sk_color_f_normalizes_channels ()
	{
		//Arrange
		var hb = new HBColor (255, 128, 0, 204);
		//Act
		var skF = hb.ToGfxColorF ();

		//Assert
		skF.Red.Should().BeApproximately(1.0f, 0.01f);
		skF.Green.Should().BeApproximately(128 / 255f, 0.01f);
		skF.Blue.Should().BeApproximately(0.0f, 0.01f);
		skF.Alpha.Should().BeApproximately(204 / 255f, 0.01f);
	}

	[Fact]
	public void to_sk_color_f_opaque_white_is_all_ones ()
	{
		//Arrange
		var hb = new HBColor (255, 255, 255, 255);
		//Act
		var skF = hb.ToGfxColorF ();

		//Assert
		skF.Red.Should().BeApproximately(1.0f, 0.001f);
		skF.Green.Should().BeApproximately(1.0f, 0.001f);
		skF.Blue.Should().BeApproximately(1.0f, 0.001f);
		skF.Alpha.Should().BeApproximately(1.0f, 0.001f);
	}

	[Fact]
	public void to_sk_color_f_black_is_all_zeros ()
	{
		//Arrange
		var hb = new HBColor (0, 0, 0, 0);
		//Act
		var skF = hb.ToGfxColorF ();

		//Assert
		skF.Red.Should().Be(0.0f);
		skF.Green.Should().Be(0.0f);
		skF.Blue.Should().Be(0.0f);
		skF.Alpha.Should().Be(0.0f);
	}

	// GfxColor -> HBColor

	[Fact]
	public void sk_color_to_hb_color_roundtrips ()
	{
		//Arrange
		var original = new CodeBrix.GraphicsCore.Skia.GfxColor (0xAA, 0xBB, 0xCC, 0xFF);
		var hbColor = original.ToHBColor ();
		//Act
		var converted = hbColor.ToGfxColor ();

		//Assert
		converted.Should().Be(original);
	}

	[Fact]
	public void sk_color_to_hb_color_preserves_channels ()
	{
		//Arrange
		var sk = new CodeBrix.GraphicsCore.Skia.GfxColor (10, 20, 30, 40);
		//Act
		var hb = sk.ToHBColor ();

		//Assert
		hb.Red.Should().Be((byte)10);
		hb.Green.Should().Be((byte)20);
		hb.Blue.Should().Be((byte)30);
		hb.Alpha.Should().Be((byte)40);
	}

	// GfxColorF -> HBColor

	[Fact]
	public void sk_color_f_to_hb_color_converts_correctly ()
	{
		//Arrange
		var skF = new CodeBrix.GraphicsCore.Skia.GfxColorF (1.0f, 0.5f, 0.0f, 0.8f);
		//Act
		var hb = skF.ToHBColor ();

		//Assert
		hb.Red.Should().Be((byte)255);
		hb.Green.Should().Be((byte)128);
		hb.Blue.Should().Be((byte)0);
		hb.Alpha.Should().Be((byte)204);
	}

	[Fact]
	public void sk_color_f_to_hb_color_clamps_negative_values ()
	{
		//Arrange
		var skF = new CodeBrix.GraphicsCore.Skia.GfxColorF (-0.5f, -1.0f, 0.0f, 1.0f);
		//Act
		var hb = skF.ToHBColor ();

		//Assert
		hb.Red.Should().Be((byte)0);
		hb.Green.Should().Be((byte)0);
		hb.Blue.Should().Be((byte)0);
		hb.Alpha.Should().Be((byte)255);
	}

	[Fact]
	public void sk_color_f_to_hb_color_clamps_overflow_values ()
	{
		//Arrange
		var skF = new CodeBrix.GraphicsCore.Skia.GfxColorF (2.0f, 1.5f, 1.0f, 0.0f);
		//Act
		var hb = skF.ToHBColor ();

		//Assert
		hb.Red.Should().Be((byte)255);
		hb.Green.Should().Be((byte)255);
		hb.Blue.Should().Be((byte)255);
		hb.Alpha.Should().Be((byte)0);
	}

	[Fact]
	public void sk_color_f_to_hb_color_roundtrips ()
	{
		//Arrange
		// Due to 8-bit quantization, use values that map cleanly
		var original = new CodeBrix.GraphicsCore.Skia.GfxColorF (1.0f, 0.0f, 1.0f, 1.0f);
		var hb = original.ToHBColor ();
		//Act
		var converted = hb.ToGfxColorF ();

		//Assert
		converted.Red.Should().BeApproximately(original.Red, 0.01f);
		converted.Green.Should().BeApproximately(original.Green, 0.01f);
		converted.Blue.Should().BeApproximately(original.Blue, 0.01f);
		converted.Alpha.Should().BeApproximately(original.Alpha, 0.01f);
	}

	// Batch: ToGfxColors

	[Fact]
	public void to_sk_colors_converts_array ()
	{
		//Arrange
		var hbColors = new[] {
			new HBColor (255, 0, 0, 255),
			new HBColor (0, 255, 0, 255),
			new HBColor (0, 0, 255, 128),
		};
		//Act
		var skColors = hbColors.ToGfxColors ();

		//Assert
		skColors.Length.Should().Be(3);

		skColors[0].Red.Should().Be((byte)255);
		skColors[0].Green.Should().Be((byte)0);
		skColors[0].Blue.Should().Be((byte)0);

		skColors[1].Red.Should().Be((byte)0);
		skColors[1].Green.Should().Be((byte)255);
		skColors[1].Blue.Should().Be((byte)0);

		skColors[2].Red.Should().Be((byte)0);
		skColors[2].Green.Should().Be((byte)0);
		skColors[2].Blue.Should().Be((byte)255);
		skColors[2].Alpha.Should().Be((byte)128);
	}

	[Fact]
	public void to_sk_colors_with_null_returns_null ()
	{
		//Arrange
		HBColor[] hbColors = null;
		//Act
		var result = hbColors.ToGfxColors ();

		//Assert
		result.Should().BeNull();
	}

	[Fact]
	public void to_sk_colors_with_empty_returns_empty ()
	{
		//Arrange
		var hbColors = System.Array.Empty<HBColor> ();
		//Act
		var result = hbColors.ToGfxColors ();

		//Assert
		result.Should().BeEmpty();
	}
}
