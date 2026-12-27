using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxColorFTests
{
    [Fact]
    public void implicit_to_sk_color_works()
    {
        //Arrange
        var colorF = new GfxColorF(0.5f, 0.25f, 0.75f, 0.4f);
        //Act
        GfxColor color = colorF;
        //Assert
        color.Red.Should().Be((byte)(0.5f * 255f));
        color.Green.Should().Be((byte)(0.25f * 255f));
        color.Blue.Should().Be((byte)(0.75f * 255f));
        color.Alpha.Should().Be((byte)(0.4f * 255f));
    }

    [Fact]
    public void to_string_returns_comma_separated_values()
    {
        //Act
        var colorF = new GfxColorF(1f, 0.5f, 0.25f, 0f);
        //Assert
        colorF.ToString().Should().Be("1, 0.5, 0.25, 0");
    }
}
