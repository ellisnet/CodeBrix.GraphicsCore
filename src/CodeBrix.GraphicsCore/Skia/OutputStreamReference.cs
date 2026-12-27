using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia;

/// <summary>
/// The stream that a native object writes to until it is deleted, as its finalizer needs to know it: a PDF document writes
/// its end when it is deleted, an SVG canvas its closing tags.
/// </summary>
/// <remarks>
/// When the application dropped both, their finalizers run in any order, and the native stream may be gone first. The
/// handle is a weak one that is empty as soon as the stream is being collected. A <see cref="System.WeakReference" />
/// would not do: it has a finalizer of its own, which may run first as well.
/// </remarks>
internal struct OutputStreamReference
{
	private GCHandle handle;

	/// <summary>Remembers the stream.</summary>
	/// <param name="stream">The stream.</param>
	internal OutputStreamReference (GfxWStream stream) =>
		handle = GCHandle.Alloc (stream, GCHandleType.Weak);

	/// <summary>Gets whether there is a stream to know about.</summary>
	internal readonly bool IsSet => handle.IsAllocated;

	/// <summary>Gets the stream. Hold on to it while the native object may write.</summary>
	/// <returns>The stream, or null when it was disposed or is being collected.</returns>
	internal readonly GfxWStream GetUsable () =>
		handle.IsAllocated && handle.Target is GfxWStream { IsDisposed: false } stream ? stream : null;

	/// <summary>Forgets the stream.</summary>
	internal void Free ()
	{
		if (handle.IsAllocated)
			handle.Free ();
	}
}
