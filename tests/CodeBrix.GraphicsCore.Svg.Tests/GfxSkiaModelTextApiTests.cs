using System.Collections.Generic;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

/// <summary>
/// Tests covering the Skia text, font, and filter-quality API surface after the
/// CS0618 migration. Text and font properties (TextSize, Typeface, SubpixelText,
/// LcdRenderText) are now on <c>GfxFont</c> via <c>ToGfxFont()</c>, and filter quality
/// is represented as <c>GfxSamplingOptions</c> via <c>ToGfxSamplingOptions()</c>.
/// <c>ToGfxPaint()</c> continues to carry visual/stroke properties only.
///
/// These tests originally locked down the pre-migration baseline (properties on
/// <c>GfxPaint</c>) and were updated to verify the new locations after the migration.
/// </summary>
public class GfxSkiaModelTextApiTests
{
    private static GfxSkiaModel CreateModel()
    {
        return new GfxSkiaModel(new GfxSvgSettings());
    }

    private static GfxSkiaSvgAssetLoader CreateAssetLoader()
    {
        var model = CreateModel();
        return new GfxSkiaSvgAssetLoader(model);
    }

    // ---------------------------------------------------------------
    // 1. ToGfxFont transfers all text-related properties
    // ---------------------------------------------------------------
    //
    // CS0618 MIGRATION NOTE (Skia 3.x):
    //
    // Previously, text-related properties (TextSize, TextAlign, Typeface,
    // LcdRenderText, SubpixelText, TextEncoding) were all set on GfxPaint by
    // ToGfxPaint(). After the CS0618 migration, these properties have been
    // moved to GfxFont, which is now created by the new ToGfxFont() method.
    //
    // Property mapping from old GfxPaint to new GfxFont:
    //   GfxPaint.TextSize       → GfxFont.Size
    //   GfxPaint.Typeface       → GfxFont.Typeface
    //   GfxPaint.SubpixelText   → GfxFont.Subpixel
    //   GfxPaint.LcdRenderText  → GfxFont.Edging (SubpixelAntialias when true)
    //
    // GfxPaint.TextAlign is no longer stored on either object — it is passed
    // directly to Skia canvas draw methods as a separate parameter.
    //
    // GfxPaint.TextEncoding has no GfxFont equivalent; Skia 3.x always
    // uses UTF-8 internally.
    //
    // ToGfxPaint() still carries visual properties (Color, Style, Shader, etc.).
    // ---------------------------------------------------------------

    [Fact]
    public void to_sk_font_transfers_text_properties()
    {
        //Arrange
        var model = CreateModel();
        var shimPaint = new GfxPaint
        {
            TextSize = 24f,
            TextAlign = GfxTextAlign.Center,
            LcdRenderText = true,
            SubpixelText = true,
            TextEncoding = GfxTextEncoding.Utf16,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        //Act
        using var font = model.ToGfxFont(shimPaint);

        //Assert
        font.Should().NotBeNull();
        // TextSize is now GfxFont.Size
        font.Size.Should().Be(24f);
        // Typeface is now on GfxFont
        font.Typeface.Should().NotBeNull();
        // SubpixelText is now GfxFont.Subpixel
        font.Subpixel.Should().BeTrue();
        // LcdRenderText=true maps to GfxFontEdging.SubpixelAntialias
        font.Edging.Should().Be(CodeBrix.GraphicsCore.Skia.GfxFontEdging.SubpixelAntialias);
    }

    // ---------------------------------------------------------------
    // 2. ToGfxSamplingOptions maps all GfxFilterQuality values correctly
    // ---------------------------------------------------------------
    //
    // CS0618 MIGRATION NOTE (Skia 3.x):
    //
    // Previously, filter quality was set as GfxPaint.FilterQuality by
    // ToGfxPaint(). Skia 3.x deprecated FilterQuality in favor of
    // GfxSamplingOptions, which provides finer-grained control over image
    // sampling. The new ToGfxSamplingOptions() method performs this mapping:
    //
    //   GfxFilterQuality.None   → GfxSamplingOptions(GfxFilterMode.Nearest)
    //   GfxFilterQuality.Low    → GfxSamplingOptions(GfxFilterMode.Linear)
    //   GfxFilterQuality.Medium → GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.Linear)
    //   GfxFilterQuality.High   → GfxSamplingOptions(GfxCubicResampler.Mitchell)
    //
    // ToGfxPaint() no longer sets FilterQuality on the returned GfxPaint.
    // Callers that need sampling options should use ToGfxSamplingOptions()
    // and pass the result to canvas draw methods (e.g., DrawImage).
    // ---------------------------------------------------------------

    [Fact]
    public void to_sk_sampling_options_none_uses_nearest_filter()
    {
        //Arrange
        var model = CreateModel();
        //Act
        var options = model.ToGfxSamplingOptions(GfxFilterQuality.None);

        //Assert
        options.UseCubic.Should().BeFalse();
        options.Filter.Should().Be(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Nearest);
    }

    [Fact]
    public void to_sk_sampling_options_low_uses_linear_filter()
    {
        //Arrange
        var model = CreateModel();
        //Act
        var options = model.ToGfxSamplingOptions(GfxFilterQuality.Low);

        //Assert
        options.UseCubic.Should().BeFalse();
        options.Filter.Should().Be(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Linear);
    }

    [Fact]
    public void to_sk_sampling_options_medium_uses_linear_filter_with_mipmap()
    {
        //Arrange
        var model = CreateModel();
        //Act
        var options = model.ToGfxSamplingOptions(GfxFilterQuality.Medium);

        //Assert
        options.UseCubic.Should().BeFalse();
        options.Filter.Should().Be(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Linear);
        options.Mipmap.Should().Be(CodeBrix.GraphicsCore.Skia.GfxMipmapMode.Linear);
    }

    [Fact]
    public void to_sk_sampling_options_high_uses_cubic_resampler()
    {
        //Arrange
        var model = CreateModel();
        //Act
        var options = model.ToGfxSamplingOptions(GfxFilterQuality.High);

        //Assert
        // High quality uses Mitchell cubic resampler instead of linear filtering
        options.UseCubic.Should().BeTrue();
    }

    // ---------------------------------------------------------------
    // 3. GetFontMetrics returns plausible non-default metrics
    // ---------------------------------------------------------------

    [Theory]
    [InlineData(0.5f)]
    public void get_font_metrics_returns_non_default_metrics(float linuxDifferenceTolerance)
    {
        //Arrange
        var assetLoader = CreateAssetLoader();
        var paint = new GfxPaint
        {
            TextSize = 20f,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        var metrics = assetLoader.GetFontMetrics(paint);

        //Act
        //On Linux, "sans-serif" resolves to DejaVu Sans (or similar), whose Top
        //  and Ascent are reported essentially equal (e.g. -21.34 vs -21.38 at
        //  20pt) -- within rounding of each other rather than satisfying the
        //  strict Top<=Ascent ordering that holds on Windows/macOS. So we allow
        //  a small tolerance for that specific platform, but require exact
        //  ordering on all other platforms (so far).
        //  Other platforms can have exceptions too, in the future - if we
        //  encounter the same minor calculated difference.
        var tolerance = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? linuxDifferenceTolerance
            : 0f;

        //Assert
        // Ascent and Top should be negative; Descent and Bottom positive
        (metrics.Ascent < 0).Should().BeTrue($"Expected negative Ascent, got {metrics.Ascent}");
        (metrics.Descent > 0).Should().BeTrue($"Expected positive Descent, got {metrics.Descent}");
        (metrics.Top <= metrics.Ascent + tolerance).Should().BeTrue($"Top ({metrics.Top}) should be <= Ascent ({metrics.Ascent}) (tolerance {tolerance})");
        (metrics.Bottom >= metrics.Descent - tolerance).Should().BeTrue($"Bottom ({metrics.Bottom}) should be >= Descent ({metrics.Descent}) (tolerance {tolerance})");
    }

    // ---------------------------------------------------------------
    // 4. MeasureText returns positive width and non-empty bounds
    // ---------------------------------------------------------------

    [Fact]
    public void measure_text_returns_positive_width_and_bounds()
    {
        //Arrange
        var assetLoader = CreateAssetLoader();
        var paint = new GfxPaint
        {
            TextSize = 16f,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };
        var bounds = new GfxRect();

        //Act
        var width = assetLoader.MeasureText("Hello, SVG!", paint, ref bounds);

        //Assert
        (width > 0).Should().BeTrue($"Expected positive width, got {width}");
        (bounds.Right > bounds.Left).Should().BeTrue("Bounds width should be positive");
    }

    // ---------------------------------------------------------------
    // 5. GetTextPath returns a non-empty path for renderable text
    // ---------------------------------------------------------------

    [Fact]
    public void get_text_path_returns_non_empty_path()
    {
        //Arrange
        var assetLoader = CreateAssetLoader();
        var paint = new GfxPaint
        {
            TextSize = 20f,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        //Act
        var path = assetLoader.GetTextPath("Test", paint, 0f, 20f);

        //Assert
        path.Should().NotBeNull();
        path.Commands.Should().NotBeNull();
        path.Commands.Should().NotBeEmpty();
    }

    // ---------------------------------------------------------------
    // 6. Small text sizes produce proportionally scaled measurements
    // ---------------------------------------------------------------

    [Theory]
    [InlineData(4f)]
    [InlineData(8f)]
    [InlineData(12f)]
    public void measure_text_small_text_size_returns_proportional_width(float textSize)
    {
        //Arrange
        var assetLoader = CreateAssetLoader();
        var paint = new GfxPaint
        {
            TextSize = textSize,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };
        var paintLarge = new GfxPaint
        {
            TextSize = 32f,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };
        var bounds = new GfxRect();
        var boundsLarge = new GfxRect();

        var widthSmall = assetLoader.MeasureText("Scaling", paint, ref bounds);
        //Act + Assert
        var widthLarge = assetLoader.MeasureText("Scaling", paintLarge, ref boundsLarge);

        (widthSmall > 0).Should().BeTrue($"Expected positive width for TextSize={textSize}");
        (widthLarge > 0).Should().BeTrue("Expected positive width for TextSize=32");

        // Width should be roughly proportional to text size.
        // Allow a generous tolerance (±30%) because hinting and rounding affect small sizes.
        var expectedRatio = textSize / 32f;
        var actualRatio = widthSmall / widthLarge;
        (actualRatio > expectedRatio * 0.7 && actualRatio < expectedRatio * 1.3).Should().BeTrue($"Width ratio {actualRatio:F3} should be near expected {expectedRatio:F3} for TextSize={textSize}");
    }

    // ---------------------------------------------------------------
    // 7. DrawWireframe produces stroke-style output using text properties
    // ---------------------------------------------------------------

    [Fact]
    public void draw_wireframe_draws_text_commands_without_error()
    {
        //Arrange
        var model = CreateModel();
        var paint = new GfxPaint
        {
            TextSize = 16f,
            TextAlign = GfxTextAlign.Center,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright),
            Color = new GfxColor(0xFF, 0x00, 0x00, 0xFF)
        };

        var commands = new List<CanvasCommand>
        {
            new DrawTextCanvasCommand("Wireframe", 50f, 50f, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 200, 100), commands);

        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(200, 100);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);

        // Should not throw and should produce some drawn pixels
        model.DrawWireframe(picture, canvas);
        canvas.Flush();

        // Verify at least one non-white pixel was drawn (wireframe uses gray color)
        var hasDrawnPixels = false;
        //Act
        for (var y = 0; y < bitmap.Height && !hasDrawnPixels; y++)
        {
            for (var x = 0; x < bitmap.Width && !hasDrawnPixels; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasDrawnPixels = true;
                }
            }
        }

        //Assert
        hasDrawnPixels.Should().BeTrue("DrawWireframe should have produced at least one non-white pixel");
    }

    // ---------------------------------------------------------------
    // 8. Positioned text blob caching is stable for identical paint
    // ---------------------------------------------------------------

    [Fact]
    public void draw_text_blob_caches_positioned_blob_when_paint_matches()
    {
        //Arrange
        var model = CreateModel();
        var paint = new GfxPaint
        {
            TextSize = 14f,
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        var textBlob = GfxTextBlob.CreatePositioned("AB", new[]
        {
            new GfxPoint(0, 0),
            new GfxPoint(10, 0)
        });

        var commands = new List<CanvasCommand>
        {
            new DrawTextBlobCanvasCommand(textBlob, 0, 0, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 100, 50), commands);

        using var bitmap1 = new CodeBrix.GraphicsCore.Skia.GfxBitmap(100, 50);
        using var canvas1 = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap1);
        canvas1.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas1);
        canvas1.Flush();

        // Draw the same picture a second time to exercise the cache path
        using var bitmap2 = new CodeBrix.GraphicsCore.Skia.GfxBitmap(100, 50);
        using var canvas2 = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap2);
        canvas2.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas2);
        //Act
        canvas2.Flush();

        //Assert
        // Both renders should produce identical output
        bitmap2.Width.Should().Be(bitmap1.Width);
        bitmap2.Height.Should().Be(bitmap1.Height);
        for (var y = 0; y < bitmap1.Height; y++)
        {
            for (var x = 0; x < bitmap1.Width; x++)
            {
                bitmap2.GetPixel(x, y).Should().Be(bitmap1.GetPixel(x, y));
            }
        }
    }

    // ---------------------------------------------------------------
    // 9. DrawText fallback renders non-blank output
    // ---------------------------------------------------------------

    [Fact]
    public void draw_text_fallback_path_renders_non_blank_output()
    {
        //Arrange
        var model = CreateModel();
        var paint = new GfxPaint
        {
            TextSize = 20f,
            Color = new GfxColor(0x00, 0x00, 0x00, 0xFF),
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        var commands = new List<CanvasCommand>
        {
            new DrawTextCanvasCommand("Hello", 10f, 30f, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 200, 50), commands);

        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(200, 50);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas);
        canvas.Flush();

        var hasDrawnPixels = false;
        //Act
        for (var y = 0; y < bitmap.Height && !hasDrawnPixels; y++)
        {
            for (var x = 0; x < bitmap.Width && !hasDrawnPixels; x++)
            {
                if (bitmap.GetPixel(x, y) != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasDrawnPixels = true;
                }
            }
        }

        //Assert
        hasDrawnPixels.Should().BeTrue("DrawText should have rendered visible text pixels");
    }

    // ---------------------------------------------------------------
    // 10. DrawTextOnPath renders text along a path
    // ---------------------------------------------------------------

    [Fact]
    public void draw_text_on_path_renders_text_along_path()
    {
        //Arrange
        var model = CreateModel();
        var paint = new GfxPaint
        {
            TextSize = 16f,
            Color = new GfxColor(0x00, 0x00, 0x00, 0xFF),
            Typeface = GfxTypeface.FromFamilyName(
                "sans-serif",
                GfxFontStyleWeight.Normal,
                GfxFontStyleWidth.Normal,
                GfxFontStyleSlant.Upright)
        };

        // Create a simple horizontal line path
        var shimPath = new GfxPath();
        shimPath.MoveTo(10f, 40f);
        shimPath.LineTo(190f, 40f);

        var commands = new List<CanvasCommand>
        {
            new DrawTextOnPathCanvasCommand("Path text", shimPath, 0f, 0f, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 200, 80), commands);

        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(200, 80);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas);
        canvas.Flush();

        var hasDrawnPixels = false;
        //Act
        for (var y = 0; y < bitmap.Height && !hasDrawnPixels; y++)
        {
            for (var x = 0; x < bitmap.Width && !hasDrawnPixels; x++)
            {
                if (bitmap.GetPixel(x, y) != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasDrawnPixels = true;
                }
            }
        }

        //Assert
        hasDrawnPixels.Should().BeTrue("DrawTextOnPath should have rendered visible text pixels");
    }
}
