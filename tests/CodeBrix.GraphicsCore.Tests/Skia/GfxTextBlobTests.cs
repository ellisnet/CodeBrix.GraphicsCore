using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxTextBlobTests : GfxTest
{
	[Fact]
	public void test_empty_builder_returns_null()
	{
		//Arrange
		var builder = new GfxTextBlobBuilder();

		//Act
		var blob = builder.Build();

		//Assert
		blob.Should().BeNull();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void runs_allocate_no_positions()
	{
		//Arrange
		var font = new GfxFont();

		using var builder = new GfxTextBlobBuilder();

		//Act
		var run = builder.AllocateRun(font, 100, 0, 0);
		//Act + Assert
		run.Glyphs.Length.Should().Be(100);

		using var blob = builder.Build();
		blob.Should().NotBeNull();
	}

	[Fact]
	public void raw_runs_allocate_no_positions()
	{
		//Arrange
		var font = new GfxFont();

		using var builder = new GfxTextBlobBuilder();

		//Act
		var run = builder.AllocateRawRun(font, 100, 0, 0);
		//Act + Assert
		run.Glyphs.Length.Should().Be(100);
		run.Positions.Length.Should().Be(0);
		run.Text.Length.Should().Be(0);

		using var blob = builder.Build();
		blob.Should().NotBeNull();
	}

	[Fact]
	public void rotation_scale_run_uses_explicit_bounds()
	{
		//Arrange
		var font = new GfxFont();
		var glyphs = font.GetGlyphs("AB");
		var bounds = GfxRect.Create(10, 20, 30, 40);

		using var builder = new GfxTextBlobBuilder();

		var run = builder.AllocateRotationScaleRun(font, glyphs.Length, bounds);
		glyphs.CopyTo(run.Glyphs);
		new[]
		{
			GfxRotationScaleMatrix.CreateTranslation(1000, 1000),
			GfxRotationScaleMatrix.CreateTranslation(2000, 2000),
		}.CopyTo(run.Positions);

		//Act
		using var blob = builder.Build();
		//Assert
		blob.Bounds.Should().Be(bounds);
	}

	[Fact]
	public void text_runs_allocate_text_span()
	{
		//Arrange
		var font = new GfxFont();

		using var builder = new GfxTextBlobBuilder();

		//Act
		var run = builder.AllocateTextRun(font, 100, 0, 0, 50);
		//Act + Assert
		run.Glyphs.Length.Should().Be(100);
		run.Text.Length.Should().Be(50);

		using var blob = builder.Build();
		blob.Should().NotBeNull();
	}

	[Fact]
	public void raw_text_runs_allocate_text_span()
	{
		//Arrange
		var font = new GfxFont();

		using var builder = new GfxTextBlobBuilder();

		//Act
		var run = builder.AllocateRawTextRun(font, 100, 0, 0, 50);
		//Act + Assert
		run.Glyphs.Length.Should().Be(100);
		run.Text.Length.Should().Be(50);

		using var blob = builder.Build();
		blob.Should().NotBeNull();
	}

	[Fact]
	public void test_explicit_bounds()
	{
		//Arrange
		var builder = new GfxTextBlobBuilder();
		//Act
		var font = new GfxFont();

		//Assert
		{
			var blob = builder.Build();
			blob.Should().BeNull();
		}

		{
			var r1 = GfxRect.Create(10, 10, 20, 20);
			builder.AllocateRun(font, 16, 0, 0, r1);
			var blob = builder.Build();
			blob.Bounds.Should().Be(r1);
		}

		{
			var r1 = GfxRect.Create(10, 10, 20, 20);
			builder.AllocateHorizontalRun(font, 16, 0, r1);
			var blob = builder.Build();
			blob.Bounds.Should().Be(r1);
		}

		{
			var r1 = GfxRect.Create(10, 10, 20, 20);
			builder.AllocatePositionedRun(font, 16, r1);
			var blob = builder.Build();
			blob.Bounds.Should().Be(r1);
		}

		{
			var r1 = GfxRect.Create(10, 10, 20, 20);
			var r2 = GfxRect.Create(15, 20, 50, 50);
			var r3 = GfxRect.Create(0, 5, 10, 5);

			builder.AllocateRun(font, 16, 0, 0, r1);
			builder.AllocateHorizontalRun(font, 16, 0, r2);
			builder.AllocatePositionedRun(font, 16, r3);

			var blob = builder.Build();
			blob.Bounds.Should().Be(GfxRect.Create(0, 5, 65, 65));
		}

		{
			var blob = builder.Build();
			blob.Should().BeNull();
		}
	}

	[Fact]
	public void test_implicit_bounds()
	{
		//Arrange
		var builder = new GfxTextBlobBuilder();

		var font = new GfxFont();
		font.Size = 0;

		var txt = "BOOO";
		var glyphs = font.GetGlyphs(txt);

		builder.AddPositionedRun(glyphs, font, new GfxPoint[glyphs.Length]);

		//Act
		var blob = builder.Build();
		//Assert
		blob.Bounds.IsEmpty.Should().BeTrue();
	}

	[Fact]
	public unsafe void test_positioned_run_is_both_points_and_floats()
	{
		//Arrange
		var font = new GfxFont();

		var builder = new GfxTextBlobBuilder();
		var run = builder.AllocatePositionedRun(font, 3);

		var positions = new[] { new GfxPoint(1, 2), new GfxPoint(3, 4), new GfxPoint(5, 6) };
		var positionsRaw = new float[] { 1, 2, 3, 4, 5, 6 };

		run.SetPositions(positions);

		//Act
		var span = run.Positions;
		//Act + Assert
		span.ToArray().Should().Equal(positions);

		var floats = new float[6];
		Marshal.Copy((IntPtr)run.internalBuffer.pos, floats, 0, 6);
		floats.Should().Equal(positionsRaw);
	}
}
