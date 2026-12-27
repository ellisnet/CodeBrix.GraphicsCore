using System;
using System.Reflection;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Transforms;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class GfxSvgNativeCompositionTests
{
    [Fact]
    public void try_create_native_composition_scene_preserves_top_level_order_and_extracts_visual_state()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act
        svg.FromSvg(NativeCompositionSceneSvg);

        //Assert
        svg.HasAnimations.Should().BeTrue();
        svg.SupportsNativeComposition.Should().BeTrue();
        svg.TryCreateNativeCompositionScene(out var scene).Should().BeTrue();
        scene.Should().NotBeNull();

        scene!.Layers.Should().SatisfyRespectively(
            staticLayer =>
            {
                staticLayer.DocumentChildIndex.Should().Be(0);
                staticLayer.IsAnimated.Should().BeFalse();
                staticLayer.IsVisible.Should().BeTrue();
                staticLayer.Picture.Should().NotBeNull();
            },
            animatedLayer =>
            {
                animatedLayer.DocumentChildIndex.Should().Be(1);
                animatedLayer.IsAnimated.Should().BeTrue();
                animatedLayer.IsVisible.Should().BeTrue();
                animatedLayer.Picture.Should().NotBeNull();
                animatedLayer.Offset.X.Should().BeApproximately(4f, 0.001f);
                animatedLayer.Offset.Y.Should().BeApproximately(6f, 0.001f);
                animatedLayer.Size.Width.Should().BeApproximately(10f, 0.001f);
                animatedLayer.Size.Height.Should().BeApproximately(20f, 0.001f);
                animatedLayer.Opacity.Should().BeApproximately(0.5f, 0.001f);
            });
    }

    [Fact]
    public void try_create_native_composition_frame_returns_animated_layers_only()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(NativeCompositionFrameSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        svg.TryCreateNativeCompositionFrame(out var frame).Should().BeTrue();
        frame.Should().NotBeNull();
        var animatedLayer = frame!.Layers.Should().ContainSingle().Which;
        animatedLayer.DocumentChildIndex.Should().Be(0);
        animatedLayer.IsAnimated.Should().BeTrue();
        animatedLayer.IsVisible.Should().BeTrue();
        animatedLayer.Picture.Should().NotBeNull();
        animatedLayer.Offset.X.Should().BeApproximately(12f, 0.001f);
        animatedLayer.Offset.Y.Should().BeApproximately(8f, 0.001f);
        animatedLayer.Size.Width.Should().BeApproximately(10f, 0.001f);
        animatedLayer.Size.Height.Should().BeApproximately(10f, 0.001f);
    }

    [Fact]
    public void try_create_native_composition_frame_reuses_cached_source_scene_across_frames()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(NativeCompositionSceneSvg);

        svg.TryCreateNativeCompositionScene(out _).Should().BeTrue();

        var sourceScene = GetPrivateField<SvgSceneDocument>(svg, "_nativeCompositionSourceScene");
        var animatedChildIndexes = GetPrivateField<int[]>(svg, "_nativeCompositionAnimatedChildIndexes");
        var animatedTargetKeys = GetPrivateField<string[]>(svg, "_nativeCompositionAnimatedTargetKeys");

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        svg.TryCreateNativeCompositionFrame(out _).Should().BeTrue();

        GetPrivateField<SvgSceneDocument>(svg, "_nativeCompositionSourceScene").Should().BeSameAs(sourceScene);
        GetPrivateField<int[]>(svg, "_nativeCompositionAnimatedChildIndexes").Should().BeSameAs(animatedChildIndexes);
        GetPrivateField<string[]>(svg, "_nativeCompositionAnimatedTargetKeys").Should().BeSameAs(animatedTargetKeys);
    }

    [Fact]
    public void try_create_native_composition_scene_uses_transformed_descendant_bounds()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act
        svg.FromSvg(NativeCompositionTransformedDescendantSvg);

        //Assert
        svg.HasAnimations.Should().BeTrue();
        svg.SupportsNativeComposition.Should().BeTrue();
        svg.TryCreateNativeCompositionScene(out var scene).Should().BeTrue();
        scene.Should().NotBeNull();

        var animatedLayer = scene!.Layers.Should().ContainSingle().Which;
        animatedLayer.DocumentChildIndex.Should().Be(0);
        animatedLayer.IsAnimated.Should().BeTrue();
        animatedLayer.IsVisible.Should().BeTrue();
        animatedLayer.Picture.Should().NotBeNull();
        animatedLayer.Offset.X.Should().BeApproximately(0f, 0.001f);
        animatedLayer.Offset.Y.Should().BeApproximately(0f, 0.001f);
        animatedLayer.Size.Width.Should().BeApproximately(50f, 0.001f);
        animatedLayer.Size.Height.Should().BeApproximately(10f, 0.001f);
    }

    [Fact]
    public void supports_native_composition_supports_defs_backed_animated_use_targets()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(DefsBackedUseAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.SupportsNativeComposition.Should().BeTrue();
        svg.TryCreateNativeCompositionScene(out var scene).Should().BeTrue();
        scene.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        svg.TryCreateNativeCompositionFrame(out var frame).Should().BeTrue();
        frame.Should().NotBeNull();
        var animatedLayer = frame!.Layers.Should().ContainSingle().Which;
        animatedLayer.DocumentChildIndex.Should().Be(1);
        animatedLayer.IsAnimated.Should().BeTrue();
        animatedLayer.IsVisible.Should().BeTrue();
        animatedLayer.Picture.Should().NotBeNull();
    }

    [Fact]
    public void try_create_native_composition_scene_uses_retained_scene_state_not_live_dom_mutation()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NativeCompositionSceneSvg);

        //Act + Assert
        var retainedScene = svg.RetainedSceneGraph;
        retainedScene.Should().NotBeNull();

        var sourceDocument = retainedScene!.SourceDocument;
        sourceDocument.Should().NotBeNull();

        var animated = sourceDocument.GetElementById("animated").Should().BeOfType<SvgRectangle>().Which;
        animated.Opacity = 0.9f;
        animated.Transforms = new SvgTransformCollection
        {
            new SvgTranslate(20, 30)
        };

        svg.TryCreateNativeCompositionScene(out var scene).Should().BeTrue();
        scene.Should().NotBeNull();

        var animatedLayer = scene!.Layers[1];
        animatedLayer.Offset.X.Should().BeApproximately(4f, 0.001f);
        animatedLayer.Offset.Y.Should().BeApproximately(6f, 0.001f);
        animatedLayer.Opacity.Should().BeApproximately(0.5f, 0.001f);
    }

    [Fact]
    public void try_create_native_composition_scene_preserves_descendant_opacity_layers_when_root_opacity_is_extracted()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(NativeCompositionNestedOpacitySvg);

        svg.HasAnimations.Should().BeTrue();
        svg.SupportsNativeComposition.Should().BeTrue();
        svg.TryCreateNativeCompositionScene(out var scene).Should().BeTrue();
        scene.Should().NotBeNull();

        var animatedLayer = scene!.Layers.Should().ContainSingle().Which;
        animatedLayer.Opacity.Should().BeApproximately(0.5f, 0.001f);
        animatedLayer.Picture.Should().NotBeNull();

        using var renderedPicture = svg.SkiaModel.ToGfxPicture(animatedLayer.Picture!);
        renderedPicture.Should().NotBeNull();

        using var surface = CodeBrix.GraphicsCore.Skia.GfxSurface.Create(new CodeBrix.GraphicsCore.Skia.GfxImageInfo(40, 30));
        surface.Should().NotBeNull();

        surface!.Canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.Transparent);
        surface.Canvas.DrawPicture(renderedPicture);

        using var image = surface.Snapshot();
        using var bitmap = CodeBrix.GraphicsCore.Skia.GfxBitmap.FromImage(image);
        var pixel = bitmap.GetPixel(6, 12);
        pixel.Alpha.Should().BeInRange((byte)120, (byte)136);
    }

    private const string NativeCompositionSceneSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="30">
          <rect id="static" x="0" y="0" width="4" height="4" fill="red" />
          <rect id="animated" x="1" y="2" width="10" height="20" fill="blue" opacity="0.5" transform="translate(3,4)">
            <animate attributeName="x" from="1" to="11" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string NativeCompositionNestedOpacitySvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="30">
          <g id="animated-root" opacity="0.5">
            <rect id="child" x="1" y="2" width="10" height="20" fill="blue" opacity="0.5">
              <animate attributeName="x" from="1" to="11" dur="2s" fill="freeze" />
            </rect>
          </g>
        </svg>
        """;

    private const string NativeCompositionFrameSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="30">
          <rect id="animated" x="2" y="3" width="10" height="10" fill="blue">
            <animateTransform attributeName="transform" type="translate" from="0 0" to="10 5" dur="1s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string NativeCompositionTransformedDescendantSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="50">
          <g id="animated-root">
            <rect x="0" y="0" width="10" height="10" fill="red">
              <animate attributeName="width" from="10" to="12" dur="1s" fill="freeze" />
            </rect>
            <g transform="translate(40,0)">
              <rect x="0" y="0" width="10" height="10" fill="blue" />
            </g>
          </g>
        </svg>
        """;

    private const string DefsBackedUseAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <defs>
            <rect id="template" x="0" y="0" width="8" height="8" fill="red">
              <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
            </rect>
          </defs>
          <use id="instance" xlink:href="#template" />
        </svg>
        """;

    private static T GetPrivateField<T>(object instance, string fieldName)
    {
        var field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.Should().NotBeNull();
        return field!.GetValue(instance).Should().BeOfType<T>().Which;
    }
}
