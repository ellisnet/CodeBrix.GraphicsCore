using System;
using System.ComponentModel;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents the backend/results of drawing to a canvas.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// The surface represents the backend/results of drawing to a canvas. For raster
/// drawing, the surface will be pixels, but (for example) when drawing into a
/// PDF or <xref:CodeBrix.GraphicsCore.Skia.GfxPicture> canvas, the surface stores the recorded
/// commands.
///
/// The surface always has non-zero dimensions. If there is a request for a new
/// surface, and either of the requested dimensions are zero, then <see langword="null" /> will
/// be returned.
///
/// Once you create a surface with one of its <xref:CodeBrix.GraphicsCore.Skia.GfxSurface.Create%2A>
/// methods, you can draw into the canvas returned by the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface.Canvas> property. Once the drawing is complete, you
/// can retrieve an <xref:CodeBrix.GraphicsCore.Skia.GfxImage> by calling the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface.Snapshot%2A> method.
///
/// ## Examples
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // configure our brush
///     var redBrush = new GfxPaint {
///         Color = new GfxColor(0xff, 0, 0),
///         IsStroke = true
///     };
///     var blueBrush = new GfxPaint {
///         Color = new GfxColor(0, 0, 0xff),
///         IsStroke = true
///     };
///
///     for (int i = 0; i < 64; i += 8) {
///         var rect = new GfxRect(i, i, 256 - i - 1, 256 - i - 1);
///         canvas.DrawRect(rect, (i % 16 == 0) ? redBrush : blueBrush);
///     }
/// }
/// ```
///
/// The example above produces the following:
///
/// ![GfxSurface](~/images/surface-rects.png "GfxSurface")
/// ]]></format></remarks>
public unsafe class GfxSurface : GfxObject, IGfxReferenceCounted
{
	// Skia's SkSurface lazily creates its SkCanvas once and returns the same raw
	// pointer for the surface's entire lifetime (SkSurface_Base::getCachedCanvas,
	// shared by all backends). The managed wrapper is therefore also stable, so we
	// cache it here to avoid a P/Invoke and a locked HandleDictionary lookup on every
	// access — a measurable win in draw-heavy render loops that fetch Canvas per draw.
	private GfxCanvas canvas;

	// The recorder that draws this surface, when there is one. Deleting the native surface sends its last drawing
	// commands to the recorder, which only the recorder's thread may do; see Dispose (bool). Every object that owns a
	// reference to a Graphite surface has this, and has its reference counted by the recorder.
	private GfxGpuRecorder recorder;

	internal GfxSurface (IntPtr h, bool owns)
		: base (h, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer. The resources of a surface that was made with a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuRecorder" /> are then freed later still: when the recorder snaps its next recording or makes its next surface, or when it is disposed.</remarks>
	protected override void Dispose (bool disposing)
	{
		if (recorder != null && OwnsHandle && Handle != IntPtr.Zero) {
			// A surface nobody disposed is finalized on the finalizer thread, while its recorder may be drawing on
			// another one: the recorder then deletes it with its next call. SkiaSharp deletes it here, which crashes Skia.
			if (!disposing && recorder.AdoptSurface (Handle))
				OwnsHandle = false;
			else
				GfxGpuRecorder.RemoveSurfaceReference (Handle);
		}

		base.Dispose (disposing);
	}

	private static GfxSurface GetObject (IntPtr handle, GfxGpuRecorder recorder)
	{
		var surface = GetObject (handle);
		if (surface != null) {
			surface.recorder = recorder;
			recorder.AddSurface (handle);
		}
		return surface;
	}

	// Only the recorder can draw a Graphite surface, and Skia uses it without looking whether it is still there. What the
	// surface has already can be read with the context all the same.
	private void RequireRecorder ()
	{
		if (recorder != null && recorder.IsDisposed)
			throw new ObjectDisposedException (nameof (GfxGpuRecorder), "The recorder of this surface is disposed. Nothing can be drawn on the surface any more.");
	}

	// The recorder is about to be deleted.
	internal void EndCanvas ()
	{
		LeaveNWayCanvases ();
		canvas?.DisposeInternal ();
		canvas = null;
	}

	// The object for the surface of a canvas; takes over one reference. When it has to be a new one, because the first
	// was collected, the new object must know the recorder as well, or its finalizer would delete a Graphite surface.
	internal static GfxSurface GetObjectOfCanvas (IntPtr handle) =>
		GetOrAddObject (handle, true, true, (h, o) => new GfxSurface (h, o) { recorder = GfxGpuRecorder.AddSurfaceReference (h) });

	/// <summary>Releases managed resources.</summary>
	/// <remarks />
	protected override void DisposeManaged ()
	{
		base.DisposeManaged ();

		// Drop the cached wrapper; it is an owned child and was already torn down by
		// base disposal. A fresh surface gets its own canvas, so nothing to reuse.
		canvas = null;
	}

	// RASTER surface

	/// <summary>Creates a new surface with the specified image parameters.</summary>
	/// <param name="info">Contains the image configuration parameters.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer with the parameters specified in <paramref name="info" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info) =>
		Create (info, 0, null);

	/// <summary>Creates a new surface from the specified image parameters.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer with the parameters specified in <paramref name="info" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, int rowBytes) =>
		Create (info, rowBytes, null);

	/// <summary>Creates a new surface from the specified image parameters and surface properties.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer with the parameters specified in <paramref name="info" />and the properties specified in <paramref name="props" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, GfxSurfaceProperties props) =>
		Create (info, 0, props);

	/// <summary>Creates a new surface from the specified image parameters and surface properties.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer with the parameters specified in <paramref name="info" />and the properties specified in <paramref name="props" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, int rowBytes, GfxSurfaceProperties props)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var surface = GetObject (SkiaApi.sk_surface_new_raster (&cinfo, (IntPtr)rowBytes, props?.Handle ?? IntPtr.Zero));
		GC.KeepAlive (props);
		return surface;
	}

	// convenience RASTER DIRECT to use a GfxPixmap instead of GfxImageInfo and IntPtr

	/// <summary>Creates a new surface with the specified pixmap.</summary>
	/// <param name="pixmap">The pixmap.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>The surface draws into the pixels of the pixmap. When they belong to a bitmap, a surface or an image (the pixmap comes from its <c>PeekPixels</c>), the surface keeps that object from being collected; disposing it still frees the pixels. Pixels at an address of the application are the application's: nothing here keeps them.</remarks>
	public static GfxSurface Create (GfxPixmap pixmap) =>
		Create (pixmap, null);

	/// <summary>Creates a new surface with the specified pixmap and surface properties.</summary>
	/// <param name="pixmap">The pixmap.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>The surface draws into the pixels of the pixmap. When they belong to a bitmap, a surface or an image (the pixmap comes from its <c>PeekPixels</c>), the surface keeps that object from being collected; disposing it still frees the pixels. Pixels at an address of the application are the application's: nothing here keeps them.</remarks>
	public static GfxSurface Create (GfxPixmap pixmap, GfxSurfaceProperties props)
	{
		if (pixmap == null) {
			throw new ArgumentNullException (nameof (pixmap));
		}
		return Referenced (Create (pixmap.Info, pixmap.GetPixels (), pixmap.RowBytes, null, null, props), pixmap.pixelSource);
	}

	// RASTER DIRECT surface

	/// <summary>Creates a new surface with the specified image parameters using a provided buffer.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels) =>
		Create (info, pixels, info.RowBytes, null, null, null);

	/// <summary>Creates a new surface with the specified image parameters using a provided buffer.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer that will be backend by the in-memory buffer provided in <paramref name="pixels" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels, int rowBytes) =>
		Create (info, pixels, rowBytes, null, null, null);

	/// <summary>Creates a new surface with the specified image parameters using a provided buffer.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <param name="releaseProc">The delegate to invoke when the surface is about to be disposed.</param>
	/// <param name="context">The user data to use when invoking the delegate.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxSurfaceReleaseDelegate releaseProc, object context) =>
		Create (info, pixels, rowBytes, releaseProc, context, null);

	/// <summary>Creates a new surface from the specified image parameters and surface properties.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer with the parameters specified in <paramref name="info" />and the properties specified in <paramref name="props" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels, GfxSurfaceProperties props) =>
		Create (info, pixels, info.RowBytes, null, null, props);

	/// <summary>Creates a new surface from the specified image parameters, the provided buffer and surface properties.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks>This will create a buffer that will be backend by the in-memory buffer provided in <paramref name="pixels" />.</remarks>
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxSurfaceProperties props) =>
		Create (info, pixels, rowBytes, null, null, props);

	/// <summary>Creates a new surface with the specified image parameters using a provided buffer.</summary>
	/// <param name="info">The image configuration parameters.</param>
	/// <param name="pixels">The pointer to an in memory-buffer that can hold the image as specified.</param>
	/// <param name="rowBytes">The number of bytes per row in the pixel buffer.</param>
	/// <param name="releaseProc">The delegate to invoke when the surface is about to be disposed.</param>
	/// <param name="context">The user data to use when invoking the delegate.</param>
	/// <param name="props">The surface property configuration.</param>
	/// <returns>Returns the new surface if it could be created and the configuration is supported, otherwise <see langword="null" />.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxSurfaceReleaseDelegate releaseProc, object context, GfxSurfaceProperties props)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var del = releaseProc != null && context != null
			? new GfxSurfaceReleaseDelegate ((addr, _) => releaseProc (addr, context))
			: releaseProc;
		DelegateProxies.Create (del, out _, out var ctx);
		var proxy = del != null ? DelegateProxies.GfxSurfaceRasterReleaseProxy : null;
		var surface = GetObject (SkiaApi.sk_surface_new_raster_direct (&cinfo, (void*)pixels, (IntPtr)rowBytes, proxy, (void*)ctx, props?.Handle ?? IntPtr.Zero));
		GC.KeepAlive (props);
		return surface;
	}

	// GPU BACKEND RENDER TARGET surface

	// GPU BACKEND TEXTURE surface

	// GPU NEW surface

	// Graphite-backed render target

	/// <summary>Creates a Graphite-backed surface for the specified recorder.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="info">The image info describing the size and format of the surface.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxImageInfo info) =>
		Create (recorder, info, mipmapped: false, props: null);

	/// <summary>Creates a Graphite-backed surface for the specified recorder, optionally with mipmaps.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="info">The image info describing the size and format of the surface.</param>
	/// <param name="mipmapped"><see langword="true" /> to allocate the surface with mipmaps; otherwise, <see langword="false" />.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxImageInfo info, bool mipmapped) =>
		Create (recorder, info, mipmapped, props: null);

	/// <summary>Creates a Graphite-backed surface for the specified recorder, using the specified surface properties.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="info">The image info describing the size and format of the surface.</param>
	/// <param name="props">The surface properties to use.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxImageInfo info, GfxSurfaceProperties props) =>
		Create (recorder, info, mipmapped: false, props);

	/// <summary>Creates a Graphite-backed surface for the specified recorder, optionally with mipmaps and using the specified surface properties.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="info">The image info describing the size and format of the surface.</param>
	/// <param name="mipmapped"><see langword="true" /> to allocate the surface with mipmaps; otherwise, <see langword="false" />.</param>
	/// <param name="props">The surface properties to use.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxImageInfo info, bool mipmapped, GfxSurfaceProperties props)
	{
		if (recorder == null)
			throw new ArgumentNullException (nameof (recorder));

		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		recorder.DeleteAdoptedSurfaces ();
		var surface = GetObject (SkiaApi.sk_graphite_surface_make_render_target (recorder.Handle, &cinfo, mipmapped, props?.Handle ?? IntPtr.Zero), recorder);
		GC.KeepAlive (recorder);
		GC.KeepAlive (props);
		return surface;
	}

	// Graphite-backed surface wrapping a caller-allocated GPU texture

	/// <summary>Creates a Graphite-backed surface that renders into an existing backend texture.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="backendTexture">The backend texture to render into.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType) =>
		Create (recorder, backendTexture, colorType, colorSpace: null, props: null);

	/// <summary>Creates a Graphite-backed surface that renders into an existing backend texture, using the specified color space.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="backendTexture">The backend texture to render into.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="colorSpace">The color space of the texture, or <see langword="null" /> to use no color space.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxColorSpace colorSpace) =>
		Create (recorder, backendTexture, colorType, colorSpace, props: null);

	/// <summary>Creates a Graphite-backed surface that renders into an existing backend texture, using the specified color space and surface properties.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="backendTexture">The backend texture to render into.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="colorSpace">The color space of the texture, or <see langword="null" /> to use no color space.</param>
	/// <param name="props">The surface properties to use.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxColorSpace colorSpace, GfxSurfaceProperties props) =>
		Create (recorder, backendTexture, colorType, colorSpace, props, releaseProc: null);

	/// <summary>Creates a Graphite-backed surface that renders into an existing backend texture, invoking a callback when Skia no longer needs the texture.</summary>
	/// <param name="recorder">The recorder that the surface is created for.</param>
	/// <param name="backendTexture">The backend texture to render into.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="colorSpace">The color space of the texture, or <see langword="null" /> to use no color space.</param>
	/// <param name="props">The surface properties to use.</param>
	/// <param name="releaseProc">The callback invoked when Skia is finished using the texture, or <see langword="null" /> for none.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxSurface Create (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxColorSpace colorSpace, GfxSurfaceProperties props, GfxGpuReleaseDelegate releaseProc)
	{
		if (recorder == null)
			throw new ArgumentNullException (nameof (recorder));
		if (backendTexture == null)
			throw new ArgumentNullException (nameof (backendTexture));

		DelegateProxies.Create (releaseProc, out _, out var ctx);
		var proxy = releaseProc != null ? DelegateProxies.GfxGpuReleaseProxy : null;

		recorder.DeleteAdoptedSurfaces ();
		var surface = GetObject (SkiaApi.sk_graphite_surface_wrap_backend_texture (
			recorder.Handle,
			backendTexture.Handle,
			colorType.ToNative (),
			colorSpace?.Handle ?? IntPtr.Zero,
			props?.Handle ?? IntPtr.Zero,
			proxy,
			(void*)ctx), recorder);
		GC.KeepAlive (recorder);
		GC.KeepAlive (backendTexture);
		GC.KeepAlive (colorSpace);
		GC.KeepAlive (props);
		return surface;
	}


	// NULL surface

	/// <summary>Creates a new surface without any backing pixels.</summary>
	/// <param name="width">The desired width for the surface.</param>
	/// <param name="height">The desired height for the surface.</param>
	/// <returns>Returns the new surface if it could be created, otherwise <see langword="null" />.</returns>
	/// <remarks>Drawing to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> returned from <see cref="P:CodeBrix.GraphicsCore.Skia.GfxSurface.Canvas" /> has no effect. Calling <see cref="M:CodeBrix.GraphicsCore.Skia.GfxSurface.Snapshot" /> on the returned <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" /> returns <see langword="null" />.</remarks>
	public static GfxSurface CreateNull (int width, int height) =>
		GetObject (SkiaApi.sk_surface_new_null (width, height));

	//

	/// <summary>Gets the canvas for this surface which can be used for drawing into it.</summary>
	/// <value>The canvas for this surface.</value>
	/// <remarks>The canvas belongs to the surface: disposing the surface ends it. The canvas keeps the surface from being collected.</remarks>
	public GfxCanvas Canvas {
		get {
			// Re-fetch if not yet cached, or if the cached wrapper was disposed out from
			// under us (e.g. a caller explicitly disposed the surface-owned canvas).
			if (canvas == null || canvas.Handle == IntPtr.Zero) {
				RequireRecorder ();
				canvas = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_surface_get_canvas (Handle), false, unrefExisting: false), this);
			}
			GC.KeepAlive (this);
			return canvas;
		}
	}

	/// <summary>Gets the surface property configuration.</summary>
	/// <value>The surface property configuration.</value>
	/// <remarks />
	public GfxSurfaceProperties SurfaceProperties {
		get {
			var result = OwnedBy (GfxSurfaceProperties.GetObject (SkiaApi.sk_surface_get_props (Handle), false), this);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Takes a snapshot of the surface and returns it as an image.</summary>
	/// <returns>An <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> that contains a snapshot of the current image.</returns>
	/// <remarks>You can use this method to take an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> snapshot of the current state of the surface.</remarks>
	public GfxImage Snapshot ()
	{
		RequireRecorder ();
		var result = GfxImage.GetObject (SkiaApi.sk_surface_new_image_snapshot (Handle));
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Creates an image from the specified area of the surface.</summary>
	/// <param name="bounds">The bounds of the area to capture.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> containing the captured area.</returns>
	/// <remarks />
	public GfxImage Snapshot (GfxRectI bounds)
	{
		RequireRecorder ();
		var result = GfxImage.GetObject (SkiaApi.sk_surface_new_image_snapshot_with_crop (Handle, &bounds));
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Draws this surface onto the specified canvas at the given position.</summary>
	/// <param name="canvas">The canvas onto which this surface is drawn.</param>
	/// <param name="x">The x-coordinate of the destination position.</param>
	/// <param name="y">The y-coordinate of the destination position.</param>
	/// <param name="paint">The paint to apply when drawing, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks />
	public void Draw (GfxCanvas canvas, float x, float y, GfxPaint paint)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		SkiaApi.sk_surface_draw (Handle, canvas.Handle, x, y, paint == null ? IntPtr.Zero : paint.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (canvas);
		GC.KeepAlive (paint);
	}

	/// <summary>Draws the surface onto the specified canvas at the given location using the specified sampling options and paint.</summary>
	/// <param name="canvas">The canvas onto which to draw the surface.</param>
	/// <param name="p">The location at which to draw the upper-left corner of the surface.</param>
	/// <param name="sampling">The sampling options to apply when scaling or filtering the surface.</param>
	/// <param name="paint">The paint to use when drawing the surface, or <see langword="null" /> for default rendering.</param>
	/// <remarks></remarks>
	public void Draw (GfxCanvas canvas, GfxPoint p, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		Draw (canvas, p.X, p.Y, sampling, paint);
	}

	/// <summary>Draws this surface onto the specified canvas at the given position.</summary>
	/// <param name="canvas">The canvas onto which this surface is drawn.</param>
	/// <param name="x">The x-coordinate of the destination position.</param>
	/// <param name="y">The y-coordinate of the destination position.</param>
	/// <param name="sampling">The sampling options to use when drawing.</param>
	/// <param name="paint">The paint to apply when drawing, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks></remarks>
	public void Draw (GfxCanvas canvas, float x, float y, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		SkiaApi.sk_surface_draw_with_sampling (Handle, canvas.Handle, x, y, &sampling, paint == null ? IntPtr.Zero : paint.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (canvas);
		GC.KeepAlive (paint);
	}

	/// <summary>Returns the pixels, if they are available.</summary>
	/// <returns>Returns the pixels, if they are available, otherwise <see langword="null" />.</returns>
	/// <remarks>If the pixels are available, then the surface is only valid until the surface changes in any way, in which case the pixmap becomes invalid.</remarks>
	public GfxPixmap PeekPixels ()
	{
		var pixmap = new GfxPixmap ();
		var result = PeekPixels (pixmap);
		if (result) {
			return pixmap;
		} else {
			pixmap.Dispose ();
			return null;
		}
	}

	/// <summary>Returns the pixmap of the surface.</summary>
	/// <param name="pixmap">The pixmap to receive the pixel information.</param>
	/// <returns>Returns <see langword="true" /> on success, or <see langword="false" /> if the surface does not have access to pixel data.</returns>
	/// <remarks />
	public bool PeekPixels (GfxPixmap pixmap)
	{
		if (pixmap == null)
			throw new ArgumentNullException (nameof (pixmap));

		var result = SkiaApi.sk_surface_peek_pixels (Handle, pixmap.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (pixmap);
		if (result)
			pixmap.pixelSource = this;
		return result;
	}

	/// <summary>Copies the pixels from the surface into the specified buffer.</summary>
	/// <param name="dstInfo">The image information describing the destination pixel buffer.</param>
	/// <param name="dstPixels">The pixel buffer to read the pixel data into.</param>
	/// <param name="dstRowBytes">The number of bytes in each row of in the destination buffer.</param>
	/// <param name="srcX">The source x-coordinate to start reading from.</param>
	/// <param name="srcY">The source y-coordinate to start reading from.</param>
	/// <returns>Returns <see langword="true" /> if the pixels were read, or <see langword="false" /> if there was an error.</returns>
	/// <remarks>This method may return <see langword="false" /> if the source rectangle [<paramref name="srcX" />, <paramref name="srcY" />, dstInfo.Width, dstInfo.Height] does not intersect the surface, or if the color type/alpha type could not be converted to the destination types.</remarks>
	public bool ReadPixels (GfxImageInfo dstInfo, IntPtr dstPixels, int dstRowBytes, int srcX, int srcY)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref dstInfo);
		var result = SkiaApi.sk_surface_read_pixels (Handle, &cinfo, (void*)dstPixels, (IntPtr)dstRowBytes, srcX, srcY);
		GC.KeepAlive (this);
		return result;
	}

	// RequestReadPixels

	/// <summary>Asynchronously reads pixels from the surface into a result delivered to a callback, using nearest sampling.</summary>
	/// <param name="info">The image info describing the desired size and format of the result.</param>
	/// <param name="srcRect">The rectangle of the surface to read, in pixels.</param>
	/// <param name="callback">The callback invoked with the read result, or <see langword="null" /> if the read fails; the result is valid only for the duration of the call.</param>
	/// <remarks />
	public void RequestReadPixels (GfxImageInfo info, GfxRectI srcRect, Action<GfxImageReadPixelsResult> callback) =>
		RequestReadPixels (info, srcRect, GfxImageRescaleGamma.Src, GfxImageRescaleMode.Nearest, callback);

	/// <summary>Asynchronously reads and rescales pixels from the surface into a result delivered to a callback.</summary>
	/// <param name="info">The image info describing the desired size and format of the result.</param>
	/// <param name="srcRect">The rectangle of the surface to read, in pixels.</param>
	/// <param name="rescaleGamma">One of the enumeration values that specifies the gamma space used for rescaling.</param>
	/// <param name="rescaleMode">One of the enumeration values that specifies the sampling algorithm used for rescaling.</param>
	/// <param name="callback">The callback invoked with the read result, or <see langword="null" /> if the read fails; the result is valid only for the duration of the call.</param>
	/// <remarks />
	public void RequestReadPixels (GfxImageInfo info, GfxRectI srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, Action<GfxImageReadPixelsResult> callback)
	{
		if (callback == null)
			throw new ArgumentNullException (nameof (callback));

		Action<IntPtr> handler = raw => {
			using var result = raw == IntPtr.Zero ? null : new GfxImageReadPixelsResult (raw, info);
			callback (result);
			// Keep this surface alive until the (possibly deferred) callback fires.
			GC.KeepAlive (this);
		};
		DelegateProxies.Create (handler, out _, out var ctx);

		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		SkiaApi.sk_surface_async_rescale_and_read_pixels (Handle, &cinfo, &srcRect, rescaleGamma, rescaleMode, DelegateProxies.GfxImageAsyncReadPixelsProxy, (void*)ctx);
		GC.KeepAlive (this);
	}

	/// <summary>Ensures all pending draw operations are submitted.</summary>
	/// <remarks>Raster and Graphite surfaces have no pending work to flush here, so this method does nothing. Graphite work is submitted by snapping the <see cref="GfxGpuRecorder" /> and inserting the recording into the <see cref="GfxGpuContext" />.</remarks>
	public void Flush () => Flush (true);

	/// <summary>Ensures all pending draw operations are submitted, with the specified options.</summary>
	/// <param name="submit">Whether to submit the commands.</param>
	/// <param name="synchronous">Whether to wait for the work to finish.</param>
	/// <remarks>Raster and Graphite surfaces have no pending work to flush here, so this method does nothing. Graphite work is submitted by snapping the <see cref="GfxGpuRecorder" /> and inserting the recording into the <see cref="GfxGpuContext" />.</remarks>
	public void Flush (bool submit, bool synchronous = false)
	{
	}

	internal static GfxSurface GetObject (IntPtr handle, bool owns = true, bool unrefExisting = true) =>
		GetOrAddObject (handle, owns, unrefExisting, (h, o) => new GfxSurface (h, o));
}
