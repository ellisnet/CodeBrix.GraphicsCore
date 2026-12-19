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
        var settings = new SKSvgSettings { EnableSvgFonts = enableSvgFonts };
        var assetLoader = new SkiaSvgAssetLoader(new SkiaModel(settings));
        var paint = new SKPaint
        {
            Typeface = SKTypeface.FromFamilyName(
                "sans-serif",
                SKFontStyleWeight.Bold,
                SKFontStyleWidth.Normal,
                SKFontStyleSlant.Upright)
        };

        //Act + Assert
        var spans = assetLoader.FindTypefaces("Bold Text 20px", paint);

        spans.Should().ContainSingle();
        var span = spans[0];
        span.Typeface.Should().NotBeNull();
        (span.Typeface!.FontWeight >= SKFontStyleWeight.SemiBold).Should().BeTrue("Expected resolved typeface to be semi-bold or heavier.");
    }

    // ----------------------------------------------------------------------------------
    // CS0618 MIGRATION NOTE (Skia 3.x):
    //
    // Previously, ApplyTypefaceAdjustments() set paint.FakeBoldText = true on the
    // SKPaint when the resolved typeface weight was lighter than the desired weight.
    // After the CS0618 migration, font/text properties were moved from SKPaint to
    // SKFont. FakeBoldText has been replaced by SKFont.Embolden, and the adjustment
    // is now applied via model.ToSKFont() instead of model.ToSKPaint().
    //
    // This test was updated to call model.ToSKFont() and assert font.Embolden rather
    // than localPaint.FakeBoldText.
    // ----------------------------------------------------------------------------------
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void fake_bold_matches_desired_weight(bool enableSvgFonts)
    {
        //Arrange
        var settings = new SKSvgSettings { EnableSvgFonts = enableSvgFonts };
        var model = new SkiaModel(settings);
        var paint = new SKPaint
        {
            Typeface = SKTypeface.FromFamilyName(
                "sans-serif",
                SKFontStyleWeight.ExtraBlack,
                SKFontStyleWidth.Normal,
                SKFontStyleSlant.Upright)
        };

        //Act + Assert
        // ToSKFont now carries text/font properties, including the Embolden flag
        // that replaced FakeBoldText on SKPaint.
        using var font = model.ToSKFont(paint);
        font.Should().NotBeNull();

        var desiredWeight = (int)CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.ExtraBlack;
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
        var settings = new SKSvgSettings { EnableSvgFonts = enableSvgFonts };
        var assetLoader = new SkiaSvgAssetLoader(new SkiaModel(settings));
        var paint = new SKPaint();

        //Act
        var spans = assetLoader.FindTypefaces("ښ ښښښ", paint);

        //Assert
        var span = spans.Should().ContainSingle().Which;
        span.Text.Should().Be("ښ ښښښ");
        span.Typeface.Should().NotBeNull();
    }
}

