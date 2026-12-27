using System.IO;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;
using SkiaAlphaType = CodeBrix.GraphicsCore.Skia.GfxAlphaType;
using SkiaColorType = CodeBrix.GraphicsCore.Skia.GfxColorType;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class StructFragmentRenderingTests
{
    [Fact]
    public void root_svg_with_percentage_size_and_no_view_box_uses_renderable_bounds()
    {
        //Arrange
        var svgPath = TestPaths.Asset("Svg", "struct-frag-04-t.svg");

        using var svg = new GfxSvg();
        svg.Settings.StandaloneViewport = GfxRect.Create(0f, 0f, 480f, 360f);
        //Act + Assert
        using var _ = svg.Load(svgPath);

        svg.RetainedSceneGraph.Should().NotBeNull();
        svg.RetainedSceneGraph!.CullRect.Width.Should().Be(480f);
        svg.RetainedSceneGraph.CullRect.Height.Should().Be(360f);

        svg.Picture.Should().NotBeNull();
        svg.Picture!.CullRect.Width.Should().Be(480f);
        svg.Picture.CullRect.Height.Should().Be(360f);

        using var bitmap = svg.Picture.ToBitmap(
            GfxColors.White,
            scaleX: 1f,
            scaleY: 1f,
            SkiaColorType.Rgba8888,
            SkiaAlphaType.Unpremul,
            svg.Settings.Srgb);

        bitmap.Should().NotBeNull();

        var background = bitmap!.GetPixel(260, 180);
        var crimson = bitmap.GetPixel(110, 110);
        var gold = bitmap.GetPixel(175, 125);

        (background.Red > 240 && background.Green > 240 && background.Blue > 240).Should().BeTrue();
        (crimson.Red > 180 && crimson.Green < 80 && crimson.Blue < 120).Should().BeTrue();
        (gold.Red > 200 && gold.Green > 150 && gold.Blue < 80).Should().BeTrue();
    }
}
