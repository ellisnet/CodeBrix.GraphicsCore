using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class GfxSvgSettingsTests : SvgUnitTest
{
    [Fact]
    public void defaults_enable_svg_fonts()
    {
        //Act
        var settings = new GfxSvgSettings();

        //Assert
        settings.EnableSvgFonts.Should().BeTrue();
    }

    [Fact]
    public void defaults_enable_text_references()
    {
        //Act
        var settings = new GfxSvgSettings();

        //Assert
        settings.EnableTextReferences.Should().BeTrue();
    }

    [Theory]
    [InlineData("Amiri", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Mplus 1p", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Emoji", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Mono", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Black, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Bold, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Italic)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Light, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Sans", GfxFontStyleWeight.Thin, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Noto Serif", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Sedgwick Ave Display", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Source Sans Pro", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    [InlineData("Yellowtail", GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)]
    public void fonts(string fontFamily, GfxFontStyleWeight fontWeight, GfxFontStyleWidth fontWidth, GfxFontStyleSlant fontStyle)
    {
        //Arrange
        var expectedTypeface = default(GfxTypeface);

        var settings = new GfxSvgSettings();

        SetTypefaceProviders(settings);

        //Act
        if (settings.TypefaceProviders is { } && settings.TypefaceProviders.Count > 0)
        {
            foreach (var typefaceProviders in settings.TypefaceProviders)
            {
                var skTypeface = typefaceProviders.FromFamilyName(fontFamily, fontWeight, fontWidth, fontStyle);
                if (skTypeface is { })
                {
                    expectedTypeface = skTypeface;
                    break;
                }
            }
        }

        //Assert
        expectedTypeface.Should().NotBeNull();

        if (expectedTypeface is { })
        {
            expectedTypeface.FamilyName.Should().Be(fontFamily);
            expectedTypeface.FontWeight.Should().Be((int)fontWeight);
            expectedTypeface.FontWidth.Should().Be((int)fontWidth);
            expectedTypeface.FontSlant.Should().Be(fontStyle);
        }
    }

    [Fact]
    public void clone_preserves_enable_svg_fonts()
    {
        //Arrange
        var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = true;

        //Act
        var clone = svg.Clone();

        //Assert
        clone.Settings.EnableSvgFonts.Should().BeTrue();
    }

    [Fact]
    public void clone_preserves_enable_text_references()
    {
        //Arrange
        var svg = new GfxSvg();
        svg.Settings.EnableTextReferences = false;

        //Act
        var clone = svg.Clone();

        //Assert
        clone.Settings.EnableTextReferences.Should().BeFalse();
    }

    [Fact]
    public void default_typeface_provider_allows_explicit_default_family_request()
    {
        //Arrange
        var provider = new DefaultTypefaceProvider();
        var familyName = GfxTypeface.Default.FamilyName;

        //Act
        using var typeface = provider.FromFamilyName(familyName, GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright);

        //Assert
        typeface.Should().NotBeNull();
        typeface!.FamilyName.Should().Be(familyName);
    }

    [Fact]
    public void font_manager_typeface_provider_allows_explicit_default_family_request()
    {
        //Arrange
        var provider = new FontManagerTypefaceProvider();
        var familyName = GfxTypeface.Default.FamilyName;

        //Act
        using var typeface = provider.FromFamilyName(familyName, GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright);

        //Assert
        typeface.Should().NotBeNull();
        typeface!.FamilyName.Should().Be(familyName);
    }
}
