using System;

namespace CodeBrix.GraphicsCore.Skia;

/// <summary>
/// The image a native call lends to an application's callback when the application has no object of its own for it.
/// </summary>
/// <remarks>
/// It holds no reference to the native image, so it must never be taken for that image's own object: it stays out of the
/// handle dictionary, where a later image at the same address would find it, and ends with the callback. Using it after
/// that throws, because the native image may be gone by then.
/// </remarks>
internal sealed class GfxBorrowedImage : GfxImage, IGfxSkipObjectRegistration
{
	private bool hasEnded;

	internal GfxBorrowedImage (IntPtr handle)
		: base (handle, false)
	{
	}

	/// <summary>Gets the native image, while the callback runs.</summary>
	public override IntPtr Handle {
		get => hasEnded
			? throw new ObjectDisposedException (nameof (GfxImage), "This image was only lent to the callback and cannot be used after the callback has returned.")
			: base.Handle;
		protected set => base.Handle = value;
	}

	/// <summary>Ends the loan. The native image is left alone.</summary>
	protected override void Dispose (bool disposing)
	{
		base.Dispose (disposing);
		hasEnded = true;
	}
}
