#nullable enable
using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Image filters for use with the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPaint.ImageFilter" /> property of a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaint" />.</summary>
/// <remarks />
public unsafe class GfxImageFilter : GfxObject, IGfxReferenceCounted
{
	internal GfxImageFilter (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	// CreateMatrix

	/// <summary>Creates an image filter that applies a transformation matrix.</summary>
	/// <param name="matrix">The transformation matrix.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrix (in GfxMatrix matrix) =>
		CreateMatrix (matrix, GfxSamplingOptions.Default, null);

	/// <summary>Creates an image filter that applies a transformation matrix.</summary>
	/// <param name="matrix">The transformation matrix.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrix (in GfxMatrix matrix, GfxSamplingOptions sampling) =>
		CreateMatrix (matrix, sampling, null);

	/// <summary>Creates an image filter that applies a transformation matrix.</summary>
	/// <param name="matrix">The transformation matrix.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrix (in GfxMatrix matrix, GfxSamplingOptions sampling, GfxImageFilter? input)
	{
		fixed (GfxMatrix* m = &matrix) {
			var filter = GetObject (SkiaApi.sk_imagefilter_new_matrix_transform (m, &sampling, input?.Handle ?? IntPtr.Zero));
			GC.KeepAlive (input);
			return filter;
		}
	}

	// CreateBlur

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY) =>
		CreateBlur (sigmaX, sigmaY, GfxShaderTileMode.Decal, null, null);

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxImageFilter? input) =>
		CreateBlur (sigmaX, sigmaY, GfxShaderTileMode.Decal, input, null);

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxImageFilter? input, GfxRect cropRect) =>
		CreateBlur (sigmaX, sigmaY, GfxShaderTileMode.Decal, input, &cropRect);

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxShaderTileMode tileMode) =>
		CreateBlur (sigmaX, sigmaY, tileMode, null, null);

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxShaderTileMode tileMode, GfxImageFilter? input) =>
		CreateBlur (sigmaX, sigmaY, tileMode, input, null);

	/// <summary>Creates an image filter that applies a Gaussian blur.</summary>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxShaderTileMode tileMode, GfxImageFilter? input, GfxRect cropRect) =>
		CreateBlur (sigmaX, sigmaY, tileMode, input, &cropRect);

	private static GfxImageFilter CreateBlur (float sigmaX, float sigmaY, GfxShaderTileMode tileMode, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_blur (sigmaX, sigmaY, tileMode, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateColorFilter

	/// <summary>Creates an image filter that applies a color filter.</summary>
	/// <param name="cf">The color filter to apply.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateColorFilter (GfxColorFilter cf) =>
		CreateColorFilter (cf, null, null);

	/// <summary>Creates an image filter that applies a color filter.</summary>
	/// <param name="cf">The color filter to apply.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateColorFilter (GfxColorFilter cf, GfxImageFilter? input) =>
		CreateColorFilter (cf, input, null);

	/// <summary>Creates an image filter that applies a color filter.</summary>
	/// <param name="cf">The color filter to apply.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateColorFilter (GfxColorFilter cf, GfxImageFilter? input, GfxRect cropRect) =>
		CreateColorFilter (cf, input, &cropRect);

	private static GfxImageFilter CreateColorFilter (GfxColorFilter cf, GfxImageFilter? input, GfxRect* cropRect)
	{
		_ = cf ?? throw new ArgumentNullException (nameof (cf));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_color_filter (cf.Handle, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (cf);
		GC.KeepAlive (input);
		return filter;
	}

	// CreateCompose

	/// <summary>Creates an image filter, whose effect is to first apply the inner filter and then apply the outer filter to the result of the inner.</summary>
	/// <param name="outer">The outer (second) filter to apply.</param>
	/// <param name="inner">The inner (first) filter to apply.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateCompose (GfxImageFilter outer, GfxImageFilter inner)
	{
		_ = outer ?? throw new ArgumentNullException (nameof (outer));
		_ = inner ?? throw new ArgumentNullException (nameof (inner));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_compose (outer.Handle, inner.Handle));
		GC.KeepAlive (outer);
		GC.KeepAlive (inner);
		return filter;
	}

	// CreateCrop

	/// <summary>Creates an image filter that restricts the source to the specified rectangle, treating pixels outside the rectangle as transparent.</summary>
	/// <param name="rect">The crop rectangle, in the local coordinate space of the filter.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks><para>This overload is equivalent to calling <see cref="M:CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateCrop(CodeBrix.GraphicsCore.Skia.GfxRect,CodeBrix.GraphicsCore.Skia.GfxShaderTileMode)" /> with <see cref="F:CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Decal" />.</para></remarks>
	public static GfxImageFilter CreateCrop (GfxRect rect) =>
		CreateCrop (rect, GfxShaderTileMode.Decal, null);

	/// <summary>Creates an image filter that restricts the source to the specified rectangle, using the supplied tile mode for pixels that fall outside it.</summary>
	/// <param name="rect">The crop rectangle, in the local coordinate space of the filter.</param>
	/// <param name="tileMode">The tile mode that determines how pixels outside <paramref name="rect" /> are produced.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateCrop (GfxRect rect, GfxShaderTileMode tileMode) =>
		CreateCrop (rect, tileMode, null);

	/// <summary>Creates an image filter that restricts the output of <paramref name="input" /> to the specified rectangle, using the supplied tile mode for pixels that fall outside it.</summary>
	/// <param name="rect">The crop rectangle, in the local coordinate space of the filter.</param>
	/// <param name="tileMode">The tile mode that determines how pixels outside <paramref name="rect" /> are produced.</param>
	/// <param name="input">The input filter whose output is cropped, or <see langword="null" /> to crop the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateCrop (GfxRect rect, GfxShaderTileMode tileMode, GfxImageFilter? input)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_crop (&rect, tileMode, input?.Handle ?? IntPtr.Zero));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateDisplacementMapEffect

	/// <summary>Creates an image filter that uses one image to displace pixels in another.</summary>
	/// <param name="xChannelSelector">The color channel to use for X displacement.</param>
	/// <param name="yChannelSelector">The color channel to use for Y displacement.</param>
	/// <param name="scale">The displacement scale factor.</param>
	/// <param name="displacement">The displacement map filter.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDisplacementMapEffect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, float scale, GfxImageFilter displacement) =>
		CreateDisplacementMapEffect (xChannelSelector, yChannelSelector, scale, displacement, null, null);

	/// <summary>Creates an image filter that uses one image to displace pixels in another.</summary>
	/// <param name="xChannelSelector">The color channel to use for X displacement.</param>
	/// <param name="yChannelSelector">The color channel to use for Y displacement.</param>
	/// <param name="scale">The displacement scale factor.</param>
	/// <param name="displacement">The displacement map filter.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDisplacementMapEffect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, float scale, GfxImageFilter displacement, GfxImageFilter? input) =>
		CreateDisplacementMapEffect (xChannelSelector, yChannelSelector, scale, displacement, input, null);

	/// <summary>Creates an image filter that uses one image to displace pixels in another.</summary>
	/// <param name="xChannelSelector">The color channel to use for X displacement.</param>
	/// <param name="yChannelSelector">The color channel to use for Y displacement.</param>
	/// <param name="scale">The displacement scale factor.</param>
	/// <param name="displacement">The displacement map filter.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDisplacementMapEffect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, float scale, GfxImageFilter displacement, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDisplacementMapEffect (xChannelSelector, yChannelSelector, scale, displacement, input, &cropRect);

	private static GfxImageFilter CreateDisplacementMapEffect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, float scale, GfxImageFilter displacement, GfxImageFilter? input, GfxRect* cropRect)
	{
		_ = displacement ?? throw new ArgumentNullException (nameof (displacement));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_displacement_map_effect (xChannelSelector, yChannelSelector, scale, displacement.Handle, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (displacement);
		GC.KeepAlive (input);
		return filter;
	}

	// CreateDropShadow

	/// <summary>Creates an image filter that draws a drop shadow.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadow (float dx, float dy, float sigmaX, float sigmaY, GfxColor color) =>
		CreateDropShadow (dx, dy, sigmaX, sigmaY, color, null, null);

	/// <summary>Creates an image filter that draws a drop shadow.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadow (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input) =>
		CreateDropShadow (dx, dy, sigmaX, sigmaY, color, input, null);

	/// <summary>Creates an image filter that draws a drop shadow.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadow (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDropShadow (dx, dy, sigmaX, sigmaY, color, input, &cropRect);

	private static GfxImageFilter CreateDropShadow (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_drop_shadow (dx, dy, sigmaX, sigmaY, (uint)color, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateDropShadowOnly

	/// <summary>Creates an image filter that draws only the drop shadow without the source image.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadowOnly (float dx, float dy, float sigmaX, float sigmaY, GfxColor color) =>
		CreateDropShadowOnly (dx, dy, sigmaX, sigmaY, color, null, null);

	/// <summary>Creates an image filter that draws only the drop shadow without the source image.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadowOnly (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input) =>
		CreateDropShadowOnly (dx, dy, sigmaX, sigmaY, color, input, null);

	/// <summary>Creates an image filter that draws only the drop shadow without the source image.</summary>
	/// <param name="dx">The X offset of the shadow.</param>
	/// <param name="dy">The Y offset of the shadow.</param>
	/// <param name="sigmaX">The Gaussian blur standard deviation in the X direction.</param>
	/// <param name="sigmaY">The Gaussian blur standard deviation in the Y direction.</param>
	/// <param name="color">The color of the shadow.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDropShadowOnly (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDropShadowOnly (dx, dy, sigmaX, sigmaY, color, input, &cropRect);

	private static GfxImageFilter CreateDropShadowOnly (float dx, float dy, float sigmaX, float sigmaY, GfxColor color, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_drop_shadow_only (dx, dy, sigmaX, sigmaY, (uint)color, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateEmpty

	/// <summary>Creates an image filter that produces a fully transparent result regardless of the source.</summary>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateEmpty () =>
		GetObject (SkiaApi.sk_imagefilter_new_empty ());

	// CreateDistantLitDiffuse

	/// <summary>Creates an image filter that applies distant light diffuse lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitDiffuse (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float kd) =>
		CreateDistantLitDiffuse (direction, lightColor, surfaceScale, kd, null, null);

	/// <summary>Creates an image filter that applies distant light diffuse lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitDiffuse (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input) =>
		CreateDistantLitDiffuse (direction, lightColor, surfaceScale, kd, input, null);

	/// <summary>Creates an image filter that applies distant light diffuse lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitDiffuse (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDistantLitDiffuse (direction, lightColor, surfaceScale, kd, input, &cropRect);

	private static GfxImageFilter CreateDistantLitDiffuse (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_distant_lit_diffuse (&direction, (uint)lightColor, surfaceScale, kd, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreatePointLitDiffuse

	/// <summary>Creates an image filter that applies point light diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitDiffuse (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float kd) =>
		CreatePointLitDiffuse (location, lightColor, surfaceScale, kd, null, null);

	/// <summary>Creates an image filter that applies point light diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitDiffuse (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input) =>
		CreatePointLitDiffuse (location, lightColor, surfaceScale, kd, input, null);

	/// <summary>Creates an image filter that applies point light diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitDiffuse (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect cropRect) =>
		CreatePointLitDiffuse (location, lightColor, surfaceScale, kd, input, &cropRect);

	private static GfxImageFilter CreatePointLitDiffuse (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_point_lit_diffuse (&location, (uint)lightColor, surfaceScale, kd, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateSpotLitDiffuse

	/// <summary>Creates an image filter that applies spotlight diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitDiffuse (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float kd) =>
		CreateSpotLitDiffuse (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, kd, null, null);

	/// <summary>Creates an image filter that applies spotlight diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitDiffuse (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input) =>
		CreateSpotLitDiffuse (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, kd, input, null);

	/// <summary>Creates an image filter that applies spotlight diffuse lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="kd">The diffuse lighting constant.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitDiffuse (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect cropRect) =>
		CreateSpotLitDiffuse (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, kd, input, &cropRect);

	private static GfxImageFilter CreateSpotLitDiffuse (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float kd, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_spot_lit_diffuse (&location, &target, specularExponent, cutoffAngle, (uint)lightColor, surfaceScale, kd, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateDistantLitSpecular

	/// <summary>Creates an image filter that applies distant light specular lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitSpecular (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float ks, float shininess) =>
		CreateDistantLitSpecular (direction, lightColor, surfaceScale, ks, shininess, null, null);

	/// <summary>Creates an image filter that applies distant light specular lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitSpecular (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input) =>
		CreateDistantLitSpecular (direction, lightColor, surfaceScale, ks, shininess, input, null);

	/// <summary>Creates an image filter that applies distant light specular lighting using bump mapping.</summary>
	/// <param name="direction">The direction of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDistantLitSpecular (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDistantLitSpecular (direction, lightColor, surfaceScale, ks, shininess, input, &cropRect);

	private static GfxImageFilter CreateDistantLitSpecular (GfxPoint3 direction, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_distant_lit_specular (&direction, (uint)lightColor, surfaceScale, ks, shininess, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreatePointLitSpecular

	/// <summary>Creates an image filter that applies point light specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitSpecular (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float ks, float shininess) =>
		CreatePointLitSpecular (location, lightColor, surfaceScale, ks, shininess, null, null);

	/// <summary>Creates an image filter that applies point light specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitSpecular (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input) =>
		CreatePointLitSpecular (location, lightColor, surfaceScale, ks, shininess, input, null);

	/// <summary>Creates an image filter that applies point light specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePointLitSpecular (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect cropRect) =>
		CreatePointLitSpecular (location, lightColor, surfaceScale, ks, shininess, input, &cropRect);

	private static GfxImageFilter CreatePointLitSpecular (GfxPoint3 location, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_point_lit_specular (&location, (uint)lightColor, surfaceScale, ks, shininess, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateSpotLitSpecular

	/// <summary>Creates an image filter that applies spotlight specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitSpecular (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float ks, float shininess) =>
		CreateSpotLitSpecular (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, ks, shininess, null, null);

	/// <summary>Creates an image filter that applies spotlight specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitSpecular (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input) =>
		CreateSpotLitSpecular (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, ks, shininess, input, null);

	/// <summary>Creates an image filter that applies spotlight specular lighting using bump mapping.</summary>
	/// <param name="location">The position of the light.</param>
	/// <param name="target">The spotlight target point.</param>
	/// <param name="specularExponent">The spotlight falloff exponent.</param>
	/// <param name="cutoffAngle">The spotlight cutoff angle in degrees.</param>
	/// <param name="lightColor">The color of the light.</param>
	/// <param name="surfaceScale">The surface height scale factor for bump mapping.</param>
	/// <param name="ks">The specular lighting constant.</param>
	/// <param name="shininess">The specular highlight exponent (higher values create tighter highlights).</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateSpotLitSpecular (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect cropRect) =>
		CreateSpotLitSpecular (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, ks, shininess, input, &cropRect);

	private static GfxImageFilter CreateSpotLitSpecular (GfxPoint3 location, GfxPoint3 target, float specularExponent, float cutoffAngle, GfxColor lightColor, float surfaceScale, float ks, float shininess, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_spot_lit_specular (&location, &target, specularExponent, cutoffAngle, (uint)lightColor, surfaceScale, ks, shininess, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateMatrixConvolution

	/// <summary>Creates an image filter that applies a matrix convolution.</summary>
	/// <param name="kernelSize">The size of the convolution kernel.</param>
	/// <param name="kernel">The convolution kernel values.</param>
	/// <param name="gain">The gain factor applied to each pixel.</param>
	/// <param name="bias">The bias added to each pixel after applying the kernel.</param>
	/// <param name="kernelOffset">The offset within the kernel for the source pixel.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <param name="convolveAlpha">Whether to also convolve the alpha channel.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrixConvolution (GfxSizeI kernelSize, ReadOnlySpan<float> kernel, float gain, float bias, GfxPointI kernelOffset, GfxShaderTileMode tileMode, bool convolveAlpha) =>
		CreateMatrixConvolution (kernelSize, kernel, gain, bias, kernelOffset, tileMode, convolveAlpha, null, null);

	/// <summary>Creates an image filter that applies a matrix convolution.</summary>
	/// <param name="kernelSize">The size of the convolution kernel.</param>
	/// <param name="kernel">The convolution kernel values.</param>
	/// <param name="gain">The gain factor applied to each pixel.</param>
	/// <param name="bias">The bias added to each pixel after applying the kernel.</param>
	/// <param name="kernelOffset">The offset within the kernel for the source pixel.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <param name="convolveAlpha">Whether to also convolve the alpha channel.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrixConvolution (GfxSizeI kernelSize, ReadOnlySpan<float> kernel, float gain, float bias, GfxPointI kernelOffset, GfxShaderTileMode tileMode, bool convolveAlpha, GfxImageFilter? input) =>
		CreateMatrixConvolution (kernelSize, kernel, gain, bias, kernelOffset, tileMode, convolveAlpha, input, null);

	/// <summary>Creates an image filter that applies a matrix convolution.</summary>
	/// <param name="kernelSize">The size of the convolution kernel.</param>
	/// <param name="kernel">The convolution kernel values.</param>
	/// <param name="gain">The gain factor applied to each pixel.</param>
	/// <param name="bias">The bias added to each pixel after applying the kernel.</param>
	/// <param name="kernelOffset">The offset within the kernel for the source pixel.</param>
	/// <param name="tileMode">The tile mode for edge handling.</param>
	/// <param name="convolveAlpha">Whether to also convolve the alpha channel.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMatrixConvolution (GfxSizeI kernelSize, ReadOnlySpan<float> kernel, float gain, float bias, GfxPointI kernelOffset, GfxShaderTileMode tileMode, bool convolveAlpha, GfxImageFilter? input, GfxRect cropRect) =>
		CreateMatrixConvolution (kernelSize, kernel, gain, bias, kernelOffset, tileMode, convolveAlpha, input, &cropRect);

	private static GfxImageFilter CreateMatrixConvolution (GfxSizeI kernelSize, ReadOnlySpan<float> kernel, float gain, float bias, GfxPointI kernelOffset, GfxShaderTileMode tileMode, bool convolveAlpha, GfxImageFilter? input, GfxRect* cropRect)
	{
		if (kernel.Length != kernelSize.Width * kernelSize.Height)
			throw new ArgumentException ("Kernel length must match the dimensions of the kernel size (Width * Height).", nameof (kernel));
		fixed (float* k = kernel) {
			var filter = GetObject (SkiaApi.sk_imagefilter_new_matrix_convolution (&kernelSize, k, gain, bias, &kernelOffset, tileMode, convolveAlpha, input?.Handle ?? IntPtr.Zero, cropRect));
			GC.KeepAlive (input);
			return filter;
		}
	}

	// CreateMerge

	/// <summary>Creates an image filter that merges multiple filters together.</summary>
	/// <param name="first">The first filter to compose.</param>
	/// <param name="second">The second filter to compose.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMerge (GfxImageFilter? first, GfxImageFilter? second) =>
		CreateMerge (first, second, null);

	/// <summary>Creates an image filter that merges multiple filters together.</summary>
	/// <param name="first">The first filter to compose.</param>
	/// <param name="second">The second filter to compose.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMerge (GfxImageFilter? first, GfxImageFilter? second, GfxRect cropRect) =>
		CreateMerge (first, second, &cropRect);

	private static GfxImageFilter CreateMerge (GfxImageFilter? first, GfxImageFilter? second, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_merge_simple (first?.Handle ?? IntPtr.Zero, second?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (first);
		GC.KeepAlive (second);
		return filter;
	}

	/// <summary>Creates an image filter that merges multiple filters together.</summary>
	/// <param name="filters">The array of image filters to merge.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMerge (ReadOnlySpan<GfxImageFilter> filters) =>
		CreateMerge (filters, null);

	/// <summary>Creates an image filter that merges multiple filters together.</summary>
	/// <param name="filters">The array of image filters to merge.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMerge (ReadOnlySpan<GfxImageFilter> filters, GfxRect cropRect) =>
		CreateMerge (filters, &cropRect);

	/// <summary>Creates an image filter that merges multiple filters together.</summary>
	/// <param name="filters">The array of image filters to merge.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMerge (ReadOnlySpan<GfxImageFilter> filters, GfxRect* cropRect)
	{
		var handles = new IntPtr[filters.Length];
		for (var i = 0; i < filters.Length; i++) {
			handles[i] = filters[i]?.Handle ?? IntPtr.Zero;
		}
		fixed (IntPtr* h = handles) {
			return GetObject (SkiaApi.sk_imagefilter_new_merge (h, filters.Length, cropRect));
		}
	}

	// CreateDilate

	/// <summary>Creates an image filter that applies a morphological dilation, expanding bright regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDilate (float radiusX, float radiusY) =>
		CreateDilate (radiusX, radiusY, null, null);

	/// <summary>Creates an image filter that applies a morphological dilation, expanding bright regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDilate (float radiusX, float radiusY, GfxImageFilter? input) =>
		CreateDilate (radiusX, radiusY, input, null);

	/// <summary>Creates an image filter that applies a morphological dilation, expanding bright regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateDilate (float radiusX, float radiusY, GfxImageFilter? input, GfxRect cropRect) =>
		CreateDilate (radiusX, radiusY, input, &cropRect);

	private static GfxImageFilter CreateDilate (float radiusX, float radiusY, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_dilate (radiusX, radiusY, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateErode

	/// <summary>Creates an image filter that applies a morphological erosion, expanding dark regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateErode (float radiusX, float radiusY) =>
		CreateErode (radiusX, radiusY, null, null);

	/// <summary>Creates an image filter that applies a morphological erosion, expanding dark regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateErode (float radiusX, float radiusY, GfxImageFilter? input) =>
		CreateErode (radiusX, radiusY, input, null);

	/// <summary>Creates an image filter that applies a morphological erosion, expanding dark regions.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateErode (float radiusX, float radiusY, GfxImageFilter? input, GfxRect cropRect) =>
		CreateErode (radiusX, radiusY, input, &cropRect);

	private static GfxImageFilter CreateErode (float radiusX, float radiusY, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_erode (radiusX, radiusY, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateOffset

	/// <summary>Creates an image filter that offsets the input image.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateOffset (float radiusX, float radiusY) =>
		CreateOffset (radiusX, radiusY, null, null);

	/// <summary>Creates an image filter that offsets the input image.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateOffset (float radiusX, float radiusY, GfxImageFilter? input) =>
		CreateOffset (radiusX, radiusY, input, null);

	/// <summary>Creates an image filter that offsets the input image.</summary>
	/// <param name="radiusX">The morphology radius in the X direction.</param>
	/// <param name="radiusY">The morphology radius in the Y direction.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateOffset (float radiusX, float radiusY, GfxImageFilter? input, GfxRect cropRect) =>
		CreateOffset (radiusX, radiusY, input, &cropRect);

	private static GfxImageFilter CreateOffset (float radiusX, float radiusY, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_offset (radiusX, radiusY, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreatePicture

	/// <summary>Creates an image filter that draws a picture.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePicture (GfxPicture picture)
	{
		_ = picture ?? throw new ArgumentNullException (nameof (picture));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_picture (picture.Handle));
		GC.KeepAlive (picture);
		return filter;
	}

	/// <summary>Creates an image filter that draws a picture.</summary>
	/// <param name="picture">The picture to draw.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreatePicture (GfxPicture picture, GfxRect cropRect)
	{
		_ = picture ?? throw new ArgumentNullException (nameof (picture));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_picture_with_rect (picture.Handle, &cropRect));
		GC.KeepAlive (picture);
		return filter;
	}

	// CreateTile

	/// <summary>Creates an image filter that tiles the source image.</summary>
	/// <param name="src">The source rectangle to tile.</param>
	/// <param name="dst">The destination rectangle where tiles are drawn.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateTile (GfxRect src, GfxRect dst) =>
		CreateTile (src, dst, null);

	/// <summary>Creates an image filter that tiles the image being drawn.</summary>
	/// <param name="src">The pixels to tile.</param>
	/// <param name="dst">The pixels where the tiles are drawn.</param>
	/// <param name="input">The input filter to use.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateTile (GfxRect src, GfxRect dst, GfxImageFilter? input)
	{
		_ = input ?? throw new ArgumentNullException (nameof (input));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_tile (&src, &dst, input.Handle));
		GC.KeepAlive (input);
		return filter;
	}

	// CreateBlendMode

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="mode">The blend mode to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlendMode mode, GfxImageFilter? background) =>
		CreateBlendMode (mode, background, null, null);

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="mode">The blend mode to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlendMode mode, GfxImageFilter? background, GfxImageFilter? foreground) =>
		CreateBlendMode (mode, background, foreground, null);

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="mode">The blend mode to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlendMode mode, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect cropRect) =>
		CreateBlendMode (mode, background, foreground, &cropRect);

	private static GfxImageFilter CreateBlendMode (GfxBlendMode mode, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_blend (mode, background?.Handle ?? IntPtr.Zero, foreground?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (background);
		GC.KeepAlive (foreground);
		return filter;
	}

	// CreateBlendMode (Blender)

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="blender">The custom blender to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlender blender, GfxImageFilter? background) =>
		CreateBlendMode (blender, background, null, null);

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="blender">The custom blender to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlender blender, GfxImageFilter? background, GfxImageFilter? foreground) =>
		CreateBlendMode (blender, background, foreground, null);

	/// <summary>Creates an image filter that blends two images using the specified blend mode.</summary>
	/// <param name="blender">The custom blender to use.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateBlendMode (GfxBlender blender, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect cropRect) =>
		CreateBlendMode (blender, background, foreground, &cropRect);

	private static GfxImageFilter CreateBlendMode (GfxBlender blender, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect* cropRect)
	{
		_ = blender ?? throw new ArgumentNullException (nameof (blender));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_blender (blender.Handle, background?.Handle ?? IntPtr.Zero, foreground?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (blender);
		GC.KeepAlive (background);
		GC.KeepAlive (foreground);
		return filter;
	}

	// CreateArithmetic

	/// <summary>Creates an image filter that combines two images using the arithmetic blend formula: result = k1*src*dst + k2*src + k3*dst + k4.</summary>
	/// <param name="k1">The first arithmetic blend coefficient.</param>
	/// <param name="k2">The second arithmetic blend coefficient.</param>
	/// <param name="k3">The third arithmetic blend coefficient.</param>
	/// <param name="k4">The fourth arithmetic blend coefficient.</param>
	/// <param name="enforcePMColor">Whether to enforce premultiplied colors in the result.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateArithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor, GfxImageFilter? background) =>
		CreateArithmetic (k1, k2, k3, k4, enforcePMColor, background, null, null);

	/// <summary>Creates an image filter that combines two images using the arithmetic blend formula: result = k1*src*dst + k2*src + k3*dst + k4.</summary>
	/// <param name="k1">The first arithmetic blend coefficient.</param>
	/// <param name="k2">The second arithmetic blend coefficient.</param>
	/// <param name="k3">The third arithmetic blend coefficient.</param>
	/// <param name="k4">The fourth arithmetic blend coefficient.</param>
	/// <param name="enforcePMColor">Whether to enforce premultiplied colors in the result.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateArithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor, GfxImageFilter? background, GfxImageFilter? foreground) =>
		CreateArithmetic (k1, k2, k3, k4, enforcePMColor, background, foreground, null);

	/// <summary>Creates an image filter that combines two images using the arithmetic blend formula: result = k1*src*dst + k2*src + k3*dst + k4.</summary>
	/// <param name="k1">The first arithmetic blend coefficient.</param>
	/// <param name="k2">The second arithmetic blend coefficient.</param>
	/// <param name="k3">The third arithmetic blend coefficient.</param>
	/// <param name="k4">The fourth arithmetic blend coefficient.</param>
	/// <param name="enforcePMColor">Whether to enforce premultiplied colors in the result.</param>
	/// <param name="background">The background image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="foreground">The foreground image filter, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateArithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect cropRect) =>
		CreateArithmetic (k1, k2, k3, k4, enforcePMColor, background, foreground, &cropRect);

	private static GfxImageFilter CreateArithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor, GfxImageFilter? background, GfxImageFilter? foreground, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_arithmetic (k1, k2, k3, k4, enforcePMColor, background?.Handle ?? IntPtr.Zero, foreground?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (background);
		GC.KeepAlive (foreground);
		return filter;
	}

	// CreateImage

	/// <summary>Creates an image filter that draws an image.</summary>
	/// <param name="image">The image to draw.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateImage (GfxImage image) =>
		CreateImage (image, new GfxSamplingOptions (GfxCubicResampler.Mitchell));

	/// <summary>Creates an image filter from an image.</summary>
	/// <param name="image">The source image.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateImage (GfxImage image, GfxSamplingOptions sampling)
	{
		_ = image ?? throw new ArgumentNullException (nameof (image));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_image_simple (image.Handle, &sampling));
		GC.KeepAlive (image);
		return filter;
	}

	/// <summary>Creates an image filter from an image.</summary>
	/// <param name="image">The source image.</param>
	/// <param name="src">The source rectangle to tile.</param>
	/// <param name="dst">The destination rectangle where tiles are drawn.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateImage (GfxImage image, GfxRect src, GfxRect dst, GfxSamplingOptions sampling)
	{
		_ = image ?? throw new ArgumentNullException (nameof (image));
		var filter = GetObject (SkiaApi.sk_imagefilter_new_image (image.Handle, &src, &dst, &sampling));
		GC.KeepAlive (image);
		return filter;
	}

	// CreateMagnifier

	/// <summary>Creates an image filter that applies a magnifier effect.</summary>
	/// <param name="lensBounds">The bounds of the magnifier lens.</param>
	/// <param name="zoomAmount">The zoom magnification factor.</param>
	/// <param name="inset">The inset amount for the magnifier effect.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMagnifier (GfxRect lensBounds, float zoomAmount, float inset, GfxSamplingOptions sampling) =>
		CreateMagnifier (lensBounds, zoomAmount, inset, sampling, null, null);

	/// <summary>Creates an image filter that applies a magnifier effect.</summary>
	/// <param name="lensBounds">The bounds of the magnifier lens.</param>
	/// <param name="zoomAmount">The zoom magnification factor.</param>
	/// <param name="inset">The inset amount for the magnifier effect.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMagnifier (GfxRect lensBounds, float zoomAmount, float inset, GfxSamplingOptions sampling, GfxImageFilter? input) =>
		CreateMagnifier (lensBounds, zoomAmount, inset, sampling, input, null);

	/// <summary>Creates an image filter that applies a magnifier effect.</summary>
	/// <param name="lensBounds">The bounds of the magnifier lens.</param>
	/// <param name="zoomAmount">The zoom magnification factor.</param>
	/// <param name="inset">The inset amount for the magnifier effect.</param>
	/// <param name="sampling">The sampling options for the transformation.</param>
	/// <param name="input">The input filter to use, or <see langword="null" /> to use the source bitmap.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateMagnifier (GfxRect lensBounds, float zoomAmount, float inset, GfxSamplingOptions sampling, GfxImageFilter? input, GfxRect cropRect) =>
		CreateMagnifier (lensBounds, zoomAmount, inset, sampling, input, &cropRect);

	private static GfxImageFilter CreateMagnifier (GfxRect lensBounds, float zoomAmount, float inset, GfxSamplingOptions sampling, GfxImageFilter? input, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_magnifier (&lensBounds, zoomAmount, inset, &sampling, input?.Handle ?? IntPtr.Zero, cropRect));
		GC.KeepAlive (input);
		return filter;
	}

	// CreatePaint

	// CreateShader

	/// <summary>Creates an image filter from a shader.</summary>
	/// <param name="shader">The shader to use.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateShader (GfxShader? shader) =>
		CreateShader (shader, false, null);

	/// <summary>Creates an image filter from a shader.</summary>
	/// <param name="shader">The shader to use.</param>
	/// <param name="dither">Whether to dither the output.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateShader (GfxShader? shader, bool dither) =>
		CreateShader (shader, dither, null);

	/// <summary>Creates an image filter from a shader.</summary>
	/// <param name="shader">The shader to use.</param>
	/// <param name="dither">Whether to dither the output.</param>
	/// <param name="cropRect">The rectangle to which the output processing will be limited.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageFilter" />, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImageFilter CreateShader (GfxShader? shader, bool dither, GfxRect cropRect) =>
		CreateShader (shader, dither, &cropRect);

	private static GfxImageFilter CreateShader (GfxShader? shader, bool dither, GfxRect* cropRect)
	{
		var filter = GetObject (SkiaApi.sk_imagefilter_new_shader (shader?.Handle ?? IntPtr.Zero, dither, cropRect));
		GC.KeepAlive (shader);
		return filter;
	}

	//

	internal static GfxImageFilter GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxImageFilter (h, o));
}
