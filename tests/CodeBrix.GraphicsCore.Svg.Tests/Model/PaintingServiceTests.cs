using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class PaintingServiceTests
{
    [Theory]
    [InlineData(SvgFontWeight.W100, SvgFontWeight.Bolder, SvgFontWeight.Normal)]
    [InlineData(SvgFontWeight.W500, SvgFontWeight.Bolder, SvgFontWeight.Bold)]
    [InlineData(SvgFontWeight.W800, SvgFontWeight.Bolder, SvgFontWeight.W900)]
    [InlineData(SvgFontWeight.W900, SvgFontWeight.Bolder, SvgFontWeight.W900)]
    [InlineData(SvgFontWeight.W100, SvgFontWeight.Lighter, SvgFontWeight.W100)]
    [InlineData(SvgFontWeight.W300, SvgFontWeight.Lighter, SvgFontWeight.W100)]
    [InlineData(SvgFontWeight.W400, SvgFontWeight.Lighter, SvgFontWeight.W100)]
    [InlineData(SvgFontWeight.W600, SvgFontWeight.Lighter, SvgFontWeight.Normal)]
    [InlineData(SvgFontWeight.W800, SvgFontWeight.Lighter, SvgFontWeight.Bold)]
    [InlineData(SvgFontWeight.W900, SvgFontWeight.Lighter, SvgFontWeight.Bold)]
    public void resolve_font_weight_uses_browser_relative_weight_table(
        SvgFontWeight parentWeight,
        SvgFontWeight requestedWeight,
        SvgFontWeight expectedWeight)
    {
        //Act
        var document = SvgDocument.FromSvg<SvgDocument>($$"""
            <svg xmlns="http://www.w3.org/2000/svg">
              <text id="parent" font-weight="{{parentWeight}}">
                <tspan id="child" font-weight="{{requestedWeight}}">Text</tspan>
              </text>
            </svg>
            """);

        //Assert
        var child = document.GetElementById("child").Should().BeOfType<SvgTextSpan>().Which;

        PaintingService.ResolveFontWeight(child, child.FontWeight).Should().Be(expectedWeight);
    }

    [Fact]
    public void resolve_font_weight_inherit_uses_computed_parent_weight()
    {
        //Arrange
        var parent = new SvgTextSpan
        {
            FontWeight = SvgFontWeight.Bold
        };
        var child = new SvgTextSpan
        {
            FontWeight = SvgFontWeight.Inherit
        };

        //Act
        parent.Children.Add(child);

        //Assert
        PaintingService.ResolveFontWeight(child, SvgFontWeight.Inherit).Should().Be(SvgFontWeight.W700);
    }
}
