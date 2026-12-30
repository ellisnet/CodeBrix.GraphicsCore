#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial /* size_t */ IntPtr GfxManagedDrawableApproximateBytesUsedProxyImplementation (IntPtr d, void* context) =>
		CallObject (context, nameof (GfxDrawable.OnGetApproximateBytesUsed), 0,
			static (GfxDrawable drawable, int _) => (IntPtr)drawable.OnGetApproximateBytesUsed (),
			failure: IntPtr.Zero);

	private static partial void GfxManagedDrawableDestroyProxyImplementation (IntPtr d, void* context) =>
		DestroyObject (context, static (GfxDrawable drawable) => {
			Interlocked.Exchange (ref drawable.fromNative, 1);
			drawable.Dispose ();
		});

	// What was drawn before a failure stays. Skia restores the canvas to the state before the call (SkDrawable::draw).
	private static partial void GfxManagedDrawableDrawProxyImplementation (IntPtr d, void* context, IntPtr ccanvas) =>
		CallObject (context, nameof (GfxDrawable.OnDraw), ccanvas, static (GfxDrawable drawable, IntPtr handle) => {
			// The application's own object for the canvas, when it has one; otherwise the canvas is lent for this call
			// only. A non-owning object must not stay registered: a later canvas at the same address would get it.
			//was previously: drawable.OnDraw (SKCanvas.GetObject (ccanvas, false));
			if (GfxObject.GetInstance<GfxCanvas> (handle, out var canvas)) {
				drawable.OnDraw (canvas);
				return true;
			}
			var borrowed = new GfxBorrowedCanvas (handle);
			try {
				drawable.OnDraw (borrowed);
			} finally {
				borrowed.DisposeInternal ();
			}
			return true;
		}, failure: false);

	// Skia does not set the rectangle itself.
	private static partial void GfxManagedDrawableGetBoundsProxyImplementation (IntPtr d, void* context, GfxRect* rect) =>
		*rect = CallObject (context, nameof (GfxDrawable.OnGetBounds), 0,
			static (GfxDrawable drawable, int _) => drawable.OnGetBounds (),
			failure: GfxRect.Empty);

	private static partial IntPtr GfxManagedDrawableMakePictureSnapshotProxyImplementation (IntPtr d, void* context)
	{
		// Skia takes its own reference only after this returns. Nothing else may hold the object until then, and its
		// finalizer would free the picture, so the drawable keeps it.
		var picture = CallObject (context, nameof (GfxDrawable.OnSnapshot), 0,
			static (GfxDrawable drawable, int _) => (drawable.lastSnapshot = drawable.OnSnapshot ())?.Handle ?? IntPtr.Zero,
			failure: (IntPtr)(-1));
		if (picture != -1)
			return picture;

		// An empty picture instead of none: a recorded picture without the snapshot of one of its drawables ends the
		// process when it is drawn.
		return CallObject (context, nameof (GfxDrawable.OnSnapshot), 0, static (GfxDrawable drawable, int _) => {
			using var recorder = new GfxPictureRecorder ();
			recorder.BeginRecording (GfxRect.Empty);
			drawable.lastSnapshot = recorder.EndRecording ();
			return drawable.lastSnapshot.Handle;
		}, failure: IntPtr.Zero);
	}
}
