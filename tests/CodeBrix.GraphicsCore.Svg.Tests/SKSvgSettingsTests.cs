using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SKSvgSettingsTests : SvgUnitTest
{
    [Fact]
    public void defaults_enable_svg_fonts()
    {
        //Act
        var settings = new SKSvgSettings();

        //Assert
        settings.EnableSvgFonts.Should().BeTrue();
    }

    [Fact]
    public void defaults_enable_text_references()
    {
        //Act
        var settings = new SKSvgSettings();

        //Assert
        settings.EnableTextReferences.Should().BeTrue();
    }

    [Theory]
    [InlineData("Amiri", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Mplus 1p", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Emoji", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Mono", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Sans", SKFontStyleWeight.Black, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Sans", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Sans", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Italic)]
    [InlineData("Noto Sans", SKFontStyleWeight.Light, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Sans", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Sans", SKFontStyleWeight.Thin, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Noto Serif", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Sedgwick Ave Display", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Source Sans Pro", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    [InlineData("Yellowtail", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)]
    public void fonts(string fontFamily, SKFontStyleWeight fontWeight, SKFontStyleWidth fontWidth, SKFontStyleSlant fontStyle)
    {
        //Arrange
        var expectedTypeface = default(SKTypeface);

        var settings = new SKSvgSettings();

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
        var svg = new SKSvg();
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
        var svg = new SKSvg();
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
        var familyName = SKTypeface.Default.FamilyName;

        //Act
        using var typeface = provider.FromFamilyName(familyName, SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);

        //Assert
        typeface.Should().NotBeNull();
        typeface!.FamilyName.Should().Be(familyName);
    }

    [Fact]
    public void font_manager_typeface_provider_allows_explicit_default_family_request()
    {
        //Arrange
        var provider = new FontManagerTypefaceProvider();
        var familyName = SKTypeface.Default.FamilyName;

        //Act
        using var typeface = provider.FromFamilyName(familyName, SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);

        //Assert
        typeface.Should().NotBeNull();
        typeface!.FamilyName.Should().Be(familyName);
    }
}
