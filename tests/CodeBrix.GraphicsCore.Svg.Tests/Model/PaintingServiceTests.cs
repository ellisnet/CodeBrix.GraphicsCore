using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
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

    [Theory]
    [InlineData(SvgFontWeight.Bolder, SvgFontWeight.Bold)]
    [InlineData(SvgFontWeight.Lighter, SvgFontWeight.W100)]
    public void resolve_font_weight_of_an_inherited_relative_weight_is_the_one_of_the_parent(SvgFontWeight weight, SvgFontWeight expected)
    {
        //Arrange
        var document = SvgDocument.FromSvg<SvgDocument>($$"""
            <svg xmlns="http://www.w3.org/2000/svg">
              <text font-weight="{{weight}}">
                <tspan><tspan id="child">Text</tspan></tspan>
              </text>
            </svg>
            """);
        var child = (SvgTextSpan)document.GetElementById("child");

        //Act and assert
        PaintingService.ResolveFontWeight(child, child.FontWeight).Should().Be(expected);
    }

    [Theory]
    [InlineData("normal", "wider", SvgFontStretch.SemiExpanded)]
    [InlineData("normal", "narrower", SvgFontStretch.SemiCondensed)]
    [InlineData("expanded", "wider", SvgFontStretch.ExtraExpanded)]
    [InlineData("ultra-expanded", "wider", SvgFontStretch.UltraExpanded)]
    [InlineData("semi-condensed", "wider", SvgFontStretch.Normal)]
    [InlineData("semi-expanded", "narrower", SvgFontStretch.Normal)]
    [InlineData("ultra-condensed", "narrower", SvgFontStretch.UltraCondensed)]
    [InlineData("condensed", "inherit", SvgFontStretch.Condensed)]
    [InlineData("condensed", "expanded", SvgFontStretch.Expanded)]
    public void resolve_font_stretch_takes_one_step_from_the_parent(string parentStretch, string requestedStretch, SvgFontStretch expected)
    {
        //Arrange
        var document = SvgDocument.FromSvg<SvgDocument>($$"""
            <svg xmlns="http://www.w3.org/2000/svg">
              <g font-stretch="{{parentStretch}}">
                <text id="child" font-stretch="{{requestedStretch}}">Text<tspan id="grandchild">Text</tspan></text>
              </g>
            </svg>
            """);
        var child = (SvgText)document.GetElementById("child");
        var grandchild = (SvgTextSpan)document.GetElementById("grandchild");

        //Act and assert
        PaintingService.ResolveFontStretch(child, child.FontStretch).Should().Be(expected);
        PaintingService.ResolveFontStretch(grandchild, grandchild.FontStretch).Should().Be(expected);
    }

    [Fact]
    public void font_stretch_wider_reaches_the_typeface_of_the_text()
    {
        //Arrange
        var document = SvgDocument.FromSvg<SvgDocument>("""
            <svg xmlns="http://www.w3.org/2000/svg"><g font-stretch="condensed"><text id="child" font-stretch="narrower">Text</text></g></svg>
            """);
        var paint = new GfxPaint();

        //Act
        PaintingService.SetPaintText((SvgText)document.GetElementById("child"), GfxRect.Empty, paint);

        //Assert
        paint.Typeface.FontWidth.Should().Be(GfxFontStyleWidth.ExtraCondensed);
    }
}
