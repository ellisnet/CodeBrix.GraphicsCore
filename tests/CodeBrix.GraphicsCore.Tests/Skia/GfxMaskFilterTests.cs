using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

public class GfxMaskFilterTests : GfxTest
{
	[Fact]
	public void CreateTable_names_the_required_length ()
	{
		//Arrange
		Action action = () => GfxMaskFilter.CreateTable (new byte[10]);

		//Act + Assert
		action.Should ().Throw<ArgumentException> ().Which.Message.Should ().Contain ("a length of 256");
	}
}
