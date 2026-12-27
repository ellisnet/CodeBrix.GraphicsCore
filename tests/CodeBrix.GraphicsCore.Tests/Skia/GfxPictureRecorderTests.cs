using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxPictureRecorderTests : GfxTest
{
	[Fact]
	public void can_create_recorder()
	{
		//Act + Assert
		var recorder = new GfxPictureRecorder();

		recorder.Dispose();
	}

	[Fact]
	public void can_begin_recording()
	{
		//Act + Assert
		using var recorder = new GfxPictureRecorder();

		recorder.BeginRecording(GfxRect.Create(100, 100));
	}

	[Fact]
	public void disposing_canvas_before_recorder_does_not_crash()
	{
		//Act + Assert
		var recorder = new GfxPictureRecorder();

		var canvas = recorder.BeginRecording(GfxRect.Create(100, 100));
		canvas.DrawColor(GfxColors.Blue);
		canvas.Dispose();

		recorder.Dispose();
	}

	[InlineData(true)]
	[InlineData(false)]
	[Theory]
	public void can_create_recorder_and_draw_on_canvas(bool useRTree)
	{
		//Arrange
		var cullRect = GfxRect.Create(100, 100);

		using var recorder = new GfxPictureRecorder();

		var canvas = recorder.BeginRecording(cullRect, useRTree);
		canvas.DrawColor(GfxColors.Blue);

		//Act
		using var picture = recorder.EndRecording();
		//Assert
		picture.Should().NotBeNull();
		picture.CullRect.Should().Be(cullRect);
	}

	[InlineData(true)]
	[InlineData(false)]
	[Theory]
	public void can_create_drawable_from_recorder(bool useRTree)
	{
		//Arrange
		var cullRect = GfxRect.Create(100, 100);

		using var recorder = new GfxPictureRecorder();
		var canvas = recorder.BeginRecording(cullRect, useRTree);

		canvas.DrawColor(GfxColors.Blue);

		//Act
		using var drawable = recorder.EndRecordingAsDrawable();
		//Assert
		drawable.Should().NotBeNull();
		drawable.Bounds.Should().Be(cullRect);
	}

	[InlineData(false, 0, 0, 100, 100)]
	[InlineData(true, 20, 20, 60, 60)]
	[Theory]
	public void using_r_tree_clips_operations(bool useRTree, int x, int y, int w, int h)
	{
		//Arrange
		using var recorder = new GfxPictureRecorder();
		var canvas = recorder.BeginRecording(GfxRect.Create(100, 100), useRTree);

		canvas.DrawRect(60, 60, 20, 20, new());
		canvas.DrawRect(20, 20, 20, 20, new());
		
		//Act
		using var picture = recorder.EndRecording();

		//Assert
		picture.CullRect.Should().Be(GfxRect.Create(x, y, w, h));
	}
}
