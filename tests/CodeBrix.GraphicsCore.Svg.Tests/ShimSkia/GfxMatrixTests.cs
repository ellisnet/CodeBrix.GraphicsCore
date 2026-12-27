using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxMatrixTests
{
    [Fact]
    public void identity_is_identity()
    {
        //Act
        var m = GfxMatrix.Identity;
        //Assert
        m.IsIdentity.Should().BeTrue();
    }

    [Fact]
    public void create_translation_works()
    {
        //Act
        var m = GfxMatrix.CreateTranslation(5, 7);
        //Assert
        m.TransX.Should().Be(5);
        m.TransY.Should().Be(7);
        m.ScaleX.Should().Be(1);
        m.ScaleY.Should().Be(1);
    }

    [Fact]
    public void create_scale_with_pivot_works()
    {
        //Act
        var m = GfxMatrix.CreateScale(2, 3, 10, 20);
        //Assert
        m.ScaleX.Should().Be(2);
        m.ScaleY.Should().Be(3);
        m.TransX.Should().Be(10 - 2 * 10);
        m.TransY.Should().Be(20 - 3 * 20);
    }

    [Fact]
    public void create_rotation_degrees_works()
    {
        //Act
        var m = GfxMatrix.CreateRotationDegrees(90);
        //Assert
        // sin=1 cos=0
        m.ScaleX.Should().BeApproximately(0, 0.000001f);
        m.SkewX.Should().BeApproximately(-1, 0.000001f);
        m.SkewY.Should().BeApproximately(1, 0.000001f);
        m.ScaleY.Should().BeApproximately(0, 0.000001f);
    }

    [Fact]
    public void multiply_matrices_works()
    {
        //Arrange
        var scale = GfxMatrix.CreateScale(2, 2);
        var trans = GfxMatrix.CreateTranslation(5, 5);
        //Act
        var result = scale * trans;
        //Assert
        // order: scale then translate
        result.ScaleX.Should().Be(2);
        result.ScaleY.Should().Be(2);
        result.TransX.Should().Be(10); // scaleX*trans.TransX + SkewX*trans.TransY = 2*5 + 0*5 =10
        result.TransY.Should().Be(10); // SkewY*trans.TransX + ScaleY*trans.TransY = 0*5 + 2*5 = 10
    }

    [Fact]
    public void try_invert_inverts_matrix()
    {
        //Act + Assert
        var m = GfxMatrix.CreateScale(2, 3) * GfxMatrix.CreateTranslation(5, 7);
        m.TryInvert(out var inv).Should().BeTrue();
        var identity = m * inv;
        identity.IsIdentity.Should().BeTrue();
    }
}
