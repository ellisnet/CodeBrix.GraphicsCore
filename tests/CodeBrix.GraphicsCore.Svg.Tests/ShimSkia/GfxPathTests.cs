using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxPathTests
{
    [Fact]
    public void new_path_is_empty()
    {
        //Act
        var path = new GfxPath();
        //Assert
        path.IsEmpty.Should().BeTrue();
        path.Commands.Should().BeEmpty();
        path.Bounds.Should().Be(GfxRect.Empty);
    }

    [Fact]
    public void add_rect_adds_command_and_updates_bounds()
    {
        //Arrange
        var rect = GfxRect.Create(0, 0, 10, 20);
        var path = new GfxPath();
        //Act
        path.AddRect(rect);
        //Assert
        path.IsEmpty.Should().BeFalse();
        path.Commands.Should().ContainSingle();
        var cmd = path.Commands.First().Should().BeOfType<AddRectPathCommand>().Which;
        cmd.Rect.Should().Be(rect);
        path.Bounds.Should().Be(rect);
    }

    [Fact]
    public void move_to_line_to_updates_bounds()
    {
        //Arrange
        var path = new GfxPath();
        path.MoveTo(1, 2);
        //Act
        path.LineTo(3, 4);
        //Assert
        path.Bounds.Should().Be(new GfxRect(1, 2, 3, 4));
    }

    [Fact]
    public void quad_to_updates_bounds_precisely()
    {
        //Arrange
        var path = new GfxPath();
        path.MoveTo(0, 0);
        path.QuadTo(0.5f, 1f, 1f, 0f);
        //Act
        var expected = new GfxRect(0f, 0f, 1f, 0.5f);
        //Assert
        path.Bounds.Left.Should().BeApproximately(expected.Left, 0.001f);
        path.Bounds.Top.Should().BeApproximately(expected.Top, 0.001f);
        path.Bounds.Right.Should().BeApproximately(expected.Right, 0.001f);
        path.Bounds.Bottom.Should().BeApproximately(expected.Bottom, 0.001f);
    }
}
