using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

public static partial class GfxSkiaExtensions
{
}

/// <summary>Holds the style and color information about how to draw geometries, text and bitmaps.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// Anytime you draw something in SkiaSharp, and want to specify what color it is,
/// or how it blends with the background, or what style or font to draw it in, you
/// specify those attributes in a paint.
///
/// Unlike <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas>, an paint object does not maintain an
/// internal stack of state. That is, there is no save/restore on a paint.
/// However, paint objects are relatively light-weight, so the client may create
/// and maintain any number of paint objects, each set up for a particular use.
///
/// Factoring all of these color and stylistic attributes out of the canvas state,
/// and into (multiple) paint objects, allows the save and restore operations on
/// the <xref:CodeBrix.GraphicsCore.Skia.GfxCanvas> to be that much more efficient, as all they have
/// to do is maintain the stack of matrix and clip settings.
///
/// ### Effects
///
/// Beyond simple attributes such as color, strokes, and text values, paints
/// support effects. These are subclasses of different aspects of the drawing
/// pipeline, that when referenced by a paint, are called to override some part
/// of the drawing pipeline.
///
/// There are five types of effects that can be assigned to an paint object:
///
/// | Effect        | Details                                                                                        |
/// |---------------|------------------------------------------------------------------------------------------------|
/// | Blend Mode    | Blend modes and Duff-Porter transfer modes.                                                    |
/// | Color Filter  | Modification of the source colors before applying the blend mode.                              |
/// | Mask Filter   | Modification of the alpha mask before it is colorized and drawn (for example, blur).           |
/// | Path Effect   | Modification of the geometry (path) before the alpha mask is generated (for example, dashing). |
/// | Shader        | Gradients and bitmap patterns.                                                                 |
///
/// ## Examples
///
/// ### Simple Example
///
/// The following example shows three different paints, each set up to draw in a
/// different style. The caller can intermix these paints freely, either using
/// them as is, or modifying them as the drawing proceeds.
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     using var font = new GfxFont { Size = 64.0f };
///     using var scaledFont = new GfxFont { Size = 64.0f, ScaleX = 1.5f };
///
///     using var paint1 = new GfxPaint {
///         IsAntialias = true,
///         Color = new GfxColor(255, 0, 0),
///         Style = GfxPaintStyle.Fill
///     };
///
///     using var paint2 = new GfxPaint {
///         IsAntialias = true,
///         Color = new GfxColor(0, 136, 0),
///         Style = GfxPaintStyle.Stroke,
///         StrokeWidth = 3
///     };
///
///     using var paint3 = new GfxPaint {
///         IsAntialias = true,
///         Color = new GfxColor(136, 136, 136)
///     };
///
///     var text = "Skia!";
///     canvas.DrawText(text, 20.0f, 64.0f, GfxTextAlign.Left, font, paint1);
///     canvas.DrawText(text, 20.0f, 144.0f, GfxTextAlign.Left, font, paint2);
///     canvas.DrawText(text, 20.0f, 224.0f, GfxTextAlign.Left, scaledFont, paint3);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![GfxPaint and Text](~/images/SKPaintText.png "GfxPaint and Text")
///
/// ### Effects Example
///
/// The following example draws using a gradient instead of a single color. To do,
/// this a `GfxShader` is assigned to the paint. Anything drawn with that paint
/// will be drawn with the gradient specified in the call to
/// `GfxShader.CreateLinearGradient`.
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create a gradient
///     var colors = new[] {
///         GfxColors.Blue,
///         GfxColors.Yellow
///     };
///     var shader = GfxShader.CreateLinearGradient(
///         new GfxPoint(0.0f, 0.0f),
///         new GfxPoint(256.0f, 256.0f),
///         colors,
///         null,
///         GfxShaderTileMode.Clamp);
///
///     // assign the gradient to the paint
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![GfxPaint and GfxShader](~/images/gradient.png "GfxPaint and GfxShader")
/// ]]></format></remarks>
public unsafe class GfxPaint : GfxObject, IGfxSkipObjectRegistration
{
	[Obsolete]
	private GfxFont font;

	// Shared template that backs GfxPaint()'s default font and GfxPaint.Reset()'s
	// reset-to-default font. sk_compatpaint_new_with_font / sk_compatpaint_reset
	// both *copy* the font state into SkCompatPaint::fFont, so this singleton is
	// never mutated by callers.
	private static GfxFont defaultFont;
	private static bool defaultFontInitialized;
	private static object defaultFontLock = new object ();

	private static GfxFont DefaultFont =>
		LazyInitializer.EnsureInitialized (
			ref defaultFont, ref defaultFontInitialized, ref defaultFontLock,
			() => {
				var font = new GfxFont (
					SkiaApi.sk_font_new_with_values (
						GfxTypeface.Default.Handle,
						GfxFont.DefaultSize,
						GfxFont.DefaultScaleX,
						GfxFont.DefaultSkewX),
					owns: true);
				// The PreventPublicDisposal call here doesn't suffer from the case of skia
				// giving us the same handle as a return value of another pinvoke call,
				// because sk_font_new_with_values creates a new object.
				font.PreventPublicDisposal ();
				return font;
			});

	internal GfxPaint (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaint" /> class with the default settings.</summary>
	/// <remarks />
	public GfxPaint ()
		: this (SkiaApi.sk_compatpaint_new_with_font (DefaultFont.Handle), true)
	{
		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to create a new GfxPaint instance.");
		}
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaint" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaint" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative ()
	{
		SkiaApi.sk_compatpaint_delete (Handle);
		GC.KeepAlive (this);
	}

	// Reset

	/// <summary>Resets all the paint properties to their defaults.</summary>
	/// <remarks />
	public void Reset ()
	{
		SkiaApi.sk_compatpaint_reset (Handle, DefaultFont.Handle);
		GC.KeepAlive (this);
	}

	// properties

	/// <summary>Gets or sets a value indicating whether anti-aliasing is enabled.</summary>
	/// <value><see langword="true" /> if anti-aliasing is enabled; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsAntialias {
		get {
			var r = SkiaApi.sk_paint_is_antialias (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_compatpaint_set_is_antialias (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets a value indicating whether dithering is enabled.</summary>
	/// <value><see langword="true" /> if dithering is enabled; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsDither {
		get {
			var r = SkiaApi.sk_paint_is_dither (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_dither (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets a value indicating whether to paint a stroke or the fill.</summary>
	/// <value><see langword="true" /> to stroke; <see langword="false" /> to fill.</value>
	/// <remarks>This is a shortcut way to set <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.Style" /> to either <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Stroke" /> or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Fill" />.</remarks>
	public bool IsStroke {
		get => Style != GfxPaintStyle.Fill;
		set => Style = value ? GfxPaintStyle.Stroke : GfxPaintStyle.Fill;
	}

	/// <summary>Gets or sets the painting style.</summary>
	/// <value>One of the enumeration values that specifies the painting style.</value>
	/// <remarks>Can also be set using <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.IsStroke" />.</remarks>
	public GfxPaintStyle Style {
		get {
			var r = SkiaApi.sk_paint_get_style (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_style (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the paint's foreground color.</summary>
	/// <value>The paint's foreground color as a 32-bit ARGB value.</value>
	/// <remarks>The color is a 32-bit value containing ARGB. This 32-bit value is not premultiplied, meaning that its alpha can be any value, regardless of the values of R, G and B.</remarks>
	public GfxColor Color {
		get {
			var r = SkiaApi.sk_paint_get_color (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_color (Handle, (uint)value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the paint's color as an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" /> (floating-point RGBA).</summary>
	/// <value>The color in floating-point representation.</value>
	/// <remarks>This property provides higher precision color values than the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.Color" /> property.</remarks>
	public GfxColorF ColorF {
		get {
			GfxColorF color4f;
			SkiaApi.sk_paint_get_color4f (Handle, &color4f);
			GC.KeepAlive (this);
			return color4f;
		}
		set {
			SkiaApi.sk_paint_set_color4f (Handle, &value, IntPtr.Zero);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Sets the paint's color using a floating-point color value in the specified color space.</summary>
	/// <param name="color">The color value as an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" />.</param>
	/// <param name="colorspace">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorSpace" /> for interpreting the color.</param>
	/// <remarks />
	public void SetColor (GfxColorF color, GfxColorSpace colorspace)
	{
		SkiaApi.sk_paint_set_color4f (Handle, &color, colorspace?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (colorspace);
		GC.KeepAlive (this);
	}

	/// <summary>Gets or sets the paint's stroke width.</summary>
	/// <value>The stroke width in pixels.</value>
	/// <remarks>This is used whenever the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.Style" /> is <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Stroke" /> or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.StrokeAndFill" />. The value of zero is the special hairline mode. Hairlines always draw with a width of 1 pixel, regardless of the transformation matrix.</remarks>
	public float StrokeWidth {
		get {
			var r = SkiaApi.sk_paint_get_stroke_width (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_stroke_width (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the paint's miter limit.</summary>
	/// <value>The miter limit value.</value>
	/// <remarks>This is used whenever the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.Style" /> is <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Stroke" /> or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxPaintStyle.StrokeAndFill" /> to control the behavior of miter joins when the joins' angle is sharp.</remarks>
	public float StrokeMiter {
		get {
			var r = SkiaApi.sk_paint_get_stroke_miter (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_stroke_miter (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets a value indicating how the start and end of stroked lines and paths are treated.</summary>
	/// <value>One of the enumeration values that specifies how the start and end of stroked lines and paths are treated.</value>
	/// <remarks />
	public GfxStrokeCap StrokeCap {
		get {
			var r = SkiaApi.sk_paint_get_stroke_cap (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_stroke_cap (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the path's join type.</summary>
	/// <value>One of the enumeration values that specifies the join type.</value>
	/// <remarks />
	public GfxStrokeJoin StrokeJoin {
		get {
			var r = SkiaApi.sk_paint_get_stroke_join (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_stroke_join (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the shader to use when painting.</summary>
	/// <value>The shader, or <see langword="null" /> if none is set.</value>
	/// <remarks />
	public GfxShader Shader {
		get {
			var r = GfxShader.GetObject (SkiaApi.sk_paint_get_shader (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_shader (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the mask filter to use when painting.</summary>
	/// <value>The mask filter, or <see langword="null" /> if none is set.</value>
	/// <remarks>Mask filters control the transformations on the alpha channel before primitives are drawn. Examples are blur or emboss.</remarks>
	public GfxMaskFilter MaskFilter {
		get {
			var r = GfxMaskFilter.GetObject (SkiaApi.sk_paint_get_maskfilter (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_maskfilter (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the paint's color filter.</summary>
	/// <value>The color filter applied to source colors before drawing, or <see langword="null" /> if no filter is applied.</value>
	/// <remarks />
	public GfxColorFilter ColorFilter {
		get {
			var r = GfxColorFilter.GetObject (SkiaApi.sk_paint_get_colorfilter (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_colorfilter (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the image filter.</summary>
	/// <value>The image filter, or <see langword="null" /> if none is set.</value>
	/// <remarks />
	public GfxImageFilter ImageFilter {
		get {
			var r = GfxImageFilter.GetObject (SkiaApi.sk_paint_get_imagefilter (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_imagefilter (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the blend mode.</summary>
	/// <value>The blend mode used for combining source and destination colors during drawing operations.</value>
	/// <remarks />
	public GfxBlendMode BlendMode {
		get {
			var r = SkiaApi.sk_paint_get_blendmode (Handle);
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_blendmode (Handle, value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the custom <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBlender" /> for compositing.</summary>
	/// <value>The custom blender, or <see langword="null" /> to use the default <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.BlendMode" />.</value>
	/// <remarks>When set, the blender overrides the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.BlendMode" /> property.</remarks>
	public GfxBlender Blender {
		get {
			var r = GfxBlender.GetObject (SkiaApi.sk_paint_get_blender (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_blender (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	/// <summary>Gets or sets the path effect to use when painting.</summary>
	/// <value>The path effect, or <see langword="null" /> if none is set.</value>
	/// <remarks />
	public GfxPathEffect PathEffect {
		get {
			var r = GfxPathEffect.GetObject (SkiaApi.sk_paint_get_path_effect (Handle));
			GC.KeepAlive (this);
			return r;
		}
		set {
			SkiaApi.sk_paint_set_path_effect (Handle, value == null ? IntPtr.Zero : value.Handle);
			GC.KeepAlive (value);
			GC.KeepAlive (this);
		}
	}

	// FontSpacing

	// FontMetrics

	// Clone

	/// <summary>Creates a copy of the current paint.</summary>
	/// <returns>Returns the copy.</returns>
	/// <remarks>The copy is a shallow copy, all references will still point to the same objects.</remarks>
	public GfxPaint Clone ()
	{
		var r = GetObject (SkiaApi.sk_compatpaint_clone (Handle))!;
		GC.KeepAlive (this);
		return r;
	}

	// MeasureText

	// BreakText

	// GetTextPath

	// GetFillPath

	/// <summary>Creates a new path from the result of applying any and all effects to a source path.</summary>
	/// <param name="src">The source path.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src)
		=> GetFillPath (src, (GfxRect*)null, GfxMatrix.Identity);

	/// <summary>Creates a new path from the result of applying any and all effects to a source path.</summary>
	/// <param name="src">The source path.</param>
	/// <param name="resScale">If &gt; 1, increase precision, else if (0 &lt; res &lt; 1) reduce precision in favor of speed/size.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src, float resScale)
		=> GetFillPath (src, (GfxRect*)null, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Creates a new path from the result of applying any and all effects to a source path with a transformation matrix.</summary>
	/// <param name="src">The source path to transform.</param>
	/// <param name="matrix">The transformation matrix to apply.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src, GfxMatrix matrix)
		=> GetFillPath (src, (GfxRect*)null, matrix);

	/// <summary>Creates a new path from the result of applying any and all effects to a source path.</summary>
	/// <param name="src">The source path.</param>
	/// <param name="cullRect">The limit to be passed to the path effect.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src, GfxRect cullRect)
		=> GetFillPath (src, &cullRect, GfxMatrix.Identity);

	/// <summary>Creates a new path from the result of applying any and all effects to a source path.</summary>
	/// <param name="src">The source path.</param>
	/// <param name="cullRect">The limit to be passed to the path effect.</param>
	/// <param name="resScale">If &gt; 1, increase precision, else if (0 &lt; res &lt; 1) reduce precision in favor of speed/size.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src, GfxRect cullRect, float resScale)
		=> GetFillPath (src, &cullRect, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Creates a new path from the result of applying effects to a source path with culling and transformation.</summary>
	/// <param name="src">The source path to transform.</param>
	/// <param name="cullRect">The culling rectangle to limit the path effect.</param>
	/// <param name="matrix">The transformation matrix to apply.</param>
	/// <returns>Returns the resulting fill path, or <see langword="null" /> if the source path should be drawn with a hairline.</returns>
	/// <remarks />
	public GfxPath GetFillPath (GfxPath src, GfxRect cullRect, GfxMatrix matrix)
		=> GetFillPath (src, &cullRect, matrix);

	private GfxPath GetFillPath (GfxPath src, GfxRect* cullRect, GfxMatrix matrix)
	{
		using var dst = new GfxPathBuilder ();
		if (GetFillPath (src, dst, cullRect, matrix)) {
			return dst.Detach ();
		} else {
			return null;
		}
	}

	/// <summary>Applies any and all effects to a source path, returning the result in the destination.</summary>
	/// <param name="src">The input path.</param>
	/// <param name="dst">The output path.</param>
	/// <returns><see langword="true" /> if the path should be filled, or false if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst)
		=> GetFillPath (src, dst, (GfxRect*)null, GfxMatrix.Identity);

	/// <summary>Applies any and all effects to a source path, returning the result in the destination.</summary>
	/// <param name="src">The input path.</param>
	/// <param name="dst">The output path.</param>
	/// <param name="resScale">If &gt; 1, increase precision, else if (0 &lt; res &lt; 1) reduce precision in favor of speed/size.</param>
	/// <returns><see langword="true" /> if the path should be filled, or false if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst, float resScale)
		=> GetFillPath (src, dst, (GfxRect*)null, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Applies any and all effects to a source path with a transformation matrix, writing the result to the destination.</summary>
	/// <param name="src">The source path to transform.</param>
	/// <param name="dst">The destination path to receive the result.</param>
	/// <param name="matrix">The transformation matrix to apply.</param>
	/// <returns><see langword="true" /> if the path should be filled; <see langword="false" /> if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst, GfxMatrix matrix)
		=> GetFillPath (src, dst, (GfxRect*)null, matrix);

	/// <summary>Applies any and all effects to a source path, returning the result in the destination.</summary>
	/// <param name="src">The source path.</param>
	/// <param name="dst">The output path.</param>
	/// <param name="cullRect">The limit to be passed to the path effect.</param>
	/// <returns><see langword="true" /> if the path should be filled, or false if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst, GfxRect cullRect)
		=> GetFillPath (src, dst, &cullRect, GfxMatrix.Identity);

	/// <summary>Applies any and all effects to a source path, returning the result in the destination.</summary>
	/// <param name="src">The input path.</param>
	/// <param name="dst">The output path.</param>
	/// <param name="cullRect">The destination path may be culled to this rectangle.</param>
	/// <param name="resScale">If &gt; 1, increase precision, else if (0 &lt; res &lt; 1) reduce precision in favor of speed/size.</param>
	/// <returns><see langword="true" /> if the path should be filled, or false if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst, GfxRect cullRect, float resScale)
		=> GetFillPath (src, dst, &cullRect, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Applies any and all effects to a source path with culling and transformation, writing the result to the destination.</summary>
	/// <param name="src">The source path to transform.</param>
	/// <param name="dst">The destination path to receive the result.</param>
	/// <param name="cullRect">The culling rectangle to limit the path effect.</param>
	/// <param name="matrix">The transformation matrix to apply.</param>
	/// <returns><see langword="true" /> if the path should be filled; <see langword="false" /> if it should be drawn with a hairline.</returns>
	/// <remarks />
	[Obsolete ("Use the GfxPathBuilder overload instead.")]
	public bool GetFillPath (GfxPath src, GfxPath dst, GfxRect cullRect, GfxMatrix matrix)
		=> GetFillPath (src, dst, &cullRect, matrix);

	private bool GetFillPath (GfxPath src, GfxPath dst, GfxRect* cullRect, GfxMatrix matrix)
	{
		_ = src ?? throw new ArgumentNullException (nameof (src));
		_ = dst ?? throw new ArgumentNullException (nameof (dst));

		using var builder = new GfxPathBuilder ();
		if (!GetFillPath (src, builder, cullRect, matrix))
			return false;

		dst.ReplaceFromBuilder (builder);
		return true;
	}

	/// <summary>Computes the filled geometry of the source path using this paint's style and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst)
		=> GetFillPath (src, dst, (GfxRect*)null, GfxMatrix.Identity);

	/// <summary>Computes the filled geometry of the source path at the specified resolution scale and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <param name="resScale">The scale factor used to determine resolution-dependent path simplification.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst, float resScale)
		=> GetFillPath (src, dst, (GfxRect*)null, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Computes the filled geometry of the source path after applying a transformation matrix and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <param name="matrix">The transformation matrix to apply before computing the fill.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst, GfxMatrix matrix)
		=> GetFillPath (src, dst, (GfxRect*)null, matrix);

	/// <summary>Computes the filled geometry of the source path within the cull rectangle and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <param name="cullRect">A rectangle used to cull path elements that lie entirely outside its bounds.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst, GfxRect cullRect)
		=> GetFillPath (src, dst, &cullRect, GfxMatrix.Identity);

	/// <summary>Computes the filled geometry of the source path within the cull rectangle at the specified resolution scale, and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <param name="cullRect">A rectangle used to cull path elements that lie entirely outside its bounds.</param>
	/// <param name="resScale">The scale factor used to determine resolution-dependent path simplification.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst, GfxRect cullRect, float resScale)
		=> GetFillPath (src, dst, &cullRect, GfxMatrix.CreateScale (resScale, resScale));

	/// <summary>Computes the filled geometry of the source path within the cull rectangle after applying a transformation matrix, and writes the result to the destination path builder.</summary>
	/// <param name="src">The source path to fill.</param>
	/// <param name="dst">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPathBuilder" /> to which the filled path is written.</param>
	/// <param name="cullRect">A rectangle used to cull path elements that lie entirely outside its bounds.</param>
	/// <param name="matrix">The transformation matrix to apply before computing the fill.</param>
	/// <returns><see langword="true" /> if the fill path was successfully computed; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public bool GetFillPath (GfxPath src, GfxPathBuilder dst, GfxRect cullRect, GfxMatrix matrix)
		=> GetFillPath (src, dst, &cullRect, matrix);

	private bool GetFillPath (GfxPath src, GfxPathBuilder dst, GfxRect* cullRect, GfxMatrix matrix)
	{
		_ = src ?? throw new ArgumentNullException (nameof (src));
		_ = dst ?? throw new ArgumentNullException (nameof (dst));

		var result = SkiaApi.sk_paint_get_fill_path (Handle, src.Handle, dst.Handle, cullRect, &matrix);
		GC.KeepAlive (src);
		GC.KeepAlive (dst);
		GC.KeepAlive (this);
		return result;
	}

	// GetFastBounds

	/// <summary>Attempts to compute a conservative bounding rectangle that contains the result of drawing the supplied bounds with this paint.</summary>
	/// <param name="bounds">The original bounds of the geometry to be drawn, before any paint effects are considered.</param>
	/// <param name="fastBounds">When this method returns, contains a conservative bounding rectangle that includes any stroke width, mask filter, image filter, or other effects on this paint applied to <paramref name="bounds" />; otherwise, <see cref="F:CodeBrix.GraphicsCore.Skia.GfxRect.Empty" /> if the bounds cannot be computed. This parameter is treated as uninitialized.</param>
	/// <returns><see langword="true" /> if a conservative bounding rectangle could be computed and was written to <paramref name="fastBounds" />; otherwise, <see langword="false" />.</returns>
	/// <remarks><para>The returned bounds are conservative: they may be larger than the actual affected pixels, but they are guaranteed to enclose them. This is useful for quickly culling draws that fall outside a clip without performing the full draw.</para></remarks>
	public bool GetFastBounds (GfxRect bounds, out GfxRect fastBounds)
	{
		if (!SkiaApi.sk_paint_can_compute_fast_bounds (Handle)) {
			GC.KeepAlive (this);
			fastBounds = GfxRect.Empty;
			return false;
		}

		fixed (GfxRect* storage = &fastBounds) {
			SkiaApi.sk_paint_compute_fast_bounds (Handle, &bounds, storage);
		}
		GC.KeepAlive (this);
		return true;
	}

	// CountGlyphs

	// GetGlyphs

	// ContainsGlyphs

	// GetGlyphPositions

	// GetGlyphOffsets

	// GetGlyphWidths

	// GetTextIntercepts

	// GetTextIntercepts (GfxTextBlob)

	// GetPositionedTextIntercepts

	// GetHorizontalTextIntercepts

	// Font

	[Obsolete ($"Use {nameof (GfxFont)} instead.", error: true)]
	private GfxFont GetFont () =>
		font ??= OwnedBy (GfxFont.GetObject (SkiaApi.sk_compatpaint_get_font (Handle), false), this);

	// Internal compat-paint bypass helpers used by the non-obsolete public APIs
	// in GfxCanvas (DrawImage/DrawAtlas/DrawText) and CodeBrix.GraphicsCore.HarfBuzz (SkiaSharp.HarfBuzz) that
	// still respect the legacy paint.FilterQuality / paint.TextAlign /
	// paint.TextEncoding / paint.GetFont state. These mirror the obsolete
	// properties but avoid the CS0619 compile error and ref-assembly stripping
	// when called from a non-obsolete context. Used by CodeBrix.GraphicsCore.HarfBuzz (same assembly; SkiaSharp exposed them
	// via InternalsVisibleTo). Remove together with SkCompatPaint in Phase 2
	// of #3732.
	[Obsolete ("Use GfxFont directly instead.")]
	internal GfxTextAlign GetLegacyTextAlign () =>
		SkiaApi.sk_compatpaint_get_text_align (Handle);

	[Obsolete ("Use GfxFont directly instead.")]
	internal GfxTextEncoding GetLegacyTextEncoding () =>
		SkiaApi.sk_compatpaint_get_text_encoding (Handle);

	[Obsolete ("Use GfxFont directly instead.")]
	internal GfxFont GetLegacyFont () =>
		GetFont ();

	[Obsolete ("Use GfxSamplingOptions directly instead.")]
	internal GfxSamplingOptions GetLegacyFilterQualitySampling ()
	{
		var quality = SkiaApi.sk_compatpaint_get_filter_quality (Handle);
		return quality switch {
			0 => new GfxSamplingOptions (GfxFilterMode.Nearest, GfxMipmapMode.None),
			1 => new GfxSamplingOptions (GfxFilterMode.Linear, GfxMipmapMode.None),
			2 => new GfxSamplingOptions (GfxFilterMode.Linear, GfxMipmapMode.Linear),
			3 => new GfxSamplingOptions (GfxCubicResampler.Mitchell),
			_ => throw new ArgumentOutOfRangeException (nameof (quality), $"Unknown filter quality: '{quality}'"),
		};
	}

	//

	internal static GfxPaint GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxPaint (handle, true);
}
