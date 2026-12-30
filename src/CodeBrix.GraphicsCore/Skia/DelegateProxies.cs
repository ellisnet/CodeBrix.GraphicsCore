using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
// public delegates

/// <summary>The delegate that is used when releasing the memory for a bitmap.</summary>
/// <param name="address">The memory address of the pixels being released.</param>
/// <param name="context">The user data that was provided when installing the pixels.</param>
/// <remarks />
public delegate void GfxBitmapReleaseDelegate (IntPtr address, object context);

/// <summary>The delegate that is used when a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance is about to be released.</summary>
/// <param name="address">The pointer to the byte buffer.</param>
/// <param name="context">The user state passed to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxData.Create(System.IntPtr,System.Int32,CodeBrix.GraphicsCore.Skia.GfxDataReleaseDelegate,System.Object)" />.</param>
/// <remarks />
public delegate void GfxDataReleaseDelegate (IntPtr address, object context);

/// <summary>The delegate that is used when releasing the memory for a raster-based image.</summary>
/// <param name="pixels">The memory address of the pixels being released.</param>
/// <param name="context">The user data that was provided when creating the image.</param>
/// <remarks />
public delegate void GfxImageRasterReleaseDelegate (IntPtr pixels, object context);

/// <summary>The delegate that is used when releasing the memory for a surface.</summary>
/// <param name="address">The memory address of the pixels being released.</param>
/// <param name="context">The user data that was provided when creating the surface.</param>
/// <remarks />
public delegate void GfxSurfaceReleaseDelegate (IntPtr address, object context);

/// <summary>Represents the method that resolves the address of a Vulkan function by name.</summary>
/// <param name="name">The name of the Vulkan function to resolve.</param>
/// <param name="instance">The Vulkan instance handle to resolve the function against, or <see langword="null" /> when resolving a global or device-level function.</param>
/// <param name="device">The Vulkan device handle to resolve the function against, or <see langword="null" /> when resolving a global or instance-level function.</param>
/// <returns>A pointer to the resolved Vulkan function, or <see cref="F:System.IntPtr.Zero" /> if the function could not be found.</returns>
/// <remarks />
public delegate IntPtr GfxGpuVkGetProcedureAddressDelegate (string name, IntPtr instance, IntPtr device);

/// <summary>Represents the method that is called when Skia is finished using a wrapped Graphite backend texture and the caller may release the underlying resource.</summary>
/// <remarks />
public delegate void GfxGpuReleaseDelegate ();

/// <summary>Represents a callback method that receives the path and transformation matrix for each glyph when enumerating glyph paths.</summary>
/// <param name="path">The path of the glyph, or <see langword="null" /> if the glyph has no path.</param>
/// <param name="matrix">The transformation matrix to position the glyph.</param>
/// <remarks>The path is a copy that belongs to the callback, which may keep or change it. Dispose it when it is no longer needed.</remarks>
public delegate void GfxGlyphPathDelegate (GfxPath path, GfxMatrix matrix);

internal static unsafe partial class DelegateProxies
{
	// Application code that native code calls runs through one of the four methods below, in every callback, a new one
	// too. An exception that leaves a callback runs into the native code that called it, and that ends the process. So the
	// exception goes to the trace (CallbackFailures), and the native code gets the answer for a failure.
	// ApiTests.callbacks_let_no_exception_into_native_code checks it.

	// An object of the application, or of this library, whose methods native code calls: a stream, a drawable.
	private static TResult CallObject<TObject, TArgument, TResult> (void* context, string member, TArgument argument, Func<TObject, TArgument, TResult> call, TResult failure)
		where TObject : GfxObject
	{
		TObject target = null;
		try {
			target = GetUserData<TObject> ((IntPtr)context, out _);
			return call (target, argument);
		} catch (Exception exception) {
			CallbackFailures.Report (target, (target?.GetType () ?? typeof (TObject)).Name + "." + member, exception);
			return failure;
		}
	}

	// The same when the native object is gone. The handle is freed whatever the object does.
	private static void DestroyObject<TObject> (void* context, Action<TObject> destroy)
		where TObject : GfxObject
	{
		var target = GetUserData<TObject> ((IntPtr)context, out var gch);
		try {
			if (target != null)
				destroy (target);
		} catch (Exception exception) {
			CallbackFailures.Report (target, target.GetType ().Name + "." + nameof (target.Dispose), exception);
		} finally {
			gch.Free ();
		}
	}

	// A delegate that native code calls any number of times.
	private static TResult CallDelegate<TDelegate, TArgument, TResult> (void* context, TArgument argument, Func<TDelegate, TArgument, TResult> call, TResult failure)
		where TDelegate : Delegate
	{
		TDelegate del = null;
		try {
			del = Get<TDelegate> ((IntPtr)context, out _);
			return call (del, argument);
		} catch (Exception exception) {
			CallbackFailures.Report (del, typeof (TDelegate).Name, exception);
			return failure;
		}
	}

	// A delegate that native code calls once. The handle is freed whatever the delegate does.
	private static void CallDelegateOnce<TDelegate, TArgument> (void* context, TArgument argument, Action<TDelegate, TArgument> call)
		where TDelegate : Delegate
	{
		var del = Get<TDelegate> ((IntPtr)context, out var gch);
		try {
			call (del, argument);
		} catch (Exception exception) {
			CallbackFailures.Report (null, typeof (TDelegate).Name, exception);
		} finally {
			gch.Free ();
		}
	}

	// internal proxy implementations

	private static partial void GfxBitmapReleaseProxyImplementation (void* addr, void* context) =>
		CallDelegateOnce (context, (IntPtr)addr, static (GfxBitmapReleaseDelegate del, IntPtr address) => del.Invoke (address, null));

	private static partial void GfxDataReleaseProxyImplementation (void* ptr, void* context) =>
		CallDelegateOnce (context, (IntPtr)ptr, static (GfxDataReleaseDelegate del, IntPtr address) => del.Invoke (address, null));

	private static partial void GfxImageRasterReleaseProxyImplementation (void* addr, void* context) =>
		CallDelegateOnce (context, (IntPtr)addr, static (GfxImageRasterReleaseDelegate del, IntPtr address) => del.Invoke (address, null));

	private static partial void GfxSurfaceRasterReleaseProxyImplementation (void* addr, void* context) =>
		CallDelegateOnce (context, (IntPtr)addr, static (GfxSurfaceReleaseDelegate del, IntPtr address) => del.Invoke (address, null));

	private static partial void GfxImageRasterReleaseProxyImplementationForCoTaskMem (void* addr, void* context)
	{
		Marshal.FreeCoTaskMem ((IntPtr)addr);
	}

	// No library calls it. The desktop ones are built without Skia's own Vulkan backend, and the Android library takes the
	// delegate from the user data, because Skia calls the first functions it asks for without looking whether it got them:
	// see VulkanLookup there.
	private static partial IntPtr GfxGpuVkGetProxyImplementation (void* userData, void* name, IntPtr instance, IntPtr device) =>
		CallDelegate (userData, (Name: Marshal.PtrToStringUTF8 ((IntPtr)name), Instance: instance, Device: device),
			static (GfxGpuVkGetProcedureAddressDelegate del, (string Name, IntPtr Instance, IntPtr Device) a) => del.Invoke (a.Name, a.Instance, a.Device),
			failure: IntPtr.Zero);

	private static partial void GfxGpuReleaseProxyImplementation (void* releaseContext) =>
		CallDelegateOnce (releaseContext, 0, static (GfxGpuReleaseDelegate del, int _) => del.Invoke ());

	private static partial IntPtr GfxGpuImageProviderProxyImplementation (void* userData, IntPtr recorder, IntPtr image, byte mipmapped) =>
		// userData is a GCHandle pinned by GfxGpuContext.CreateRecorder; the
		// recorder keeps it alive for its own lifetime and frees it in DisposeNative.
		// Returning IntPtr.Zero drops the draw, same as if no callback were installed.
		CallDelegate (userData, (Recorder: recorder, Image: image, Mipmapped: mipmapped != 0),
			static (GfxGpuFindOrCreateImageProxy del, (IntPtr Recorder, IntPtr Image, bool Mipmapped) a) => del.Invoke (a.Recorder, a.Image, a.Mipmapped),
			failure: IntPtr.Zero);

	// After a failure Skia goes on with the next glyph.
	private static partial void GfxGlyphPathProxyImplementation (IntPtr pathOrNull, GfxMatrix* matrix, void* context) =>
		CallDelegate (context, (Path: pathOrNull, Matrix: *matrix), static (GfxGlyphPathDelegate del, (IntPtr Path, GfxMatrix Matrix) glyph) => {
			// Skia lends a path of its glyph cache, for this call only. The callback gets a copy of its own: one that is
			// kept stays valid, and changing it neither frees nor changes the glyph Skia draws.
			//was previously: SKPath.GetObject (pathOrNull, false);
			var path = glyph.Path == IntPtr.Zero ? null : GfxPath.GetObject (SkiaApi.sk_path_clone (glyph.Path));
			del.Invoke (path, glyph.Matrix);
			return true;
		}, failure: false);

	private static partial void GfxImageAsyncReadPixelsProxyImplementation (void* context, IntPtr result) =>
		// The captured Action<IntPtr> is the closure built by GfxImage/GfxSurface.RequestReadPixels.
		// `result` is non-owning and only valid for the duration of this invocation (it is IntPtr.Zero
		// on failure); the closure must read all data before returning. This fires at most once, so the
		// pinning handle is freed here.
		CallDelegateOnce (context, result, static (Action<IntPtr> del, IntPtr r) => del.Invoke (r));
}
