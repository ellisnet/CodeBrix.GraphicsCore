using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skottie;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>
/// Text that is not ASCII reaches the native libraries as UTF-8, and comes back from UTF-8. On Windows the code page of the
/// system is another encoding, so there these tests show more than on the other systems.
/// </summary>
public sealed class NonAsciiTextTests : IDisposable
{
    private const string Name = "Šamaš-𒀭-é";
    private const string Lottie = """{"v":"5.0.0","fr":10,"ip":0,"op":10,"w":10,"h":10,"nm":"Šamaš-𒀭-é","layers":[]}""";
    private static readonly string FontFile = Path.Combine(AppContext.BaseDirectory, "Content", "fonts", "Roboto2-Regular_NoEmbed.ttf");

    private readonly string folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), Name)).FullName;

    public void Dispose() => Directory.Delete(Path.GetDirectoryName(folder), true);

    [Fact]
    public void a_font_file_can_have_any_name()
    {
        AndroidLayer.SkipOnWindows("SkiaSharp and HarfBuzzSharp give this text to native code in the code page of the system there.");
        //Arrange
        string path = Path.Combine(folder, Name + ".ttf");
        File.Copy(FontFile, path);

        //Act
        using Blob blob = Blob.FromFile(path);
        using GfxTypeface typeface = GfxTypeface.FromFile(path);

        //Assert
        blob.Length.Should().Be((int)new FileInfo(FontFile).Length);
        typeface.Should().NotBeNull();
    }

    [Fact]
    public void an_animation_file_can_have_any_name_and_text()
    {
        //Arrange
        string path = Path.Combine(folder, Name + ".json");
        File.WriteAllText(path, Lottie);

        //Act
        using Animation fromFile = Animation.Create(path);
        using Animation fromText = Animation.Parse(Lottie);

        //Assert
        fromFile.Should().NotBeNull();
        fromText.Should().NotBeNull();
    }

    [Fact]
    public void a_resource_file_can_have_any_name()
    {
        AndroidLayer.SkipOnWindows("the library of SkiaSharp looks for a folder in the code page of the system there.");
        //Arrange
        File.WriteAllText(Path.Combine(folder, Name), Lottie);
        using FileResourceProvider provider = new FileResourceProvider(folder);

        //Act
        using GfxData data = provider.Load(Name);
        using GfxData inFolder = new FileResourceProvider(Path.GetDirectoryName(folder)).Load(Name, Name);

        //Assert
        Encoding.UTF8.GetString(data.ToArray()).Should().Be(Lottie);
        Encoding.UTF8.GetString(inFolder.ToArray()).Should().Be(Lottie);
    }

    [Fact]
    public void text_is_written_as_utf8()
    {
        AndroidLayer.SkipOnWindows("SkiaSharp and HarfBuzzSharp give this text to native code in the code page of the system there.");
        //Arrange
        using GfxDynamicMemoryWStream stream = new GfxDynamicMemoryWStream();

        //Act
        stream.WriteText(Name);

        //Assert
        using GfxData data = stream.DetachAsData();
        Encoding.UTF8.GetString(data.ToArray()).Should().Be(Name);
    }

    // The bytes of the file are compared, so this also holds the two platforms to the same ones.
    [Fact]
    public void links_and_destinations_of_a_PDF_document_are_percent_encoded()
    {
        //Arrange
        using MemoryStream stream = new MemoryStream();

        //Act
        using (GfxDocument document = GfxDocument.CreatePdf(stream))
        {
            GfxCanvas canvas = document.BeginPage(100, 100);
            canvas.DrawUrlAnnotation(new GfxRect(1, 1, 9, 9), "https://example.com/é/上?q=a%20b&r=😀#x y").Dispose();
            canvas.DrawNamedDestinationAnnotation(new GfxPoint(1, 11), "Kapitel é").Dispose();
            canvas.DrawNamedDestinationAnnotation(new GfxPoint(1, 22), "上").Dispose();
            canvas.DrawNamedDestinationAnnotation(new GfxPoint(1, 33), "田").Dispose();
            canvas.DrawLinkDestinationAnnotation(new GfxRect(1, 1, 9, 9), "上").Dispose();
            document.EndPage();
            document.Close();
        }

        //Assert
        string pdf = Encoding.Latin1.GetString(stream.ToArray());
        pdf.Should().Contain("/URI (https://example.com/%C3%A9/%E4%B8%8A?q=a%20b&r=%F0%9F%98%80#x y)");
        pdf.Should().Contain("/Dest /#25E4#25B8#258A");
        Regex.Matches(pdf, @"/(\S+) \[\d+ 0 R /XYZ (\d+) (\d+) 0\]").Select(match => match.Groups[1].Value + " " + match.Groups[3].Value)
            .Should().Equal("Kapitel#20#25C3#25A9 89", "#25E4#25B8#258A 78", "#25E7#2594#25B0 67");
    }

    [Theory]
    [InlineData("https://example.com/%C3%A9?a=1+2 3", "https://example.com/%C3%A9?a=1+2 3")]
    [InlineData("https://münchen.example/ß", "https://m%C3%BCnchen.example/%C3%9F")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void the_url_of_a_link_is_ascii(string url, string expected)
    {
        //Arrange
        using GfxNoDrawCanvas canvas = new GfxNoDrawCanvas(4, 4);

        //Act
        using GfxData data = canvas.DrawUrlAnnotation(new GfxRect(0, 0, 4, 4), url);

        //Assert
        Encoding.ASCII.GetString(data.ToArray()).Should().Be(expected + "\0");
    }

    [Fact]
    public void a_link_in_an_SVG_document_is_percent_encoded()
    {
        //Arrange
        using MemoryStream stream = new MemoryStream();

        //Act
        using (GfxCanvas canvas = GfxSvgCanvas.Create(new GfxRect(0, 0, 20, 20), stream))
        {
            canvas.DrawUrlAnnotation(new GfxRect(1, 1, 9, 9), "https://example.com/é").Dispose();
            canvas.DrawLinkDestinationAnnotation(new GfxRect(1, 1, 9, 9), "上").Dispose();
        }

        //Assert
        string svg = Encoding.UTF8.GetString(stream.ToArray());
        svg.Should().Contain("xlink:href=\"https://example.com/%C3%A9\"").And.Contain("xlink:href=\"%E4%B8%8A\"");
    }

    [Fact]
    public void serialized_glyphs_have_the_names_of_the_delegate()
    {
        AndroidLayer.SkipOnWindows("SkiaSharp and HarfBuzzSharp give this text to native code in the code page of the system there.");
        //Arrange
        using Blob blob = Blob.FromFile(FontFile);
        using Face face = new Face(blob, 0);
        using Font parent = new Font(face);
        using Font font = new Font(parent);
        using FontFunctions functions = new FontFunctions();
        functions.SetGlyphNameDelegate((Font _, object _, uint _, out string name) =>
        {
            name = Name;
            return true;
        });
        font.SetFontFunctions(functions);
        using Buffer buffer = new Buffer();
        buffer.AddUtf8("ab");
        buffer.GuessSegmentProperties();
        font.Shape(buffer);

        //Act
        string text = buffer.SerializeGlyphs(font, SerializeFormat.Text, SerializeFlag.NoClusters | SerializeFlag.NoPositions);

        //Assert
        text.Should().Be("[" + Name + "|" + Name + "]");
    }
}
