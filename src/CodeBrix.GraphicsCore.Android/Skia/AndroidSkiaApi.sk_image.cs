using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_image_async_rescale_and_read_pixels (IntPtr image, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Image (image).RequestReadPixels (ImageInfo (dstInfo), *(S.SKRectI*)srcRect, (S.SKImageRescaleGamma)rescaleGamma, (S.SKImageRescaleMode)rescaleMode, PixelsRead (callback, context));

	internal override int sk_image_async_read_result_get_count (IntPtr result) =>
		HandleTable.Get<S.SKImageReadPixelsResult> (result).PlaneCount;

	internal override void* sk_image_async_read_result_get_data (IntPtr result, int planeIndex) =>
		Unsafe.AsPointer (ref MemoryMarshal.GetReference (HandleTable.Get<S.SKImageReadPixelsResult> (result).GetPlaneData (planeIndex)));

	internal override IntPtr sk_image_async_read_result_get_row_bytes (IntPtr result, int planeIndex) =>
		HandleTable.Get<S.SKImageReadPixelsResult> (result).GetPlaneRowBytes (planeIndex);

	/// <summary>Passes the result of an asynchronous reading on to the main library, which reads it during the call only.</summary>
	private static Action<S.SKImageReadPixelsResult> PixelsRead (void* callback, void* context)
	{
		delegate* unmanaged[Cdecl]<void*, IntPtr, void> proc = (delegate* unmanaged[Cdecl]<void*, IntPtr, void>)callback;
		return result => {
			using HandleTable.BorrowedHandle borrowed = HandleTable.Borrow (result);
			proc (context, borrowed.Handle);
		};
	}

	internal override IntPtr sk_image_new_from_picture (IntPtr picture, GfxSizeI* dimensions, GfxMatrix* cmatrix, IntPtr paint, bool useFloatingPointBitDepth, IntPtr colorSpace, IntPtr props)
	{
		if (useFloatingPointBitDepth) throw NotOnAndroid.With ("a floating-point bit depth");
		if (props != IntPtr.Zero) throw NotOnAndroid.With ("surface properties");
		if (colorSpace == IntPtr.Zero || !ColorSpace (colorSpace).IsSrgb) throw NotOnAndroid.With ("a color space other than sRGB");
		S.SKMatrix matrix = cmatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)cmatrix;
		return Holding (HandleTable.Own (S.SKImage.FromPicture (Picture (picture), *(S.SKSizeI*)dimensions, matrix, Paint (paint))), picture, paint);
	}

	internal override IntPtr sk_image_new_from_bitmap (IntPtr cbitmap) =>
		HandleTable.Own (S.SKImage.FromBitmap (Bitmap (cbitmap)));

	internal override IntPtr sk_image_new_from_encoded (IntPtr cdata) =>
		HandleTable.Own (S.SKImage.FromEncodedData (Data (cdata)));

	internal override IntPtr sk_image_new_raster_copy (GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes) =>
		HandleTable.Own (S.SKImage.FromPixelCopy (ImageInfo (cinfo), (IntPtr)pixels, Size (rowBytes)));

	internal override IntPtr sk_image_new_raster_copy_with_pixmap (IntPtr pixmap) =>
		HandleTable.Own (S.SKImage.FromPixelCopy (Pixmap (pixmap)));

	internal override IntPtr sk_image_new_raster_data (GfxImageInfoNative* cinfo, IntPtr pixels, IntPtr rowBytes) =>
		HandleTable.Own (S.SKImage.FromPixels (ImageInfo (cinfo), Data (pixels), Size (rowBytes)));

	internal override IntPtr sk_image_new_raster (IntPtr pixmap, void* releaseProc, void* context) =>
		HandleTable.Own (S.SKImage.FromPixels (Pixmap (pixmap), releaseProc == null ? null : new S.SKImageRasterReleaseDelegate (new NativeRelease (releaseProc, context).Invoke)));

	internal override GfxAlphaType sk_image_get_alpha_type (IntPtr image) =>
		(GfxAlphaType)Image (image).AlphaType;

	internal override GfxColorTypeNative sk_image_get_color_type (IntPtr image) =>
		ColorType (Image (image).ColorType);

	internal override IntPtr sk_image_get_colorspace (IntPtr image) =>
		HandleTable.Own (Image (image), static of => of.ColorSpace);

	internal override int sk_image_get_height (IntPtr cimage) =>
		Image (cimage).Height;

	internal override int sk_image_get_width (IntPtr cimage) =>
		Image (cimage).Width;

	internal override uint sk_image_get_unique_id (IntPtr cimage) =>
		Image (cimage).UniqueId;

	internal override bool sk_image_is_alpha_only (IntPtr image) =>
		Image (image).IsAlphaOnly;

	internal override bool sk_image_is_lazy_generated (IntPtr image) =>
		Image (image).IsLazyGenerated;

	internal override bool sk_image_is_texture_backed (IntPtr image) =>
		Image (image).IsTextureBacked;

	internal override IntPtr sk_image_make_raster_image (IntPtr cimage) =>
		HandleTable.Own (Image (cimage), static of => of.ToRasterImage (ensurePixelData: true));

	internal override IntPtr sk_image_make_non_texture_image (IntPtr cimage) =>
		HandleTable.Own (Image (cimage), static of => of.ToRasterImage (ensurePixelData: false));

	internal override IntPtr sk_image_make_subset_raster (IntPtr cimage, GfxRectI* subset) =>
		HandleTable.Own ((Image: Image (cimage), Subset: *(S.SKRectI*)subset), static of => of.Image.Subset (of.Subset));

	internal override IntPtr sk_image_make_shader (IntPtr image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Holding (HandleTable.Own (Image (image).ToShader ((S.SKShaderTileMode)tileX, (S.SKShaderTileMode)tileY, *(S.SKSamplingOptions*)sampling, cmatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)cmatrix)), image);

	internal override IntPtr sk_image_make_raw_shader (IntPtr image, GfxShaderTileMode tileX, GfxShaderTileMode tileY, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Holding (HandleTable.Own (Image (image).ToRawShader ((S.SKShaderTileMode)tileX, (S.SKShaderTileMode)tileY, *(S.SKSamplingOptions*)sampling, cmatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)cmatrix)), image);

	internal override bool sk_image_peek_pixels (IntPtr image, IntPtr pixmap) =>
		Image (image).PeekPixels (Pixmap (pixmap));

	internal override bool sk_image_read_pixels (IntPtr image, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, int srcX, int srcY, GfxImageCachingHint cachingHint) =>
		Image (image).ReadPixels (ImageInfo (dstInfo), (IntPtr)dstPixels, Size (dstRowBytes), srcX, srcY, (S.SKImageCachingHint)cachingHint);

	internal override bool sk_image_read_pixels_into_pixmap (IntPtr image, IntPtr dst, int srcX, int srcY, GfxImageCachingHint cachingHint) =>
		Image (image).ReadPixels (Pixmap (dst), srcX, srcY, (S.SKImageCachingHint)cachingHint);

	internal override bool sk_image_scale_pixels (IntPtr image, IntPtr dst, GfxSamplingOptions* sampling, GfxImageCachingHint cachingHint) =>
		Image (image).ScalePixels (Pixmap (dst), *(S.SKSamplingOptions*)sampling, (S.SKImageCachingHint)cachingHint);

	internal override IntPtr sk_image_ref_encoded (IntPtr cimage) =>
		HandleTable.Own (Image (cimage), static of => of.EncodedData);

	internal override IntPtr sk_image_make_with_filter_raster (IntPtr cimage, IntPtr filter, GfxRectI* subset, GfxRectI* clipBounds, GfxRectI* outSubset, GfxPointI* outOffset)
	{
		S.SKImage filtered = Image (cimage).ApplyImageFilter (ImageFilter (filter), *(S.SKRectI*)subset, *(S.SKRectI*)clipBounds, out *(S.SKRectI*)outSubset, out *(S.SKPointI*)outOffset);
		return HandleTable.Own (filtered);
	}

	internal override void sk_image_ref (IntPtr cimage) =>
		HandleTable.AddReference (cimage);

	internal override void sk_image_unref (IntPtr cimage) =>
		HandleTable.Release (cimage);
}
