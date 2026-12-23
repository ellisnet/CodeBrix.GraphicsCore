#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial /* size_t */ IntPtr SKManagedDrawableApproximateBytesUsedProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<SKDrawable> ((IntPtr)context, out _);
		return (IntPtr)drawable.OnGetApproximateBytesUsed ();
	}

	private static partial void SKManagedDrawableDestroyProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<SKDrawable> ((IntPtr)context, out var gch);
		if (drawable != null) {
			Interlocked.Exchange (ref drawable.fromNative, 1);
			drawable.Dispose ();
		}
		gch.Free ();
	}

	private static partial void SKManagedDrawableDrawProxyImplementation (IntPtr d, void* context, IntPtr ccanvas)
	{
		var drawable = GetUserData<SKDrawable> ((IntPtr)context, out _);
		// The application's own object for the canvas, when it has one; otherwise the canvas is lent for this call
		// only. A non-owning object must not stay registered: a later canvas at the same address would get it.
		//was previously: drawable.OnDraw (SKCanvas.GetObject (ccanvas, false));
		if (SKObject.GetInstance<SKCanvas> (ccanvas, out var canvas)) {
			drawable.OnDraw (canvas);
			return;
		}
		var borrowed = new SKBorrowedCanvas (ccanvas);
		try {
			drawable.OnDraw (borrowed);
		} finally {
			borrowed.DisposeInternal ();
		}
	}

	private static partial void SKManagedDrawableGetBoundsProxyImplementation (IntPtr d, void* context, SKRect* rect)
	{
		var drawable = GetUserData<SKDrawable> ((IntPtr)context, out _);
		var bounds = drawable.OnGetBounds ();
		*rect = bounds;
	}

	private static partial IntPtr SKManagedDrawableMakePictureSnapshotProxyImplementation (IntPtr d, void* context)
	{
		var drawable = GetUserData<SKDrawable> ((IntPtr)context, out _);
		return drawable.OnSnapshot ()?.Handle ?? IntPtr.Zero;
	}
}
