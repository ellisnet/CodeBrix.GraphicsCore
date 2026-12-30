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
    public void ToPdf_throws_the_exception_of_a_stream_that_cannot_be_written()
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        var stream = new MemoryStream();
        stream.Dispose();

        //Act
        Action write = () => svg.Picture.ToPdf(stream, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        write.Should().ThrowExactly<ObjectDisposedException>();
    }

    [Fact]
    public void ToPdf_says_when_the_file_cannot_be_opened_or_is_full()
    {
        //Arrange
        const string Full = "/dev/full";
        Assert.SkipUnless(File.Exists(Full), "This platform has no file that is always full.");
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);

        //Act
        var opened = svg.Picture.ToPdf(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "file.pdf"), CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);
        Action write = () => svg.Picture.ToPdf(Full, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        opened.Should().BeFalse();
        write.Should().ThrowExactly<IOException>();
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

    [Fact]
    public void ToSvg_throws_the_exception_of_a_stream_that_cannot_be_written()
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        var stream = new MemoryStream();
        stream.Dispose();

        //Act
        Action write = () => svg.Picture.ToSvg(stream, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        write.Should().ThrowExactly<ObjectDisposedException>();
    }

    [Fact]
    public void ToSvg_to_path_returns_false_when_the_file_cannot_be_opened()
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "file.svg");

        //Act
        var written = svg.Picture.ToSvg(path, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        written.Should().BeFalse();
        File.Exists(path).Should().BeFalse();
    }

    [Fact]
    public void ToSvg_to_path_throws_when_the_file_cannot_be_written_completely()
    {
        //Arrange
        const string Full = "/dev/full";
        Assert.SkipUnless(File.Exists(Full), "This platform has no file that is always full.");
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);

        //Act
        Action write = () => svg.Picture.ToSvg(Full, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

        //Assert
        write.Should().ThrowExactly<IOException>();
    }

    [Fact]
    public void ToSvg_to_path_and_to_stream_write_the_same_document()
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg(SmallSvg);
        using var stream = new MemoryStream();
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".svg");
        try
        {
            //Act
            var toStream = svg.Picture.ToSvg(stream, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);
            var toPath = svg.Picture.ToSvg(path, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f);

            //Assert
            toStream.Should().BeTrue();
            toPath.Should().BeTrue();
            File.ReadAllBytes(path).Should().Equal(stream.ToArray());
            using var again = GfxSvg.CreateFromStream(new MemoryStream(stream.ToArray()));
            CountRed(ToBitmap(again, 1f)).Should().Be(200);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData(-20, -10, 1f, 40, 30)]
    [InlineData(-20, 0, 2f, 80, 60)]
    [InlineData(0, -10, 1.5f, 60, 45)]
    [InlineData(-20, -10, 0.99f, 40, 30)]
    public void picture_that_does_not_begin_at_the_origin_is_moved_there(int x, int y, float scale, int width, int height)
    {
        //Arrange: no size and no viewBox, so the picture has the bounds of the rectangle
        using var svg = GfxSvg.CreateFromSvg($"<svg xmlns=\"http://www.w3.org/2000/svg\"><rect x=\"{x}\" y=\"{y}\" width=\"40\" height=\"30\" fill=\"red\"/></svg>");
        using var png = new MemoryStream();
        using var exported = new MemoryStream();

        //Act
        using var bitmap = ToBitmap(svg, scale);
        svg.Save(png, CodeBrix.GraphicsCore.Skia.GfxColors.White, scaleX: scale, scaleY: scale).Should().BeTrue();
        svg.Picture.ToSvg(exported, CodeBrix.GraphicsCore.Skia.GfxColors.White, 1f, 1f).Should().BeTrue();

        //Assert
        bitmap.Width.Should().Be(width);
        bitmap.Height.Should().Be(height);
        CountRed(bitmap).Should().BeGreaterThanOrEqualTo((width - 1) * (height - 1));
        using var saved = CodeBrix.GraphicsCore.Skia.GfxBitmap.Decode(png.ToArray());
        saved.Width.Should().Be(width);
        CountRed(saved).Should().Be(CountRed(bitmap));
        using var again = GfxSvg.CreateFromStream(new MemoryStream(exported.ToArray()));
        CountRed(ToBitmap(again, 1f)).Should().Be(1200);
    }

    [Theory]
    [InlineData("width=\"20.5\" height=\"10\"", 20, 10)]
    [InlineData("viewBox=\"-20 -10 40 30\" width=\"40\" height=\"30\"", 40, 30)]
    [InlineData("viewBox=\"0 0 40 30\"", 40, 30)]
    public void picture_of_a_document_with_a_size_or_viewBox_is_drawn_as_before(string attributes, int width, int height)
    {
        //Arrange
        using var svg = GfxSvg.CreateFromSvg($"<svg xmlns=\"http://www.w3.org/2000/svg\" {attributes}><rect x=\"-20\" y=\"-10\" width=\"80\" height=\"60\" fill=\"red\"/></svg>");

        //Act
        using var bitmap = ToBitmap(svg, 1f);

        //Assert
        bitmap.Width.Should().Be(width);
        bitmap.Height.Should().Be(height);
        CountRed(bitmap).Should().Be(width * height);
    }

    private static CodeBrix.GraphicsCore.Skia.GfxBitmap ToBitmap(GfxSvg svg, float scale) =>
        svg.Picture.ToBitmap(CodeBrix.GraphicsCore.Skia.GfxColors.White, scale, scale, CodeBrix.GraphicsCore.Skia.GfxColorType.Rgba8888, CodeBrix.GraphicsCore.Skia.GfxAlphaType.Premul, CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateSrgb());

    private static int CountRed(CodeBrix.GraphicsCore.Skia.GfxBitmap bitmap)
    {
        var count = 0;
        foreach (var pixel in bitmap.Pixels)
        {
            count += pixel == CodeBrix.GraphicsCore.Skia.GfxColors.Red ? 1 : 0;
        }

        return count;
    }
}
