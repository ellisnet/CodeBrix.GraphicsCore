using System;
using System.Text;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// TODO: carefully consider the `PeekPixels`, `ReadPixels`

/// <summary>Encapsulates all of the state about drawing into a device (bitmap or surface).</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// A canvas encapsulates all of the state about drawing into a device (bitmap or
/// surface).
///
/// This includes a reference to the device itself, and a stack of matrix/clip
/// values. For any given draw call (e.g. DrawRect), the geometry of the object
/// being drawn is transformed by the concatenation of all the matrices in the
/// stack. The transformed geometry is clipped by the intersection of all of the
/// clips in the stack.
///
/// While the canvas holds the state of the drawing device, the state (style) of
/// the object being drawn is held by the paint, which is provided as a parameter
/// to each of the "Draw" methods. The paint holds attributes such as color,
/// typeface, the text size, the stroke width, the shader (for example, gradients,
/// patterns), etc.
///
/// The canvas is returned when accessing the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface.Canvas?displayProperty=nameWithType> property of a
/// surface.
///
/// ### Construction
///
/// SkiaSharp has multiple backends which receive <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas>
/// drawing commands, including:
///
///  * Raster Surface
///  * GPU Surface
///  * PDF Document
///  * XPS Document _(experimental)_
///  * SVG Canvas _(experimental)_
///  * Picture
///  * Null Canvas _(for testing)_
///
/// #### Constructing a Raster Surface
///
/// The raster backend draws to a block of memory. This memory can be managed by
/// SkiaSharp or by the client.
///
/// The recommended way of creating a canvas for the Raster and Graphite backends is
/// to use a <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>, which is an object that manages the
/// memory into which the canvas commands are drawn.
///
/// ```csharp
/// // define the surface properties
/// var info = new GfxImageInfo(256, 256);
///
/// // construct a new surface
/// var surface = GfxSurface.Create(info);
///
/// // get the canvas from the surface
/// var canvas = surface.Canvas;
///
/// // draw on the canvas ...
/// ```
///
/// Alternatively, we could have specified the memory for the surface explicitly,
/// instead of asking SkiaSharp to manage it.
///
/// ```csharp
/// // define the surface properties
/// var info = new GfxImageInfo(256, 256);
///
/// // allocate memory
/// var memory = Marshal.AllocCoTaskMem(info.BytesSize);
///
/// // construct a surface around the existing memory
/// var surface = GfxSurface.Create(info, memory, info.RowBytes);
///
/// // get the canvas from the surface
/// var canvas = surface.Canvas;
///
/// // draw on the canvas ...
/// ```
///
/// #### Constructing a GPU Surface
///
/// GPU surfaces are drawn by Graphite. An <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext> owns
/// the GPU device (created on Dawn with
/// <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext.CreateWebGpu*>), and an
/// <xref:CodeBrix.GraphicsCore.Skia.GfxGpuRecorder> records the drawing commands of the
/// surfaces created from it. The recorded work is snapped into a recording, inserted into
/// the context and submitted to the GPU.
///
/// ```csharp
/// // a Dawn device must be created first
///
/// // define the surface properties
/// var info = new GfxImageInfo(256, 256);
///
/// // create the surface
/// using var context = GfxGpuContext.CreateWebGpu(backendContext);
/// using var recorder = context.CreateRecorder();
/// using var surface = GfxSurface.Create(recorder, info);
///
/// // draw on the canvas ...
/// surface.Canvas.Clear(GfxColors.White);
///
/// // submit the work
/// using var recording = recorder.Snap();
/// context.InsertRecording(recording);
/// context.Submit();
/// ```
///
/// #### Constructing a PDF Document
///
/// The PDF backend uses <xref:CodeBrix.GraphicsCore.Skia.GfxDocument> instead of
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>, since a document must include multiple pages.
///
/// ```csharp
/// // create the document
/// var stream = GfxFileWStream.OpenStream("document.pdf");
/// var document = GfxDocument.CreatePdf(stream);
///
/// // get the canvas from the page
/// var canvas = document.BeginPage(256, 256);
///
/// // draw on the canvas ...
///
/// // end the page and document
/// document.EndPage();
/// document.Close();
/// ```
///
/// #### Constructing a XPS Document _(experimental)_
///
/// The XPS backend uses <xref:CodeBrix.GraphicsCore.Skia.GfxDocument> instead of
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>, since a document must include multiple pages.
///
/// ```csharp
/// // create the document
/// var stream = GfxFileWStream.OpenStream("document.xps");
/// var document = GfxDocument.CreateXps(stream);
///
/// // get the canvas from the page
/// var canvas = document.BeginPage(256, 256);
///
/// // draw on the canvas ...
///
/// // end the page and document
/// document.EndPage();
/// document.Close();
/// ```
///
/// #### Constructing a SVG Canvas _(experimental)_
///
/// The SVG backend uses <xref:CodeBrix.GraphicsCore.Skia.GfxSvgCanvas>.
///
/// ```csharp
/// // create the canvas
/// var stream = GfxFileWStream.OpenStream("image.svg");
/// var writer = new GfxXmlStreamWriter(stream);
/// var canvas = GfxSvgCanvas.Create(GfxRect.Create(256, 256), writer);
///
/// // draw on the canvas ...
/// ```
///
/// #### Constructing a Picture
///
/// The XPS backend uses <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder> instead of
/// <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>.
///
/// ```csharp
/// // create the picture recorder
/// var recorder = new GfxPictureRecorder();
///
/// // get the canvas from the page
/// var canvas = recorder.BeginRecording(GfxRect.Create(256, 256));
///
/// // draw on the canvas ...
///
/// // finish recording
/// var picture = recorder.EndRecording();
/// ```
///
/// #### Constructing a Null Canvas _(for testing)_
///
/// The null canvas is a canvas that ignores all drawing commands and does
/// nothing.
///
/// ```csharp
/// // create the dummy canvas
/// var canvas = new GfxNoDrawCanvas(256, 256);
///
/// // draw on the canvas ...
/// ```
///
/// ### Transformations
///
/// The canvas supports a number of 2D transformations. Unlike other 2D graphic
/// systems like CoreGraphics or Cairo, GfxCanvas extends the transformations to
/// include perspectives.
///
/// You can use the <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Scale%2A>,
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Skew%2A>, <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Translate%2A>,
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.RotateDegrees%2A>,
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.RotateRadians%2A> to perform some of the most common
/// 2D transformations.
///
/// For more control you can use the <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.SetMatrix%2A> to set
/// an arbitrary transformation using the <xref:CodeBrix.GraphicsCore.Skia.GfxMatrix> and the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Concat%2A> to concatenate an <xref:CodeBrix.GraphicsCore.Skia.GfxMatrix>
/// transformation to the current matrix in use.
///
/// The <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.ResetMatrix%2A> can be used to reset the state of
/// the matrix.
///
/// ### Drawing
///
/// The drawing operations can take a <xref:CodeBrix.GraphicsCore.Skia.GfxPaint> parameter to affect
/// their drawing. You use <xref:CodeBrix.GraphicsCore.Skia.GfxPaint> objects to cache the style and
/// color information to draw geometries, texts and bitmaps.
///
/// ### Clipping and State
///
/// It is possible to save the current transformations by calling the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save%2A> method which preserves the current
/// transformation matrix, you can then alter the matrix and restore the previous
/// state by using the <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore%2A> or
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.RestoreToCount%2A> methods.
///
/// Additionally, it is possible to push a new state with
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.SaveLayer%2A> which will make an offscreen copy of a
/// region, and once the drawing is completed, calling the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore> method which copies the offscreen bitmap
/// into this canvas.
///
/// ## Examples
///
/// ```csharp
/// var info = new GfxImageInfo(640, 480);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // set up drawing tools
///     var paint = new GfxPaint {
///         IsAntialias = true,
///         Color = new GfxColor(0x2c, 0x3e, 0x50),
///         StrokeCap = GfxStrokeCap.Round
///     };
///
///     // create the Xamagon path
///     var path = new GfxPath();
///     path.MoveTo(71.4311121f, 56f);
///     path.CubicTo(68.6763107f, 56.0058575f, 65.9796704f, 57.5737917f, 64.5928855f, 59.965729f);
///     path.LineTo(43.0238921f, 97.5342563f);
///     path.CubicTo(41.6587026f, 99.9325978f, 41.6587026f, 103.067402f, 43.0238921f, 105.465744f);
///     path.LineTo(64.5928855f, 143.034271f);
///     path.CubicTo(65.9798162f, 145.426228f, 68.6763107f, 146.994582f, 71.4311121f, 147f);
///     path.LineTo(114.568946f, 147f);
///     path.CubicTo(117.323748f, 146.994143f, 120.020241f, 145.426228f, 121.407172f, 143.034271f);
///     path.LineTo(142.976161f, 105.465744f);
///     path.CubicTo(144.34135f, 103.067402f, 144.341209f, 99.9325978f, 142.976161f, 97.5342563f);
///     path.LineTo(121.407172f, 59.965729f);
///     path.CubicTo(120.020241f, 57.5737917f, 117.323748f, 56.0054182f, 114.568946f, 56f);
///     path.LineTo(71.4311121f, 56f);
///     path.Close();
///
///     // draw the Xamagon path
///     canvas.DrawPath(path, paint);
/// }
/// ```
/// ]]></format></remarks>
public unsafe class GfxCanvas : GfxObject
{
	private const int PatchCornerCount = 4;
	private const int PatchCubicsCount = 12;
	private const double RadiansCircle = 2.0 * Math.PI;
	private const double DegreesCircle = 360.0;

	// For a canvas that writes to a stream when it is deleted.
	internal OutputStreamReference output;

	internal GfxCanvas (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a canvas with the specified bitmap to draw into.</summary>
	/// <param name="bitmap">The bitmap for the canvas to draw into.</param>
	/// <remarks>The structure of the bitmap is copied into the canvas.</remarks>
	public GfxCanvas (GfxBitmap bitmap)
		: this (IntPtr.Zero, true)
	{
		if (bitmap == null)
			throw new ArgumentNullException (nameof (bitmap));
		Handle = SkiaApi.sk_canvas_new_from_bitmap (bitmap.Handle);
		GC.KeepAlive (bitmap);
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing)
	{
		// An SVG canvas nobody disposed, whose stream goes with it: deleting it would write to a stream that may be gone.
		// So its native memory is given up. SkiaSharp deletes it, which crashes.
		var stream = output.GetUsable ();
		if (!disposing && output.IsSet && stream == null)
			OwnsHandle = false;

		base.Dispose (disposing);
		GC.KeepAlive (stream);
		output.Free ();
	}

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_canvas_destroy (Handle);

	/// <summary>Makes the canvas contents undefined.</summary>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// Subsequent calls that read the canvas pixels, such as drawing with <xref:CodeBrix.GraphicsCore.Skia.GfxBlendMode>, return undefined
	/// results. Calling this method does not change clip or matrix and may do nothing, depending on the implementation
	/// of the underlying <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>.
	///
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Discard> allows optimized performance on subsequent draws by removing cached data associated
	/// with the underlying <xref:CodeBrix.GraphicsCore.Skia.GfxSurface>. It is not necessary to call <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Discard> once
	/// done with <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas>; any cached data is deleted when the owning <xref:CodeBrix.GraphicsCore.Skia.GfxSurface> is deleted.
	/// ]]></format></remarks>
	public void Discard ()
	{
		SkiaApi.sk_canvas_discard (Handle);
		GC.KeepAlive (this);
	}

	// QuickReject

	/// <summary>Checks to see if the specified rectangle, after being transformed by the current matrix, would lie completely outside of the current clip.</summary>
	/// <param name="rect">The rectangle to compare with the current clip.</param>
	/// <returns><see langword="true" /> if the rectangle (transformed by the canvas' matrix) does not intersect with the canvas' clip.</returns>
	/// <remarks>Call this to check if an area you intend to draw into is clipped out (and therefore you can skip making the draw calls).</remarks>
	public bool QuickReject (GfxRect rect)
	{
		var result = SkiaApi.sk_canvas_quick_reject (Handle, &rect);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Checks to see if the specified path, after being transformed by the current matrix, would lie completely outside of the current clip.</summary>
	/// <param name="path">The path to compare with the current clip.</param>
	/// <returns><see langword="true" /> if the path (transformed by the canvas' matrix) does not intersect with the canvas' clip.</returns>
	/// <remarks>Call this to check if an area you intend to draw into is clipped out (and therefore you can skip making the draw calls).</remarks>
	public bool QuickReject (GfxPath path)
	{
		if (path == null)
			throw new ArgumentNullException (nameof (path));
		return path.IsEmpty || QuickReject (path.Bounds);
	}

	// Save*

#nullable enable
	/// <summary>Saves the canvas state.</summary>
	/// <returns>The value to pass to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.RestoreToCount(System.Int32)" /> to balance this save.</returns>
	/// <remarks>This call saves the current matrix, clip, and draw filter, and pushes a copy onto a private stack. Subsequent calls to translate, scale, rotate, skew, concatenate or clipping path or drawing filter all operate on this copy. When the balancing call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore" /> is made, the previous matrix, clipping, and drawing filters are restored.</remarks>
	public int Save ()
	{
		if (Handle == IntPtr.Zero)
			throw new ObjectDisposedException ("GfxCanvas");
		var result = SkiaApi.sk_canvas_save (Handle);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Saves the canvas state and allocates an offscreen bitmap.</summary>
	/// <param name="limit">This clipping rectangle hint to limit the size of the offscreen bitmap.</param>
	/// <param name="paint">This is copied, and is applied to the offscreen when <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore" /> is called.</param>
	/// <returns>The value to pass to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.RestoreToCount(System.Int32)" /> to balance this save.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// This behaves the same as <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save> but in addition it
	/// allocates an offscreen bitmap. All drawing calls are directed there, and only
	/// when the balancing call to <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore> is made is that
	/// offscreen transfered to the canvas (or the previous layer).
	///
	/// The limit rectangle, is used as a hint to limit the size of the offscreen
	/// bitmap, and thus drawing may be clipped to it, though that clipping is not
	/// guaranteed to happen. If exact clipping is desired, use
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.ClipRect(CodeBrix.GraphicsCore.Skia.GfxRect,CodeBrix.GraphicsCore.Skia.GfxClipOperation,System.Boolean)>.
	/// ]]></format></remarks>
	public int SaveLayer (GfxRect limit, GfxPaint? paint)
	{
		var result = SkiaApi.sk_canvas_save_layer (Handle, &limit, paint?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Saves the canvas state and allocates an offscreen bitmap.</summary>
	/// <param name="paint">This is copied, and is applied to the offscreen when <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore" /> is called.</param>
	/// <returns>The value to pass to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.RestoreToCount(System.Int32)" /> to balance this save.</returns>
	/// <remarks>This behaves the same as <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> but in addition it allocates an offscreen bitmap. All drawing calls are directed there, and only when the balancing call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore" /> is made is that offscreen transfered to the canvas (or the previous layer).</remarks>
	public int SaveLayer (GfxPaint? paint)
	{
		var result = SkiaApi.sk_canvas_save_layer (Handle, null, paint?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Saves the current matrix and clip, and allocates an offscreen buffer using the specified parameters.</summary>
	/// <param name="rec">The save layer parameters.</param>
	/// <returns>The depth of the saved stack.</returns>
	/// <remarks />
	public int SaveLayer (in GfxCanvasSaveLayerRec rec)
	{
		var native = rec.ToNative ();
		var result = SkiaApi.sk_canvas_save_layer_rec (Handle, &native);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Saves the current matrix and clip, and allocates an offscreen buffer for subsequent drawing.</summary>
	/// <returns>The depth of the saved stack, which can be used with <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.RestoreToCount(System.Int32)" />.</returns>
	/// <remarks />
	public int SaveLayer ()
	{
		var result = SkiaApi.sk_canvas_save_layer (Handle, null, IntPtr.Zero);
		GC.KeepAlive (this);
		return result;
	}
#nullable disable

	// DrawColor

	/// <summary>Fills the current clipping area with the specified color using the specified color and blend mode.</summary>
	/// <param name="color">The color to use to paint the clipping region.</param>
	/// <param name="mode">The blend mode for the color.</param>
	/// <remarks />
	public void DrawColor (GfxColor color, GfxBlendMode mode = GfxBlendMode.Src)
	{
		SkiaApi.sk_canvas_draw_color (Handle, (uint)color, mode);
		GC.KeepAlive (this);
	}

	/// <summary>Fills the entire canvas with the specified color using the blend mode.</summary>
	/// <param name="color">The color to fill the canvas with.</param>
	/// <param name="mode">The blend mode to use when filling.</param>
	/// <remarks />
	public void DrawColor (GfxColorF color, GfxBlendMode mode = GfxBlendMode.Src)
	{
		SkiaApi.sk_canvas_draw_color4f (Handle, color, mode);
		GC.KeepAlive (this);
	}

	// DrawLine

	/// <summary>Draws a line on the canvas.</summary>
	/// <param name="p0">The first point coordinates.</param>
	/// <param name="p1">The second point coordinates.</param>
	/// <param name="paint">The paint to use when drawing the line.</param>
	/// <remarks />
	public void DrawLine (GfxPoint p0, GfxPoint p1, GfxPaint paint)
	{
		DrawLine (p0.X, p0.Y, p1.X, p1.Y, paint);
	}

	/// <summary>Draws a line on the canvas.</summary>
	/// <param name="x0">The first point x-coordinate.</param>
	/// <param name="y0">The first point y-coordinate.</param>
	/// <param name="x1">The second point x-coordinate.</param>
	/// <param name="y1">The second point y-coordinate.</param>
	/// <param name="paint">The paint to use when drawing the line.</param>
	/// <remarks />
	public void DrawLine (float x0, float y0, float x1, float y1, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_line (Handle, x0, y0, x1, y1, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// Clear

	/// <summary>Replaces all the pixels in the canvas' current clip with the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxColors.Empty" /> color.</summary>
	/// <remarks />
	public void Clear () =>
		Clear (GfxColors.Empty);

	/// <summary>Replaces all the pixels in the canvas' current clip with the specified color.</summary>
	/// <param name="color">The color to use to replace the pixels in the current clipping region.</param>
	/// <remarks />
	public void Clear (GfxColor color)
	{
		SkiaApi.sk_canvas_clear (Handle, (uint)color);
		GC.KeepAlive (this);
	}

	/// <summary>Fills the entire canvas with the specified color.</summary>
	/// <param name="color">The color to fill the canvas with.</param>
	/// <remarks />
	public void Clear (GfxColorF color)
	{
		SkiaApi.sk_canvas_clear_color4f (Handle, color);
		GC.KeepAlive (this);
	}

	// Restore*

	/// <summary>Restore the canvas state.</summary>
	/// <remarks>This call balances a previous call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" />, and is used to remove all modifications to the matrix, clip and draw filter state since the last save call. It is an error to restore more times than was previously saved.</remarks>
	public void Restore ()
	{
		SkiaApi.sk_canvas_restore (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Efficiently restores the state to a specific level.</summary>
	/// <param name="count">The number of <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> levels to restore from, or -1 to restore all the way back to the initial value.</param>
	/// <remarks>Efficient way to pop any calls to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> that happened after the save count reached <paramref name="count" />. It is an error for <paramref name="count" /> to be greater than <see cref="P:CodeBrix.GraphicsCore.Skia.GfxCanvas.SaveCount" />. To pop all the way back to the initial matrix/clip context set count to -1.</remarks>
	public void RestoreToCount (int count)
	{
		SkiaApi.sk_canvas_restore_to_count (Handle, count);
		GC.KeepAlive (this);
	}

	// Translate

	/// <summary>Pre-concatenates the current matrix with the specified translation.</summary>
	/// <param name="dx">The distance to translate in the x-direction.</param>
	/// <param name="dy">The distance to translate in the y-direction.</param>
	/// <remarks />
	public void Translate (float dx, float dy)
	{
		if (dx == 0 && dy == 0)
			return;

		SkiaApi.sk_canvas_translate (Handle, dx, dy);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified translation.</summary>
	/// <param name="point">The distance to translate.</param>
	/// <remarks />
	public void Translate (GfxPoint point)
	{
		if (point.IsEmpty)
			return;

		SkiaApi.sk_canvas_translate (Handle, point.X, point.Y);
		GC.KeepAlive (this);
	}

	// Scale

	/// <summary>Pre-concatenates the current matrix with the specified scale.</summary>
	/// <param name="s">The amount to scale.</param>
	/// <remarks />
	public void Scale (float s)
	{
		if (s == 1)
			return;

		SkiaApi.sk_canvas_scale (Handle, s, s);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified scale.</summary>
	/// <param name="sx">The amount to scale in the x-direction.</param>
	/// <param name="sy">The amount to scale in the y-direction.</param>
	/// <remarks />
	public void Scale (float sx, float sy)
	{
		if (sx == 1 && sy == 1)
			return;

		SkiaApi.sk_canvas_scale (Handle, sx, sy);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified scale.</summary>
	/// <param name="size">The amount to scale.</param>
	/// <remarks />
	public void Scale (GfxPoint size)
	{
		if (size.IsEmpty)
			return;

		SkiaApi.sk_canvas_scale (Handle, size.X, size.Y);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified scale, at the specific offset.</summary>
	/// <param name="sx">The amount to scale in the x-direction.</param>
	/// <param name="sy">The amount to scale in the y-direction.</param>
	/// <param name="px">The x-coordinate for the scaling center.</param>
	/// <param name="py">The y-coordinate for the scaling center.</param>
	/// <remarks />
	public void Scale (float sx, float sy, float px, float py)
	{
		if (sx == 1 && sy == 1)
			return;

		Translate (px, py);
		Scale (sx, sy);
		Translate (-px, -py);
	}

	// Rotate*

	/// <summary>Pre-concatenates the current matrix with the specified rotation.</summary>
	/// <param name="degrees">The number of degrees to rotate.</param>
	/// <remarks />
	public void RotateDegrees (float degrees)
	{
		if (degrees % DegreesCircle == 0)
			return;

		SkiaApi.sk_canvas_rotate_degrees (Handle, degrees);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified rotation.</summary>
	/// <param name="radians">The number of radians to rotate.</param>
	/// <remarks />
	public void RotateRadians (float radians)
	{
		if (radians % RadiansCircle == 0)
			return;

		SkiaApi.sk_canvas_rotate_radians (Handle, radians);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified rotation, around the specified point.</summary>
	/// <param name="degrees">The number of degrees to rotate.</param>
	/// <param name="px">The x-coordinate of the point to rotate about.</param>
	/// <param name="py">The y-coordinate of the point to rotate about.</param>
	/// <remarks />
	public void RotateDegrees (float degrees, float px, float py)
	{
		if (degrees % DegreesCircle == 0)
			return;

		Translate (px, py);
		RotateDegrees (degrees);
		Translate (-px, -py);
	}

	/// <summary>Pre-concatenates the current matrix with the specified rotation, around the specified point.</summary>
	/// <param name="radians">The number of radians to rotate.</param>
	/// <param name="px">The x-coordinate of the point to rotate about.</param>
	/// <param name="py">The y-coordinate of the point to rotate about.</param>
	/// <remarks />
	public void RotateRadians (float radians, float px, float py)
	{
		if (radians % RadiansCircle == 0)
			return;

		Translate (px, py);
		RotateRadians (radians);
		Translate (-px, -py);
	}

	// Skew

	/// <summary>Pre-concatenates the current matrix with the specified skew.</summary>
	/// <param name="sx">The amount to skew in the x-direction.</param>
	/// <param name="sy">The amount to skew in the y-direction.</param>
	/// <remarks />
	public void Skew (float sx, float sy)
	{
		if (sx == 0 && sy == 0)
			return;

		SkiaApi.sk_canvas_skew (Handle, sx, sy);
		GC.KeepAlive (this);
	}

	/// <summary>Pre-concatenates the current matrix with the specified skew.</summary>
	/// <param name="skew">The amount to skew.</param>
	/// <remarks />
	public void Skew (GfxPoint skew)
	{
		if (skew.IsEmpty)
			return;

		SkiaApi.sk_canvas_skew (Handle, skew.X, skew.Y);
		GC.KeepAlive (this);
	}

	// Concat

	/// <summary>Pre-concatenates the provided transformation matrix with the current transformation matrix.</summary>
	/// <param name="m">Transformation matrix to pre-concatenate.</param>
	/// <remarks />
	public void Concat (in GfxMatrix m) =>
		Concat ((GfxMatrix44)m);

	/// <summary>Pre-concatenates the current matrix with the specified 4x4 matrix.</summary>
	/// <param name="m">The 4x4 matrix to concatenate with the current matrix.</param>
	/// <remarks />
	public void Concat (in GfxMatrix44 m)
	{
		fixed (GfxMatrix44* ptr = &m) {
			SkiaApi.sk_canvas_concat (Handle, ptr);
		}
		GC.KeepAlive (this);
	}

	// Clip*

	/// <summary>Modify the current clip with the specified rectangle.</summary>
	/// <param name="rect">The rectangle to combine with the current clip.</param>
	/// <param name="operation">The clip operator to apply to the current clip.</param>
	/// <param name="antialias"><see langword="true" /> to antialias the clip; otherwise, <see langword="false" />.</param>
	/// <remarks />
	public void ClipRect (GfxRect rect, GfxClipOperation operation = GfxClipOperation.Intersect, bool antialias = false)
	{
		SkiaApi.sk_canvas_clip_rect_with_operation (Handle, &rect, operation, antialias);
		GC.KeepAlive (this);
	}

	/// <summary>Modify the current clip with the specified rounded rectangle.</summary>
	/// <param name="rect">The rounded rectangle to combine with the current clip.</param>
	/// <param name="operation">The clip operator to apply to the current clip.</param>
	/// <param name="antialias"><see langword="true" /> to antialias the clip; otherwise, <see langword="false" />.</param>
	/// <remarks />
	public void ClipRoundRect (GfxRoundRect rect, GfxClipOperation operation = GfxClipOperation.Intersect, bool antialias = false)
	{
		if (rect == null)
			throw new ArgumentNullException (nameof (rect));

		SkiaApi.sk_canvas_clip_rrect_with_operation (Handle, rect.Handle, operation, antialias);
		GC.KeepAlive (rect);
		GC.KeepAlive (this);
	}

	/// <summary>Modify the current clip with the specified path.</summary>
	/// <param name="path">The path to combine with the current clip.</param>
	/// <param name="operation">The clip operator to apply to the current clip.</param>
	/// <param name="antialias"><see langword="true" /> to antialias the clip; otherwise, <see langword="false" />.</param>
	/// <remarks />
	public void ClipPath (GfxPath path, GfxClipOperation operation = GfxClipOperation.Intersect, bool antialias = false)
	{
		if (path == null)
			throw new ArgumentNullException (nameof (path));

		SkiaApi.sk_canvas_clip_path_with_operation (Handle, path.Handle, operation, antialias);
		GC.KeepAlive (path);
		GC.KeepAlive (this);
	}

	/// <summary>Modify the current clip with the specified region.</summary>
	/// <param name="region">The region to combine with the current clip.</param>
	/// <param name="operation">The region operator to apply to the current clip.</param>
	/// <remarks />
	public void ClipRegion (GfxRegion region, GfxClipOperation operation = GfxClipOperation.Intersect)
	{
		if (region == null)
			throw new ArgumentNullException (nameof (region));

		SkiaApi.sk_canvas_clip_region (Handle, region.Handle, operation);
		GC.KeepAlive (region);
		GC.KeepAlive (this);
	}

	/// <summary>Gets the bounds of the current clip (in local coordinates).</summary>
	/// <value>The bounds of the current clip in local coordinates.</value>
	/// <remarks />
	public GfxRect LocalClipBounds {
		get {
			GetLocalClipBounds (out var bounds);
			return bounds;
		}
	}

	/// <summary>Gets the bounds of the current clip (in device coordinates).</summary>
	/// <value>The bounds of the current clip in device coordinates.</value>
	/// <remarks />
	public GfxRectI DeviceClipBounds {
		get {
			GetDeviceClipBounds (out var bounds);
			return bounds;
		}
	}

	/// <summary>Gets a value indicating whether the current clip is empty.</summary>
	/// <value><see langword="true" /> if the clip is empty; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsClipEmpty {
		get {
			var result = SkiaApi.sk_canvas_is_clip_empty (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a value indicating whether the current clip is a rectangle.</summary>
	/// <value><see langword="true" /> if the clip is a rectangle; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsClipRect {
		get {
			var result = SkiaApi.sk_canvas_is_clip_rect (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Returns the bounds of the current clip (in local coordinates).</summary>
	/// <param name="bounds">The resulting clip bounds.</param>
	/// <returns><see langword="true" /> if the clip bounds are non-empty; otherwise, <see langword="false" />.</returns>
	/// <remarks>This can be useful in that it tells you that drawing outside of these bounds will be clipped out.</remarks>
	public bool GetLocalClipBounds (out GfxRect bounds)
	{
		fixed (GfxRect* b = &bounds) {
			var result = SkiaApi.sk_canvas_get_local_clip_bounds (Handle, b);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Returns the bounds of the current clip (in device coordinates).</summary>
	/// <param name="bounds">The resulting clip bounds.</param>
	/// <returns><see langword="true" /> if the clip bounds are non-empty; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool GetDeviceClipBounds (out GfxRectI bounds)
	{
		fixed (GfxRectI* b = &bounds) {
			var result = SkiaApi.sk_canvas_get_device_clip_bounds (Handle, b);
			GC.KeepAlive (this);
			return result;
		}
	}

	// DrawPaint

	/// <summary>Fills the current clipping path with the specified paint.</summary>
	/// <param name="paint">The paint used to fill the current clipping path.</param>
	/// <remarks />
	public void DrawPaint (GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_paint (Handle, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawRegion

	/// <summary>Draws the outline of the specified region using the specified paint.</summary>
	/// <param name="region">The region to be drawn.</param>
	/// <param name="paint">The paint to use when drawing the region.</param>
	/// <remarks />
	public void DrawRegion (GfxRegion region, GfxPaint paint)
	{
		if (region == null)
			throw new ArgumentNullException (nameof (region));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_region (Handle, region.Handle, paint.Handle);
		GC.KeepAlive (region);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawRect

	/// <summary>Draws a rectangle in the canvas.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <param name="w">The rectangle width.</param>
	/// <param name="h">The rectangle height.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks />
	public void DrawRect (float x, float y, float w, float h, GfxPaint paint)
	{
		DrawRect (GfxRect.Create (x, y, w, h), paint);
	}

	/// <summary>Draws a rectangle in the canvas.</summary>
	/// <param name="rect">The rectangle to draw.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks />
	public void DrawRect (GfxRect rect, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_rect (Handle, &rect, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawRoundRect

	/// <summary>Draws a rounded rectangle in the canvas.</summary>
	/// <param name="rect">The rounded rectangle to draw.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks>The paint to use when drawing the rounded rectangle.</remarks>
	public void DrawRoundRect (GfxRoundRect rect, GfxPaint paint)
	{
		if (rect == null)
			throw new ArgumentNullException (nameof (rect));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_rrect (Handle, rect.Handle, paint.Handle);
		GC.KeepAlive (rect);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a rounded rectangle in the canvas.</summary>
	/// <param name="x">The x-coordinate of the rectangle.</param>
	/// <param name="y">The y-coordinate of the rectangle.</param>
	/// <param name="w">The rectangle width.</param>
	/// <param name="h">The rectangle height.</param>
	/// <param name="rx">The x-radius of the oval used to round the corners.</param>
	/// <param name="ry">The y-radius of the oval used to round the corners.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks />
	public void DrawRoundRect (float x, float y, float w, float h, float rx, float ry, GfxPaint paint)
	{
		DrawRoundRect (GfxRect.Create (x, y, w, h), rx, ry, paint);
	}

	/// <summary>Draws a rounded rectangle in the canvas.</summary>
	/// <param name="rect">The rectangle to draw.</param>
	/// <param name="rx">The x-radius of the oval used to round the corners.</param>
	/// <param name="ry">The y-radius of the oval used to round the corners.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks />
	public void DrawRoundRect (GfxRect rect, float rx, float ry, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_round_rect (Handle, &rect, rx, ry, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a rounded rectangle in the canvas.</summary>
	/// <param name="rect">The rectangle to draw.</param>
	/// <param name="r">The radius of the oval used to round the corners.</param>
	/// <param name="paint">The paint to use when drawing the rectangle.</param>
	/// <remarks>The paint to use when drawing the rectangle.</remarks>
	public void DrawRoundRect (GfxRect rect, GfxSize r, GfxPaint paint)
	{
		DrawRoundRect (rect, r.Width, r.Height, paint);
	}

	// DrawOval

	/// <summary>Draws an oval on the canvas.</summary>
	/// <param name="cx">The center x-coordinate.</param>
	/// <param name="cy">The center y-coordinate.</param>
	/// <param name="rx">The vertical radius for the oval.</param>
	/// <param name="ry">The horizontal radius for the oval.</param>
	/// <param name="paint">The paint to use when drawing the oval.</param>
	/// <remarks />
	public void DrawOval (float cx, float cy, float rx, float ry, GfxPaint paint)
	{
		DrawOval (new GfxRect (cx - rx, cy - ry, cx + rx, cy + ry), paint);
	}

	/// <summary>Draws an oval on the canvas.</summary>
	/// <param name="c">The center coordinates.</param>
	/// <param name="r">The radius for the oval.</param>
	/// <param name="paint">The paint to use when drawing the oval.</param>
	/// <remarks />
	public void DrawOval (GfxPoint c, GfxSize r, GfxPaint paint)
	{
		DrawOval (c.X, c.Y, r.Width, r.Height, paint);
	}

	/// <summary>Draws an oval on the canvas.</summary>
	/// <param name="rect">The bounding box for the oval.</param>
	/// <param name="paint">The paint to use when drawing the oval.</param>
	/// <remarks />
	public void DrawOval (GfxRect rect, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_oval (Handle, &rect, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawCircle

	/// <summary>Draws a circle on the canvas.</summary>
	/// <param name="cx">The center x-coordinate.</param>
	/// <param name="cy">The center y-coordinate.</param>
	/// <param name="radius">The radius for the circle.</param>
	/// <param name="paint">The paint to use when drawing the circle.</param>
	/// <remarks />
	public void DrawCircle (float cx, float cy, float radius, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_circle (Handle, cx, cy, radius, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a circle on the canvas.</summary>
	/// <param name="c">The center coordinates.</param>
	/// <param name="radius">The radius for the circle.</param>
	/// <param name="paint">The paint to use when drawing the circle.</param>
	/// <remarks />
	public void DrawCircle (GfxPoint c, float radius, GfxPaint paint)
	{
		DrawCircle (c.X, c.Y, radius, paint);
	}

	// DrawPath

	/// <summary>Draws a path in the canvas.</summary>
	/// <param name="path">The path to draw.</param>
	/// <param name="paint">The paint to use when drawing the path.</param>
	/// <remarks />
	public void DrawPath (GfxPath path, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		if (path == null)
			throw new ArgumentNullException (nameof (path));
		SkiaApi.sk_canvas_draw_path (Handle, path.Handle, paint.Handle);
		GC.KeepAlive (path);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawPoints

	/// <summary>Draws an array of points, lines or a polygon in the canvas, one at a time.</summary>
	/// <param name="mode">Determines how the points array will be interpreted: as points, as coordinates to draw lines, or as coordinates of a polygon.</param>
	/// <param name="points">The array of points to draw.</param>
	/// <param name="paint">The paint to use when drawing the points.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// For <xref:CodeBrix.GraphicsCore.Skia.GfxPointMode.Points>, each point is drawn centered at its
	/// coordinate, and its size is specified by the paint's stroke-width. It draws as
	/// a square, unless the paint's <xref:CodeBrix.GraphicsCore.Skia.GfxPaint.StrokeCap> is
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Round>, in which the points are drawn as circles.
	///
	/// For <xref:CodeBrix.GraphicsCore.Skia.GfxPointMode.Lines>, each pair of points is drawn as a line
	/// segment, respecting the paint's settings for cap, join and width.
	///
	/// For <xref:CodeBrix.GraphicsCore.Skia.GfxPointMode.Polygon>, the entire array is drawn as a
	/// series of connected line segments.
	///
	/// Note that, while similar, the line and polygon modes draw slightly differently
	/// than the equivalent path built with a series of move to, line to calls, in
	/// that the path will draw all of its contours at once, with no interactions if
	/// contours intersect each other (think <xref:CodeBrix.GraphicsCore.Skia.GfxBlendMode.Xor>).
	/// ]]></format></remarks>
	public void DrawPoints (GfxPointMode mode, GfxPoint[] points, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		if (points == null)
			throw new ArgumentNullException (nameof (points));
		fixed (GfxPoint* p = points) {
			SkiaApi.sk_canvas_draw_points (Handle, mode, (IntPtr)points.Length, p, paint.Handle);
		}
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawPoint

	/// <summary>Draws a point in the canvas with the specified color.</summary>
	/// <param name="p">The coordinates for the point to draw.</param>
	/// <param name="paint">The paint to use when drawing the point.</param>
	/// <remarks />
	public void DrawPoint (GfxPoint p, GfxPaint paint)
	{
		DrawPoint (p.X, p.Y, paint);
	}

	/// <summary>Draws a point in the canvas with the specified color.</summary>
	/// <param name="x">The x-coordinate for the point to draw.</param>
	/// <param name="y">The y-coordinate for the point to draw.</param>
	/// <param name="paint">The paint to use when drawing the point.</param>
	/// <remarks />
	public void DrawPoint (float x, float y, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_point (Handle, x, y, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a point in the canvas with the specified color.</summary>
	/// <param name="p">The coordinates for the point to draw.</param>
	/// <param name="color">The color to use.</param>
	/// <remarks />
	public void DrawPoint (GfxPoint p, GfxColor color)
	{
		DrawPoint (p.X, p.Y, color);
	}

	/// <summary>Draws a point in the canvas with the specified color.</summary>
	/// <param name="x">The x-coordinate for the point to draw.</param>
	/// <param name="y">The y-coordinate for the point to draw.</param>
	/// <param name="color">The color to use.</param>
	/// <remarks />
	public void DrawPoint (float x, float y, GfxColor color)
	{
		using (var paint = new GfxPaint { Color = color, BlendMode = GfxBlendMode.Src }) {
			DrawPoint (x, y, paint);
		}
	}

	// DrawImage

	/// <summary>Draws an image on the canvas.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="p">The destination coordinates for the image.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawImage (GfxImage image, GfxPoint p, GfxPaint paint = null)
	{
		DrawImage (image, p.X, p.Y, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws an image at the specified point with sampling options.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="p">The point at which to draw the image.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImage (GfxImage image, GfxPoint p, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		DrawImage (image, p.X, p.Y, sampling, paint);
	}

	/// <summary>Draws an image on the canvas.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="x">The destination x-coordinate for the image.</param>
	/// <param name="y">The destination y-coordinate for the image.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawImage (GfxImage image, float x, float y, GfxPaint paint = null)
	{
		DrawImage (image, x, y, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws an image at the specified coordinates with sampling options.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="x">The x-coordinate of the left edge of the image.</param>
	/// <param name="y">The y-coordinate of the top edge of the image.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImage (GfxImage image, float x, float y, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		if (image == null)
			throw new ArgumentNullException (nameof (image));
		SkiaApi.sk_canvas_draw_image (Handle, image.Handle, x, y, &sampling, paint?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (image);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws an image on the canvas.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="dest">The region to draw the image into.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawImage (GfxImage image, GfxRect dest, GfxPaint paint = null)
	{
		DrawImage (image, null, &dest, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws an image scaled to fit the destination rectangle with sampling options.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="dest">The destination rectangle to draw the image into.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImage (GfxImage image, GfxRect dest, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		DrawImage (image, null, &dest, sampling, paint);
	}

	/// <summary>Draws an image on the canvas.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="source">The source region to copy.</param>
	/// <param name="dest">The region to draw the image into.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawImage (GfxImage image, GfxRect source, GfxRect dest, GfxPaint paint = null)
	{
		DrawImage (image, &source, &dest, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws a portion of an image scaled to fit the destination rectangle with sampling options.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="source">The source rectangle within the image.</param>
	/// <param name="dest">The destination rectangle to draw the image into.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImage (GfxImage image, GfxRect source, GfxRect dest, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		DrawImage (image, &source, &dest, sampling, paint);
	}

	private void DrawImage (GfxImage image, GfxRect* source, GfxRect* dest, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		if (image == null)
			throw new ArgumentNullException (nameof (image));
		SkiaApi.sk_canvas_draw_image_rect (Handle, image.Handle, source, dest, &sampling, paint?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (image);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawPicture

	/// <summary>Draws a picture on the canvas.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <param name="x">The destination x-coordinate for the picture.</param>
	/// <param name="y">The destination y-coordinate for the picture.</param>
	/// <param name="paint">The paint to use when drawing the picture, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawPicture (GfxPicture picture, float x, float y, GfxPaint paint = null)
	{
		var matrix = GfxMatrix.CreateTranslation (x, y);
		DrawPicture (picture, matrix, paint);
	}

	/// <summary>Draws a picture on the canvas.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <param name="p">The destination coordinates for the picture.</param>
	/// <param name="paint">The paint to use when drawing the picture, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawPicture (GfxPicture picture, GfxPoint p, GfxPaint paint = null)
	{
		DrawPicture (picture, p.X, p.Y, paint);
	}

	/// <summary>Draws a picture on the canvas.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <param name="matrix">The matrix to apply while painting.</param>
	/// <param name="paint">The paint to use when drawing the picture, or <see langword="null" />.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// This is equivalent to calling <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save>, followed by
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Concat(CodeBrix.GraphicsCore.Skia.GfxMatrix@)> with the specified `matrix`,
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawPicture(CodeBrix.GraphicsCore.Skia.GfxPicture,CodeBrix.GraphicsCore.Skia.GfxPaint)>
	/// and then <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore>.
	///
	/// If paint is non-null, the picture is drawn into a temporary buffer, and then
	/// the paint's alpha, color filter, image filter, blend mode are applied to that
	/// buffer as it is drawn to the canvas.
	/// ]]></format></remarks>
	public void DrawPicture (GfxPicture picture, in GfxMatrix matrix, GfxPaint paint = null)
	{
		if (picture == null)
			throw new ArgumentNullException (nameof (picture));
		fixed (GfxMatrix* m = &matrix)
			SkiaApi.sk_canvas_draw_picture (Handle, picture.Handle, m, paint == null ? IntPtr.Zero : paint.Handle);
		GC.KeepAlive (picture);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a picture on the canvas.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <param name="paint">The paint to use when drawing the picture, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawPicture (GfxPicture picture, GfxPaint paint = null)
	{
		if (picture == null)
			throw new ArgumentNullException (nameof (picture));
		SkiaApi.sk_canvas_draw_picture (Handle, picture.Handle, null, paint == null ? IntPtr.Zero : paint.Handle);
		GC.KeepAlive (picture);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawDrawable

	/// <summary>Draws a drawable on the canvas.</summary>
	/// <param name="drawable">The drawable to draw.</param>
	/// <param name="matrix">The matrix to apply while painting.</param>
	/// <remarks />
	public void DrawDrawable (GfxDrawable drawable, in GfxMatrix matrix)
	{
		if (drawable == null)
			throw new ArgumentNullException (nameof (drawable));
		fixed (GfxMatrix* m = &matrix)
			SkiaApi.sk_canvas_draw_drawable (Handle, drawable.Handle, m);
		GC.KeepAlive (drawable);
		GC.KeepAlive (this);
	}

	/// <summary>Draws a drawable on the canvas.</summary>
	/// <param name="drawable">The drawable to draw.</param>
	/// <param name="x">The destination x-coordinate for the drawable.</param>
	/// <param name="y">The destination y-coordinate for the drawable.</param>
	/// <remarks />
	public void DrawDrawable (GfxDrawable drawable, float x, float y)
	{
		if (drawable == null)
			throw new ArgumentNullException (nameof (drawable));
		var matrix = GfxMatrix.CreateTranslation (x, y);
		DrawDrawable (drawable, matrix);
	}

	/// <summary>Draws a drawable on the canvas.</summary>
	/// <param name="drawable">The drawable to draw.</param>
	/// <param name="p">The destination coordinates for the drawable.</param>
	/// <remarks />
	public void DrawDrawable (GfxDrawable drawable, GfxPoint p)
	{
		if (drawable == null)
			throw new ArgumentNullException (nameof (drawable));
		var matrix = GfxMatrix.CreateTranslation (p.X, p.Y);
		DrawDrawable (drawable, matrix);
	}

	// DrawBitmap

	/// <summary>Draws a bitmap on the canvas.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="p">The destination coordinates for the bitmap.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawBitmap (GfxBitmap bitmap, GfxPoint p, GfxPaint paint = null) =>
		DrawBitmap (bitmap, p.X, p.Y, paint);

	/// <summary>Draws a bitmap on the canvas.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="x">The destination x-coordinate for the bitmap.</param>
	/// <param name="y">The destination y-coordinate for the bitmap.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawBitmap (GfxBitmap bitmap, float x, float y, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, x, y, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws a bitmap on the canvas.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="dest">The region to draw the bitmap into.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawBitmap (GfxBitmap bitmap, GfxRect dest, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, dest, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws a bitmap on the canvas.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="source">The source region to copy.</param>
	/// <param name="dest">The region to draw the bitmap into.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawBitmap (GfxBitmap bitmap, GfxRect source, GfxRect dest, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, source, dest, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, paint);
	}

	/// <summary>Draws a bitmap at the specified location using the given sampling options and paint.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="p">The location at which to draw the upper-left corner of the bitmap.</param>
	/// <param name="sampling">The sampling options to apply when scaling or filtering the bitmap.</param>
	/// <param name="paint">The paint to use when drawing the bitmap, or <see langword="null" /> for default rendering.</param>
	/// <remarks></remarks>
	public void DrawBitmap (GfxBitmap bitmap, GfxPoint p, GfxSamplingOptions sampling, GfxPaint paint = null) =>
		DrawBitmap (bitmap, p.X, p.Y, sampling, paint);

	/// <summary>Draws a bitmap at the specified coordinates using the given sampling options and paint.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="x">The x-coordinate of the left edge of the bitmap.</param>
	/// <param name="y">The y-coordinate of the top edge of the bitmap.</param>
	/// <param name="sampling">The sampling options to apply when scaling or filtering the bitmap.</param>
	/// <param name="paint">The paint to use when drawing the bitmap, or <see langword="null" /> for default rendering.</param>
	/// <remarks></remarks>
	public void DrawBitmap (GfxBitmap bitmap, float x, float y, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, x, y, sampling, paint);
	}

	/// <summary>Draws the specified bitmap into the destination rectangle using the given sampling options.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="dest">The destination rectangle on the canvas.</param>
	/// <param name="sampling">The sampling options to use when scaling the bitmap.</param>
	/// <param name="paint">The paint to apply, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks></remarks>
	public void DrawBitmap (GfxBitmap bitmap, GfxRect dest, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, dest, sampling, paint);
	}

	/// <summary>Draws a portion of the specified bitmap into the destination rectangle using the given sampling options.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="source">The source rectangle within the bitmap.</param>
	/// <param name="dest">The destination rectangle on the canvas.</param>
	/// <param name="sampling">The sampling options to use when scaling the bitmap.</param>
	/// <param name="paint">The paint to apply, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks></remarks>
	public void DrawBitmap (GfxBitmap bitmap, GfxRect source, GfxRect dest, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImage (image, source, dest, sampling, paint);
	}

	// DrawSurface

	/// <summary>Draws a surface on the canvas.</summary>
	/// <param name="surface">The surface to draw.</param>
	/// <param name="p">The destination coordinates for the surface.</param>
	/// <param name="paint">The paint to use when drawing the surface, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawSurface (GfxSurface surface, GfxPoint p, GfxPaint paint = null)
	{
		DrawSurface (surface, p.X, p.Y, paint);
	}

	/// <summary>Draws a surface on the canvas.</summary>
	/// <param name="surface">The surface to draw.</param>
	/// <param name="x">The destination x-coordinate for the surface.</param>
	/// <param name="y">The destination y-coordinate for the surface.</param>
	/// <param name="paint">The paint to use when drawing the surface, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawSurface (GfxSurface surface, float x, float y, GfxPaint paint = null)
	{
		if (surface == null)
			throw new ArgumentNullException (nameof (surface));

		surface.Draw (this, x, y, paint);
	}

	/// <summary>Draws the specified surface onto the canvas at the given point using the given sampling options.</summary>
	/// <param name="surface">The surface to draw.</param>
	/// <param name="p">The location at which to draw the upper-left corner of the surface.</param>
	/// <param name="sampling">The sampling options to use when drawing the surface.</param>
	/// <param name="paint">The paint to apply, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks></remarks>
	public void DrawSurface (GfxSurface surface, GfxPoint p, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		DrawSurface (surface, p.X, p.Y, sampling, paint);
	}

	/// <summary>Draws the specified surface onto the canvas at the given position using the given sampling options.</summary>
	/// <param name="surface">The surface to draw.</param>
	/// <param name="x">The x-coordinate of the destination position on the canvas.</param>
	/// <param name="y">The y-coordinate of the destination position on the canvas.</param>
	/// <param name="sampling">The sampling options to use when drawing the surface.</param>
	/// <param name="paint">The paint to apply, or <see langword="null" /> to use default paint settings.</param>
	/// <remarks></remarks>
	public void DrawSurface (GfxSurface surface, float x, float y, GfxSamplingOptions sampling, GfxPaint paint = null)
	{
		if (surface == null)
			throw new ArgumentNullException (nameof (surface));

		surface.Draw (this, x, y, sampling, paint);
	}

	// DrawText (GfxTextBlob)

	/// <summary>Draws a text blob on the canvas at the specified coordinates.</summary>
	/// <param name="text">The text blob to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	public void DrawText (GfxTextBlob text, float x, float y, GfxPaint paint)
	{
		if (text == null)
			throw new ArgumentNullException (nameof (text));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));

		SkiaApi.sk_canvas_draw_text_blob (Handle, text.Handle, x, y, paint.Handle);
		GC.KeepAlive (text);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawText

	/// <summary>Draws the specified text at the given point using the font and paint.</summary>
	/// <param name="text">The text string to draw.</param>
	/// <param name="p">The origin point of the text baseline.</param>
	/// <param name="font">The font to use for rendering the text.</param>
	/// <param name="paint">The paint to apply when drawing.</param>
	/// <remarks></remarks>
	[Obsolete ("Use DrawText(string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: false)]
	public void DrawText (string text, GfxPoint p, GfxFont font, GfxPaint paint) =>
		DrawText (text, p, paint.GetLegacyTextAlign (), font, paint);

	/// <summary>Draws the specified text aligned around the given point using the font and paint.</summary>
	/// <param name="text">The text string to draw.</param>
	/// <param name="p">The origin point relative to which the text is aligned.</param>
	/// <param name="textAlign">The horizontal alignment of the text relative to the origin point.</param>
	/// <param name="font">The font to use for rendering the text.</param>
	/// <param name="paint">The paint to apply when drawing.</param>
	/// <remarks />
	public void DrawText (string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) =>
		DrawText (text, p.X, p.Y, textAlign, font, paint);

	/// <summary>Draws the specified text at the given coordinates using the font and paint.</summary>
	/// <param name="text">The text string to draw.</param>
	/// <param name="x">The x-coordinate of the text baseline origin.</param>
	/// <param name="y">The y-coordinate of the text baseline origin.</param>
	/// <param name="font">The font to use for rendering the text.</param>
	/// <param name="paint">The paint to apply when drawing.</param>
	/// <remarks></remarks>
	[Obsolete ("Use DrawText(string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: false)]
	public void DrawText (string text, float x, float y, GfxFont font, GfxPaint paint) =>
		DrawText (text, x, y, paint.GetLegacyTextAlign (), font, paint);

	/// <summary>Draws the specified text aligned around the given coordinates using the font and paint.</summary>
	/// <param name="text">The text string to draw.</param>
	/// <param name="x">The x-coordinate of the origin relative to which the text is aligned.</param>
	/// <param name="y">The y-coordinate of the origin relative to which the text is aligned.</param>
	/// <param name="textAlign">The horizontal alignment of the text relative to the origin.</param>
	/// <param name="font">The font to use for rendering the text.</param>
	/// <param name="paint">The paint to apply when drawing.</param>
	/// <remarks />
	public void DrawText (string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint)
	{
		if (text == null)
			throw new ArgumentNullException (nameof (text));
		if (font == null)
			throw new ArgumentNullException (nameof (font));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));

		if (textAlign != GfxTextAlign.Left) {
			var width = font.MeasureText (text);
			if (textAlign == GfxTextAlign.Center)
				width *= 0.5f;
			x -= width;
		}

		using var blob = GfxTextBlob.Create (text, font);
		if (blob == null)
			return;

		DrawText (blob, x, y, paint);
	}

	// DrawTextOnPath

	/// <summary>Draws text along a path using the specified font.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="offset">The offset from the path origin.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	[Obsolete ("Use the overload with GfxTextAlign parameter instead.")]
	public void DrawTextOnPath (string text, GfxPath path, GfxPoint offset, GfxFont font, GfxPaint paint) =>
		DrawTextOnPath (text, path, offset, true, paint.GetLegacyTextAlign (), font, paint);

	/// <summary>Draws text along a path with alignment using the specified font.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="offset">The offset from the path origin.</param>
	/// <param name="textAlign">The text alignment along the path.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public void DrawTextOnPath (string text, GfxPath path, GfxPoint offset, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) =>
		DrawTextOnPath (text, path, offset, true, textAlign, font, paint);

	/// <summary>Draws text along a path with horizontal and vertical offsets.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="hOffset">The horizontal offset along the path.</param>
	/// <param name="vOffset">The vertical offset from the path.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	[Obsolete ("Use the overload with GfxTextAlign parameter instead.")]
	public void DrawTextOnPath (string text, GfxPath path, float hOffset, float vOffset, GfxFont font, GfxPaint paint) =>
		DrawTextOnPath (text, path, new GfxPoint (hOffset, vOffset), true, paint.GetLegacyTextAlign (), font, paint);

	/// <summary>Draws text along a path with offsets and alignment.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="hOffset">The horizontal offset along the path.</param>
	/// <param name="vOffset">The vertical offset from the path.</param>
	/// <param name="textAlign">The text alignment along the path.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public void DrawTextOnPath (string text, GfxPath path, float hOffset, float vOffset, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) =>
		DrawTextOnPath (text, path, new GfxPoint (hOffset, vOffset), true, textAlign, font, paint);

	/// <summary>Draws text along a path with optional glyph warping using the specified font.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="offset">The offset from the path origin.</param>
	/// <param name="warpGlyphs">Whether to warp the glyphs to follow the path curvature.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	[Obsolete ("Use the overload with GfxTextAlign parameter instead.")]
	public void DrawTextOnPath (string text, GfxPath path, GfxPoint offset, bool warpGlyphs, GfxFont font, GfxPaint paint) =>
		DrawTextOnPath (text, path, offset, warpGlyphs, paint.GetLegacyTextAlign (), font, paint);

	/// <summary>Draws text along a path with alignment and optional glyph warping.</summary>
	/// <param name="text">The text to draw.</param>
	/// <param name="path">The path along which to draw the text.</param>
	/// <param name="offset">The offset from the path origin.</param>
	/// <param name="warpGlyphs">Whether to warp the glyphs to follow the path curvature.</param>
	/// <param name="textAlign">The text alignment along the path.</param>
	/// <param name="font">The font used to render the text.</param>
	/// <param name="paint">The paint used to draw the text.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public void DrawTextOnPath (string text, GfxPath path, GfxPoint offset, bool warpGlyphs, GfxTextAlign textAlign, GfxFont font, GfxPaint paint)
	{
		if (text == null)
			throw new ArgumentNullException (nameof (text));
		if (path == null)
			throw new ArgumentNullException (nameof (path));
		if (font == null)
			throw new ArgumentNullException (nameof (font));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));

		if (warpGlyphs) {
			using var textPath = font.GetTextPathOnPath (text, path, textAlign, offset);
			DrawPath (textPath, paint);
		} else {
			using var blob = GfxTextBlob.CreatePathPositioned (text, font, path, textAlign, offset);
			if (blob != null)
				DrawText (blob, 0, 0, paint);
		}
	}

	// Surface

#nullable enable
	/// <summary>Gets the surface associated with this canvas.</summary>
	/// <value>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" /> that owns this canvas, or <see langword="null" /> if none.</value>
	/// <remarks>When the application has an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" /> of its own for the surface, that object is returned: do not dispose it unless you are done with the surface itself. The canvas keeps that object, so this is also true when the application has only the canvas left. Otherwise, for example for a canvas that <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDrawable.OnDraw(CodeBrix.GraphicsCore.Skia.GfxCanvas)" /> was given by native code, the returned object keeps the surface alive until it is disposed or collected.</remarks>
	public GfxSurface? Surface {
		get {
			var surface = SkiaApi.sk_get_surface (Handle);
			// The native call lends the surface. Take a reference to go with the object: an object that owns nothing
			// would stay registered after the surface is freed, and GfxSurface.GetObject would take it for the object of
			// a later surface at the same address and release the only reference to that one. When there already is an
			// object, GetObject drops the reference again.
			//was previously: SKSurface.GetObject (surface, owns: false, unrefExisting: false);
			SkiaApi.sk_refcnt_safe_ref (surface);
			var result = GfxSurface.GetObjectOfCanvas (surface);
			GC.KeepAlive (this);
			return result;
		}
	}
#nullable disable

	// Context

#nullable enable
#nullable disable

	// Flush

	/// <summary>Triggers the immediate execution of all pending draw operations.</summary>
	/// <remarks>Raster and Graphite canvases have no pending work to flush here, so this method does nothing. Graphite work is submitted by snapping the <see cref="GfxGpuRecorder" /> and inserting the recording into the <see cref="GfxGpuContext" />.</remarks>
	public void Flush ()
	{
	}

	// Draw*Annotation

	/// <summary>Send an key/value pair "annotation" to the canvas.</summary>
	/// <param name="rect">The bounds of the annotation.</param>
	/// <param name="key">The name of the annotation.</param>
	/// <param name="value">The blob of data to attach to the annotation.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The caller still retains its ownership of the data (if any).
	///
	/// Note: on may canvas types, this information is ignored, but some
	/// canvases (e.g. recording a picture or drawing to a PDF document) will pass on
	/// this information.
	/// ]]></format></remarks>
	public void DrawAnnotation (GfxRect rect, string key, GfxData value)
	{
		var bytes = StringUtilities.GetEncodedText (key, GfxTextEncoding.Utf8, true);
		fixed (byte* b = bytes) {
			SkiaApi.sk_canvas_draw_annotation (base.Handle, &rect, b, value == null ? IntPtr.Zero : value.Handle);
		}
		GC.KeepAlive (value);
		GC.KeepAlive (this);
	}

	/// <summary>Annotates the canvas by associating the specified URL with the specified rectangle (in local coordinates).</summary>
	/// <param name="rect">The bounds of the annotation.</param>
	/// <param name="value">The URL in ASCII, with a zero byte at the end. Without the zero nothing is written.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The caller is responsible for managing its ownership of the data.
	///
	/// If the backend of this canvas does not support annotations, this call is
	/// safely ignored.
	/// ]]></format></remarks>
	public void DrawUrlAnnotation (GfxRect rect, GfxData value)
	{
		SkiaApi.sk_canvas_draw_url_annotation (Handle, &rect, value == null ? IntPtr.Zero : value.Handle);
		GC.KeepAlive (value);
		GC.KeepAlive (this);
	}

	/// <summary>Annotates the canvas by associating the specified URL with the specified rectangle (in local coordinates).</summary>
	/// <param name="rect">The bounds of the annotation.</param>
	/// <param name="value">The URL. Letters outside of ASCII are written as percent-encoded UTF-8, because a PDF file can have only ASCII there. Everything else is written as it is given.</param>
	/// <returns>Returns the actual data object that was attached to the canvas.</returns>
	/// <remarks>If the backend of this canvas does not support annotations, this call is safely ignored.</remarks>
	public GfxData DrawUrlAnnotation (GfxRect rect, string value)
	{
		var data = GfxData.FromCString (PercentEncoded (value));
		DrawUrlAnnotation (rect, data);
		return data;
	}

	// The mapping of RFC 3987, 3.1: only what is not ASCII changes, so a URL that is encoded already stays as it is. A URL in
	// a PDF file has to be ASCII. The name of a destination could be UTF-8, but not every reader finds such a name (MuPDF
	// does not). SkiaSharp writes "?" for each letter that is not ASCII, so that two names can become the same.
	private static string PercentEncoded (string text)
	{
		if (text == null || Ascii.IsValid (text))
			return text;
		var encoded = new StringBuilder ();
		Span<byte> bytes = stackalloc byte[4];
		foreach (var rune in text.EnumerateRunes ()) {
			if (rune.IsAscii) {
				encoded.Append ((char)rune.Value);
				continue;
			}
			foreach (var value in bytes.Slice (0, rune.EncodeToUtf8 (bytes)))
				encoded.Append ('%').Append (value.ToString ("X2"));
		}
		return encoded.ToString ();
	}

	/// <summary>Annotates the canvas by associating a name with the specified point (see <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawLinkDestinationAnnotation(CodeBrix.GraphicsCore.Skia.GfxRect,CodeBrix.GraphicsCore.Skia.GfxData)" />).</summary>
	/// <param name="point">The location of the destination.</param>
	/// <param name="value">The name of the destination, best in ASCII, with a zero byte at the end. Without the zero nothing is written.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The caller is responsible for managing its ownership of the data.
	///
	/// If the backend of this canvas does not support annotations, this call is
	/// safely ignored.
	/// ]]></format></remarks>
	public void DrawNamedDestinationAnnotation (GfxPoint point, GfxData value)
	{
		SkiaApi.sk_canvas_draw_named_destination_annotation (Handle, &point, value == null ? IntPtr.Zero : value.Handle);
		GC.KeepAlive (value);
		GC.KeepAlive (this);
	}

	/// <summary>Annotates the canvas by associating a name with the specified point (see <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawLinkDestinationAnnotation(CodeBrix.GraphicsCore.Skia.GfxRect,System.String)" />).</summary>
	/// <param name="point">The location of the destination.</param>
	/// <param name="value">The name of the destination. Letters outside of ASCII are written as percent-encoded UTF-8, here and in a link, so that every reader finds the destination.</param>
	/// <returns>Returns the actual data object that was attached to the canvas.</returns>
	/// <remarks>If the backend of this canvas does not support annotations, this call is safely ignored.</remarks>
	public GfxData DrawNamedDestinationAnnotation (GfxPoint point, string value)
	{
		var data = GfxData.FromCString (PercentEncoded (value));
		DrawNamedDestinationAnnotation (point, data);
		return data;
	}

	/// <summary>Annotates the canvas by making the specified rectangle link to a named destination (see <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawNamedDestinationAnnotation(CodeBrix.GraphicsCore.Skia.GfxPoint,CodeBrix.GraphicsCore.Skia.GfxData)" />).</summary>
	/// <param name="rect">The bounds of the annotation.</param>
	/// <param name="value">The name of the link's destination, the same bytes as for the destination, with a zero byte at the end. Without the zero nothing is written.</param>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The caller is responsible for managing its ownership of the data.
	///
	/// If the backend of this canvas does not support annotations, this call is
	/// safely ignored.
	/// ]]></format></remarks>
	public void DrawLinkDestinationAnnotation (GfxRect rect, GfxData value)
	{
		SkiaApi.sk_canvas_draw_link_destination_annotation (Handle, &rect, value == null ? IntPtr.Zero : value.Handle);
		GC.KeepAlive (value);
		GC.KeepAlive (this);
	}

	/// <summary>Annotates the canvas by making the specified rectangle link to a named destination (see <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawNamedDestinationAnnotation(CodeBrix.GraphicsCore.Skia.GfxPoint,System.String)" />).</summary>
	/// <param name="rect">The bounds of the annotation.</param>
	/// <param name="value">The name of the link's destination, the same text as for the destination.</param>
	/// <returns>Returns the actual data object that was attached to the canvas.</returns>
	/// <remarks>If the backend of this canvas does not support annotations, this call is safely ignored.</remarks>
	public GfxData DrawLinkDestinationAnnotation (GfxRect rect, string value)
	{
		var data = GfxData.FromCString (PercentEncoded (value));
		DrawLinkDestinationAnnotation (rect, data);
		return data;
	}

	// Draw*NinePatch

	/// <summary>Draws the bitmap, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="center">The center region within the bitmap to logically divide the bitmap into 9 sections (3x3).</param>
	/// <param name="dst">The region to draw the bitmap into.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	public void DrawBitmapNinePatch (GfxBitmap bitmap, GfxRectI center, GfxRect dst, GfxPaint paint = null) =>
		DrawBitmapNinePatch (bitmap, center, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws a bitmap using nine-patch scaling with the specified filter mode.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="center">The center rectangle that remains unscaled.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the bitmap, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawBitmapNinePatch (GfxBitmap bitmap, GfxRectI center, GfxRect dst, GfxFilterMode filterMode, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImageNinePatch (image, center, dst, filterMode, paint);
	}

	/// <summary>Draws the image, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="center">The center region within the image to logically divide the image into 9 sections (3x3).</param>
	/// <param name="dst">The region to draw the image into.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageNinePatch (GfxImage image, GfxRectI center, GfxRect dst, GfxPaint paint = null) =>
		DrawImageNinePatch (image, center, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws an image using nine-patch scaling with the specified filter mode.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="center">The center rectangle that remains unscaled.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageNinePatch (GfxImage image, GfxRectI center, GfxRect dst, GfxFilterMode filterMode = GfxFilterMode.Nearest, GfxPaint paint = null)
	{
		if (image == null)
			throw new ArgumentNullException (nameof (image));
		// the "center" rect must fit inside the image "rect"
		if (!GfxRect.Create (image.Width, image.Height).Contains (center))
			throw new ArgumentException ("Center rectangle must be contained inside the image bounds.", nameof (center));

		SkiaApi.sk_canvas_draw_image_nine (Handle, image.Handle, &center, &dst, filterMode, paint == null ? IntPtr.Zero : paint.Handle);
		GC.KeepAlive (image);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// Draw*Lattice

	/// <summary>Draws the bitmap, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="xDivs">The x-coordinates that divide the bitmap vertically, describing the areas to stretch or shrink.</param>
	/// <param name="yDivs">The y-coordinates that divide the bitmap horizontally, describing the areas to stretch or shrink.</param>
	/// <param name="dst">The region to draw the bitmap into.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	public void DrawBitmapLattice (GfxBitmap bitmap, int[] xDivs, int[] yDivs, GfxRect dst, GfxPaint paint = null) =>
		DrawBitmapLattice (bitmap, xDivs, yDivs, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws a bitmap using lattice scaling with explicit divisions and filter mode.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="xDivs">The x-coordinates that divide the bitmap vertically.</param>
	/// <param name="yDivs">The y-coordinates that divide the bitmap horizontally.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the bitmap, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawBitmapLattice (GfxBitmap bitmap, int[] xDivs, int[] yDivs, GfxRect dst, GfxFilterMode filterMode, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImageLattice (image, xDivs, yDivs, dst, filterMode, paint);
	}

	/// <summary>Draws the image, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="xDivs">The x-coordinates that divide the image vertically, describing the areas to stretch or shrink.</param>
	/// <param name="yDivs">The Y-coordinates that divide the image horizontally, describing the areas to stretch or shrink.</param>
	/// <param name="dst">The region to draw the image into.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageLattice (GfxImage image, int[] xDivs, int[] yDivs, GfxRect dst, GfxPaint paint = null) =>
		DrawImageLattice (image, xDivs, yDivs, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws an image using lattice scaling with explicit divisions and filter mode.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="xDivs">The x-coordinates that divide the image vertically.</param>
	/// <param name="yDivs">The y-coordinates that divide the image horizontally.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageLattice (GfxImage image, int[] xDivs, int[] yDivs, GfxRect dst, GfxFilterMode filterMode, GfxPaint paint = null)
	{
		var lattice = new GfxLattice {
			XDivs = xDivs,
			YDivs = yDivs
		};
		DrawImageLattice (image, lattice, dst, filterMode, paint);
	}

	/// <summary>Draws the bitmap, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="lattice">The lattice that describes the areas of the bitmap to stretch or shrink.</param>
	/// <param name="dst">The region to draw the bitmap into.</param>
	/// <param name="paint">The paint to use when drawing the bitmap.</param>
	/// <remarks />
	public void DrawBitmapLattice (GfxBitmap bitmap, GfxLattice lattice, GfxRect dst, GfxPaint paint = null) =>
		DrawBitmapLattice (bitmap, lattice, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws a bitmap using lattice (nine-patch) scaling with the specified filter mode.</summary>
	/// <param name="bitmap">The bitmap to draw.</param>
	/// <param name="lattice">The lattice divider specifying how to divide the bitmap.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the bitmap, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawBitmapLattice (GfxBitmap bitmap, GfxLattice lattice, GfxRect dst, GfxFilterMode filterMode, GfxPaint paint = null)
	{
		using var image = GfxImage.FromBitmap (bitmap);
		DrawImageLattice (image, lattice, dst, filterMode, paint);
	}

	/// <summary>Draws the image, stretched or shrunk differentially to fit into the destination rectangle.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="lattice">The lattice that describes the areas of the image to stretch or shrink.</param>
	/// <param name="dst">The region to draw the image into.</param>
	/// <param name="paint">The paint to use when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageLattice (GfxImage image, GfxLattice lattice, GfxRect dst, GfxPaint paint = null) =>
		DrawImageLattice (image, lattice, dst, GfxFilterMode.Nearest, paint);

	/// <summary>Draws an image using lattice (nine-patch) scaling with the specified filter mode.</summary>
	/// <param name="image">The image to draw.</param>
	/// <param name="lattice">The lattice divider specifying how to divide the image.</param>
	/// <param name="dst">The destination rectangle to draw into.</param>
	/// <param name="filterMode">The filter mode for scaling.</param>
	/// <param name="paint">The paint used when drawing the image, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawImageLattice (GfxImage image, GfxLattice lattice, GfxRect dst, GfxFilterMode filterMode, GfxPaint paint = null)
	{
		if (image == null)
			throw new ArgumentNullException (nameof (image));
		if (lattice.XDivs == null)
			throw new ArgumentNullException (nameof (lattice.XDivs));
		if (lattice.YDivs == null)
			throw new ArgumentNullException (nameof (lattice.YDivs));

		fixed (int* x = lattice.XDivs)
		fixed (int* y = lattice.YDivs)
		fixed (GfxLatticeRectType* r = lattice.RectTypes)
		fixed (GfxColor* c = lattice.Colors) {
			var nativeLattice = new GfxLatticeInternal {
				fBounds = null,
				fRectTypes = r,
				fXCount = lattice.XDivs.Length,
				fXDivs = x,
				fYCount = lattice.YDivs.Length,
				fYDivs = y,
				fColors = (uint*)c,
			};
			if (lattice.Bounds != null) {
				var bounds = lattice.Bounds.Value;
				nativeLattice.fBounds = &bounds;
			}
			SkiaApi.sk_canvas_draw_image_lattice (Handle, image.Handle, &nativeLattice, &dst, filterMode, paint == null ? IntPtr.Zero : paint.Handle);
		}
		GC.KeepAlive (image);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// *Matrix

	/// <summary>Sets the current matrix to identity.</summary>
	/// <remarks />
	public void ResetMatrix ()
	{
		SkiaApi.sk_canvas_reset_matrix (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Replaces the current matrix with a copy of the specified matrix.</summary>
	/// <param name="matrix">The matrix to set as the current transformation matrix.</param>
	/// <remarks />
	public void SetMatrix (in GfxMatrix matrix) =>
		SetMatrix ((GfxMatrix44)matrix);

	/// <summary>Replaces the current matrix with a copy of the specified 4x4 matrix.</summary>
	/// <param name="matrix">The 4x4 matrix to set as the current transformation matrix.</param>
	/// <remarks />
	public void SetMatrix (in GfxMatrix44 matrix)
	{
		fixed (GfxMatrix44* ptr = &matrix) {
			SkiaApi.sk_canvas_set_matrix (Handle, ptr);
		}
		GC.KeepAlive (this);
	}

	/// <summary>Gets the current matrix on the canvas.</summary>
	/// <value>The current transformation matrix.</value>
	/// <remarks>This does not account for the translate in any of the devices.</remarks>
	public GfxMatrix TotalMatrix => TotalMatrix44.Matrix;

	/// <summary>Gets the current 4x4 transformation matrix on the canvas.</summary>
	/// <value>The current 4x4 matrix.</value>
	/// <remarks />
	public GfxMatrix44 TotalMatrix44 {
		get {
			GfxMatrix44 matrix;
			SkiaApi.sk_canvas_get_matrix (Handle, &matrix);
			GC.KeepAlive (this);
			return matrix;
		}
	}

	// SaveCount

	/// <summary>Gets the number of matrix/clip states on the canvas' private stack.</summary>
	/// <value>The number of saved states on the stack.</value>
	/// <remarks>This will equal the number of <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> calls minus <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Restore" /> calls + 1. The save count on a new canvas is 1.</remarks>
	public int SaveCount {
		get {
			var result = SkiaApi.sk_canvas_get_save_count (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	// DrawVertices

	/// <summary>Draws an array of vertices, interpreted as triangles (based on mode).</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="vertices">The array of vertices for the mesh.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <param name="paint">The shader/texture.</param>
	/// <remarks />
	public void DrawVertices (GfxVertexMode vmode, GfxPoint[] vertices, GfxColor[] colors, GfxPaint paint)
	{
		var vert = GfxVertices.CreateCopy (vmode, vertices, colors);
		DrawVertices (vert, GfxBlendMode.Modulate, paint);
	}

	/// <summary>Draws an array of vertices, interpreted as triangles (based on mode).</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="vertices">The array of vertices for the mesh.</param>
	/// <param name="texs">The coordinates in texture space (not UV space) for each vertex. May be <see langword="null" />.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <param name="paint">The shader/texture.</param>
	/// <remarks>If both textures and vertex-colors are <see langword="null" />, it strokes hairlines with the paint's color. This behavior is a useful debugging mode to visualize the mesh.</remarks>
	public void DrawVertices (GfxVertexMode vmode, GfxPoint[] vertices, GfxPoint[] texs, GfxColor[] colors, GfxPaint paint)
	{
		var vert = GfxVertices.CreateCopy (vmode, vertices, texs, colors);
		DrawVertices (vert, GfxBlendMode.Modulate, paint);
	}

	/// <summary>Draws an array of vertices, interpreted as triangles (based on mode).</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="vertices">The array of vertices for the mesh.</param>
	/// <param name="texs">The coordinates in texture space (not UV space) for each vertex. May be <see langword="null" />.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <param name="indices">The array of indices to reference into the vertex (texture coordinates, colors) array.</param>
	/// <param name="paint">The shader/texture.</param>
	/// <remarks>If both textures and vertex-colors are <see langword="null" />, it strokes hairlines with the paint's color. This behavior is a useful debugging mode to visualize the mesh.</remarks>
	public void DrawVertices (GfxVertexMode vmode, GfxPoint[] vertices, GfxPoint[] texs, GfxColor[] colors, UInt16[] indices, GfxPaint paint)
	{
		var vert = GfxVertices.CreateCopy (vmode, vertices, texs, colors, indices);
		DrawVertices (vert, GfxBlendMode.Modulate, paint);
	}

	/// <summary>Draws an array of vertices, interpreted as triangles (based on mode).</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="vertices">The array of vertices for the mesh.</param>
	/// <param name="texs">The coordinates in texture space (not UV space) for each vertex. May be <see langword="null" />.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <param name="mode">The blend mode to use to combine the colors with the texture, before being drawn using the paint. Used if both texture coordinates and colors are present.</param>
	/// <param name="indices">The array of indices to reference into the vertex (texture coordinates, colors) array.</param>
	/// <param name="paint">The shader/texture.</param>
	/// <remarks>If both textures and vertex-colors are <see langword="null" />, it strokes hairlines with the paint's color. This behavior is a useful debugging mode to visualize the mesh.</remarks>
	public void DrawVertices (GfxVertexMode vmode, GfxPoint[] vertices, GfxPoint[] texs, GfxColor[] colors, GfxBlendMode mode, UInt16[] indices, GfxPaint paint)
	{
		var vert = GfxVertices.CreateCopy (vmode, vertices, texs, colors, indices);
		DrawVertices (vert, mode, paint);
	}

	/// <summary>Draws a set of vertices.</summary>
	/// <param name="vertices">The mesh to draw.</param>
	/// <param name="mode">The blend mode to use to combine the colors with the texture, before being drawn using the paint. Used if both texture coordinates and colors are present.</param>
	/// <param name="paint">The shader/texture.</param>
	/// <remarks>If both textures and vertex-colors are <see langword="null" />, it strokes hairlines with the paint's color. This behavior is a useful debugging mode to visualize the mesh.</remarks>
	public void DrawVertices (GfxVertices vertices, GfxBlendMode mode, GfxPaint paint)
	{
		if (vertices == null)
			throw new ArgumentNullException (nameof (vertices));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_vertices (Handle, vertices.Handle, mode, paint.Handle);
		GC.KeepAlive (vertices);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawMesh

	/// <summary>Draws a custom vertex mesh using the specified paint.</summary>
	/// <param name="mesh">The mesh to draw.</param>
	/// <param name="paint">The paint to draw with.</param>
	/// <remarks>The fragment program output is modulated with the paint color, so a white paint is required for the mesh colors to show unchanged. Meshes only draw on GPU-backed surfaces.</remarks>
	public void DrawMesh (GfxMesh mesh, GfxPaint paint)
	{
		DrawMesh (mesh, null, paint);
	}

	/// <summary>Draws a custom vertex mesh, combining its output with the paint using the specified blender.</summary>
	/// <param name="mesh">The mesh to draw.</param>
	/// <param name="blender">The blender that combines the mesh output with the paint.</param>
	/// <param name="paint">The paint to draw with.</param>
	/// <remarks>Meshes only draw on GPU-backed surfaces.</remarks>
	public void DrawMesh (GfxMesh mesh, GfxBlender blender, GfxPaint paint)
	{
		if (mesh == null)
			throw new ArgumentNullException (nameof (mesh));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_mesh (Handle, mesh.Handle, blender?.Handle ?? IntPtr.Zero, paint.Handle);
		GC.KeepAlive (mesh);
		GC.KeepAlive (blender);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawArc

	/// <summary>Draws an arc on the canvas.</summary>
	/// <param name="oval">The bounding rectangle of the oval containing the arc.</param>
	/// <param name="startAngle">The starting angle (in degrees) where the arc begins.</param>
	/// <param name="sweepAngle">The sweep angle (in degrees) measured clockwise.</param>
	/// <param name="useCenter">Whether to include the center of the oval in the drawing.</param>
	/// <param name="paint">The paint used to draw the arc.</param>
	/// <remarks />
	public void DrawArc (GfxRect oval, float startAngle, float sweepAngle, bool useCenter, GfxPaint paint)
	{
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));
		SkiaApi.sk_canvas_draw_arc (Handle, &oval, startAngle, sweepAngle, useCenter, paint.Handle);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawRoundRectDifference

	/// <summary>Draws the region between two rounded rectangles.</summary>
	/// <param name="outer">The outer rounded rectangle.</param>
	/// <param name="inner">The inner rounded rectangle to subtract.</param>
	/// <param name="paint">The paint used to draw the region.</param>
	/// <remarks />
	public void DrawRoundRectDifference (GfxRoundRect outer, GfxRoundRect inner, GfxPaint paint)
	{
		if (outer == null)
			throw new ArgumentNullException (nameof (outer));
		if (inner == null)
			throw new ArgumentNullException (nameof (inner));
		if (paint == null)
			throw new ArgumentNullException (nameof (paint));

		SkiaApi.sk_canvas_draw_drrect (Handle, outer.Handle, inner.Handle, paint.Handle);
		GC.KeepAlive (outer);
		GC.KeepAlive (inner);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawAtlas

	/// <summary>Draws a set of sprites from an atlas image with transforms.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, null, GfxBlendMode.Dst, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, null, paint);

	/// <summary>Draws a set of sprites from an atlas image with transforms and sampling options.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxSamplingOptions sampling, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, null, GfxBlendMode.Dst, sampling, null, paint);

	/// <summary>Draws a set of sprites from an atlas image with color blending.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="colors">The colors to blend with each sprite, or <see langword="null" />.</param>
	/// <param name="mode">The blend mode used when colors are specified.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxColor[] colors, GfxBlendMode mode, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, colors, mode, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, null, paint);

	/// <summary>Draws a set of sprites from an atlas image with sampling and color blending.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="colors">The colors to blend with each sprite, or <see langword="null" />.</param>
	/// <param name="mode">The blend mode used when colors are specified.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxColor[] colors, GfxBlendMode mode, GfxSamplingOptions sampling, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, colors, mode, sampling, null, paint);

	/// <summary>Draws a set of sprites from an atlas image with culling support.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="colors">The colors to blend with each sprite, or <see langword="null" />.</param>
	/// <param name="mode">The blend mode used when colors are specified.</param>
	/// <param name="cullRect">The rectangle to cull sprites that fall outside.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	[Obsolete ("Use the overload with GfxSamplingOptions instead.")]
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxColor[] colors, GfxBlendMode mode, GfxRect cullRect, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, colors, mode, paint?.GetLegacyFilterQualitySampling () ?? GfxSamplingOptions.Default, &cullRect, paint);

	/// <summary>Draws a set of sprites from an atlas image with all options.</summary>
	/// <param name="atlas">The image atlas containing the sprites.</param>
	/// <param name="sprites">The source rectangles within the atlas for each sprite.</param>
	/// <param name="transforms">The rotation-scale transforms for each sprite.</param>
	/// <param name="colors">The colors to blend with each sprite, or <see langword="null" />.</param>
	/// <param name="mode">The blend mode used when colors are specified.</param>
	/// <param name="sampling">The sampling options for image filtering.</param>
	/// <param name="cullRect">The rectangle to cull sprites that fall outside.</param>
	/// <param name="paint">The paint used to draw the sprites, or <see langword="null" />.</param>
	/// <remarks />
	public void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxColor[] colors, GfxBlendMode mode, GfxSamplingOptions sampling, GfxRect cullRect, GfxPaint paint = null) =>
		DrawAtlas (atlas, sprites, transforms, colors, mode, sampling, &cullRect, paint);

	private void DrawAtlas (GfxImage atlas, GfxRect[] sprites, GfxRotationScaleMatrix[] transforms, GfxColor[] colors, GfxBlendMode mode, GfxSamplingOptions sampling, GfxRect* cullRect, GfxPaint paint = null)
	{
		if (atlas == null)
			throw new ArgumentNullException (nameof (atlas));
		if (sprites == null)
			throw new ArgumentNullException (nameof (sprites));
		if (transforms == null)
			throw new ArgumentNullException (nameof (transforms));

		if (transforms.Length != sprites.Length)
			throw new ArgumentException ("The number of transforms must match the number of sprites.", nameof (transforms));
		if (colors != null && colors.Length != sprites.Length)
			throw new ArgumentException ("The number of colors must match the number of sprites.", nameof (colors));

		fixed (GfxRect* s = sprites)
		fixed (GfxRotationScaleMatrix* t = transforms)
		fixed (GfxColor* c = colors) {
			SkiaApi.sk_canvas_draw_atlas (Handle, atlas.Handle, t, s, (uint*)c, transforms.Length, mode, &sampling, cullRect, paint?.Handle ?? IntPtr.Zero);
		}
		GC.KeepAlive (atlas);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	// DrawPatch

	/// <summary>Draws a Coons patch on the canvas.</summary>
	/// <param name="cubics">The 12 cubic control points defining the patch boundaries.</param>
	/// <param name="colors">The 4 corner colors for bilinear interpolation, or <see langword="null" />.</param>
	/// <param name="texCoords">The 4 texture coordinates for the corners, or <see langword="null" />.</param>
	/// <param name="paint">The paint used to draw the patch.</param>
	/// <remarks />
	public void DrawPatch (GfxPoint[] cubics, GfxColor[] colors, GfxPoint[] texCoords, GfxPaint paint) =>
		DrawPatch (cubics, colors, texCoords, GfxBlendMode.Modulate, paint);

	/// <summary>Draws a Coons patch on the canvas with the specified blend mode.</summary>
	/// <param name="cubics">The 12 cubic control points defining the patch boundaries.</param>
	/// <param name="colors">The 4 corner colors for bilinear interpolation, or <see langword="null" />.</param>
	/// <param name="texCoords">The 4 texture coordinates for the corners, or <see langword="null" />.</param>
	/// <param name="mode">The blend mode used when colors are specified.</param>
	/// <param name="paint">The paint used to draw the patch.</param>
	/// <remarks />
	public void DrawPatch (GfxPoint[] cubics, GfxColor[] colors, GfxPoint[] texCoords, GfxBlendMode mode, GfxPaint paint)
	{
		if (cubics == null)
			throw new ArgumentNullException (nameof (cubics));
		if (cubics.Length != PatchCubicsCount)
			throw new ArgumentException ($"Cubics must have a length of {PatchCubicsCount}.", nameof (cubics));

		if (colors != null && colors.Length != PatchCornerCount)
			throw new ArgumentException ($"Colors must have a length of {PatchCornerCount}.", nameof (colors));

		if (texCoords != null && texCoords.Length != PatchCornerCount)
			throw new ArgumentException ($"Texture coordinates must have a length of {PatchCornerCount}.", nameof (texCoords));

		if (paint == null)
			throw new ArgumentNullException (nameof (paint));

		fixed (GfxPoint* cubes = cubics)
		fixed (GfxColor* cols = colors)
		fixed (GfxPoint* coords = texCoords) {
			SkiaApi.sk_canvas_draw_patch (Handle, cubes, (uint*)cols, coords, mode, paint.Handle);
		}
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
	}

	internal static GfxCanvas GetObject (IntPtr handle, bool owns = true, bool unrefExisting = true) =>
		GetOrAddObject (handle, owns, unrefExisting, (h, o) => new GfxCanvas (h, o));
}

/// <summary>Convenience class used to restore the canvas state in a using statement.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// This class can be used in a using statement to save the state of the canvas
/// (matrix, clip and draw filter) allowing you to change these components and have
/// them automatically undone by virtue of having the
/// <xref:CodeBrix.GraphicsCore.Skia.GfxAutoCanvasRestore.Dispose> method restore the canvas state to
/// the state it was when this instance was created.
///
/// ## Examples
///
/// ```csharp
/// GfxCanvas canvas = ...;
///
/// using (new GfxAutoCanvasRestore(canvas)) {
///     // perform some transform
///     canvas.RotateDegrees(45);
///
///     // draw as usual
///     var paint = new GfxPaint ();
///     canavs.DrawRect (10, 10, 100, 100, paint);
///
///     // automatically restore to original transform
/// }
/// ```
/// ]]></format></remarks>
public class GfxAutoCanvasRestore : IDisposable
{
	private GfxCanvas canvas;
	private readonly int saveCount;

	/// <summary>Creates a canvas restore point, invoking the <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> method.</summary>
	/// <param name="canvas">The canvas whose state will be preserved.</param>
	/// <remarks />
	public GfxAutoCanvasRestore (GfxCanvas canvas)
		: this (canvas, true)
	{
	}

	/// <summary>Creates a canvas restore point.</summary>
	/// <param name="canvas">The canvas whose state will be preserved.</param>
	/// <param name="doSave"><see langword="true" /> to invoke <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.Save" /> method at this point; otherwise, <see langword="false" />.</param>
	/// <remarks />
	public GfxAutoCanvasRestore (GfxCanvas canvas, bool doSave)
	{
		this.canvas = canvas;
		this.saveCount = 0;

		if (canvas != null) {
			saveCount = canvas.SaveCount;
			if (doSave) {
				canvas.Save ();
			}
		}
	}

	/// <summary><para>Disposes the canvas restore point, restoring the state of the canvas (matrix, clip and draw filter) to the state it was when the object was created.</para><para>This operation will not do anything if you had previously manually called the <see cref="M:CodeBrix.GraphicsCore.Skia.GfxAutoCanvasRestore.Restore" /> method.</para></summary>
	/// <remarks />
	public void Dispose ()
	{
		Restore ();
	}

	/// <summary>Restores the canvas restore point, restoring the state of the canvas (matrix, clip and draw filter) to the state it was when the object was created.</summary>
	/// <remarks />
	public void Restore ()
	{
		// canvas can be GC-ed before us
		if (canvas != null && canvas.Handle != IntPtr.Zero) {
			canvas.RestoreToCount (saveCount);
		}
		canvas = null;
	}
}

#nullable enable
/// <summary>Contains the configuration for saving a layer on an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />.</summary>
/// <remarks />
public unsafe struct GfxCanvasSaveLayerRec
{
	/// <summary>Gets or sets the bounds to use for the layer.</summary>
	/// <value>The layer bounds, or <see langword="null" /> to use the full canvas bounds.</value>
	/// <remarks />
	public GfxRect? Bounds { readonly get; set; }

	/// <summary>Gets or sets the paint to use when compositing the layer into the canvas.</summary>
	/// <value>The paint, or <see langword="null" /> for default compositing.</value>
	/// <remarks />
	public GfxPaint? Paint { readonly get; set; }

	/// <summary>Gets or sets the image filter to apply to the existing canvas content beneath the layer.</summary>
	/// <value>The backdrop filter, or <see langword="null" /> for no filter.</value>
	/// <remarks />
	public GfxImageFilter? Backdrop { readonly get; set; }

	/// <summary>Gets or sets the flags that control layer behavior.</summary>
	/// <value>The layer flags.</value>
	/// <remarks />
	public GfxCanvasSaveLayerRecFlags Flags { readonly get; set; }

	internal readonly GfxCanvasSaveLayerRecNative ToNative () =>
		new GfxCanvasSaveLayerRecNative {
			fBounds = Bounds is { } bounds ? &bounds : (GfxRect*)null,
			fPaint = Paint?.Handle ?? IntPtr.Zero,
			fBackdrop = Backdrop?.Handle ?? IntPtr.Zero,
			fFlags = Flags
		};
}
#nullable disable
