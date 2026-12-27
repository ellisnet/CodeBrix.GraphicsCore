using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.FilterEffects;
using CodeBrix.SvgParse.Primitives;
using SilverAssertions;
using Xunit;
using SkiaAlphaType = CodeBrix.GraphicsCore.Skia.GfxAlphaType;
using SkiaBitmap = CodeBrix.GraphicsCore.Skia.GfxBitmap;
using SkiaColors = CodeBrix.GraphicsCore.Skia.GfxColors;
using SkiaColorType = CodeBrix.GraphicsCore.Skia.GfxColorType;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgRetainedSceneGraphTests : SvgUnitTest
{
    [Fact]
    public void retained_scene_graph_builds_indexes_for_simple_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SimpleSvg);

        //Act
        var scene = svg.RetainedSceneGraph;

        //Assert
        scene.Should().NotBeNull();
        scene!.Root.Should().NotBeNull();
        scene.TryGetNodeById("target", out var targetNode).Should().BeTrue();
        targetNode.Should().NotBeNull();
        targetNode!.ElementId.Should().Be("target");
        scene.Traverse().Should().Contain(static node => node.ElementTypeName.Contains("Rectangle", StringComparison.Ordinal));
    }

    [Fact]
    public void svg_scene_runtime_creates_model_for_simple_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        var document = SvgService.FromSvg(SimpleSvg);

        //Act
        var picture = SvgSceneRuntime.CreateModel(document, svg.AssetLoader);

        //Assert
        picture.Should().NotBeNull();
        picture!.Commands.Should().NotBeNull();
        (picture.Commands!).Should().NotBeEmpty();
    }

    [Fact]
    public void retained_scene_graph_compiles_document_root_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SimpleSvg);

        //Act
        var scene = svg.RetainedSceneGraph;

        //Assert
        scene.Should().NotBeNull();
        scene!.Root.CompilationStrategy.Should().Be(SvgSceneCompilationStrategy.DirectRetained);
        scene.Root.IsRenderable.Should().BeTrue();
    }

    [Fact]
    public void retained_scene_graph_compiles_core_shape_primitives_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(PrimitiveShapesSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "shape-path", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-rect", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-circle", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-ellipse", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-line", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-polyline", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "shape-polygon", SvgSceneCompilationStrategy.DirectRetained);
    }

    [Fact]
    public void retained_scene_graph_compiles_structural_wrappers_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(StructuralWrappersSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "wrapper-group", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "wrapper-anchor", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene!, "nested-fragment", SvgSceneCompilationStrategy.DirectRetained);
    }

    [Fact]
    public void retained_scene_graph_compiles_text_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(TextSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "text-target", SvgSceneCompilationStrategy.DirectRetained);
        scene.TryGetNodeById("text-target", out var textNode).Should().BeTrue();
        textNode.Should().NotBeNull();
        textNode!.LocalModel.Should().NotBeNull();
    }

    [Fact]
    public void retained_scene_graph_preserves_per_glyph_text_positions()
    {
        //Arrange
        const string positionedTextSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="80">
              <text id="positioned-root" x="10" y="20" font-size="16">
                <tspan id="positioned-run" x="10 30 50 70" y="20 40 20 40">ab😋c</tspan>
              </text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.FromSvg(positionedTextSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        scene!.TryGetNodeById("positioned-root", out var textNode).Should().BeTrue();
        textNode.Should().NotBeNull();
        textNode!.GeometryBounds.IsEmpty.Should().BeFalse();
        (textNode.GeometryBounds.Width > 0f).Should().BeTrue();
        (textNode.GeometryBounds.Height > 0f).Should().BeTrue();

        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var positionedPoints = retainedModel!
            .FindCommands<DrawTextBlobCanvasCommand>()
            .Where(static cmd => cmd.TextBlob?.Points is { Length: > 0 })
            .SelectMany(static cmd => cmd.TextBlob!.Points!)
            .Concat(retainedModel.FindCommands<DrawTextCanvasCommand>()
                .Where(static cmd => cmd.Text is "a" or "b" or "😋")
                .Select(static cmd => new GfxPoint(cmd.X, cmd.Y)))
            .ToList();

        positionedPoints.Count.Should().Be(3);
        positionedPoints.Should().Contain(new GfxPoint(10f, 20f));
        positionedPoints.Should().Contain(new GfxPoint(30f, 40f));
        positionedPoints.Should().Contain(new GfxPoint(50f, 20f));

        var tailCommand = retainedModel.FindCommands<DrawTextCanvasCommand>().Should().ContainSingle(static cmd => cmd.X == 70f && cmd.Y == 40f).Which;
        tailCommand.Text.Should().Be("c");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void retained_scene_graph_preserves_positioned_text_points_for_small_caps_fallback_without_codepoint_expansion(bool enableSvgFonts)
    {
        //Arrange
        const string positionedTextSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="80">
              <text id="positioned-root" x="10" y="20" font-size="16" font-family="Times New Roman">
                <tspan id="positioned-run" x="10 30" y="20 20" font-variant="small-caps">ßa</tspan>
              </text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = enableSvgFonts;
        svg.FromSvg(positionedTextSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var leadingGlyphPosition = retainedModel!
            .FindCommands<DrawTextCanvasCommand>()
            .Single(static cmd => cmd.X == 10f && cmd.Y == 20f);

        var tailCommand = retainedModel.FindCommands<DrawTextCanvasCommand>().Should().ContainSingle(static cmd => cmd.X == 30f && cmd.Y == 20f).Which;
        leadingGlyphPosition.Text.Should().Be("ß");
        tailCommand.Text.Should().Be("A");
    }

    [Fact]
    public void retained_scene_graph_applies_root_dx_dy_to_sequential_text_run_origin()
    {
        //Arrange
        const string dxDySvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="80">
              <text dx="33" dy="20" font-size="16">Text</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.FromSvg(dxDySvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var origins = retainedModel!
            .FindCommands<DrawTextCanvasCommand>()
            .Where(static cmd => cmd.Text.Contains("Text", StringComparison.Ordinal))
            .Select(static cmd => new GfxPoint(cmd.X, cmd.Y))
            .Concat(retainedModel.FindCommands<DrawTextBlobCanvasCommand>()
                .Where(static cmd => cmd.TextBlob is not null)
                .Select(static cmd => new GfxPoint(cmd.X, cmd.Y)))
            .ToList();

        origins.Should().Contain(static point => Math.Abs(point.X - 33f) < 1f && Math.Abs(point.Y - 20f) < 1f);
    }

    [Fact]
    public void retained_scene_graph_preserves_baseline_shift_for_mixed_direction_sequential_runs()
    {
        //Arrange
        const string baselineShiftSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="160" height="80">
              <text x="10" y="40" font-size="16" font-family="Arial">abc<tspan baseline-shift="10">אבג</tspan></text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = false;
        svg.FromSvg(baselineShiftSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var blobBaselineBands = retainedModel!
            .FindCommands<DrawTextBlobCanvasCommand>()
            .Where(static cmd => cmd.TextBlob?.Points is { Length: > 0 })
            .Select(cmd => (double)cmd.TextBlob!.Points!
                .Select(point => point.Y + cmd.Y)
                .Average())
            .ToList();

        var textBaselineBands = retainedModel
            .FindCommands<DrawTextCanvasCommand>()
            .Where(static cmd => !string.IsNullOrWhiteSpace(cmd.Text))
            .Select(static cmd => (double)cmd.Y)
            .ToList();

        var baselineBands = blobBaselineBands
            .Concat(textBaselineBands)
            .OrderBy(static y => y)
            .ToList();

        (baselineBands.Count >= 2).Should().BeTrue($"Expected mixed-direction sequential text with baseline-shift to emit at least two baseline bands, but found {baselineBands.Count}: {string.Join(", ", baselineBands.Select(static y => y.ToString("F2", CultureInfo.InvariantCulture)))}");

        baselineBands.Zip(baselineBands.Skip(1), static (top, bottom) => bottom - top).Any(static delta => delta > 5d).Should().BeTrue($"Expected baseline-shift to separate the shifted run from the base line, but found bands: {string.Join(", ", baselineBands.Select(static y => y.ToString("F2", CultureInfo.InvariantCulture)))}");
    }

    [Fact]
    public void retained_scene_graph_preserves_inter_tspan_spaces_for_nested_rotate_fixture()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = false;
        svg.Settings.EnableTextReferences = false;
        svg.Settings.StandaloneViewport = CodeBrix.GraphicsCore.Skia.GfxRect.Create(0f, 0f, 480f, 360f);
        svg.Load(TestPaths.Asset("Svg", "text-tspan-02-b.svg"));

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var secondLineSpaces = retainedModel!
            .FindCommands<DrawTextCanvasCommand>()
            .Where(static cmd =>
                cmd.Text == " "
                && Math.Abs(cmd.Y - 180f) < 0.5f
                && cmd.Paint?.Color is GfxColor color
                && color.Equals(new GfxColor(0x00, 0x80, 0x00, 0xFF)))
            .Select(static cmd => cmd.X)
            .OrderBy(static x => x)
            .ToList();

        var uniqueSecondLineSpaces = new List<float>();
        foreach (var x in secondLineSpaces)
        {
            if (uniqueSecondLineSpaces.Count == 0 || Math.Abs(uniqueSecondLineSpaces[^1] - x) > 0.5f)
            {
                uniqueSecondLineSpaces.Add(x);
            }
        }

        uniqueSecondLineSpaces.Count.Should().Be(4);
        uniqueSecondLineSpaces.Zip(uniqueSecondLineSpaces.Skip(1), static (left, right) => right - left).All(static gap => gap > 10f).Should().BeTrue($"Expected the nested tspan fixture to preserve four distinct visible second-line spaces, but found: {string.Join(", ", uniqueSecondLineSpaces.Select(static x => x.ToString("F3", CultureInfo.InvariantCulture)))}");
    }

    [Fact]
    public void retained_scene_graph_preserves_root_dx_dy_list_glyph_origins()
    {
        //Arrange
        const string dxDySvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="200" height="200">
              <text dx="20 6 10 16" dy="100 10 15 20" font-family="Noto Sans" font-size="64">Text</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        SetTypefaceProviders(svg.Settings);
        svg.FromSvg(dxDySvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var positionedPoints = retainedModel!
            .FindCommands<DrawTextBlobCanvasCommand>()
            .Where(static cmd => cmd.TextBlob?.Points is { Length: > 0 })
            .SelectMany(static cmd => cmd.TextBlob!.Points!)
            .Concat(retainedModel.FindCommands<DrawTextCanvasCommand>()
                .Where(static cmd => cmd.Text is "T" or "e" or "x" or "t")
                .Select(static cmd => new GfxPoint(cmd.X, cmd.Y)))
            .OrderBy(static point => point.X)
            .ToList();

        positionedPoints.Count.Should().Be(4);
        positionedPoints.Should().Contain(static point => Math.Abs(point.X - 20f) < 1f && Math.Abs(point.Y - 100f) < 1f);
        (positionedPoints.Select(static point => point.Y).Distinct().Count() > 1).Should().BeTrue("Expected root dx/dy lists to produce multiple glyph Y origins.");
    }

    [Fact]
    public void retained_scene_graph_text_path_percent_start_offset_follows_arc_geometry()
    {
        //Arrange
        const string arcTextSvg = """
            <svg xmlns="http://www.w3.org/2000/svg"
                 xmlns:xlink="http://www.w3.org/1999/xlink"
                 width="120"
                 height="120"
                 viewBox="0 0 120 120">
              <defs>
                <path id="arc-path" d="M10,60 A50,50 0 0 1 110,60" />
              </defs>
              <text fill="#0055aa" font-size="12">
                <textPath xlink:href="#arc-path" startOffset="50%">A</textPath>
              </text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.FromSvg(arcTextSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var matrix = retainedModel!.FindCommands<SetMatrixCanvasCommand>().Should().ContainSingle().Which;
        var drawText = retainedModel.FindCommands<DrawTextCanvasCommand>().Should().ContainSingle(static cmd => cmd.Text == "A").Which;
        var anchorPoint = matrix.TotalMatrix.MapPoint(new GfxPoint(drawText.X, drawText.Y));

        anchorPoint.X.Should().BeInRange(55f, 65f);
        (anchorPoint.Y < 30f).Should().BeTrue($"Expected 50% startOffset to land on the sampled arc midpoint instead of the straight chord, but anchor point was {anchorPoint} from matrix {matrix.DeltaMatrix}.");
    }

    [Fact]
    public void retained_scene_graph_text_length_spacing_positions_glyphs_across_requested_advance()
    {
        //Arrange
        const string textLengthSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="200" height="200" viewBox="0 0 200 200">
              <text x="20" y="100" font-family="Noto Sans" font-size="48" textLength="150">Text</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        SetTypefaceProviders(svg.Settings);
        svg.FromSvg(textLengthSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var positions = retainedModel!
            .FindCommands<DrawTextCanvasCommand>()
            .Where(static cmd => cmd.Y == 100f)
            .Select(static cmd => cmd.X)
            .OrderBy(static x => x)
            .ToArray();

        positions.Length.Should().Be(4);
        positions[0].Should().BeApproximately(20f, 0.1f);
        (positions[^1] > 120f).Should().BeTrue($"Expected textLength spacing to spread the glyph origins, but got final X={positions[^1]}.");
    }

    [Fact]
    public void retained_scene_graph_length_adjust_spacing_and_glyphs_uses_horizontal_scale_transform()
    {
        //Arrange
        const string lengthAdjustSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="200" height="200" viewBox="0 0 200 200">
              <text x="20" y="100" font-family="Noto Sans" font-size="48" textLength="150" lengthAdjust="spacingAndGlyphs">Text</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        SetTypefaceProviders(svg.Settings);
        svg.FromSvg(lengthAdjustSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var scaleMatrices = retainedModel!
            .FindCommands<SetMatrixCanvasCommand>()
            .Select(static cmd => cmd.DeltaMatrix)
            .Where(static matrix => matrix.ScaleX > 1.1f)
            .ToArray();

        scaleMatrices.Should().NotBeEmpty();
    }

    [Fact]
    public void text_references_can_be_disabled_for_browser_compatible_rendering()
    {
        //Arrange
        const string textRefSvg = """
            <svg xmlns="http://www.w3.org/2000/svg"
                 xmlns:xlink="http://www.w3.org/1999/xlink"
                 width="120"
                 height="40"
                 viewBox="0 0 120 40">
              <defs>
                <text id="text-source">Source Text</text>
              </defs>
              <text x="4" y="20" font-size="12">
                <tref xlink:href="#text-source" />
              </text>
            </svg>
            """;

        using var enabledSvg = new GfxSvg();
        enabledSvg.Settings.EnableTextReferences = true;
        enabledSvg.FromSvg(textRefSvg);

        using var disabledSvg = new GfxSvg();
        disabledSvg.Settings.EnableTextReferences = false;
        //Act
        disabledSvg.FromSvg(textRefSvg);

        //Assert
        enabledSvg.Model.Should().NotBeNull();
        disabledSvg.Model.Should().NotBeNull();
        (enabledSvg.Model!.FindCommands<DrawTextCanvasCommand>().Any() ||
            enabledSvg.Model.FindCommands<DrawTextBlobCanvasCommand>().Any()).Should().BeTrue("Expected tref content to render when text references are enabled.");
        disabledSvg.Model!.FindCommands<DrawTextCanvasCommand>().Should().NotContain(static cmd => !string.IsNullOrWhiteSpace(cmd.Text));
        disabledSvg.Model.FindCommands<DrawTextBlobCanvasCommand>().Where(static cmd => !string.IsNullOrWhiteSpace(cmd.TextBlob?.Text)).Should().BeEmpty();
    }

    [Fact]
    public void text_references_render_inline_referenced_content_between_sibling_text_runs()
    {
        //Arrange
        const string inlineTextRefSvg = """
            <svg xmlns="http://www.w3.org/2000/svg"
                 xmlns:xlink="http://www.w3.org/1999/xlink"
                 width="120"
                 height="40"
                 viewBox="0 0 120 40">
              <defs>
                <text id="text-source">Ref</text>
              </defs>
              <text x="4" y="20" font-size="12">A<tref xlink:href="#text-source" />B</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = false;
        svg.Settings.EnableTextReferences = true;
        svg.FromSvg(inlineTextRefSvg);

        //Act + Assert
        var retainedModel = svg.CreateRetainedSceneGraphModel();
        retainedModel.Should().NotBeNull();

        var renderedText = string.Concat(
            retainedModel!.FindCommands<DrawTextCanvasCommand>()
                .Select(static command => command.Text)
                .Concat(retainedModel.FindCommands<DrawTextBlobCanvasCommand>()
                    .Select(static command => command.TextBlob?.Text))
                .Where(static text => !string.IsNullOrEmpty(text)));

        renderedText.Should().Contain("ARefB");
    }

    [Fact]
    public void system_text_rendering_is_stable_when_svg_fonts_setting_changes()
    {
        //Arrange
        const string systemTextSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="240" height="100">
              <text x="10" y="24" font-size="18" font-family="sans-serif" font-weight="bold">Bold Text 20px</text>
              <text x="10" y="54" font-size="18" font-family="Times New Roman" font-variant="small-caps">ßa</text>
              <text x="10" y="84" font-size="18" font-family="Missing Family, serif">Fallback serif sample</text>
            </svg>
            """;

        using var disabledSvg = new GfxSvg();
        disabledSvg.Settings.EnableSvgFonts = false;
        disabledSvg.FromSvg(systemTextSvg);

        using var enabledSvg = new GfxSvg();
        enabledSvg.Settings.EnableSvgFonts = true;
        //Act + Assert
        enabledSvg.FromSvg(systemTextSvg);

        disabledSvg.Picture.Should().NotBeNull();
        enabledSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(disabledSvg, disabledSvg.Picture!, enabledSvg.Picture!);
    }

    [Fact]
    public void default_settings_render_svg_font_glyph_commands()
    {
        //Arrange
        const string svgFontGlyphSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="120" height="120" viewBox="0 0 120 120">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'DefaultFont';
                    src: url('#DefaultFontFace') format('svg');
                  }
                ]]></style>
                <font id="DefaultFontFace" horiz-adv-x="100">
                  <font-face font-family="DefaultFont" units-per-em="100" ascent="100" descent="0" />
                  <glyph unicode="A" horiz-adv-x="100" d="M10 0H30V100H10Z" />
                </font>
              </defs>
              <text x="10" y="110" fill="black" font-family="DefaultFont" font-size="100">A</text>
            </svg>
            """;

        using var defaultSvg = new GfxSvg();
        defaultSvg.FromSvg(svgFontGlyphSvg);

        using var enabledSvg = new GfxSvg();
        enabledSvg.Settings.EnableSvgFonts = true;
        enabledSvg.FromSvg(svgFontGlyphSvg);

        using var disabledSvg = new GfxSvg();
        disabledSvg.Settings.EnableSvgFonts = false;
        //Act + Assert
        disabledSvg.FromSvg(svgFontGlyphSvg);

        defaultSvg.Model.Should().NotBeNull();
        enabledSvg.Model.Should().NotBeNull();
        disabledSvg.Model.Should().NotBeNull();
        defaultSvg.Picture.Should().NotBeNull();
        enabledSvg.Picture.Should().NotBeNull();

        AssertPicturesEqual(defaultSvg, defaultSvg.Picture!, enabledSvg.Picture!);
        defaultSvg.Model!.FindCommands<DrawPathCanvasCommand>().Should().NotBeEmpty();
        defaultSvg.Model.FindCommands<DrawTextCanvasCommand>().Should().BeEmpty();
        defaultSvg.Model.FindCommands<DrawTextBlobCanvasCommand>().Should().BeEmpty();
        disabledSvg.Model!.FindCommands<DrawPathCanvasCommand>().Should().BeEmpty();
    }

    [Fact]
    public void retained_scene_graph_uses_arabic_joining_types_for_svg_font_arabic_forms()
    {
        //Arrange
        const string arabicFormSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="320" height="260" viewBox="0 0 320 260">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'TestArabic';
                    src: url('#TestArabicFont') format('svg');
                  }
                ]]></style>
                <font id="TestArabicFont" horiz-adv-x="100">
                  <font-face font-family="TestArabic" units-per-em="100" ascent="100" descent="0" />
                  <missing-glyph horiz-adv-x="100" />
                  <glyph unicode="ب" arabic-form="isolated" d="M0 0H20V100H0Z" />
                  <glyph unicode="ب" arabic-form="initial" d="M25 0H45V100H25Z" />
                  <glyph unicode="ب" arabic-form="medial" d="M50 0H70V100H50Z" />
                  <glyph unicode="ب" arabic-form="terminal" d="M75 0H95V100H75Z" />
                  <glyph unicode="ا" horiz-adv-x="100" d="M40 0H60V100H40Z" />
                  <glyph unicode="،" horiz-adv-x="100" d="M40 0H60V100H40Z" />
                </font>
              </defs>
              <g fill="black" font-family="TestArabic" font-size="100">
                <text x="10" y="110">ب،ب</text>
                <text x="10" y="240">باب</text>
              </g>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = true;
        //Act + Assert
        svg.FromSvg(arabicFormSvg);

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var punctuationLeft = bitmap.GetPixel(15, 60);
        var punctuationLeftInitialBand = bitmap.GetPixel(40, 60);
        var punctuationRight = bitmap.GetPixel(215, 60);
        var punctuationRightTerminalBand = bitmap.GetPixel(290, 60);
        var rightJoiningInitial = bitmap.GetPixel(40, 190);
        var rightJoiningFinal = bitmap.GetPixel(215, 190);
        var rightJoiningFinalTerminalBand = bitmap.GetPixel(290, 190);

        (punctuationLeft.Alpha > 0).Should().BeTrue($"Expected punctuation-broken run to use the isolated form on the first glyph, but was {punctuationLeft}.");
        ((int)punctuationLeftInitialBand.Alpha).Should().Be(0);
        (punctuationRight.Alpha > 0).Should().BeTrue($"Expected punctuation-broken run to keep the trailing glyph isolated, but was {punctuationRight}.");
        ((int)punctuationRightTerminalBand.Alpha).Should().Be(0);
        (rightJoiningInitial.Alpha > 0).Should().BeTrue($"Expected the leading beh before alef to use the initial form, but was {rightJoiningInitial}.");
        (rightJoiningFinal.Alpha > 0).Should().BeTrue($"Expected the trailing beh after alef to remain isolated, but was {rightJoiningFinal}.");
        ((int)rightJoiningFinalTerminalBand.Alpha).Should().Be(0);
    }

    [Fact]
    public void retained_scene_graph_prefers_longest_svg_font_unicode_match()
    {
        //Arrange
        const string ligatureSvg = """
            <svg xmlns="http://www.w3.org/2000/svg" width="220" height="140" viewBox="0 0 220 140">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'LigatureFont';
                    src: url('#LigatureFont') format('svg');
                  }
                ]]></style>
                <font id="LigatureFont" horiz-adv-x="100">
                  <font-face font-family="LigatureFont" units-per-em="100" ascent="100" descent="0" />
                  <missing-glyph horiz-adv-x="100" />
                  <glyph unicode="ff" horiz-adv-x="100" d="M0 0H20V100H0Z" />
                  <glyph unicode="ffi" horiz-adv-x="100" d="M40 0H60V100H40Z" />
                  <glyph unicode="i" horiz-adv-x="100" d="M80 0H100V100H80Z" />
                </font>
              </defs>
              <text x="10" y="110" fill="black" font-family="LigatureFont" font-size="100">ffi</text>
            </svg>
            """;

        using var svg = new GfxSvg();
        svg.Settings.EnableSvgFonts = true;
        //Act + Assert
        svg.FromSvg(ligatureSvg);

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var ligaturePixel = bitmap.GetPixel(55, 60);
        var shorterPrefixPixel = bitmap.GetPixel(15, 60);
        var trailingGlyphPixel = bitmap.GetPixel(195, 60);

        (ligaturePixel.Alpha > 0).Should().BeTrue($"Expected the longest ffi ligature glyph to render, but was {ligaturePixel}.");
        ((int)shorterPrefixPixel.Alpha).Should().Be(0);
        ((int)trailingGlyphPixel.Alpha).Should().Be(0);
    }

    [Fact]
    public void svg_font_layout_allows_mixed_unicode_range_runs_with_per_glyph_fallback()
    {
        //Arrange
        const string actualSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="240" height="140" viewBox="0 0 240 140">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'MixedRange';
                    src: url('#MixedRangeFont') format('svg');
                  }
                ]]></style>
                <font id="MixedRangeFont" horiz-adv-x="100">
                  <font-face font-family="MixedRange" units-per-em="100" ascent="100" descent="0" unicode-range="U+0041" />
                  <glyph unicode="A" horiz-adv-x="100" d="M0 0H20V100H0Z" />
                  <glyph unicode="Ω" horiz-adv-x="100" d="M70 10H90V30H70Z" />
                </font>
              </defs>
              <text x="10" y="110" fill="black" font-family="MixedRange, serif" font-size="100">AΩ</text>
            </svg>
            """;

        const string expectedSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="240" height="140" viewBox="0 0 240 140">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'MixedRange';
                    src: url('#MixedRangeFont') format('svg');
                  }
                ]]></style>
                <font id="MixedRangeFont" horiz-adv-x="100">
                  <font-face font-family="MixedRange" units-per-em="100" ascent="100" descent="0" unicode-range="U+0041" />
                  <glyph unicode="A" horiz-adv-x="100" d="M0 0H20V100H0Z" />
                </font>
              </defs>
              <text x="10" y="110" fill="black" font-family="MixedRange, serif" font-size="100">AΩ</text>
            </svg>
            """;

        using var actualSvg = new GfxSvg();
        actualSvg.Settings.EnableSvgFonts = true;
        actualSvg.FromSvg(actualSvgMarkup);

        using var expectedSvg = new GfxSvg();
        expectedSvg.Settings.EnableSvgFonts = true;
        //Act + Assert
        expectedSvg.FromSvg(expectedSvgMarkup);

        actualSvg.Picture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, actualSvg.Picture!);
    }

    [Fact]
    public void svg_font_layout_prefers_system_fallback_over_missing_glyph_when_svg_font_has_no_glyphs()
    {
        //Arrange
        const string actualSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="360" height="120" viewBox="0 0 360 120">
              <defs>
                <style type="text/css"><![CDATA[
                  @font-face {
                    font-family: 'MissingInAction';
                    src: url('#MissingInActionFont') format('svg');
                  }
                ]]></style>
                <font id="MissingInActionFont" horiz-adv-x="100">
                  <font-face font-family="MissingInAction" units-per-em="100" ascent="100" descent="0" />
                  <missing-glyph d="M10,30h20v20h-20z" />
                </font>
              </defs>
              <g fill="black" font-family="MissingInAction, sans-serif" font-size="24">
                <text x="10" y="40">Polish: Mogę jeść szkło.</text>
                <text x="10" y="80">Hebrew: אני יכול.</text>
              </g>
            </svg>
            """;

        const string expectedSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg" width="360" height="120" viewBox="0 0 360 120">
              <g fill="black" font-family="sans-serif" font-size="24">
                <text x="10" y="40">Polish: Mogę jeść szkło.</text>
                <text x="10" y="80">Hebrew: אני יכול.</text>
              </g>
            </svg>
            """;

        using var actualSvg = new GfxSvg();
        actualSvg.Settings.EnableSvgFonts = true;
        actualSvg.FromSvg(actualSvgMarkup);

        using var expectedSvg = new GfxSvg();
        expectedSvg.Settings.EnableSvgFonts = true;
        //Act + Assert
        expectedSvg.FromSvg(expectedSvgMarkup);

        actualSvg.Picture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, actualSvg.Picture!);
    }

    [Fact]
    public void link_pseudo_class_styles_anchor_glyphs_inside_mixed_text_runs()
    {
        //Arrange
        const string actualSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg"
                 xmlns:xlink="http://www.w3.org/1999/xlink"
                 width="220"
                 height="80"
                 viewBox="0 0 220 80">
              <style>a:link { fill: red; }</style>
              <text x="10" y="48" fill="black" font-family="sans-serif" font-size="24">pre <a xlink:href="#target">link</a> post</text>
            </svg>
            """;

        const string expectedSvgMarkup = """
            <svg xmlns="http://www.w3.org/2000/svg"
                 width="220"
                 height="80"
                 viewBox="0 0 220 80">
              <text x="10" y="48" fill="black" font-family="sans-serif" font-size="24">pre <tspan fill="red">link</tspan> post</text>
            </svg>
            """;

        using var actualSvg = new GfxSvg();
        actualSvg.FromSvg(actualSvgMarkup);

        using var expectedSvg = new GfxSvg();
        //Act + Assert
        expectedSvg.FromSvg(expectedSvgMarkup);

        actualSvg.Picture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, actualSvg.Picture!);
    }

    [Fact]
    public void retained_scene_graph_resolves_retained_mask_payloads_for_direct_nodes()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(MaskedSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "masked-target", SvgSceneCompilationStrategy.DirectRetained);
        scene.TryGetNodeById("masked-target", out var maskedNode).Should().BeTrue();
        maskedNode.Should().NotBeNull();
        maskedNode!.MaskNode.Should().NotBeNull();
        maskedNode.MaskPaint.Should().NotBeNull();
        maskedNode.MaskDstIn.Should().NotBeNull();
    }

    [Fact]
    public void retained_scene_graph_resolves_retained_filter_payloads_for_direct_nodes()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(FilteredSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "filtered-target", SvgSceneCompilationStrategy.DirectRetained);
        scene.TryGetNodeById("filtered-target", out var filteredNode).Should().BeTrue();
        filteredNode.Should().NotBeNull();
        filteredNode!.Filter.Should().NotBeNull();
    }

    [Fact]
    public void retained_scene_graph_resolves_retained_filter_payloads_for_fe_image_documents()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(FilteredImageSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "filtered-image-target", SvgSceneCompilationStrategy.DirectRetained);
        scene.TryGetNodeById("filtered-image-target", out var filteredNode).Should().BeTrue();
        filteredNode.Should().NotBeNull();
        filteredNode!.Filter.Should().NotBeNull();
    }

    [Fact]
    public void retained_scene_graph_assigns_retained_resource_keys_for_clip_mask_and_filter()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ClippedMaskedAndFilteredSvg);

        //Act
        var scene = svg.RetainedSceneGraph;
        //Assert
        scene.Should().NotBeNull();

        scene!.TryGetNodeById("clipped-target", out var clippedNode).Should().BeTrue();
        scene.TryGetNodeById("masked-target", out var maskedNode).Should().BeTrue();
        scene.TryGetNodeById("filtered-target", out var filteredNode).Should().BeTrue();

        string.IsNullOrWhiteSpace(clippedNode!.ClipResourceKey).Should().BeFalse();
        string.IsNullOrWhiteSpace(maskedNode!.MaskResourceKey).Should().BeFalse();
        string.IsNullOrWhiteSpace(filteredNode!.FilterResourceKey).Should().BeFalse();

        scene.ResourcesById.Values.Should().Contain(static resource => resource.Id == "clip-a");
        scene.ResourcesById.Values.Should().Contain(static resource => resource.Id == "mask-a");
        scene.ResourcesById.Values.Should().Contain(static resource => resource.Id == "filter-a");
    }

    [Fact]
    public void retained_scene_graph_resolves_retained_clip_payloads_for_direct_nodes()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ClippedMaskedAndFilteredSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "clipped-target", SvgSceneCompilationStrategy.DirectRetained);
        scene.TryGetNodeById("clipped-target", out var clippedNode).Should().BeTrue();
        clippedNode.Should().NotBeNull();
        clippedNode!.ClipPath.Should().NotBeNull();
        clippedNode.ClipResourceKey.Should().NotBeNull();
    }

    [Fact]
    public void retained_scene_graph_assigns_retained_visual_interaction_and_background_state()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(VisualStateSvg);

        //Act
        var scene = svg.RetainedSceneGraph;
        //Assert
        scene.Should().NotBeNull();

        scene!.TryGetNodeById("interactive-target", out var interactiveNode).Should().BeTrue();
        scene.TryGetNodeById("hidden-target", out var hiddenNode).Should().BeTrue();
        scene.TryGetNodeById("background-root", out var backgroundNode).Should().BeTrue();

        interactiveNode!.PointerEvents.Should().Be(SvgPointerEvents.Stroke);
        interactiveNode.Cursor.Should().Be("crosshair");
        hiddenNode!.IsDisplayNone.Should().BeTrue();
        hiddenNode.IsVisible.Should().BeFalse();
        backgroundNode!.CreatesBackgroundLayer.Should().BeTrue();
        backgroundNode.BackgroundClip.Should().Be(GfxRect.Create(1, 2, 30, 10));
    }

    [Fact]
    public void retained_scene_graph_compiles_use_switch_and_image_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseSwitchAndImageSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        AssertCompilationStrategy(scene!, "use-target", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene, "switch-target", SvgSceneCompilationStrategy.DirectRetained);
        AssertCompilationStrategy(scene, "image-target", SvgSceneCompilationStrategy.DirectRetained);

        scene.TryGetNodeById("image-target", out var imageNode).Should().BeTrue();
        imageNode.Should().NotBeNull();
        imageNode!.Children.Should().ContainSingle();
        imageNode.Children[0].CompilationStrategy.Should().Be(SvgSceneCompilationStrategy.DirectRetained);
    }

    [Fact]
    public void retained_scene_graph_compiles_marker_children_with_direct_retained_strategy()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseAndMarkerSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        var markerNodes = scene!.Traverse()
            .Where(static node => node.Kind == SvgSceneNodeKind.Marker)
            .ToList();

        markerNodes.Should().NotBeEmpty();
        markerNodes.Should().AllSatisfy(static node => node.CompilationStrategy.Should().Be(SvgSceneCompilationStrategy.DirectRetained));
    }

    [Fact]
    public void retained_scene_graph_compiles_markers_from_hidden_marker_definitions()
    {
        //Arrange
        var path = TestPaths.Asset("Svg", "painting-marker-07-f.svg");

        using var svg = new GfxSvg();
        svg.Settings.StandaloneViewport = new CodeBrix.GraphicsCore.Skia.GfxRect(0f, 0f, 480f, 360f);
        svg.Load(path);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        var markerNodes = scene!.Traverse()
            .Where(static node => node.Kind == SvgSceneNodeKind.Marker)
            .ToList();

        markerNodes.Count.Should().Be(2);
        markerNodes.Should().AllSatisfy(static node =>
        {
            node.IsRenderable.Should().BeTrue();
            node.IsDisplayNone.Should().BeFalse();
            node.IsVisible.Should().BeTrue();
        });
    }

    [Fact]
    public void retained_scene_graph_compiles_hard_documents_without_drawable_bridge()
    {
        //Act + Assert
        using var maskedSvg = new GfxSvg();
        maskedSvg.FromSvg(MaskedSvg);

        using var filteredSvg = new GfxSvg();
        filteredSvg.FromSvg(FilteredImageSvg);

        using var richTextSvg = new GfxSvg();
        richTextSvg.FromSvg(RichTextSvg);

        using var complexSvg = new GfxSvg();
        complexSvg.FromSvg(MaskedRichTextSvg);

        AssertNoDrawableBridge(maskedSvg.RetainedSceneGraph);
        AssertNoDrawableBridge(filteredSvg.RetainedSceneGraph);
        AssertNoDrawableBridge(richTextSvg.RetainedSceneGraph);
        AssertNoDrawableBridge(complexSvg.RetainedSceneGraph);
    }

    [Fact]
    public void retained_scene_graph_compiles_non_rendering_containers_without_drawable_bridge()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NonRenderingContainerSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        AssertNoDrawableBridge(scene);

        scene!.TryGetNodeById("sym", out var symbolNode).Should().BeTrue();
        symbolNode.Should().NotBeNull();
        symbolNode!.Kind.Should().Be(SvgSceneNodeKind.Fragment);
        symbolNode.IsRenderable.Should().BeFalse();

        scene.TryGetNodeById("fo", out var foreignObjectNode).Should().BeTrue();
        foreignObjectNode.Should().NotBeNull();
        foreignObjectNode!.Kind.Should().Be(SvgSceneNodeKind.Container);
        foreignObjectNode.IsRenderable.Should().BeFalse();
    }

    [Theory]
    [InlineData("animate-elem-32-t.svg")]
    [InlineData("animate-elem-88-t.svg")]
    [InlineData("paths-dom-02-f.svg")]
    [InlineData("shapes-circle-02-t.svg")]
    [InlineData("shapes-ellipse-02-t.svg")]
    [InlineData("shapes-intro-01-t.svg")]
    [InlineData("shapes-rect-02-t.svg")]
    [InlineData("struct-dom-17-f.svg")]
    [InlineData("struct-dom-19-f.svg")]
    public void retained_scene_graph_compiles_selected_w3_c_documents_without_drawable_bridge(string fileName)
    {
        //Act + Assert
        var svgPath = GetW3CTestSvgPath(fileName);
        File.Exists(svgPath).Should().BeTrue();

        using var svg = new GfxSvg();
        using var _ = svg.Load(svgPath);

        AssertNoDrawableBridge(svg.RetainedSceneGraph);
    }

    [Fact]
    public void retained_scene_graph_compiles_w3_c_embedded_image_cycle_document_without_recursing()
    {
        //Act + Assert
        var svgPath = GetW3CTestSvgPath("struct-image-12-b.svg");
        File.Exists(svgPath).Should().BeTrue();

        using var svg = new GfxSvg();
        using var _ = svg.Load(svgPath);
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.RetainedSceneGraph.Should().NotBeNull();
        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertNoDrawableBridge(svg.RetainedSceneGraph);
    }

    [Fact]
    public void retained_scene_graph_compiles_resvg_self_recursive_mask_document_without_recursing()
    {
        //Act + Assert
        var svgPath = GetResvgSvgPath("e-mask-023.svg");
        File.Exists(svgPath).Should().BeTrue();

        using var svg = new GfxSvg();
        using var _ = svg.Load(svgPath);
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        scene!.TryGetNodeById("rect2", out var maskedNode).Should().BeTrue();
        maskedNode.Should().NotBeNull();
        maskedNode!.MaskNode.Should().NotBeNull();

        var recursiveMaskContentNode = maskedNode.MaskNode!.Children.Should().ContainSingle(static child => child.ElementId == "rect1").Which;
        recursiveMaskContentNode.MaskNode.Should().BeNull();
        AssertNoDrawableBridge(scene);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_inherited_group_markers()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(GroupMarkerSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_fe_image_filter_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(FilteredImageSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_renders_background_image_from_same_filtered_container()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(EnableBackgroundOnSameContainerSvg);

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var sourcePixel = bitmap.GetPixel(30, 100);
        var backgroundPixel = bitmap.GetPixel(130, 100);

        (sourcePixel.Alpha == 0).Should().BeTrue($"Expected source pixel to be transparent but was {sourcePixel} on {bitmap.Width}x{bitmap.Height} bitmap.");
        (backgroundPixel.Alpha == 0).Should().BeTrue($"Expected background pixel to be transparent but was {backgroundPixel} on {bitmap.Width}x{bitmap.Height} bitmap.");
        (sourcePixel == backgroundPixel).Should().BeTrue($"Expected source and background pixels to match transparent output but source was {sourcePixel} and background was {backgroundPixel}.");
    }

    [Fact]
    public void retained_scene_graph_suppresses_visuals_with_invalid_filter_output()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(InvalidFilterSvg);

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var framePixel = bitmap.GetPixel(40, 1);
        var filteredPixel = bitmap.GetPixel(40, 40);

        (framePixel.Alpha > 0).Should().BeTrue($"Expected frame pixel to remain visible but was {framePixel}.");
        ((int)filteredPixel.Alpha).Should().Be(0);
    }

    [Fact]
    public void retained_scene_graph_handles_conditional_attributes_with_chrome_compatible_behavior()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ConditionalReferenceSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        scene!.TryGetNodeById("feature-group", out var featureGroup).Should().BeTrue();
        scene.TryGetNodeById("extension-group", out var extensionGroup).Should().BeTrue();
        scene.TryGetNodeById("language-group", out var languageGroup).Should().BeTrue();
        featureGroup!.SuppressSubtreeRendering.Should().BeFalse();
        extensionGroup!.SuppressSubtreeRendering.Should().BeTrue();
        languageGroup!.SuppressSubtreeRendering.Should().BeTrue();

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var directFeaturePixel = bitmap.GetPixel(6, 6);
        ((int)bitmap.GetPixel(6, 22).Alpha).Should().Be(0);
        ((int)bitmap.GetPixel(6, 38).Alpha).Should().Be(0);

        var featurePixel = bitmap.GetPixel(22, 6);
        var extensionPixel = bitmap.GetPixel(22, 22);
        var languagePixel = bitmap.GetPixel(22, 38);

        (directFeaturePixel.Red > 200 && directFeaturePixel.Alpha > 0).Should().BeTrue($"Expected requiredFeatures rect to render but was {directFeaturePixel}.");
        (featurePixel.Red > 200 && featurePixel.Alpha > 0).Should().BeTrue($"Expected referenced feature rect to render but was {featurePixel}.");
        (extensionPixel.Green > 200 && extensionPixel.Alpha > 0).Should().BeTrue($"Expected referenced extension rect to render but was {extensionPixel}.");
        (languagePixel.Blue > 200 && languagePixel.Alpha > 0).Should().BeTrue($"Expected referenced language rect to render but was {languagePixel}.");
    }

    [Fact]
    public void retained_scene_graph_allows_visible_child_inside_hidden_group()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(VisibilityOverrideSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        scene!.TryGetNodeById("visible-group", out var visibleGroup).Should().BeTrue();
        visibleGroup!.SuppressSubtreeRendering.Should().BeFalse();

        svg.Picture.Should().NotBeNull();

        using var bitmap = ToBitmap(svg, svg.Picture!);

        var topLeftPixel = bitmap.GetPixel(110, 110);
        var bottomRightPixel = bitmap.GetPixel(220, 220);

        (topLeftPixel.Green > 200 && topLeftPixel.Alpha > 0).Should().BeTrue($"Expected top-left rect to stay green but was {topLeftPixel}.");
        (bottomRightPixel.Green > 200 && bottomRightPixel.Alpha > 0).Should().BeTrue($"Expected visible child override to render green but was {bottomRightPixel}.");
        (bottomRightPixel.Red < 50).Should().BeTrue($"Expected hidden parent red rect to be fully covered, but was {bottomRightPixel}.");
    }

    [Fact]
    public void retained_scene_graph_indexes_shared_use_targets_as_multiple_nodes()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SharedUseSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        var templateNodes = scene!.Traverse()
            .Where(static node => string.Equals(node.ElementId, "template", StringComparison.Ordinal))
            .ToList();

        (templateNodes.Count >= 2).Should().BeTrue();
        var addressKey = templateNodes.Select(static node => node.ElementAddressKey).Distinct().Should().ContainSingle().Which;
        addressKey.Should().NotBeNull();
        scene.TryGetNodes(addressKey!, out var indexedNodes).Should().BeTrue();
        indexedNodes.Count.Should().Be(templateNodes.Count);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_simple_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SimpleSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_use_and_marker_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseAndMarkerSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_use_switch_and_image_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseSwitchAndImageSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_rebuilds_after_animation_frame_update()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(AnimatedSvg);

        var initialScene = svg.RetainedSceneGraph;
        //Act + Assert
        using var initialRetainedPicture = svg.CreateRetainedSceneGraphPicture();

        initialScene.Should().NotBeNull();
        initialRetainedPicture.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        var updatedScene = svg.RetainedSceneGraph;
        using var updatedRetainedPicture = svg.CreateRetainedSceneGraphPicture();

        updatedScene.Should().NotBeNull();
        updatedRetainedPicture.Should().NotBeNull();
        updatedScene.Should().BeSameAs(initialScene);
        AssertPicturesEqual(svg, svg.Picture!, updatedRetainedPicture!);

        using var initialBitmap = ToBitmap(svg, initialRetainedPicture!);
        using var updatedBitmap = ToBitmap(svg, updatedRetainedPicture!);
        updatedBitmap.GetPixel(2, 2).Should().NotBe(initialBitmap.GetPixel(2, 2));
        updatedBitmap.GetPixel(12, 2).Should().NotBe(initialBitmap.GetPixel(12, 2));
    }

    [Fact]
    public void retained_scene_graph_apply_mutation_updates_use_dependents()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SharedUseSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        var sourceDocument = scene!.SourceDocument;
        sourceDocument.Should().NotBeNull();
        var template = sourceDocument.GetElementById("template").Should().BeOfType<SvgRectangle>().Which;
        template.Fill = new SvgColorServer(SvgColor.Purple);

        var result = scene.ApplyMutation(template, new[] { "fill" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 2).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_pattern_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(PatternSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_rich_text_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(RichTextSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_apply_mutation_updates_gradient_resource_dependents()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(GradientSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        var sourceDocument = scene!.SourceDocument;
        sourceDocument.Should().NotBeNull();
        scene.TryGetResourceById("grad", out var gradientResource).Should().BeTrue();
        gradientResource.Should().NotBeNull();

        var stopA = sourceDocument.GetElementById("stop-a").Should().BeOfType<SvgGradientStop>().Which;
        stopA.StopColor = new SvgColorServer(SvgColor.Blue);

        var result = scene.ApplyMutation(stopA, new[] { "stop-color" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 1).Should().BeTrue();
        (result.ResourceCount >= 1).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_apply_mutation_updates_pattern_resource_dependents()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(PatternSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();
        var sourceDocument = scene!.SourceDocument;
        sourceDocument.Should().NotBeNull();
        scene.TryGetResourceById("pat", out var patternResource).Should().BeTrue();
        patternResource.Should().NotBeNull();

        var patternDot = sourceDocument.GetElementById("pattern-dot").Should().BeOfType<SvgCircle>().Which;
        patternDot.Fill = new SvgColorServer(SvgColor.Crimson);

        var result = scene.ApplyMutation(patternDot, new[] { "fill" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 1).Should().BeTrue();
        (result.ResourceCount >= 1).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_tooling_apis_support_lookup_node_rendering_and_mutation()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(GradientSvg);

        svg.TryGetRetainedSceneNodeById("gradient-target", out var targetNode).Should().BeTrue();
        targetNode.Should().NotBeNull();
        string.IsNullOrWhiteSpace(targetNode!.ElementAddressKey).Should().BeFalse();
        svg.TryGetRetainedSceneNode(targetNode.ElementAddressKey!, out var targetNodeByAddress).Should().BeTrue();
        targetNodeByAddress.Should().BeSameAs(targetNode);

        svg.TryGetRetainedSceneResourceById("grad", out var gradientResource).Should().BeTrue();
        gradientResource.Should().NotBeNull();
        string.IsNullOrWhiteSpace(gradientResource!.AddressKey).Should().BeFalse();
        svg.TryGetRetainedSceneResource(gradientResource.AddressKey!, out var gradientResourceByAddress).Should().BeTrue();
        gradientResourceByAddress.Should().BeSameAs(gradientResource);

        using var targetPicture = svg.CreateRetainedSceneNodePicture(targetNode);
        targetPicture.Should().NotBeNull();

        var sourceDocument = svg.RetainedSceneGraph!.SourceDocument.Should().BeOfType<SvgDocument>().Which;
        var stopA = sourceDocument.GetElementById("stop-a").Should().BeOfType<SvgGradientStop>().Which;
        stopA.StopColor = new SvgColorServer(SvgColor.BlueViolet);

        var result = svg.ApplyRetainedSceneMutationById("stop-a", new[] { "stop-color" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 1).Should().BeTrue();
        (result.ResourceCount >= 1).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_apply_mutation_updates_mask_resource_dependents()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(MaskedSvg);

        var sourceDocument = svg.RetainedSceneGraph!.SourceDocument.Should().BeOfType<SvgDocument>().Which;
        var maskHole = sourceDocument.GetElementById("mask-hole").Should().BeOfType<SvgCircle>().Which;
        maskHole.Fill = new SvgColorServer(SvgColor.White);

        var result = svg.ApplyRetainedSceneMutationById("mask-hole", new[] { "fill" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 1).Should().BeTrue();
        (result.ResourceCount >= 1).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_apply_mutation_updates_filter_resource_dependents()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(FilteredSvg);

        var sourceDocument = svg.RetainedSceneGraph!.SourceDocument.Should().BeOfType<SvgDocument>().Which;
        var blur = sourceDocument.GetElementById("blur-node").Should().BeOfType<SvgGaussianBlur>().Which;
        blur.StdDeviation = new SvgNumberCollection { 2f };

        var result = svg.ApplyRetainedSceneMutationById("blur-node", new[] { "stdDeviation" });

        result.Succeeded.Should().BeTrue();
        (result.CompilationRootCount >= 1).Should().BeTrue();
        (result.ResourceCount >= 1).Should().BeTrue();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        using var expectedSvg = new GfxSvg();
        expectedSvg.FromSvgDocument((SvgDocument)sourceDocument.DeepCopy());

        retainedPicture.Should().NotBeNull();
        expectedSvg.Picture.Should().NotBeNull();
        AssertPicturesEqual(expectedSvg, expectedSvg.Picture!, retainedPicture!);
    }

    [Fact]
    public void create_retained_scene_graph_picture_matches_current_picture_for_masked_rich_text_document()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(MaskedRichTextSvg);

        //Act + Assert
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    [Fact]
    public void retained_scene_graph_tooling_apis_support_element_lookup_and_retained_node_hit_testing()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(
            "<svg width=\"80\" height=\"40\">" +
            "  <g id=\"layer-a\" data-layer=\"true\" data-name=\"Layer A\">" +
            "    <rect id=\"rect-a\" x=\"10\" y=\"8\" width=\"24\" height=\"12\" fill=\"red\" />" +
            "  </g>" +
            "</svg>");

        var layerElement = svg.SourceDocument!.GetElementById("layer-a").Should().BeOfType<SvgGroup>().Which;
        var rectElement = svg.SourceDocument!.GetElementById("rect-a").Should().BeOfType<SvgRectangle>().Which;

        svg.TryGetRetainedSceneNode(layerElement, out var layerNode).Should().BeTrue();
        svg.TryGetRetainedSceneNode(rectElement, out var rectNode).Should().BeTrue();
        layerNode!.ElementId.Should().Be("layer-a");
        rectNode!.ElementId.Should().Be("rect-a");

        using var retainedElementPicture = svg.CreateRetainedScenePicture(rectElement);
        retainedElementPicture.Should().NotBeNull();

        var hitNodes = svg.HitTestSceneNodes(new GfxPoint(16, 12)).ToList();
        hitNodes.Should().Contain(static node => node.ElementId == "rect-a");

        var topmostNode = svg.HitTestTopmostSceneNode(new GfxPoint(16, 12));
        topmostNode.Should().NotBeNull();
        topmostNode!.ElementId.Should().Be("rect-a");

        var canvasMatrix = GfxMatrix.CreateTranslation(4f, 3f);
        var transformedHitNodes = svg.HitTestSceneNodes(new GfxPoint(20, 15), canvasMatrix).ToList();
        transformedHitNodes.Should().Contain(static node => node.ElementId == "rect-a");

        var transformedTopmostNode = svg.HitTestTopmostSceneNode(new GfxPoint(20, 15), canvasMatrix);
        transformedTopmostNode.Should().NotBeNull();
        transformedTopmostNode!.ElementId.Should().Be("rect-a");
    }

    [Theory]
    [InlineData("text-tref-02-b.svg")]
    [InlineData("masking-path-13-f.svg")]
    [InlineData("filters-image-01-b.svg")]
    public void create_retained_scene_graph_picture_matches_current_picture_for_selected_w3_c_documents(string fileName)
    {
        //Act + Assert
        var svgPath = GetW3CTestSvgPath(fileName);
        File.Exists(svgPath).Should().BeTrue();

        using var svg = new GfxSvg();
        using var _ = svg.Load(svgPath);
        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();

        svg.Picture.Should().NotBeNull();
        retainedPicture.Should().NotBeNull();
        AssertPicturesEqual(svg, svg.Picture!, retainedPicture!);
    }

    private static void AssertCompilationStrategy(
        SvgSceneDocument scene,
        string elementId,
        SvgSceneCompilationStrategy expectedStrategy)
    {
        scene.TryGetNodeById(elementId, out var node).Should().BeTrue();
        node.Should().NotBeNull();
        node!.CompilationStrategy.Should().Be(expectedStrategy);
    }

    private static void AssertNoDrawableBridge(SvgSceneDocument scene)
    {
        scene.Should().NotBeNull();
        scene!.Traverse().Should().AllSatisfy(static node => node.CompilationStrategy.Should().Be(SvgSceneCompilationStrategy.DirectRetained));
    }

    private static void AssertPicturesEqual(GfxSvg svg, CodeBrix.GraphicsCore.Skia.GfxPicture expected, CodeBrix.GraphicsCore.Skia.GfxPicture actual)
    {
        using var expectedBitmap = ToBitmap(svg, expected);
        using var actualBitmap = ToBitmap(svg, actual);

        actualBitmap.Width.Should().Be(expectedBitmap.Width);
        actualBitmap.Height.Should().Be(expectedBitmap.Height);

        for (var y = 0; y < expectedBitmap.Height; y++)
        {
            for (var x = 0; x < expectedBitmap.Width; x++)
            {
                actualBitmap.GetPixel(x, y).Should().Be(expectedBitmap.GetPixel(x, y));
            }
        }
    }

    private static SkiaBitmap ToBitmap(GfxSvg svg, CodeBrix.GraphicsCore.Skia.GfxPicture picture)
    {
        var bitmap = picture.ToBitmap(
            SkiaColors.Transparent,
            1f,
            1f,
            SkiaColorType.Rgba8888,
            SkiaAlphaType.Unpremul,
            svg.Settings.Srgb);

        return bitmap.Should().BeOfType<SkiaBitmap>().Which;
    }

    private static string GetW3CTestSvgPath(string fileName)
    {
        return TestPaths.Asset("W3C", "svg", fileName);
    }

    private static string GetResvgSvgPath(string fileName)
    {
        return TestPaths.Asset("Svg", fileName);
    }

    private const string SimpleSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="24"
             viewBox="0 0 24 24">
          <g id="group">
            <rect id="target" x="2" y="2" width="8" height="8" fill="red" />
            <circle id="accent" cx="18" cy="6" r="4" fill="blue" />
          </g>
        </svg>
        """;

    private const string SharedUseSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="24"
             viewBox="0 0 40 24">
          <defs>
            <rect id="template" x="0" y="0" width="8" height="8" fill="green" />
          </defs>
          <use id="use-a" xlink:href="#template" x="2" y="2" />
          <use id="use-b" xlink:href="#template" x="18" y="10" />
        </svg>
        """;

    private const string PrimitiveShapesSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="80"
             height="40"
             viewBox="0 0 80 40">
          <path id="shape-path" d="M2,4 L14,4 L8,14 z" fill="#cc0000" />
          <rect id="shape-rect" x="18" y="2" width="12" height="12" fill="#008800" />
          <circle id="shape-circle" cx="40" cy="8" r="6" fill="#0044cc" />
          <ellipse id="shape-ellipse" cx="58" cy="8" rx="8" ry="5" fill="#ff8800" />
          <line id="shape-line" x1="4" y1="24" x2="20" y2="34" stroke="#6600aa" stroke-width="2" />
          <polyline id="shape-polyline" points="26,34 32,22 38,30 44,20" fill="none" stroke="#00aaaa" stroke-width="2" />
          <polygon id="shape-polygon" points="54,22 68,22 74,34 60,36" fill="#ffaa00" />
        </svg>
        """;

    private const string MaskedSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="24"
             viewBox="0 0 24 24">
          <defs>
            <mask id="alpha-mask">
              <rect x="0" y="0" width="24" height="24" fill="white" />
              <circle id="mask-hole" cx="12" cy="12" r="5" fill="black" />
            </mask>
          </defs>
          <rect id="masked-target" x="2" y="2" width="20" height="20" fill="red" mask="url(#alpha-mask)" />
        </svg>
        """;

    private const string FilteredSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="24"
             viewBox="0 0 24 24">
          <defs>
            <filter id="blur-filter" x="-25%" y="-25%" width="150%" height="150%">
              <feGaussianBlur id="blur-node" stdDeviation="1" />
            </filter>
          </defs>
          <rect id="filtered-target" x="4" y="4" width="16" height="16" fill="#3366cc" filter="url(#blur-filter)" />
        </svg>
        """;

    private static readonly string FilteredImageSvg = $"""
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="24"
             viewBox="0 0 24 24">
          <defs>
            <filter id="image-filter" x="0" y="0" width="100%" height="100%">
              <feImage href="data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(EmbeddedImageSvg))}" result="pattern" />
              <feBlend in="SourceGraphic" in2="pattern" mode="multiply" />
            </filter>
          </defs>
          <rect id="filtered-image-target" x="4" y="4" width="16" height="16" fill="#3366cc" filter="url(#image-filter)" />
        </svg>
        """;

    private const string EnableBackgroundOnSameContainerSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="200"
             height="200"
             viewBox="0 0 200 200">
          <filter id="filter1" filterUnits="userSpaceOnUse" x="0" y="0" width="200" height="200">
            <feOffset in="BackgroundImage" dx="100" />
          </filter>
          <g id="background-filter-root" enable-background="new" filter="url(#filter1)">
            <rect id="background-source" x="20" y="70" width="60" height="60" fill="green" />
          </g>
        </svg>
        """;

    private const string InvalidFilterSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="80"
             height="80"
             viewBox="0 0 80 80">
          <defs>
            <filter id="invalid-filter" color-interpolation-filters="sRGB">
              <feDiffuseLighting />
            </filter>
          </defs>
          <rect id="filtered" x="10" y="10" width="60" height="60" fill="red" filter="url(#invalid-filter)" />
          <rect id="frame" x="1" y="1" width="78" height="78" fill="none" stroke="black" />
        </svg>
        """;

    private const string ClippedMaskedAndFilteredSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="48"
             height="16"
             viewBox="0 0 48 16">
          <defs>
            <clipPath id="clip-a">
              <rect x="0" y="0" width="10" height="10" />
            </clipPath>
            <mask id="mask-a">
              <rect x="0" y="0" width="16" height="16" fill="white" />
            </mask>
            <filter id="filter-a" x="-25%" y="-25%" width="150%" height="150%">
              <feGaussianBlur stdDeviation="1" />
            </filter>
          </defs>
          <rect id="clipped-target" x="0" y="0" width="16" height="16" fill="#2244cc" clip-path="url(#clip-a)" />
          <rect id="masked-target" x="16" y="0" width="16" height="16" fill="#aa2244" mask="url(#mask-a)" />
          <rect id="filtered-target" x="32" y="0" width="12" height="12" fill="#22aa44" filter="url(#filter-a)" />
        </svg>
        """;

    private const string StructuralWrappersSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="48"
             height="48"
             viewBox="0 0 48 48">
          <g id="wrapper-group" transform="translate(2,2)">
            <a id="wrapper-anchor" href="https://example.com">
              <svg id="nested-fragment" x="4" y="4" width="18" height="18" viewBox="0 0 18 18">
                <rect id="nested-rect" x="0" y="0" width="10" height="10" fill="#3366cc" />
              </svg>
            </a>
          </g>
        </svg>
        """;

    private const string VisualStateSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <g id="background-root" enable-background="new 1 2 30 10">
            <rect id="interactive-target"
                  x="2"
                  y="2"
                  width="12"
                  height="12"
                  fill="red"
                  stroke="black"
                  stroke-width="2"
                  pointer-events="stroke"
                  cursor="crosshair" />
            <rect id="hidden-target"
                  x="18"
                  y="2"
                  width="12"
                  height="12"
                  fill="blue"
                  display="none"
                  visibility="hidden" />
          </g>
        </svg>
        """;

    private const string TextSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="64"
             height="24"
             viewBox="0 0 64 24">
          <text id="text-target" x="4" y="18" fill="#0055aa" font-size="16">Retained</text>
        </svg>
        """;

    private const string RichTextSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="96"
             height="36"
             viewBox="0 0 96 36">
          <defs>
            <path id="text-curve" d="M4,22 C20,8 36,8 52,22" />
            <text id="text-source">Source Text</text>
          </defs>
          <text id="text-rich-target" x="4" y="14" fill="#0055aa" font-size="10">
            <tspan>Retained </tspan>
            <tspan fill="#aa3300">Scene</tspan>
          </text>
          <text id="text-path-target" fill="#228833" font-size="7">
            <textPath xlink:href="#text-curve" startOffset="3">Curved Text</textPath>
          </text>
          <text id="text-ref-target" x="4" y="31" fill="#663399" font-size="8">
            <tref xlink:href="#text-source" />
          </text>
        </svg>
        """;

    private static readonly string UseSwitchAndImageSvg = $"""
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="72"
             height="28"
             viewBox="0 0 72 28">
          <defs>
            <rect id="use-template" x="0" y="0" width="10" height="10" fill="#00aa55" />
          </defs>
          <use id="use-target" xlink:href="#use-template" x="4" y="4" />
          <switch id="switch-target" transform="translate(22,4)">
            <rect id="switch-selected" x="0" y="0" width="12" height="10" fill="#aa3300" />
            <rect id="switch-fallback" x="0" y="0" width="12" height="10" fill="#000000" requiredFeatures="http://example.invalid/unsupported-feature" />
          </switch>
          <image id="image-target"
                 x="44"
                 y="2"
                 width="20"
                 height="20"
                 href="data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(EmbeddedImageSvg))}" />
        </svg>
        """;

    private const string EmbeddedImageSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="10" height="10" viewBox="0 0 10 10">
          <rect x="0" y="0" width="10" height="10" fill="#2244cc" />
          <circle cx="5" cy="5" r="3" fill="#ffcc00" />
        </svg>
        """;

    private const string UseAndMarkerSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="48"
             height="24"
             viewBox="0 0 48 24">
          <defs>
            <marker id="arrow" markerWidth="6" markerHeight="6" refX="5" refY="3" orient="auto" markerUnits="strokeWidth">
              <path d="M0,0 L6,3 L0,6 z" fill="#ff00ff" />
            </marker>
            <path id="segment" d="M0,0 L14,0" stroke="#0055aa" stroke-width="2" marker-end="url(#arrow)" fill="none" />
          </defs>
          <use id="segment-a" xlink:href="#segment" x="4" y="8" />
          <use id="segment-b" xlink:href="#segment" x="24" y="16" />
        </svg>
        """;

    private const string GroupMarkerSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="48"
             height="24"
             viewBox="0 0 48 24">
          <defs>
            <marker id="arrow" markerWidth="6" markerHeight="6" refX="5" refY="3" orient="auto" markerUnits="strokeWidth">
              <path d="M0,0 L6,3 L0,6 z" fill="#ff00ff" />
            </marker>
          </defs>
          <g id="marker-group" marker-end="url(#arrow)">
            <path id="marker-line" d="M4,12 L28,12" stroke="#0055aa" stroke-width="2" fill="none" />
          </g>
        </svg>
        """;

    private const string NonRenderingContainerSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <defs>
            <linearGradient id="grad">
              <stop offset="0%" stop-color="red" />
            </linearGradient>
          </defs>
          <symbol id="sym" viewBox="0 0 10 10">
            <rect id="symbol-rect" x="0" y="0" width="10" height="10" fill="url(#grad)" />
          </symbol>
          <foreignObject id="fo" x="0" y="0" width="10" height="10" />
          <use id="instance" xlink:href="#sym" x="10" y="0" />
        </svg>
        """;

    private const string ConditionalReferenceSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="48"
             viewBox="0 0 40 48">
          <g id="feature-group" requiredFeatures="http://example.invalid/unsupported-feature">
            <rect id="feature-rect" x="0" y="0" width="12" height="12" fill="#ff0000" />
          </g>
          <use id="feature-use" xlink:href="#feature-rect" x="16" y="0" />
          <g id="extension-group" requiredExtensions="http://example.invalid/unsupported-extension">
            <rect id="extension-rect" x="0" y="16" width="12" height="12" fill="#00ff00" />
          </g>
          <use id="extension-use" xlink:href="#extension-rect" x="16" y="0" />
          <g id="language-group" systemLanguage="invalid-language-tag">
            <rect id="language-rect" x="0" y="32" width="12" height="12" fill="#0000ff" />
          </g>
          <use id="language-use" xlink:href="#language-rect" x="16" y="0" />
        </svg>
        """;

    private const string VisibilityOverrideSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="320"
             height="320"
             viewBox="0 0 320 320">
          <rect x="96" y="96" width="96" height="96" fill="lime" />
          <g visibility="hidden">
            <rect x="96" y="96" width="96" height="96" fill="red" />
          </g>
          <rect x="196.5" y="196.5" width="95" height="95" fill="red" />
          <g id="visible-group" visibility="hidden">
            <rect x="196" y="196" width="96" height="96" fill="lime" visibility="visible" />
          </g>
        </svg>
        """;

    private const string AnimatedSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="10"
             viewBox="0 0 24 10">
          <rect id="moving" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string GradientSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="24"
             height="24"
             viewBox="0 0 24 24">
          <defs>
            <linearGradient id="grad" x1="0%" y1="0%" x2="100%" y2="0%">
              <stop id="stop-a" offset="0%" stop-color="red" />
              <stop id="stop-b" offset="100%" stop-color="green" />
            </linearGradient>
          </defs>
          <rect id="gradient-target" x="2" y="2" width="20" height="20" fill="url(#grad)" />
        </svg>
        """;

    private const string PatternSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="28"
             height="28"
             viewBox="0 0 28 28">
          <defs>
            <pattern id="pat" x="0" y="0" width="8" height="8" patternUnits="userSpaceOnUse">
              <rect id="pattern-bg" x="0" y="0" width="8" height="8" fill="#ffeeaa" />
              <circle id="pattern-dot" cx="4" cy="4" r="2" fill="#2255aa" />
            </pattern>
          </defs>
          <rect id="pattern-target" x="2" y="2" width="24" height="24" fill="url(#pat)" />
        </svg>
        """;

    private const string MaskedRichTextSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="120"
             height="48"
             viewBox="0 0 120 48">
          <defs>
            <path id="complex-curve" d="M10,28 C30,8 50,8 70,28" />
            <mask id="text-mask">
              <rect x="0" y="0" width="120" height="48" fill="black" />
              <text x="8" y="18" fill="white" font-size="12">
                <tspan>Mask </tspan>
                <tspan>Text</tspan>
              </text>
              <text fill="white" font-size="8">
                <textPath xlink:href="#complex-curve">Path</textPath>
              </text>
            </mask>
          </defs>
          <g id="complex-target" mask="url(#text-mask)">
            <rect x="4" y="4" width="80" height="32" fill="#2255aa" />
            <text id="complex-text" x="8" y="18" fill="#ffeeaa" font-size="12">
              <tspan>Retained </tspan>
              <tspan fill="#ff8833">Mask</tspan>
            </text>
            <text id="complex-path-text" fill="#ffffff" font-size="8">
              <textPath xlink:href="#complex-curve">Scene Graph</textPath>
            </text>
          </g>
        </svg>
        """;
}
