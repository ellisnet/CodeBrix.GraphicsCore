using System;
using System.Buffers;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBFontFuncsTests : HBTests
{
	[Fact]
	public void immutable_functions_should_not_change()
	{
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.MakeImmutable();
			FluentActions.Invoking(() => fontFuncs.SetHorizontalGlyphAdvanceDelegate((a, b, c) => 1337)).Should().ThrowExactly<InvalidOperationException>();
		}
	}

	[Fact]
	public void should_set_glyph_contour_point_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			var expected = 1337;

			fontFuncs.SetGlyphContourPointDelegate((Font f, object fd, uint g, uint p, out int px, out int py) =>
			{
				px = expected;
				py = expected;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetGlyphContourPoint('H', 0, out var x, out var y);

			result.Should().BeTrue();
			x.Should().Be(expected);
		}
	}

	[Fact]
	public void should_set_horizontal_font_extents_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			var expected = new FontExtents { Ascender = 1337 };

			fontFuncs.SetHorizontalFontExtentsDelegate((Font f, object fd, out FontExtents e) =>
			{
				e = expected;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetHorizontalFontExtents(out var extents);

			result.Should().BeTrue();
			extents.Should().Be(expected);
		}
	}

	[Fact]
	public void should_set_glyph_extents_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			var expected = new GlyphExtents { Height = 1337 };

			fontFuncs.SetGlyphExtentsDelegate((Font f, object fd, uint g, out GlyphExtents e) =>
			{
				e = expected;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetGlyphExtents('H', out var extents);

			result.Should().BeTrue();
			extents.Should().Be(expected);
		}
	}

	[Fact]
	public void should_set_glyph_from_name_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetGlyphFromNameDelegate((Font f, object fd, string n, out uint g) =>
			{
				g = n[0];
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetGlyphFromName("H", out var glyph);

			result.Should().BeTrue();
			glyph.Should().Be('H');
		}
	}

	[Fact]
	public void should_set_glyph_name_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetGlyphNameDelegate((Font f, object fd, uint g, out string n) =>
			{
				n = ((char)g).ToString();
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetGlyphName('H', out var name);

			result.Should().BeTrue();
			name.Should().Be("H");
		}
	}

	[Fact]
	public void try_get_glyph_name_is_correct_with_delegate()
	{
		//Arrange
		// get an array and fill it with things
		var pool = ArrayPool<byte>.Shared;
		var buffer = pool.Rent(Font.NameBufferLength);
		for (int i = 0; i < buffer.Length; i++)
			buffer[i] = (byte)i;
		//Act
		pool.Return(buffer);

		//Assert
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetGlyphNameDelegate((Font f, object fd, uint g, out string n) =>
			{
				n = ((char)g).ToString();
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetGlyphName('H', out var name);

			result.Should().BeTrue();
			name.Should().Be("H");
		}
	}

	[Fact]
	public void should_set_horizontal_glyph_advance_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetHorizontalGlyphAdvanceDelegate((f, fd, g) => 1337);

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var advance = font.GetHorizontalGlyphAdvance(49);

			advance.Should().Be(1337);
		}
	}

	[Fact]
	public void should_set_nominal_glyph_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetNominalGlyphDelegate((Font f, object fd, uint u, out uint g) =>
			{
				g = 1337u;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetNominalGlyph(49, out var glyph);

			result.Should().BeTrue();
			glyph.Should().Be(1337u);
		}
	}

	[Fact]
	public void should_set_nominal_glyphs_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetNominalGlyphsDelegate((_, __, c, u, g) =>
			{
				g[0] = 1337;
				return 1;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetNominalGlyph(49, out var glyph);

			result.Should().BeTrue();
			glyph.Should().Be(1337u);
		}
	}

	[Fact]
	public void should_set_horizontal_glyph_advances_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetHorizontalGlyphAdvancesDelegate((f, fd, c, g, a) =>
			{
				a[0] = 1337;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var advance = font.GetHorizontalGlyphAdvance(49u);

			advance.Should().Be(1337);
		}
	}

	[Fact]
	public void should_set_horizontal_glyph_origin_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetHorizontalGlyphOriginDelegate((Font f, object fd, uint g, out int px, out int py) =>
			{
				px = 1337;
				py = 1337;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetHorizontalGlyphOrigin(49, out var x, out _);

			result.Should().BeTrue();
			x.Should().Be(1337);
		}
	}

	[Fact]
	public void should_set_variation_glyph_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetVariationGlyphDelegate((Font _, object __, uint u, uint v, out uint g) =>
			{
				g = 1337;
				return true;
			});

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var result = font.TryGetVariationGlyph(49, 0, out var glyph);

			result.Should().BeTrue();
			glyph.Should().Be(1337u);
		}
	}

	[Fact]
	public void should_set_horizontal_glyph_kerning_delegate()
	{
		using (var font = new Font(Font))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetHorizontalGlyphKerningDelegate((_, __, f, s) => 1337);

			fontFuncs.MakeImmutable();

			font.SetFontFunctions(fontFuncs, "FontData");

			var kerning = font.GetHorizontalGlyphKerning(49, 50);

			kerning.Should().Be(1337);
		}
	}

	[Fact]
	public void false_returning_delegates_should_return_false()
	{
		using (var font = new Font(Face.Empty))
		using (var fontFuncs = new FontFunctions())
		{
			fontFuncs.SetHorizontalFontExtentsDelegate((Font f, object fd, out FontExtents e) =>
			{
				e = default;
				return false;
			});
			fontFuncs.SetVerticalFontExtentsDelegate((Font f, object fd, out FontExtents e) =>
			{
				e = default;
				return false;
			});
			fontFuncs.SetNominalGlyphDelegate((Font f, object fd, uint u, out uint g) =>
			{
				g = 0;
				return false;
			});
			fontFuncs.SetVariationGlyphDelegate((Font f, object fd, uint u, uint v, out uint g) =>
			{
				g = 0;
				return false;
			});
			fontFuncs.SetHorizontalGlyphOriginDelegate((Font f, object fd, uint g, out int px, out int py) =>
			{
				px = 0;
				py = 0;
				return false;
			});
			fontFuncs.SetVerticalGlyphOriginDelegate((Font f, object fd, uint g, out int px, out int py) =>
			{
				px = 0;
				py = 0;
				return false;
			});
			fontFuncs.SetGlyphExtentsDelegate((Font f, object fd, uint g, out GlyphExtents e) =>
			{
				e = default;
				return false;
			});
			fontFuncs.SetGlyphContourPointDelegate((Font f, object fd, uint g, uint p, out int px, out int py) =>
			{
				px = 0;
				py = 0;
				return false;
			});
			fontFuncs.SetGlyphNameDelegate((Font f, object fd, uint g, out string n) =>
			{
				n = string.Empty;
				return false;
			});
			fontFuncs.SetGlyphFromNameDelegate((Font f, object fd, string n, out uint g) =>
			{
				g = 0;
				return false;
			});

			fontFuncs.MakeImmutable();
			font.SetFontFunctions(fontFuncs, "FontData");

			font.TryGetHorizontalFontExtents(out _).Should().BeFalse();
			font.TryGetVerticalFontExtents(out _).Should().BeFalse();
			font.TryGetNominalGlyph('H', out _).Should().BeFalse();
			font.TryGetVariationGlyph('H', 1, out _).Should().BeFalse();
			font.TryGetHorizontalGlyphOrigin('H', out _, out _).Should().BeFalse();
			font.TryGetVerticalGlyphOrigin('H', out _, out _).Should().BeFalse();
			font.TryGetGlyphExtents('H', out _).Should().BeFalse();
			font.TryGetGlyphContourPoint('H', 0, out _, out _).Should().BeFalse();
			font.TryGetGlyphName('H', out _).Should().BeFalse();
			font.TryGetGlyphFromName("H", out _).Should().BeFalse();
		}
	}
}
