using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKPointITests
{
    [Fact]
    public void empty_is_empty()
        => SKPointI.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var p = new SKPointI(7, 8);
        //Assert
        p.X.Should().Be(7);
        p.Y.Should().Be(8);
        p.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var p = new SKPointI(1, 2);
        //Assert
        p.ToString().Should().Be("1, 2");
    }
}
