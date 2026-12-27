using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxShaderTests : GfxTest
{
	[Theory]
	[InlineData(null)]
	[InlineData(new[] { 0f, 0.3f, 1f })]
	[InlineData(new[] { 0f, 0f, 1f })]
	[InlineData(new[] { 0f, 1f, 1f })]
	public void can_draw_with_create_linear_gradient_shader(float[] colorPositions)
	{
		//Act + Assert
		var size = 160;
		var colors = new[] { GfxColors.Blue, GfxColors.Yellow, GfxColors.Green };

		using var bitmap = new GfxBitmap(new GfxImageInfo(size, size));
		using var canvas = new GfxCanvas(bitmap);
		using var p = new GfxPaint
		{
			Shader = GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, colorPositions, GfxShaderTileMode.Clamp)
		};

		canvas.DrawRect(GfxRect.Create(size, size), p);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(new[] { 0f, 0.3f, 1f })]
	[InlineData(new[] { 0f, 0f, 1f })]
	[InlineData(new[] { 0f, 1f, 1f })]
	public void can_draw_with_create_linear_gradient_shader_color_f(float[] colorPositions)
	{
		//Act + Assert
		var size = 160;
		var colors = new GfxColorF[] { GfxColors.Blue, GfxColors.Yellow, GfxColors.Green };
		using var colorspace = GfxColorSpace.CreateSrgb();

		using var bitmap = new GfxBitmap(new GfxImageInfo(size, size));
		using var canvas = new GfxCanvas(bitmap);
		using var p = new GfxPaint
		{
			Shader = GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, colorspace, colorPositions, GfxShaderTileMode.Clamp)
		};

		canvas.DrawRect(GfxRect.Create(size, size), p);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void linear_shader_draw_color_correctly()
	{
		//Arrange
		var size = 160;
		var colors = new[] { GfxColors.Blue, GfxColors.Gray, GfxColors.Gray, GfxColors.Red };
		var positions = new[] { 0.1f, 0.4f, 0.6f, 0.9f };

		using var bitmap = new GfxBitmap(new GfxImageInfo(size, size));
		using var canvas = new GfxCanvas(bitmap);
		using var p = new GfxPaint
		{
			Shader = GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, positions, GfxShaderTileMode.Clamp)
		};

		//Act
		canvas.DrawRect(GfxRect.Create(size, size), p);

		//Assert
		bitmap.GetPixel(1, 0).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(80, 0).Should().Be(GfxColors.Gray);
		bitmap.GetPixel(159, 0).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void linear_shader_draw_color_f_correctly()
	{
		//Arrange
		var size = 160;
		var colors = new GfxColorF[] { GfxColors.Blue, GfxColors.Gray, GfxColors.Gray, GfxColors.Red };
		var positions = new[] { 0.1f, 0.4f, 0.6f, 0.9f };
		using var colorspace = GfxColorSpace.CreateSrgb();

		using var bitmap = new GfxBitmap(new GfxImageInfo(size, size));
		using var canvas = new GfxCanvas(bitmap);
		using var p = new GfxPaint
		{
			Shader = GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, colorspace, positions, GfxShaderTileMode.Clamp)
		};

		//Act
		canvas.DrawRect(GfxRect.Create(size, size), p);

		//Assert
		bitmap.GetPixel(1, 0).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(80, 0).Should().Be(GfxColors.Gray);
		bitmap.GetPixel(159, 0).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void linear_gradient_with_incorrect_color_positions_throws()
	{
		//Arrange
		var colors = new[] { GfxColors.Blue, GfxColors.Yellow, GfxColors.Green };
		//Act
		var pos = new float[] { 0f, 0.1f, 0.2f, 0.3f, 0.4f, 1f };

		//Assert
		FluentActions.Invoking(() => GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, pos, GfxShaderTileMode.Clamp)).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void linear_gradient_with_incorrect_color_positions_throws_color_f()
	{
		//Arrange
		var colors = new GfxColorF[] { GfxColors.Blue, GfxColors.Yellow, GfxColors.Green };
		var pos = new float[] { 0f, 0.1f, 0.2f, 0.3f, 0.4f, 1f };
		//Act
		using var colorspace = GfxColorSpace.CreateSrgb();

		//Assert
		FluentActions.Invoking(() => GfxShader.CreateLinearGradient(new GfxPoint(10, 10), new GfxPoint(150, 10), colors, colorspace, pos, GfxShaderTileMode.Clamp)).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void can_draw_with_create_sweep_gradient_shader()
	{
		//Act + Assert
		var size = 160;
		var colors = new[] { GfxColors.Blue, GfxColors.Yellow, GfxColors.Green };
		var pos = new[] { 0.0f, 0.25f, 0.50f };
		var modes = new[] { GfxShaderTileMode.Clamp, GfxShaderTileMode.Repeat, GfxShaderTileMode.Mirror };

		var angles = new[] {
			(start: -330, end: -270),
			(start:   30, end:   90),
			(start:  390, end:  450),
			(start:  -30, end:  800),
		};

		using var bitmap = new GfxBitmap(new GfxImageInfo(690, 512));
		using var canvas = new GfxCanvas(bitmap);
		using var p = new GfxPaint();

		var r = GfxRect.Create(size, size);

		foreach (var mode in modes)
		{
			using (new GfxAutoCanvasRestore(canvas, true))
			{
				foreach (var (start, end) in angles)
				{
					p.Shader = GfxShader.CreateSweepGradient(new GfxPoint(size / 2f, size / 2f), colors, pos, mode, start, end);

					canvas.DrawRect(r, p);
					canvas.Translate(size * 1.1f, 0);
				}
			}

			canvas.Translate(0, size * 1.1f);
		}
	}

	[Fact]
	public void can_draw_with_create_picture_shader()
	{
		//Act + Assert
		var breakSize = new GfxSize(50, 10);
		var breakRect = GfxRect.Create(breakSize);
		var indentHalf = 2;
		var tile = GfxRect.Create(0, 0, breakSize.Width * 2 + indentHalf * 4, breakSize.Height * 2 + indentHalf * 4);

		using var bitmap = new GfxBitmap(new GfxImageInfo((int)(breakSize.Width * 5 + indentHalf * 2 * 5), (int)(breakSize.Height * 5 + indentHalf * 2 * 5)));
		using var canvas = new GfxCanvas(bitmap);
		using var pictureRecorder = new GfxPictureRecorder();
		using var pictureCanvas = pictureRecorder.BeginRecording(tile);
		using var pictureBreak = new GfxPaint { Color = GfxColors.DarkRed, Style = GfxPaintStyle.Fill };

		pictureCanvas.Translate(indentHalf, indentHalf);
		pictureCanvas.DrawRect(breakRect, pictureBreak);
		pictureCanvas.Translate(breakSize.Width + indentHalf * 2, 0);
		pictureCanvas.DrawRect(breakRect, pictureBreak);
		pictureCanvas.Translate(-(breakSize.Width * 1.5F + indentHalf * 3), breakSize.Height + indentHalf * 2);
		pictureCanvas.DrawRect(breakRect, pictureBreak);
		pictureCanvas.Translate(breakSize.Width + indentHalf * 2, 0);
		pictureCanvas.DrawRect(breakRect, pictureBreak);
		pictureCanvas.Translate(breakSize.Width + indentHalf * 2, 0);
		pictureCanvas.DrawRect(breakRect, pictureBreak);

		using var picture = pictureRecorder.EndRecording();

		using var p = new GfxPaint
		{
			Shader = GfxShader.CreatePicture(picture, GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat, GfxMatrix.Identity, tile)
		};
		var r = GfxRect.Create(bitmap.Width, bitmap.Height);
		canvas.DrawRect(r, p);
	}
}
