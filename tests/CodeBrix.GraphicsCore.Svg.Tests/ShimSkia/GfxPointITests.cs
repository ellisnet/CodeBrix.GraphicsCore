using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxPointITests
{
    [Fact]
    public void empty_is_empty()
        => GfxPointI.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var p = new GfxPointI(7, 8);
        //Assert
        p.X.Should().Be(7);
        p.Y.Should().Be(8);
        p.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var p = new GfxPointI(1, 2);
        //Assert
        p.ToString().Should().Be("1, 2");
    }
}
