using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneCommandTests
{
    [Fact]
    public void path_command_deep_clone_copies_value_commands()
    {
        //Act
        var commands = new PathCommand[]
        {
            new AddCirclePathCommand(1, 2, 3),
            new AddOvalPathCommand(GfxRect.Create(1, 2, 3, 4)),
            new AddRectPathCommand(GfxRect.Create(2, 3, 4, 5)),
            new AddRoundRectPathCommand(GfxRect.Create(3, 4, 5, 6), 1, 2),
            new ArcToPathCommand(1, 2, 3, GfxPathArcSize.Large, GfxPathDirection.Clockwise, 4, 5),
            new ClosePathCommand(),
            new CubicToPathCommand(1, 2, 3, 4, 5, 6),
            new LineToPathCommand(7, 8),
            new MoveToPathCommand(9, 10),
            new QuadToPathCommand(11, 12, 13, 14)
        };

        //Assert
        foreach (var command in commands)
        {
            var clone = command.DeepClone();
            clone.Should().BeOfType(command.GetType());
            clone.Should().NotBeSameAs(command);
            clone.Should().Be(command);
        }
    }

    [Fact]
    public void path_command_deep_clone_clones_poly_points()
    {
        //Arrange
        var points = new List<GfxPoint> { new GfxPoint(1, 2), new GfxPoint(3, 4) };
        PathCommand command = new AddPolyPathCommand(points, true);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<AddPolyPathCommand>().Which;

        typed.Points.Should().NotBeSameAs(points);
        typed.Points.Should().Equal(points);
        typed.Close.Should().BeTrue();
    }

    [Fact]
    public void canvas_command_deep_clone_copies_value_commands()
    {
        //Act
        var commands = new CanvasCommand[]
        {
            new ClipRectCanvasCommand(GfxRect.Create(1, 2, 3, 4), GfxClipOperation.Difference, true),
            new RestoreCanvasCommand(2),
            new SaveCanvasCommand(3),
            new SetMatrixCanvasCommand(GfxMatrix.CreateScale(2, 3), GfxMatrix.CreateTranslation(4, 5))
        };

        //Assert
        foreach (var command in commands)
        {
            var clone = command.DeepClone();
            clone.Should().BeOfType(command.GetType());
            clone.Should().NotBeSameAs(command);
            clone.Should().Be(command);
        }
    }

    [Fact]
    public void canvas_command_deep_clone_clones_clip_path()
    {
        //Arrange
        var clipPath = CloneTestData.CreateClipPath();
        CanvasCommand command = new ClipPathCanvasCommand(clipPath, GfxClipOperation.Intersect, true);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ClipPathCanvasCommand>().Which;

        typed.Operation.Should().Be(GfxClipOperation.Intersect);
        typed.Antialias.Should().BeTrue();
        typed.ClipPath.Should().NotBeSameAs(clipPath);
        typed.ClipPath!.Clips.Should().NotBeSameAs(clipPath.Clips);
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_image()
    {
        //Arrange
        var image = CloneTestData.CreateImage();
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new DrawImageCanvasCommand(image, GfxRect.Create(0, 0, 10, 10), GfxRect.Create(1, 1, 5, 5), paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawImageCanvasCommand>().Which;

        typed.Image.Should().NotBeSameAs(image);
        typed.Paint.Should().NotBeSameAs(paint);
        typed.Image!.Data.Should().NotBeSameAs(image.Data);
        typed.Source.Should().Be(GfxRect.Create(0, 0, 10, 10));
        typed.Dest.Should().Be(GfxRect.Create(1, 1, 5, 5));
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_path()
    {
        //Arrange
        var path = CloneTestData.CreatePath();
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new DrawPathCanvasCommand(path, paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawPathCanvasCommand>().Which;

        typed.Path.Should().NotBeSameAs(path);
        typed.Paint.Should().NotBeSameAs(paint);
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_picture()
    {
        //Arrange
        var nestedPicture = new GfxPicture(
            GfxRect.Create(0, 0, 10, 10),
            new List<CanvasCommand>
            {
                new DrawPathCanvasCommand(CloneTestData.CreatePath(), CloneTestData.CreatePaint())
            });
        CanvasCommand command = new DrawPictureCanvasCommand(nestedPicture);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawPictureCanvasCommand>().Which;

        typed.Picture.Should().NotBeSameAs(nestedPicture);
        typed.Picture!.Commands.Should().NotBeSameAs(nestedPicture.Commands);
        typed.Picture.Commands![0].Should().BeOfType<DrawPathCanvasCommand>();
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_text_blob()
    {
        //Arrange
        var textBlob = CloneTestData.CreateTextBlob();
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new DrawTextBlobCanvasCommand(textBlob, 1, 2, paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawTextBlobCanvasCommand>().Which;

        typed.TextBlob.Should().NotBeSameAs(textBlob);
        typed.Paint.Should().NotBeSameAs(paint);
        typed.TextBlob!.Points.Should().NotBeSameAs(textBlob.Points);
        typed.X.Should().Be(1);
        typed.Y.Should().Be(2);
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_text()
    {
        //Arrange
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new DrawTextCanvasCommand("Text", 1, 2, paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawTextCanvasCommand>().Which;

        typed.Text.Should().Be("Text");
        typed.X.Should().Be(1);
        typed.Y.Should().Be(2);
        typed.Paint.Should().NotBeSameAs(paint);
    }

    [Fact]
    public void canvas_command_deep_clone_clones_draw_text_on_path()
    {
        //Arrange
        var path = CloneTestData.CreatePath();
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new DrawTextOnPathCanvasCommand("Text", path, 1, 2, paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DrawTextOnPathCanvasCommand>().Which;

        typed.Path.Should().NotBeSameAs(path);
        typed.Paint.Should().NotBeSameAs(paint);
        typed.Text.Should().Be("Text");
        typed.HOffset.Should().Be(1);
        typed.VOffset.Should().Be(2);
    }

    [Fact]
    public void canvas_command_deep_clone_clones_save_layer()
    {
        //Arrange
        var paint = CloneTestData.CreatePaint();
        CanvasCommand command = new SaveLayerCanvasCommand(1, paint);

        //Act
        var clone = command.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<SaveLayerCanvasCommand>().Which;

        typed.Count.Should().Be(1);
        typed.Paint.Should().NotBeSameAs(paint);
    }
}
