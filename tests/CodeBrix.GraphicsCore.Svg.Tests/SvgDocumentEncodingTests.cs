using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

/// <summary>Documents that are not UTF-8, on every way they reach the library.</summary>
public class SvgDocumentEncodingTests : SvgUnitTest
{
    // "Privet" in Cyrillic letters
    private const string Word = "\u041f\u0440\u0438\u0432\u0435\u0442";

    private static readonly Encoding s_cyrillic = CodePagesEncodingProvider.Instance.GetEncoding(1251);

    [Fact]
    public void row_of_the_suite_in_a_code_page_draws_like_its_utf8_twin()
    {
        //Arrange: e-svg-007, for which the suite has no reference picture
        var path = TestPaths.External("resvg", "tests", "svg", "e-svg-007.svg");
        var text = s_cyrillic.GetString(File.ReadAllBytes(path));
        text.Should().Contain("encoding=\"Windows-1251\"");
        using var twin = new MemoryStream(Encoding.UTF8.GetBytes(text.Replace("Windows-1251", "UTF-8")));

        //Act
        var expected = Draw(svg => svg.Load(twin));
        var actual = Draw(svg => svg.Load(path));

        //Assert
        actual.Should().Equal(expected);
        text.Should().Contain(Word);
        actual.Should().NotEqual(Draw(svg => svg.FromSvg(text.Replace(Word, string.Empty))));
    }

    [Theory]
    [InlineData(".svg", true)]
    [InlineData(".svg", false)]
    [InlineData(".svgz", true)]
    [InlineData(".svgz", false)]
    [InlineData(".xml", true)]
    [InlineData(".xml", false)]
    public void file_in_a_code_page_is_drawn(string extension, bool enableExternalResources)
    {
        //Arrange
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + extension);
        var bytes = s_cyrillic.GetBytes(Document("windows-1251"));
        try
        {
            using (var file = File.Create(path))
            using (var stream = extension == ".svgz" ? new GZipStream(file, CompressionMode.Compress) : (Stream)file)
            {
                stream.Write(bytes);
            }

            //Act
            var actual = Draw(svg =>
            {
                svg.Settings.EnableExternalResources = enableExternalResources;
                svg.Load(path);
            });

            //Assert
            actual.Should().Equal(Draw(svg => svg.FromSvg(Document("utf-8"))));
            CountInk(actual).Should().BeGreaterThan(100);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("data:image/svg+xml;base64,", "windows-1251")]
    [InlineData("data:image/svg+xml;charset=windows-1251;base64,", "windows-1251")]
    [InlineData("data:image/svg+xml;charset=windows-1251;base64,", "utf-8")]
    public void document_in_a_code_page_is_drawn_as_an_image(string prefix, string declared)
    {
        //Arrange
        var link = prefix + Convert.ToBase64String(s_cyrillic.GetBytes(Document(declared)));

        //Act
        var actual = Draw(svg => svg.FromSvg(Image(link)));

        //Assert
        actual.Should().Equal(Draw(svg => svg.FromSvg(Image("data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(Document("utf-8")))))));
        CountInk(actual).Should().BeGreaterThan(100);
    }

    [Fact]
    public void xml_file_with_the_document_type_of_svg_is_drawn()
    {
        //Arrange
        const string documentType = "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\">";
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xml");
        try
        {
            File.WriteAllText(path, Document("utf-8").Replace("?>", "?>" + documentType));

            //Act
            var actual = Draw(svg => svg.Load(path));

            //Assert
            actual.Should().Equal(Draw(svg => svg.FromSvg(Document("utf-8"))));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void malformed_xml_file_is_refused()
    {
        //Arrange
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xml");
        try
        {
            File.WriteAllText(path, "<svg xmlns=\"http://www.w3.org/2000/svg\"><g></svg>");
            using var svg = new GfxSvg();

            //Act
            var load = () => svg.Load(path);

            //Assert
            load.Should().Throw<XmlException>();
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string Document(string encoding)
        => $"""<?xml version="1.0" encoding="{encoding}"?><svg xmlns="http://www.w3.org/2000/svg" width="100" height="100"><text x="5" y="50" font-family="Noto Sans" font-size="24">{Word}</text></svg>""";

    private static string Image(string link)
        => $"""<svg xmlns="http://www.w3.org/2000/svg" width="100" height="100"><image href="{link}" width="100" height="100"/></svg>""";

    private static int CountInk(GfxColor[] pixels) => Array.FindAll(pixels, pixel => pixel != GfxColors.White).Length;

    private GfxColor[] Draw(Action<GfxSvg> load)
    {
        using var svg = new GfxSvg();
        SetTypefaceProviders(svg.Settings);
        load(svg);
        using var bitmap = new GfxBitmap(new GfxImageInfo(200, 200));
        using var canvas = new GfxCanvas(bitmap);
        canvas.Clear(GfxColors.White);
        svg.Draw(canvas);
        return bitmap.Pixels;
    }
}
