using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

/// <summary>Rules of SVG 1.1 that no document of the resvg suite covers with a picture this library matches.</summary>
public class SvgDrawingRulesTests : SvgUnitTest
{
    private static readonly GfxColor Green = new GfxColor(0, 128, 0);

    [Fact]
    public void pathLength_scales_dashes_and_startOffset()
    {
        //Act
        using var dashes = Draw("""<path d="M0 50H100" pathLength="10" stroke="green" stroke-width="10" stroke-dasharray="5 5"/>""");
        using var offset = Draw("""<path id="p" d="M0 50H100" fill="none" pathLength="10"/><text font-family="Noto Sans" font-size="20"><textPath xlink:href="#p" startOffset="5">A</textPath></text>""");
        using var percent = Draw("""<path id="p" d="M0 50H100" fill="none" pathLength="10"/><text font-family="Noto Sans" font-size="20"><textPath xlink:href="#p" startOffset="50%">A</textPath></text>""");

        //Assert
        Box(dashes).Should().Be((0, 45, 49, 54));
        Box(offset).Left.Should().BeInRange(49, 52);
        Box(percent).Should().Be(Box(offset));
    }

    [Theory]
    [InlineData("sRGB", 128)]
    [InlineData("linearRGB", 188)]
    public void color_interpolation_of_a_gradient_is_used(string colorInterpolation, int middle)
    {
        //Act
        using var bitmap = Draw($"""<linearGradient id="g" color-interpolation="{colorInterpolation}"><stop offset="0" stop-color="black"/><stop offset="1" stop-color="white"/></linearGradient><rect width="100" height="100" fill="url(#g)"/>""");

        //Assert
        ((int)bitmap.GetPixel(50, 50).Red).Should().BeInRange(middle - 3, middle + 3);
    }

    [Fact]
    public void percentages_of_a_pattern_in_user_space_are_taken_of_the_viewport()
    {
        //Act
        using var bitmap = Draw("""<pattern id="p" patternUnits="userSpaceOnUse" width="20%" height="20%"><rect width="10" height="20" fill="green"/></pattern><rect width="40" height="40" fill="url(#p)"/>""");

        //Assert: tiles of 20, not of 8
        CountGreen(bitmap).Should().Be(800);
        bitmap.GetPixel(5, 5).Should().Be(Green);
        bitmap.GetPixel(15, 5).Alpha.Should().Be(0);
        bitmap.GetPixel(25, 35).Should().Be(Green);
    }

    [Theory]
    [InlineData("auto", true)]
    [InlineData("optimizeSpeed", false)]
    [InlineData("pixelated", false)]
    public void image_rendering_decides_whether_a_picture_is_smoothed(string value, bool smooth)
    {
        //Arrange: two picture elements, black and white
        using var pixels = new GfxBitmap(new GfxImageInfo(2, 1));
        pixels.SetPixel(0, 0, GfxColors.Black);
        pixels.SetPixel(1, 0, GfxColors.White);
        using var data = pixels.Encode(GfxEncodedImageFormat.Png, 100);

        //Act
        using var bitmap = Draw($"""<g image-rendering="{value}"><image width="100" height="100" preserveAspectRatio="none" xlink:href="data:image/png;base64,{Convert.ToBase64String(data.ToArray())}"/></g>""");

        //Assert
        var beside = bitmap.GetPixel(45, 50).Red;
        (beside is > 20 and < 235).Should().Be(smooth);
    }

    [Fact]
    public void lists_of_positions_go_on_after_a_child_element()
    {
        //Act
        using var bitmap = Draw("""<text y="50" x="0 20 40 60" font-family="Noto Sans" font-size="16">I<tspan>I</tspan>II</text>""");

        //Assert: a letter in each quarter of 20
        for (var i = 0; i < 4; i++)
        {
            CountInk(bitmap, i * 20, (i * 20) + 12).Should().BeGreaterThan(0);
            CountInk(bitmap, (i * 20) + 12, (i * 20) + 20).Should().Be(0);
        }
    }

    [Theory]
    [InlineData("letter-spacing=\"3\"")]
    [InlineData("word-spacing=\"3\"")]
    public void spacing_leaves_the_letters_of_an_arabic_word_joined(string spacing)
    {
        //Arrange: joined, the word is much shorter than its letters by themselves
        const string word = "\u0627\u0644\u064A\u0627\u0628\u0627\u0646";
        using var plain = Draw($"""<text x="5" y="50" font-family="Amiri" font-size="20">{word} {word}</text>""");

        //Act
        using var spaced = Draw($"""<text x="5" y="50" font-family="Amiri" font-size="20" {spacing}>{word} {word}</text>""");

        //Assert
        (Box(spaced).Right - Box(plain).Right).Should().BeInRange(1, 6);
    }

    [Fact]
    public void arabic_after_latin_is_joined_and_runs_from_right_to_left()
    {
        //Arrange
        const string word = "\u0627\u0644\u064A\u0627\u0628\u0627\u0646";
        using var alone = Draw($"""<text x="5" y="50" font-family="Amiri" font-size="20">{word}</text>""");

        //Act
        using var mixed = Draw($"""<text x="5" y="50" font-family="Amiri" font-size="20">I {word}</text>""");

        //Assert: the same word, moved to the right
        var (left, _, right, _) = Box(alone);
        var move = Box(mixed).Right - right;
        move.Should().BeGreaterThan(5);
        var (difference, ink) = (0, 0);
        for (var x = left; x <= right; x++)
        {
            var column = CountInk(alone, x, x + 1);
            difference += Math.Abs(CountInk(mixed, x + move, x + move + 1) - column);
            ink += column;
        }

        difference.Should().BeLessThan(ink / 5);
    }

    [Fact]
    public void sideways_letters_of_vertical_text_are_turned_to_the_right_and_run_down()
    {
        //Act: an L, whose foot is at the end of its line and its long stroke at the left of the line
        using var bitmap = Draw("""<text x="50" y="10" writing-mode="tb" font-family="Noto Sans" font-size="60">L</text>""");

        //Assert: turned to the right, the long stroke lies above and the foot hangs at the left
        var (left, top, right, bottom) = Box(bitmap);
        CountInk(bitmap, right - 3, right + 1, top, top + 6).Should().BeGreaterThan(8);
        CountInk(bitmap, right - 3, right + 1, bottom - 4, bottom + 1).Should().Be(0);
        CountInk(bitmap, left, left + 5, bottom - 4, bottom + 1).Should().BeGreaterThan(8);
        (bottom - top).Should().BeLessThan(right - left);
    }

    [Fact]
    public void underline_of_vertical_text_runs_down_beside_upright_letters()
    {
        //Act
        using var bitmap = Draw("""<text x="50" y="10" writing-mode="tb" font-family="Mplus 1p" font-size="30" text-decoration="underline">&#x65E5;&#x672C;</text>""");
        using var plain = Draw("""<text x="50" y="10" writing-mode="tb" font-family="Mplus 1p" font-size="30">&#x65E5;&#x672C;</text>""");

        //Assert: some column is drawn over the whole length of the two letters
        var longest = 0;
        for (var x = 0; x < 100; x++)
        {
            longest = Math.Max(longest, CountInk(bitmap, x, x + 1) - CountInk(plain, x, x + 1));
        }

        longest.Should().BeGreaterThan(50);
    }

    [Theory]
    [InlineData("underline", "fill")]
    [InlineData("overline", "fill")]
    [InlineData("line-through", "fill")]
    [InlineData("underline", "stroke")]
    public void gradient_of_a_line_beside_vertical_text_is_the_one_of_the_letters(string decoration, string property)
    {
        //Arrange: red above, blue below
        const string gradient = """<linearGradient id="g" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="100"><stop offset="0" stop-color="red"/><stop offset="1" stop-color="blue"/></linearGradient>""";
        var paint = property == "fill" ? "fill=\"url(#g)\"" : "fill=\"none\" stroke=\"url(#g)\" stroke-width=\"2\"";

        //Act
        using var bitmap = Draw($"""{gradient}<text x="50" y="5" writing-mode="tb" font-family="Mplus 1p" font-size="30" text-decoration="{decoration}" {paint}>&#x65E5;&#x672C;&#x65E5;</text>""");

        //Assert: every pixel has the color of its height
        var count = 0;
        for (var y = 6; y < 94; y++)
        {
            for (var x = 0; x < 100; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.Alpha > 60)
                {
                    ((int)pixel.Blue).Should().BeInRange((int)(y * 2.55f) - 8, (int)(y * 2.55f) + 11);
                    count++;
                }
            }
        }

        count.Should().BeGreaterThan(100);
    }

    [Fact]
    public void pattern_of_a_line_beside_vertical_text_is_the_one_of_the_letters()
    {
        //Arrange: stripes across, ten high
        const string pattern = """<pattern id="p" patternUnits="userSpaceOnUse" width="100" height="20"><rect width="100" height="10" fill="red"/><rect y="10" width="100" height="10" fill="blue"/></pattern>""";

        //Act
        using var bitmap = Draw($"""{pattern}<text x="50" y="5" writing-mode="tb" font-family="Mplus 1p" font-size="30" text-decoration="underline" fill="url(#p)">&#x65E5;&#x672C;&#x65E5;</text>""");

        //Assert
        for (var y = 5; y < 95; y += 10)
        {
            for (var x = 0; x < 100; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.Alpha > 60)
                {
                    pixel.WithAlpha(255).Should().Be((y / 10) % 2 == 0 ? GfxColors.Red : GfxColors.Blue);
                }
            }
        }
    }

    [Fact]
    public void x_of_a_tspan_on_a_path_is_an_offset_along_the_path_and_y_is_ignored()
    {
        //Arrange
        const string path = """<path id="p" d="M0 50H100" fill="none"/>""";
        const string text = "<text font-family=\"Noto Sans\" font-size=\"16\"><textPath xlink:href=\"#p\">I{0}</textPath></text>";

        //Act
        using var one = Draw(path + string.Format(text, """<tspan x="40" y="90">I</tspan>"""));
        using var list = Draw(path + string.Format(text, """<tspan x="40 60" dx="0 0 10">III</tspan>"""));
        using var anchored = Draw(path + string.Format(text, """<tspan x="60" text-anchor="end">III</tspan>"""));

        //Assert
        CountInk(one, 0, 10).Should().BeGreaterThan(0);
        CountInk(one, 10, 40).Should().Be(0);
        CountInk(one, 40, 50).Should().BeGreaterThan(0);
        Box(one).Bottom.Should().BeLessThan(52);
        CountInk(list, 40, 50).Should().BeGreaterThan(0);
        CountInk(list, 50, 60).Should().Be(0);
        CountInk(list, 60, 66).Should().BeGreaterThan(0);
        CountInk(list, 74, 84).Should().BeGreaterThan(0);
        Box(anchored).Right.Should().BeInRange(55, 60);
    }

    [Theory]
    [InlineData("<text x=\"10\" y=\"50\" font-family=\"Amiri\" font-size=\"30\" rotate=\"0.01\">{0}</text>")]
    [InlineData("<text x=\"10\" y=\"50\" font-family=\"Amiri\" font-size=\"30\" dx=\"0 0.01 0.01 0.01\">{0}</text>")]
    [InlineData("<path id=\"p\" d=\"M10 50H100\" fill=\"none\"/><text font-family=\"Amiri\" font-size=\"30\"><textPath xlink:href=\"#p\">{0}</textPath></text>")]
    [InlineData("<text x=\"10\" y=\"50\" font-family=\"Amiri\" font-size=\"30\"><tspan dx=\"0\">&#x0647;&#x0627;</tspan><tspan dx=\"0.01\">&#x0644;&#x0648;</tspan></text>")]
    public void arabic_letters_drawn_one_by_one_are_those_of_the_word(string document)
    {
        //Arrange
        const string word = "\u0647\u0627\u0644\u0648";
        using var whole = Draw($"<text x=\"10\" y=\"50\" font-family=\"Amiri\" font-size=\"30\">{word}</text>");

        //Act
        using var letters = Draw(string.Format(document, word));

        //Assert: the same picture but for the edges
        var (difference, ink) = (0, 0);
        for (var y = 0; y < 100; y++)
        {
            for (var x = 0; x < 100; x++)
            {
                var (a, b) = (whole.GetPixel(x, y).Alpha, letters.GetPixel(x, y).Alpha);
                difference += Math.Abs(a - b) > 128 ? 1 : 0;
                ink += a > 128 ? 1 : 0;
            }
        }

        difference.Should().BeLessThan(ink / 10);
    }

    [Theory]
    [InlineData("ltr", 10)]
    [InlineData("rtl", 90)]
    public void number_between_two_arabic_parts_of_a_text_stands_between_them(string direction, int x)
    {
        //Arrange
        var text = $"""<text x="{x}" y="50" direction="{direction}" font-family="Amiri" font-size="20"><tspan fill="red">&#x0647;&#x0627;</tspan><tspan fill="lime"> 12 </tspan><tspan fill="blue">&#x0644;&#x0648;</tspan></text>""";

        //Act
        using var bitmap = Draw(text);

        //Assert: read from right to left, in both directions of the text
        var first = MiddleOf(bitmap, GfxColors.Red);
        var number = MiddleOf(bitmap, GfxColors.Lime);
        var last = MiddleOf(bitmap, GfxColors.Blue);
        number.Should().BeLessThan(first);
        last.Should().BeLessThan(number);
    }

    private static double MiddleOf(GfxBitmap bitmap, GfxColor color)
    {
        var (sum, count) = (0d, 0);
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.Alpha > 128 && pixel.WithAlpha(255) == color)
                {
                    sum += x;
                    count++;
                }
            }
        }

        count.Should().BeGreaterThan(0);
        return sum / count;
    }

    [Fact]
    public void textLength_spreads_arabic_letters_in_the_order_of_the_line()
    {
        //Arrange: he, alef: the alef is the narrow one, and stands at the left
        //Act
        using var bitmap = Draw("""<text x="10" y="50" font-family="Amiri" font-size="30" textLength="60">&#x0647;&#x0627;</text>""");

        //Assert
        CountInk(bitmap, 10, 22).Should().BeGreaterThan(0);
        CountInk(bitmap, 22, 45).Should().Be(0);
        CountInk(bitmap, 45, 72).Should().BeGreaterThan(CountInk(bitmap, 10, 22));
    }

    private GfxBitmap Draw(string body)
    {
        using var svg = new GfxSvg();
        SetTypefaceProviders(svg.Settings);
        svg.FromSvg($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"100\" height=\"100\">{body}</svg>");
        var bitmap = new GfxBitmap(new GfxImageInfo(100, 100, GfxColorType.Rgba8888, GfxAlphaType.Premul));
        using var canvas = new GfxCanvas(bitmap);
        canvas.Clear(GfxColors.Transparent);
        svg.Draw(canvas);
        return bitmap;
    }

    private static int CountGreen(GfxBitmap bitmap) => Array.FindAll(bitmap.Pixels, pixel => pixel == Green).Length;

    private static int CountInk(GfxBitmap bitmap, int left, int right, int top = 0, int bottom = 100)
    {
        var count = 0;
        for (var y = Math.Max(top, 0); y < Math.Min(bottom, 100); y++)
        {
            for (var x = Math.Max(left, 0); x < Math.Min(right, 100); x++)
            {
                count += bitmap.GetPixel(x, y).Alpha > 100 ? 1 : 0;
            }
        }

        return count;
    }

    private static (int Left, int Top, int Right, int Bottom) Box(GfxBitmap bitmap)
    {
        var (left, top, right, bottom) = (100, 100, -1, -1);
        for (var y = 0; y < 100; y++)
        {
            for (var x = 0; x < 100; x++)
            {
                if (bitmap.GetPixel(x, y).Alpha > 100)
                {
                    (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
                }
            }
        }

        return (left, top, right, bottom);
    }
}
