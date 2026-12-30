using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorspace_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_pixmap.h

	// void sk_color_get_bit_shift(int* a, int* r, int* g, int* b)
	internal static void sk_color_get_bit_shift (Int32* a, Int32* r, Int32* g, Int32* b) =>
		Backend.sk_color_get_bit_shift (a, r, g, b);

	// sk_pmcolor_t sk_color_premultiply(const sk_color_t color)
	internal static UInt32 sk_color_premultiply (UInt32 color) =>
		Backend.sk_color_premultiply (color);

	// void sk_color_premultiply_array(const sk_color_t* colors, int size, sk_pmcolor_t* pmcolors)
	internal static void sk_color_premultiply_array (UInt32* colors, Int32 size, UInt32* pmcolors) =>
		Backend.sk_color_premultiply_array (colors, size, pmcolors);

	// sk_color_t sk_color_unpremultiply(const sk_pmcolor_t pmcolor)
	internal static UInt32 sk_color_unpremultiply (UInt32 pmcolor) =>
		Backend.sk_color_unpremultiply (pmcolor);

	// void sk_color_unpremultiply_array(const sk_pmcolor_t* pmcolors, int size, sk_color_t* colors)
	internal static void sk_color_unpremultiply_array (UInt32* pmcolors, Int32 size, UInt32* colors) =>
		Backend.sk_color_unpremultiply_array (pmcolors, size, colors);

	// bool sk_jpegencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_jpegencoder_options_t* options)
	internal static bool sk_jpegencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxJpegEncoderOptions* options) =>
		Backend.sk_jpegencoder_encode (NativeHandle.Live (dst, "GfxWStream"), NativeHandle.Live (src, "GfxPixmap"), options);

	// bool sk_pixmap_compute_is_opaque(const sk_pixmap_t* cpixmap)
	internal static bool sk_pixmap_compute_is_opaque (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_compute_is_opaque (NativeHandle.Live (cpixmap, "GfxPixmap"));

	// void sk_pixmap_destructor(sk_pixmap_t* cpixmap)
	internal static void sk_pixmap_destructor (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_destructor (cpixmap);

	// bool sk_pixmap_erase_color(const sk_pixmap_t* cpixmap, sk_color_t color, const sk_irect_t* subset)
	internal static bool sk_pixmap_erase_color (sk_pixmap_t cpixmap, UInt32 color, GfxRectI* subset) =>
		Backend.sk_pixmap_erase_color (NativeHandle.Live (cpixmap, "GfxPixmap"), color, subset);

	// bool sk_pixmap_erase_color4f(const sk_pixmap_t* cpixmap, const sk_color4f_t* color, const sk_irect_t* subset)
	internal static bool sk_pixmap_erase_color4f (sk_pixmap_t cpixmap, GfxColorF* color, GfxRectI* subset) =>
		Backend.sk_pixmap_erase_color4f (NativeHandle.Live (cpixmap, "GfxPixmap"), color, subset);

	// bool sk_pixmap_extract_subset(const sk_pixmap_t* cpixmap, sk_pixmap_t* result, const sk_irect_t* subset)
	internal static bool sk_pixmap_extract_subset (sk_pixmap_t cpixmap, sk_pixmap_t result, GfxRectI* subset) =>
		Backend.sk_pixmap_extract_subset (NativeHandle.Live (cpixmap, "GfxPixmap"), NativeHandle.Live (result, "GfxPixmap"), subset);

	// sk_colorspace_t* sk_pixmap_get_colorspace(const sk_pixmap_t* cpixmap)
	internal static sk_colorspace_t sk_pixmap_get_colorspace (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_get_colorspace (NativeHandle.Live (cpixmap, "GfxPixmap"));

	// void sk_pixmap_get_info(const sk_pixmap_t* cpixmap, sk_imageinfo_t* cinfo)
	internal static void sk_pixmap_get_info (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo) =>
		Backend.sk_pixmap_get_info (NativeHandle.Live (cpixmap, "GfxPixmap"), cinfo);

	// float sk_pixmap_get_pixel_alphaf(const sk_pixmap_t* cpixmap, int x, int y)
	internal static Single sk_pixmap_get_pixel_alphaf (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Backend.sk_pixmap_get_pixel_alphaf (NativeHandle.Live (cpixmap, "GfxPixmap"), x, y);

	// sk_color_t sk_pixmap_get_pixel_color(const sk_pixmap_t* cpixmap, int x, int y)
	internal static UInt32 sk_pixmap_get_pixel_color (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Backend.sk_pixmap_get_pixel_color (NativeHandle.Live (cpixmap, "GfxPixmap"), x, y);

	// void sk_pixmap_get_pixel_color4f(const sk_pixmap_t* cpixmap, int x, int y, sk_color4f_t* color)
	internal static void sk_pixmap_get_pixel_color4f (sk_pixmap_t cpixmap, Int32 x, Int32 y, GfxColorF* color) =>
		Backend.sk_pixmap_get_pixel_color4f (NativeHandle.Live (cpixmap, "GfxPixmap"), x, y, color);

	// size_t sk_pixmap_get_row_bytes(const sk_pixmap_t* cpixmap)
	internal static IntPtr sk_pixmap_get_row_bytes (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_get_row_bytes (NativeHandle.Live (cpixmap, "GfxPixmap"));

	// void* sk_pixmap_get_writable_addr(const sk_pixmap_t* cpixmap)
	internal static void* sk_pixmap_get_writable_addr (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_get_writable_addr (NativeHandle.Live (cpixmap, "GfxPixmap"));

	// void* sk_pixmap_get_writeable_addr_with_xy(const sk_pixmap_t* cpixmap, int x, int y)
	internal static void* sk_pixmap_get_writeable_addr_with_xy (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		Backend.sk_pixmap_get_writeable_addr_with_xy (NativeHandle.Live (cpixmap, "GfxPixmap"), x, y);

	// sk_pixmap_t* sk_pixmap_new()
	internal static sk_pixmap_t sk_pixmap_new () =>
		Backend.sk_pixmap_new ();

	// sk_pixmap_t* sk_pixmap_new_with_params(const sk_imageinfo_t* cinfo, const void* addr, size_t rowBytes)
	internal static sk_pixmap_t sk_pixmap_new_with_params (GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		Backend.sk_pixmap_new_with_params (cinfo, addr, rowBytes);

	// bool sk_pixmap_read_pixels(const sk_pixmap_t* cpixmap, const sk_imageinfo_t* dstInfo, void* dstPixels, size_t dstRowBytes, int srcX, int srcY)
	internal static bool sk_pixmap_read_pixels (sk_pixmap_t cpixmap, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		Backend.sk_pixmap_read_pixels (NativeHandle.Live (cpixmap, "GfxPixmap"), dstInfo, dstPixels, dstRowBytes, srcX, srcY);

	// void sk_pixmap_reset(sk_pixmap_t* cpixmap)
	internal static void sk_pixmap_reset (sk_pixmap_t cpixmap) =>
		Backend.sk_pixmap_reset (NativeHandle.Live (cpixmap, "GfxPixmap"));

	// void sk_pixmap_reset_with_params(sk_pixmap_t* cpixmap, const sk_imageinfo_t* cinfo, const void* addr, size_t rowBytes)
	internal static void sk_pixmap_reset_with_params (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		Backend.sk_pixmap_reset_with_params (NativeHandle.Live (cpixmap, "GfxPixmap"), cinfo, addr, rowBytes);

	// bool sk_pixmap_scale_pixels(const sk_pixmap_t* cpixmap, const sk_pixmap_t* dst, const sk_sampling_options_t* sampling)
	internal static bool sk_pixmap_scale_pixels (sk_pixmap_t cpixmap, sk_pixmap_t dst, GfxSamplingOptions* sampling) =>
		Backend.sk_pixmap_scale_pixels (NativeHandle.Live (cpixmap, "GfxPixmap"), NativeHandle.Live (dst, "GfxPixmap"), sampling);

	// void sk_pixmap_set_colorspace(sk_pixmap_t* cpixmap, sk_colorspace_t* colorspace)
	internal static void sk_pixmap_set_colorspace (sk_pixmap_t cpixmap, sk_colorspace_t colorspace) =>
		Backend.sk_pixmap_set_colorspace (NativeHandle.Live (cpixmap, "GfxPixmap"), NativeHandle.Live (colorspace, "GfxColorSpace"));

	// bool sk_pngencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_pngencoder_options_t* options)
	internal static bool sk_pngencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxPngEncoderOptions* options) =>
		Backend.sk_pngencoder_encode (NativeHandle.Live (dst, "GfxWStream"), NativeHandle.Live (src, "GfxPixmap"), options);

	// void sk_swizzle_swap_rb(uint32_t* dest, const uint32_t* src, int count)
	internal static void sk_swizzle_swap_rb (UInt32* dest, UInt32* src, Int32 count) =>
		Backend.sk_swizzle_swap_rb (dest, src, count);

	// bool sk_webpencoder_encode(sk_wstream_t* dst, const sk_pixmap_t* src, const sk_webpencoder_options_t* options)
	internal static bool sk_webpencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxWebpEncoderOptions* options) =>
		Backend.sk_webpencoder_encode (dst, NativeHandle.Live (src, "GfxPixmap"), options);

	// bool sk_webpencoder_encode_animated(sk_wstream_t* dst, const sk_webpencoder_frame_t* src, int count, const sk_webpencoder_options_t* options)
	internal static bool sk_webpencoder_encode_animated (sk_wstream_t dst, GfxWebpEncoderFrameNative* src, Int32 count, GfxWebpEncoderOptions* options) =>
		Backend.sk_webpencoder_encode_animated (NativeHandle.Live (dst, "GfxWStream"), src, count, options);

	#endregion

}
