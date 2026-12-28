using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents the base class for objects that draw into <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// The object has a generation ID, which is guaranteed to be unique across all
/// drawables. To allow for clients of the drawable that may want to cache the
/// results, the drawable must change its generation ID whenever its internal
/// state changes such that it will draw differently.
/// ]]></format></remarks>
public unsafe class GfxDrawable : GfxObject, IGfxReferenceCounted
{
	private static readonly GfxManagedDrawableDelegates delegates;

	internal int fromNative;

	// The picture of the last snapshot, kept alive while it is handed over to Skia.
	internal GfxPicture lastSnapshot;

	static GfxDrawable ()
	{
		delegates = new GfxManagedDrawableDelegates {
			fDraw = DelegateProxies.GfxManagedDrawableDrawProxy,
			fGetBounds = DelegateProxies.GfxManagedDrawableGetBoundsProxy,
			fApproximateBytesUsed = DelegateProxies.GfxManagedDrawableApproximateBytesUsedProxy,
			fMakePictureSnapshot = DelegateProxies.GfxManagedDrawableMakePictureSnapshotProxy,
			fDestroy = DelegateProxies.GfxManagedDrawableDestroyProxy
		};

		SkiaApi.sk_manageddrawable_set_procs (delegates);
	}

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" />.</summary>
	/// <remarks />
	protected GfxDrawable ()
		: this (true)
	{
	}

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" />.</summary>
	/// <param name="owns">The value indicating whether this object should destroy the underlying native object.</param>
	/// <remarks />
	protected GfxDrawable (bool owns)
		: base (IntPtr.Zero, owns)
	{
		var ctx = DelegateProxies.CreateUserData (this, true);
		Handle = SkiaApi.sk_manageddrawable_new ((void*)ctx);

		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to create a new GfxDrawable instance.");
		}
	}

	internal GfxDrawable (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative ()
	{
		if (Interlocked.CompareExchange (ref fromNative, 0, 0) == 0)
			SkiaApi.sk_drawable_unref (Handle);
	}

	/// <summary>Gets the unique value for this instance.</summary>
	/// <value>The unique generation identifier.</value>
	/// <remarks>It is presumed that if two calls return the same value, then drawing this will result in the same image as well.</remarks>
	public uint GenerationId {
		get {
			var result = SkiaApi.sk_drawable_get_generation_id (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the conservative bounds of what the drawable will draw.</summary>
	/// <value>The bounding rectangle of the drawable.</value>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// If the drawable can change what it draws (e.g. animation or in response to
	/// some external change), then this must return a bounds that is always valid for
	/// all possible states.
	/// ]]></format></remarks>
	public GfxRect Bounds {
		get {
			GfxRect bounds;
			SkiaApi.sk_drawable_get_bounds (Handle, &bounds);
			GC.KeepAlive (this);
			return bounds;
		}
	}

	/// <summary>Gets the approximate number of bytes used by this drawable.</summary>
	/// <value>The approximate memory usage in bytes.</value>
	/// <remarks />
	public int ApproximateBytesUsed {
		get {
			var result = (int)SkiaApi.sk_drawable_approximate_bytes_used (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Draw the current drawable onto the specified canvas.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="matrix">The matrix to use when drawing.</param>
	/// <remarks />
	public void Draw (GfxCanvas canvas, in GfxMatrix matrix)
	{
		fixed (GfxMatrix* m = &matrix)
			SkiaApi.sk_drawable_draw (Handle, canvas.Handle, m);
		GC.KeepAlive (canvas);
		GC.KeepAlive (this);
	}

	/// <summary>Draw the current drawable onto the specified canvas.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="x">The amount to translate along the x-coordinate.</param>
	/// <param name="y">The amount to translate along the y-coordinate.</param>
	/// <remarks />
	public void Draw (GfxCanvas canvas, float x, float y)
	{
		var matrix = GfxMatrix.CreateTranslation (x, y);
		Draw (canvas, matrix);
	}

	// The native function returns a reference, which GetObject drops when the picture has an object already: OnSnapshot made one.
	/// <summary>Create an immutable snapshot of the drawing.</summary>
	/// <returns>Returns the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" /> snapshot.</returns>
	/// <remarks />
	public GfxPicture Snapshot ()
	{
		var result = GfxPicture.GetObject (SkiaApi.sk_drawable_new_picture_snapshot (Handle));
		lastSnapshot = null;
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Invalidate the drawing generation ID, indicating that the drawing has changed.</summary>
	/// <remarks>This is typically used by the object itself in response to its internal state changing.</remarks>
	public void NotifyDrawingChanged ()
	{
		SkiaApi.sk_drawable_notify_drawing_changed (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" /> types to draw the drawable to the canvas.</summary>
	/// <param name="canvas">The canvas to draw on. Do not keep it: it may be valid only until this method returns.</param>
	/// <remarks>If the generation ID is the same, then the resulting image must be the same.</remarks>
	protected internal virtual void OnDraw (GfxCanvas canvas)
	{
	}

	/// <summary>Implemented by derived types to return the approximate memory usage.</summary>
	/// <returns>The approximate number of bytes used by this drawable.</returns>
	/// <remarks />
	protected internal virtual int OnGetApproximateBytesUsed () => 0;

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" /> types to return the conservative bounds of what the drawable will draw.</summary>
	/// <returns>Returns the bounds.</returns>
	/// <remarks />
	protected internal virtual GfxRect OnGetBounds () => GfxRect.Empty;

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" /> types to create an immutable snapshot of the drawing.</summary>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" /> snapshot.</returns>
	/// <remarks />
	protected internal virtual GfxPicture OnSnapshot ()
	{
		using var recorder = new GfxPictureRecorder ();
		var canvas = recorder.BeginRecording (Bounds);
		Draw (canvas, 0, 0);
		return recorder.EndRecording ();
	}

	internal static GfxDrawable GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxDrawable (h, o));
}
