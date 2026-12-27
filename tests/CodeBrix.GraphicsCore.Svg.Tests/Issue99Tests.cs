using System.Linq;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class Issue99Tests
{
    [Fact]
    public void nested_svg_percentage_size_resolves_against_viewport()
    {
        //Arrange
        const string SvgMarkup = """
<?xml version="1.0" encoding="utf-8"?>
<svg version="1.1" xmlns="http://www.w3.org/2000/svg" width="100" height="100">
  <circle cx="100" cy="100" r="100" fill="gray" />
  <svg width="50%" height="50%">
    <circle cx="100" cy="100" r="100" fill="gold" />
  </svg>
</svg>
""";

        //Act + Assert
        var svgDocument = SvgService.FromSvg(SvgMarkup);
        svgDocument.Should().NotBeNull();

        var documentSize = SvgService.GetDimensions(svgDocument!);
        var parentViewport = GfxRect.Create(documentSize);

        var nestedFragment = svgDocument!.Children.OfType<SvgFragment>().First();
        var resolvedSize = SvgService.GetDimensions(nestedFragment, parentViewport);

        resolvedSize.Width.Should().BeApproximately(50f, 0.001f);
        resolvedSize.Height.Should().BeApproximately(50f, 0.001f);
    }
}
