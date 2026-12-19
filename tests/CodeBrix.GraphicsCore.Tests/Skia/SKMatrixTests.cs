using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKMatrixTests : SKTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void matrix_can_invert()
	{
		//Act
		var m = SKMatrix.CreateTranslation(10, 20);
		//Assert
		m.TryInvert(out var inverse).Should().BeTrue();
		inverse.Values.Should().Equal(SKMatrix.CreateTranslation(-10, -20).Values);
	}

	[Fact]
	public void matrix_can_concat()
	{
		//Arrange
		var a = SKMatrix.CreateTranslation(10, 20);
		var b = SKMatrix.CreateTranslation(5, 7);

		//Act
		var c = SKMatrix.Concat(a, b);
		
		//Assert
		c.Values.Should().Equal(SKMatrix.CreateTranslation(15, 27).Values);
	}

	[Fact]
	public void matrix_can_pre_concat()
	{
		//Arrange
		var a = SKMatrix.CreateTranslation(10, 20);
		var b = SKMatrix.CreateTranslation(5, 7);

		//Act
		var c = a.PreConcat(b);
		
		//Assert
		c.Values.Should().Equal(SKMatrix.CreateTranslation(15, 27).Values);
	}

	[Fact]
	public void matrix_can_post_concat()
	{
		//Arrange
		var a = SKMatrix.CreateTranslation(10, 20);
		var b = SKMatrix.CreateTranslation(5, 7);

		//Act
		var c = a.PostConcat(b);
		
		//Assert
		c.Values.Should().Equal(SKMatrix.CreateTranslation(15, 27).Values);
	}

	[Fact]
	public void matrix_maps_points()
	{
		//Arrange
		var source = new[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		var expectedResult = new[] {
			new SKPoint(10, 10),
			new SKPoint(0, 0),
			new SKPoint(0, 20),
			new SKPoint(20, 0),
			new SKPoint(20, 20),
			new SKPoint(5, 5),
			new SKPoint(5, 15),
			new SKPoint(15, 5),
			new SKPoint(15, 15),
		};

		var matrix = SKMatrix.CreateTranslation(10, 10);
		//Act
		matrix.MapPoints(source, source);

		//Assert
		source.Should().Equal(expectedResult);
	}

	[Fact]
	public void matrix_maps_span_points()
	{
		//Arrange
		Span<SKPoint> source = stackalloc[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		Span<SKPoint> expectedResult = stackalloc[] {
			new SKPoint(10, 10),
			new SKPoint(0, 0),
			new SKPoint(0, 20),
			new SKPoint(20, 0),
			new SKPoint(20, 20),
			new SKPoint(5, 5),
			new SKPoint(5, 15),
			new SKPoint(15, 5),
			new SKPoint(15, 15),
		};

		var matrix = SKMatrix.CreateTranslation(10, 10);
		//Act
		matrix.MapPoints(source, source);

		//Assert
		expectedResult.SequenceEqual(source).Should().BeTrue();
	}

	[Fact]
	public void map_rect_creates_modified_rect()
	{
		//Arrange
		var rect = SKRect.Create(2, 4, 6, 8);

		var matrix = SKMatrix.CreateTranslation(10, 12);
		//Act
		var mapped = matrix.MapRect(rect);

		//Assert
		mapped.Should().Be(SKRect.Create(12, 16, 6, 8));
	}

	[Fact]
	public void matrix_maps_point()
	{
		//Arrange
		var matrix = SKMatrix.CreateTranslation(2, 4);
		//Act
		var expectedResult = matrix.MapPoint(3, 6);

		//Assert
		expectedResult.Should().Be(new SKPoint(5, 10));
	}

	[Fact]
	public void matrix_maps_vectors()
	{
		//Arrange
		var source = new[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		var expectedResult = new[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		var matrix = SKMatrix.CreateTranslation(10, 10);
		//Act
		matrix.MapVectors(source, source);

		//Assert
		source.Should().Equal(expectedResult);
	}

	[Fact]
	public void matrix_maps_span_vectors()
	{
		//Arrange
		Span<SKPoint> source = stackalloc[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		Span<SKPoint> expectedResult = stackalloc[] {
			new SKPoint(0, 0),
			new SKPoint(-10, -10),
			new SKPoint(-10, 10),
			new SKPoint(10, -10),
			new SKPoint(10, 10),
			new SKPoint(-5, -5),
			new SKPoint(-5, 5),
			new SKPoint(5, -5),
			new SKPoint(5, 5),
		};

		var matrix = SKMatrix.CreateTranslation(10, 10);
		//Act
		matrix.MapVectors(source, source);

		//Assert
		expectedResult.SequenceEqual(source).Should().BeTrue();
	}

	[Fact]
	public void matrix_maps_vector()
	{
		//Arrange
		var matrix = SKMatrix.CreateTranslation(2, 4);
		//Act
		var expectedResult = matrix.MapVector(3, 6);

		//Assert
		expectedResult.Should().Be(new SKPoint(3, 6));
	}

	[Fact]
	public void array_constructor_sets_all_values()
	{
		//Arrange
		var values = new float[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
		//Act
		var matrix = new SKMatrix(values);

		//Assert
		matrix.Values.Should().Equal(values);
	}

	[Fact]
	public void array_constructor_throws_on_invalid_length()
		=> FluentActions.Invoking(() => new SKMatrix(new float[] { 1f, 2f, 3f })).Should().ThrowExactly<ArgumentException>();

	[Fact]
	public void values_property_sets_all_values()
	{
		//Arrange
		var matrix = SKMatrix.Identity;

		var values = new float[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
		//Act
		matrix.Values = values;

		//Assert
		matrix.Values.Should().Equal(values);
	}

	[Fact]
	public void values_property_throws_on_invalid_length()
	{
		//Act
		var matrix = SKMatrix.Identity;

		//Assert
		FluentActions.Invoking(() => matrix.Values = new float[] { 1f, 2f, 3f }).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void is_invertible_is_false_for_non_invertable_matrix()
	{
		//Act
		var matrix = new SKMatrix(
			0.0f, 1.0f, 2.0f,
			0.0f, 1.0f, -3.40277175e+38f,
			1.00003040f, 1.0f, 0.0f);

		//Assert
		matrix.IsInvertible.Should().BeFalse();
	}

	[Fact]
	public void is_invertible_is_true_for_invertable_matrix()
	{
		//Act
		var matrix = new SKMatrix(
			1, 2, 3,
			0, 1, 4,
			5, 6, 1);

		//Assert
		matrix.IsInvertible.Should().BeTrue();
	}

	[Fact]
	public void inverse_of_matrix_is_correct()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3,
			0, 1, 4,
			5, 6, 1,
		};
		var expectedRowMajor = new float[] {
			-11.5f, 8, 2.5f,
			10, -7, -2,
			-2.5f, 2, 0.5f,
		};

		var matrix = new SKMatrix(rowMajor);
		//Act
		var inverse = matrix.Invert();

		//Assert
		inverse.Values.Should().Equal(expectedRowMajor);
	}

	[Fact]
	public void empty_matrix_for_non_invertable_matrix()
	{
		//Act
		var matrix = SKMatrix.CreateScale(0, 1);

		//Assert
		matrix.Invert().Should().Be(SKMatrix.Empty);
	}

	[Fact]
	public void can_rotate_points()
	{
		//Arrange
		var point = new SKPoint(40, -10);

		var matrix = SKMatrix.CreateRotationDegrees(90);
		//Act
		var newPoint = matrix.MapPoint(point);

		//Assert
		((double)newPoint.X).Should().BeApproximately((double)10, 0.0001);
		((double)newPoint.Y).Should().BeApproximately((double)40, 0.0001);
	}
}
