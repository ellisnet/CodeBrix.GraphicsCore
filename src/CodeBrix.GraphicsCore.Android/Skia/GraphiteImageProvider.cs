using System;
using System.Diagnostics;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The main library's image provider, a native function pointer, in the form SkiaSharp takes. Graphite asks it for the GPU
/// version of an image that is drawn, and takes one reference to what it gets.
/// </summary>
/// <remarks>
/// SkiaSharp ends the object it is given, together with the reference. So an image the main library keeps for itself, as its
/// cache does, is given as a new object (<see cref="GraphiteUpload" />). SkiaSharp also leaves the object it made for the
/// lent image registered under the image's address, where it would later be taken for another image: it is disposed here.
/// </remarks>
/// <param name="proc">The function: <c>sk_image_t* (*)(void* context, sk_graphite_recorder_t*, sk_image_t*, bool mipmapped)</c>.</param>
/// <param name="context">What the function gets as its first argument.</param>
internal sealed unsafe class GraphiteImageProvider(void* proc, void* context)
{
	private readonly void* proc = proc;
	private readonly void* context = context;

	/// <summary>The recorder. Skia asks for no image before there is one.</summary>
	internal GraphiteRecorder Recorder { get; set; }

	/// <summary>Skia's question.</summary>
	/// <param name="recorder">The recorder.</param>
	/// <param name="image">The image that is drawn, lent for the length of the call.</param>
	/// <param name="mipmapped">Whether mip levels are needed.</param>
	/// <returns>An image whose object and reference now belong to SkiaSharp, or null to leave it out of the drawing.</returns>
	internal S.SKImage FindOrCreate (S.SKGraphiteRecorder recorder, S.SKImage image, bool mipmapped)
	{
		// Without a handle the application has no object for the image, and SkiaSharp made this one for the call.
		bool isLent = HandleTable.Find (image) == IntPtr.Zero;
		try {
			using HandleTable.BorrowedHandle borrowed = HandleTable.Borrow (image);
			IntPtr result = ((delegate* unmanaged[Cdecl]<void*, IntPtr, IntPtr, byte, IntPtr>)proc) (context, HandleTable.Find (Recorder), borrowed.Handle, mipmapped ? (byte)1 : (byte)0);
			if (result != borrowed.Handle) return Give (result, image);

			// The image itself, which is not on the GPU: Skia would refuse it.
			HandleTable.Release (result);
			return null;
		} catch (Exception exception) {
			// An exception must not cross Skia's code.
			Trace.TraceError ("CodeBrix.GraphicsCore: an image could not be put on the GPU: " + exception);
			return null;
		} finally {
			if (isLent) image.Dispose ();
		}
	}

	// Turns the caller's reference to a handle into an object for SkiaSharp.
	private static S.SKImage Give (IntPtr handle, S.SKImage original)
	{
		if (handle == IntPtr.Zero) return null;
		S.SKImage image = HandleTable.Get<S.SKImage> (handle);
		GraphiteUpload upload = HandleTable.Companion<GraphiteUpload> (handle);
		S.SKImage given = upload?.Object (original) ?? image;
		if (HandleTable.ReleaseUndisposed (handle) || upload != null) return given.Handle == IntPtr.Zero ? null : given;

		// Somebody else has a reference to an image that was not uploaded, and SkiaSharp would end their object.
		Trace.TraceError ("CodeBrix.GraphicsCore: on Android, an image provider can return an image that something else still refers to only when it came from ToTextureImage. The image is not drawn.");
		return null;
	}
}
