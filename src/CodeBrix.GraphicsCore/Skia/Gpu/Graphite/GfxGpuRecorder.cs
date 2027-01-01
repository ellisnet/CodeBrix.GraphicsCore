using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
#if DEBUG
using GCHandle = CodeBrix.GraphicsCore.Skia.GCHandleProxy;
#endif

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Records drawing commands issued against Graphite-backed surfaces and snapshots them into recordings for insertion into a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuContext" />.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// Create a recorder from a context with <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext.CreateRecorder(System.Int64)>. Draw into Graphite-backed surfaces created for the recorder, call <xref:CodeBrix.GraphicsCore.Skia.GfxGpuRecorder.Snap> to capture the work as a <xref:CodeBrix.GraphicsCore.Skia.GfxGpuRecording>, then insert and submit the recording through the context.
///
/// A recorder is not thread-safe; use one recorder per thread. That includes disposing its surfaces. A surface the application did not dispose is freed on the recorder's thread too: by the next call of <xref:CodeBrix.GraphicsCore.Skia.GfxGpuRecorder.Snap> or <xref:CodeBrix.GraphicsCore.Skia.GfxSurface.Create%2A> after the garbage collector found it, or when the recorder is disposed. This type wraps a native Skia resource and implements `IDisposable`.
/// ]]></format></remarks>
public unsafe class GfxGpuRecorder : GfxObject
{
	// Pin keeping the user's image-upload callback alive while Skia's FfiImageProvider
	// can dispatch into it. Freed in DisposeNative AFTER the native recorder is destroyed.
	private GCHandle pinnedImageCallback;

	// Optional cleanup hook for whatever state the callback's closure captured
	// (typically a GfxGpuImageCache). Runs BEFORE the native recorder is
	// destroyed — graphite-backed images cached against this recorder are only
	// safe to release while the recorder is still alive.
	private Action imageCallbackDispose;

	// Native surfaces of this recorder whose objects were finalized. Skia has no lock around what a recorder and its
	// surfaces share, so the recorder's own thread deletes them. Null while there is none.
	private readonly object adoptedSurfacesLock = new object ();
	private List<IntPtr> adoptedSurfaces;
	private bool isNativeDeleted;

	// Kept from being collected: the native recorder uses what belongs to the native context.
	internal GfxGpuContext context;

	// The recorder of every native Graphite surface that is still alive, and how many references to the surface there are:
	// one for each GfxSurface that owns one, one for each time a recorder has adopted it. A second object for a surface
	// finds the recorder here. The entry goes before the last reference does, so a later surface at the same address,
	// which may be one on the CPU, never finds it. The recorder is held weakly, to be collected when the application
	// dropped it with its surfaces; until its finalizer has run it can still be reached.
	private static readonly Dictionary<IntPtr, SurfaceEntry> surfaces = new Dictionary<IntPtr, SurfaceEntry> ();

	private sealed class SurfaceEntry
	{
		public WeakReference<GfxGpuRecorder> Recorder;
		public int References;
	}

	internal GfxGpuRecorder (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	internal void AttachImageCallback (GCHandle pinned, Action onDispose)
	{
		pinnedImageCallback = pinned;
		imageCallbackDispose = onDispose;
	}

	// A native surface was made with this recorder, and an object has the reference to it.
	internal void AddSurface (IntPtr surface)
	{
		lock (surfaces)
			surfaces[surface] = new SurfaceEntry { Recorder = new WeakReference<GfxGpuRecorder> (this, trackResurrection: true), References = 1 };
	}

	// Another object got a reference to a native surface. Returns its recorder, or null when it is not a Graphite surface.
	internal static GfxGpuRecorder AddSurfaceReference (IntPtr surface)
	{
		lock (surfaces) {
			if (!surfaces.TryGetValue (surface, out var entry) || !entry.Recorder.TryGetTarget (out var recorder))
				return null;
			entry.References++;
			return recorder;
		}
	}

	// A reference to a native Graphite surface is about to be released.
	internal static void RemoveSurfaceReference (IntPtr surface)
	{
		lock (surfaces) {
			if (surfaces.TryGetValue (surface, out var entry) && --entry.References == 0)
				surfaces.Remove (surface);
		}
	}

	// Called by a surface's finalizer: takes over its reference. False when there is no native recorder any more; the
	// surface has then lost its connection to it, and any thread may delete it.
	internal bool AdoptSurface (IntPtr surface)
	{
		lock (adoptedSurfacesLock) {
			if (isNativeDeleted || !OwnsHandle)
				return false;
			(adoptedSurfaces ??= new List<IntPtr> ()).Add (surface);
			return true;
		}
	}

	// Called on the recorder's thread, before it does anything else.
	internal void DeleteAdoptedSurfaces ()
	{
		if (Volatile.Read (ref adoptedSurfaces) == null)
			return;

		List<IntPtr> adopted;
		lock (adoptedSurfacesLock) {
			adopted = adoptedSurfaces;
			adoptedSurfaces = null;
		}
		if (adopted == null)
			return;
		foreach (var surface in adopted) {
			RemoveSurfaceReference (surface);
			SkiaApi.sk_refcnt_safe_unref (surface);
		}
	}

	// The canvases of this recorder's surfaces end with it.
	private void EndCanvases ()
	{
		List<IntPtr> own;
		lock (surfaces) {
			own = new List<IntPtr> ();
			foreach (var surface in surfaces) {
				if (surface.Value.Recorder.TryGetTarget (out var recorder) && recorder == this)
					own.Add (surface.Key);
			}
		}
		foreach (var surface in own) {
			if (GetInstance<GfxSurface> (surface, out var instance))
				instance.EndCanvas ();
		}
	}

	/// <summary>Releases the native resources used by the recorder.</summary>
	/// <remarks />
	protected override void DisposeNative ()
	{
		// A surface keeps its recorder, so in the finalizer there is none.
		if (!fromFinalizer)
			EndCanvases ();
		DeleteAdoptedSurfaces ();
		imageCallbackDispose?.Invoke ();
		imageCallbackDispose = null;

		SkiaApi.sk_graphite_recorder_delete (Handle);

		// Surfaces finalized since the call above. Deleting the recorder has disconnected them.
		lock (adoptedSurfacesLock)
			isNativeDeleted = true;
		DeleteAdoptedSurfaces ();

		if (pinnedImageCallback.IsAllocated) {
			pinnedImageCallback.Free ();
			pinnedImageCallback = default;
		}
	}

	/// <summary>Gets the graphics backend that this recorder uses.</summary>
	/// <value>One of the enumeration values that indicates the backend.</value>
	/// <remarks />
	public GfxGpuBackend Backend {
		get {
			var result = SkiaApi.sk_graphite_recorder_get_backend (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the maximum texture dimension supported by the recorder's backend, in pixels.</summary>
	/// <value>The maximum texture size, in pixels.</value>
	/// <remarks />
	public int MaxTextureSize {
		get {
			var result = SkiaApi.sk_graphite_recorder_get_max_texture_size (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the number of bytes of GPU memory in the recorder's own resource cache that count against its budget.</summary>
	/// <value>The current budgeted GPU memory usage, in bytes.</value>
	/// <exception cref="PlatformNotSupportedException">Always on Android, where the renderer does not tell.</exception>
	/// <remarks>The budget is the one given to <see cref="GfxGpuContext.CreateRecorder(long)" />. What the context keeps is counted by <see cref="GfxGpuContext.CurrentBudgetedBytes" />.</remarks>
	public long CurrentBudgetedBytes {
		get {
			var result = SkiaApi.sk_graphite_recorder_get_current_budgeted_bytes (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Captures the commands recorded so far into a new recording and resets the recorder for further recording.</summary>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuRecording" />, or <see langword="null" /> if there was nothing to record.</returns>
	/// <remarks />
	public GfxGpuRecording Snap ()
	{
		DeleteAdoptedSurfaces ();
		IntPtr handle = SkiaApi.sk_graphite_recorder_snap (Handle);
		GC.KeepAlive (this);
		return handle == IntPtr.Zero ? null : new GfxGpuRecording (handle, true);
	}

	/// <summary>Frees the GPU resources that the recorder keeps in its own cache, beside the one of the context.</summary>
	/// <remarks>
	/// <para>What is still in use stays, also what the GPU has not finished with. To free as much as possible, submit, wait for the GPU, and free the context's resources after the recorder's. Like everything else of a recorder, it belongs on the recorder's thread. The next drawing is slower, because what it needs is made again: call it when memory is short, not in every frame.</para>
	/// <para>On Android nothing is freed while one of the recorder's surfaces is alive: dispose them first.</para>
	/// </remarks>
	public void FreeGpuResources ()
	{
		DeleteAdoptedSurfaces ();
		SkiaApi.sk_graphite_recorder_free_gpu_resources (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Purges GPU resources in the recorder's own cache that have not been used for at least the specified duration.</summary>
	/// <param name="duration">The minimum time a resource must have been unused before it is purged.</param>
	/// <exception cref="PlatformNotSupportedException">Always on Android; use <see cref="FreeGpuResources" /> there.</exception>
	/// <remarks />
	public void PerformDeferredCleanup (TimeSpan duration)
	{
		if (duration < TimeSpan.Zero)
			throw new ArgumentOutOfRangeException (nameof (duration), duration, "Must be non-negative.");
		DeleteAdoptedSurfaces ();
		SkiaApi.sk_graphite_recorder_perform_deferred_cleanup (Handle, (long)duration.TotalMilliseconds);
		GC.KeepAlive (this);
	}

	/// <summary>Creates a new backend texture that is owned by the recorder's context.</summary>
	/// <param name="width">The width of the texture, in pixels.</param>
	/// <param name="height">The height of the texture, in pixels.</param>
	/// <param name="info">The texture descriptor.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuBackendTexture" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public GfxGpuBackendTexture CreateBackendTexture (int width, int height, GfxGpuTextureInfo info)
	{
		if (info == null)
			throw new ArgumentNullException (nameof (info));
		if (width <= 0)
			throw new ArgumentOutOfRangeException (nameof (width), width, "Must be positive.");
		if (height <= 0)
			throw new ArgumentOutOfRangeException (nameof (height), height, "Must be positive.");
		IntPtr handle = SkiaApi.sk_graphite_recorder_create_backend_texture (Handle, width, height, info.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (info);
		return handle == IntPtr.Zero ? null : new GfxGpuBackendTexture (handle, true);
	}

	/// <summary>Deletes a backend texture that was created by this recorder.</summary>
	/// <param name="backendTexture">The backend texture to delete.</param>
	/// <remarks />
	public void DeleteBackendTexture (GfxGpuBackendTexture backendTexture)
	{
		if (backendTexture == null)
			throw new ArgumentNullException (nameof (backendTexture));
		SkiaApi.sk_graphite_recorder_delete_backend_texture (Handle, backendTexture.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (backendTexture);
	}
}
