using System;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Shaders specify the source color(s) for what is being drawn in the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaint" />.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// Shaders specify the source colors for what is being drawn. If a paint has no
/// shader, then the paint's color is used. If the paint has a shader, then the
/// shader's colors are used instead, but they are modulated by the paint's alpha.
///
/// This makes it easy to create a shader once (for example, bitmap tiling or
/// gradient) and then change its transparency without having to modify the
/// original shader, only the paint's alpha needs to be modified.
///
/// Shaders are created by calling one of the static "Create" methods.
///
/// ## Examples
///
/// ### Linear Gradient Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var colors = new GfxColor[] {
///         new GfxColor(0, 0, 255),
///         new GfxColor(0, 255, 0)
///     };
///     var shader = GfxShader.CreateLinearGradient(
///         new GfxPoint(0, 0),
///         new GfxPoint(255, 255),
///         colors,
///         null,
///         GfxShaderTileMode.Clamp);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Linear Gradient](~/images/linear.png "Linear Gradient")
///
/// ### Radial Gradient Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var colors = new GfxColor[] {
///         new GfxColor(0, 0, 255),
///         new GfxColor(0, 255, 0)
///     };
///     var shader = GfxShader.CreateRadialGradient(
///         new GfxPoint(128, 128),
///         180,
///         colors,
///         null,
///         GfxShaderTileMode.Clamp);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Radial Gradient](~/images/radial.png "Radial Gradient")
///
/// ### Two-point Conical Gradient Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var colors = new GfxColor[] {
///         new GfxColor(0, 0, 255),
///         new GfxColor(0, 255, 0)
///     };
///     var shader = GfxShader.CreateTwoPointConicalGradient(
///         new GfxPoint(128, 128),
///         128,
///         new GfxPoint(128, 16),
///         16,
///         colors,
///         null,
///         GfxShaderTileMode.Clamp);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Two-point Conical Gradient](~/images/twopoint.png "Two-point Conical Gradient")
///
/// ### Sweep Gradient Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var colors = new GfxColor[] {
///         new GfxColor(0, 255, 255),
///         new GfxColor(255, 0, 255),
///         new GfxColor(255, 255, 0),
///         new GfxColor(0, 255, 255)
///     };
///     var shader = GfxShader.CreateSweepGradient(
///         new GfxPoint(128, 128),
///         colors,
///         null);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Sweep Gradient](~/images/sweep.png "Sweep Gradient")
///
/// ### Fractal Perlin Noise Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var shader = GfxShader.CreatePerlinNoiseFractalNoise(0.5f, 0.5f, 4, 0);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Fractal Perlin Noise](~/images/fractal-perlin-noise.png "Fractal Perlin Noise")
///
/// ### Perlin Noise Turbulence Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the shader
///     var shader = GfxShader.CreatePerlinNoiseTurbulence(0.05f, 0.05f, 4, 0);
///
///     // use the shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Fractal Perlin Noise](~/images/perlin-noise-turbulence.png "Fractal Perlin Noise")
///
/// ### Compose Shader Example
///
/// ```csharp
/// var info = new GfxImageInfo(256, 256);
/// using (var surface = GfxSurface.Create(info)) {
///     GfxCanvas canvas = surface.Canvas;
///
///     canvas.Clear(GfxColors.White);
///
///     // create the first shader
///     var colors = new GfxColor[] {
///         new GfxColor(0, 255, 255),
///         new GfxColor(255, 0, 255),
///         new GfxColor(255, 255, 0),
///         new GfxColor(0, 255, 255)
///     };
///     var sweep = GfxShader.CreateSweepGradient(new GfxPoint(128, 128), colors, null);
///
///     // create the second shader
///     var turbulence = GfxShader.CreatePerlinNoiseTurbulence(0.05f, 0.05f, 4, 0);
///
///     // create the compose shader
///     var shader = GfxShader.CreateCompose(sweep, turbulence, GfxBlendMode.SrcOver);
///
///     // use the compose shader
///     var paint = new GfxPaint {
///         Shader = shader
///     };
///     canvas.DrawPaint(paint);
/// }
/// ```
///
/// The example above produces the following:
///
/// ![Compose Shader](~/images/compose.png "Compose Shader")
/// ]]></format></remarks>
public unsafe class GfxShader : GfxObject, IGfxReferenceCounted
{
	internal GfxShader (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	// WithColorFilter

	/// <summary>Returns a new shader that produces the same colors as this shader but with the specified color filter applied.</summary>
	/// <param name="filter">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorFilter" /> to apply to this shader's output.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public GfxShader WithColorFilter (GfxColorFilter filter)
	{
		if (filter == null)
			throw new ArgumentNullException (nameof (filter));

		var shader = GetObject (SkiaApi.sk_shader_with_color_filter (Handle, filter.Handle));
		GC.KeepAlive (filter);
		GC.KeepAlive (this);
		return shader;
	}

	// WithLocalMatrix

	/// <summary>Returns a new shader that produces the same colors as this shader but with the specified transformation matrix applied.</summary>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public GfxShader WithLocalMatrix (GfxMatrix localMatrix)
	{
		var shader = GetObject (SkiaApi.sk_shader_with_local_matrix (Handle, &localMatrix));
		GC.KeepAlive (this);
		return shader;
	}

	// CreateEmpty

	/// <summary>Creates a new "empty" shader that will not draw anything.</summary>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreateEmpty () =>
		GetObject (SkiaApi.sk_shader_new_empty ());

	// CreateColor

	/// <summary>Creates a new shader that just draws the specified color.</summary>
	/// <param name="color">The color to paint.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreateColor (GfxColor color) =>
		GetObject (SkiaApi.sk_shader_new_color ((uint)color));

	/// <summary>Creates a new shader that just draws the specified color.</summary>
	/// <param name="color">The color to paint.</param>
	/// <param name="colorspace">The colorspace to use.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateColor (GfxColorF color, GfxColorSpace colorspace)
	{
		if (colorspace == null)
			throw new ArgumentNullException (nameof (colorspace));

		var shader = GetObject (SkiaApi.sk_shader_new_color4f (&color, colorspace.Handle));
		GC.KeepAlive (colorspace);
		return shader;
	}

	// CreateBitmap

	/// <summary>Creates a new shader that will draw with the specified bitmap.</summary>
	/// <param name="src">The bitmap to use inside the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// If the bitmap cannot be used (has no pixels, or its dimensions exceed
	/// implementation limits) then an empty shader may be returned. If the source
	/// bitmap's color type is <xref:CodeBrix.GraphicsCore.Skia.GfxColorType.Alpha8> then that mask will
	/// be colorized using the color on the paint.
	/// ]]></format></remarks>
	public static GfxShader CreateBitmap (GfxBitmap src) =>
		CreateBitmap (src, GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp);

	/// <summary>Creates a new shader that will draw with the specified bitmap.</summary>
	/// <param name="src">The bitmap to use inside the shader.</param>
	/// <param name="tmx">The tiling mode to use when sampling the bitmap in the x-direction.</param>
	/// <param name="tmy">The tiling mode to use when sampling the bitmap in the y-direction.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// If the bitmap cannot be used (has no pixels, or its dimensions exceed
	/// implementation limits) then an empty shader may be returned. If the source
	/// bitmap's color type is <xref:CodeBrix.GraphicsCore.Skia.GfxColorType.Alpha8> then that mask will
	/// be colorized using the color on the paint.
	/// ]]></format></remarks>
	public static GfxShader CreateBitmap (GfxBitmap src, GfxShaderTileMode tmx, GfxShaderTileMode tmy)
	{
		if (src == null)
			throw new ArgumentNullException (nameof (src));

		return src.ToShader (tmx, tmy);
	}

	/// <summary>Creates a new shader that will draw with the specified bitmap.</summary>
	/// <param name="src">The bitmap to use inside the shader.</param>
	/// <param name="tmx">The tiling mode to use when sampling the bitmap in the x-direction.</param>
	/// <param name="tmy">The tiling mode to use when sampling the bitmap in the y-direction.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted. The shader of a bitmap without pixels is empty.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// If the bitmap cannot be used (has no pixels, or its dimensions exceed
	/// implementation limits) then an empty shader may be returned. If the source
	/// bitmap's color type is <xref:CodeBrix.GraphicsCore.Skia.GfxColorType.Alpha8> then that mask will
	/// be colorized using the color on the paint.
	/// ]]></format></remarks>
	public static GfxShader CreateBitmap (GfxBitmap src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix)
	{
		if (src == null)
			throw new ArgumentNullException (nameof (src));

		return src.ToShader (tmx, tmy, localMatrix);
	}

	// CreateImage

	/// <summary>Creates a new shader that draws an image.</summary>
	/// <param name="src">The source image to use for the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreateImage (GfxImage src) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader ();

	/// <summary>Creates a new shader that draws an image with specified tile modes.</summary>
	/// <param name="src">The source image to use for the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreateImage (GfxImage src, GfxShaderTileMode tmx, GfxShaderTileMode tmy) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy);

	/// <summary>Creates a new shader that draws an image with specified tile modes and sampling options.</summary>
	/// <param name="src">The source image to use for the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="sampling">The sampling options to use when sampling the image.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> when a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public static GfxShader CreateImage (GfxImage src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions sampling) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, sampling);

	/// <summary>Creates a new shader that draws an image with specified tile modes and transformation matrix.</summary>
	/// <param name="src">The source image to use for the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreateImage (GfxImage src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, localMatrix);

	/// <summary>Creates a new shader that draws an image with specified tile modes, sampling options, and transformation matrix.</summary>
	/// <param name="src">The source image to use for the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="sampling">The sampling options to use when sampling the image.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> when a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public static GfxShader CreateImage (GfxImage src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions sampling, GfxMatrix localMatrix) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, sampling, localMatrix);

	// CreatePicture

	/// <summary>Creates a new shader that will draw with the specified picture.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreatePicture (GfxPicture src) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader ();

	/// <summary>Creates a new shader that will draw with the specified picture.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tiling mode to use when sampling the picture in the x-direction.</param>
	/// <param name="tmy">The tiling mode to use when sampling the picture in the y-direction.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy);

	/// <summary>Creates a new shader that will draw with the specified picture and filter mode.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="filterMode">The filter mode to use when sampling the picture.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, filterMode);

	/// <summary>Creates a new shader that will draw with the specified picture.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tiling mode to use when sampling the picture in the x-direction.</param>
	/// <param name="tmy">The tiling mode to use when sampling the picture in the y-direction.</param>
	/// <param name="tile">The tile rectangle in picture coordinates.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The tile rectangle represents the subset (or superset) of the picture used when building a tile. It is not affected by
	/// the local matrix and does not imply scaling (only translation and cropping).
	/// ]]></format></remarks>
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxRect tile) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, tile);

	/// <summary>Creates a new shader that will draw with the specified picture, filter mode, and tile rectangle.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="filterMode">The filter mode to use when sampling the picture.</param>
	/// <param name="tile">The tile rectangle in picture coordinates.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode, GfxRect tile) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, filterMode, tile);

	/// <summary>Creates a new shader that will draw with the specified picture.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tiling mode to use when sampling the picture in the x-direction.</param>
	/// <param name="tmy">The tiling mode to use when sampling the picture in the y-direction.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <param name="tile">The tile rectangle in picture coordinates.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted. The shader of a picture or a tile without a size is empty.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// The tile rectangle represents the subset (or superset) of the picture used when building a tile. It is not affected by
	/// the local matrix and does not imply scaling (only translation and cropping).
	/// ]]></format></remarks>
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix, GfxRect tile) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, localMatrix, tile);

	/// <summary>Creates a new shader that will draw with the specified picture, filter mode, transformation matrix, and tile rectangle.</summary>
	/// <param name="src">The picture to use inside the shader.</param>
	/// <param name="tmx">The tile mode in the X direction.</param>
	/// <param name="tmy">The tile mode in the Y direction.</param>
	/// <param name="filterMode">The filter mode to use when sampling the picture.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <param name="tile">The tile rectangle in picture coordinates.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted. The shader of a picture or a tile without a size is empty.</returns>
	/// <remarks />
	public static GfxShader CreatePicture (GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode, GfxMatrix localMatrix, GfxRect tile) =>
		(src ?? throw new ArgumentNullException (nameof (src))).ToShader (tmx, tmy, filterMode, localMatrix, tile);

	// CreateLinearGradient

	/// <summary>Creates a shader that generates a linear gradient between the two specified points.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColor[] colors, GfxShaderTileMode mode) =>
		CreateLinearGradient (start, end, colors, null, mode);

	/// <summary>Creates a shader that generates a linear gradient between the two specified points.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		var points = stackalloc GfxPoint[] { start, end };
		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_linear_gradient (points, (uint*)c, cp, colors.Length, mode, null));
		}
	}

	/// <summary>Creates a shader that generates a linear gradient between the two specified points.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		var points = stackalloc GfxPoint[] { start, end };
		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_linear_gradient (points, (uint*)c, cp, colors.Length, mode, &localMatrix));
		}
	}

	/// <summary>Creates a shader that generates a linear gradient between the two specified points in a specified color space.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColorF[] colors, GfxColorSpace colorspace, GfxShaderTileMode mode) =>
		CreateLinearGradient (start, end, colors, colorspace, null, mode);

	/// <summary>Creates a shader that generates a linear gradient between the two specified points in a specified color space.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		var points = stackalloc GfxPoint[] { start, end };
		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_linear_gradient_color4f (points, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, null));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	/// <summary>Creates a shader that generates a linear gradient between the two specified points in a specified color space.</summary>
	/// <param name="start">The start point for the gradient.</param>
	/// <param name="end">The end point for the gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLinearGradient (GfxPoint start, GfxPoint end, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		var points = stackalloc GfxPoint[] { start, end };
		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_linear_gradient_color4f (points, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, &localMatrix));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	// CreateRadialGradient

	/// <summary>Creates a shader that generates a radial gradient given the center and radius.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array colors to be distributed between the center and edge of the circle.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColor[] colors, GfxShaderTileMode mode) =>
		CreateRadialGradient (center, radius, colors, null, mode);

	/// <summary>Creates a shader that generates a radial gradient given the center and radius.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array colors to be distributed between the center and edge of the circle.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_radial_gradient (&center, radius, (uint*)c, cp, colors.Length, mode, null));
		}
	}

	/// <summary>Creates a shader that generates a radial gradient given the center and radius.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array colors to be distributed between the center and edge of the circle.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_radial_gradient (&center, radius, (uint*)c, cp, colors.Length, mode, &localMatrix));
		}
	}

	/// <summary>Creates a shader that generates a radial gradient in a specified color space.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the center and edge of the circle.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColorF[] colors, GfxColorSpace colorspace, GfxShaderTileMode mode) =>
		CreateRadialGradient (center, radius, colors, colorspace, null, mode);

	/// <summary>Creates a shader that generates a radial gradient in a specified color space.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the center and edge of the circle.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_radial_gradient_color4f (&center, radius, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, null));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	/// <summary>Creates a shader that generates a radial gradient in a specified color space.</summary>
	/// <param name="center">The center of the circle for this gradient.</param>
	/// <param name="radius">The positive radius of the circle for this gradient.</param>
	/// <param name="colors">The array of colors to be distributed between the center and edge of the circle.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateRadialGradient (GfxPoint center, float radius, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_radial_gradient_color4f (&center, radius, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, &localMatrix));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	// CreateSweepGradient

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors) =>
		CreateSweepGradient (center, colors, null, GfxShaderTileMode.Clamp, 0, 360);

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors, float[] colorPos) =>
		CreateSweepGradient (center, colors, colorPos, GfxShaderTileMode.Clamp, 0, 360);

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors, float[] colorPos, GfxMatrix localMatrix) =>
		CreateSweepGradient (center, colors, colorPos, GfxShaderTileMode.Clamp, 0, 360, localMatrix);

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors, GfxShaderTileMode tileMode, float startAngle, float endAngle) =>
		CreateSweepGradient (center, colors, null, tileMode, startAngle, endAngle);

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors, float[] colorPos, GfxShaderTileMode tileMode, float startAngle, float endAngle)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_sweep_gradient (&center, (uint*)c, cp, colors.Length, tileMode, startAngle, endAngle, null));
		}
	}

	/// <summary>Creates a shader that generates a sweep gradient given a center.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array colors to be distributed around the center.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColor[] colors, float[] colorPos, GfxShaderTileMode tileMode, float startAngle, float endAngle, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_sweep_gradient (&center, (uint*)c, cp, colors.Length, tileMode, startAngle, endAngle, &localMatrix));
		}
	}

	/// <summary>Creates a shader that generates a sweep gradient in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace) =>
		CreateSweepGradient (center, colors, colorspace, null, GfxShaderTileMode.Clamp, 0, 360);

	/// <summary>Creates a shader that generates a sweep gradient in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos) =>
		CreateSweepGradient (center, colors, colorspace, colorPos, GfxShaderTileMode.Clamp, 0, 360);

	/// <summary>Creates a shader that generates a sweep gradient in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxMatrix localMatrix) =>
		CreateSweepGradient (center, colors, colorspace, colorPos, GfxShaderTileMode.Clamp, 0, 360, localMatrix);

	/// <summary>Creates a shader that generates a sweep gradient with angular range in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace, GfxShaderTileMode tileMode, float startAngle, float endAngle) =>
		CreateSweepGradient (center, colors, colorspace, null, tileMode, startAngle, endAngle);

	/// <summary>Creates a shader that generates a sweep gradient with angular range in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode tileMode, float startAngle, float endAngle)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_sweep_gradient_color4f (&center, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, tileMode, startAngle, endAngle, null));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	/// <summary>Creates a shader that generates a sweep gradient with angular range in a specified color space.</summary>
	/// <param name="center">The coordinates of the center of the sweep.</param>
	/// <param name="colors">The array of colors to be distributed around the center.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="tileMode">The tiling mode.</param>
	/// <param name="startAngle">The start of the angular range.</param>
	/// <param name="endAngle">The end of the angular range.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateSweepGradient (GfxPoint center, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode tileMode, float startAngle, float endAngle, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_sweep_gradient_color4f (&center, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, tileMode, startAngle, endAngle, &localMatrix));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	// CreateTwoPointConicalGradient

	/// <summary>Creates a shader that generates a conical gradient given two circles.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColor[] colors, GfxShaderTileMode mode) =>
		CreateTwoPointConicalGradient (start, startRadius, end, endRadius, colors, null, mode);

	/// <summary>Creates a shader that generates a conical gradient given two circles.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_two_point_conical_gradient (&start, startRadius, &end, endRadius, (uint*)c, cp, colors.Length, mode, null));
		}
	}

	/// <summary>Creates a shader that generates a conical gradient given two circles.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array colors to be distributed between the two points.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColor[] colors, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColor* c = colors)
		fixed (float* cp = colorPos) {
			return GetObject (SkiaApi.sk_shader_new_two_point_conical_gradient (&start, startRadius, &end, endRadius, (uint*)c, cp, colors.Length, mode, &localMatrix));
		}
	}

	/// <summary>Creates a shader that generates a conical gradient in a specified color space.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColorF[] colors, GfxColorSpace colorspace, GfxShaderTileMode mode) =>
		CreateTwoPointConicalGradient (start, startRadius, end, endRadius, colors, colorspace, null, mode);

	/// <summary>Creates a shader that generates a conical gradient in a specified color space.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_two_point_conical_gradient_color4f (&start, startRadius, &end, endRadius, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, null));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	/// <summary>Creates a shader that generates a conical gradient in a specified color space.</summary>
	/// <param name="start">The coordinates for the starting point.</param>
	/// <param name="startRadius">The radius at the starting point.</param>
	/// <param name="end">The coordinates for the end point.</param>
	/// <param name="endRadius">The radius at the end point.</param>
	/// <param name="colors">The array of colors to be distributed between the two points.</param>
	/// <param name="colorspace">The color space for the gradient colors.</param>
	/// <param name="colorPos">The positions (in the range of 0..1) of each corresponding color, or <see langword="null" /> to evenly distribute the colors.</param>
	/// <param name="mode">The tiling mode.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateTwoPointConicalGradient (GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColorF[] colors, GfxColorSpace colorspace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
	{
		if (colors == null)
			throw new ArgumentNullException (nameof (colors));
		if (colorPos != null && colors.Length != colorPos.Length)
			throw new ArgumentException ("The number of colors must match the number of color positions.");

		fixed (GfxColorF* c = colors)
		fixed (float* cp = colorPos) {
			var shader = GetObject (SkiaApi.sk_shader_new_two_point_conical_gradient_color4f (&start, startRadius, &end, endRadius, c, colorspace?.Handle ?? IntPtr.Zero, cp, colors.Length, mode, &localMatrix));
			GC.KeepAlive (colorspace);
			return shader;
		}
	}

	// CreatePerlinNoiseFractalNoise

	/// <summary>Creates a new shader that draws Perlin fractal noise.</summary>
	/// <param name="baseFrequencyX">The frequency in the x-direction in the range of 0..1.</param>
	/// <param name="baseFrequencyY">The frequency in the y-direction in the range of 0..1.</param>
	/// <param name="numOctaves">The number of octaves, usually fairly small.</param>
	/// <param name="seed">The randomization seed.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseFractalNoise (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed) =>
		GetObject (SkiaApi.sk_shader_new_perlin_noise_fractal_noise (baseFrequencyX, baseFrequencyY, numOctaves, seed, null));

	/// <summary>Creates a new shader that draws Perlin fractal noise.</summary>
	/// <param name="baseFrequencyX">The frequency in the x-direction in the range of 0..1.</param>
	/// <param name="baseFrequencyY">The frequency in the y-direction in the range of 0..1.</param>
	/// <param name="numOctaves">The number of octaves, usually fairly small.</param>
	/// <param name="seed">The randomization seed.</param>
	/// <param name="tileSize">The tile size used to modify the frequencies so that the noise will be tileable for the given size.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseFractalNoise (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxPointI tileSize) =>
		CreatePerlinNoiseFractalNoise (baseFrequencyX, baseFrequencyY, numOctaves, seed, (GfxSizeI)tileSize);

	/// <summary>Creates a new shader that produces fractal Perlin noise with a specified tile size.</summary>
	/// <param name="baseFrequencyX">The base frequency in the X direction.</param>
	/// <param name="baseFrequencyY">The base frequency in the Y direction.</param>
	/// <param name="numOctaves">The number of octaves, usually a value between 1 and 10.</param>
	/// <param name="seed">The seed value used to initialize the random number generator.</param>
	/// <param name="tileSize">The tile size used to modify the frequencies for tiling.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseFractalNoise (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxSizeI tileSize) =>
		GetObject (SkiaApi.sk_shader_new_perlin_noise_fractal_noise (baseFrequencyX, baseFrequencyY, numOctaves, seed, &tileSize));

	// CreatePerlinNoiseTurbulence

	/// <summary>Creates a new shader that draws Perlin turbulence noise.</summary>
	/// <param name="baseFrequencyX">The frequency in the x-direction in the range of 0..1.</param>
	/// <param name="baseFrequencyY">The frequency in the y-direction in the range of 0..1.</param>
	/// <param name="numOctaves">The number of octaves, usually fairly small.</param>
	/// <param name="seed">The randomization seed.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseTurbulence (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed) =>
		GetObject (SkiaApi.sk_shader_new_perlin_noise_turbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed, null));

	/// <summary>Creates a new shader that draws Perlin turbulence noise.</summary>
	/// <param name="baseFrequencyX">The frequency in the x-direction in the range of 0..1.</param>
	/// <param name="baseFrequencyY">The frequency in the y-direction in the range of 0..1.</param>
	/// <param name="numOctaves">The number of octaves, usually fairly small.</param>
	/// <param name="seed">The randomization seed.</param>
	/// <param name="tileSize">The tile size used to modify the frequencies so that the noise will be tileable for the given size.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseTurbulence (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxPointI tileSize) =>
		CreatePerlinNoiseTurbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed, (GfxSizeI)tileSize);

	/// <summary>Creates a new shader that produces Perlin noise turbulence with a specified tile size.</summary>
	/// <param name="baseFrequencyX">The base frequency in the X direction.</param>
	/// <param name="baseFrequencyY">The base frequency in the Y direction.</param>
	/// <param name="numOctaves">The number of octaves, usually a value between 1 and 10.</param>
	/// <param name="seed">The seed value used to initialize the random number generator.</param>
	/// <param name="tileSize">The tile size used to modify the frequencies for tiling.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreatePerlinNoiseTurbulence (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxSizeI tileSize) =>
		GetObject (SkiaApi.sk_shader_new_perlin_noise_turbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed, &tileSize));

	// CreateCompose

	/// <summary>Create a new compose shader, which combines two shaders by the <see cref="F:CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcOver" /> blend mode.</summary>
	/// <param name="shaderA">The colors from this shader are seen as the destination by the blend mode.</param>
	/// <param name="shaderB">The colors from this shader are seen as the source by the blend mode.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreateCompose (GfxShader shaderA, GfxShader shaderB) =>
		CreateCompose (shaderA, shaderB, GfxBlendMode.SrcOver);

	/// <summary>Create a new compose shader, which combines two shaders by a blend mode.</summary>
	/// <param name="shaderA">The colors from this shader are seen as the destination by the blend mode.</param>
	/// <param name="shaderB">The colors from this shader are seen as the source by the blend mode.</param>
	/// <param name="mode">The blend mode that combines the two shaders.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreateCompose (GfxShader shaderA, GfxShader shaderB, GfxBlendMode mode)
	{
		if (shaderA == null)
			throw new ArgumentNullException (nameof (shaderA));
		if (shaderB == null)
			throw new ArgumentNullException (nameof (shaderB));

		var shader = GetObject (SkiaApi.sk_shader_new_blend (mode, shaderA.Handle, shaderB.Handle));
		GC.KeepAlive (shaderA);
		GC.KeepAlive (shaderB);
		return shader;
	}

	// CreateBlend

	/// <summary>Creates a new shader that blends two shaders together using a blend mode.</summary>
	/// <param name="mode">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBlendMode" /> to use for combining the shaders.</param>
	/// <param name="shaderA">The first shader to blend.</param>
	/// <param name="shaderB">The second shader to blend.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreateBlend (GfxBlendMode mode, GfxShader shaderA, GfxShader shaderB)
	{
		_ = shaderA ?? throw new ArgumentNullException (nameof (shaderA));
		_ = shaderB ?? throw new ArgumentNullException (nameof (shaderB));
		var shader = GetObject (SkiaApi.sk_shader_new_blend (mode, shaderA.Handle, shaderB.Handle));
		GC.KeepAlive (shaderA);
		GC.KeepAlive (shaderB);
		return shader;
	}

	/// <summary>Creates a new shader that blends two shaders together using a custom blender.</summary>
	/// <param name="blender">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBlender" /> to use for combining the shaders.</param>
	/// <param name="shaderA">The first shader to blend.</param>
	/// <param name="shaderB">The second shader to blend.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />.</returns>
	/// <remarks />
	public static GfxShader CreateBlend (GfxBlender blender, GfxShader shaderA, GfxShader shaderB)
	{
		_ = shaderA ?? throw new ArgumentNullException (nameof (shaderA));
		_ = shaderB ?? throw new ArgumentNullException (nameof (shaderB));
		_ = blender ?? throw new ArgumentNullException (nameof (blender));
		var shader = GetObject (SkiaApi.sk_shader_new_blender (blender.Handle, shaderA.Handle, shaderB.Handle));
		GC.KeepAlive (blender);
		GC.KeepAlive (shaderA);
		GC.KeepAlive (shaderB);
		return shader;
	}

	// CreateColorFilter

	/// <summary>Creates a new shader that produces the same colors as invoking this shader and then applying the color filter.</summary>
	/// <param name="shader">The shader to apply.</param>
	/// <param name="filter">The color filter to apply.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or an empty shader on error. Never returns <see langword="null" />.</returns>
	/// <remarks />
	public static GfxShader CreateColorFilter (GfxShader shader, GfxColorFilter filter)
	{
		if (shader == null)
			throw new ArgumentNullException (nameof (shader));
		if (filter == null)
			throw new ArgumentNullException (nameof (filter));

		return shader.WithColorFilter (filter);
	}

	// CreateLocalMatrix

	/// <summary>Creates a shader that first applies the specified matrix and then applies the shader.</summary>
	/// <param name="shader">The shader to apply.</param>
	/// <param name="localMatrix">The matrix to apply before applying the shader.</param>
	/// <returns>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxShader" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxShader CreateLocalMatrix (GfxShader shader, GfxMatrix localMatrix)
	{
		if (shader == null)
			throw new ArgumentNullException (nameof (shader));

		return shader.WithLocalMatrix (localMatrix);
	}

	internal static GfxShader GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxShader (h, o));
}
