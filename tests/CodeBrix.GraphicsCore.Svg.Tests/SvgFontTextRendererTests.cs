using System;
using System.IO;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

public class SvgFontTextRendererTests
{
    private const string MissingExternalFontSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="200" height="60">
          <defs>
            <font-face font-family="MissingSvgFont">
              <font-face-src>
                <font-face-uri xlink:href="no-such-font.svg#ascii" />
              </font-face-src>
            </font-face>
          </defs>
          <text x="10" y="40" font-family="MissingSvgFont, sans-serif" font-size="24" fill="black">Fallback</text>
        </svg>
        """;

    [Fact]
    public void load_with_missing_external_svg_font_document_falls_back_and_renders()
    {
        //Arrange
        var directory = Path.Combine(Path.GetTempPath(), "CodeBrix.GraphicsCore.Svg.Tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var svgPath = Path.Combine(directory, "missing-font.svg");
            File.WriteAllText(svgPath, MissingExternalFontSvg);
            using var svg = new GfxSvg();

            //Act
            using var picture = svg.Load(svgPath);

            //Assert
            picture.Should().NotBeNull();
            svg.Model.Should().NotBeNull();
            svg.Picture.CullRect.Width.Should().Be(200f);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
