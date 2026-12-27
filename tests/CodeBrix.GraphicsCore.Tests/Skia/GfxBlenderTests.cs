using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxBlenderTests
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void same_blend_mode_returns_same_blender_instance()
	{
		//Arrange
		var blender1 = GfxBlender.CreateBlendMode(GfxBlendMode.Src);
		//Act
		var blender2 = GfxBlender.CreateBlendMode(GfxBlendMode.Src);

		//Assert
		blender2.Should().BeSameAs(blender1);
	}

	[Fact]
	public void blend_mode_blender_is_not_disposed()
	{
		//Act
		var blender = GfxBlender.CreateBlendMode(GfxBlendMode.Src);
		//Act + Assert
		GfxObject.GetInstance<GfxBlender>(blender.Handle, out _).Should().BeTrue();

		blender.Dispose();
		GfxObject.GetInstance<GfxBlender>(blender.Handle, out _).Should().BeTrue();
	}

	[Fact]
	public void arithmetic_blend_mode_blender_is_blend_mode_blender()
	{
		//Arrange
		var blendmode = GfxBlender.CreateBlendMode(GfxBlendMode.Src);

		//Act
		var arithmetic = GfxBlender.CreateArithmetic(0, 1, 0, 0, false);

		//Assert
		arithmetic.Should().BeSameAs(blendmode);
	}

	[Fact]
	public void invalid_blend_mode_throws_argument_exception()
		=> FluentActions.Invoking(() => GfxBlender.CreateBlendMode((GfxBlendMode)100)).Should().ThrowExactly<ArgumentOutOfRangeException>();

	[Fact]
	public void all_valid_blend_modes_create_blender()
	{
		// Verify that all valid blend mode enum values can create blenders
		// This test ensures the static constructor properly initializes all blend modes
		// even when reflection is disabled (AoT compatibility)
		foreach (GfxBlendMode mode in Enum.GetValues(typeof(GfxBlendMode)))
		{
			var blender = GfxBlender.CreateBlendMode(mode);
			blender.Should().NotBeNull();
		}
	}

	public abstract class SurfaceTestBase : GfxTest
	{
		protected GfxSurface Surface { get; set; }

		protected GfxImageInfo Info { get; set; }

		protected abstract void CreateSurface(int width, int height);

		// Both paths draw the same blend, so they must agree. Raster is
		// deterministic and agrees exactly; on a GPU the blend-mode and blender
		// paths compile to different shaders and round independently.
		protected virtual int ChannelTolerance => 0;

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_using_opaque_color(GfxBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColor(p, false), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColor(p, false), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_usingransparent_color(GfxBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColor(p, true), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColor(p, true), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_using_opaque_shader(GfxBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColorShader(p, false), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColorShader(p, false), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		[Theory]
		[MemberData(nameof(GetAllBlendModes))]
		public void blender_matches_blend_mode_when_usingransparent_shader(GfxBlendMode mode)
		{
			//Act + Assert
			var blendModeColor = GetColor(p => ApplyColorShader(p, true), p => ApplyBlendMode(p, mode));
			var blenderColor = GetColor(p => ApplyColorShader(p, true), p => ApplyBlender(p, mode));
			AssertSimilarColor(blendModeColor, blenderColor, ChannelTolerance);
		}

		private GfxColor GetColor(Action<GfxPaint> applyColor, Action<GfxPaint> applyBlend)
		{
			// Draw a solid red pixel.
			using var paint = new GfxPaint
			{
				Shader = null,
				Color = GfxColors.Red,
				Blender = null,
				BlendMode = GfxBlendMode.Src,
			};
			Surface.Canvas.DrawRect(GfxRect.Create(1, 1), paint);

			// Draw a blue pixel on top of it, using the passed-in blend mode.
			applyColor(paint);
			applyBlend(paint);
			Surface.Canvas.DrawRect(GfxRect.Create(1, 1), paint);

			// Read the pixels out of the surface and into the bitmap.
			using var bmp = new GfxBitmap(new GfxImageInfo(1, 1));
			Surface.ReadPixels(bmp.Info, bmp.GetPixels(), bmp.RowBytes, 0, 0);

			// Get the pixel color.
			return bmp.GetPixel(0, 0);
		}

		private static void ApplyBlendMode(GfxPaint paint, GfxBlendMode mode) =>
			paint.BlendMode = mode;

		private static void ApplyBlender(GfxPaint paint, GfxBlendMode mode) =>
			paint.Blender = GetRuntimeBlenderForBlendMode(mode);

		private static void ApplyColor(GfxPaint paint, bool useTransparent)
		{
			var alpha = GetAlpha(useTransparent);
			paint.Color = new GfxColor(0x00, 0x00, 0xFF, alpha);
		}

		private static void ApplyColorShader(GfxPaint paint, bool useTransparent)
		{
			// Install a different color in the paint, to ensure we're using the shader
			paint.Color = GfxColors.Green;

			var alpha = GetAlpha(useTransparent);
			paint.Shader = GfxShader.CreateColor(new GfxColor(0x00, 0x00, 0xFF, alpha));
		}

		private static byte GetAlpha(bool useTransparent) =>
			useTransparent ? (byte)0x80 : (byte)0xFF;

		public static IEnumerable<object[]> GetAllBlendModes()
		{
			foreach (GfxBlendMode mode in Enum.GetValues(typeof(GfxBlendMode)))
				yield return new object[] { mode };
		}

		private static GfxBlender GetRuntimeBlenderForBlendMode(GfxBlendMode mode)
		{
			using var builder = GfxRuntimeEffect.BuildBlender(
				"""
				uniform blender b;
				half4 main(half4 src, half4 dst) {
					return b.eval(src, dst);
				}
				""");

			builder.Effect.Should().NotBeNull();

			builder.Children["b"] = GfxBlender.CreateBlendMode(mode);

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

			Info = new GfxImageInfo(width, height, GfxColorType.Rgba8888);
			Surface = GfxSurface.Create(Info);
		}

		public void Dispose()
		{
			Surface.Dispose();
		}
	}
}
