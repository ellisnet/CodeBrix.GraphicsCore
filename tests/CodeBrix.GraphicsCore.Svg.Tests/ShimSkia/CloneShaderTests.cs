using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneShaderTests
{
    [Fact]
    public void sk_shader_deep_clone_clones_color_shader()
    {
        //Arrange
        GfxShader shader = new ColorShader(new GfxColor(1, 2, 3, 4), GfxColorSpace.Srgb);

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ColorShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Color.Should().Be(new GfxColor(1, 2, 3, 4));
        typed.ColorSpace.Should().Be(GfxColorSpace.Srgb);
    }

    [Fact]
    public void sk_shader_deep_clone_clones_linear_gradient_shader()
    {
        //Arrange
        var shader = CloneTestData.CreateLinearGradientShader();

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<LinearGradientShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Colors.Should().NotBeSameAs(shader.Colors);
        typed.ColorPos.Should().NotBeSameAs(shader.ColorPos);
        typed.Colors.Should().Equal(shader.Colors);
        typed.ColorPos.Should().Equal(shader.ColorPos);
        typed.Start.Should().Be(shader.Start);
        typed.End.Should().Be(shader.End);
        typed.ColorSpace.Should().Be(shader.ColorSpace);
        typed.Mode.Should().Be(shader.Mode);
        typed.LocalMatrix.Should().Be(shader.LocalMatrix);
    }

    [Fact]
    public void sk_shader_deep_clone_clones_perlin_noise_fractal()
    {
        //Arrange
        GfxShader shader = new PerlinNoiseFractalNoiseShader(1f, 2f, 3, 4f, new GfxPointI(5, 6));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PerlinNoiseFractalNoiseShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.BaseFrequencyX.Should().Be(1f);
        typed.BaseFrequencyY.Should().Be(2f);
        typed.NumOctaves.Should().Be(3);
        typed.Seed.Should().Be(4f);
        typed.TileSize.Should().Be(new GfxPointI(5, 6));
    }

    [Fact]
    public void sk_shader_deep_clone_clones_perlin_noise_turbulence()
    {
        //Arrange
        GfxShader shader = new PerlinNoiseTurbulenceShader(1f, 2f, 3, 4f, new GfxPointI(5, 6));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PerlinNoiseTurbulenceShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.BaseFrequencyX.Should().Be(1f);
        typed.BaseFrequencyY.Should().Be(2f);
        typed.NumOctaves.Should().Be(3);
        typed.Seed.Should().Be(4f);
        typed.TileSize.Should().Be(new GfxPointI(5, 6));
    }

    [Fact]
    public void sk_shader_deep_clone_clones_picture_shader()
    {
        //Arrange
        var picture = CloneTestData.CreatePicture();
        var shader = new PictureShader(picture, GfxShaderTileMode.Clamp, GfxShaderTileMode.Repeat, GfxMatrix.CreateTranslation(1, 2), GfxRect.Create(0, 0, 10, 10));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PictureShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Src.Should().NotBeSameAs(picture);
        typed.Src!.Commands.Should().NotBeSameAs(picture.Commands);
        typed.Src.CullRect.Should().Be(picture.CullRect);
        typed.TmX.Should().Be(shader.TmX);
        typed.TmY.Should().Be(shader.TmY);
        typed.Tile.Should().Be(shader.Tile);
        typed.LocalMatrix.Should().Be(shader.LocalMatrix);
    }

    [Fact]
    public void sk_shader_deep_clone_clones_radial_gradient_shader()
    {
        //Arrange
        var shader = new RadialGradientShader(
            new GfxPoint(1, 2),
            3f,
            new[] { new GfxColorF(1f, 0f, 0f, 1f), new GfxColorF(0f, 1f, 0f, 1f) },
            GfxColorSpace.Srgb,
            new[] { 0f, 1f },
            GfxShaderTileMode.Mirror,
            GfxMatrix.CreateScale(2, 3));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<RadialGradientShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Colors.Should().NotBeSameAs(shader.Colors);
        typed.ColorPos.Should().NotBeSameAs(shader.ColorPos);
        typed.Colors.Should().Equal(shader.Colors);
        typed.ColorPos.Should().Equal(shader.ColorPos);
        typed.Center.Should().Be(shader.Center);
        typed.Radius.Should().Be(shader.Radius);
        typed.ColorSpace.Should().Be(shader.ColorSpace);
        typed.Mode.Should().Be(shader.Mode);
        typed.LocalMatrix.Should().Be(shader.LocalMatrix);
    }

    [Fact]
    public void sk_shader_deep_clone_clones_two_point_conical_gradient_shader()
    {
        //Arrange
        var shader = new TwoPointConicalGradientShader(
            new GfxPoint(1, 2),
            3f,
            new GfxPoint(4, 5),
            6f,
            new[] { new GfxColorF(1f, 0f, 0f, 1f), new GfxColorF(0f, 1f, 0f, 1f) },
            GfxColorSpace.Srgb,
            new[] { 0f, 1f },
            GfxShaderTileMode.Repeat,
            GfxMatrix.CreateTranslation(2, 3));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<TwoPointConicalGradientShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Colors.Should().NotBeSameAs(shader.Colors);
        typed.ColorPos.Should().NotBeSameAs(shader.ColorPos);
        typed.Colors.Should().Equal(shader.Colors);
        typed.ColorPos.Should().Equal(shader.ColorPos);
        typed.Start.Should().Be(shader.Start);
        typed.StartRadius.Should().Be(shader.StartRadius);
        typed.End.Should().Be(shader.End);
        typed.EndRadius.Should().Be(shader.EndRadius);
        typed.ColorSpace.Should().Be(shader.ColorSpace);
        typed.Mode.Should().Be(shader.Mode);
        typed.LocalMatrix.Should().Be(shader.LocalMatrix);
    }
}
