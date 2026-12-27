using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxPoint3Tests
{
    [Fact]
    public void empty_is_empty()
        => GfxPoint3.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var p = new GfxPoint3(1f, 2f, 3f);
        //Assert
        p.X.Should().Be(1f);
        p.Y.Should().Be(2f);
        p.Z.Should().Be(3f);
        p.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var p = new GfxPoint3(4f, 5f, 6f);
        //Assert
        p.ToString().Should().Be("4, 5, 6");
    }
}
