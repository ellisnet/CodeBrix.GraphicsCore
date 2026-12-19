using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKSizeITests
{
    [Fact]
    public void empty_is_empty()
        => SKSizeI.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var s = new SKSizeI(9, 10);
        //Assert
        s.Width.Should().Be(9);
        s.Height.Should().Be(10);
        s.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var s = new SKSizeI(3, 4);
        //Assert
        s.ToString().Should().Be("3, 4");
    }
}
