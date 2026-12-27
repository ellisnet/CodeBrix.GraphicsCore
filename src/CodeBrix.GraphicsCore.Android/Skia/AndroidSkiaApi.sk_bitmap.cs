using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_bitmap_new () =>
		HandleTable.Own (new S.SKBitmap ());

	internal override void sk_bitmap_destructor (IntPtr cbitmap) =>
		HandleTable.Release (cbitmap);

	internal override void sk_bitmap_get_info (IntPtr cbitmap, GfxImageInfoNative* info) =>
		Write (info, Bitmap (cbitmap), static bitmap => bitmap.Info);

	internal override void* sk_bitmap_get_pixels (IntPtr cbitmap, IntPtr* length)
	{
		IntPtr pixels = Bitmap (cbitmap).GetPixels (out IntPtr size);
		*length = size;
		return (void*)pixels;
	}

	internal override IntPtr sk_bitmap_get_row_bytes (IntPtr cbitmap) =>
		Bitmap (cbitmap).RowBytes;

	internal override IntPtr sk_bitmap_get_byte_count (IntPtr cbitmap) =>
		Bitmap (cbitmap).ByteCount;

	internal override void* sk_bitmap_get_addr (IntPtr cbitmap, int x, int y) =>
		(void*)Bitmap (cbitmap).GetAddress (x, y);

	internal override uint sk_bitmap_get_pixel_color (IntPtr cbitmap, int x, int y) =>
		(uint)Bitmap (cbitmap).GetPixel (x, y);

	internal override void sk_bitmap_get_pixel_colors (IntPtr cbitmap, uint* colors)
	{
		S.SKColor[] pixels = Bitmap (cbitmap).Pixels;
		pixels.CopyTo (new Span<S.SKColor> (colors, pixels.Length));
	}

	internal override void sk_bitmap_erase (IntPtr cbitmap, uint color) =>
		Bitmap (cbitmap).Erase (color);

	internal override void sk_bitmap_erase_rect (IntPtr cbitmap, uint color, GfxRectI* rect) =>
		Bitmap (cbitmap).Erase (color, *(S.SKRectI*)rect);

	internal override bool sk_bitmap_extract_alpha (IntPtr cbitmap, IntPtr dst, IntPtr paint, GfxPointI* offset)
	{
		bool extracted = Bitmap (cbitmap).ExtractAlpha (Bitmap (dst), Paint (paint), out S.SKPointI point);
		if (offset != null) *(S.SKPointI*)offset = point;
		return extracted;
	}

	internal override bool sk_bitmap_extract_subset (IntPtr cbitmap, IntPtr dst, GfxRectI* subset) =>
		Bitmap (cbitmap).ExtractSubset (Bitmap (dst), *(S.SKRectI*)subset);

	internal override bool sk_bitmap_install_pixels (IntPtr cbitmap, GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, void* releaseProc, void* context) =>
		Bitmap (cbitmap).InstallPixels (ImageInfo (cinfo), (IntPtr)pixels, Size (rowBytes), releaseProc == null ? null : new S.SKBitmapReleaseDelegate (new NativeRelease (releaseProc, context).Invoke));

	internal override bool sk_bitmap_install_pixels_with_pixmap (IntPtr cbitmap, IntPtr cpixmap) =>
		Bitmap (cbitmap).InstallPixels (Pixmap (cpixmap));

	internal override bool sk_bitmap_is_immutable (IntPtr cbitmap) =>
		Bitmap (cbitmap).IsImmutable;

	internal override bool sk_bitmap_is_null (IntPtr cbitmap) =>
		Bitmap (cbitmap).IsNull;

	internal override IntPtr sk_bitmap_make_shader (IntPtr cbitmap, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		HandleTable.Own (cmatrix == null
			? Bitmap (cbitmap).ToShader ((S.SKShaderTileMode)tmx, (S.SKShaderTileMode)tmy, *(S.SKSamplingOptions*)sampling)
			: Bitmap (cbitmap).ToShader ((S.SKShaderTileMode)tmx, (S.SKShaderTileMode)tmy, *(S.SKSamplingOptions*)sampling, *(S.SKMatrix*)cmatrix));

	internal override void sk_bitmap_notify_pixels_changed (IntPtr cbitmap) =>
		Bitmap (cbitmap).NotifyPixelsChanged ();

	internal override bool sk_bitmap_peek_pixels (IntPtr cbitmap, IntPtr cpixmap) =>
		Bitmap (cbitmap).PeekPixels (Pixmap (cpixmap));

	internal override bool sk_bitmap_ready_to_draw (IntPtr cbitmap) =>
		Bitmap (cbitmap).ReadyToDraw;

	internal override void sk_bitmap_reset (IntPtr cbitmap) =>
		Bitmap (cbitmap).Reset ();

	internal override void sk_bitmap_set_immutable (IntPtr cbitmap) =>
		Bitmap (cbitmap).SetImmutable ();

	internal override bool sk_bitmap_try_alloc_pixels (IntPtr cbitmap, GfxImageInfoNative* requestedInfo, IntPtr rowBytes) =>
		Bitmap (cbitmap).TryAllocPixels (ImageInfo (requestedInfo), Size (rowBytes));

	internal override bool sk_bitmap_try_alloc_pixels_with_flags (IntPtr cbitmap, GfxImageInfoNative* requestedInfo, uint flags) =>
		Bitmap (cbitmap).TryAllocPixels (ImageInfo (requestedInfo), (S.SKBitmapAllocFlags)flags);

	internal override void sk_bitmap_set_pixels (IntPtr cbitmap, void* pixels) =>
		Bitmap (cbitmap).SetPixels ((IntPtr)pixels);

	// SkiaSharp has no such method. Exchanging the two objects behind the handles is the same for the main library.
	internal override void sk_bitmap_swap (IntPtr cbitmap, IntPtr cother) =>
		HandleTable.Swap (cbitmap, cother);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override ushort* sk_bitmap_get_addr_16 (IntPtr cbitmap, int x, int y) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint* sk_bitmap_get_addr_32 (IntPtr cbitmap, int x, int y) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte* sk_bitmap_get_addr_8 (IntPtr cbitmap, int x, int y) =>
		throw NotOnAndroid.Operation ();
}
