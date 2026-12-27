using System;
using System.Numerics;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxMatrix44Tests : GfxTest
{
	[Fact]
	public void matrix44_creates_identity()
	{
		//Arrange
		var matrix = GfxMatrix44.CreateIdentity();

		var expectedRowMajor = new float[] {
			1, 0, 0, 0,
			0, 1, 0, 0,
			0, 0, 1, 0,
			0, 0, 0, 1,
		};
		//Act
		var rowMajor = matrix.ToRowMajor();

		//Assert
		rowMajor.Should().Equal(expectedRowMajor);
	}

	[Fact]
	public void row_major_column_major_transposes()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3, 0,
			0, 1, 4, 0,
			5, 6, 1, 0,
			0, 0, 0, 1,
		};
		var colMajor = new float[] {
			1, 0, 5, 0,
			2, 1, 6, 0,
			3, 4, 1, 0,
			0, 0, 0, 1,
		};

		var rowMajorMatrix = GfxMatrix44.FromRowMajor(rowMajor);
		//Act
		var colMajorMatrix = rowMajorMatrix.ToColumnMajor();

		//Assert
		colMajorMatrix.Should().Equal(colMajor);
	}

	[Fact]
	public void matrix_goes_full_circle()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3, 0,
			0, 1, 4, 0,
			5, 6, 1, 0,
			0, 0, 0, 1,
		};

		var matrix = GfxMatrix44.FromRowMajor(rowMajor);
		//Act
		var result = matrix.ToRowMajor();

		//Assert
		result.Should().Equal(rowMajor);
	}

	[Fact]
	public void translation_fields_are_correct_for_matrix()
	{
		//Arrange
		var skm44 = GfxMatrix44.CreateTranslation(10, 20, 30);

		//Act
		var matrix = skm44.Matrix;

		//Assert
		matrix.TransX.Should().Be(10);
		matrix.TransY.Should().Be(20);
	}

	[Fact]
	public void scale_fields_are_correct_for_matrix()
	{
		//Arrange
		var skm44 = GfxMatrix44.CreateScale(10, 20, 30);

		//Act
		var matrix = skm44.Matrix;

		//Assert
		matrix.ScaleX.Should().Be(10);
		matrix.ScaleY.Should().Be(20);
	}

	[Fact]
	public void translate_converts_to_matrix()
	{
		//Act + Assert
		var matrix44 = GfxMatrix44.CreateTranslation(10, 20, 30);
		var matrix = GfxMatrix.CreateTranslation(10, 20);

		AssertSimilar(matrix.Values, matrix44.Matrix.Values, 6);
	}

	[Fact]
	public void scale_converts_to_matrix()
	{
		//Act + Assert
		var matrix44 = GfxMatrix44.CreateScale(10, 20, 30);
		var matrix = GfxMatrix.CreateScale(10, 20);

		AssertSimilar(matrix.Values, matrix44.Matrix.Values, 6);
	}

	[Fact]
	public void rotation_converts_to_matrix()
	{
		//Act + Assert
		var matrix44 = GfxMatrix44.CreateRotationDegrees(0, 0, 1, 45);
		var matrix = GfxMatrix.CreateRotationDegrees(45);

		AssertSimilar(matrix.Values, matrix44.Matrix.Values, 6);
	}

	[Fact]
	public void implicit_from_matrix()
	{
		//Arrange
		var matrix = GfxMatrix.CreateRotationDegrees(45);
		//Act
		var matrix44 = (GfxMatrix44)matrix;

		//Assert
		matrix44.Matrix.Values.Should().Equal(matrix.Values);
	}

	[Fact]
	public void implicit_from_rotation_scale()
	{
		//Arrange
		var rs = GfxRotationScaleMatrix.CreateRotationDegrees(45, 0, 0);
		var matrix = GfxMatrix.CreateRotationDegrees(45);
		//Act
		var matrix44 = (GfxMatrix44)rs.ToMatrix();

		//Assert
		matrix44.Matrix.Values.Should().Equal(matrix.Values);
	}

	[Fact]
	public void transpose_works()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3, 0,
			0, 1, 4, 0,
			5, 6, 1, 0,
			0, 0, 0, 1,
		};
		var colMajor = new float[] {
			1, 0, 5, 0,
			2, 1, 6, 0,
			3, 4, 1, 0,
			0, 0, 0, 1,
		};

		var rowMajorMatrix = GfxMatrix44.FromRowMajor(rowMajor);
		rowMajorMatrix = rowMajorMatrix.Transpose();
		//Act
		var colMajorMatrix = rowMajorMatrix.ToRowMajor();

		//Assert
		colMajorMatrix.Should().Equal(colMajor);
	}

	[Fact]
	public void column_major_to_row_major_transposes()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3, 0,
			0, 1, 4, 0,
			5, 6, 1, 0,
			0, 0, 0, 1,
		};
		var colMajor = new float[] {
			1, 0, 5, 0,
			2, 1, 6, 0,
			3, 4, 1, 0,
			0, 0, 0, 1,
		};

		var colMajorMatrix = GfxMatrix44.FromColumnMajor(colMajor);
		//Act
		var rowMajorMatrix = colMajorMatrix.ToRowMajor();

		//Assert
		rowMajorMatrix.Should().Equal(rowMajor);
	}

	[Fact]
	public void matrix44_inverts()
	{
		//Arrange
		var rowMajor = new float[] {
			1, 2, 3, 0,
			0, 1, 4, 0,
			5, 6, 1, 0,
			0, 0, 0, 1,
		};
		var expectedRowMajor = new float[] {
			-11.5f, 8, 2.5f, 0,
			10, -7, -2, 0,
			-2.5f, 2, 0.5f, 0,
			0, 0, 0, 1,
		};
		var determinant = 2f;

		//Act
		var matrix = GfxMatrix44.FromRowMajor(rowMajor);

		//Act + Assert
		matrix.ToRowMajor().Should().Equal(rowMajor);
		matrix.Determinant().Should().Be(determinant);

		var inverted = matrix.Invert();

		inverted.Determinant().Should().Be(1f / determinant);

		var actualRowMajor = inverted.ToRowMajor();
		actualRowMajor.Should().Equal(expectedRowMajor);
	}

	[Fact]
	public void indices_are_correct_on_identity_using_fields()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateIdentity();
		var m4x4 = Matrix4x4.Identity;

		AssertEqualFields(skm, m4x4);
	}

	[Fact]
	public void indices_are_correct_on_translate_using_fields()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateTranslation(10, 20, 30);
		var m4x4 = Matrix4x4.CreateTranslation(10, 20, 30);

		AssertEqualFields(skm, m4x4);
	}

	[Fact]
	public void indices_are_correct_on_scale_using_fields()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateScale(10, 20, 30);
		var m4x4 = Matrix4x4.CreateScale(10, 20, 30);

		AssertEqualFields(skm, m4x4);
	}

	[Fact]
	public void translation_maps_scalars()
	{
		//Arrange
		var matrixTranslate = GfxMatrix44.CreateTranslation(10, 20, 0);

		var resultTranslateZero = matrixTranslate.MapScalars(0, 0, 0, 1);
		//Act
		var resultTranslateValue = matrixTranslate.MapScalars(5, 25, 0, 1);

		//Assert
		resultTranslateZero.Should().Equal(new[] { 10f, 20f, 0f, 1f });
		resultTranslateValue.Should().Equal(new[] { 15f, 45f, 0f, 1f });
	}

	[Fact]
	public void rotation_maps_scalars()
	{
		//Arrange
		var matrixRotate = GfxMatrix44.CreateRotationDegrees(0, 1, 0, 90);

		var resultRotateZero = matrixRotate.MapScalars(0, 0, 0, 1);
		//Act
		var resultRotateValue = matrixRotate.MapScalars(5, 25, 0, 1);

		//Act + Assert
		resultRotateZero.Should().Equal(new[] { 0f, 0f, 0f, 1f });
		AssertSimilar(new[] { 0f, 25f, -5f, 1f }, resultRotateValue, PRECISION);
	}

	[Fact]
	public void translation_maps_points()
	{
		//Arrange
		var matrixTranslate = GfxMatrix44.CreateTranslation(10, 20, 0);

		var resultTranslateZero = matrixTranslate.MapPoint(GfxPoint.Empty);
		//Act
		var resultTranslateValue = matrixTranslate.MapPoint(new GfxPoint(5, 25));

		//Assert
		resultTranslateZero.Should().Be(new GfxPoint(10f, 20f));
		resultTranslateValue.Should().Be(new GfxPoint(15f, 45f));
	}

	[Fact]
	public void rotation_maps_points()
	{
		//Arrange
		var matrixRotate = GfxMatrix44.CreateRotationDegrees(0, 1, 0, 90);

		var resultRotateZero = matrixRotate.MapPoint(GfxPoint.Empty);
		//Act
		var resultRotateValue = matrixRotate.MapPoint(new GfxPoint(5, 25));

		//Assert
		resultRotateZero.Should().Be(new GfxPoint(0f, 0f));
		((double)resultRotateValue.X).Should().BeApproximately((double)0, 0.0001);
		((double)resultRotateValue.Y).Should().BeApproximately((double)25, 0.0001);
	}

	[Fact]
	public void identity_is_correct_layout()
	{
		//Act + Assert
		var matrix = GfxMatrix44.Identity;
		var rect = GfxRectI.Create(25, 25, 50, 50);

		using var bmp = DrawMatrixBitmap(rect, matrix);

		AssertMatrixBitmap(bmp, rect);
	}

	[Theory]
	[InlineData(0, 0, 0)]
	[InlineData(10, 0, 0)]
	[InlineData(-10, 0, 0)]
	[InlineData(0, 10, 0)]
	[InlineData(0, -10, 0)]
	[InlineData(0, 0, 10)]
	[InlineData(0, 0, -10)]
	[InlineData(10, 10, 0)]
	[InlineData(-10, -10, 0)]
	public void translation_is_correct_layout(int x, int y, int z)
	{
		//Act + Assert
		var matrix = GfxMatrix44.CreateTranslation(x, y, z);

		using var bmp = DrawMatrixBitmap(GfxRectI.Create(25, 25, 50, 50), matrix);

		AssertMatrixBitmap(bmp, GfxRectI.Create(25 + x, 25 + y, 50, 50));
	}

	[Theory]
	[InlineData(1, 1, 1)]
	[InlineData(2, 1, 1)]
	[InlineData(1, 2, 1)]
	[InlineData(1, 1, 2)]
	[InlineData(2, 2, 1)]
	public void scale_is_correct_layout_with_origin_center(int x, int y, int z)
	{
		//Act + Assert
		var matrix = GfxMatrix44.CreateScale(x, y, z, 50, 50, 50);

		const int s = 30;
		const int o = 35;

		using var bmp = DrawMatrixBitmap(GfxRectI.Create(o, o, s, s), matrix);

		AssertMatrixBitmap(bmp, GfxRectI.Create(o - ((s * x) - s) / 2, o - ((s * y) - s) / 2, s * x, s * y));
	}

	[Theory]
	[InlineData(1, 1, 1)]
	[InlineData(2, 1, 1)]
	[InlineData(1, 2, 1)]
	[InlineData(1, 1, 2)]
	[InlineData(2, 2, 1)]
	public void scale_is_correct_layout_with_origin_top_left(int x, int y, int z)
	{
		//Act + Assert
		var matrix = GfxMatrix44.CreateScale(x, y, z);

		using var bmp = DrawMatrixBitmap(GfxRectI.Create(30, 30, 10, 10), matrix);

		AssertMatrixBitmap(bmp, GfxRectI.Create(30 * x, 30 * y, 10 * x, 10 * y));
	}

	[Theory]
	[InlineData(1, 0, 0, 30)]
	[InlineData(0, 1, 0, 30)]
	[InlineData(0, 0, 1, 30)]
	[InlineData(1, 0, 0, -30)]
	[InlineData(0, 1, 0, -30)]
	[InlineData(0, 0, 1, -30)]
	public void rotation_is_correct_layout_with_origin_top_left(int x, int y, int z, int angle)
	{
		//Act + Assert
		var matrix = GfxMatrix44.CreateRotationDegrees(x, y, z, angle);

		using var bmp = DrawMatrixBitmap(GfxRectI.Create(25, 25, 50, 50), matrix);
	}


	[Fact]
	public void indices_are_correct_on_identity()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateIdentity();
		var m4x4 = Matrix4x4.Identity;

		AssertEqualIndices(skm, m4x4);
	}

	[Fact]
	public void indices_are_correct_on_translate()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateTranslation(10, 20, 30);
		var m4x4 = Matrix4x4.CreateTranslation(10, 20, 30);

		AssertEqualIndices(skm, m4x4);
	}

	[Fact]
	public void indices_are_correct_on_scale()
	{
		//Act + Assert
		var skm = GfxMatrix44.CreateScale(10, 20, 30);
		var m4x4 = Matrix4x4.CreateScale(10, 20, 30);

		AssertEqualIndices(skm, m4x4);
	}

	private static void AssertEqualIndices(GfxMatrix44 skm, Matrix4x4 m4x4)
	{
		for (var row = 0; row < 4; row++)
		{
			for (var col = 0; col < 4; col++)
			{
				var sk = skm[row, col];
				var m = m4x4[row, col];
				sk.Should().Be(m);
			}
		}
	}


	private static void AssertEqualFields(GfxMatrix44 skm, Matrix4x4 m4x4)
	{
		m4x4.M11.Should().Be(skm.M00);
		m4x4.M12.Should().Be(skm.M01);
		m4x4.M13.Should().Be(skm.M02);
		m4x4.M14.Should().Be(skm.M03);

		m4x4.M21.Should().Be(skm.M10);
		m4x4.M22.Should().Be(skm.M11);
		m4x4.M23.Should().Be(skm.M12);
		m4x4.M24.Should().Be(skm.M13);

		m4x4.M31.Should().Be(skm.M20);
		m4x4.M32.Should().Be(skm.M21);
		m4x4.M33.Should().Be(skm.M22);
		m4x4.M34.Should().Be(skm.M23);

		m4x4.M41.Should().Be(skm.M30);
		m4x4.M42.Should().Be(skm.M31);
		m4x4.M43.Should().Be(skm.M32);
		m4x4.M44.Should().Be(skm.M33);
	}

	private static GfxBitmap DrawMatrixBitmap(GfxRect rect, GfxMatrix44 matrix)
	{
		var bmp = new GfxBitmap(100, 100);
		using var canvas = new GfxCanvas(bmp);

		canvas.Clear(GfxColors.Red);
		canvas.SetMatrix(matrix);

		using var paint = new GfxPaint { Color = GfxColors.Green };
		canvas.DrawRect(rect, paint);

		return bmp;
	}

	private static void AssertMatrixBitmap(GfxBitmap bmp, GfxRectI rect)
	{
		// edges
		bmp.GetPixel(0, 0).Should().Be(GfxColors.Red);
		bmp.GetPixel(99, 0).Should().Be(GfxColors.Red);
		bmp.GetPixel(99, 99).Should().Be(GfxColors.Red);
		bmp.GetPixel(99, 0).Should().Be(GfxColors.Red);

		// bounds of rect
		bmp.GetPixel(rect.Left, rect.Top).Should().Be(GfxColors.Green);
		bmp.GetPixel(rect.Right - 1, rect.Top).Should().Be(GfxColors.Green);
		bmp.GetPixel(rect.Right - 1, rect.Bottom - 1).Should().Be(GfxColors.Green);
		bmp.GetPixel(rect.Left, rect.Bottom - 1).Should().Be(GfxColors.Green);
	}
}
