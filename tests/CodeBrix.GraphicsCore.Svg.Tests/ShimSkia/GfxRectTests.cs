using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxRectTests
{
    [Fact]
    public void create_works()
    {
        //Act
        var rect = GfxRect.Create(5, 7, 10, 20);
        //Assert
        rect.Left.Should().Be(5);
        rect.Top.Should().Be(7);
        rect.Right.Should().Be(15);
        rect.Bottom.Should().Be(27);
        rect.Width.Should().Be(10);
        rect.Height.Should().Be(20);
    }

    [Fact]
    public void contains_point_works()
    {
        //Act
        var rect = GfxRect.Create(0, 0, 10, 10);
        //Assert
        rect.Contains(new GfxPoint(5, 5)).Should().BeTrue();
        rect.Contains(new GfxPoint(20, 20)).Should().BeFalse();
    }

    [Fact]
    public void contains_rect_works()
    {
        //Arrange
        var outer = GfxRect.Create(0, 0, 10, 10);
        //Act
        var inner = GfxRect.Create(2, 2, 5, 5);
        //Assert
        outer.Contains(inner).Should().BeTrue();
        inner.Contains(outer).Should().BeFalse();
    }

    [Fact]
    public void union_works()
    {
        //Arrange
        var a = GfxRect.Create(0, 0, 10, 10);
        var b = GfxRect.Create(5, 5, 10, 10);
        //Act
        var u = GfxRect.Union(a, b);
        //Assert
        u.Left.Should().Be(0);
        u.Top.Should().Be(0);
        u.Right.Should().Be(15);
        u.Bottom.Should().Be(15);
    }

    [Fact]
    public void to_string_returns_expected()
    {
        //Act
        var rect = GfxRect.Create(1, 2, 5, 5);
        //Assert
        rect.ToString().Should().Be("1, 2, 5, 5");
    }
}
