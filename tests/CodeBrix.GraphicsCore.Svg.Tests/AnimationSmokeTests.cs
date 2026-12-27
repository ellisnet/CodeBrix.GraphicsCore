using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class AnimationSmokeTests
{
    [Fact]
    public void from_svg_renders_static_content_when_animation_elements_are_present()
    {
        //Arrange
        using var svg = new GfxSvg();

        //Act + Assert
        var picture = svg.FromSvg(AnimationSvg);

        picture.Should().NotBeNull();
        svg.Picture.Should().NotBeNull();

        using var bitmap = svg.Picture!.ToBitmap(
            GfxColors.Transparent,
            1f,
            1f,
            GfxColorType.Rgba8888,
            GfxAlphaType.Unpremul,
            svg.Settings.Srgb);

        bitmap.Should().NotBeNull();

        var center = bitmap!.GetPixel(10, 10);
        center.Alpha.Should().Be((byte)255);
        (center.Green > 0).Should().BeTrue();
    }

    private const string AnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <defs>
            <path id="motionPath" d="M0,0 L20,20" />
          </defs>
          <rect id="target" x="0" y="0" width="20" height="20" fill="#00ff00">
            <animate id="animate1" attributeName="x" from="0" to="5" dur="1s" />
            <set id="set1" attributeName="visibility" to="visible" begin="0s" />
            <animateColor id="animateColor1" attributeName="fill" from="#00ff00" to="#0000ff" dur="1s" />
            <animateTransform id="animateTransform1" attributeName="transform" type="rotate" from="0 10 10" to="90 10 10" dur="1s" />
            <animateMotion id="animateMotion1" dur="1s" path="M0,0 L5,5">
              <mpath id="mpath1" xlink:href="#motionPath" />
            </animateMotion>
          </rect>
        </svg>
        """;
}
