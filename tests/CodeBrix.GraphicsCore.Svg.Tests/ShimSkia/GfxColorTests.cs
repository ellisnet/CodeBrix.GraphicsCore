using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxColorTests
{
    [Fact]
    public void implicit_to_sk_color_f_works()
    {
        //Arrange
        var color = new GfxColor(255, 128, 64, 32);
        //Act
        GfxColorF colorF = color;
        //Assert
        colorF.Red.Should().BeApproximately(1f, 0.000001f);
        colorF.Green.Should().BeApproximately(128f / 255f, 0.000001f);
        colorF.Blue.Should().BeApproximately(64f / 255f, 0.000001f);
        colorF.Alpha.Should().BeApproximately(32f / 255f, 0.000001f);
    }

    [Fact]
    public void to_string_returns_comma_separated_values()
    {
        //Act
        var color = new GfxColor(1, 2, 3, 4);
        //Assert
        color.ToString().Should().Be("1, 2, 3, 4");
    }
}
