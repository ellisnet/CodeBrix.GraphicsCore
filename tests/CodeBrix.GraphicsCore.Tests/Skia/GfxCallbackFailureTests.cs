using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// Code of the application that throws while native code calls it: a drawable, a memory dump, a delegate. No exception may
/// reach the native code: that ends the process, the test process as well. It goes to the trace.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed class GfxCallbackFailureTests : GfxTest, IDisposable
{
	private readonly TraceRecorder trace = new TraceRecorder();

	public void Dispose() =>
		trace.Dispose();

	[Fact]
	public void drawable_that_throws_leaves_the_canvas_as_it_was()
	{
		//Arrange
		using var bitmap = new GfxBitmap(20, 20);
		using var canvas = new GfxCanvas(bitmap);
		canvas.Clear(GfxColors.White);
		canvas.Translate(1, 1);
		var (matrix, saves) = (canvas.TotalMatrix, canvas.SaveCount);
		using var drawable = new ThrowingDrawable();

		//Act
		canvas.DrawDrawable(drawable, 0, 0);
		drawable.Draw(canvas, 0, 0);

		//Assert
		canvas.TotalMatrix.Should().Be(matrix);
		canvas.SaveCount.Should().Be(saves);
		canvas.DeviceClipBounds.Should().Be(new GfxRectI(0, 0, 20, 20));
		canvas.DrawPoint(1, 1, GfxColors.Red);
		bitmap.GetPixel(2, 2).Should().Be(GfxColors.Red);
		// what it drew before it threw
		bitmap.GetPixel(12, 12).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(18, 18).Should().Be(GfxColors.White);
		AssertTrace("ThrowingDrawable.OnDraw");
	}

	[Fact]
	public void numbers_of_a_drawable_that_throws_are_empty()
	{
		//Arrange
		using var drawable = new ThrowingDrawable();

		//Act + Assert
		drawable.Bounds.Should().Be(GfxRect.Empty);
		drawable.ApproximateBytesUsed.Should().Be(0);
		AssertTrace("ThrowingDrawable.OnGetBounds");
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void snapshot_of_a_drawable_that_throws_is_an_empty_picture(bool ownSnapshot)
	{
		//Arrange
		using var drawable = new ThrowingDrawable { ThrowsInSnapshot = ownSnapshot };

		//Act
		using var picture = drawable.Snapshot();

		//Assert
		picture.CullRect.IsEmpty.Should().BeTrue();
		picture.GetReferenceCount().Should().Be(1);
		AssertTrace("ThrowingDrawable.");
	}

	// When a picture was recorded without the snapshot of one of its drawables, drawing it ends the process.
	[Fact]
	public void recorded_picture_with_a_drawable_that_throws_can_be_drawn()
	{
		//Arrange
		using var good = new GoodDrawable();
		using var drawable = new ThrowingDrawable { ThrowsInSnapshot = true };
		using var recorder = new GfxPictureRecorder();
		var recording = recorder.BeginRecording(GfxRect.Create(20, 20));
		recording.DrawDrawable(drawable, 0, 0);
		recording.DrawDrawable(good, 0, 0);
		using var bitmap = new GfxBitmap(20, 20);
		using var canvas = new GfxCanvas(bitmap);

		//Act
		using var picture = recorder.EndRecording();
		canvas.DrawPicture(picture);
		using var data = picture.Serialize();
		using var copy = GfxPicture.Deserialize(data);
		canvas.DrawPicture(copy);

		//Assert
		bitmap.GetPixel(2, 2).Should().Be(GfxColors.Green);
		AssertTrace("ThrowingDrawable.");
	}

	// A drawable may have no snapshot: it draws nothing, and the others are drawn.
	[Fact]
	public void recorded_picture_with_a_drawable_without_a_snapshot_can_be_drawn()
	{
		//Arrange
		using var good = new GoodDrawable();
		using var drawable = new DrawableWithoutSnapshot();
		using var recorder = new GfxPictureRecorder();
		var recording = recorder.BeginRecording(GfxRect.Create(20, 20));
		recording.DrawDrawable(good, 0, 0);
		recording.DrawDrawable(drawable, 0, 0);
		recording.DrawDrawable(good, 10, 10);
		using var bitmap = new GfxBitmap(20, 20);
		using var canvas = new GfxCanvas(bitmap);
		canvas.Clear(GfxColors.White);

		//Act
		using var picture = recorder.EndRecording();
		canvas.DrawPicture(picture);
		using var data = picture.Serialize();
		using var copy = GfxPicture.Deserialize(data);
		canvas.DrawPicture(copy);

		//Assert
		drawable.Snapshot().Should().BeNull("only the recording needs one");
		bitmap.GetPixel(2, 2).Should().Be(GfxColors.Green);
		picture.ApproximateBytesUsed.Should().BePositive();
		trace.Lines.Should().BeEmpty();
	}

	[Fact]
	public void drawable_that_throws_every_frame_is_reported_once()
	{
		//Arrange
		using var bitmap = new GfxBitmap(20, 20);
		using var canvas = new GfxCanvas(bitmap);
		using var drawable = new ThrowingDrawable();
		using var other = new ThrowingDrawable();

		//Act
		for (var i = 0; i < 10; i++)
			canvas.DrawDrawable(drawable, 0, 0);
		canvas.DrawDrawable(other, 0, 0);

		//Assert
		trace.Lines.Should().HaveCount(2);
	}

	[Fact]
	public unsafe void drawable_whose_dispose_throws_in_native_code_is_released()
	{
		//Arrange
		var drawable = new ThrowingDrawable { ThrowsInDispose = true };
		var native = drawable.Handle;
		var context = DelegateProxies.CreateUserData(drawable, true);

		//Act
		// What the native object calls when it is deleted.
		DelegateProxies.GfxManagedDrawableDestroyProxy(IntPtr.Zero, (void*)context);
		SkiaApi.sk_drawable_unref(native);

		//Assert
		drawable.IsDisposed.Should().BeTrue();
		drawable.Handle.Should().Be(IntPtr.Zero);
		AssertTrace("ThrowingDrawable.Dispose");
	}

	[Fact]
	public void memory_dump_that_throws_is_told_everything()
	{
		//Arrange
		using (var bitmap = new GfxBitmap(20, 20))
		using (var canvas = new GfxCanvas(bitmap))
		using (var typeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf")))
		using (var font = new GfxFont(typeface, 12))
		using (var paint = new GfxPaint())
			canvas.DrawText("abc", 1, 12, GfxTextAlign.Left, font, paint);
		using var dump = new ThrowingDump();

		//Act
		GfxGraphics.DumpMemoryStatistics(dump);

		//Assert
		dump.Calls.Should().BeGreaterThan(1);
		AssertTrace("ThrowingDump.OnDump");
	}

	[Fact]
	public void release_delegates_that_throw_are_called_once()
	{
		//Arrange
		var calls = 0;
		var info = new GfxImageInfo(2, 2);
		var pixels = Marshal.AllocCoTaskMem(info.BytesSize);

		//Act
		GfxData.Create(pixels, 4, (_, _) => Throw(ref calls)).Dispose();
		using (var bitmap = new GfxBitmap())
			bitmap.InstallPixels(info, pixels, info.RowBytes, (_, _) => Throw(ref calls)).Should().BeTrue();
		using (var pixmap = new GfxPixmap(info, pixels))
			GfxImage.FromPixels(pixmap, (_, _) => Throw(ref calls)).Dispose();
		GfxSurface.Create(info, pixels, info.RowBytes, (_, _) => Throw(ref calls), "context").Dispose();
		Marshal.FreeCoTaskMem(pixels);

		//Assert
		calls.Should().Be(4);
		trace.Lines.Should().HaveCount(4);
		string[] names = ["GfxDataReleaseDelegate", "GfxBitmapReleaseDelegate", "GfxImageRasterReleaseDelegate", "GfxSurfaceReleaseDelegate"];
		foreach (var (line, name) in trace.Lines.Zip(names))
			line.Should().StartWith($"CodeBrix.GraphicsCore: an exception in {name},").And.Contain(nameof(NotImplementedException));
	}

	[Fact]
	public void glyph_paths_go_on_after_a_delegate_that_throws()
	{
		//Arrange
		using var typeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf"));
		using var font = new GfxFont(typeface, 12);
		var calls = 0;

		//Act
		font.GetGlyphPaths(font.GetGlyphs("abc"), (path, _) =>
		{
			path?.Dispose();
			Throw(ref calls);
		});

		//Assert
		calls.Should().Be(3);
		AssertTrace("GfxGlyphPathDelegate");
	}

	[Fact]
	public void pixels_can_be_requested_again_after_a_callback_that_throws()
	{
		//Arrange
		using var bitmap = CreateTestBitmap();
		using var image = GfxImage.FromBitmap(bitmap);
		var info = new GfxImageInfo(40, 40);
		var calls = 0;
		GfxImageReadPixelsResult kept = null;
		var again = false;

		//Act
		image.RequestReadPixels(info, new GfxRectI(0, 0, 40, 40), result =>
		{
			kept = result;
			Throw(ref calls);
		});
		image.RequestReadPixels(info, new GfxRectI(0, 0, 40, 40), result => again = result != null);

		//Assert
		calls.Should().Be(1);
		again.Should().BeTrue();
		FluentActions.Invoking(() => kept.PlaneCount).Should().ThrowExactly<ObjectDisposedException>();
		AssertTrace("Action`1");
	}

	[Fact]
	public void image_provider_that_throws_leaves_the_image_out()
	{
		//Arrange
		AndroidLayer.SkipOnMacOS("the WebGPU device runs on Metal, and the library makes a GfxGpuContext only on Vulkan.");
		NativeLibraryPresence.RequireNative();
		var created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions { Label = nameof(GfxCallbackFailureTests) }, out var gpu, out var reason);
		Assert.SkipUnless(created, "This machine has no usable adapter: " + reason);
		using var device = gpu;
		using var backend = new GfxWebGpuBackendContext { Instance = gpu.Instance.Handle, Device = gpu.Device.Handle, Queue = gpu.Queue.Handle };
		using var context = GfxGpuContext.CreateWebGpu(backend);
		var calls = 0;
		using var recorder = context.CreateRecorder(-1, (_, _, _) =>
		{
			Throw(ref calls);
			return null;
		});
		using var bitmap = CreateTestBitmap();
		using var image = GfxImage.FromBitmap(bitmap);
		using var surface = GfxSurface.Create(recorder, new GfxImageInfo(40, 40));

		//Act
		surface.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
		surface.Canvas.DrawImage(image, 1, 1, GfxSamplingOptions.Default);
		using var recording = recorder.Snap();

		//Assert
		calls.Should().BePositive();
		recording.Should().NotBeNull();
		AssertTrace("GfxGpuFindOrCreateImageProxy");
	}

	[Fact]
	public unsafe void release_delegate_of_a_texture_that_throws_is_called_once()
	{
		//Arrange
		AndroidLayer.SkipOnMacOS("the WebGPU device runs on Metal, and the library makes a GfxGpuContext only on Vulkan.");
		NativeLibraryPresence.RequireNative();
		var created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions { Label = nameof(GfxCallbackFailureTests) }, out var gpu, out var reason);
		Assert.SkipUnless(created, "This machine has no usable adapter: " + reason);
		using var device = gpu;
		using var backend = new GfxWebGpuBackendContext { Instance = gpu.Instance.Handle, Device = gpu.Device.Handle, Queue = gpu.Queue.Handle };
		using var context = GfxGpuContext.CreateWebGpu(backend);
		using var recorder = context.CreateRecorder();
		var descriptor = new TextureDescriptor
		{
			Dimension = TextureDimension.Dimension2D,
			Format = TextureFormat.RGBA8Unorm,
			MipLevelCount = 1,
			SampleCount = 1,
			Usage = TextureUsage.RenderAttachment | TextureUsage.TextureBinding | TextureUsage.CopySrc | TextureUsage.CopyDst,
			Size = new Extent3D { Width = 16, Height = 16, DepthOrArrayLayers = 1 },
		};
		var texture = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu.DeviceCreateTexture(gpu.Device, &descriptor);
		using var wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
		var calls = 0;

		//Act
		using (var surface = GfxSurface.Create(recorder, wrapped, GfxColorType.Rgba8888, null, null, () => Throw(ref calls)))
			surface.Canvas.Clear(GfxColors.Red);
		using (var recording = recorder.Snap())
			context.InsertRecording(recording);
		context.Submit(new GfxGpuSubmitInfo { Sync = true });
		recorder.Dispose();
		context.Dispose();

		//Assert
		calls.Should().Be(1);
		AssertTrace(nameof(GfxGpuReleaseDelegate));
		CodeBrix.GraphicsCore.WebGpu.Native.WebGpu.TextureRelease(texture);
	}

	private void AssertTrace(string callback)
	{
		trace.Lines.Should().ContainSingle();
		trace.Lines[0].Should().StartWith("CodeBrix.GraphicsCore: an exception in " + callback).And.Contain(nameof(NotImplementedException));

		// An ordinary call on this thread works.
		using var bitmap = CreateTestBitmap();
		ValidateTestBitmap(bitmap);
		trace.Lines.Should().ContainSingle();
	}

	private static void Throw(ref int calls)
	{
		calls++;
		throw new NotImplementedException();
	}

	private sealed class DrawableWithoutSnapshot : GfxDrawable
	{
		protected internal override GfxRect OnGetBounds() => GfxRect.Create(5, 5);

		protected internal override GfxPicture OnSnapshot() => null;
	}

	private sealed class GoodDrawable : GfxDrawable
	{
		protected internal override GfxRect OnGetBounds() => GfxRect.Create(5, 5);

		protected internal override void OnDraw(GfxCanvas canvas) => canvas.DrawColor(GfxColors.Green);
	}

	private sealed class ThrowingDrawable : GfxDrawable
	{
		public bool ThrowsInSnapshot { get; init; }

		public bool ThrowsInDispose { get; init; }

		protected internal override void OnDraw(GfxCanvas canvas)
		{
			using var paint = new GfxPaint();
			paint.Color = GfxColors.Blue;
			canvas.DrawRect(GfxRect.Create(10, 10, 5, 5), paint);
			canvas.Save();
			canvas.ClipRect(GfxRect.Create(1, 1));
			canvas.Scale(3);
			throw new NotImplementedException();
		}

		protected internal override int OnGetApproximateBytesUsed() => throw new NotImplementedException();

		protected internal override GfxRect OnGetBounds() => throw new NotImplementedException();

		protected internal override GfxPicture OnSnapshot() =>
			ThrowsInSnapshot ? throw new NotImplementedException() : base.OnSnapshot();

		protected override void DisposeManaged()
		{
			base.DisposeManaged();
			if (ThrowsInDispose)
				throw new NotImplementedException();
		}
	}

	private sealed class ThrowingDump() : GfxTraceMemoryDump(true, true)
	{
		public int Calls { get; private set; }

		protected internal override void OnDumpNumericValue(string dumpName, string valueName, string units, ulong value)
		{
			Calls++;
			throw new NotImplementedException();
		}

		protected internal override void OnDumpStringValue(string dumpName, string valueName, string value)
		{
			Calls++;
			throw new NotImplementedException();
		}
	}
}
