using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class SvgPatternPaintStateResolverTests
{
    [Fact]
    public void try_create_resolves_inherited_pattern_geometry_and_view_box()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="100" height="80">
              <defs>
                <pattern id="base" width="10" height="20" patternUnits="userSpaceOnUse" viewBox="0 0 5 10">
                  <rect id="pattern-rect" x="0" y="0" width="5" height="10" fill="red" />
                </pattern>
                <pattern id="derived" x="3" y="4" href="#base" />
              </defs>
              <rect id="target" x="0" y="0" width="50" height="40" fill="url(#derived)" />
            </svg>
            """;

        //Act + Assert
        var document = SvgService.FromSvg(svg);
        document.Should().NotBeNull();

        var target = document!.GetElementById("target").Should().BeOfType<SvgRectangle>().Which;
        var derived = document.GetElementById("derived").Should().BeOfType<SvgPatternServer>().Which;

        var resolved = SvgPatternPaintStateResolver.TryCreate(
            derived,
            target,
            GfxRect.Create(0f, 0f, 50f, 40f),
            out var state);

        resolved.Should().BeTrue();
        state.Should().NotBeNull();
        state!.ContentSource.ID.Should().Be("base");
        state.Children.Should().ContainSingle();
        state.Children[0].ID.Should().Be("pattern-rect");

        state.PatternRect.Left.Should().Be(3f);
        state.PatternRect.Top.Should().Be(4f);
        state.PatternRect.Width.Should().Be(10f);
        state.PatternRect.Height.Should().Be(20f);

        state.PictureViewport.Width.Should().Be(10f);
        state.PictureViewport.Height.Should().Be(20f);
        state.ShaderMatrix.TransX.Should().Be(3f);
        state.ShaderMatrix.TransY.Should().Be(4f);
        state.PictureTransform.ScaleX.Should().Be(2f);
        state.PictureTransform.ScaleY.Should().Be(2f);
    }
}
