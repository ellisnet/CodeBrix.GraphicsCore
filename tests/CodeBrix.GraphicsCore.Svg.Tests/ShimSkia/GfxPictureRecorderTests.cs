using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxPictureRecorderTests
{
    [Fact]
    public void begin_and_end_recording_works()
    {
        //Arrange
        var recorder = new GfxPictureRecorder();
        var rect = GfxRect.Create(0, 0, 10, 10);
        //Act + Assert
        var canvas = recorder.BeginRecording(rect);
        canvas.Should().NotBeNull();
        canvas.TotalMatrix.Should().Be(GfxMatrix.Identity);
        canvas.Save();

        var picture = recorder.EndRecording();
        picture.CullRect.Should().Be(rect);
        picture.Commands.Should().NotBeNull();
        picture.Commands.Should().ContainSingle();
        picture.Commands![0].Should().BeOfType<SaveCanvasCommand>();
        recorder.CullRect.Should().Be(GfxRect.Empty);
        recorder.RecordingCanvas.Should().BeNull();
    }
}
