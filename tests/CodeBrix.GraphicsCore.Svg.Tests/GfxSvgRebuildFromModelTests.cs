using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class GfxSvgRebuildFromModelTests
{
    private const string SampleSvg = "<svg width=\"10\" height=\"10\"><rect x=\"0\" y=\"0\" width=\"10\" height=\"10\" fill=\"red\" /></svg>";

    [Fact]
    public void rebuild_from_model_recreates_picture()
    {
        //Arrange
        var svg = new GfxSvg();
        svg.FromSvg(SampleSvg);

        //Act + Assert
        var original = svg.Picture;
        original.Should().NotBeNull();

        var command = svg.Model?.FindCommands<DrawPathCanvasCommand>().FirstOrDefault();
        command.Should().NotBeNull();

        if (command?.Paint is { } paint)
        {
            paint.Color = new GfxColor(0, 0, 0, 255);
        }

        var rebuilt = svg.RebuildFromModel();

        rebuilt.Should().NotBeNull();
        rebuilt.Should().NotBeSameAs(original);
        svg.Picture.Should().BeSameAs(rebuilt);
    }

    [Fact]
    public void rebuild_from_model_returns_null_when_model_missing()
    {
        //Act
        var svg = new GfxSvg();

        //Assert
        svg.RebuildFromModel().Should().BeNull();
    }
}
