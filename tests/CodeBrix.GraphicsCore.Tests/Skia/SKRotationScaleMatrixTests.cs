using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKRotationScaleMatrixTests : SKTest
{
	[Fact]
	public void translation_to_matrix_is_correct()
	{
		//Arrange
		var m = SKMatrix.CreateTranslation(5, 7);
		//Act
		var rsm = SKRotationScaleMatrix.CreateTranslation(5, 7).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}

	[Fact]
	public void rotation_to_matrix_is_correct()
	{
		//Arrange
		var m = SKMatrix.CreateRotationDegrees(45);
		//Act
		var rsm = SKRotationScaleMatrix.CreateRotationDegrees(45, 0, 0).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}

	[Fact]
	public void scale_to_matrix_is_correct()
	{
		//Arrange
		var m = SKMatrix.CreateScale(3.5f, 3.5f);
		//Act
		var rsm = SKRotationScaleMatrix.CreateScale(3.5f).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}
}
