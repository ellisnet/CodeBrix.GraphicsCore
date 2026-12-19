using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKCanvasTests
{
    private static SKCanvas CreateCanvas()
    {
        var recorder = new SKPictureRecorder();
        return recorder.BeginRecording(SKRect.Create(0, 0, 10, 10));
    }

    [Fact]
    public void set_matrix_adds_command_and_updates_matrix()
    {
        //Arrange
        var canvas = CreateCanvas();
        var delta = SKMatrix.CreateTranslation(5, 5);
        //Act
        canvas.SetMatrix(delta);
        //Assert
        canvas.TotalMatrix.Should().Be(delta);
        var cmd = canvas.Commands!.Single().Should().BeOfType<SetMatrixCanvasCommand>().Which;
        cmd.DeltaMatrix.Should().Be(delta);
        cmd.TotalMatrix.Should().Be(delta);
    }

    [Fact]
    public void save_and_restore_record_commands()
    {
        //Arrange
        var canvas = CreateCanvas();
        //Act + Assert
        var count = canvas.Save();
        count.Should().Be(1);
        canvas.Restore();
        canvas.Commands!.Count.Should().Be(2);
        var save = canvas.Commands![0].Should().BeOfType<SaveCanvasCommand>().Which;
        save.Count.Should().Be(0);
        var restore = canvas.Commands![1].Should().BeOfType<RestoreCanvasCommand>().Which;
        restore.Count.Should().Be(0);
    }

    [Fact]
    public void draw_picture_records_command()
    {
        //Arrange
        var canvas = CreateCanvas();
        var picture = new SKPicture(
            SKRect.Create(0, 0, 5, 5),
            new List<CanvasCommand> { new SaveCanvasCommand(0) });

        //Act
        canvas.DrawPicture(picture);

        //Assert
        var command = canvas.Commands!.Single().Should().BeOfType<DrawPictureCanvasCommand>().Which;
        command.Picture.Should().BeSameAs(picture);
    }
}
