using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxColorSpaceStructsTests : GfxTest
{
	// GfxColorSpacePrimaries

	[Fact]
	public void primaries_go_full_circle()
	{
		//Arrange
		var primaries = new float[] { 1, 2, 3, 4, 5, 6, 7, 8 };

		//Act
		var csp = new GfxColorSpacePrimaries(primaries);

		//Assert
		csp.Values.Should().Equal(primaries);
	}

	[Fact]
	public void primaries_to_xyz()
	{
		//Act + Assert
		var primaries = new float[] {
			0.64f, 0.33f,
			0.30f, 0.60f,
			0.15f, 0.06f,
			0.3127f, 0.3290f
		};
		var csp = new GfxColorSpacePrimaries(primaries);

		var xyz = csp.ToColorSpaceXyz();

		AssertSimilar(GfxColorSpaceXyz.Srgb.Values, xyz.Values, 3);
	}

	// GfxColorSpaceTransferFn

	[Fact]
	public void transfer_fn_is_full_circle()
	{
		//Arrange
		var values = new float[7] { 1, 2, 3, 4, 5, 6, 7 };

		var tf = new GfxColorSpaceTransferFn(values);
		//Act
		var tfValues = tf.Values;

		//Assert
		tfValues.Should().Equal(values);
	}

	// GfxColorSpaceXyz

	[Fact]
	public void xyz_indexer_works()
	{
		//Arrange
		var values = new float[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
		var csxyz = new GfxColorSpaceXyz(values);

		//Act
		var counter = 0f;
		//Assert
		for (var y = 0; y < 3; y++)
		{
			for (var x = 0; x < 3; x++)
			{
				csxyz[x, y].Should().Be(++counter);
			}
		}
	}

	[Fact]
	public void xyz_can_invert()
	{
		//Arrange
		var values = new float[] {
			1, 2, 3,
			0, 1, 4,
			5, 6, 1,
		};
		var invertedValues = new float[] {
			-11.5f, 8, 2.5f,
			10, -7, -2,
			-2.5f, 2, 0.5f,
		};

		var csxyz = new GfxColorSpaceXyz(values);
		//Act
		var inverted = csxyz.Invert();

		//Assert
		inverted.Values.Should().Equal(invertedValues);
	}

	[Fact]
	public void xyz_can_inverts()
	{
		//Act + Assert
		var values = new[]
		{
			0.60974f, 0.20528f, 0.14919f,
			0.31111f, 0.62567f, 0.06322f,
			0.01947f, 0.06087f, 0.74457f,
		};
		var invertedValues = new[]
		{
			1.96253f, -0.61068f, -0.34137f,
			-0.97876f, 1.91615f, 0.03342f,
			0.02869f, -0.14067f, 1.34926f,
		};

		var csxyz = new GfxColorSpaceXyz(values);
		var inverted = csxyz.Invert();

		// Use precision 3 to account for floating-point differences across .NET versions
		AssertSimilar(invertedValues, inverted.Values, 3);
	}

	[Fact]
	public void xyz_can_concat()
	{
		//Arrange
		var expected = new GfxColorSpaceXyz(new float[] {
			1, 16, 0,
			0, 18, 0,
			0, 0, 1
		});

		var a = new GfxColorSpaceXyz(new float[] {
			1, 2, 0,
			0, 3, 0,
			0, 0, 1
		});
		var b = new GfxColorSpaceXyz(new float[] {
			1, 4, 0,
			0, 6, 0,
			0, 0, 1
		});

		//Act
		var concat = GfxColorSpaceXyz.Concat(a, b);

		//Assert
		concat.Should().Be(expected);
	}

	[Fact]
	public void named_gamut_is_correct()
	{
		//Arrange
		var csxyz = GfxColorSpaceXyz.DisplayP3;

		//Act
		var values = new float[] {
			0.515102f, 0.291965f, 0.157153f,
			0.241182f, 0.692236f, 0.0665819f,
			-0.00104941f, 0.0418818f, 0.784378f
		};

		//Assert
		csxyz.Values.Should().Equal(values);
	}

	[Fact]
	public void icc_is_null_with_invalid_data()
	{
		//Arrange
		var data = CreateTestData();

		//Act
		using var icc = GfxColorSpaceIccProfile.Create(data);

		//Assert
		icc.Should().BeNull();
	}
}
