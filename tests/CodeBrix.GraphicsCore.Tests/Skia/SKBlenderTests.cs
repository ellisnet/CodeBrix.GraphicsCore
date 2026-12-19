using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKBlenderTests
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void same_blend_mode_returns_same_blender_instance()
	{
		//Arrange
		var blender1 = SKBlender.CreateBlendMode(SKBlendMode.Src);
		//Act
		var blender2 = SKBlender.CreateBlendMode(SKBlendMode.Src);

		//Assert
		blender2.Should().BeSameAs(blender1);
	}

	[Fact]
	public void blend_mode_blender_is_not_disposed()
	{
		//Act
		var blender = SKBlender.CreateBlendMode(SKBlendMode.Src);
		//Act + Assert
		SKObject.GetInstance<SKBlender>(blender.Handle, out _).Should().BeTrue();

		blender.Dispose();
		SKObject.GetInstance<SKBlender>(blender.Handle, out _).Should().BeTrue();
	}

	[Fact]
	public void arithmetic_blend_mode_blender_is_blend_mode_blender()
	{
		//Arrange
		var blendmode = SKBlender.CreateBlendMode(SKBlendMode.Src);

		//Act
		var arithmetic = SKBlender.CreateArithmetic(0, 1, 0, 0, false);

		//Assert
		arithmetic.Should().BeSameAs(blendmode);
	}

	[Fact]
	public void invalid_blend_mode_throws_argument_exception()
		=> FluentActions.Invoking(() => SKBlender.CreateBlendMode((SKBlendMode)100)).Should().ThrowExactly<ArgumentOutOfRangeException>();

	[Fact]
	public void all_valid_blend_modes_create_blender()
	{
		// Verify that all valid blend mode enum values can create blenders
		// This test ensures the static constructor properly initializes all blend modes
		// even when reflection is disabled (AoT compatibility)
		foreach (SKBlendMode mode in Enum.GetValues(typeof(SKBlendMode)))
		{
			var blender = SKBlender.CreateBlendMode(mode);
			blender.Should().NotBeNull();
		}
	}

	public abstract class SurfaceTestBase : SKTest
	{
		protected SKSurface Surface { get; set; }

		protected SKImageInfo Info { get; set; }

		protected abstract void CreateSurface(int width, int height);

		// Both paths draw the same blend, so they must agree. Raster is
		// deterministic and agrees exactly; on a GPU the blend-mode and blender
		// paths compile to different shaders and round independently.
		protected virtual int ChannelTolerance => 0;

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_using_opaque_color(SKBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColor(p, false), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColor(p, false), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_usingransparent_color(SKBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColor(p, true), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColor(p, true), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_using_opaque_shader(SKBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColorShader(p, false), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColorShader(p, false), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_usingransparent_shader(SKBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColorShader(p, true), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColorShader(p, true), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		private SKColor GetColor(Action<SKPaint> applyColor, Action<SKPaint> applyBlend)
		{
			// Draw a solid red pixel.
			using var paint = new SKPaint
			{
				Shader = null,
				Color = SKColors.Red,
				Blender = null,
				BlendMode = SKBlendMode.Src,
			};
			Surface.Canvas.DrawRect(SKRect.Create(1, 1), paint);

			// Draw a blue pixel on top of it, using the passed-in blend mode.
			applyColor(paint);
			applyBlend(paint);
			Surface.Canvas.DrawRect(SKRect.Create(1, 1), paint);

			// Read the pixels out of the surface and into the bitmap.
			using var bmp = new SKBitmap(new SKImageInfo(1, 1));
			Surface.ReadPixels(bmp.Info, bmp.GetPixels(), bmp.RowBytes, 0, 0);

			// Get the pixel color.
			return bmp.GetPixel(0, 0);
		}

		private static void ApplyBlendMode(SKPaint paint, SKBlendMode mode) =>
			paint.BlendMode = mode;

		private static void ApplyBlender(SKPaint paint, SKBlendMode mode) =>
			paint.Blender = GetRuntimeBlenderForBlendMode(mode);

		private static void ApplyColor(SKPaint paint, bool useTransparent)
		{
			var alpha = GetAlpha(useTransparent);
			paint.Color = new SKColor(0x00, 0x00, 0xFF, alpha);
		}

		private static void ApplyColorShader(SKPaint paint, bool useTransparent)
		{
			// Install a different color in the paint, to ensure we're using the shader
			paint.Color = SKColors.Green;

			var alpha = GetAlpha(useTransparent);
			paint.Shader = SKShader.CreateColor(new SKColor(0x00, 0x00, 0xFF, alpha));
		}

		private static byte GetAlpha(bool useTransparent) =>
			useTransparent ? (byte)0x80 : (byte)0xFF;

		public static IEnumerable<object[]> GetAllBlendModes()
		{
			foreach (SKBlendMode mode in Enum.GetValues(typeof(SKBlendMode)))
				yield return new object[] { mode };
		}

		private static SKBlender GetRuntimeBlenderForBlendMode(SKBlendMode mode)
		{
			using var builder = SKRuntimeEffect.BuildBlender(
				"""
				uniform blender b;
				half4 main(half4 src, half4 dst) {
					return b.eval(src, dst);
				}
				""");

			builder.Effect.Should().NotBeNull();

			builder.Children["b"] = SKBlender.CreateBlendMode(mode);

			return builder.Build();
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Gpu)]
	public unsafe class Raster : SurfaceTestBase, IDisposable
	{
		public Raster()
		{
			CreateSurface(1, 1);
		}

		protected override void CreateSurface(int width, int height)
		{
			Surface?.Dispose();

			Info = new SKImageInfo(width, height, SKColorType.Rgba8888);
			Surface = SKSurface.Create(Info);
		}

		public void Dispose()
		{
			Surface.Dispose();
		}
	}
}
