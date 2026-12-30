using System;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>What the operations share: the SkiaSharp object behind a handle, and the forms that differ between the two libraries.</summary>
/// <remarks>
/// Most structs and enums have the same layout and values in both libraries, so an operation casts them:
/// <c>*(S.SKRect*)rect</c>, <c>(S.SKBlendMode)mode</c>. Each one cast like this belongs in the list of LayoutTests.
/// </remarks>
internal sealed unsafe partial class AndroidSkiaApi
{
	private static S.SKBitmap Bitmap (IntPtr handle) => HandleTable.Get<S.SKBitmap> (handle);

	private static S.SKBlender Blender (IntPtr handle) => HandleTable.Get<S.SKBlender> (handle);

	private static S.SKCanvas Canvas (IntPtr handle) => HandleTable.Get<S.SKCanvas> (handle);

	private static S.SKCodec Codec (IntPtr handle) => HandleTable.Get<S.SKCodec> (handle);

	private static S.SKColorFilter ColorFilter (IntPtr handle) => HandleTable.Get<S.SKColorFilter> (handle);

	private static S.SKColorSpace ColorSpace (IntPtr handle) => HandleTable.Get<S.SKColorSpace> (handle);

	private static S.SKData Data (IntPtr handle) => HandleTable.Get<S.SKData> (handle);

	private static S.SKDocument Document (IntPtr handle) => HandleTable.Get<S.SKDocument> (handle);

	private static S.SKDrawable Drawable (IntPtr handle) => HandleTable.Get<S.SKDrawable> (handle);

	private static S.SKFont Font (IntPtr handle) => HandleTable.Get<S.SKFont> (handle);

	private static S.SKFontManager FontManager (IntPtr handle) => HandleTable.Get<S.SKFontManager> (handle);

	private static S.SKFontStyle FontStyle (IntPtr handle) => HandleTable.Get<S.SKFontStyle> (handle);

	private static S.SKImage Image (IntPtr handle)
	{
		S.SKImage image = HandleTable.Get<S.SKImage> (handle);
		return image == null || image.Handle != IntPtr.Zero ? image : Revive (handle);
	}

	private static S.SKImageFilter ImageFilter (IntPtr handle) => HandleTable.Get<S.SKImageFilter> (handle);

	private static S.SKMaskFilter MaskFilter (IntPtr handle) => HandleTable.Get<S.SKMaskFilter> (handle);

	private static S.SKPaint Paint (IntPtr handle) => HandleTable.Get<S.SKPaint> (handle);

	private static S.SKPath Path (IntPtr handle) => HandleTable.Get<S.SKPath> (handle);

	private static S.SKPathBuilder PathBuilder (IntPtr handle) => HandleTable.Get<S.SKPathBuilder> (handle);

	private static S.SKPathEffect PathEffect (IntPtr handle) => HandleTable.Get<S.SKPathEffect> (handle);

	private static S.SKPicture Picture (IntPtr handle) => HandleTable.Get<S.SKPicture> (handle);

	private static S.SKPictureRecorder PictureRecorder (IntPtr handle) => HandleTable.Get<S.SKPictureRecorder> (handle);

	private static S.SKPixmap Pixmap (IntPtr handle) => HandleTable.Get<S.SKPixmap> (handle);

	private static S.SKRegion Region (IntPtr handle) => HandleTable.Get<S.SKRegion> (handle);

	private static S.SKRoundRect RoundRect (IntPtr handle) => HandleTable.Get<S.SKRoundRect> (handle);

	private static S.SKShader Shader (IntPtr handle) => HandleTable.Get<S.SKShader> (handle);

	private static S.SKStream Stream (IntPtr handle) => HandleTable.Get<S.SKStream> (handle);

	private static S.SKStreamAsset StreamAsset (IntPtr handle) => HandleTable.Get<S.SKStreamAsset> (handle);

	private static S.SKSurface Surface (IntPtr handle) => HandleTable.Get<S.SKSurface> (handle);

	private static S.SKSurfaceProperties SurfaceProperties (IntPtr handle) => HandleTable.Get<S.SKSurfaceProperties> (handle);

	private static S.SKTextBlob TextBlob (IntPtr handle) => HandleTable.Get<S.SKTextBlob> (handle);

	private static S.SKTextBlobBuilder TextBlobBuilder (IntPtr handle) => HandleTable.Get<S.SKTextBlobBuilder> (handle);

	private static S.SKTypeface Typeface (IntPtr handle) => HandleTable.Get<S.SKTypeface> (handle);

	private static S.SKVertices Vertices (IntPtr handle) => HandleTable.Get<S.SKVertices> (handle);

	private static S.SKWStream WStream (IntPtr handle) => HandleTable.Get<S.SKWStream> (handle);

	/// <summary>The canvas, for an operation that draws something on it which may have GPU memory: a recorded picture keeps that.</summary>
	/// <param name="canvas">The canvas.</param>
	/// <param name="content">What is drawn, or drawn with: a paint, an image, a picture ... or zero.</param>
	/// <param name="moreContent">The same.</param>
	/// <param name="evenMoreContent">The same.</param>
	private static S.SKCanvas Canvas (IntPtr canvas, IntPtr content, IntPtr moreContent = default, IntPtr evenMoreContent = default)
	{
		if (GraphiteHold.IsNeeded) {
			IntPtr owner = HandleTable.Owner (canvas);
			Holding (owner == IntPtr.Zero ? canvas : owner, content, moreContent, evenMoreContent);
		}
		return Canvas (canvas);
	}

	/// <summary>The paint, for an operation that puts something into it which may have GPU memory.</summary>
	private static S.SKPaint Paint (IntPtr paint, IntPtr content)
	{
		Holding (paint, content);
		return Paint (paint);
	}

	/// <summary>
	/// Says that something may keep the GPU memory of what it was made of (<see cref="GraphiteHold" />). Every operation that makes a
	/// shader, a filter, a picture or the like of another object passes its result through here.
	/// </summary>
	/// <param name="made">The handle of what was made.</param>
	/// <param name="content">What went into it, or zero.</param>
	/// <param name="moreContent">The same.</param>
	/// <param name="evenMoreContent">The same.</param>
	/// <returns>The handle of what was made.</returns>
	private static IntPtr Holding (IntPtr made, IntPtr content, IntPtr moreContent = default, IntPtr evenMoreContent = default)
	{
		if (!GraphiteHold.IsNeeded) return made;
		GraphiteHold.Pass (content, made);
		GraphiteHold.Pass (moreContent, made);
		GraphiteHold.Pass (evenMoreContent, made);
		return made;
	}

	private static IntPtr Holding (IntPtr made, IntPtr* contents, int count)
	{
		for (int i = 0; GraphiteHold.IsNeeded && i < count; i++)
			GraphiteHold.Pass (contents[i], made);
		return made;
	}

	/// <summary>The size a native function takes as <c>size_t</c>. SkiaSharp's public API takes an <see cref="int" />.</summary>
	private static int Size (IntPtr size) => checked ((int)size);

	/// <summary>SkiaSharp's public color type. The two libraries' public enums agree; the native values are other ones.</summary>
	private static S.SKColorType ColorType (GfxColorTypeNative colorType) => (S.SKColorType)(int)colorType.FromNative ();

	private static GfxColorTypeNative ColorType (S.SKColorType colorType) => ((GfxColorType)(int)colorType).ToNative ();

	private static S.SKImageInfo ImageInfo (GfxImageInfoNative* info) =>
		new S.SKImageInfo (info->width, info->height, ColorType (info->colorType), (S.SKAlphaType)info->alphaType, ColorSpace (info->colorspace));

	/// <summary>Writes an image info. As in the native functions, the caller gets a reference to the color space.</summary>
	private static void Write<TSource> (GfxImageInfoNative* to, TSource source, Func<TSource, S.SKImageInfo> get)
	{
		S.SKImageInfo info = get (source);
		to->width = info.Width;
		to->height = info.Height;
		to->colorType = ColorType (info.ColorType);
		to->alphaType = (GfxAlphaType)info.AlphaType;
		to->colorspace = info.ColorSpace == null ? IntPtr.Zero : HandleTable.Own ((source, get), static x => x.get (x.source).ColorSpace);
	}

	/// <summary>Fills a path that the caller made, which is how the native functions return a path. False when there is none.</summary>
	private static bool Fill (IntPtr destination, S.SKPath path)
	{
		if (path == null) return false;
		using (path)
			path.Transform (in S.SKMatrix.Identity, Path (destination));
		return true;
	}

	/// <summary>An array for the SkiaSharp methods that take one, or null for a null pointer.</summary>
	private static T[] Array<T> (void* items, int count)
		where T : unmanaged
		=> items == null ? null : new ReadOnlySpan<T> (items, count).ToArray ();

	/// <summary>The same for items SkiaSharp must have. An empty array of the application arrives as null: the native functions do nothing then, or make nothing, but SkiaSharp throws.</summary>
	private static T[] Items<T> (void* items, int count)
		where T : unmanaged
		=> Array<T> (items, count) ?? [];
}
