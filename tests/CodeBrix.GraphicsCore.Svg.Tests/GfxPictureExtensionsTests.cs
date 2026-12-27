using System;
using System.IO;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

public class GfxPictureExtensionsTests
{
    private const string SmallSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="20" height="10">
          <rect width="20" height="10" fill="red" />
        </svg>
        """;

    [Fact]
    public void ToXps_to_stream_returns_false_where_skia_has_no_xps_backend()
    {
        //Arrange
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Skia has an XPS backend on Windows.");
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        using var stream = new MemoryStream();

        //Act
        var written = svg.Picture.ToXps(stream, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        written.Should().BeFalse();
        stream.Length.Should().Be(0);
    }

    [Fact]
    public void ToXps_to_path_returns_false_and_creates_no_file_where_skia_has_no_xps_backend()
    {
        //Arrange
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Skia has an XPS backend on Windows.");
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        var path = Path.Combine(Path.GetTempPath(), "CodeBrix.GraphicsCore.Svg.Tests-" + Guid.NewGuid().ToString("N") + ".xps");

        //Act
        var written = svg.Picture.ToXps(path, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        written.Should().BeFalse();
        File.Exists(path).Should().BeFalse();
    }

    [Fact]
    public void ToPdf_to_stream_writes_a_pdf_document()
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        using var stream = new MemoryStream();

        //Act
        var written = svg.Picture.ToPdf(stream, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        written.Should().BeTrue();
        System.Text.Encoding.ASCII.GetString(stream.ToArray(), 0, 5).Should().Be("%PDF-");
    }
}
