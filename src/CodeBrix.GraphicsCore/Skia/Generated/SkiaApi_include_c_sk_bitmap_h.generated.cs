using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_bitmap_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_bitmap.h

	// void sk_bitmap_destructor(sk_bitmap_t* cbitmap)
	internal static void sk_bitmap_destructor (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_destructor (cbitmap);

	// void sk_bitmap_erase(sk_bitmap_t* cbitmap, sk_color_t color)
	internal static void sk_bitmap_erase (sk_bitmap_t cbitmap, UInt32 color) =>
		Backend.sk_bitmap_erase (NativeHandle.Live (cbitmap, "GfxBitmap"), color);

	// void sk_bitmap_erase_rect(sk_bitmap_t* cbitmap, sk_color_t color, sk_irect_t* rect)
	internal static void sk_bitmap_erase_rect (sk_bitmap_t cbitmap, UInt32 color, GfxRectI* rect) =>
		Backend.sk_bitmap_erase_rect (NativeHandle.Live (cbitmap, "GfxBitmap"), color, rect);

	// bool sk_bitmap_extract_alpha(sk_bitmap_t* cbitmap, sk_bitmap_t* dst, const sk_paint_t* paint, sk_ipoint_t* offset)
	internal static bool sk_bitmap_extract_alpha (sk_bitmap_t cbitmap, sk_bitmap_t dst, sk_paint_t paint, GfxPointI* offset) =>
		Backend.sk_bitmap_extract_alpha (NativeHandle.Live (cbitmap, "GfxBitmap"), NativeHandle.Live (dst, "GfxBitmap"), paint, offset);

	// bool sk_bitmap_extract_subset(sk_bitmap_t* cbitmap, sk_bitmap_t* dst, sk_irect_t* subset)
	internal static bool sk_bitmap_extract_subset (sk_bitmap_t cbitmap, sk_bitmap_t dst, GfxRectI* subset) =>
		Backend.sk_bitmap_extract_subset (NativeHandle.Live (cbitmap, "GfxBitmap"), dst, subset);

	// void* sk_bitmap_get_addr(sk_bitmap_t* cbitmap, int x, int y)
	internal static void* sk_bitmap_get_addr (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Backend.sk_bitmap_get_addr (NativeHandle.Live (cbitmap, "GfxBitmap"), x, y);

	// uint16_t* sk_bitmap_get_addr_16(sk_bitmap_t* cbitmap, int x, int y)
	internal static UInt16* sk_bitmap_get_addr_16 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Backend.sk_bitmap_get_addr_16 (NativeHandle.Live (cbitmap, "GfxBitmap"), x, y);

	// uint32_t* sk_bitmap_get_addr_32(sk_bitmap_t* cbitmap, int x, int y)
	internal static UInt32* sk_bitmap_get_addr_32 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Backend.sk_bitmap_get_addr_32 (NativeHandle.Live (cbitmap, "GfxBitmap"), x, y);

	// uint8_t* sk_bitmap_get_addr_8(sk_bitmap_t* cbitmap, int x, int y)
	internal static Byte* sk_bitmap_get_addr_8 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Backend.sk_bitmap_get_addr_8 (NativeHandle.Live (cbitmap, "GfxBitmap"), x, y);

	// size_t sk_bitmap_get_byte_count(sk_bitmap_t* cbitmap)
	internal static IntPtr sk_bitmap_get_byte_count (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_get_byte_count (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// void sk_bitmap_get_info(sk_bitmap_t* cbitmap, sk_imageinfo_t* info)
	internal static void sk_bitmap_get_info (sk_bitmap_t cbitmap, GfxImageInfoNative* info) =>
		Backend.sk_bitmap_get_info (NativeHandle.Live (cbitmap, "GfxBitmap"), info);

	// sk_color_t sk_bitmap_get_pixel_color(sk_bitmap_t* cbitmap, int x, int y)
	internal static UInt32 sk_bitmap_get_pixel_color (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		Backend.sk_bitmap_get_pixel_color (NativeHandle.Live (cbitmap, "GfxBitmap"), x, y);

	// void sk_bitmap_get_pixel_colors(sk_bitmap_t* cbitmap, sk_color_t* colors)
	internal static void sk_bitmap_get_pixel_colors (sk_bitmap_t cbitmap, UInt32* colors) =>
		Backend.sk_bitmap_get_pixel_colors (NativeHandle.Live (cbitmap, "GfxBitmap"), colors);

	// void* sk_bitmap_get_pixels(sk_bitmap_t* cbitmap, size_t* length)
	internal static void* sk_bitmap_get_pixels (sk_bitmap_t cbitmap, IntPtr* length) =>
		Backend.sk_bitmap_get_pixels (NativeHandle.Live (cbitmap, "GfxBitmap"), length);

	// size_t sk_bitmap_get_row_bytes(sk_bitmap_t* cbitmap)
	internal static IntPtr sk_bitmap_get_row_bytes (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_get_row_bytes (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// bool sk_bitmap_install_pixels(sk_bitmap_t* cbitmap, const sk_imageinfo_t* cinfo, void* pixels, size_t rowBytes, const sk_bitmap_release_proc releaseProc, void* context)
	internal static bool sk_bitmap_install_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, void* releaseProc, void* context) =>
		Backend.sk_bitmap_install_pixels (NativeHandle.Live (cbitmap, "GfxBitmap"), cinfo, pixels, rowBytes, releaseProc, context);

	// bool sk_bitmap_install_pixels_with_pixmap(sk_bitmap_t* cbitmap, const sk_pixmap_t* cpixmap)
	internal static bool sk_bitmap_install_pixels_with_pixmap (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		Backend.sk_bitmap_install_pixels_with_pixmap (NativeHandle.Live (cbitmap, "GfxBitmap"), NativeHandle.Live (cpixmap, "GfxPixmap"));

	// bool sk_bitmap_is_immutable(sk_bitmap_t* cbitmap)
	internal static bool sk_bitmap_is_immutable (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_is_immutable (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// bool sk_bitmap_is_null(sk_bitmap_t* cbitmap)
	internal static bool sk_bitmap_is_null (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_is_null (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// sk_shader_t* sk_bitmap_make_shader(sk_bitmap_t* cbitmap, sk_shader_tilemode_t tmx, sk_shader_tilemode_t tmy, sk_sampling_options_t* sampling, const sk_matrix_t* cmatrix)
	internal static sk_shader_t sk_bitmap_make_shader (sk_bitmap_t cbitmap, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		Backend.sk_bitmap_make_shader (NativeHandle.Live (cbitmap, "GfxBitmap"), tmx, tmy, sampling, cmatrix);

	// sk_bitmap_t* sk_bitmap_new()
	internal static sk_bitmap_t sk_bitmap_new () =>
		Backend.sk_bitmap_new ();

	// void sk_bitmap_notify_pixels_changed(sk_bitmap_t* cbitmap)
	internal static void sk_bitmap_notify_pixels_changed (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_notify_pixels_changed (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// bool sk_bitmap_peek_pixels(sk_bitmap_t* cbitmap, sk_pixmap_t* cpixmap)
	internal static bool sk_bitmap_peek_pixels (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		Backend.sk_bitmap_peek_pixels (NativeHandle.Live (cbitmap, "GfxBitmap"), cpixmap);

	// bool sk_bitmap_ready_to_draw(sk_bitmap_t* cbitmap)
	internal static bool sk_bitmap_ready_to_draw (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_ready_to_draw (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// void sk_bitmap_reset(sk_bitmap_t* cbitmap)
	internal static void sk_bitmap_reset (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_reset (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// void sk_bitmap_set_immutable(sk_bitmap_t* cbitmap)
	internal static void sk_bitmap_set_immutable (sk_bitmap_t cbitmap) =>
		Backend.sk_bitmap_set_immutable (NativeHandle.Live (cbitmap, "GfxBitmap"));

	// void sk_bitmap_set_pixels(sk_bitmap_t* cbitmap, void* pixels)
	internal static void sk_bitmap_set_pixels (sk_bitmap_t cbitmap, void* pixels) =>
		Backend.sk_bitmap_set_pixels (NativeHandle.Live (cbitmap, "GfxBitmap"), pixels);

	// void sk_bitmap_swap(sk_bitmap_t* cbitmap, sk_bitmap_t* cother)
	internal static void sk_bitmap_swap (sk_bitmap_t cbitmap, sk_bitmap_t cother) =>
		Backend.sk_bitmap_swap (NativeHandle.Live (cbitmap, "GfxBitmap"), NativeHandle.Live (cother, "GfxBitmap"));

	// bool sk_bitmap_try_alloc_pixels(sk_bitmap_t* cbitmap, const sk_imageinfo_t* requestedInfo, size_t rowBytes)
	internal static bool sk_bitmap_try_alloc_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, IntPtr rowBytes) =>
		Backend.sk_bitmap_try_alloc_pixels (NativeHandle.Live (cbitmap, "GfxBitmap"), requestedInfo, rowBytes);

	// bool sk_bitmap_try_alloc_pixels_with_flags(sk_bitmap_t* cbitmap, const sk_imageinfo_t* requestedInfo, uint32_t flags)
	internal static bool sk_bitmap_try_alloc_pixels_with_flags (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, UInt32 flags) =>
		Backend.sk_bitmap_try_alloc_pixels_with_flags (NativeHandle.Live (cbitmap, "GfxBitmap"), requestedInfo, flags);

	#endregion

}
