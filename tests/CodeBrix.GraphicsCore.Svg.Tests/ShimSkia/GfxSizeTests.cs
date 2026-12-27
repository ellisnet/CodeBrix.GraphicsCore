using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxSizeTests
{
    [Fact]
    public void empty_is_empty()
        => GfxSize.Empty.IsEmpty.Should().BeTrue();

    [Fact]
    public void constructor_sets_properties()
    {
        //Act
        var s = new GfxSize(5.5f, 6.5f);
        //Assert
        s.Width.Should().Be(5.5f);
        s.Height.Should().Be(6.5f);
        s.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void to_string_returns_values()
    {
        //Act
        var s = new GfxSize(2f, 3f);
        //Assert
        s.ToString().Should().Be("2, 3");
    }
}
