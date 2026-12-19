using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKPointTests
{
    [Fact]
    public void empty_is_empty()
        => SKPoint.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var p = new SKPoint(3.5f, 4.5f);
        //Assert
        p.X.Should().Be(3.5f);
        p.Y.Should().Be(4.5f);
        p.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var p = new SKPoint(1f, 2f);
        //Assert
        p.ToString().Should().Be("1, 2");
    }
}
