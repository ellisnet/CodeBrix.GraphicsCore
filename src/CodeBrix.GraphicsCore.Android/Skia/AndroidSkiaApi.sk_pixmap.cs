using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override bool sk_webpencoder_encode_animated (IntPtr dst, GfxWebpEncoderFrameNative* src, int count, GfxWebpEncoderOptions* options)
	{
		S.SKWebpEncoderFrame[] frames = new S.SKWebpEncoderFrame[count];
		for (int i = 0; i < count; i++)
			frames[i] = new S.SKWebpEncoderFrame (Pixmap (src[i].pixmap), TimeSpan.FromMilliseconds (src[i].duration));
		return S.SKWebpEncoder.EncodeAnimated (WStream (dst), frames, *(S.SKWebpEncoderOptions*)options);
	}

	internal override IntPtr sk_pixmap_new () =>
		HandleTable.Own (new S.SKPixmap ());

	internal override IntPtr sk_pixmap_new_with_params (GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		HandleTable.Own (new S.SKPixmap (ImageInfo (cinfo), (IntPtr)addr, Size (rowBytes)));

	internal override void sk_pixmap_destructor (IntPtr cpixmap) =>
		HandleTable.Release (cpixmap);

	internal override void sk_pixmap_reset (IntPtr cpixmap) =>
		Pixmap (cpixmap).Reset ();

	internal override void sk_pixmap_reset_with_params (IntPtr cpixmap, GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		Pixmap (cpixmap).Reset (ImageInfo (cinfo), (IntPtr)addr, Size (rowBytes));

	internal override void sk_pixmap_get_info (IntPtr cpixmap, GfxImageInfoNative* cinfo) =>
		Write (cinfo, Pixmap (cpixmap), static pixmap => pixmap.Info);

	internal override IntPtr sk_pixmap_get_row_bytes (IntPtr cpixmap) =>
		Pixmap (cpixmap).RowBytes;

	internal override IntPtr sk_pixmap_get_colorspace (IntPtr cpixmap) =>
		HandleTable.Own (Pixmap (cpixmap), static pixmap => pixmap.ColorSpace);

	internal override void* sk_pixmap_get_writable_addr (IntPtr cpixmap) =>
		(void*)Pixmap (cpixmap).GetPixels ();

	internal override void* sk_pixmap_get_writeable_addr_with_xy (IntPtr cpixmap, int x, int y) =>
		(void*)Pixmap (cpixmap).GetPixels (x, y);

	internal override uint sk_pixmap_get_pixel_color (IntPtr cpixmap, int x, int y) =>
		(uint)Pixmap (cpixmap).GetPixelColor (x, y);

	internal override void sk_pixmap_get_pixel_color4f (IntPtr cpixmap, int x, int y, GfxColorF* color) =>
		*(S.SKColorF*)color = Pixmap (cpixmap).GetPixelColorF (x, y);

	internal override float sk_pixmap_get_pixel_alphaf (IntPtr cpixmap, int x, int y) =>
		Pixmap (cpixmap).GetPixelAlpha (x, y);

	internal override bool sk_pixmap_compute_is_opaque (IntPtr cpixmap) =>
		Pixmap (cpixmap).ComputeIsOpaque ();

	internal override bool sk_pixmap_erase_color (IntPtr cpixmap, uint color, GfxRectI* subset) =>
		subset == null ? Pixmap (cpixmap).Erase (new S.SKColor (color)) : Pixmap (cpixmap).Erase (new S.SKColor (color), *(S.SKRectI*)subset);

	internal override bool sk_pixmap_erase_color4f (IntPtr cpixmap, GfxColorF* color, GfxRectI* subset) =>
		subset == null ? Pixmap (cpixmap).Erase (*(S.SKColorF*)color) : Pixmap (cpixmap).Erase (*(S.SKColorF*)color, *(S.SKRectI*)subset);

	internal override bool sk_pixmap_extract_subset (IntPtr cpixmap, IntPtr result, GfxRectI* subset) =>
		Pixmap (cpixmap).ExtractSubset (Pixmap (result), *(S.SKRectI*)subset);

	internal override bool sk_pixmap_read_pixels (IntPtr cpixmap, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, int srcX, int srcY) =>
		Pixmap (cpixmap).ReadPixels (ImageInfo (dstInfo), (IntPtr)dstPixels, Size (dstRowBytes), srcX, srcY);

	internal override bool sk_pixmap_scale_pixels (IntPtr cpixmap, IntPtr dst, GfxSamplingOptions* sampling) =>
		Pixmap (cpixmap).ScalePixels (Pixmap (dst), *(S.SKSamplingOptions*)sampling);

	internal override bool sk_jpegencoder_encode (IntPtr dst, IntPtr src, GfxJpegEncoderOptions* options) =>
		Pixmap (src).Encode (WStream (dst), *(S.SKJpegEncoderOptions*)options);

	internal override bool sk_pngencoder_encode (IntPtr dst, IntPtr src, GfxPngEncoderOptions* options) =>
		Pixmap (src).Encode (WStream (dst), *(S.SKPngEncoderOptions*)options);

	internal override bool sk_webpencoder_encode (IntPtr dst, IntPtr src, GfxWebpEncoderOptions* options) =>
		Pixmap (src).Encode (WStream (dst), *(S.SKWebpEncoderOptions*)options);

	internal override void sk_color_get_bit_shift (int* a, int* r, int* g, int* b)
	{
		*a = S.SKImageInfo.PlatformColorAlphaShift;
		*r = S.SKImageInfo.PlatformColorRedShift;
		*g = S.SKImageInfo.PlatformColorGreenShift;
		*b = S.SKImageInfo.PlatformColorBlueShift;
	}

	internal override void sk_color_premultiply_array (uint* colors, int size, uint* pmcolors)
	{
		for (int i = 0; i < size; i++)
			pmcolors[i] = (uint)S.SKPMColor.PreMultiply (new S.SKColor (colors[i]));
	}

	internal override void sk_color_unpremultiply_array (uint* pmcolors, int size, uint* colors)
	{
		for (int i = 0; i < size; i++)
			colors[i] = (uint)S.SKPMColor.UnPreMultiply (new S.SKPMColor (pmcolors[i]));
	}

	internal override void sk_swizzle_swap_rb (uint* dest, uint* src, int count) =>
		S.SKSwizzle.SwapRedBlue ((IntPtr)dest, (IntPtr)src, count);

	internal override uint sk_color_premultiply (uint color) =>
		(uint)S.SKPMColor.PreMultiply (new S.SKColor (color));

	internal override uint sk_color_unpremultiply (uint pmcolor) =>
		(uint)S.SKPMColor.UnPreMultiply (new S.SKPMColor (pmcolor));

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_pixmap_set_colorspace (IntPtr cpixmap, IntPtr colorspace) =>
		throw NotOnAndroid.Operation ();
}
