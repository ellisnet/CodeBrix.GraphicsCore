using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Transforms;
using SilverAssertions;
using Xunit;
using SkiaAlphaType = CodeBrix.GraphicsCore.Skia.GfxAlphaType;
using SkiaBitmap = CodeBrix.GraphicsCore.Skia.GfxBitmap;
using SkiaColors = CodeBrix.GraphicsCore.Skia.GfxColors;
using SkiaColorType = CodeBrix.GraphicsCore.Skia.GfxColorType;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgAnimationControllerTests
{
    [Fact]
    public void create_animated_document_applies_core_animation_types()
    {
        //Act + Assert
        var document = SvgService.FromSvg(AnimationRuntimeSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        controller.HasAnimations.Should().BeTrue();

        var frameChangedCount = 0;
        controller.FrameChanged += (_, args) =>
        {
            frameChangedCount++;
            args.Time.Should().Be(TimeSpan.FromSeconds(1));
        };

        controller.Clock.Seek(TimeSpan.FromSeconds(1));
        frameChangedCount.Should().Be(1);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));

        var move = animated.GetElementById<SvgRectangle>("move");
        move.Should().NotBeNull();
        move!.X.Value.Should().BeApproximately(10f, 0.001f);

        var color = animated.GetElementById<SvgRectangle>("color");
        color.Should().NotBeNull();
        var fill = color!.Fill.Should().BeOfType<SvgColorServer>().Which;
        fill.ColorValue.R.Should().Be((byte)0);
        fill.ColorValue.G.Should().BeInRange((byte)127, (byte)128);
        fill.ColorValue.B.Should().BeInRange((byte)127, (byte)128);

        var transform = animated.GetElementById<SvgRectangle>("transform");
        transform.Should().NotBeNull();
        var translate = transform!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(5f, 0.001f);
        translate.Y.Should().BeApproximately(0f, 0.001f);

        var set = animated.GetElementById<SvgRectangle>("set");
        set.Should().NotBeNull();
        set!.Visibility.Should().Be("visible");

        var motion = animated.GetElementById<SvgCircle>("motion");
        motion.Should().NotBeNull();
        var motionTranslate = motion!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        motionTranslate.X.Should().BeApproximately(5f, 0.001f);
        motionTranslate.Y.Should().BeApproximately(30f, 0.001f);
    }

    [Fact]
    public void set_animation_time_rebuilds_rendered_state()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(HitTestAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.AnimationController.Should().NotBeNull();
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("target");

        var invalidatedCount = 0;
        svg.AnimationInvalidated += (_, args) =>
        {
            invalidatedCount++;
            args.Time.Should().Be(TimeSpan.FromSeconds(2));
        };

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        invalidatedCount.Should().Be(1);
        svg.HitTestTopmostElement(new GfxPoint(2, 2)).Should().BeNull();
        (svg.HitTestTopmostElement(new GfxPoint(22, 2))?.ID).Should().Be("target");
    }

    [Fact]
    public void set_animation_time_uses_animation_layer_caching_for_supported_top_level_animations()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(TopLevelLayeredAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("static");
        (svg.HitTestTopmostElement(new GfxPoint(2, 14))?.ID).Should().Be("moving");

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        svg.UsesAnimationLayerCaching.Should().BeTrue();
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("static");
        svg.HitTestTopmostElement(new GfxPoint(2, 14)).Should().BeNull();
        (svg.HitTestTopmostElement(new GfxPoint(12, 14))?.ID).Should().Be("moving");
    }

    [Fact]
    public void set_animation_time_preserves_equivalent_unchanged_animated_subtree_content()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(SubtreeLayeredAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();

        var initialPictures = GetAnimatedSubtreePictures(svg);

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        var updatedPictures = GetAnimatedSubtreePictures(svg);
        initialPictures.Count.Should().Be(2);
        updatedPictures.Count.Should().Be(2);
        GetPictureSignature(updatedPictures[0]).Should().Be(GetPictureSignature(initialPictures[0]));
        GetPictureSignature(updatedPictures[1]).Should().NotBe(GetPictureSignature(initialPictures[1]));
    }

    [Fact]
    public void set_animation_time_uses_animation_layer_caching_for_defs_backed_use_targets()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(DefsBackedAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("instance");

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        svg.UsesAnimationLayerCaching.Should().BeTrue();
        svg.HitTestTopmostElement(new GfxPoint(2, 2)).Should().BeNull();
        (svg.HitTestTopmostElement(new GfxPoint(12, 2))?.ID).Should().Be("instance");
    }

    [Fact]
    public void set_animation_time_uses_animation_layer_caching_for_paint_server_targets()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(PaintServerAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();
        svg.RetainedSceneGraph.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        svg.UsesAnimationLayerCaching.Should().BeTrue();
        svg.Picture.Should().NotBeNull();
        svg.RetainedSceneGraph.Should().NotBeNull();

        using var retainedPicture = svg.CreateRetainedSceneGraphPicture();
        retainedPicture.Should().NotBeNull();
    }

    [Fact]
    public void save_succeeds_when_animation_layer_caching_is_active()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(TopLevelLayeredAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();

        using var initialStream = new MemoryStream();
        svg.Save(initialStream, SkiaColors.Transparent).Should().BeTrue();
        (initialStream.Length > 0).Should().BeTrue();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        using var updatedStream = new MemoryStream();
        svg.Save(updatedStream, SkiaColors.Transparent).Should().BeTrue();
        (updatedStream.Length > 0).Should().BeTrue();
    }

    [Fact]
    public void set_animation_time_rebuilds_inherited_stroke_animations_under_layer_caching()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(InheritedStrokeAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();

        using var initialBitmap = RenderBitmap(svg);
        var initialStroke = initialBitmap.GetPixel(20, 8);
        (initialStroke.Red > 180).Should().BeTrue();
        (initialStroke.Green > 180).Should().BeTrue();
        (initialStroke.Blue < 80).Should().BeTrue();

        svg.SetAnimationTime(TimeSpan.FromSeconds(4));

        using var updatedBitmap = RenderBitmap(svg);
        var updatedStroke = updatedBitmap.GetPixel(20, 8);
        (updatedStroke.Alpha > 200).Should().BeTrue();
        (updatedStroke.Red < 80).Should().BeTrue();
        (updatedStroke.Green < 80).Should().BeTrue();
        (updatedStroke.Blue < 80).Should().BeTrue();
    }

    [Fact]
    public void set_animation_time_rebuilds_inherited_font_size_and_fill_animations_under_layer_caching()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(InheritedFontSizeAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeTrue();

        using var initialBitmap = RenderBitmap(svg);
        var initialInside = initialBitmap.GetPixel(5, 5);
        var initialExpandedArea = initialBitmap.GetPixel(15, 5);
        (initialInside.Alpha > 200).Should().BeTrue();
        (initialInside.Blue > 180).Should().BeTrue();
        (initialInside.Green < 80).Should().BeTrue();
        (initialExpandedArea.Alpha < 32).Should().BeTrue();

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        using var updatedBitmap = RenderBitmap(svg);
        var updatedInside = updatedBitmap.GetPixel(5, 5);
        var updatedExpandedArea = updatedBitmap.GetPixel(15, 5);
        (updatedInside.Alpha > 200).Should().BeTrue();
        (updatedInside.Green > updatedInside.Blue).Should().BeTrue();
        (updatedExpandedArea.Alpha > 200).Should().BeTrue();
        (updatedExpandedArea.Green > updatedExpandedArea.Blue).Should().BeTrue();
    }

    [Fact]
    public void create_animated_document_applies_inherited_css_animations_when_whitespace_css_parameter_is_provided()
    {
        //Arrange
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(InheritedFontSizeAnimationSvg));
        //Act + Assert
        var document = SvgService.Open(stream, new SvgParameters(null, " "));
        document.Should().NotBeNull();
        document!.Parent.Should().BeNull();

        using var controller = new SvgAnimationController(document);
        controller.HasAnimations.Should().BeTrue();

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));
        var root = animated.GetElementById<SvgGroup>("animated-root");
        root.Should().NotBeNull();

        root!.FontSize.Value.Should().BeApproximately(15f, 0.001f);

        var fill = root.Fill.Should().BeOfType<SvgColorServer>().Which;
        fill.ColorValue.R.Should().Be((byte)0);
        fill.ColorValue.G.Should().BeInRange((byte)84, (byte)86);
        fill.ColorValue.B.Should().BeInRange((byte)127, (byte)128);
    }

    [Fact]
    public void set_animation_time_rebuilds_root_view_box_animations()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(RootViewBoxAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        (svg.HitTestTopmostElement(new GfxPoint(65, 65))?.ID).Should().Be("target");
        svg.HitTestTopmostElement(new GfxPoint(25, 25)).Should().BeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        var renderedDocument = GetRenderedDocument(svg);
        renderedDocument.ViewBox.MinX.Should().BeApproximately(50f, 0.001f);
        renderedDocument.ViewBox.MinY.Should().BeApproximately(50f, 0.001f);
        renderedDocument.ViewBox.Width.Should().BeApproximately(50f, 0.001f);
        renderedDocument.ViewBox.Height.Should().BeApproximately(50f, 0.001f);
        svg.HitTestTopmostElement(new GfxPoint(65, 65)).Should().BeNull();

        // The picture is as large as the viewBox, 50 by 50, so the square from 60 to 70 lies from 10 to 20.
        //was previously: the target at (25, 25); the size was 100 by 100, the viewBox with its left and top added
        (svg.HitTestTopmostElement(new GfxPoint(15, 15))?.ID).Should().Be("target");
        svg.HitTestTopmostElement(new GfxPoint(25, 25)).Should().BeNull();
        svg.Model!.CullRect.Width.Should().BeApproximately(50f, 0.001f);
        svg.Model.CullRect.Height.Should().BeApproximately(50f, 0.001f);
    }

    [Fact]
    public void set_animation_time_rebuilds_retained_scene_cull_rect_for_root_view_box_size_changes()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(RootViewBoxSizeAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.Model.Should().NotBeNull();
        svg.RetainedSceneGraph.Should().NotBeNull();
        svg.Model!.CullRect.Width.Should().BeApproximately(100f, 0.001f);
        svg.Model.CullRect.Height.Should().BeApproximately(100f, 0.001f);
        svg.RetainedSceneGraph!.CullRect.Width.Should().BeApproximately(100f, 0.001f);
        svg.RetainedSceneGraph.CullRect.Height.Should().BeApproximately(100f, 0.001f);

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        svg.Model.Should().NotBeNull();
        svg.RetainedSceneGraph.Should().NotBeNull();
        svg.Model!.CullRect.Width.Should().BeApproximately(50f, 0.001f);
        svg.Model.CullRect.Height.Should().BeApproximately(50f, 0.001f);
        svg.RetainedSceneGraph!.CullRect.Width.Should().BeApproximately(50f, 0.001f);
        svg.RetainedSceneGraph.CullRect.Height.Should().BeApproximately(50f, 0.001f);
    }

    [Fact]
    public void set_animation_time_rebuilds_w3_c_root_view_box_fixture()
    {
        //Act + Assert
        var path = GetW3CTestSvgPath("animate-elem-38-t.svg");
        File.Exists(path).Should().BeTrue();

        using var svg = new GfxSvg();
        using var _ = svg.Load(path);

        svg.HasAnimations.Should().BeTrue();
        svg.UsesAnimationLayerCaching.Should().BeFalse();
        svg.SupportsNativeComposition.Should().BeFalse();

        using var initialBitmap = RenderBitmap(svg);
        var initialSignature = GetBitmapSignature(initialBitmap);

        svg.SetAnimationTime(TimeSpan.FromSeconds(9));

        var renderedDocument = GetRenderedDocument(svg);
        renderedDocument.ViewBox.MinX.Should().BeApproximately(100f, 0.001f);
        renderedDocument.ViewBox.MinY.Should().BeApproximately(0f, 0.001f);
        renderedDocument.ViewBox.Width.Should().BeApproximately(200f, 0.001f);
        renderedDocument.ViewBox.Height.Should().BeApproximately(200f, 0.001f);
        svg.UsesAnimationLayerCaching.Should().BeFalse();
        svg.SupportsNativeComposition.Should().BeFalse();

        using var updatedBitmap = RenderBitmap(svg);
        var updatedSignature = GetBitmapSignature(updatedBitmap);
        updatedSignature.Should().NotBe(initialSignature);
    }

    [Fact]
    public void create_animated_document_parses_colon_clock_values()
    {
        //Act + Assert
        var document = SvgService.FromSvg(ColonClockAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var beforeBegin = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));
        var beforeTarget = beforeBegin.GetElementById<SvgRectangle>("target");
        beforeTarget.Should().NotBeNull();
        beforeTarget!.X.Value.Should().BeApproximately(0f, 0.001f);

        var duringAnimation = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(3));
        var duringTarget = duringAnimation.GetElementById<SvgRectangle>("target");
        duringTarget.Should().NotBeNull();
        duringTarget!.X.Value.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_composes_concurrent_additive_animations_from_current_frame_state()
    {
        //Act + Assert
        var document = SvgService.FromSvg(ConcurrentAdditiveAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(7.5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_treats_repeat_dur_indefinite_as_unbounded()
    {
        //Act + Assert
        var document = SvgService.FromSvg(RepeatDurationIndefiniteAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(4.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_preserves_finite_repeat_count_when_repeat_dur_is_indefinite()
    {
        //Act + Assert
        var document = SvgService.FromSvg(FiniteRepeatCountWithIndefiniteRepeatDurationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(2.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(10f, 0.001f);
    }

    [Fact]
    public void create_animated_document_rejects_non_finite_clock_values()
    {
        //Act + Assert
        var document = SvgService.FromSvg(NonFiniteClockAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(2));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(0f, 0.001f);
    }

    [Fact]
    public void create_animated_document_rejects_non_finite_repeat_count_values()
    {
        //Act + Assert
        var document = SvgService.FromSvg(NonFiniteRepeatCountAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(0f, 0.001f);
    }

    [Fact]
    public void create_animated_document_ignores_malformed_transform_value_lists()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MalformedTransformValuesSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var exception = Record.Exception(() => controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1)));
        exception.Should().BeNull();

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        var translate = target!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(0f, 0.001f);
        translate.Y.Should().BeApproximately(0f, 0.001f);
    }

    [Fact]
    public void create_animated_document_enforces_maximum_active_duration()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MaximumDurationAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(3));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(4f, 0.001f);
    }

    [Fact]
    public void create_animated_document_enforces_minimum_active_duration()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MinimumDurationAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(2.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_applies_zero_duration_animate_immediately()
    {
        //Act + Assert
        var document = SvgService.FromSvg(ZeroDurationAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var animated = controller.CreateAnimatedDocument(TimeSpan.Zero);
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(10f, 0.001f);
    }

    [Fact]
    public void dispatcher_click_offset_event_starts_animation_at_scheduled_time()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(EventBeginSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.AnimationController.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        var dispatcher = new SvgInteractionDispatcher();
        var clickInput = new SvgPointerInput(
            new GfxPoint(20, 20),
            SvgPointerDeviceType.Mouse,
            SvgMouseButton.Left,
            1,
            0,
            false,
            false,
            false,
            "pointer-1");

        _ = dispatcher.DispatchPointerPressed(svg, clickInput);
        _ = dispatcher.DispatchPointerReleased(svg, clickInput);

        var beforeStart = svg.AnimationController!.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));
        var beforeStartTarget = beforeStart.GetElementById<SvgRectangle>("target");
        beforeStartTarget.Should().NotBeNull();
        beforeStartTarget!.X.Value.Should().BeApproximately(0f, 0.001f);

        var duringAnimation = svg.AnimationController.CreateAnimatedDocument(TimeSpan.FromSeconds(3));
        var animatedTarget = duringAnimation.GetElementById<SvgRectangle>("target");
        animatedTarget.Should().NotBeNull();
        animatedTarget!.X.Value.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_parses_event_timing_with_dotted_ids()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(DottedIdEventBeginSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.AnimationController.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        var dispatcher = new SvgInteractionDispatcher();
        var moveInput = new SvgPointerInput(
            new GfxPoint(20, 20),
            SvgPointerDeviceType.Mouse,
            SvgMouseButton.None,
            0,
            0,
            false,
            false,
            false,
            "pointer-1");

        _ = dispatcher.DispatchPointerMoved(svg, moveInput);

        var animated = svg.AnimationController!.CreateAnimatedDocument(TimeSpan.FromSeconds(2));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_parses_negative_event_offsets_without_whitespace()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(NegativeEventOffsetBeginSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.AnimationController.Should().NotBeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        var dispatcher = new SvgInteractionDispatcher();
        var clickInput = new SvgPointerInput(
            new GfxPoint(20, 20),
            SvgPointerDeviceType.Mouse,
            SvgMouseButton.Left,
            1,
            0,
            false,
            false,
            false,
            "pointer-1");

        _ = dispatcher.DispatchPointerPressed(svg, clickInput);
        _ = dispatcher.DispatchPointerReleased(svg, clickInput);

        var animated = svg.AnimationController!.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(7.5f, 0.001f);
    }

    [Fact]
    public void record_pointer_event_prunes_obsolete_pointer_event_instances()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MoveTriggeredAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var trigger = document!.GetElementById("trigger");
        trigger.Should().NotBeNull();

        for (var second = 0; second < 20; second++)
        {
            controller.Clock.Seek(TimeSpan.FromSeconds(second));
            controller.RecordPointerEvent(trigger, SvgPointerEventType.Move).Should().BeTrue();
        }

        controller.Clock.Seek(TimeSpan.FromSeconds(19.5));
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(19.5));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(5f, 0.001f);

        var instancesField = typeof(SvgAnimationController).GetField("_pointerEventInstances", BindingFlags.Instance | BindingFlags.NonPublic);
        instancesField.Should().NotBeNull();
        var instances = instancesField!.GetValue(controller).Should().BeAssignableTo<System.Collections.IDictionary>().Which;
        instances.Keys.Cast<object>().Should().ContainSingle();

        var eventTimes = instances.Values.Cast<object>().Single().Should().BeAssignableTo<System.Collections.IList>().Which;
        eventTimes.Cast<object>().Should().ContainSingle();
    }

    [Fact]
    public void create_animated_document_respects_event_based_end_timing()
    {
        //Act + Assert
        var document = SvgService.FromSvg(EventEndSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        controller.Clock.Seek(TimeSpan.FromSeconds(2));

        var trigger = document!.GetElementById("trigger");
        trigger.Should().NotBeNull();
        controller.RecordPointerEvent(trigger, SvgPointerEventType.Click).Should().BeTrue();

        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(3));
        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(2f, 0.001f);
    }

    [Fact]
    public void create_animated_document_uses_animate_motion_values_path()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MotionValuesSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));

        var motion = animated.GetElementById<SvgCircle>("motion");
        motion.Should().NotBeNull();
        var translate = motion!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(10f, 0.001f);
        translate.Y.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_parses_whitespace_heavy_transform_values()
    {
        //Act + Assert
        var document = SvgService.FromSvg(WhitespaceTransformValuesSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));

        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        var translate = target!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(10f, 0.001f);
        translate.Y.Should().BeApproximately(5f, 0.001f);
    }

    [Fact]
    public void create_animated_document_parses_whitespace_heavy_motion_values_and_auto_reverse_rotation()
    {
        //Act + Assert
        var document = SvgService.FromSvg(WhitespaceMotionValuesSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1.5));

        var motion = animated.GetElementById<SvgCircle>("motion");
        motion.Should().NotBeNull();
        motion!.Transforms.Count.Should().Be(2);

        var translate = motion.Transforms[0].Should().BeOfType<SvgTranslate>().Which;
        var rotate = motion.Transforms[1].Should().BeOfType<SvgRotate>().Which;
        translate.X.Should().BeApproximately(10f, 0.001f);
        translate.Y.Should().BeApproximately(5f, 0.001f);
        rotate.Angle.Should().BeApproximately(270f, 0.001f);
    }

    [Fact]
    public void create_animated_document_honors_spline_calc_mode()
    {
        //Act + Assert
        var document = SvgService.FromSvg(SplineAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));

        var linear = animated.GetElementById<SvgRectangle>("linear");
        var spline = animated.GetElementById<SvgRectangle>("spline");
        linear.Should().NotBeNull();
        spline.Should().NotBeNull();
        linear!.X.Value.Should().BeApproximately(5f, 0.001f);
        (spline!.X.Value > linear.X.Value + 1f).Should().BeTrue();

        var motionLinear = animated.GetElementById<SvgCircle>("motion-linear");
        var motionSpline = animated.GetElementById<SvgCircle>("motion-spline");
        motionLinear.Should().NotBeNull();
        motionSpline.Should().NotBeNull();

        var motionLinearTranslate = motionLinear!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        var motionSplineTranslate = motionSpline!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        motionLinearTranslate.X.Should().BeApproximately(5f, 0.001f);
        (motionSplineTranslate.X > motionLinearTranslate.X + 1f).Should().BeTrue();
    }

    [Fact]
    public void create_animated_document_uses_paced_segment_timing_for_animate_values()
    {
        //Act + Assert
        var document = SvgService.FromSvg(PacedValuesAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));

        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.X.Value.Should().BeApproximately(55f, 0.001f);
    }

    [Fact]
    public void create_animated_document_uses_paced_segment_timing_for_animate_transform()
    {
        //Act + Assert
        var document = SvgService.FromSvg(PacedTransformAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));

        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        var translate = target!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(55f, 0.001f);
        translate.Y.Should().BeApproximately(0f, 0.001f);
    }

    [Fact]
    public void create_animated_document_saturates_large_repeat_iteration_counts()
    {
        //Act + Assert
        var document = SvgService.FromSvg(LargeRepeatIterationAnimationSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromDays(30));

        var target = animated.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        (target!.X.Value > 1_000_000f).Should().BeTrue();
    }

    [Fact]
    public void create_animated_document_resolves_animate_motion_percentages_against_viewport_without_view_box()
    {
        //Act + Assert
        var document = SvgService.FromSvg(MotionViewportPercentageSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);
        var animated = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(2));

        var motion = animated.GetElementById<SvgCircle>("motion");
        motion.Should().NotBeNull();
        var translate = motion!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        translate.X.Should().BeApproximately(100f, 0.001f);
        translate.Y.Should().BeApproximately(50f, 0.001f);
    }

    [Fact]
    public void create_animated_document_applies_additive_and_accumulate_semantics()
    {
        //Act + Assert
        var document = SvgService.FromSvg(AdditiveAndAccumulateSvg);
        document.Should().NotBeNull();

        using var controller = new SvgAnimationController(document!);

        var additiveFrame = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(1));
        var additiveTarget = additiveFrame.GetElementById<SvgRectangle>("additive");
        additiveTarget.Should().NotBeNull();
        additiveTarget!.X.Value.Should().BeApproximately(10f, 0.001f);

        var accumulatedFrame = controller.CreateAnimatedDocument(TimeSpan.FromSeconds(2.5));

        var numericTarget = accumulatedFrame.GetElementById<SvgRectangle>("numeric");
        numericTarget.Should().NotBeNull();
        numericTarget!.X.Value.Should().BeApproximately(12.5f, 0.001f);

        var transformTarget = accumulatedFrame.GetElementById<SvgRectangle>("transformAccum");
        transformTarget.Should().NotBeNull();
        var accumulatedTransform = transformTarget!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        accumulatedTransform.X.Should().BeApproximately(12.5f, 0.001f);
        accumulatedTransform.Y.Should().BeApproximately(0f, 0.001f);

        var motionTarget = accumulatedFrame.GetElementById<SvgCircle>("motionAccum");
        motionTarget.Should().NotBeNull();
        var accumulatedMotion = motionTarget!.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgTranslate>().Which;
        accumulatedMotion.X.Should().BeApproximately(12.5f, 0.001f);
        accumulatedMotion.Y.Should().BeApproximately(0f, 0.001f);
    }

    [Fact]
    public void set_animation_time_skips_equivalent_frame_rebuilds()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(DelayedAnimationSvg);

        svg.HasAnimations.Should().BeTrue();
        svg.Model.Should().NotBeNull();
        svg.Picture.Should().NotBeNull();

        var initialModel = svg.Model;
        var initialPicture = svg.Picture;
        var invalidatedCount = 0;
        svg.AnimationInvalidated += (_, _) => invalidatedCount++;

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));

        invalidatedCount.Should().Be(0);
        svg.Model.Should().BeSameAs(initialModel);
        svg.Picture.Should().BeSameAs(initialPicture);
        svg.HasPendingAnimationFrame.Should().BeFalse();
        svg.LastAnimationDirtyTargetCount.Should().Be(0);
    }

    [Fact]
    public void set_animation_time_queues_pending_frame_when_throttled()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(HitTestAnimationSvg);
        //Act + Assert
        svg.AnimationMinimumRenderInterval = TimeSpan.FromSeconds(1);

        svg.HasAnimations.Should().BeTrue();
        svg.Model.Should().NotBeNull();

        var initialModel = svg.Model;
        var invalidatedCount = 0;
        svg.AnimationInvalidated += (_, args) =>
        {
            invalidatedCount++;
            args.Time.Should().Be(TimeSpan.FromSeconds(0.5));
        };

        svg.SetAnimationTime(TimeSpan.FromSeconds(0.5));

        invalidatedCount.Should().Be(0);
        svg.HasPendingAnimationFrame.Should().BeTrue();
        svg.Model.Should().BeSameAs(initialModel);
        (svg.LastAnimationDirtyTargetCount > 0).Should().BeTrue();

        svg.FlushPendingAnimationFrame().Should().BeTrue();
        invalidatedCount.Should().Be(1);
        svg.HasPendingAnimationFrame.Should().BeFalse();
        svg.Model.Should().NotBeSameAs(initialModel);
        (svg.HitTestTopmostElement(new GfxPoint(7, 2))?.ID).Should().Be("target");
    }

    [Fact]
    public void set_animation_time_reverts_removed_animated_state_when_animation_stops()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(TransientAnimationSvg);

        svg.HasAnimations.Should().BeTrue();

        svg.SetAnimationTime(TimeSpan.FromSeconds(0.5));
        (svg.HitTestTopmostElement(new GfxPoint(7, 2))?.ID).Should().Be("target");
        svg.HitTestTopmostElement(new GfxPoint(2, 2)).Should().BeNull();

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("target");
        svg.HitTestTopmostElement(new GfxPoint(7, 2)).Should().BeNull();
    }

    [Fact]
    public void set_animation_time_removes_animated_attribute_when_base_attribute_was_implicit()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(TransientImplicitAttributeSvg);

        svg.SetAnimationTime(TimeSpan.FromSeconds(0.5));

        var activeDocument = GetRenderedDocument(svg);
        //Act + Assert
        var activeTarget = activeDocument.GetElementById<SvgRectangle>("target");
        activeTarget.Should().NotBeNull();
        activeTarget!.TryGetAttribute("x", out _).Should().BeTrue();

        svg.SetAnimationTime(TimeSpan.FromSeconds(2));

        var renderedDocument = GetRenderedDocument(svg);
        var target = renderedDocument.GetElementById<SvgRectangle>("target");
        target.Should().NotBeNull();
        target!.TryGetAttribute("x", out _).Should().BeFalse();
    }

    [Fact]
    public void reset_animation_at_zero_clears_event_driven_rendered_state()
    {
        //Arrange
        using var svg = new GfxSvg();
        //Act + Assert
        svg.FromSvg(ImmediateEventSetSvg);

        svg.HasAnimations.Should().BeTrue();

        var dispatcher = new SvgInteractionDispatcher();
        var clickInput = new SvgPointerInput(
            new GfxPoint(20, 20),
            SvgPointerDeviceType.Mouse,
            SvgMouseButton.Left,
            1,
            0,
            false,
            false,
            false,
            "pointer-1");

        _ = dispatcher.DispatchPointerPressed(svg, clickInput);
        _ = dispatcher.DispatchPointerReleased(svg, clickInput);

        svg.HitTestTopmostElement(new GfxPoint(2, 2)).Should().BeNull();
        (svg.HitTestTopmostElement(new GfxPoint(12, 2))?.ID).Should().Be("target");

        var invalidatedCount = 0;
        svg.AnimationInvalidated += (_, args) =>
        {
            invalidatedCount++;
            args.Time.Should().Be(TimeSpan.Zero);
        };

        svg.ResetAnimation();

        invalidatedCount.Should().Be(1);
        (svg.HitTestTopmostElement(new GfxPoint(2, 2))?.ID).Should().Be("target");
        svg.HitTestTopmostElement(new GfxPoint(12, 2)).Should().BeNull();
    }

    private static SvgDocument GetRenderedDocument(GfxSvg svg)
    {
        var sceneDocument = svg.RetainedSceneGraph;
        sceneDocument.Should().NotBeNull();
        return sceneDocument!.SourceDocument.Should().BeOfType<SvgDocument>().Which;
    }

    private static string GetW3CTestSvgPath(string name)
    {
        return TestPaths.Asset("Svg", name);
    }

    private const string AnimationRuntimeSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="60"
             height="40"
             viewBox="0 0 60 40">
          <defs>
            <path id="motionPath" d="M0,30 L10,30" />
          </defs>
          <rect id="move" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="20" dur="2s" fill="freeze" />
          </rect>
          <rect id="color" x="0" y="10" width="5" height="5" fill="#00ff00">
            <animateColor attributeName="fill" from="#00ff00" to="#0000ff" dur="2s" fill="freeze" />
          </rect>
          <rect id="transform" x="0" y="20" width="5" height="5" fill="blue">
            <animateTransform attributeName="transform" type="translate" from="0 0" to="10 0" dur="2s" fill="freeze" />
          </rect>
          <rect id="set" x="20" y="20" width="5" height="5" visibility="hidden" fill="black">
            <set attributeName="visibility" to="visible" begin="1s" fill="freeze" />
          </rect>
          <circle id="motion" cx="0" cy="0" r="2" fill="purple">
            <animateMotion dur="2s" fill="freeze">
              <mpath xlink:href="#motionPath" />
            </animateMotion>
          </circle>
        </svg>
        """;

    private const string HitTestAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="10"
             viewBox="0 0 40 10">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="20" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string EventBeginSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" begin="trigger.click+1s" dur="2s" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    private const string DottedIdEventBeginSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" begin="trigger.dot.mousemove" dur="2s" fill="freeze" />
          </rect>
          <circle id="trigger.dot" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    private const string NegativeEventOffsetBeginSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" begin="trigger.click-1s" dur="2s" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    private const string MoveTriggeredAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" begin="trigger.mousemove" dur="1s" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    private const string DelayedAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="10"
             viewBox="0 0 40 10">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="20" begin="2s" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string TopLevelLayeredAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <rect id="static" x="0" y="0" width="10" height="8" fill="navy" />
          <g id="animated-root">
            <rect id="moving" x="0" y="12" width="10" height="6" fill="crimson">
              <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
            </rect>
          </g>
        </svg>
        """;

    private const string SubtreeLayeredAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="80"
             height="40"
             viewBox="0 0 80 40">
          <rect id="static" x="0" y="0" width="6" height="6" fill="black" />
          <g id="animated-root">
            <g id="stable-subtree">
              <rect x="0" y="12" width="10" height="10" fill="red" />
            </g>
            <g id="changing-subtree">
              <rect id="moving" x="20" y="12" width="10" height="10" fill="blue">
                <animate attributeName="x" from="20" to="30" dur="1s" fill="freeze" />
              </rect>
            </g>
          </g>
        </svg>
        """;

    private const string DefsBackedAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <defs>
            <rect id="template" x="0" y="0" width="10" height="8" fill="forestgreen">
              <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
            </rect>
          </defs>
          <use id="instance" xlink:href="#template" />
        </svg>
        """;

    private const string PaintServerAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="20"
             viewBox="0 0 40 20">
          <defs>
            <linearGradient id="gradient">
              <stop id="gradient-stop" offset="0%" stop-color="red">
                <animate attributeName="stop-color" from="red" to="blue" dur="2s" fill="freeze" />
              </stop>
              <stop offset="100%" stop-color="white" />
            </linearGradient>
          </defs>
          <rect id="target" x="0" y="0" width="20" height="10" fill="url(#gradient)" />
        </svg>
        """;

    private const string InheritedStrokeAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <g id="animated-root"
             stroke="#f1e900"
             fill="#ffffff"
             stroke-width="6">
            <circle cx="20" cy="20" r="12" />
            <animate attributeName="stroke" attributeType="CSS" begin="0s" dur="4s" fill="freeze" from="#f1e900" to="#000000" />
          </g>
        </svg>
        """;

    private const string InheritedFontSizeAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="24"
             viewBox="0 0 40 24">
          <g id="animated-root" fill="#0000ff" font-size="10">
            <rect x="0" y="0" width="1em" height="1em" />
            <animate attributeName="font-size" attributeType="CSS" begin="0s" dur="2s" fill="freeze" from="10" to="20" />
            <animate attributeName="fill" attributeType="CSS" begin="0s" dur="2s" fill="freeze" from="#0000ff" to="#00aa00" />
          </g>
        </svg>
        """;

    private const string ColonClockAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" begin="00:00:02" dur="00:00:02" from="0" to="10" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string ConcurrentAdditiveAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
            <animate attributeName="x" from="0" to="5" dur="2s" additive="sum" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string RepeatDurationIndefiniteAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" repeatDur="indefinite" />
          </rect>
        </svg>
        """;

    private const string FiniteRepeatCountWithIndefiniteRepeatDurationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" repeatCount="2" repeatDur="indefinite" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string ZeroDurationAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="0s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string NonFiniteClockAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="NaNs" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string NonFiniteRepeatCountAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" repeatCount="NaN" />
          </rect>
        </svg>
        """;

    private const string MaximumDurationAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="5s" max="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string MalformedTransformValuesSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animateTransform attributeName="transform" type="translate" values="0 0;bad" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string MinimumDurationAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" min="3s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string EventEndSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="10"
             viewBox="0 0 40 10">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" begin="0s" dur="10s" end="trigger.click" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="5" r="3" fill="blue" />
        </svg>
        """;

    private const string MotionValuesSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="30"
             height="30"
             viewBox="0 0 30 30">
          <circle id="motion" cx="0" cy="0" r="2" fill="purple">
            <animateMotion values="0,0;10,0;10,10" calcMode="linear" keyTimes="0;0.5;1" dur="2s" fill="freeze" />
          </circle>
        </svg>
        """;

    private const string WhitespaceTransformValuesSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="30"
             height="30"
             viewBox="0 0 30 30">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animateTransform attributeName="transform"
                              type="translate"
                              values="  0 0 ;   10 0 ;  10 10  "
                              keyTimes=" 0 ; 0.5 ; 1 "
                              dur=" 2s "
                              fill="freeze" />
          </rect>
        </svg>
        """;

    private const string WhitespaceMotionValuesSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="30"
             height="30"
             viewBox="0 0 30 30">
          <circle id="motion" cx="0" cy="0" r="2" fill="purple">
            <animateMotion values=" 0,0 ; 10 0 ; 10,
                                    10 "
                           calcMode="linear"
                           keyTimes=" 0 ; 0.5 ; 1 "
                           dur=" 2s "
                           rotate=" auto-reverse "
                           fill="freeze" />
          </circle>
        </svg>
        """;

    private const string RootViewBoxAnimationSvg = """
        <svg id="svg-root"
             xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="100%"
             height="100%"
             viewBox="0 0 100 100"
             preserveAspectRatio="none">
          <rect id="target" x="60" y="60" width="10" height="10" fill="red" />
          <animate xlink:href="#svg-root"
                   attributeName="viewBox"
                   from="0 0 100 100"
                   to="50 50 50 50"
                   dur="2s"
                   fill="freeze" />
        </svg>
        """;

    private const string RootViewBoxSizeAnimationSvg = """
        <svg id="svg-root"
             xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="100%"
             height="100%"
             viewBox="0 0 100 100"
             preserveAspectRatio="none">
          <rect id="target" x="10" y="10" width="10" height="10" fill="red" />
          <animate xlink:href="#svg-root"
                   attributeName="viewBox"
                   from="0 0 100 100"
                   to="0 0 50 50"
                   dur="2s"
                   fill="freeze" />
        </svg>
        """;

    private const string SplineAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="30"
             height="30"
             viewBox="0 0 30 30">
          <rect id="linear" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" values="0;10" calcMode="linear" dur="2s" fill="freeze" />
          </rect>
          <rect id="spline" x="0" y="8" width="4" height="4" fill="blue">
            <animate attributeName="x" values="0;10" calcMode="spline" keyTimes="0;1" keySplines="0.25 1 0.75 1" dur="2s" fill="freeze" />
          </rect>
          <circle id="motion-linear" cx="0" cy="20" r="2" fill="purple">
            <animateMotion values="0,0;10,0" calcMode="linear" dur="2s" fill="freeze" />
          </circle>
          <circle id="motion-spline" cx="0" cy="26" r="2" fill="green">
            <animateMotion values="0,0;10,0" calcMode="spline" keyTimes="0;1" keySplines="0.25 1 0.75 1" dur="2s" fill="freeze" />
          </circle>
        </svg>
        """;

    private const string MotionViewportPercentageSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="200"
             height="100">
          <circle id="motion" cx="0" cy="0" r="2" fill="purple">
            <animateMotion values="0%,0%;50%,50%" dur="2s" fill="freeze" />
          </circle>
        </svg>
        """;

    private const string TransientAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="10"
             viewBox="0 0 40 10">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" />
          </rect>
        </svg>
        """;

    private const string TransientImplicitAttributeSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="10"
             viewBox="0 0 40 10">
          <rect id="target" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" dur="1s" />
          </rect>
        </svg>
        """;

    private const string ImmediateEventSetSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="40"
             height="40"
             viewBox="0 0 40 40">
          <rect id="target" y="0" width="5" height="5" fill="red">
            <set attributeName="x" to="10" begin="trigger.click" dur="1s" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    private const string AdditiveAndAccumulateSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="50"
             height="30"
             viewBox="0 0 50 30">
          <rect id="additive" x="5" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" dur="2s" additive="sum" fill="freeze" />
          </rect>
          <rect id="numeric" x="0" y="10" width="5" height="5" fill="green">
            <animate attributeName="x" from="0" to="10" dur="2s" repeatCount="3" accumulate="sum" fill="freeze" />
          </rect>
          <rect id="transformAccum" x="0" y="20" width="5" height="5" fill="blue">
            <animateTransform attributeName="transform" type="translate" from="0 0" to="10 0" dur="2s" repeatCount="3" accumulate="sum" fill="freeze" />
          </rect>
          <circle id="motionAccum" cx="0" cy="0" r="2" fill="purple">
            <animateMotion dur="2s" repeatCount="3" accumulate="sum" fill="freeze" path="M0,0 L10,0" />
          </circle>
        </svg>
        """;

    private const string PacedValuesAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="120"
             height="20"
             viewBox="0 0 120 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" values="0;10;110" calcMode="paced" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string PacedTransformAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="120"
             height="20"
             viewBox="0 0 120 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animateTransform attributeName="transform" type="translate" values="0 0;10 0;110 0" calcMode="paced" dur="2s" fill="freeze" />
          </rect>
        </svg>
        """;

    private const string LargeRepeatIterationAnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <rect id="target" x="0" y="0" width="4" height="4" fill="red">
            <animate attributeName="x" from="0" to="1" dur="1ms" repeatCount="indefinite" accumulate="sum" fill="freeze" />
          </rect>
        </svg>
        """;

    private static System.Collections.Generic.List<CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture> GetAnimatedSubtreePictures(GfxSvg svg)
    {
        var compositePicture = svg.Model;
        compositePicture.Should().NotBeNull();

        var layerPictures = compositePicture!.Commands!.OfType<DrawPictureCanvasCommand>().ToList();
        (layerPictures.Count >= 2).Should().BeTrue();

        var dynamicLayerPicture = layerPictures[layerPictures.Count - 1].Picture;
        dynamicLayerPicture.Should().NotBeNull();
        return CollectLeafPictures(dynamicLayerPicture!);
    }

    private static System.Collections.Generic.List<CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture> CollectLeafPictures(CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture picture)
    {
        var nestedPictures = picture.Commands!
            .OfType<DrawPictureCanvasCommand>()
            .Select(static command => command.Picture)
            .Where(static nestedPicture => nestedPicture is not null)
            .Cast<CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture>()
            .ToList();

        if (nestedPictures.Count == 0)
        {
            return new System.Collections.Generic.List<CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture> { picture };
        }

        var leafPictures = new System.Collections.Generic.List<GfxPicture>();
        for (var i = 0; i < nestedPictures.Count; i++)
        {
            leafPictures.AddRange(CollectLeafPictures(nestedPictures[i]));
        }

        return leafPictures;
    }

    private static string GetPictureSignature(CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture picture)
    {
        var builder = new StringBuilder();
        AppendPictureSignature(builder, picture);
        return builder.ToString();
    }

    private static void AppendPictureSignature(StringBuilder builder, CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPicture picture)
    {
        builder
            .Append('[')
            .Append(picture.CullRect.Left).Append(',')
            .Append(picture.CullRect.Top).Append(',')
            .Append(picture.CullRect.Right).Append(',')
            .Append(picture.CullRect.Bottom)
            .Append(']');

        if (picture.Commands is not { Count: > 0 } commands)
        {
            return;
        }

        for (var i = 0; i < commands.Count; i++)
        {
            var command = commands[i];
            builder.Append('|').Append(command.GetType().Name);
            if (command is DrawPictureCanvasCommand drawPicture && drawPicture.Picture is { } nestedPicture)
            {
                AppendPictureSignature(builder, nestedPicture);
            }
        }
    }

    private static SkiaBitmap RenderBitmap(GfxSvg svg)
    {
        svg.Picture.Should().NotBeNull();
        var bitmap = svg.Picture!.ToBitmap(
            SkiaColors.Transparent,
            1f,
            1f,
            SkiaColorType.Rgba8888,
            SkiaAlphaType.Unpremul,
            svg.Settings.Srgb);

        return bitmap.Should().BeOfType<SkiaBitmap>().Which;
    }

    private static string GetBitmapSignature(SkiaBitmap bitmap)
    {
        var builder = new StringBuilder();
        builder.Append(bitmap.Width).Append('x').Append(bitmap.Height);

        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                builder
                    .Append('|')
                    .Append(pixel.Alpha)
                    .Append(',')
                    .Append(pixel.Red)
                    .Append(',')
                    .Append(pixel.Green)
                    .Append(',')
                    .Append(pixel.Blue);
            }
        }

        return builder.ToString();
    }
}
