using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// What is left of a canvas when the native one ends: with its bitmap canvas, surface, document, picture recorder or GPU
/// recorder. Skia draws on through the address of a canvas that is gone, which ends the process or changes what now lies
/// there. So a failure here can be the end of the test process.
/// </summary>
public sealed class GfxCanvasEndTests : GfxTest, IDisposable
{
	private static readonly GfxImageInfo Info = new GfxImageInfo(16, 16, GfxColorType.Rgba8888, GfxAlphaType.Premul);

	// Made once for a test: a Debug build of the library records a stack trace for every object.
	private readonly GfxPaint red = new GfxPaint { Color = GfxColors.Red };
	private readonly GfxFont font = new GfxFont();

	public void Dispose()
	{
		red.Dispose();
		font.Dispose();
	}

	/// <summary>The objects a canvas can end with.</summary>
	public enum Kind
	{
		BitmapCanvas,
		Surface,
		SurfaceWithDisposedCanvasObject,
		PictureRecorder,
		Document,
		NWayCanvas,
		OverdrawCanvas,
	}

	private enum Step
	{
		EndTheTarget,
		RemoveTheTarget,
		RemoveAll,
		AddTheTarget,
		AddAnother,
		DisposeTheCanvas,
	}

	public static TheoryData<Kind, bool> Kinds()
	{
		var kinds = new TheoryData<Kind, bool>();
		foreach (var kind in Enum.GetValues<Kind>())
		{
			kinds.Add(kind, false);
			kinds.Add(kind, true);
		}
		return kinds;
	}

	[Theory]
	[MemberData(nameof(Kinds))]
	public void a_canvas_over_others_survives_every_order(Kind kind, bool overdraw)
	{
		using var anotherBitmap = new GfxBitmap(Info);
		using var another = new GfxCanvas(anotherBitmap);

		// After the canvas was disposed every call has to throw, so there one order is enough.
		foreach (var order in Permutations(Enum.GetValues<Step>()).DistinctBy(order => string.Join(",", order.TakeWhile(step => step != Step.DisposeTheCanvas))))
		{
			//Arrange
			var (target, owner) = Make(kind);
			var several = Over(target, overdraw);
			if (kind == Kind.SurfaceWithDisposedCanvasObject) target.Dispose();
			bool isAdded = false, isDisposed = false;

			foreach (var step in order)
			{
				//Act
				Action act = step switch
				{
					Step.EndTheTarget => owner.Dispose,
					Step.RemoveTheTarget => () => several.RemoveCanvas(target),
					Step.RemoveAll => several.RemoveAll,
					Step.AddTheTarget => () => several.AddCanvas(target),
					Step.AddAnother => () => several.AddCanvas(another),
					_ => several.Dispose,
				};
				isDisposed |= step == Step.DisposeTheCanvas;
				if (step == Step.AddAnother) isAdded = true;
				if (step == Step.RemoveAll) isAdded = false;
				anotherBitmap.Erase(GfxColors.Transparent);

				//Assert (without an assertion object for each of the many steps)
				if (isDisposed)
				{
					var throws = step != Step.DisposeTheCanvas && step != Step.EndTheTarget;
					if (ThrowsDisposed(act) != throws || !ThrowsDisposed(several.RemoveAll) || !ThrowsDisposed(() => several.Clear(GfxColors.Red))) Assert.Fail(Where());
				}
				else
				{
					act();
					DrawOn(several);
					var drawn = anotherBitmap.GetPixel(8, 8).Alpha != 0;
					if (drawn && !isAdded || !drawn && isAdded && !overdraw) Assert.Fail(Where());
				}

				string Where() => "after " + string.Join(", ", order) + " at " + step;
			}
			owner.Dispose();
		}
	}

	[Theory]
	[MemberData(nameof(Kinds))]
	public void the_other_canvases_go_on_when_one_ends(Kind kind, bool overdraw)
	{
		//Arrange
		using var bitmap = new GfxBitmap(Info);
		using var other = new GfxCanvas(bitmap);
		var (target, owner) = Make(kind);
		using var several = Over(target, overdraw);
		if (kind == Kind.SurfaceWithDisposedCanvasObject) target.Dispose();
		several.AddCanvas(other);
		bitmap.Erase(GfxColors.Transparent);

		//Act
		owner.Dispose();
		UseTheMemory();
		DrawOn(several);

		//Assert
		bitmap.GetPixel(8, 8).Alpha.Should().NotBe(0);
	}

	[Fact]
	public void an_overdraw_canvas_without_a_canvas_draws_nothing_and_takes_another_one()
	{
		//Arrange
		using var bitmap = new GfxBitmap(Info);
		using var canvas = new GfxCanvas(bitmap);
		using var overdraw = new GfxOverdrawCanvas(canvas);
		using var paint = new GfxPaint();

		//Act
		overdraw.RemoveCanvas(canvas);
		overdraw.DrawRect(0, 0, 16, 16, paint);
		var without = bitmap.GetPixel(8, 8).Alpha;
		overdraw.AddCanvas(canvas);
		overdraw.DrawRect(0, 0, 16, 16, paint);

		//Assert
		without.Should().Be(0);
		bitmap.GetPixel(8, 8).Alpha.Should().Be(1);
	}

	// The object is the application's to dispose; the native canvas belongs to the surface.
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void the_surface_is_drawn_and_kept_after_the_canvas_object_was_disposed(bool remove)
	{
		//Arrange
		using var bitmap = new GfxBitmap(Info);
		using var several = new GfxNWayCanvas(16, 16);
		var canvas = Add(several, bitmap);
		CollectGarbage();
		if (remove) several.RemoveCanvas(canvas);

		//Act
		DrawOn(several);

		//Assert
		bitmap.GetPixel(8, 8).Should().Be(remove ? GfxColor.Empty : GfxColors.Red);

		static GfxCanvas Add(GfxNWayCanvas several, GfxBitmap bitmap)
		{
			var surface = GfxSurface.Create(Info, bitmap.GetPixels(), bitmap.RowBytes);
			var canvas = surface.Canvas;
			several.AddCanvas(canvas);
			canvas.Dispose();
			return canvas;
		}
	}

	[Fact]
	public void a_canvas_that_was_lent_to_a_drawable_is_not_drawn_to_afterwards()
	{
		//Arrange
		using var several = new GfxNWayCanvas(16, 16);
		using var drawable = new AddingDrawable(several, DrawOn);
		using (var recorder = new GfxPictureRecorder())
		using (var surface = GfxSurface.Create(Info))
		{
			recorder.BeginRecording(Info.Rect).DrawDrawable(drawable, 0, 0);
			using var picture = recorder.EndRecordingAsDrawable();
			surface.Canvas.DrawDrawable(picture, 0, 0);
		}
		UseTheMemory();

		//Act
		Action draw = () => DrawOn(several);

		//Assert
		drawable.Drawn.Should().BeGreaterThan(0);
		draw.Should().NotThrow();
	}

	[Fact]
	public void a_canvas_cannot_draw_to_itself()
	{
		//Arrange
		using var first = new GfxNWayCanvas(16, 16);
		using var second = new GfxNWayCanvas(16, 16);
		first.AddCanvas(second);

		//Act
		Action itself = () => first.AddCanvas(first);
		Action around = () => second.AddCanvas(first);

		//Assert
		itself.Should().Throw<ArgumentException>();
		around.Should().Throw<ArgumentException>();
		DrawOn(first);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void drawing_after_a_recording_does_not_change_the_picture_nor_the_next_one(bool overOthers)
	{
		//Arrange
		using var recorder = new GfxPictureRecorder();
		var canvas = recorder.BeginRecording(Info.Rect);
		using var several = new GfxNWayCanvas(16, 16);
		several.AddCanvas(canvas);
		var drawn = overOthers ? several : canvas;
		drawn.Clear(GfxColors.Green);
		using var first = recorder.EndRecording();
		var operations = first.ApproximateOperationCount;

		//Act
		DrawOn(drawn);
		var after = first.ApproximateOperationCount;
		recorder.BeginRecording(Info.Rect);
		drawn.Clear(GfxColors.Blue);
		using var second = recorder.EndRecording();

		//Assert
		after.Should().Be(operations);
		ColorOf(first).Should().Be(GfxColors.Green);
		ColorOf(second).Should().Be(GfxColors.Blue);
		second.ApproximateOperationCount.Should().Be(operations);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void the_recording_canvas_can_be_used_when_the_picture_is_gone(bool asDrawable)
	{
		//Arrange
		using var recorder = new GfxPictureRecorder();
		var canvas = recorder.BeginRecording(Info.Rect);
		DrawOn(canvas);
		if (asDrawable) recorder.EndRecordingAsDrawable().Dispose();
		else recorder.EndRecording().Dispose();
		UseTheMemory();

		//Act
		Action draw = () =>
		{
			for (var i = 0; i < 100; i++) DrawOn(canvas);
		};

		//Assert
		draw.Should().NotThrow();
		recorder.RecordingCanvas.Should().BeNull();
	}

	[Theory]
	[InlineData(false, false)]
	[InlineData(false, true)]
	[InlineData(true, false)]
	[InlineData(true, true)]
	public void ending_without_a_recording_gives_nothing_drawn(bool afterOne, bool asDrawable)
	{
		//Arrange
		using var recorder = new GfxPictureRecorder();
		if (afterOne)
		{
			var canvas = recorder.BeginRecording(Info.Rect);
			DrawOn(canvas);
			recorder.EndRecording().Dispose();
			DrawOn(canvas);
		}

		//Act
		using GfxObject result = asDrawable ? recorder.EndRecordingAsDrawable() : recorder.EndRecording();

		//Assert
		using var surface = GfxSurface.Create(Info);
		if (result is GfxDrawable drawable) surface.Canvas.DrawDrawable(drawable, 0, 0);
		else surface.Canvas.DrawPicture((GfxPicture)result);
		using var image = surface.Snapshot();
		using var pixels = GfxBitmap.FromImage(image);
		pixels.GetPixel(8, 8).Alpha.Should().Be(0);
	}

	[Fact]
	public void the_page_of_an_XPS_document_ends_with_it()
	{
		//Arrange
		SkipOnPlatform(!SupportsXps, "This platform has no XPS documents.");
		using var document = GfxDocument.CreateXps(new MemoryStream());
		using var several = new GfxNWayCanvas(16, 16);
		var page = document.BeginPage(16, 16);
		several.AddCanvas(page);
		DrawOn(several);

		//Act
		document.EndPage();
		Action onThePage = () => DrawOn(page);
		Action overThePage = () => DrawOn(several);

		//Assert
		onThePage.Should().Throw<ObjectDisposedException>();
		overThePage.Should().NotThrow();
		DrawOn(document.BeginPage(16, 16));
		document.Close();
	}

	[Fact]
	public void a_GPU_surface_is_not_drawn_without_its_recorder_but_can_be_read()
	{
		//Arrange
		AndroidLayer.SkipOnMacOS("the WebGPU device runs on Metal, and the library makes a GfxGpuContext only on Vulkan.");
		NativeLibraryPresence.RequireNative();
		var created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions(), out var gpu, out var reason);
		Assert.SkipUnless(created, "This machine has no usable adapter: " + reason);
		using var device = gpu;
		using var backend = new GfxWebGpuBackendContext { Instance = gpu.Instance.Handle, Device = gpu.Device.Handle, Queue = gpu.Queue.Handle };
		using var context = GfxGpuContext.CreateWebGpu(backend);
		var recorder = context.CreateRecorder();
		using var surface = GfxSurface.Create(recorder, Info);
		using var several = new GfxNWayCanvas(16, 16);
		var canvas = surface.Canvas;
		several.AddCanvas(canvas);
		DrawOn(several);
		using (var recording = recorder.Snap()) context.InsertRecording(recording);

		//Act
		recorder.Dispose();
		Action[] uses = { () => DrawOn(canvas), () => surface.Canvas.Clear(GfxColors.Red), () => surface.Snapshot(), () => surface.Snapshot(new GfxRectI(0, 0, 4, 4)) };
		Action overIt = () => DrawOn(several);
		byte[] pixels = null;
		context.RequestReadPixels(surface, Info, Info.Rect, result => pixels = result?.GetPlaneData(0).ToArray());
		context.Submit(new GfxGpuSubmitInfo { Sync = true });

		//Assert
		foreach (var use in uses) use.Should().Throw<ObjectDisposedException>();
		overIt.Should().NotThrow();
		pixels.Take(4).Should().Equal(255, 0, 0, 255);
	}

	private static (GfxCanvas Canvas, IDisposable Owner) Make(Kind kind)
	{
		switch (kind)
		{
			case Kind.BitmapCanvas:
				var canvas = new GfxCanvas(new GfxBitmap(Info));
				return (canvas, canvas);
			case Kind.Surface:
				var surface = GfxSurface.Create(Info);
				return (surface.Canvas, surface);
			case Kind.SurfaceWithDisposedCanvasObject:
				var other = GfxSurface.Create(Info);
				return (other.Canvas, other);
			case Kind.PictureRecorder:
				var recorder = new GfxPictureRecorder();
				return (recorder.BeginRecording(Info.Rect), recorder);
			case Kind.Document:
				var document = GfxDocument.CreatePdf(new MemoryStream());
				return (document.BeginPage(16, 16), document);
			case Kind.NWayCanvas:
				var several = new GfxNWayCanvas(16, 16);
				several.AddCanvas(new GfxCanvas(new GfxBitmap(Info)));
				return (several, several);
			default:
				var overdraw = new GfxOverdrawCanvas(new GfxCanvas(new GfxBitmap(Info)));
				return (overdraw, overdraw);
		}
	}

	private static bool ThrowsDisposed(Action act)
	{
		try
		{
			act();
			return false;
		}
		catch (ObjectDisposedException)
		{
			return true;
		}
	}

	private static GfxNWayCanvas Over(GfxCanvas target, bool overdraw)
	{
		if (overdraw) return new GfxOverdrawCanvas(target);
		var several = new GfxNWayCanvas(16, 16);
		several.AddCanvas(target);
		return several;
	}

	private void DrawOn(GfxCanvas canvas)
	{
		canvas.Save();
		canvas.Translate(1, 1);
		canvas.ClipRect(new GfxRect(0, 0, 12, 12));
		canvas.DrawText("a", 1, 9, GfxTextAlign.Left, font, red);
		canvas.DrawCircle(8, 8, 2, red);
		canvas.Restore();
		canvas.DrawPaint(red);
	}

	// So that memory which was freed has something else in it.
	private static void UseTheMemory()
	{
		for (var i = 0; i < 100; i++)
		{
			using var surface = GfxSurface.Create(Info);
			surface.Canvas.Save();
			using var canvas = new GfxCanvas(new GfxBitmap(4, 4));
			canvas.Save();
		}
	}

	private static GfxColor ColorOf(GfxPicture picture)
	{
		using var bitmap = new GfxBitmap(Info);
		using var canvas = new GfxCanvas(bitmap);
		canvas.DrawPicture(picture);
		return bitmap.GetPixel(8, 8);
	}

	private static IEnumerable<T[]> Permutations<T>(T[] items)
	{
		if (items.Length == 1) return new[] { items };
		return items.SelectMany((item, index) => Permutations(items.Where((_, other) => other != index).ToArray()).Select(rest => rest.Prepend(item).ToArray()));
	}

	private sealed class AddingDrawable : GfxDrawable
	{
		private readonly GfxNWayCanvas several;

		private readonly Action<GfxCanvas> draw;

		public AddingDrawable(GfxNWayCanvas several, Action<GfxCanvas> draw) => (this.several, this.draw) = (several, draw);

		public int Drawn { get; private set; }

		protected internal override void OnDraw(GfxCanvas canvas)
		{
			Drawn++;
			several.AddCanvas(canvas);
			draw(several);
		}

		protected internal override GfxRect OnGetBounds() => Info.Rect;
	}
}
