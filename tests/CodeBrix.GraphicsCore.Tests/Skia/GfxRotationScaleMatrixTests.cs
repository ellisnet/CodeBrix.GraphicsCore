using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxRotationScaleMatrixTests : GfxTest
{
	[Fact]
	public void translation_to_matrix_is_correct()
	{
		//Arrange
		var m = GfxMatrix.CreateTranslation(5, 7);
		//Act
		var rsm = GfxRotationScaleMatrix.CreateTranslation(5, 7).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}

	[Fact]
	public void rotation_to_matrix_is_correct()
	{
		//Arrange
		var m = GfxMatrix.CreateRotationDegrees(45);
		//Act
		var rsm = GfxRotationScaleMatrix.CreateRotationDegrees(45, 0, 0).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}

	[Fact]
	public void scale_to_matrix_is_correct()
	{
		//Arrange
		var m = GfxMatrix.CreateScale(3.5f, 3.5f);
		//Act
		var rsm = GfxRotationScaleMatrix.CreateScale(3.5f).ToMatrix();

		//Assert
		rsm.Values.Should().Equal(m.Values);
	}
}
