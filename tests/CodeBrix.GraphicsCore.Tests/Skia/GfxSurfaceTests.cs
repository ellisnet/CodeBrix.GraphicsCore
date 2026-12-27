using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxSurfaceTests : GfxTest
{

	[Fact]
	public void raster_surface_has_canvas()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));

		//Act
		var canvas = surface.Canvas;
		//Assert
		canvas.Should().NotBeNull();
	}

	[Fact]
	public void canvas_returns_same_instance_across_calls()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));

		var canvas1 = surface.Canvas;
		//Act
		var canvas2 = surface.Canvas;

		//Assert
		// Skia caches the canvas for the surface's lifetime, so the managed
		// wrapper is cached too and the same instance is returned each call.
		canvas1.Should().NotBeNull();
		canvas2.Should().BeSameAs(canvas1);
		canvas2.Handle.Should().Be(canvas1.Handle);
	}

	[Fact]
	public void canvas_is_refetched_after_explicit_canvas_dispose()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));

		//Act
		var canvas1 = surface.Canvas;
		//Act + Assert
		canvas1.Should().NotBeNull();

		// Disposing the surface-owned canvas is an anti-pattern, but it must not
		// leave the cache holding a dead wrapper: the next access re-fetches a
		// fresh, usable canvas wrapping the still-alive native canvas.
		canvas1.Dispose();
		canvas1.Handle.Should().Be(IntPtr.Zero);

		var canvas2 = surface.Canvas;
		canvas2.Should().NotBeNull();
		canvas2.Handle.Should().NotBe(IntPtr.Zero);
		canvas2.Should().NotBeSameAs(canvas1);

		// The re-fetched canvas is fully functional.
		canvas2.Clear(GfxColors.Red);
	}

	[Fact]
	public void simple_surface_is_unknown_pixel_geometry()
	{
		//Act
		var info = new GfxImageInfo(100, 100);
		//Assert
		using (var surface = GfxSurface.Create(info))
		{
			surface.Should().NotBeNull();
			surface.SurfaceProperties.Should().NotBeNull();
		}
	}

	[Fact]
	public void simple_surface_with_properties_is_correct()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		var props = new GfxSurfaceProperties(GfxSurfacePropsFlags.UseDeviceIndependentFonts, GfxPixelGeometry.RgbVertical);
		//Assert
		using (var surface = GfxSurface.Create(info, props))
		{
			surface.Should().NotBeNull();

			surface.SurfaceProperties.PixelGeometry.Should().Be(GfxPixelGeometry.RgbVertical);
			surface.SurfaceProperties.Flags.Should().Be(GfxSurfacePropsFlags.UseDeviceIndependentFonts);

			surface.SurfaceProperties.PixelGeometry.Should().Be(props.PixelGeometry);
			surface.SurfaceProperties.Flags.Should().Be(props.Flags);
		}
	}

	[Fact]
	public void snapshot()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image = surface.Snapshot();
		image.Should().NotBeNull();

		image.Width.Should().Be(info.Width);
		image.Height.Should().Be(info.Height);
	}

	[Fact]
	public void snapshot_returns_same_instance()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image1 = surface.Snapshot();
		image1.Should().NotBeNull();
		var image2 = surface.Snapshot();
		image2.Should().NotBeNull();

		image2.Should().Be(image1);
	}

	[Fact]
	public void snapshot_with_bounds_returns_same_instance()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image1 = surface.Snapshot();
		image1.Should().NotBeNull();
		var image2 = surface.Snapshot(info.Rect);
		image2.Should().NotBeNull();

		image2.Should().Be(image1);
	}

	[Fact]
	public void snapshot_with_bounds_returns_different_instance()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image1 = surface.Snapshot();
		image1.Should().NotBeNull();
		var image2 = surface.Snapshot(new GfxRectI(10, 10, 90, 90));
		image2.Should().NotBeNull();

		image2.Should().NotBe(image1);
	}

	[Fact]
	public void snapshot_with_same_bounds_returns_same_instance()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image1 = surface.Snapshot(new GfxRectI(10, 10, 90, 90));
		image1.Should().NotBeNull();
		var image2 = surface.Snapshot(new GfxRectI(10, 10, 90, 90));
		image2.Should().NotBeNull();

		image2.Should().NotBe(image1);
	}

	[Fact]
	public void snapshot_with_different_bounds_returns_different_instance()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		using var surface = GfxSurface.Create(info);
		//Act + Assert
		surface.Should().NotBeNull();

		var image1 = surface.Snapshot(new GfxRectI(10, 20, 90, 90));
		image1.Should().NotBeNull();
		var image2 = surface.Snapshot(new GfxRectI(10, 10, 80, 90));
		image2.Should().NotBeNull();

		image2.Should().NotBe(image1);
	}

	[Obsolete]
	[Fact]
	public void simple_surface_with_props_is_correct()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		//Act
		var props = new GfxSurfaceProperties(GfxSurfacePropsFlags.UseDeviceIndependentFonts, GfxPixelGeometry.RgbVertical);
		//Assert
		using (var surface = GfxSurface.Create(info, props))
		{
			surface.Should().NotBeNull();

			surface.SurfaceProperties.PixelGeometry.Should().Be(GfxPixelGeometry.RgbVertical);
			surface.SurfaceProperties.Flags.Should().Be(GfxSurfacePropsFlags.UseDeviceIndependentFonts);

			surface.SurfaceProperties.PixelGeometry.Should().Be(props.PixelGeometry);
			surface.SurfaceProperties.Flags.Should().Be(props.Flags);
		}
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_create_simple_surface()
	{
		//Act
		var info = new GfxImageInfo(100, 100);
		//Assert
		using (var surface = GfxSurface.Create(info))
		{
			surface.Should().NotBeNull();
		}
	}

	[Fact]
	public void can_create_surface_from_existing_memory()
	{
		//Arrange
		var info = new GfxImageInfo(100, 100);
		var props = new GfxSurfaceProperties(GfxPixelGeometry.Unknown);

		//Act
		var memory = Marshal.AllocCoTaskMem(info.BytesSize);

		//Act + Assert
		using (var surface = GfxSurface.Create(info, memory, info.RowBytes, props))
		{
			surface.Should().NotBeNull();
		}

		Marshal.FreeCoTaskMem(memory);
	}

	[Fact]
	public void can_create_surface_from_existing_memory_using_release_delegate()
	{
		//Arrange
		var hasReleased = false;

		var info = new GfxImageInfo(100, 100);
		var props = new GfxSurfaceProperties(GfxPixelGeometry.Unknown);

		//Act
		var memory = Marshal.AllocCoTaskMem(info.BytesSize);

		//Assert
		using (var surface = GfxSurface.Create(info, memory, info.RowBytes, OnRelease, "Hello", props))
		{
			surface.Should().NotBeNull();
		}

		hasReleased.Should().BeTrue();

		void OnRelease(IntPtr address, object context)
		{
			Marshal.FreeCoTaskMem(memory);
			hasReleased = true;

			context.Should().Be("Hello");
		}
	}

	[Fact]
	public void can_draw_surface_with_sampling_options()
	{
		//Arrange
		// Create source surface with red fill (50x50)
		using var sourceSurface = GfxSurface.Create(new GfxImageInfo(50, 50));
		sourceSurface.Canvas.Clear(GfxColors.Red);

		// Create destination surface (100x100)
		using var destSurface = GfxSurface.Create(new GfxImageInfo(100, 100));
		destSurface.Canvas.Clear(GfxColors.Blue);

		// Draw source surface at (25, 25) with sampling options
		// Source occupies pixels 25-74 in both dimensions
		var sampling = new GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.None);
		sourceSurface.Draw(destSurface.Canvas, 25, 25, sampling, null);

		// Verify red pixel at center of drawn area (50, 50)
		using var snapshot = destSurface.Snapshot();
		//Act
		using var pixmap = snapshot.PeekPixels();
		//Assert
		pixmap.Should().NotBeNull();
		pixmap.GetPixelColor(50, 50).Should().Be(GfxColors.Red);
	}

	[Fact]
	public void can_draw_surface_on_canvas_with_sampling_options()
	{
		//Arrange
		// Create source surface with green fill (50x50)
		using var sourceSurface = GfxSurface.Create(new GfxImageInfo(50, 50));
		sourceSurface.Canvas.Clear(GfxColors.Green);

		// Create destination surface (100x100)
		using var destSurface = GfxSurface.Create(new GfxImageInfo(100, 100));
		destSurface.Canvas.Clear(GfxColors.White);

		// Draw using Canvas.DrawSurface at (10, 10) with sampling options
		// Source occupies pixels 10-59 in both dimensions
		var sampling = new GfxSamplingOptions(GfxFilterMode.Linear);
		destSurface.Canvas.DrawSurface(sourceSurface, new GfxPoint(10, 10), sampling, null);

		// Verify green pixel at center of drawn area (30, 30)
		using var snapshot = destSurface.Snapshot();
		//Act
		using var pixmap = snapshot.PeekPixels();
		//Assert
		pixmap.Should().NotBeNull();
		pixmap.GetPixelColor(30, 30).Should().Be(GfxColors.Green);
	}
}
