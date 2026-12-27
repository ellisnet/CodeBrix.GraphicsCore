using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneCoreTests
{
    [Fact]
    public void sk_paint_clone_deep_clone_copies_properties_and_nested_objects()
    {
        //Act + Assert
        var paint = CloneTestData.CreatePaint();

        AssertPaintClone(paint, paint.Clone());
        AssertPaintClone(paint, paint.DeepClone());
    }

    [Fact]
    public void sk_path_clone_deep_clone_copies_commands()
    {
        //Act + Assert
        var path = CloneTestData.CreatePath();

        AssertPathClone(path, path.Clone());
        AssertPathClone(path, path.DeepClone());
    }

    [Fact]
    public void sk_image_clone_deep_clone_copies_data()
    {
        //Act + Assert
        var image = CloneTestData.CreateImage();

        AssertImageClone(image, image.Clone());
        AssertImageClone(image, image.DeepClone());
    }

    [Fact]
    public void sk_text_blob_clone_deep_clone_copies_points()
    {
        //Act + Assert
        var textBlob = CloneTestData.CreateTextBlob();

        AssertTextBlobClone(textBlob, textBlob.Clone());
        AssertTextBlobClone(textBlob, textBlob.DeepClone());
    }

    [Fact]
    public void sk_typeface_clone_deep_clone_copies_properties()
    {
        //Act + Assert
        var typeface = GfxTypeface.FromFamilyName("Test", GfxFontStyleWeight.Bold, GfxFontStyleWidth.Condensed, GfxFontStyleSlant.Italic);

        AssertTypefaceClone(typeface, typeface.Clone());
        AssertTypefaceClone(typeface, typeface.DeepClone());
    }

    [Fact]
    public void clip_path_clone_deep_clone_copies_nested_clips()
    {
        //Act + Assert
        var clipPath = CloneTestData.CreateClipPath();

        AssertClipPathClone(clipPath, clipPath.Clone());
        AssertClipPathClone(clipPath, clipPath.DeepClone());
    }

    [Fact]
    public void path_clip_clone_deep_clone_copies_nested_path()
    {
        //Act + Assert
        var pathClip = new PathClip
        {
            Path = CloneTestData.CreatePath(),
            Transform = GfxMatrix.CreateTranslation(2, 3),
            Clip = CloneTestData.CreateClipPath()
        };

        AssertPathClipClone(pathClip, pathClip.Clone());
        AssertPathClipClone(pathClip, pathClip.DeepClone());
    }

    [Fact]
    public void sk_picture_deep_clone_copies_commands()
    {
        //Arrange
        var picture = CloneTestData.CreatePicture();

        //Act
        var clone = picture.DeepClone();

        //Assert
        clone.Should().NotBeSameAs(picture);
        clone.CullRect.Should().Be(picture.CullRect);
        clone.Commands.Should().NotBeSameAs(picture.Commands);
        clone.Commands!.Count.Should().Be(picture.Commands!.Count);

        var originalCommand = picture.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        var clonedCommand = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        clonedCommand.Path.Should().NotBeSameAs(originalCommand.Path);
        clonedCommand.Paint.Should().NotBeSameAs(originalCommand.Paint);
    }

    [Fact]
    public void sk_canvas_clone_deep_clone_copies_commands_and_state()
    {
        //Act + Assert
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var paint = CloneTestData.CreatePaint();

        canvas.SetMatrix(GfxMatrix.CreateTranslation(1, 2));
        canvas.Save();
        canvas.SetMatrix(GfxMatrix.CreateScale(2, 3));
        canvas.DrawText("Clone", 1, 2, paint);

        AssertCanvasClone(canvas, canvas.Clone(), paint);
        AssertCanvasClone(canvas, canvas.DeepClone(), paint);
    }

    [Fact]
    public void sk_canvas_deep_clone_preserves_shared_path_and_paint()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var path = CloneTestData.CreatePath();
        var paint = CloneTestData.CreatePaint();

        canvas.DrawPath(path, paint);
        canvas.DrawPath(path, paint);

        //Act
        var clone = canvas.DeepClone();

        //Assert
        var first = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        var second = clone.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which;

        second.Path.Should().BeSameAs(first.Path);
        second.Paint.Should().BeSameAs(first.Paint);
        first.Path.Should().NotBeSameAs(path);
        first.Paint.Should().NotBeSameAs(paint);
    }

    [Fact]
    public void sk_canvas_deep_clone_preserves_shared_shader_across_paints()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 10, 10));
        var shader = GfxShader.CreateColor(new GfxColor(1, 2, 3, 4), GfxColorSpace.Srgb);
        var paintA = CloneTestData.CreatePaint();
        var paintB = CloneTestData.CreatePaint();
        paintA.Shader = shader;
        paintB.Shader = shader;

        canvas.DrawPath(CloneTestData.CreatePath(), paintA);
        canvas.DrawPath(CloneTestData.CreatePath(), paintB);

        //Act
        var clone = canvas.DeepClone();

        //Assert
        var first = clone.Commands![0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        var second = clone.Commands![1].Should().BeOfType<DrawPathCanvasCommand>().Which;

        second.Paint.Should().NotBeSameAs(first.Paint);
        first.Paint!.Shader.Should().NotBeSameAs(shader);
        second.Paint!.Shader.Should().BeSameAs(first.Paint.Shader);
    }

    [Fact]
    public void sk_picture_recorder_clone_deep_clone_copies_recording_canvas()
    {
        //Act + Assert
        var recorder = CloneTestData.CreateRecorderWithCommand();

        AssertRecorderClone(recorder, recorder.Clone());
        AssertRecorderClone(recorder, recorder.DeepClone());
    }

    private static void AssertPaintClone(GfxPaint original, GfxPaint clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.Style.Should().Be(original.Style);
        clone.IsAntialias.Should().Be(original.IsAntialias);
        clone.IsDither.Should().Be(original.IsDither);
        clone.StrokeWidth.Should().Be(original.StrokeWidth);
        clone.StrokeCap.Should().Be(original.StrokeCap);
        clone.StrokeJoin.Should().Be(original.StrokeJoin);
        clone.StrokeMiter.Should().Be(original.StrokeMiter);
        clone.TextSize.Should().Be(original.TextSize);
        clone.TextAlign.Should().Be(original.TextAlign);
        clone.LcdRenderText.Should().Be(original.LcdRenderText);
        clone.SubpixelText.Should().Be(original.SubpixelText);
        clone.TextEncoding.Should().Be(original.TextEncoding);
        clone.Color.Should().Be(original.Color);
        clone.BlendMode.Should().Be(original.BlendMode);
        clone.FilterQuality.Should().Be(original.FilterQuality);

        original.Typeface.Should().NotBeNull();
        clone.Typeface.Should().NotBeNull();
        clone.Typeface.Should().NotBeSameAs(original.Typeface);
        clone.Typeface!.FamilyName.Should().Be(original.Typeface!.FamilyName);
        clone.Typeface.FontWeight.Should().Be(original.Typeface.FontWeight);
        clone.Typeface.FontWidth.Should().Be(original.Typeface.FontWidth);
        clone.Typeface.FontSlant.Should().Be(original.Typeface.FontSlant);

        original.Shader.Should().NotBeNull();
        clone.Shader.Should().NotBeNull();
        clone.Shader.Should().NotBeSameAs(original.Shader);

        original.ColorFilter.Should().NotBeNull();
        clone.ColorFilter.Should().NotBeNull();
        clone.ColorFilter.Should().NotBeSameAs(original.ColorFilter);

        original.ImageFilter.Should().NotBeNull();
        clone.ImageFilter.Should().NotBeNull();
        clone.ImageFilter.Should().NotBeSameAs(original.ImageFilter);

        original.PathEffect.Should().NotBeNull();
        clone.PathEffect.Should().NotBeNull();
        clone.PathEffect.Should().NotBeSameAs(original.PathEffect);
    }

    private static void AssertPathClone(GfxPath original, GfxPath clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.FillType.Should().Be(original.FillType);
        clone.Commands.Should().NotBeSameAs(original.Commands);
        clone.Commands!.Count.Should().Be(original.Commands!.Count);

        var originalPoly = original.Commands.OfType<AddPolyPathCommand>().Single();
        var clonedPoly = clone.Commands.OfType<AddPolyPathCommand>().Single();
        clonedPoly.Points.Should().NotBeSameAs(originalPoly.Points);
        clonedPoly.Points.Should().Equal(originalPoly.Points);
    }

    private static void AssertImageClone(GfxImage original, GfxImage clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.Width.Should().Be(original.Width);
        clone.Height.Should().Be(original.Height);
        clone.Data.Should().NotBeSameAs(original.Data);
        clone.Data.Should().Equal(original.Data);
    }

    private static void AssertTextBlobClone(GfxTextBlob original, GfxTextBlob clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.Text.Should().Be(original.Text);
        clone.Points.Should().NotBeSameAs(original.Points);
        clone.Points.Should().Equal(original.Points);
    }

    private static void AssertTypefaceClone(GfxTypeface original, GfxTypeface clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.FamilyName.Should().Be(original.FamilyName);
        clone.FontWeight.Should().Be(original.FontWeight);
        clone.FontWidth.Should().Be(original.FontWidth);
        clone.FontSlant.Should().Be(original.FontSlant);
    }

    private static void AssertClipPathClone(ClipPath original, ClipPath clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.Transform.Should().Be(original.Transform);
        clone.Clips.Should().NotBeSameAs(original.Clips);
        clone.Clips!.Count.Should().Be(original.Clips!.Count);
        clone.Clip.Should().NotBeSameAs(original.Clip);
        clone.Clip!.Clips!.Count.Should().Be(original.Clip!.Clips!.Count);

        var originalClip = original.Clips[0];
        var clonedClip = clone.Clips[0];
        clonedClip.Should().NotBeSameAs(originalClip);
        clonedClip.Path.Should().NotBeSameAs(originalClip.Path);
        clonedClip.Transform.Should().Be(originalClip.Transform);
    }

    private static void AssertPathClipClone(PathClip original, PathClip clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.Transform.Should().Be(original.Transform);
        clone.Path.Should().NotBeSameAs(original.Path);
        clone.Clip.Should().NotBeSameAs(original.Clip);
        clone.Path!.Commands.Should().NotBeSameAs(original.Path!.Commands);
    }

    private static void AssertCanvasClone(GfxCanvas original, GfxCanvas clone, GfxPaint originalPaint)
    {
        clone.Should().NotBeSameAs(original);
        clone.TotalMatrix.Should().Be(original.TotalMatrix);
        clone.Commands.Should().NotBeSameAs(original.Commands);
        clone.Commands!.Count.Should().Be(original.Commands!.Count);

        var originalDrawText = original.Commands.Last().Should().BeOfType<DrawTextCanvasCommand>().Which;
        var clonedDrawText = clone.Commands.Last().Should().BeOfType<DrawTextCanvasCommand>().Which;
        clonedDrawText.Paint.Should().NotBeSameAs(originalDrawText.Paint);
        clonedDrawText.Paint.Should().NotBeSameAs(originalPaint);
        clonedDrawText.Text.Should().Be(originalDrawText.Text);

        clone.Restore();
        clone.TotalMatrix.Should().Be(GfxMatrix.CreateTranslation(1, 2));
    }

    private static void AssertRecorderClone(GfxPictureRecorder original, GfxPictureRecorder clone)
    {
        clone.Should().NotBeSameAs(original);
        clone.CullRect.Should().Be(original.CullRect);
        clone.RecordingCanvas.Should().NotBeSameAs(original.RecordingCanvas);
        clone.RecordingCanvas!.Commands.Should().NotBeSameAs(original.RecordingCanvas!.Commands);
        clone.RecordingCanvas.Commands!.Count.Should().Be(original.RecordingCanvas.Commands!.Count);
    }
}
