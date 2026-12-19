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
        SKShader shader = new ColorShader(new SKColor(1, 2, 3, 4), SKColorSpace.Srgb);

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ColorShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.Color.Should().Be(new SKColor(1, 2, 3, 4));
        typed.ColorSpace.Should().Be(SKColorSpace.Srgb);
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
        SKShader shader = new PerlinNoiseFractalNoiseShader(1f, 2f, 3, 4f, new SKPointI(5, 6));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PerlinNoiseFractalNoiseShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.BaseFrequencyX.Should().Be(1f);
        typed.BaseFrequencyY.Should().Be(2f);
        typed.NumOctaves.Should().Be(3);
        typed.Seed.Should().Be(4f);
        typed.TileSize.Should().Be(new SKPointI(5, 6));
    }

    [Fact]
    public void sk_shader_deep_clone_clones_perlin_noise_turbulence()
    {
        //Arrange
        SKShader shader = new PerlinNoiseTurbulenceShader(1f, 2f, 3, 4f, new SKPointI(5, 6));

        //Act
        var clone = shader.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PerlinNoiseTurbulenceShader>().Which;

        clone.Should().NotBeSameAs(shader);
        typed.BaseFrequencyX.Should().Be(1f);
        typed.BaseFrequencyY.Should().Be(2f);
        typed.NumOctaves.Should().Be(3);
        typed.Seed.Should().Be(4f);
        typed.TileSize.Should().Be(new SKPointI(5, 6));
    }

    [Fact]
    public void sk_shader_deep_clone_clones_picture_shader()
    {
        //Arrange
        var picture = CloneTestData.CreatePicture();
        var shader = new PictureShader(picture, SKShaderTileMode.Clamp, SKShaderTileMode.Repeat, SKMatrix.CreateTranslation(1, 2), SKRect.Create(0, 0, 10, 10));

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
            new SKPoint(1, 2),
            3f,
            new[] { new SKColorF(1f, 0f, 0f, 1f), new SKColorF(0f, 1f, 0f, 1f) },
            SKColorSpace.Srgb,
            new[] { 0f, 1f },
            SKShaderTileMode.Mirror,
            SKMatrix.CreateScale(2, 3));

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
            new SKPoint(1, 2),
            3f,
            new SKPoint(4, 5),
            6f,
            new[] { new SKColorF(1f, 0f, 0f, 1f), new SKColorF(0f, 1f, 0f, 1f) },
            SKColorSpace.Srgb,
            new[] { 0f, 1f },
            SKShaderTileMode.Repeat,
            SKMatrix.CreateTranslation(2, 3));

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
