#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial /* size_t */ IntPtr GfxManagedDrawableApproximateBytesUsedProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<GfxDrawable> ((IntPtr)context, out _);
		return (IntPtr)drawable.OnGetApproximateBytesUsed ();
	}

	private static partial void GfxManagedDrawableDestroyProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<GfxDrawable> ((IntPtr)context, out var gch);
		if (drawable != null) {
			Interlocked.Exchange (ref drawable.fromNative, 1);
			drawable.Dispose ();
		}
		gch.Free ();
	}

	private static partial void GfxManagedDrawableDrawProxyImplementation (IntPtr d, void* context, IntPtr ccanvas)
	{
		var drawable = GetUserData<GfxDrawable> ((IntPtr)context, out _);
		// The application's own object for the canvas, when it has one; otherwise the canvas is lent for this call
		// only. A non-owning object must not stay registered: a later canvas at the same address would get it.
		//was previously: drawable.OnDraw (SKCanvas.GetObject (ccanvas, false));
		if (GfxObject.GetInstance<GfxCanvas> (ccanvas, out var canvas)) {
			drawable.OnDraw (canvas);
			return;
		}
		var borrowed = new GfxBorrowedCanvas (ccanvas);
		try {
			drawable.OnDraw (borrowed);
		} finally {
			borrowed.DisposeInternal ();
		}
	}

	private static partial void GfxManagedDrawableGetBoundsProxyImplementation (IntPtr d, void* context, GfxRect* rect)
	{
		var drawable = GetUserData<GfxDrawable> ((IntPtr)context, out _);
		var bounds = drawable.OnGetBounds ();
		*rect = bounds;
	}

	private static partial IntPtr GfxManagedDrawableMakePictureSnapshotProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<GfxDrawable> ((IntPtr)context, out _);
		// Skia takes its own reference only after this returns. Nothing else may hold the object until then, and its
		// finalizer would free the picture, so the drawable keeps it.
		var picture = drawable.OnSnapshot ();
		drawable.lastSnapshot = picture;
		return picture?.Handle ?? IntPtr.Zero;
	}
}
