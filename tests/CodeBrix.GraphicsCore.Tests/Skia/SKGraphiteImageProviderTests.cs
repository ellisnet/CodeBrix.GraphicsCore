using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// The callback behind a Graphite recorder's image provider gets handles that Skia only lends to it. No managed object
/// made for such a handle may outlive the call: a later image at the same address would be taken for the earlier one.
/// </summary>
public sealed class SKGraphiteImageProviderTests : SKTest, IDisposable
{
	private static readonly SKImageInfo Info = new SKImageInfo (16, 16);

	private readonly WebGpuDevice gpu;
	private readonly SKGraphiteContext graphite;

	public SKGraphiteImageProviderTests ()
	{
		NativeLibraryPresence.RequireNative ();
		var created = WebGpuDevice.TryCreate (new WebGpuDeviceOptions { Label = nameof (SKGraphiteImageProviderTests) }, out gpu, out var reason);
		Assert.SkipUnless (created, "This machine has no usable adapter: " + reason);

		using var backend = new SKGraphiteDawnBackendContext {
			WgpuInstance = gpu.Instance.Handle,
			WgpuDevice = gpu.Device.Handle,
			WgpuQueue = gpu.Queue.Handle,
		};
		graphite = SKGraphiteContext.CreateDawn (backend);
		graphite.Should ().NotBeNull ();
	}

	public void Dispose ()
	{
		graphite?.Dispose ();
		gpu?.Dispose ();
	}

	[Fact]
	public void new_image_never_gets_the_object_of_a_freed_image ()
	{
		//Arrange
		var given = new List<SKImage> ();
		using var recorder = CreateRecorder (image => given.Add (image));
		var wrong = 0;

		//Act
		for (var i = 0; i < 50 && wrong == 0; i++) {
			using (var picture = PictureOfADisposedImage (SKColors.Red))
				Draw (recorder, canvas => canvas.DrawPicture (picture));

			// The native image is gone, and the next one of the same size usually gets its address.
			var next = CreateImage (SKColors.Blue);
			if (given.Any (image => ReferenceEquals (image, next)))
				wrong++;
			else
				next.Dispose ();
		}

		//Assert
		given.Should ().NotBeEmpty ();
		wrong.Should ().Be (0);
	}

	[Fact]
	public void lent_image_is_not_registered_after_the_callback ()
	{
		//Arrange
		SKImage given = null;
		var handle = IntPtr.Zero;
		using var recorder = CreateRecorder (image => {
			given = image;
			handle = image.Handle;
		});
		using var picture = PictureOfADisposedImage (SKColors.Red);

		//Act
		Draw (recorder, canvas => canvas.DrawPicture (picture));

		//Assert
		given.Should ().NotBeNull ();
		HandleDictionary.GetInstance<SKImage> (handle, out _).Should ().BeFalse ();
	}

	[Fact]
	public void lent_image_throws_when_it_is_used_after_the_callback ()
	{
		//Arrange
		SKImage given = null;
		uint id = 0;
		using var recorder = CreateRecorder (image => {
			given = image;
			id = image.UniqueId;
		});
		using var picture = PictureOfADisposedImage (SKColors.Red);
		Draw (recorder, canvas => canvas.DrawPicture (picture));

		//Act
		Action use = () => _ = given.UniqueId;

		//Assert
		id.Should ().NotBe (0u);
		use.Should ().Throw<ObjectDisposedException> ();
		given.Dispose ();
	}

	[Fact]
	public void lent_image_ends_with_the_callback_when_the_callback_throws ()
	{
		//Arrange
		SKImage given = null;
		var handle = IntPtr.Zero;
		using var recorder = CreateRecorder (image => {
			given = image;
			handle = image.Handle;
			throw new InvalidOperationException ("On purpose.");
		});
		using var picture = PictureOfADisposedImage (SKColors.Red);

		//Act
		Draw (recorder, canvas => canvas.DrawPicture (picture));

		//Assert
		given.Should ().NotBeNull ();
		given.IsDisposed.Should ().BeTrue ();
		HandleDictionary.GetInstance<SKImage> (handle, out _).Should ().BeFalse ();
	}

	[Fact]
	public void image_the_application_still_has_is_passed_on_and_left_alone ()
	{
		//Arrange
		SKImage given = null;
		using var recorder = CreateRecorder (image => given = image);
		using var image = CreateImage (SKColors.Red);
		var references = image.GetReferenceCount ();

		//Act
		Draw (recorder, canvas => canvas.DrawImage (image, 0, 0, SKSamplingOptions.Default));

		//Assert
		given.Should ().BeSameAs (image);
		image.IsDisposed.Should ().BeFalse ();
		image.OwnsHandle.Should ().BeTrue ();
		image.GetReferenceCount ().Should ().Be (references);
		HandleDictionary.GetInstance<SKImage> (image.Handle, out var registered).Should ().BeTrue ();
		registered.Should ().BeSameAs (image);
	}

	[Fact]
	public void returning_the_source_image_gives_no_reference_away ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder (-1, (_, source, _) => source);
		using var image = CreateImage (SKColors.Red);
		using var picture = Record (image);
		var references = image.GetReferenceCount ();

		//Act
		Draw (recorder, canvas => canvas.DrawPicture (picture));

		//Assert
		image.IsDisposed.Should ().BeFalse ();
		image.GetReferenceCount ().Should ().Be (references);
	}

	[Fact]
	public void recorder_passed_to_the_callback_is_the_application_s_own ()
	{
		//Arrange
		SKGraphiteRecorder given = null;
		using var recorder = graphite.CreateRecorder (-1, (r, source, mipmapped) => {
			given = r;
			return source.ToTextureImage (r, mipmapped);
		});
		using var picture = PictureOfADisposedImage (SKColors.Red);

		//Act
		Draw (recorder, canvas => canvas.DrawPicture (picture));

		//Assert
		given.Should ().BeSameAs (recorder);
		recorder.IsDisposed.Should ().BeFalse ();
	}

	[Fact]
	public void cache_does_not_take_an_image_for_a_freed_one_at_the_same_address ()
	{
		//Arrange
		using var recorder = graphite.CreateRecorder ();
		using var cache = new SKGraphiteImageCache ();
		var textures = new HashSet<IntPtr> ();

		//Act + Assert
		for (var i = 0; i < 50; i++) {
			using var image = CreateImage (new SKColor ((byte)i, 0, 0));
			using var texture = cache.FindOrCreate (recorder, image, false);
			using var again = cache.FindOrCreate (recorder, image, false);

			// The cache keeps every texture alive, so a handle seen before is an earlier image's texture.
			textures.Add (texture.Handle).Should ().BeTrue ();
			again.Handle.Should ().Be (texture.Handle);
		}
	}

	// The recorder's callback uploads each image, after the test has seen it.
	private SKGraphiteRecorder CreateRecorder (Action<SKImage> onImage) =>
		graphite.CreateRecorder (-1, (recorder, image, mipmapped) => {
			onImage (image);
			return image.ToTextureImage (recorder, mipmapped);
		});

	private void Draw (SKGraphiteRecorder recorder, Action<SKCanvas> draw)
	{
		using var surface = SKSurface.Create (recorder, Info);
		draw (surface.Canvas);
		using var recording = recorder.Snap ();
		graphite.InsertRecording (recording);
		graphite.Submit (new SKGraphiteSubmitInfo { Sync = true });
	}

	private static SKImage CreateImage (SKColor color)
	{
		using var bitmap = new SKBitmap (Info);
		bitmap.Erase (color);
		return SKImage.FromBitmap (bitmap);
	}

	// Only the picture holds the native image, so the callback cannot get an object of the application's.
	private static SKPicture PictureOfADisposedImage (SKColor color)
	{
		using var image = CreateImage (color);
		return Record (image);
	}

	private static SKPicture Record (SKImage image)
	{
		using var recorder = new SKPictureRecorder ();
		recorder.BeginRecording (SKRect.Create (Info.Width, Info.Height)).DrawImage (image, 0, 0, SKSamplingOptions.Default);
		return recorder.EndRecording ();
	}
}
