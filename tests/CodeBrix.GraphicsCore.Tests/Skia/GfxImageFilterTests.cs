using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxImageFilterTests : GfxTest
{
	[Fact]
	public void merge_filter_accepts_null_filter_array()
	{
		//Act
		var filter = GfxImageFilter.CreateMerge(new GfxImageFilter[] { null });
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void merge_filter_accepts_null_params()
	{
		//Act
		var filter = GfxImageFilter.CreateMerge((GfxImageFilter)null, null);
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void shader_filter_accepts_null_params()
	{
		//Act
		var filter = GfxImageFilter.CreateShader(null);
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void create_empty_returns_non_null()
	{
		//Act
		using var filter = GfxImageFilter.CreateEmpty();
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void create_empty_returns_new_instance_each_time()
	{
		//Arrange
		using var filter1 = GfxImageFilter.CreateEmpty();
		//Act
		using var filter2 = GfxImageFilter.CreateEmpty();
		//Assert
		filter1.Should().NotBeNull();
		filter2.Should().NotBeNull();
		filter2.Handle.Should().NotBe(filter1.Handle);
	}

	[Fact]
	public void create_empty_can_be_composed_with_other_filters()
	{
		//Arrange
		using var empty = GfxImageFilter.CreateEmpty();
		using var blur = GfxImageFilter.CreateBlur(5, 5);
		//Act
		using var composed = GfxImageFilter.CreateCompose(blur, empty);
		//Assert
		composed.Should().NotBeNull();
	}

	[Fact]
	public void create_empty_can_be_used_as_input_to_compose()
	{
		//Arrange
		using var empty1 = GfxImageFilter.CreateEmpty();
		using var empty2 = GfxImageFilter.CreateEmpty();
		//Act
		using var composed = GfxImageFilter.CreateCompose(empty1, empty2);
		//Assert
		composed.Should().NotBeNull();
	}

	[Fact]
	public void create_empty_discards_drawn_content()
	{
		//Arrange
		const int size = 64;
		var info = new GfxImageInfo(size, size, GfxColorType.Rgba8888, GfxAlphaType.Premul);
		//Act
		var rect = new GfxRect(10, 10, 50, 50);

		//Act + Assert
		// Draws a red rectangle on a blue background using the given image
		// filter and returns the resulting pixel at the rectangle's center.
		// The surface is explicitly cleared to blue so the result never relies
		// on the surface being zero-initialized.
		GfxColor RenderCenterPixel(GfxImageFilter filter)
		{
			using var surface = GfxSurface.Create(info);
			surface.Should().NotBeNull();

			surface.Canvas.Clear(GfxColors.Blue);

			using var paint = new GfxPaint
			{
				Color = GfxColors.Red,
				ImageFilter = filter
			};
			surface.Canvas.DrawRect(rect, paint);

			using var image = surface.Snapshot();
			image.Should().NotBeNull();
			using var pixmap = image.PeekPixels();
			pixmap.Should().NotBeNull();

			return pixmap.GetPixelColor(32, 32);
		}

		// Without a filter the red rectangle is drawn normally, proving the
		// draw itself produces visible content.
		RenderCenterPixel(null).Should().Be(GfxColors.Red);

		// With the empty filter the red rectangle is replaced by transparent
		// black, so the blue background shows through unchanged.
		using var emptyFilter = GfxImageFilter.CreateEmpty();
		RenderCenterPixel(emptyFilter).Should().Be(GfxColors.Blue);
	}

	[Fact]
	public void crop_filter_returns_non_null()
	{
		//Arrange
		var rect = new GfxRect(10, 10, 100, 100);
		//Act
		using var filter = GfxImageFilter.CreateCrop(rect);
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void crop_filter_with_tile_mode_returns_non_null()
	{
		//Arrange
		var rect = new GfxRect(10, 10, 100, 100);
		//Act
		using var filter = GfxImageFilter.CreateCrop(rect, GfxShaderTileMode.Clamp);
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void crop_filter_accepts_null_input()
	{
		//Arrange
		var rect = new GfxRect(10, 10, 100, 100);
		//Act
		using var filter = GfxImageFilter.CreateCrop(rect, GfxShaderTileMode.Decal, null);
		//Assert
		filter.Should().NotBeNull();
	}

	[Fact]
	public void crop_filter_composes_with_blur()
	{
		//Arrange
		using var blur = GfxImageFilter.CreateBlur(5, 5);
		var rect = new GfxRect(10, 10, 100, 100);
		//Act
		using var crop = GfxImageFilter.CreateCrop(rect, GfxShaderTileMode.Decal, blur);
		//Assert
		crop.Should().NotBeNull();
	}

	[Fact]
	public void crop_filter_with_different_tile_modes()
	{
		//Arrange
		using var bitmap = new GfxBitmap(200, 200);
		using var canvas = new GfxCanvas(bitmap);
		using var paint = new GfxPaint();

		var cropRect = new GfxRect(50, 50, 150, 150);

		// Test Decal mode - outside crop rect should be transparent (background color preserved)
		canvas.Clear(GfxColors.Blue);
		//Act
		using (var decal = GfxImageFilter.CreateCrop(cropRect, GfxShaderTileMode.Decal, null))
		{
			paint.ImageFilter = decal;
			paint.Color = GfxColors.Red;
			canvas.DrawRect(new GfxRect(0, 0, 200, 200), paint);
		}
		//Act + Assert
		bitmap.GetPixel(10, 10).Should().Be(GfxColors.Blue); // Outside = blue (Decal transparency)
		bitmap.GetPixel(100, 100).Should().Be(GfxColors.Red); // Inside = red

		// Test Clamp mode - edges should extend beyond crop rect
		canvas.Clear(GfxColors.Blue);
		using (var clamp = GfxImageFilter.CreateCrop(cropRect, GfxShaderTileMode.Clamp, null))
		{
			paint.ImageFilter = clamp;
			paint.Color = GfxColors.Green;
			canvas.DrawRect(new GfxRect(0, 0, 200, 200), paint);
		}
		bitmap.GetPixel(10, 10).Should().Be(GfxColors.Green); // Outside = green (Clamp extends)
		bitmap.GetPixel(100, 100).Should().Be(GfxColors.Green); // Inside = green

		// Test Repeat mode - creates non-null filter
		using var repeat = GfxImageFilter.CreateCrop(cropRect, GfxShaderTileMode.Repeat, null);
		repeat.Should().NotBeNull();

		// Test Mirror mode - creates non-null filter
		using var mirror = GfxImageFilter.CreateCrop(cropRect, GfxShaderTileMode.Mirror, null);
		mirror.Should().NotBeNull();
	}

	[Fact]
	public void crop_filter_renders_correctly()
	{
		//Arrange
		using var bitmap = new GfxBitmap(200, 200);
		using var canvas = new GfxCanvas(bitmap);
		using var paint = new GfxPaint();

		canvas.Clear(GfxColors.White);

		// Create a crop rect that only includes the center 100x100 area
		var cropRect = new GfxRect(50, 50, 150, 150);
		using var crop = GfxImageFilter.CreateCrop(cropRect, GfxShaderTileMode.Decal, null);
		paint.ImageFilter = crop;
		paint.Color = GfxColors.Red;

		//Act
		// Draw a large rect, but it should be cropped
		canvas.DrawRect(new GfxRect(0, 0, 200, 200), paint);

		//Assert
		// Check that pixels outside the crop rect are white (transparent/not drawn)
		bitmap.GetPixel(25, 25).Should().Be(GfxColors.White);  // Top-left, outside crop
		bitmap.GetPixel(175, 175).Should().Be(GfxColors.White);  // Bottom-right, outside crop

		// Pixels inside the crop rect should be red
		bitmap.GetPixel(100, 100).Should().Be(GfxColors.Red);  // Center, inside crop
	}
}
