using System;

namespace CodeBrix.GraphicsCore.Skia;

/// <summary>
/// The canvas a native call lends to <see cref="GfxDrawable.OnDraw" /> when the application has no object of its own for it.
/// </summary>
/// <remarks>
/// It does not own the native canvas, so it must never be taken for that canvas's own object: it stays out of the handle
/// dictionary, where a later canvas at the same address would find it, and ends with the callback. Using it after that
/// throws, because the native canvas may be gone by then.
/// </remarks>
internal sealed class GfxBorrowedCanvas : GfxCanvas, IGfxSkipObjectRegistration
{
	private bool hasEnded;

	internal GfxBorrowedCanvas (IntPtr handle)
		: base (handle, false)
	{
	}

	/// <summary>Gets the native canvas, while the callback runs.</summary>
	public override IntPtr Handle {
		get => hasEnded
			? throw new ObjectDisposedException (nameof (GfxCanvas), "This canvas was only lent to the callback and cannot be used after the callback has returned.")
			: base.Handle;
		protected set => base.Handle = value;
	}

	/// <summary>Ends the loan. The native canvas is left alone.</summary>
	protected override void Dispose (bool disposing)
	{
		base.Dispose (disposing);
		hasEnded = true;
	}
}
