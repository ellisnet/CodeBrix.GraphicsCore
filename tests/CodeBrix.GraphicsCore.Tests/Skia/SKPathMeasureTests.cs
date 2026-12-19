using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKPathMeasureTests : SKTest
{
	[Fact]
	public void constructor_throws_on_null_path_argument()
	{
		//Assert
		var ex = FluentActions.Invoking(() => new SKPathMeasure(null)).Should().ThrowExactly<ArgumentNullException>().Which;
		ex.ParamName.Should().Be("path");
	}

	[Fact]
	public void constructor_does_not_thrown_on_non_null_path_argument()
	{
		//Arrange
		var path = new SKPath();
		//Act
		var pm = new SKPathMeasure(path);
		//Assert
		pm.Should().NotBeNull();
	}

	[Fact]
	public void empty_constructor_does_not_throw()
	{
		//Act
		var pm = new SKPathMeasure();
		//Assert
		pm.Should().NotBeNull();
	}
}
