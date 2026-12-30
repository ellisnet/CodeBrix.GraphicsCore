using System.IO;
using System.Text;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.Imaging;
using CodeBrix.Imaging.PixelFormats;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class GfxSvgTests : SvgUnitTest
{
    private static string GetSvgPath(string name)
        => TestPaths.Asset("Svg", name);

    private static string GetExpectedPngPath(string name)
        => TestPaths.Asset("Svg", name);

    private static string GetActualPngPath(string name)
        => TestPaths.Actual(name);

    // The picture asks for fonts of macOS. Windows draws other ones, wider than those of the reference.
    [WindowsTheory]
    [InlineData("Sign in", 0.042)]
    public void test(string name, double errorThreshold)
    {
        //Act + Assert
        var svgPath = GetSvgPath($"{name}.svg");
        var expectedPng = GetExpectedPngPath($"{name}.png");
        var actualPng = GetActualPngPath($"{name} (Actual).png");

        var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = true;
        using var _ = svg.Load(svgPath);
        svg.Save(actualPng, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent);

        ImageHelper.CompareImages(name, actualPng, expectedPng, errorThreshold);

        File.Delete(actualPng);
    }

    private static GfxSvg LoadSmallSvg()
    {
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="20" height="10">
              <rect width="20" height="10" fill="red" />
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        svg.Load(input);
        return svg;
    }

    [Fact]
    public void save_to_path_unsupported_format_returns_false_and_creates_no_file()
    {
        //Arrange
        var svg = LoadSmallSvg();
        var directory = Path.Combine(Path.GetTempPath(), "CodeBrix.GraphicsCore.Svg.Tests-" + System.Guid.NewGuid().ToString("N"));
        //Act
        Directory.CreateDirectory(directory);
        //Assert
        try
        {
            var output = Path.Combine(directory, "unsupported.gif");

            svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Gif).Should().BeFalse();
            File.Exists(output).Should().BeFalse();
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void save_to_path_unsupported_format_leaves_existing_file_untouched()
    {
        //Arrange
        var svg = LoadSmallSvg();
        var directory = Path.Combine(Path.GetTempPath(), "CodeBrix.GraphicsCore.Svg.Tests-" + System.Guid.NewGuid().ToString("N"));
        //Act
        Directory.CreateDirectory(directory);
        //Assert
        try
        {
            var output = Path.Combine(directory, "existing.gif");
            var original = new byte[] { 1, 2, 3, 4 };
            File.WriteAllBytes(output, original);

            svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Gif).Should().BeFalse();
            File.ReadAllBytes(output).Should().Equal(original);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void save_to_path_png_writes_decodable_file()
    {
        //Arrange
        var svg = LoadSmallSvg();
        var directory = Path.Combine(Path.GetTempPath(), "CodeBrix.GraphicsCore.Svg.Tests-" + System.Guid.NewGuid().ToString("N"));
        //Act
        Directory.CreateDirectory(directory);
        //Assert
        try
        {
            var output = Path.Combine(directory, "small.png");
            File.WriteAllBytes(output, new byte[4096]);

            svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

            using var image = Image.Load<Rgba32>(output);
            image.Width.Should().Be(20);
            image.Height.Should().Be(10);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void save_empty_root_document_writes_blank_viewport_png()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="100%" height="100%" viewBox="0 0 480 360">
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        image.Width.Should().Be(480);
        image.Height.Should().Be(360);
        ((int)image[0, 0].A).Should().Be(0);
        ((int)image[479, 359].A).Should().Be(0);
    }

    [Fact]
    public void save_standalone_document_without_explicit_size_uses_view_box_dimensions()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 200">
              <rect width="200" height="200" fill="red" />
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        image.Width.Should().Be(200);
        image.Height.Should().Be(200);
    }

    [Fact]
    public void save_standalone_document_with_explicit_percent_size_uses_view_box_without_configured_viewport()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="100%" height="100%" viewBox="0 0 100 100">
              <rect width="100" height="100" fill="red" />
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        image.Width.Should().Be(100);
        image.Height.Should().Be(100);
    }

    [Fact]
    public void save_standalone_document_with_explicit_percent_size_uses_configured_standalone_viewport()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="100%" height="100%" viewBox="0 0 100 100">
              <rect width="100" height="100" fill="red" />
            </svg>
            """;

        var svg = new GfxSvg();
        svg.Settings.StandaloneViewport = CodeBrix.GraphicsCore.Skia.GfxRect.Create(0f, 0f, 480f, 360f);
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        image.Width.Should().Be(480);
        image.Height.Should().Be(360);
    }

    [Fact]
    public void save_inherited_current_color_uses_consuming_elements_color()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
              <g fill="currentColor" color="lime">
                <rect x="10" y="10" width="80" height="80" color="red" />
              </g>
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        var pixel = image[50, 50];
        pixel.R.Should().Be((byte)255);
        pixel.G.Should().Be((byte)0);
        pixel.B.Should().Be((byte)0);
        pixel.A.Should().Be((byte)255);
    }

    [Fact]
    public void load_css_font_face_with_external_font_url_does_not_crash()
    {
        //Arrange
        const string svgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="40" viewBox="0 0 120 40">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'OpenGOST Type A';
                    src: url('../fonts/OpenGostTypeA-Regular.ttf') format('truetype');
                  }

                  text {
                    fill: #000;
                    font-family: 'OpenGOST Type A', sans-serif;
                    font-size: 24px;
                  }
                ]]></style>
              </defs>
              <text x="4" y="28">A</text>
            </svg>
            """;

        var svg = new GfxSvg();
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(svgMarkup));
        using var _ = svg.Load(input);
        //Act + Assert
        using var output = new MemoryStream();

        svg.Save(output, CodeBrix.GraphicsCore.Skia.GfxColors.Transparent).Should().BeTrue();

        output.Position = 0;
        using var image = Image.Load<Rgba32>(output);
        image.Width.Should().Be(120);
        image.Height.Should().Be(40);
    }
}
