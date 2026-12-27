using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneSharedReferenceTests
{
    [Fact]
    public void sk_path_deep_clone_preserves_shared_commands_and_points()
    {
        //Arrange
        var path = new GfxPath();
        var points = new List<GfxPoint> { new GfxPoint(1, 2), new GfxPoint(3, 4) };
        var sharedRect = new AddRectPathCommand(GfxRect.Create(0, 0, 1, 1));

        path.Commands!.Add(new AddPolyPathCommand(points, true));
        path.Commands.Add(new AddPolyPathCommand(points, false));
        path.Commands.Add(sharedRect);
        path.Commands.Add(sharedRect);

        //Act
        var clone = path.DeepClone();

        //Assert
        var polyA = clone.Commands![0].Should().BeOfType<AddPolyPathCommand>().Which;
        var polyB = clone.Commands![1].Should().BeOfType<AddPolyPathCommand>().Which;
        var rectA = clone.Commands![2].Should().BeOfType<AddRectPathCommand>().Which;
        var rectB = clone.Commands![3].Should().BeOfType<AddRectPathCommand>().Which;

        polyB.Points.Should().BeSameAs(polyA.Points);
        polyA.Points.Should().NotBeSameAs(points);
        rectB.Should().BeSameAs(rectA);
        rectA.Should().NotBeSameAs(sharedRect);
    }

    [Fact]
    public void clip_path_deep_clone_preserves_shared_clip()
    {
        //Arrange
        var clip = CloneTestData.CreateClipPath();

        //Act
        var clone = clip.DeepClone();

        //Assert
        var clonedPathClip = clone.Clips![0].Should().BeOfType<PathClip>().Which;
        clone.Clip.Should().NotBeSameAs(clip.Clip);
        clonedPathClip.Clip.Should().BeSameAs(clone.Clip);
    }

    [Fact]
    public void clip_path_deep_clone_preserves_shared_path_references()
    {
        //Arrange
        var sharedPath = CloneTestData.CreatePath();
        var clip = new ClipPath();
        clip.Clips!.Add(new PathClip { Path = sharedPath });
        clip.Clips.Add(new PathClip { Path = sharedPath });

        //Act
        var clone = clip.DeepClone();

        //Assert
        var first = clone.Clips![0].Should().BeOfType<PathClip>().Which;
        var second = clone.Clips![1].Should().BeOfType<PathClip>().Which;

        second.Path.Should().BeSameAs(first.Path);
        first.Path.Should().NotBeSameAs(sharedPath);
    }

    [Fact]
    public void sk_picture_deep_clone_preserves_shared_command_resources()
    {
        //Arrange
        var sharedPath = CloneTestData.CreatePath();
        var sharedPaint = CloneTestData.CreatePaint();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(sharedPath, sharedPaint),
            new DrawPathCanvasCommand(sharedPath, sharedPaint)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act
        var clone = picture.DeepClone();

        //Assert
        var first = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        var second = clone.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which;

        second.Path.Should().BeSameAs(first.Path);
        second.Paint.Should().BeSameAs(first.Paint);
        first.Path.Should().NotBeSameAs(sharedPath);
        first.Paint.Should().NotBeSameAs(sharedPaint);
    }

    [Fact]
    public void sk_canvas_deep_clone_preserves_shared_image_and_text_blob()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var sharedImage = CloneTestData.CreateImage();
        var sharedTextBlob = CloneTestData.CreateTextBlob();
        var sharedPaint = CloneTestData.CreatePaint();

        canvas.DrawImage(sharedImage, GfxRect.Create(0, 0, 10, 10), GfxRect.Create(1, 1, 5, 5), sharedPaint);
        canvas.DrawImage(sharedImage, GfxRect.Create(0, 0, 10, 10), GfxRect.Create(2, 2, 4, 4), sharedPaint);
        canvas.DrawText(sharedTextBlob, 1, 2, sharedPaint);
        canvas.DrawText(sharedTextBlob, 3, 4, sharedPaint);

        var clone = canvas.DeepClone();
        var imageCommands = clone.Commands!.OfType<DrawImageCanvasCommand>().ToList();
        //Act
        var textCommands = clone.Commands!.OfType<DrawTextBlobCanvasCommand>().ToList();

        //Assert
        imageCommands[1].Image.Should().BeSameAs(imageCommands[0].Image);
        imageCommands[1].Paint.Should().BeSameAs(imageCommands[0].Paint);
        textCommands[1].TextBlob.Should().BeSameAs(textCommands[0].TextBlob);
        textCommands[1].Paint.Should().BeSameAs(textCommands[0].Paint);
        textCommands[0].Paint.Should().BeSameAs(imageCommands[0].Paint);
        imageCommands[0].Image.Should().NotBeSameAs(sharedImage);
        textCommands[0].TextBlob.Should().NotBeSameAs(sharedTextBlob);
    }

    [Fact]
    public void sk_canvas_deep_clone_preserves_shared_paint_dependencies()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var sharedTypeface = GfxTypeface.FromFamilyName("Shared", GfxFontStyleWeight.Bold, GfxFontStyleWidth.Condensed, GfxFontStyleSlant.Italic);
        var sharedShader = GfxShader.CreateColor(new GfxColor(1, 2, 3, 4), GfxColorSpace.Srgb);
        var sharedColorFilter = GfxColorFilter.CreateBlendMode(new GfxColor(5, 6, 7, 8), GfxBlendMode.Src);
        var sharedImageFilter = GfxImageFilter.CreateBlur(1f, 2f);
        var sharedPathEffect = GfxPathEffect.CreateDash(new float[] { 1f, 2f }, 0.5f);

        var paintA = new GfxPaint
        {
            Typeface = sharedTypeface,
            Shader = sharedShader,
            ColorFilter = sharedColorFilter,
            ImageFilter = sharedImageFilter,
            PathEffect = sharedPathEffect
        };
        var paintB = new GfxPaint
        {
            Typeface = sharedTypeface,
            Shader = sharedShader,
            ColorFilter = sharedColorFilter,
            ImageFilter = sharedImageFilter,
            PathEffect = sharedPathEffect
        };

        canvas.DrawPath(CloneTestData.CreatePath(), paintA);
        canvas.DrawPath(CloneTestData.CreatePath(), paintB);

        //Act
        var clone = canvas.DeepClone();
        //Assert
        var first = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which.Paint!;
        var second = clone.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which.Paint!;

        second.Should().NotBeSameAs(first);
        second.Typeface.Should().BeSameAs(first.Typeface);
        second.Shader.Should().BeSameAs(first.Shader);
        second.ColorFilter.Should().BeSameAs(first.ColorFilter);
        second.ImageFilter.Should().BeSameAs(first.ImageFilter);
        second.PathEffect.Should().BeSameAs(first.PathEffect);
        first.Typeface.Should().NotBeSameAs(sharedTypeface);
        first.Shader.Should().NotBeSameAs(sharedShader);
        first.ColorFilter.Should().NotBeSameAs(sharedColorFilter);
        first.ImageFilter.Should().NotBeSameAs(sharedImageFilter);
        first.PathEffect.Should().NotBeSameAs(sharedPathEffect);
    }

    [Fact]
    public void sk_image_filter_deep_clone_preserves_shared_filters_and_images()
    {
        //Arrange
        var sharedImage = CloneTestData.CreateImage();
        var filterA = GfxImageFilter.CreateImage(sharedImage, GfxRect.Create(0, 0, 10, 10), GfxRect.Create(0, 0, 10, 10), GfxFilterQuality.High);
        var filterB = GfxImageFilter.CreateImage(sharedImage, GfxRect.Create(1, 1, 8, 8), GfxRect.Create(1, 1, 8, 8), GfxFilterQuality.Low);
        var merge = GfxImageFilter.CreateMerge(new[] { filterA, filterB, filterA });

        //Act + Assert
        var clone = merge.DeepClone();
        var mergeClone = clone.Should().BeOfType<MergeImageFilter>().Which;
        var filters = mergeClone.Filters!;

        filters.Length.Should().Be(3);
        filters[2].Should().BeSameAs(filters[0]);
        filters[1].Should().NotBeSameAs(filters[0]);

        var imageFilterA = filters[0].Should().BeOfType<ImageImageFilter>().Which;
        var imageFilterB = filters[1].Should().BeOfType<ImageImageFilter>().Which;
        imageFilterB.Image.Should().BeSameAs(imageFilterA.Image);
        imageFilterA.Image.Should().NotBeSameAs(sharedImage);
    }

    [Fact]
    public void sk_shader_deep_clone_preserves_shared_picture()
    {
        //Arrange
        var sharedPicture = CloneTestData.CreatePicture();
        var shaderA = GfxShader.CreatePicture(sharedPicture, GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp, GfxMatrix.Identity, GfxRect.Create(0, 0, 10, 10));
        var shaderB = GfxShader.CreatePicture(sharedPicture, GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat, GfxMatrix.Identity, GfxRect.Create(1, 1, 9, 9));

        var paintA = new GfxPaint { Shader = shaderA };
        var paintB = new GfxPaint { Shader = shaderB };

        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        canvas.DrawPath(CloneTestData.CreatePath(), paintA);
        canvas.DrawPath(CloneTestData.CreatePath(), paintB);

        //Act
        var clone = canvas.DeepClone();
        //Assert
        var shaderCloneA = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which.Paint!.Shader.Should().BeOfType<PictureShader>().Which;
        var shaderCloneB = clone.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which.Paint!.Shader.Should().BeOfType<PictureShader>().Which;

        shaderCloneB.Should().NotBeSameAs(shaderCloneA);
        shaderCloneB.Src.Should().BeSameAs(shaderCloneA.Src);
        shaderCloneA.Src.Should().NotBeSameAs(sharedPicture);
    }

    [Fact]
    public void sk_picture_recorder_deep_clone_preserves_shared_canvas_resources()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var sharedPath = CloneTestData.CreatePath();
        var sharedPaint = CloneTestData.CreatePaint();

        canvas.DrawPath(sharedPath, sharedPaint);
        canvas.DrawPath(sharedPath, sharedPaint);

        //Act
        var clone = recorder.DeepClone();
        //Assert
        var first = clone.RecordingCanvas!.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        var second = clone.RecordingCanvas!.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which;

        second.Path.Should().BeSameAs(first.Path);
        second.Paint.Should().BeSameAs(first.Paint);
        first.Path.Should().NotBeSameAs(sharedPath);
        first.Paint.Should().NotBeSameAs(sharedPaint);
    }

    [Fact]
    public void shared_commands_list_deep_clone_preserves_list_identity_across_canvas_and_picture()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        canvas.DrawPath(CloneTestData.CreatePath(), CloneTestData.CreatePaint());

        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), canvas.Commands);

        var context = CreateCloneContext();
        var canvasClone = DeepCloneWithContext(canvas, context);
        //Act
        var pictureClone = DeepCloneWithContext(picture, context);

        //Assert
        pictureClone.Commands.Should().BeSameAs(canvasClone.Commands);
        canvasClone.Commands.Should().NotBeSameAs(canvas.Commands);
    }

    private static object CreateCloneContext()
    {
        var type = typeof(GfxPaint).Assembly.GetType("CodeBrix.GraphicsCore.Svg.ShimSkia.CloneContext", throwOnError: true);
        type.Should().NotBeNull();
        return Activator.CreateInstance(type!, nonPublic: true)!;
    }

    private static T DeepCloneWithContext<T>(T instance, object context)
    {
        var method = instance!.GetType().GetMethod(
            "DeepClone",
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            types: new[] { context.GetType() },
            modifiers: null);

        method.Should().NotBeNull();
        return (T)method!.Invoke(instance, new[] { context })!;
    }
}
