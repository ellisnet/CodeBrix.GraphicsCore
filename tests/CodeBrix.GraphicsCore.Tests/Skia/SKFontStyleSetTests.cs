using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKFontStyleSetTests : SKTest
{
	[Fact]
	public void test_can_create_empty()
	{
		//Act
		var set = new SKFontStyleSet();

		//Assert
		set.Should().BeEmpty();
	}

	[Fact]
	public void test_finds_nothing()
	{
		//Arrange
		var fonts = SKFontManager.Default;

		//Act
		var set = fonts.GetFontStyles("Missing Font");
		//Assert
		set.Should().NotBeNull();

		set.Should().BeEmpty();
	}

	[Fact]
	public void test_set_has_at_least_one()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = SKFontManager.Default;

		//Act
		var set = fonts.GetFontStyles(DefaultFontFamily);
		//Assert
		set.Should().NotBeNull();

		(set.Count > 0).Should().BeTrue();
	}

	[Fact]
	public void test_can_get_styles()
	{
		//Arrange
		var fonts = SKFontManager.Default;
		//Act
		var set = fonts.GetFontStyles(DefaultFontFamily);

		//Assert
		for (var i = 0; i < set.Count; i++)
		{
			set[i].Should().NotBeNull();
			set.GetStyleName(i).Should().NotBeNull();
		}
	}

	[Fact]
	public void test_can_create_bold_from_index()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = SKFontManager.Default;
		var set = fonts.GetFontStyles(DefaultFontFamily);

		int idx;
		//Act
		for (idx = 0; idx < set.Count; idx++)
		{
			if (set[idx].Weight == (int)SKFontStyleWeight.Bold)
			{
				// flip the sign so we can confirm that we found it
				idx *= -1;
				break;
			}
		}

		//Act + Assert
		// check that we found something
		(idx <= 0).Should().BeTrue();

		// flip the sign and get the typeface
		var typeface = set.CreateTypeface(-idx);

		typeface.Should().NotBeNull();
		typeface.FontStyle.Weight.Should().Be((int)SKFontStyleWeight.Bold);
	}

	[Fact]
	public void test_can_create_bold()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = SKFontManager.Default;
		var set = fonts.GetFontStyles(DefaultFontFamily);

		//Act
		var typeface = set.CreateTypeface(SKFontStyle.Bold);

		//Assert
		typeface.Should().NotBeNull();
		typeface.FontStyle.Weight.Should().Be((int)SKFontStyleWeight.Bold);
	}

	[Fact]
	public void test_can_iterate()
	{
		//Arrange
		var fonts = SKFontManager.Default;
		var set = fonts.GetFontStyles(DefaultFontFamily);

		var count = 0;
		//Act
		foreach (var style in set)
		{
			count++;
		}

		//Assert
		count.Should().Be(set.Count);
	}

	[Fact]
	public void create_typeface_returns_same_typeface()
	{
		//Arrange
		var fonts = SKFontManager.Default;
		var set = fonts.GetFontStyles(DefaultFontFamily);

		var tf1 = set.CreateTypeface(SKFontStyle.Normal);
		//Act
		var tf2 = set.CreateTypeface(SKFontStyle.Normal);

		//Assert
		tf2.Should().BeSameAs(tf1);
	}

	[Fact]
	public unsafe void create_typeface_dispose_does_not_dispose()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = SKFontManager.Default;
		var set = fonts.GetFontStyles(DefaultFontFamily);

		var tf1 = set.CreateTypeface(SKFontStyle.Normal);
		//Act
		var tf2 = set.CreateTypeface(SKFontStyle.Normal);

		//Act + Assert
		tf2.Should().BeSameAs(tf1);

		tf1.Dispose();

		tf1.Handle.Should().NotBe(IntPtr.Zero);
		tf1.IsDisposed.Should().BeFalse();
	}

	[Fact]
	public void style_returns_same_typeface()
	{
		//Arrange
		var fonts = SKFontManager.Default;

		var set = fonts.GetFontStyles(DefaultFontFamily);
		var tf1 = set.CreateTypeface(SKFontStyle.Normal);

		//Act
		var tf2 = fonts.MatchFamily(DefaultFontFamily, SKFontStyle.Normal);

		//Assert
		tf2.Should().BeSameAs(tf1);
	}
}
