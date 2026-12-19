using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgMarkerParsingTests
{
    [Fact]
    public void painting_marker05_shorthand_marker_style_is_parsed()
    {
        //Arrange
        var path = TestPaths.Asset("Svg", "painting-marker-05-f.svg");
        var document = SvgDocument.Open<SvgDocument>(path);
        //Act
        var markerPath = document.GetElementById<SvgPath>("p1");

        //Assert
        markerPath.Should().NotBeNull();
        (markerPath!.Marker?.ToString()).Should().Be("url(\"#marker1\")");
        (markerPath.MarkerStart?.ToString()).Should().Be("url(\"#marker1\")");
        (markerPath.MarkerMid?.ToString()).Should().Be("url(\"#marker1\")");
        (markerPath.MarkerEnd?.ToString()).Should().Be("url(\"#marker1\")");
    }

    [Fact]
    public void painting_marker04_presentation_marker_attribute_is_ignored()
    {
        //Arrange
        var path = TestPaths.Asset("Svg", "painting-marker-04-f.svg");
        var document = SvgDocument.Open<SvgDocument>(path);
        //Act
        var group = document.GetElementById<SvgGroup>("markme");

        //Assert
        group.Should().NotBeNull();
        group!.Marker.Should().BeNull();
        group.ContainsAttribute("marker").Should().BeFalse();
        group.ContainsAttribute("marker-start").Should().BeFalse();
        group.ContainsAttribute("marker-mid").Should().BeFalse();
        group.ContainsAttribute("marker-end").Should().BeFalse();
    }

    [Fact]
    public void painting_marker_properties01_stylesheet_markers_are_resolved()
    {
        //Arrange
        var path = TestPaths.Asset("Svg", "painting-marker-properties-01-f.svg");
        var document = SvgDocument.Open<SvgDocument>(path);
        //Act + Assert
        var testBody = document.Children.OfType<SvgGroup>().FirstOrDefault(static group => group.ID == "test-body-content");

        testBody.Should().NotBeNull();

        var lines = testBody!.Children.OfType<SvgLine>().ToList();
        var paths = testBody.Children.OfType<SvgPath>().ToList();

        lines.Count.Should().Be(2);
        paths.Count.Should().Be(3);
        var startLine = lines[0];
        var endPath = paths[1];
        var midPath = paths[2];

        (startLine.MarkerStart?.ToString()).Should().Be("url(\"#markerTest\")");
        (endPath.MarkerEnd?.ToString()).Should().Be("url(\"#markerTest\")");
        (midPath.MarkerMid?.ToString()).Should().Be("url(\"#markerTest\")");
    }
}
