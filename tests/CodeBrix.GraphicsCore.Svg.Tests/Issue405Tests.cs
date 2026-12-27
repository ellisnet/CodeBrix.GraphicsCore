using CodeBrix.GraphicsCore.Svg;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class Issue405Tests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void sans_serif_bold_resolves_single_typeface_span(bool enableSvgFonts)
    {
        //Arrange
        var settings = new GfxSvgSettings { EnableSvgFonts = enableSvgFonts };
        var assetLoader = new GfxSkiaSvgAssetLoader(new GfxSkiaModel(settings));
        var paint = new GfxPaint
        {
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Bold,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        //Act + Assert
        var spans = assetLoader.FindTypefaces("Bold Text 20px", paint);

        spans.Should().ContainSingle();
        var span = spans[0];
        span.Typeface.Should().NotBeNull();
        (span.Typeface!.FontWeight >= GfxFontStyleWeight.SemiBold).Should().BeTrue("Expected resolved typeface to be semi-bold or heavier.");
    }

    // ----------------------------------------------------------------------------------
    // CS0618 MIGRATION NOTE (Skia 3.x):
    //
    // Previously, ApplyTypefaceAdjustments() set paint.FakeBoldText = true on the
    // GfxPaint when the resolved typeface weight was lighter than the desired weight.
    // After the CS0618 migration, font/text properties were moved from GfxPaint to
    // GfxFont. FakeBoldText has been replaced by GfxFont.Embolden, and the adjustment
    // is now applied via model.ToGfxFont() instead of model.ToGfxPaint().
    //
    // This test was updated to call model.ToGfxFont() and assert font.Embolden rather
    // than localPaint.FakeBoldText.
    // ----------------------------------------------------------------------------------
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void fake_bold_matches_desired_weight(bool enableSvgFonts)
    {
        //Arrange
        var settings = new GfxSvgSettings { EnableSvgFonts = enableSvgFonts };
        var model = new GfxSkiaModel(settings);
        var paint = new GfxPaint
        {
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.ExtraBlack,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        //Act + Assert
        // ToGfxFont now carries text/font properties, including the Embolden flag
        // that replaced FakeBoldText on GfxPaint.
        using var font = model.ToGfxFont(paint);
        font.Should().NotBeNull();

        var desiredWeight = (int)CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.ExtraBlack;
        var actualWeight = font!.Typeface?.FontWeight ?? 0;
        var shouldFakeBold = actualWeight < desiredWeight;

        font.Embolden.Should().Be(shouldFakeBold);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void whitespace_stays_attached_to_resolved_typeface_span(bool enableSvgFonts)
    {
        //Arrange
        var settings = new GfxSvgSettings { EnableSvgFonts = enableSvgFonts };
        var assetLoader = new GfxSkiaSvgAssetLoader(new GfxSkiaModel(settings));
        var paint = new GfxPaint();

        //Act
        var spans = assetLoader.FindTypefaces("ښ ښښښ", paint);

        //Assert
        var span = spans.Should().ContainSingle().Which;
        span.Text.Should().Be("ښ ښښښ");
        span.Typeface.Should().NotBeNull();
    }
}

