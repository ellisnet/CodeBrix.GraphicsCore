using System;
using System.Globalization;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBCommonTests : HBTests
{
	[Fact]
	public void should_create_language_by_culture()
	{
		//Act
		var language = new Language(new CultureInfo("en"));

		//Assert
		language.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Fact]
	public void should_create_language_by_string()
	{
		//Act
		var language = new Language("en");

		//Assert
		language.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Fact]
	public void language_should_be_equal()
	{
		//Arrange
		var langA = new Language("en");

		//Act
		var langB = new Language("en");

		//Assert
		langB.Should().Be(langA);
	}
}
