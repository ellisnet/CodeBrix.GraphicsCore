using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgDocumentCompatibilityLoaderTests
{
    [Fact]
    public void open_xml_reader_matches_string_overload_when_dtd_processing_is_enabled()
    {
        //Arrange
        const string svg = """
            <!DOCTYPE svg [
              <!ENTITY greet "HELLO">
            ]>
            <svg xmlns="http://www.w3.org/2000/svg">
              <text id="target">&greet;</text>
            </svg>
            """;

        //Act
        var originalDisableDtdProcessing = SvgDocument.DisableDtdProcessing;
        //Assert
        try
        {
            SvgDocument.DisableDtdProcessing = false;

            var expected = CaptureLoad(() => SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg));
            var actual = CaptureLoad(() =>
            {
                using var stringReader = new StringReader(svg);
                using var xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Parse
                });
                return SvgDocumentCompatibilityLoader.Open<SvgDocument>(xmlReader);
            });

            actual.Succeeded.Should().Be(expected.Succeeded);
            actual.ExceptionType.Should().Be(expected.ExceptionType);
            actual.Text.Should().Be(expected.Text);
        }
        finally
        {
            SvgDocument.DisableDtdProcessing = originalDisableDtdProcessing;
        }
    }

    [Fact]
    public void open_xml_reader_rejects_parse_enabled_readers_when_dtd_processing_is_disabled()
    {
        //Arrange
        const string svg = """
            <!DOCTYPE svg [
              <!ENTITY greet "HELLO">
            ]>
            <svg xmlns="http://www.w3.org/2000/svg">
              <text id="target">&greet;</text>
            </svg>
            """;

        //Act
        var originalDisableDtdProcessing = SvgDocument.DisableDtdProcessing;
        //Assert
        try
        {
            SvgDocument.DisableDtdProcessing = true;

            var stringLoad = CaptureLoad(() => SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg));
            var xmlReaderLoad = CaptureLoad(() =>
            {
                using var stringReader = new StringReader(svg);
                using var xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Parse
                });
                return SvgDocumentCompatibilityLoader.Open<SvgDocument>(xmlReader);
            });

            stringLoad.Succeeded.Should().BeFalse();
            xmlReaderLoad.Succeeded.Should().BeFalse();
            xmlReaderLoad.ExceptionType.Should().Be(typeof(InvalidOperationException).FullName);
        }
        finally
        {
            SvgDocument.DisableDtdProcessing = originalDisableDtdProcessing;
        }
    }

    [Fact]
    public void open_path_applies_imported_stylesheets()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css");
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void from_svg_ignores_empty_style_elements()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg">
              <style />
              <rect id="target" width="10" height="10" fill="red" />
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        //Act
        var rect = document.Descendants().OfType<SvgRectangle>().Single(static element => element.ID == "target");
        //Assert
        var fill = rect.Fill.Should().BeOfType<SvgColorServer>().Which;

        fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
    }

    [Fact]
    public void from_svg_detaches_synthetic_css_query_root_after_applying_styles()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg">
              <style>#target { fill: green; }</style>
              <rect id="target" width="10" height="10" fill="red" />
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        //Act
        var rect = document.Descendants().OfType<SvgRectangle>().Single(static element => element.ID == "target");
        //Assert
        var fill = rect.Fill.Should().BeOfType<SvgColorServer>().Which;

        document.Parent.Should().BeNull();
        fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
    }

    [Fact]
    public void open_path_applies_imported_stylesheets_when_media_matches_screen()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen;
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_when_media_does_not_match()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") print;
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_when_media_list_contains_empty_entry()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") print,;
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_applies_imported_stylesheets_when_media_feature_matches_static_viewport()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen and (min-width: 100px) and (orientation: landscape);
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_applies_imported_stylesheets_when_media_feature_matches_document_viewport()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg" width="1024" height="768">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen and (min-width: 800px) and (min-height: 700px);
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_when_media_feature_does_not_match_static_viewport()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen and (max-width: 1px);
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_when_media_feature_does_not_match_document_viewport()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg" width="640" height="480">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen and (min-width: 800px);
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_when_media_query_omits_and_before_feature()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg" width="1024" height="768">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css") screen (min-width: 100px);
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_unreadable_imported_stylesheets()
    {
        //Arrange
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);

        var cssPath = Path.Combine(tempDirectory, "styles.css");
        //Act
        var svgPath = Path.Combine(tempDirectory, "test.svg");

        //Assert
        try
        {
            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css");
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            File.SetUnixFileMode(cssPath, UnixFileMode.None);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            if (File.Exists(cssPath))
            {
                File.SetUnixFileMode(cssPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            }

            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_reapplies_imported_stylesheets_across_separate_style_blocks_in_source_order()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css");
                    #target { fill: blue; }
                  ]]></style>
                  <style type="text/css"><![CDATA[
                    @import url("styles.css");
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_imported_stylesheets_after_style_rules()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green !important; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    #target { fill: blue; }
                    @import url("styles.css");
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Blue.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_xml_reader_applies_imported_stylesheets_using_reader_base_uri()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    @import url("styles.css");
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            using var xmlReader = XmlReader.Create(svgPath, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit
            });

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(xmlReader);
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_malformed_imported_stylesheets_without_semicolon()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style><![CDATA[
                    @import "styles.css"
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="red" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void from_svg_ignores_unsupported_style_element_types()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg">
              <rect id="default-style" width="10" height="10" fill="red" />
              <rect id="unsupported-style" y="20" width="10" height="10" fill="green" />
              <style>#default-style { fill: green; }</style>
              <style type="text/some-unknown-styling-language">#unsupported-style { fill: red; }</style>
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        var defaultRect = document.Descendants().OfType<SvgRectangle>().Single(static element => element.ID == "default-style");
        //Act
        var unsupportedRect = document.Descendants().OfType<SvgRectangle>().Single(static element => element.ID == "unsupported-style");

        //Assert
        var defaultFill = defaultRect.Fill.Should().BeOfType<SvgColorServer>().Which;
        var unsupportedFill = unsupportedRect.Fill.Should().BeOfType<SvgColorServer>().Which;

        defaultFill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
        unsupportedFill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
    }

    [Fact]
    public void from_svg_link_pseudo_class_does_not_style_non_link_text_siblings()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">
              <text id="label" fill="black">
                prefix
                <a id="cta" xlink:href="#target">link</a>
                suffix
              </text>
              <style>a#cta:link { fill: red; }</style>
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        var text = document.Descendants().OfType<SvgText>().Single(static element => element.ID == "label");
        //Act
        var anchor = document.Descendants().OfType<SvgAnchor>().Single(static element => element.ID == "cta");

        //Assert
        var textFill = text.Fill.Should().BeOfType<SvgColorServer>().Which;
        var anchorFill = anchor.Fill.Should().BeOfType<SvgColorServer>().Which;

        textFill.ColorValue.ToArgb().Should().Be(Color.Black.ToArgb());
        anchorFill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
    }

    [Fact]
    public void from_svg_link_pseudo_class_styles_text_container_when_link_owns_entire_text_run()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">
              <text id="label">
                <a id="cta" xlink:href="#target">link</a>
              </text>
              <style>:link { fill: red; }</style>
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        var text = document.Descendants().OfType<SvgText>().Single(static element => element.ID == "label");
        //Act
        var anchor = document.Descendants().OfType<SvgAnchor>().Single(static element => element.ID == "cta");

        //Assert
        var textFill = text.Fill.Should().BeOfType<SvgColorServer>().Which;
        var anchorFill = anchor.Fill.Should().BeOfType<SvgColorServer>().Which;

        textFill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        anchorFill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
    }

    [Fact]
    public void from_svg_link_pseudo_class_does_not_style_preserved_whitespace_outside_link()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">
              <text id="label" xml:space="preserve" fill="black"> <a id="cta" xlink:href="#target">link</a> </text>
              <style>:link { fill: red; }</style>
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        var text = document.Descendants().OfType<SvgText>().Single(static element => element.ID == "label");
        //Act
        var anchor = document.Descendants().OfType<SvgAnchor>().Single(static element => element.ID == "cta");

        //Assert
        var textFill = text.Fill.Should().BeOfType<SvgColorServer>().Which;
        var anchorFill = anchor.Fill.Should().BeOfType<SvgColorServer>().Which;

        textFill.ColorValue.ToArgb().Should().Be(Color.Black.ToArgb());
        anchorFill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
    }

    [Fact]
    public void import_chain_distinguishes_uris_that_differ_only_by_case()
    {
        //Act + Assert
        var processorType = typeof(SvgDocumentCompatibilityLoader).Assembly.GetType("CodeBrix.SvgParse.SvgCssCompatibilityProcessor");
        processorType.Should().NotBeNull();

        var createImportChain = processorType!.GetMethod(
            "CreateImportChain",
            BindingFlags.NonPublic | BindingFlags.Static);
        createImportChain.Should().NotBeNull();

        var importChain = createImportChain!.Invoke(null, null).Should().BeOfType<HashSet<string>>().Which;

        importChain.Add("file:///tmp/A.css").Should().BeTrue();
        importChain.Add("file:///tmp/a.css").Should().BeTrue();
    }

    [Fact]
    public void from_svg_applies_css_style_type_with_parameters()
    {
        //Arrange
        const string svg = """
            <svg xmlns="http://www.w3.org/2000/svg">
              <rect id="target" width="10" height="10" fill="red" />
              <style type="text/css; charset=utf-8">#target { fill: green; }</style>
            </svg>
            """;

        var document = SvgDocumentCompatibilityLoader.FromSvg<SvgDocument>(svg);
        //Act
        var rect = document.Descendants().OfType<SvgRectangle>().Single(static element => element.ID == "target");
        //Assert
        var fill = rect.Fill.Should().BeOfType<SvgColorServer>().Which;

        fill.ColorValue.ToArgb().Should().Be(Color.Green.ToArgb());
    }

    [Fact]
    public void open_path_ignores_commented_import_tokens()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green !important; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <style type="text/css"><![CDATA[
                    /* @import url("styles.css"); */
                    #target { fill: red; }
                  ]]></style>
                  <circle id="target" cx="10" cy="10" r="5" fill="blue" />
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var circle = document.Descendants().OfType<SvgCircle>().Single(static element => element.ID == "target");
            var fill = circle.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void open_path_ignores_import_tokens_inside_strings()
    {
        //Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //Act
        Directory.CreateDirectory(tempDirectory);

        //Assert
        try
        {
            var cssPath = Path.Combine(tempDirectory, "styles.css");
            var svgPath = Path.Combine(tempDirectory, "test.svg");

            File.WriteAllText(cssPath, "#target { fill: green !important; }");
            File.WriteAllText(svgPath, """
                <svg xmlns="http://www.w3.org/2000/svg">
                  <text id="target" x="0" y="15" fill="blue">test</text>
                  <style type="text/css"><![CDATA[
                    #target {
                      font-family: "@import url('styles.css');";
                      fill: red;
                    }
                  ]]></style>
                </svg>
                """);

            var document = SvgDocumentCompatibilityLoader.Open<SvgDocument>(svgPath, new SvgOptions());
            var text = document.Descendants().OfType<SvgText>().Single(static element => element.ID == "target");
            var fill = text.Fill.Should().BeOfType<SvgColorServer>().Which;

            fill.ColorValue.ToArgb().Should().Be(Color.Red.ToArgb());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    private static LoadResult CaptureLoad(Func<SvgDocument> load)
    {
        try
        {
            var document = load();
            var text = document
                .Descendants()
                .OfType<SvgText>()
                .Single(static element => element.ID == "target")
                .Text;
            return new LoadResult(true, text, null);
        }
        catch (Exception ex)
        {
            return new LoadResult(false, null, ex.GetType().FullName);
        }
    }

    private readonly record struct LoadResult(bool Succeeded, string Text, string ExceptionType);
}
