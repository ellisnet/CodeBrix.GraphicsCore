using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// An object that uses native memory of another one keeps that one from being collected, and gives it up when it is
/// dropped itself. Disposing the owner frees the memory at once all the same.
/// </summary>
public sealed class GfxNativeOwnerTests : GfxTest
{
	private static readonly GfxImageInfo Info = new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul);

	public GfxNativeOwnerTests() =>
		SkipOnMono();

	[Fact]
	public void canvas_keeps_its_raster_surface() =>
		KeepsItsOwner(
			() =>
			{
				var surface = GfxSurface.Create(Info);
				return (surface.Canvas, new WeakReference(surface));
			},
			canvas =>
			{
				canvas.Clear(GfxColors.Red);
				var surface = canvas.Surface;
				ReferenceEquals(surface.Canvas, canvas).Should().BeTrue();
				ColorOf(surface).Should().Be(GfxColors.Red);
			});

	[Fact]
	public void disposed_surface_frees_its_pixels_while_its_canvas_is_referenced()
	{
		//Arrange
		using var pixels = new NativePixels();
		var released = false;
		var surface = GfxSurface.Create(Info, pixels.Address, Info.RowBytes, (_, _) => released = true, null);
		var canvas = surface.Canvas;

		//Act
		surface.Dispose();
		Action use = () => canvas.Save();

		//Assert
		released.Should().BeTrue();
		canvas.Handle.Should().Be(IntPtr.Zero);
		use.Should().Throw<ObjectDisposedException>();
	}

	[Fact]
	public void pixels_of_the_application_are_released_when_surface_and_canvas_are_dropped()
	{
		//Arrange
		using var pixels = new NativePixels();
		var released = new StrongBox<bool>();

		//Act
		var whileTheCanvasIsThere = DropTheCanvas(pixels.Address, released);
		CollectGarbage();

		//Assert
		whileTheCanvasIsThere.Should().BeFalse();
		released.Value.Should().BeTrue();

		[MethodImpl(MethodImplOptions.NoInlining)]
		static bool DropTheCanvas(IntPtr address, StrongBox<bool> released)
		{
			var canvas = MakeTheCanvas(address, released);
			CollectGarbage();
			var early = released.Value;
			canvas.Clear(GfxColors.Red);
			GC.KeepAlive(canvas);
			return early;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static GfxCanvas MakeTheCanvas(IntPtr address, StrongBox<bool> released) =>
			GfxSurface.Create(Info, address, Info.RowBytes, (_, _) => released.Value = true, null).Canvas;
	}

	[Fact]
	public void surface_does_not_keep_a_pixmap_over_pixels_of_the_application()
	{
		//Arrange
		using var pixels = new NativePixels();

		//Act
		using var surface = Make(pixels.Address, out var pixmap);
		CollectGarbage();

		//Assert
		pixmap.IsAlive.Should().BeFalse();
		surface.Canvas.Clear(GfxColors.Red);
		ColorOf(surface).Should().Be(GfxColors.Red);

		[MethodImpl(MethodImplOptions.NoInlining)]
		static GfxSurface Make(IntPtr address, out WeakReference weak)
		{
			var pixmap = new GfxPixmap(Info, address);
			weak = new WeakReference(pixmap);
			return GfxSurface.Create(pixmap);
		}
	}

	[Fact]
	public void surface_over_the_pixels_of_a_bitmap_keeps_the_bitmap() =>
		KeepsItsOwner(
			() =>
			{
				var bitmap = RedBitmap();
				return (GfxSurface.Create(bitmap.PeekPixels()).Canvas, new WeakReference(bitmap));
			},
			canvas => ColorOf(canvas.Surface).Should().Be(GfxColors.Red));

	[Fact]
	public void image_over_the_pixels_of_a_bitmap_keeps_the_bitmap() =>
		KeepsItsOwner(
			() =>
			{
				var bitmap = RedBitmap();
				return (GfxImage.FromPixels(bitmap.PeekPixels()), new WeakReference(bitmap));
			},
			image =>
			{
				using var pixmap = image.PeekPixels();
				pixmap.GetPixelColor(3, 3).Should().Be(GfxColors.Red);
			});

	[Fact]
	public void picture_of_an_image_over_the_pixels_of_a_bitmap_keeps_the_bitmap() =>
		KeepsItsOwner(
			() =>
			{
				var bitmap = RedBitmap();
				var image = GfxImage.FromPixels(bitmap.PeekPixels());
				using var recorder = new GfxPictureRecorder();
				recorder.BeginRecording(Info.Rect).DrawImage(image, 0, 0, GfxSamplingOptions.Default);
				return (recorder.EndRecording(), new WeakReference(bitmap));
			},
			picture =>
			{
				using var surface = GfxSurface.Create(Info);
				surface.Canvas.DrawPicture(picture);
				ColorOf(surface).Should().Be(GfxColors.Red);
			});

	[Fact]
	public void image_over_the_pixels_of_a_bitmap_still_calls_the_release_delegate_of_the_application()
	{
		//Arrange
		using var bitmap = RedBitmap();
		using var pixmap = bitmap.PeekPixels();
		object given = null;

		//Act
		GfxImage.FromPixels(pixmap, (_, context) => given = context, "context").Dispose();

		//Assert
		given.Should().Be("context");
	}

	[Fact]
	public void bitmap_with_the_pixels_of_another_one_keeps_that_bitmap() =>
		KeepsItsOwner(
			() =>
			{
				var bitmap = RedBitmap();
				var other = new GfxBitmap();
				other.InstallPixels(bitmap.PeekPixels()).Should().BeTrue();
				return (new GfxCanvas(other), new WeakReference(bitmap));
			},
			canvas => canvas.Clear(GfxColors.Blue));

	[Fact]
	public void surface_properties_keep_their_surface() =>
		KeepsItsOwner(
			() =>
			{
				using var given = new GfxSurfaceProperties(GfxSurfacePropsFlags.UseDeviceIndependentFonts, GfxPixelGeometry.RgbVertical);
				var surface = GfxSurface.Create(Info, given);
				return (surface.SurfaceProperties, new WeakReference(surface));
			},
			properties =>
			{
				properties.PixelGeometry.Should().Be(GfxPixelGeometry.RgbVertical);
				properties.Flags.Should().Be(GfxSurfacePropsFlags.UseDeviceIndependentFonts);
			});

	[Fact]
	public void recording_canvas_keeps_its_picture_recorder() =>
		KeepsItsOwner(
			() =>
			{
				var recorder = new GfxPictureRecorder();
				return (recorder.BeginRecording(Info.Rect), new WeakReference(recorder));
			},
			canvas => canvas.Clear(GfxColors.Red));

	[Fact]
	public void page_canvas_keeps_its_document() =>
		KeepsItsOwner(
			() =>
			{
				var document = GfxDocument.CreatePdf(new GfxDynamicMemoryWStream());
				return (document.BeginPage(64, 64), new WeakReference(document));
			},
			canvas => canvas.Clear(GfxColors.Red));

	[Fact]
	public void n_way_canvas_keeps_its_canvases_and_their_surfaces() =>
		KeepsItsOwner(
			() =>
			{
				var surface = GfxSurface.Create(Info);
				var several = new GfxNWayCanvas(64, 64);
				several.AddCanvas(surface.Canvas);
				return (several, new WeakReference(surface));
			},
			several => several.Clear(GfxColors.Red));

	[Fact]
	public void overdraw_canvas_keeps_its_canvas() =>
		KeepsItsOwner(
			() =>
			{
				var canvas = new GfxCanvas(RedBitmap());
				return (new GfxOverdrawCanvas(canvas), new WeakReference(canvas));
			},
			overdraw =>
			{
				using var paint = new GfxPaint();
				overdraw.DrawRect(1, 1, 9, 9, paint);
			});

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void n_way_canvas_gives_up_a_canvas_it_no_longer_draws_to(bool all)
	{
		//Arrange
		using var several = new GfxNWayCanvas(64, 64);
		using var surface = GfxSurface.Create(Info);
		several.AddCanvas(surface.Canvas);

		//Act
		var canvas = AddTwice(several);
		CollectGarbage();
		var added = canvas.IsAlive;
		Remove(several, canvas, all);
		CollectGarbage();
		var removedOnce = canvas.IsAlive;
		if (!all) Remove(several, canvas, all);
		CollectGarbage();
		several.Clear(GfxColors.Red);

		//Assert
		added.Should().BeTrue();
		removedOnce.Should().Be(!all);
		canvas.IsAlive.Should().BeFalse();
		(ColorOf(surface) == GfxColors.Red).Should().Be(!all);

		[MethodImpl(MethodImplOptions.NoInlining)]
		static WeakReference AddTwice(GfxNWayCanvas several)
		{
			var canvas = new GfxCanvas(RedBitmap());
			several.AddCanvas(canvas);
			several.AddCanvas(canvas);
			return new WeakReference(canvas);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void Remove(GfxNWayCanvas several, WeakReference canvas, bool all)
		{
			if (all) several.RemoveAll();
			else several.RemoveCanvas((GfxCanvas)canvas.Target);
		}
	}

	[Fact]
	public void run_buffer_keeps_its_builder() =>
		KeepsItsOwner(
			() =>
			{
				using var font = new GfxFont();
				var builder = new GfxTextBlobBuilder();
				return (builder.AllocatePositionedRun(font, 100), new WeakReference(builder));
			},
			run =>
			{
				run.Glyphs.Fill(7);
				run.Glyphs.ToArray().Should().OnlyContain(glyph => glyph == 7);
			});

	[Fact]
	public void document_dropped_with_its_stream_writes_nothing_more()
	{
		//Arrange
		var output = new MemoryStream();

		//Act
		var written = DropADocument(output);
		CollectGarbage();

		//Assert
		written.Should().BeGreaterThan(0);
		output.Length.Should().Be(written);

		[MethodImpl(MethodImplOptions.NoInlining)]
		static long DropADocument(Stream output)
		{
			var document = GfxDocument.CreatePdf(output);
			document.BeginPage(64, 64).Clear(GfxColors.Red);
			return output.Length;
		}
	}

	[Fact]
	public void dropped_document_is_finished_when_the_application_has_its_stream()
	{
		//Arrange
		var output = new MemoryStream();
		using var stream = new GfxManagedWStream(output);

		//Act
		DropADocument(stream);
		CollectGarbage();

		//Assert
		Encoding.ASCII.GetString(output.ToArray()).TrimEnd().Should().EndWith("%%EOF");

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DropADocument(GfxWStream stream) =>
			GfxDocument.CreatePdf(stream).BeginPage(64, 64).Clear(GfxColors.Red);
	}

	[Fact]
	public void svg_canvas_dropped_with_its_stream_writes_nothing_more()
	{
		//Arrange
		var output = new MemoryStream();

		//Act
		var written = DropACanvas(output);
		CollectGarbage();

		//Assert
		output.Length.Should().Be(written);

		[MethodImpl(MethodImplOptions.NoInlining)]
		static long DropACanvas(Stream output)
		{
			GfxSvgCanvas.Create(Info.Rect, output).Clear(GfxColors.Red);
			return output.Length;
		}
	}

	[Fact]
	public void dropped_svg_canvas_is_finished_when_the_application_has_its_stream()
	{
		//Arrange
		var output = new MemoryStream();
		using var stream = new GfxManagedWStream(output);

		//Act
		DropACanvas(stream);
		CollectGarbage();

		//Assert
		Encoding.UTF8.GetString(output.ToArray()).TrimEnd().Should().EndWith("</svg>");

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DropACanvas(GfxWStream stream) =>
			GfxSvgCanvas.Create(Info.Rect, stream).Clear(GfxColors.Red);
	}

	// The owner is there while the object is, the object works, and both go together.
	private static void KeepsItsOwner<T>(Func<(T Object, WeakReference Owner)> make, Action<T> use)
		where T : class
	{
		var owner = UseAndDrop(make, use);
		CollectGarbage();
		owner.IsAlive.Should().BeFalse();
	}

	// Not inlined, so that no register or stack slot of the caller keeps the object alive.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static WeakReference UseAndDrop<T>(Func<(T Object, WeakReference Owner)> make, Action<T> use)
		where T : class
	{
		var (made, owner) = make();
		CollectGarbage();
		owner.IsAlive.Should().BeTrue();
		use(made);
		GC.KeepAlive(made);
		return owner;
	}

	private static GfxBitmap RedBitmap()
	{
		var bitmap = new GfxBitmap(Info);
		bitmap.Erase(GfxColors.Red);
		return bitmap;
	}

	private static GfxColor ColorOf(GfxSurface surface)
	{
		using var pixmap = surface.PeekPixels();
		return pixmap.GetPixelColor(3, 3);
	}

	// Pixels the application owns.
	private sealed class NativePixels : IDisposable
	{
		public IntPtr Address { get; } = Marshal.AllocHGlobal(Info.BytesSize);

		public void Dispose() =>
			Marshal.FreeHGlobal(Address);
	}
}
