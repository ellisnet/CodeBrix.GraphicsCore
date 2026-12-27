using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A Graphite surface nobody disposed is finalized on the finalizer thread, where Skia must not delete it: its recorder
/// may be in use on another thread. Each test holds a native reference of its own, so the surface's reference count
/// tells who released the application's.
/// </summary>
public sealed class GfxGpuRecorderTests : GfxTest, IDisposable
{
	private static readonly GfxImageInfo Info = new GfxImageInfo (16, 16);

	private readonly WebGpuDevice gpu;
	private readonly GfxGpuContext graphite;

	public GfxGpuRecorderTests ()
	{
		NativeLibraryPresence.RequireNative ();
		var created = WebGpuDevice.TryCreate (new WebGpuDeviceOptions { Label = nameof (GfxGpuRecorderTests) }, out gpu, out var reason);
		Assert.SkipUnless (created, "This machine has no usable adapter: " + reason);

		using var backend = new GfxWebGpuBackendContext {
			Instance = gpu.Instance.Handle,
			Device = gpu.Device.Handle,
			Queue = gpu.Queue.Handle,
		};
		graphite = GfxGpuContext.CreateWebGpu (backend);
		graphite.Should ().NotBeNull ();
	}

	public void Dispose ()
	{
		graphite?.Dispose ();
		gpu?.Dispose ();
	}

	[Fact]
	public void finalized_surface_is_deleted_by_the_recorder_s_next_Snap ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);

		//Act
		CollectGarbage ();
		var afterTheFinalizer = surface.GetReferenceCount (true);
		using var recording = recorder.Snap ();
		var afterSnap = surface.GetReferenceCount (true);

		//Assert
		afterTheFinalizer.Should ().Be (2);
		afterSnap.Should ().Be (1);
		HandleDictionary.GetInstance<GfxSurface> (surface, out _).Should ().BeFalse ();
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void finalized_surface_is_deleted_when_the_recorder_makes_the_next_surface ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);
		CollectGarbage ();

		//Act
		using var next = GfxSurface.Create (recorder, Info);

		//Assert
		surface.GetReferenceCount (true).Should ().Be (1);
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void finalized_surface_is_deleted_with_the_recorder ()
	{
		//Arrange
		var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);
		CollectGarbage ();

		//Act
		recorder.Dispose ();

		//Assert
		surface.GetReferenceCount (true).Should ().Be (1);
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void surface_finalized_after_its_recorder_was_disposed_is_deleted ()
	{
		//Arrange
		var surface = DropASurfaceAndItsRecorder ();

		//Act
		CollectGarbage ();

		//Assert
		surface.GetReferenceCount (true).Should ().Be (1);
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void canvas_alone_keeps_its_surface ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = DropASurfaceButItsCanvas (recorder, out var canvas);

		//Act
		CollectGarbage ();
		var isFirst = ReadAndDropTheSurface (canvas);
		CollectGarbage ();
		using (recorder.Snap ()) { }
		var whileTheCanvasIsThere = surface.GetReferenceCount (true);
		canvas.Clear (GfxColors.Blue);
		using var recording = recorder.Snap ();

		//Assert
		isFirst.Should ().BeTrue ();
		whileTheCanvasIsThere.Should ().Be (2);
		recording.Should ().NotBeNull ();
		canvas.Surface.Dispose ();
		canvas.Handle.Should ().Be (IntPtr.Zero);
		surface.GetReferenceCount (true).Should ().Be (1);
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void surface_is_finalized_when_its_canvas_is_dropped_too ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);

		//Act
		CollectGarbage ();
		using var recording = recorder.Snap ();

		//Assert
		surface.GetReferenceCount (true).Should ().Be (1);
		GfxGpuRecorder.AddSurfaceReference (surface).Should ().BeNull ();
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void second_object_of_a_surface_leaves_it_to_the_recorder_too ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);
		CollectGarbage ();

		//Act
		var firstReleased = DropASecondObject (surface, () => recorder.Snap ()?.Dispose ());
		CollectGarbage ();
		var secondFinalized = surface.GetReferenceCount (true);
		using (recorder.Snap ()) { }

		//Assert
		firstReleased.Should ().Be (2);
		secondFinalized.Should ().Be (2);
		surface.GetReferenceCount (true).Should ().Be (1);
		GfxGpuRecorder.AddSurfaceReference (surface).Should ().BeNull ();
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void second_object_finalized_after_the_recorder_was_disposed_is_deleted ()
	{
		//Arrange
		var recorder = graphite.CreateRecorder ();
		var surface = DropASurface (recorder);
		CollectGarbage ();

		//Act
		var firstReleased = DropASecondObject (surface, recorder.Dispose);
		CollectGarbage ();

		//Assert
		firstReleased.Should ().Be (2);
		surface.GetReferenceCount (true).Should ().Be (1);
		GfxGpuRecorder.AddSurfaceReference (surface).Should ().BeNull ();
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void two_objects_of_one_surface_release_one_reference_each ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var first = GfxSurface.Create (recorder, Info);
		var surface = first.Handle;
		SkiaApi.sk_refcnt_safe_ref (surface);

		//Act
		var second = SecondObject (surface);
		var both = surface.GetReferenceCount (true);
		second.Dispose ();
		var firstAlone = surface.GetReferenceCount (true);
		first.Canvas.Clear (GfxColors.Blue);
		first.Dispose ();

		//Assert
		second.Should ().NotBeSameAs (first);
		both.Should ().Be (3);
		firstAlone.Should ().Be (2);
		surface.GetReferenceCount (true).Should ().Be (1);
		GfxGpuRecorder.AddSurfaceReference (surface).Should ().BeNull ();
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void disposed_surface_is_released_at_once ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		var surface = GfxSurface.Create (recorder, Info);
		var native = surface.Handle;
		SkiaApi.sk_refcnt_safe_ref (native);

		//Act
		surface.Canvas.Surface.Dispose ();

		//Assert
		surface.IsDisposed.Should ().BeTrue ();
		native.GetReferenceCount (true).Should ().Be (1);
		GfxGpuRecorder.AddSurfaceReference (native).Should ().BeNull ();
		SkiaApi.sk_refcnt_safe_unref (native);
	}

	[Fact]
	public void recorder_dropped_with_its_surface_is_collected ()
	{
		//Arrange
		var surface = DropARecorderAndItsSurface (out var recorder);

		//Act
		CollectGarbage ();

		//Assert
		recorder.IsAlive.Should ().BeFalse ();
		surface.GetReferenceCount (true).Should ().Be (1);
		SkiaApi.sk_refcnt_safe_unref (surface);
	}

	[Fact]
	public void recorder_keeps_its_context ()
	{
		//Arrange
		using var recorder = MakeARecorder (out var context);

		//Act
		CollectGarbage ();

		//Assert
		context.IsAlive.Should ().BeTrue ();
		using var surface = GfxSurface.Create (recorder, Info);
		surface.Canvas.Clear (GfxColors.Red);
		using var recording = recorder.Snap ();
		recording.Should ().NotBeNull ();
	}

	// Not inlined, so that no register or stack slot of the test keeps the object alive.
	[MethodImpl (MethodImplOptions.NoInlining)]
	private static IntPtr DropASurface (GfxGpuRecorder recorder)
	{
		var surface = GfxSurface.Create (recorder, Info);
		surface.Canvas.Clear (GfxColors.Red);
		SkiaApi.sk_refcnt_safe_ref (surface.Handle);
		return surface.Handle;
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private static IntPtr DropASurfaceButItsCanvas (GfxGpuRecorder recorder, out GfxCanvas canvas)
	{
		var surface = GfxSurface.Create (recorder, Info);
		canvas = surface.Canvas;
		SkiaApi.sk_refcnt_safe_ref (surface.Handle);
		return surface.Handle;
	}

	// Whether the canvas still has the object that made it, which it alone keeps.
	[MethodImpl (MethodImplOptions.NoInlining)]
	private static bool ReadAndDropTheSurface (GfxCanvas canvas) =>
		canvas.Surface is { } surface && ReferenceEquals (surface.Canvas, canvas);

	// A new object for a surface that has one, or whose object was finalized. An application can come by one only where
	// the canvas object is not reachable any more, as in a finalizer.
	private static GfxSurface SecondObject (IntPtr surface)
	{
		if (HandleDictionary.GetInstance<GfxSurface> (surface, out var first))
			HandleDictionary.DeregisterHandle (surface, first);
		using var canvas = GfxCanvas.GetObject (SkiaApi.sk_surface_get_canvas (surface), owns: false, unrefExisting: false);
		return canvas.Surface;
	}

	// Returns the reference count after the action, when the second object is still there.
	[MethodImpl (MethodImplOptions.NoInlining)]
	private static int DropASecondObject (IntPtr surface, Action whileItIsThere)
	{
		var second = SecondObject (surface);
		whileItIsThere ();
		var references = surface.GetReferenceCount (true);
		GC.KeepAlive (second);
		return references;
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private IntPtr DropARecorderAndItsSurface (out WeakReference recorder)
	{
		var made = graphite.CreateRecorder ();
		recorder = new WeakReference (made, trackResurrection: true);
		return DropASurface (made);
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private GfxGpuRecorder MakeARecorder (out WeakReference context)
	{
		using var backend = new GfxWebGpuBackendContext {
			Instance = gpu.Instance.Handle,
			Device = gpu.Device.Handle,
			Queue = gpu.Queue.Handle,
		};
		var made = GfxGpuContext.CreateWebGpu (backend);
		context = new WeakReference (made);
		return made.CreateRecorder ();
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private IntPtr DropASurfaceAndItsRecorder ()
	{
		using var recorder = graphite.CreateRecorder ();
		return DropASurface (recorder);
	}
}
