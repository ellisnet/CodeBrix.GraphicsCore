using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// TODO: `MakeCrossContextFromEncoded`
// TODO: `MakeFromYUVTexturesCopy` and `MakeFromNV12TexturesCopy`
// TODO: `FromPicture` with bit depth and color space
// TODO: `GetTextureHandle`
// TODO: `MakeColorSpace`

/// <summary>An abstraction for drawing a rectangle of pixels.</summary>
/// <remarks><para>An image is an abstraction of pixels, though the particular type of image could be actually storing its data on the GPU, or as drawing commands (picture or PDF or otherwise), ready to be played back into another canvas.</para><para></para><para>The content of an image is always immutable, though the actual storage may change, if for example that image can be recreated via encoded data or other means.</para><para></para><para>An image always has a non-zero dimensions. If there is a request to create a new image, either directly or via a surface, and either of the requested dimensions are zero, then <see langword="null" /> will be returned.</para></remarks>
public unsafe class GfxImage : GfxObject, IGfxReferenceCounted
{
	internal GfxImage (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	// create brand new image

	/// <summary>Creates a new raster-based <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> using the specified information.</summary>
	/// <param name="info">The image information to use.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" /> instance.</returns>
	/// <remarks />
	public static GfxImage Create (GfxImageInfo info)
	{
		var pixels = Marshal.AllocCoTaskMem (info.BytesSize);
		using (var pixmap = new GfxPixmap (info, pixels)) {
			// don't use the managed version as that is just extra overhead which isn't necessary
			var image = GetObject (SkiaApi.sk_image_new_raster (pixmap.Handle, DelegateProxies.GfxImageRasterReleaseProxyForCoTaskMem, null));
			if (image == null) {
				// the native image was not created, so the release proc will never run to
				// free the buffer - free it now to avoid leaking the allocation
				Marshal.FreeCoTaskMem (pixels);
			}
			return image;
		}
	}

	// create a new image from a copy of pixel data

	/// <summary>Creates a new image from a copy of the stream data.</summary>
	/// <param name="info">The image information describing the encoding of the image in the stream.</param>
	/// <param name="pixels">The stream of image data.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, GfxStream pixels) =>
		FromPixelCopy (info, pixels, info.RowBytes);

	/// <summary>Creates a new image from a copy of the stream data.</summary>
	/// <param name="info">The image information describing the encoding of the image in the stream.</param>
	/// <param name="pixels">The stream of image data.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, GfxStream pixels, int rowBytes)
	{
		if (pixels == null)
			throw new ArgumentNullException (nameof (pixels));
		using (var data = GfxData.Create (pixels)) {
			// null when the stream is too short or fails
			return data == null ? null : FromPixels (info, data, rowBytes);
		}
	}

	/// <summary>Creates a new image from a copy of the stream data.</summary>
	/// <param name="info">The image information describing the encoding of the image in the stream.</param>
	/// <param name="pixels">The stream of image data.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, Stream pixels) =>
		FromPixelCopy (info, pixels, info.RowBytes);

	/// <summary>Creates a new image from a copy of the stream data.</summary>
	/// <param name="info">The image information describing the encoding of the image in the stream.</param>
	/// <param name="pixels">The stream of image data.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, Stream pixels, int rowBytes)
	{
		if (pixels == null)
			throw new ArgumentNullException (nameof (pixels));
		using (var data = GfxData.Create (pixels)) {
			// null when the stream is too short or fails
			return data == null ? null : FromPixels (info, data, rowBytes);
		}
	}

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The buffer of image data.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, byte[] pixels) =>
		FromPixelCopy (info, pixels, info.RowBytes);

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The buffer of image data.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, byte[] pixels, int rowBytes)
	{
		if (pixels == null)
			throw new ArgumentNullException (nameof (pixels));
		return FromPixelCopy (info, pixels.AsSpan (), rowBytes);
	}

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The pointer to the image in memory.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, IntPtr pixels) =>
		FromPixelCopy (info, pixels, info.RowBytes);

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The pointer to the image in memory.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, IntPtr pixels, int rowBytes)
	{
		if (pixels == IntPtr.Zero)
			throw new ArgumentNullException (nameof (pixels));

		var nInfo = GfxImageInfoNative.FromManaged (ref info);
		return GetObject (SkiaApi.sk_image_new_raster_copy (&nInfo, (void*)pixels, (IntPtr)rowBytes));
	}

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="pixmap">The pixmap that contains the image information and buffer location.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxPixmap pixmap)
	{
		if (pixmap == null)
			throw new ArgumentNullException (nameof (pixmap));
		var image = GetObject (SkiaApi.sk_image_new_raster_copy_with_pixmap (pixmap.Handle));
		GC.KeepAlive (pixmap);
		return image;
	}

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The buffer of image data.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, ReadOnlySpan<byte> pixels) =>
		FromPixelCopy (info, pixels, info.RowBytes);

	/// <summary>Creates a new image from a copy of an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The buffer of image data.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image with a copy of the contents of the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixelCopy (GfxImageInfo info, ReadOnlySpan<byte> pixels, int rowBytes)
	{
		var minRowBytes = info.RowBytes64;
		var requiredBytes = (long)(info.Height - 1) * rowBytes + minRowBytes;
		if (!info.IsEmpty &&
			info.ColorType != GfxColorType.Unknown &&
			rowBytes >= minRowBytes &&
			requiredBytes <= pixels.Length) {
			fixed (byte* p = pixels) {
				return FromPixelCopy (info, (IntPtr)p, rowBytes);
			}
		}

		using (var data = GfxData.CreateCopy (pixels)) {
			return FromPixels (info, data, rowBytes);
		}
	}

	// create a new image around existing pixel data

	/// <summary>Creates an image from the specified raster data.</summary>
	/// <param name="info">The image information.</param>
	/// <param name="data">The pixel data.</param>
	/// <returns>Returns a new image, or <see langword="null" /> if the data is invalid.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxImageInfo info, GfxData data) =>
		FromPixels (info, data, info.RowBytes);

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="data">The data object that contains the pixel data.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxImageInfo info, GfxData data, int rowBytes)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var image = GetObject (SkiaApi.sk_image_new_raster_data (&cinfo, data.Handle, (IntPtr)rowBytes));
		GC.KeepAlive (data);
		return image;
	}

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The pointer to the image in memory.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxImageInfo info, IntPtr pixels)
	{
		using (var pixmap = new GfxPixmap (info, pixels, info.RowBytes)) {
			return FromPixels (pixmap, null, null);
		}
	}

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="info">The image information describing the encoding of the image in memory.</param>
	/// <param name="pixels">The pointer to the image in memory.</param>
	/// <param name="rowBytes">The specified the number of bytes used per row in the image.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxImageInfo info, IntPtr pixels, int rowBytes)
	{
		using (var pixmap = new GfxPixmap (info, pixels, rowBytes)) {
			return FromPixels (pixmap, null, null);
		}
	}

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="pixmap">The pixmap that contains the image information and buffer location.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxPixmap pixmap)
	{
		return FromPixels (pixmap, null, null);
	}

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="pixmap">The pixmap that contains the image information and buffer location.</param>
	/// <param name="releaseProc">The delegate to invoke when the image is about to be destroyed.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxPixmap pixmap, GfxImageRasterReleaseDelegate releaseProc)
	{
		return FromPixels (pixmap, releaseProc, null);
	}

	/// <summary>Creates a new image from an in-memory buffer.</summary>
	/// <param name="pixmap">The pixmap that contains the image information and buffer location.</param>
	/// <param name="releaseProc">The delegate to invoke when the image is about to be destroyed.</param>
	/// <param name="releaseContext">The user data to use when invoking the delegate.</param>
	/// <returns>A new image wrapping the specified buffer, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromPixels (GfxPixmap pixmap, GfxImageRasterReleaseDelegate releaseProc, object releaseContext)
	{
		if (pixmap == null)
			throw new ArgumentNullException (nameof (pixmap));

		var del = releaseProc != null && releaseContext != null
			? new GfxImageRasterReleaseDelegate ((addr, _) => releaseProc (addr, releaseContext))
			: releaseProc;

		// The pixels of a bitmap, a surface or another image: that object must not be collected before the native image is
		// deleted, which a picture or a shader may keep longer than the managed one. SkiaSharp does not keep it.
		var source = pixmap.pixelSource;
		if (source != null) {
			var releaseOfCaller = del;
			del = (address, context) => {
				source = null;
				releaseOfCaller?.Invoke (address, context);
			};
		}

		DelegateProxies.Create (del, out _, out var ctx);
		var proxy = del is not null ? DelegateProxies.GfxImageRasterReleaseProxy : null;
		var image = GetObject (SkiaApi.sk_image_new_raster (pixmap.Handle, proxy, (void*)ctx));
		if (image == null)
			source = null; // Skia does not call the delegate then
		GC.KeepAlive (pixmap);
		return image;
	}

	// create a new image from encoded data

	/// <summary>Creates a new image from an encoded image wrapped by the data.</summary>
	/// <param name="data">The data holding the encoded image.</param>
	/// <param name="subset">The bounds for a subset of the image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (GfxData data, GfxRectI subset)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		var image = FromEncodedData (data);
		if (image == null)
			return null;

		var result = image.Subset (subset);
		if (result != image)
			image.Dispose ();

		return result;
	}

	/// <summary>Creates a new image from an encoded image wrapped by the data.</summary>
	/// <param name="data">The data holding the encoded image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (GfxData data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		var handle = SkiaApi.sk_image_new_from_encoded (data.Handle);
		GC.KeepAlive (data);
		return GetObject (handle);
	}

	/// <summary>Creates a new image from an encoded image buffer.</summary>
	/// <param name="data">The buffer holding the encoded image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (ReadOnlySpan<byte> data)
	{
		if (data.Length == 0)
			throw new ArgumentException ("The data buffer was empty.");

		using (var skdata = GfxData.CreateCopy (data)) {
			return FromEncodedData (skdata);
		}
	}

	/// <summary>Creates a new image from an encoded image buffer.</summary>
	/// <param name="data">The buffer holding the encoded image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (byte[] data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));
		if (data.Length == 0)
			throw new ArgumentException ("The data buffer was empty.");

		using (var skdata = GfxData.CreateCopy (data)) {
			return FromEncodedData (skdata);
		}
	}

	// Graphite-backed: wrap a backend texture as a sampling image

	/// <summary>Creates an image that samples from an existing Graphite backend texture.</summary>
	/// <param name="recorder">The recorder that the image is created for.</param>
	/// <param name="backendTexture">The backend texture to sample from.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="alphaType">One of the enumeration values that specifies the alpha type of the texture.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxImage FromTexture (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxAlphaType alphaType) =>
		FromTexture (recorder, backendTexture, colorType, alphaType, colorSpace: null);

	/// <summary>Creates an image that samples from an existing Graphite backend texture, using the specified color space.</summary>
	/// <param name="recorder">The recorder that the image is created for.</param>
	/// <param name="backendTexture">The backend texture to sample from.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="alphaType">One of the enumeration values that specifies the alpha type of the texture.</param>
	/// <param name="colorSpace">The color space of the texture, or <see langword="null" /> to use no color space.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxImage FromTexture (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxAlphaType alphaType, GfxColorSpace colorSpace) =>
		FromTexture (recorder, backendTexture, colorType, alphaType, colorSpace, releaseProc: null);

	/// <summary>Creates an image that samples from an existing Graphite backend texture, invoking a callback when Skia no longer needs the texture.</summary>
	/// <param name="recorder">The recorder that the image is created for.</param>
	/// <param name="backendTexture">The backend texture to sample from.</param>
	/// <param name="colorType">One of the enumeration values that specifies the color type of the texture.</param>
	/// <param name="alphaType">One of the enumeration values that specifies the alpha type of the texture.</param>
	/// <param name="colorSpace">The color space of the texture, or <see langword="null" /> to use no color space.</param>
	/// <param name="releaseProc">The callback invoked when Skia is finished using the texture, or <see langword="null" /> for none.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxImage FromTexture (GfxGpuRecorder recorder, GfxGpuBackendTexture backendTexture, GfxColorType colorType, GfxAlphaType alphaType, GfxColorSpace colorSpace, GfxGpuReleaseDelegate releaseProc)
	{
		if (recorder == null)
			throw new ArgumentNullException (nameof (recorder));
		if (backendTexture == null)
			throw new ArgumentNullException (nameof (backendTexture));

		DelegateProxies.Create (releaseProc, out _, out var ctx);
		var proxy = releaseProc != null ? DelegateProxies.GfxGpuReleaseProxy : null;

		var image = GetObject (SkiaApi.sk_graphite_image_wrap_texture (
			recorder.Handle,
			backendTexture.Handle,
			colorType.ToNative (),
			alphaType,
			colorSpace?.Handle ?? IntPtr.Zero,
			proxy,
			(void*)ctx));
		GC.KeepAlive (recorder);
		GC.KeepAlive (backendTexture);
		GC.KeepAlive (colorSpace);
		return image;
	}

	/// <summary>Creates a new image from an encoded image stream.</summary>
	/// <param name="data">The stream holding the encoded image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (GfxStream data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		using (var skdata = GfxData.Create (data)) {
			if (skdata == null)
				return null;
			return FromEncodedData (skdata);
		}
	}

	/// <summary>Creates a new image from an encoded image stream.</summary>
	/// <param name="data">The stream holding the encoded image.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (Stream data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		using (var skdata = GfxData.Create (data)) {
			if (skdata == null)
				return null;
			return FromEncodedData (skdata);
		}
	}

	/// <summary>Creates a new image from an encoded image file.</summary>
	/// <param name="filename">The path to an encoded image on the file system.</param>
	/// <returns>The decoded image, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxImage FromEncodedData (string filename)
	{
		if (filename == null)
			throw new ArgumentNullException (nameof (filename));

		using (var skdata = GfxData.Create (filename)) {
			if (skdata == null)
				return null;
			return FromEncodedData (skdata);
		}
	}

	// create a new image from a bitmap

	/// <summary>Creates a new image from the provided <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" />.</summary>
	/// <param name="bitmap">The bitmap that will be used as the source for the image.</param>
	/// <returns>An image whose contents are the contents of the specified bitmap.</returns>
	/// <remarks>If the bitmap is marked immutable, and its pixel memory is shareable, it may be shared instead of copied.</remarks>
	public static GfxImage FromBitmap (GfxBitmap bitmap)
	{
		if (bitmap == null)
			throw new ArgumentNullException (nameof (bitmap));

		var image = GetObject (SkiaApi.sk_image_new_from_bitmap (bitmap.Handle));
		GC.KeepAlive (bitmap);
		return image;
	}

	// create a new image from a GPU texture

	// create a new image from a picture

	/// <summary>Creates a new image from the provided <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />.</summary>
	/// <param name="picture">The picture.</param>
	/// <param name="dimensions">The size of the raster image.</param>
	/// <returns>An image whose contents is the picture.</returns>
	/// <remarks />
	public static GfxImage FromPicture (GfxPicture picture, GfxSizeI dimensions) =>
		FromPicture (picture, dimensions, null, null, false, GfxColorSpace.CreateSrgb (), null);

	/// <summary>Creates a new image from the provided <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />.</summary>
	/// <param name="picture">The picture.</param>
	/// <param name="dimensions">The size of the raster image.</param>
	/// <param name="matrix">The matrix to use when reading the image.</param>
	/// <returns>An image whose contents is the picture.</returns>
	/// <remarks />
	public static GfxImage FromPicture (GfxPicture picture, GfxSizeI dimensions, GfxMatrix matrix) =>
		FromPicture (picture, dimensions, &matrix, null, false, GfxColorSpace.CreateSrgb (), null);

	/// <summary>Creates a new image from the provided <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />.</summary>
	/// <param name="picture">The picture.</param>
	/// <param name="dimensions">The size of the raster image.</param>
	/// <param name="paint">The paint to use when reading the image.</param>
	/// <returns>An image whose contents is the picture.</returns>
	/// <remarks />
	public static GfxImage FromPicture (GfxPicture picture, GfxSizeI dimensions, GfxPaint paint) =>
		FromPicture (picture, dimensions, null, paint, false, GfxColorSpace.CreateSrgb (), null);

	/// <summary>Creates a new image from the provided <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />.</summary>
	/// <param name="picture">The picture.</param>
	/// <param name="dimensions">The size of the raster image.</param>
	/// <param name="matrix">The matrix to use when reading the image.</param>
	/// <param name="paint">The paint to use when reading the image.</param>
	/// <returns>An image whose contents is the picture.</returns>
	/// <remarks />
	public static GfxImage FromPicture (GfxPicture picture, GfxSizeI dimensions, GfxMatrix matrix, GfxPaint paint) =>
		FromPicture (picture, dimensions, &matrix, paint, false, GfxColorSpace.CreateSrgb (), null);

	private static GfxImage FromPicture (GfxPicture picture, GfxSizeI dimensions, GfxMatrix* matrix, GfxPaint paint, bool useFloatingPointBitDepth, GfxColorSpace colorspace, GfxSurfaceProperties props)
	{
		if (picture == null)
			throw new ArgumentNullException (nameof (picture));

		var p = paint?.Handle ?? IntPtr.Zero;
		var cs = colorspace?.Handle ?? IntPtr.Zero;
		var prps = props?.Handle ?? IntPtr.Zero;
		var image = GetObject (SkiaApi.sk_image_new_from_picture (picture.Handle, &dimensions, matrix, p, useFloatingPointBitDepth, cs, prps));
		GC.KeepAlive (picture);
		GC.KeepAlive (paint);
		GC.KeepAlive (colorspace);
		GC.KeepAlive (props);
		return image;
	}

	/// <summary>Encodes the image using the <see cref="F:CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Png" /> format.</summary>
	/// <returns>Returns the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> wrapping the encoded image.</returns>
	/// <remarks>Use the overload that takes a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat" /> if you want to encode in a different format.</remarks>
	public GfxData Encode ()
	{
		if (EncodedData is not null)
			return EncodedData;

		return Encode (GfxEncodedImageFormat.Png, 100);
	}

	/// <summary>Encodes the image using the specified format.</summary>
	/// <param name="format">The file format used to encode the image.</param>
	/// <param name="quality">The quality level to use for the image. This is in the range from 0-100.</param>
	/// <returns>Returns the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> wrapping the encoded image.</returns>
	/// <remarks>The quality is a suggestion, and not all formats (for example, PNG) respect or support it.</remarks>
	public GfxData Encode (GfxEncodedImageFormat format, int quality)
	{
		var raster = ToRasterImage (true);
		try {
			using var pixmap = raster.PeekPixels ();
			return pixmap?.Encode (format, quality);
		} finally {
			if (this != raster)
				raster.Dispose ();
		}
	}

	/// <summary>Gets the image width.</summary>
	/// <value>The image width in pixels.</value>
	/// <remarks />
	public int Width {
		get {
			var result = SkiaApi.sk_image_get_width (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image height.</summary>
	/// <value>The image height in pixels.</value>
	/// <remarks />
	public int Height {
		get {
			var result = SkiaApi.sk_image_get_height (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the unique ID associated with the image.</summary>
	/// <value>The unique identifier.</value>
	/// <remarks />
	public uint UniqueId {
		get {
			var result = SkiaApi.sk_image_get_unique_id (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the configured <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAlphaType" /> for the bitmap.</summary>
	/// <value>One of the enumeration values that specifies the alpha type.</value>
	/// <remarks />
	public GfxAlphaType AlphaType {
		get {
			var result = SkiaApi.sk_image_get_alpha_type (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image color type.</summary>
	/// <value>One of the enumeration values that specifies the color type.</value>
	/// <remarks />
	public GfxColorType ColorType {
		get {
			var result = SkiaApi.sk_image_get_color_type (Handle).FromNative ();
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image color space.</summary>
	/// <value>The color space, or <see langword="null" /> if the image has no color space.</value>
	/// <remarks />
	public GfxColorSpace ColorSpace {
		get {
			var result = GfxColorSpace.GetObject (SkiaApi.sk_image_get_colorspace (Handle));
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a value indicating whether the image will be drawn as a mask, with no intrinsic color of its own.</summary>
	/// <value><see langword="true" /> if the image will be drawn as a mask; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsAlphaOnly {
		get {
			var result = SkiaApi.sk_image_is_alpha_only (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the encoded image pixels as a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />, if the image was created from supported encoded stream format.</summary>
	/// <value>The encoded image data, or <see langword="null" /> if the image was not created from an encoded stream.</value>
	/// <remarks>Returns <see langword="null" /> if the image mage contents are not encoded.</remarks>
	public GfxData EncodedData {
		get {
			var result = GfxData.GetObject (SkiaApi.sk_image_ref_encoded (Handle));
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the image information describing the image.</summary>
	/// <value>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageInfo" /> describing the image.</value>
	/// <remarks />
	public GfxImageInfo Info =>
		new GfxImageInfo (Width, Height, ColorType, AlphaType, ColorSpace);

	// ToShader

	/// <summary>Creates a shader from the current image.</summary>
	/// <returns>Returns a new shader that will draw the current image.</returns>
	/// <remarks />
	public GfxShader ToShader () =>
		ToShader (GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp, GfxSamplingOptions.Default, null);

	/// <summary>Creates a new bitmap shader from the current image.</summary>
	/// <param name="tileX">The method in which to tile along the x-axis.</param>
	/// <param name="tileY">The method in which to tile along the y-axis.</param>
	/// <returns>Returns a new bitmap shader that will draw the current image.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY) =>
		ToShader (tileX, tileY, GfxSamplingOptions.Default, null);

	/// <summary>Creates a new bitmap shader from the current image.</summary>
	/// <param name="tileX">The method in which to tile along the x-axis.</param>
	/// <param name="tileY">The method in which to tile along the y-axis.</param>
	/// <param name="localMatrix">The local matrix to use with the shader.</param>
	/// <returns>Returns a new bitmap shader that will draw the current image.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxMatrix localMatrix) =>
		ToShader (tileX, tileY, GfxSamplingOptions.Default, &localMatrix);

	/// <summary>Creates a shader from the current image.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <param name="sampling">The sampling options to use.</param>
	/// <returns>Returns a new shader that will draw the current image, or <see langword="null" /> when a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling) =>
		ToShader (tileX, tileY, sampling, null);

	/// <summary>Creates a shader from the current image.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <param name="sampling">The sampling options to use.</param>
	/// <param name="localMatrix">The local matrix to use with the shader.</param>
	/// <returns>Returns a new shader that will draw the current image, or <see langword="null" /> when a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling, GfxMatrix localMatrix) =>
		ToShader (tileX, tileY, sampling, &localMatrix);

	private GfxShader ToShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling, GfxMatrix* localMatrix)
	{
		var result = GfxShader.GetObject (SkiaApi.sk_image_make_shader (Handle, tileX, tileY, &sampling, localMatrix));
		GC.KeepAlive (this);
		return result;
	}

	// ToRawShader

	/// <summary>Creates a raw shader from the current image without color space conversion.</summary>
	/// <returns>Returns a new raw shader.</returns>
	/// <remarks />
	public GfxShader ToRawShader () =>
		ToRawShader (GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp, GfxSamplingOptions.Default, null);

	/// <summary>Creates a raw shader from the current image without color space conversion.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <returns>Returns a new raw shader.</returns>
	/// <remarks />
	public GfxShader ToRawShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY) =>
		ToRawShader (tileX, tileY, GfxSamplingOptions.Default, null);

	/// <summary>Creates a raw shader from the current image without color space conversion.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <param name="localMatrix">The local matrix to use with the shader.</param>
	/// <returns>Returns a new raw shader.</returns>
	/// <remarks />
	public GfxShader ToRawShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxMatrix localMatrix) =>
		ToRawShader (tileX, tileY, GfxSamplingOptions.Default, &localMatrix);

	/// <summary>Creates a raw shader from the current image without color space conversion.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <param name="sampling">The sampling options to use.</param>
	/// <returns>Returns a new raw shader, or <see langword="null" /> when <paramref name="sampling" /> has a cubic resampler.</returns>
	/// <remarks />
	public GfxShader ToRawShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling) =>
		ToRawShader (tileX, tileY, sampling, null);

	/// <summary>Creates a raw shader from the current image without color space conversion.</summary>
	/// <param name="tileX">The tile mode for the x-axis.</param>
	/// <param name="tileY">The tile mode for the y-axis.</param>
	/// <param name="sampling">The sampling options to use.</param>
	/// <param name="localMatrix">The local matrix to use with the shader.</param>
	/// <returns>Returns a new raw shader, or <see langword="null" /> when <paramref name="sampling" /> has a cubic resampler.</returns>
	/// <remarks />
	public GfxShader ToRawShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling, GfxMatrix localMatrix) =>
		ToRawShader (tileX, tileY, sampling, &localMatrix);

	private GfxShader ToRawShader (GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions sampling, GfxMatrix* localMatrix)
	{
		var result = GfxShader.GetObject (SkiaApi.sk_image_make_raw_shader (Handle, tileX, tileY, &sampling, localMatrix));
		GC.KeepAlive (this);
		return result;
	}

	// PeekPixels

	/// <summary>Returns the pixmap if the image is raster-based.</summary>
	/// <param name="pixmap">The pixmap to receive the pixel information.</param>
	/// <returns>Returns <see langword="true" /> on success, or <see langword="false" /> if the image does not have access to pixel data.</returns>
	/// <remarks />
	public bool PeekPixels (GfxPixmap pixmap)
	{
		if (pixmap == null)
			throw new ArgumentNullException (nameof (pixmap));

		var result = SkiaApi.sk_image_peek_pixels (Handle, pixmap.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (pixmap);
		if (result)
			pixmap.pixelSource = this;
		return result;
	}

	/// <summary>Returns the pixmap if the image is raster-based.</summary>
	/// <returns>Returns the pixmap, or <see langword="null" /> if the image does not have access to pixel data.</returns>
	/// <remarks />
	public GfxPixmap PeekPixels ()
	{
		var pixmap = new GfxPixmap ();
		if (!PeekPixels (pixmap)) {
			pixmap.Dispose ();
			pixmap = null;
		}
		return pixmap;
	}

	/// <summary>Gets a value indicating whether the image is texture backed.</summary>
	/// <value><see langword="true" /> if the image is texture backed; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsTextureBacked {
		get {
			var result = SkiaApi.sk_image_is_texture_backed (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a value indicating whether the image is backed by an image-generator or other source that creates (and caches) its pixels / texture on-demand.</summary>
	/// <value><see langword="true" /> if the image is lazily generated; otherwise, <see langword="false" />.</value>
	/// <remarks>If this method returns <see langword="false" />, then <see cref="M:CodeBrix.GraphicsCore.Skia.GfxImage.PeekPixels" /> will return <see langword="null" />.</remarks>
	public bool IsLazyGenerated {
		get {
			var result = SkiaApi.sk_image_is_lazy_generated (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	// ReadPixels

	/// <summary>Copies the pixels from this image into the destination buffer.</summary>
	/// <param name="dstInfo">The destination image information.</param>
	/// <param name="dstPixels">The destination pixel buffer.</param>
	/// <returns>Returns <see langword="true" /> on success; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool ReadPixels (GfxImageInfo dstInfo, IntPtr dstPixels) =>
		ReadPixels (dstInfo, dstPixels, dstInfo.RowBytes, 0, 0, GfxImageCachingHint.Allow);

	/// <summary>Copies the pixels from this image into the destination buffer.</summary>
	/// <param name="dstInfo">The destination image information.</param>
	/// <param name="dstPixels">The destination pixel buffer.</param>
	/// <param name="dstRowBytes">The number of bytes between rows in the destination buffer.</param>
	/// <returns>Returns <see langword="true" /> on success; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool ReadPixels (GfxImageInfo dstInfo, IntPtr dstPixels, int dstRowBytes) =>
		ReadPixels (dstInfo, dstPixels, dstRowBytes, 0, 0, GfxImageCachingHint.Allow);

	/// <summary>Copies the pixels from the image into the specified buffer.</summary>
	/// <param name="dstInfo">The image information describing the destination pixel buffer.</param>
	/// <param name="dstPixels">The pixel buffer to read the pixel data into.</param>
	/// <param name="dstRowBytes">The number of bytes in each row of in the destination buffer.</param>
	/// <param name="srcX">The source x-coordinate to start reading from.</param>
	/// <param name="srcY">The source y-coordinate to start reading from.</param>
	/// <returns>Returns <see langword="true" /> if the pixels were read, or <see langword="false" /> if there was an error.</returns>
	/// <remarks>This method may return <see langword="false" /> if the source rectangle [<paramref name="srcX" />, <paramref name="srcY" />, dstInfo.Width, dstInfo.Height] does not intersect the image, or if the color type/alpha type could not be converted to the destination types.</remarks>
	public bool ReadPixels (GfxImageInfo dstInfo, IntPtr dstPixels, int dstRowBytes, int srcX, int srcY) =>
		ReadPixels (dstInfo, dstPixels, dstRowBytes, srcX, srcY, GfxImageCachingHint.Allow);

	/// <summary>Copies the pixels from the image into the specified buffer.</summary>
	/// <param name="dstInfo">The image information describing the destination pixel buffer.</param>
	/// <param name="dstPixels">The pixel buffer to read the pixel data into.</param>
	/// <param name="dstRowBytes">The number of bytes in each row of in the destination buffer.</param>
	/// <param name="srcX">The source x-coordinate to start reading from.</param>
	/// <param name="srcY">The source y-coordinate to start reading from.</param>
	/// <param name="cachingHint">The caching hint to use for intermediate results.</param>
	/// <returns>Returns <see langword="true" /> if the pixels were read, or <see langword="false" /> if there was an error.</returns>
	/// <remarks>This method may return <see langword="false" /> if the source rectangle [<paramref name="srcX" />, <paramref name="srcY" />, dstInfo.Width, dstInfo.Height] does not intersect the image, or if the color type/alpha type could not be converted to the destination types.</remarks>
	public bool ReadPixels (GfxImageInfo dstInfo, IntPtr dstPixels, int dstRowBytes, int srcX, int srcY, GfxImageCachingHint cachingHint)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref dstInfo);
		var result = SkiaApi.sk_image_read_pixels (Handle, &cinfo, (void*)dstPixels, (IntPtr)dstRowBytes, srcX, srcY, cachingHint);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Copies the pixels from this image into the destination pixmap.</summary>
	/// <param name="pixmap">The pixmap to receive the pixel data.</param>
	/// <returns>Returns <see langword="true" /> on success; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool ReadPixels (GfxPixmap pixmap) =>
		ReadPixels (pixmap, 0, 0, GfxImageCachingHint.Allow);

	/// <summary>Copies the pixels from the image into the specified buffer.</summary>
	/// <param name="pixmap">The pixmap to read the pixel data into.</param>
	/// <param name="srcX">The source x-coordinate to start reading from.</param>
	/// <param name="srcY">The source y-coordinate to start reading from.</param>
	/// <returns>Returns <see langword="true" /> if the pixels were read, or <see langword="false" /> if there was an error.</returns>
	/// <remarks>This method may return <see langword="false" /> if the source rectangle [<paramref name="srcX" />, <paramref name="srcY" />, dst.Info.Width, dst.Info.Height] does not intersect the image, or if the color type/alpha type could not be converted to the destination types.</remarks>
	public bool ReadPixels (GfxPixmap pixmap, int srcX, int srcY) =>
		ReadPixels (pixmap, srcX, srcY, GfxImageCachingHint.Allow);

	/// <summary>Copies the pixels from the image into the specified buffer.</summary>
	/// <param name="pixmap">The pixmap to read the pixel data into.</param>
	/// <param name="srcX">The source x-coordinate to start reading from.</param>
	/// <param name="srcY">The source y-coordinate to start reading from.</param>
	/// <param name="cachingHint">The caching hint to use for intermediate results.</param>
	/// <returns>Returns <see langword="true" /> if the pixels were read, or <see langword="false" /> if there was an error.</returns>
	/// <remarks>This method may return <see langword="false" /> if the source rectangle [<paramref name="srcX" />, <paramref name="srcY" />, dst.Info.Width, dst.Info.Height] does not intersect the image, or if the color type/alpha type could not be converted to the destination types.</remarks>
	public bool ReadPixels (GfxPixmap pixmap, int srcX, int srcY, GfxImageCachingHint cachingHint)
	{
		if (pixmap == null)
			throw new ArgumentNullException (nameof (pixmap));

		var result = SkiaApi.sk_image_read_pixels_into_pixmap (Handle, pixmap.Handle, srcX, srcY, cachingHint);
		GC.KeepAlive (this);
		GC.KeepAlive (pixmap);
		return result;
	}

	// RequestReadPixels

	/// <summary>Asynchronously reads pixels from the image into a result delivered to a callback, using nearest sampling.</summary>
	/// <param name="info">The image info describing the desired size and format of the result.</param>
	/// <param name="srcRect">The rectangle of the image to read, in pixels.</param>
	/// <param name="callback">The callback invoked with the read result, or <see langword="null" /> if the read fails; the result is valid only for the duration of the call.</param>
	/// <remarks />
	public void RequestReadPixels (GfxImageInfo info, GfxRectI srcRect, Action<GfxImageReadPixelsResult> callback) =>
		RequestReadPixels (info, srcRect, GfxImageRescaleGamma.Src, GfxImageRescaleMode.Nearest, callback);

	/// <summary>Asynchronously reads and rescales pixels from the image into a result delivered to a callback.</summary>
	/// <param name="info">The image info describing the desired size and format of the result.</param>
	/// <param name="srcRect">The rectangle of the image to read, in pixels.</param>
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
			// Keep this image alive until the (possibly deferred) callback fires.
			GC.KeepAlive (this);
		};
		DelegateProxies.Create (handler, out _, out var ctx);

		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		SkiaApi.sk_image_async_rescale_and_read_pixels (Handle, &cinfo, &srcRect, rescaleGamma, rescaleMode, DelegateProxies.GfxImageAsyncReadPixelsProxy, (void*)ctx);
		GC.KeepAlive (this);
	}

	// ScalePixels

	/// <summary>Copies the pixels from this image into the destination pixmap, scaling the image if the dimensions differ.</summary>
	/// <param name="dst">The destination pixmap.</param>
	/// <param name="sampling">The sampling options to use when scaling.</param>
	/// <returns>Returns <see langword="true" /> on success; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool ScalePixels (GfxPixmap dst, GfxSamplingOptions sampling)
	{
		return ScalePixels (dst, sampling, GfxImageCachingHint.Allow);
	}

	/// <summary>Copies the pixels from this image into the destination pixmap, scaling the image if the dimensions differ.</summary>
	/// <param name="dst">The destination pixmap.</param>
	/// <param name="sampling">The sampling options to use when scaling.</param>
	/// <param name="cachingHint">The caching hint to use for intermediate results.</param>
	/// <returns>Returns <see langword="true" /> on success; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool ScalePixels (GfxPixmap dst, GfxSamplingOptions sampling, GfxImageCachingHint cachingHint)
	{
		if (dst == null)
			throw new ArgumentNullException (nameof (dst));
		var result = SkiaApi.sk_image_scale_pixels (Handle, dst.Handle, &sampling, cachingHint);
		GC.KeepAlive (this);
		GC.KeepAlive (dst);
		return result;
	}

	// Subset

	/// <summary>Returns a new image that is a subset of this image.</summary>
	/// <param name="subset">The rectangle indicating the subset to obtain.</param>
	/// <returns>Returns the new image, or <see langword="null" /> if there was an error or the rectangle does not intersect the image.</returns>
	/// <remarks>The underlying implementation may share the pixels, or it may make a copy.</remarks>
	public GfxImage Subset (GfxRectI subset)
	{
		var image = GetObject (SkiaApi.sk_image_make_subset_raster (Handle, &subset));
		GC.KeepAlive (this);
		return image;
	}

	// ToRasterImage

	/// <summary>Returns a raster-based image of the current image.</summary>
	/// <returns>Returns a raster-based copy of a texture image, or the same image if it already raster-based.</returns>
	/// <remarks />
	public GfxImage ToRasterImage () =>
		ToRasterImage (false);

	/// <summary>Returns a raster-backed image of the current image.</summary>
	/// <param name="ensurePixelData">Whether to ensure the image has pixel data.</param>
	/// <returns>Returns a raster image, or <see langword="null" /> if the conversion fails.</returns>
	/// <remarks>If the image is already raster-backed, it may return the same image.</remarks>
	public GfxImage ToRasterImage (bool ensurePixelData)
	{
		var image = ensurePixelData
			? GetObject (SkiaApi.sk_image_make_raster_image (Handle))
			: GetObject (SkiaApi.sk_image_make_non_texture_image (Handle));
		GC.KeepAlive (this);
		return image;
	}

	// ToTextureImage

	// Graphite-backed equivalents — Graphite has no separate "budgeted" knob
	// (tracking happens at the recorder/context level), so the API is narrower
	// than the Ganesh overloads that SkiaSharp also has (Ganesh is not part of CodeBrix.GraphicsCore).

	/// <summary>Returns a version of this image that is uploaded to the GPU as a Graphite-backed texture.</summary>
	/// <param name="recorder">The recorder to upload the image to.</param>
	/// <returns>A Graphite-backed <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public GfxImage ToTextureImage (GfxGpuRecorder recorder) =>
		ToTextureImage (recorder, this, false);

	/// <summary>Returns a version of this image that is uploaded to the GPU as a Graphite-backed texture, optionally with mipmaps.</summary>
	/// <param name="recorder">The recorder to upload the image to.</param>
	/// <param name="mipmapped"><see langword="true" /> to create the texture with mipmaps; otherwise, <see langword="false" />.</param>
	/// <returns>A Graphite-backed <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImage" />, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public GfxImage ToTextureImage (GfxGpuRecorder recorder, bool mipmapped) =>
		ToTextureImage (recorder, this, mipmapped);

	internal static GfxImage ToTextureImage (GfxGpuRecorder recorder, GfxImage image, bool mipmapped)
	{
		if (recorder == null)
			throw new ArgumentNullException (nameof (recorder));
		if (image == null)
			throw new ArgumentNullException (nameof (image));

		var texture = GetObject (SkiaApi.sk_graphite_image_make_texture (recorder.Handle, image.Handle, mipmapped));
		GC.KeepAlive (recorder);
		GC.KeepAlive (image);
		return texture;
	}

	// ApplyImageFilter

	/// <summary>Applies a given image filter to this image, and return the filtered result.</summary>
	/// <param name="filter">The filter to apply to the current image.</param>
	/// <param name="subset">The active portion of this image.</param>
	/// <param name="clipBounds">Constrains the device-space extent of the image to the given rectangle.</param>
	/// <param name="outSubset">The active portion of the resulting image.</param>
	/// <param name="outOffset">The amount to translate the resulting image relative to the source when it is drawn.</param>
	/// <returns>Returns the resulting image after the filter is applied, or <see langword="null" /> if the image could not be created or would be transparent black (#00000000).</returns>
	/// <remarks />
	public GfxImage ApplyImageFilter (GfxImageFilter filter, GfxRectI subset, GfxRectI clipBounds, out GfxRectI outSubset, out GfxPoint outOffset)
	{
		var image = ApplyImageFilter (filter, subset, clipBounds, out outSubset, out GfxPointI outOffsetActual);
		outOffset = outOffsetActual;
		return image;
	}

	/// <summary>Applies a given image filter to this image, and return the filtered result.</summary>
	/// <param name="filter">The filter to apply to the current image.</param>
	/// <param name="subset">The active portion of this image.</param>
	/// <param name="clipBounds">Constrains the device-space extent of the image to the given rectangle.</param>
	/// <param name="outSubset">The active portion of the resulting image.</param>
	/// <param name="outOffset">The amount to translate the resulting image relative to the source when it is drawn.</param>
	/// <returns>Returns the resulting image after the filter is applied, or <see langword="null" /> if the image could not be created or would be transparent black (#00000000).</returns>
	/// <remarks />
	public GfxImage ApplyImageFilter (GfxImageFilter filter, GfxRectI subset, GfxRectI clipBounds, out GfxRectI outSubset, out GfxPointI outOffset)
	{
		if (filter == null)
			throw new ArgumentNullException (nameof (filter));

		fixed (GfxRectI* os = &outSubset)
		fixed (GfxPointI* oo = &outOffset) {
			var image = GetObject (SkiaApi.sk_image_make_with_filter_raster (Handle, filter.Handle, &subset, &clipBounds, os, oo));
			GC.KeepAlive (this);
			GC.KeepAlive (filter);
			return image;
		}
	}

	internal static GfxImage GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxImage (h, o));
}
