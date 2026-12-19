using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class PointerEventsTests
{
    [Fact]
    public void from_svg_parses_and_inherits_pointer_events()
    {
        //Act
        var document = SvgService.FromSvg(
            """
            <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
              <g id="group" pointer-events="visibleStroke">
                <rect id="child" x="10" y="10" width="50" height="50" />
              </g>
            </svg>
            """);

        //Assert
        var group = document!.GetElementById("group").Should().BeOfType<SvgGroup>().Which;
        var child = document.GetElementById("child").Should().BeOfType<SvgRectangle>().Which;

        group.PointerEvents.Should().Be(SvgPointerEvents.VisibleStroke);
        child.PointerEvents.Should().Be(SvgPointerEvents.VisibleStroke);
    }
}
