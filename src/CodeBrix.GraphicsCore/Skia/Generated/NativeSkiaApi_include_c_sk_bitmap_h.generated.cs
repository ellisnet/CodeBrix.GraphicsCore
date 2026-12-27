using System;
using sk_bitmap_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_bitmap_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_bitmap_destructor (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_destructor));

	internal virtual void sk_bitmap_erase (sk_bitmap_t cbitmap, UInt32 color) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_erase));

	internal virtual void sk_bitmap_erase_rect (sk_bitmap_t cbitmap, UInt32 color, GfxRectI* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_erase_rect));

	internal virtual bool sk_bitmap_extract_alpha (sk_bitmap_t cbitmap, sk_bitmap_t dst, sk_paint_t paint, GfxPointI* offset) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_extract_alpha));

	internal virtual bool sk_bitmap_extract_subset (sk_bitmap_t cbitmap, sk_bitmap_t dst, GfxRectI* subset) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_extract_subset));

	internal virtual void* sk_bitmap_get_addr (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_addr));

	internal virtual UInt16* sk_bitmap_get_addr_16 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_addr_16));

	internal virtual UInt32* sk_bitmap_get_addr_32 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_addr_32));

	internal virtual Byte* sk_bitmap_get_addr_8 (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_addr_8));

	internal virtual IntPtr sk_bitmap_get_byte_count (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_byte_count));

	internal virtual void sk_bitmap_get_info (sk_bitmap_t cbitmap, GfxImageInfoNative* info) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_info));

	internal virtual UInt32 sk_bitmap_get_pixel_color (sk_bitmap_t cbitmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_pixel_color));

	internal virtual void sk_bitmap_get_pixel_colors (sk_bitmap_t cbitmap, UInt32* colors) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_pixel_colors));

	internal virtual void* sk_bitmap_get_pixels (sk_bitmap_t cbitmap, IntPtr* length) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_pixels));

	internal virtual IntPtr sk_bitmap_get_row_bytes (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_get_row_bytes));

	internal virtual bool sk_bitmap_install_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* cinfo, void* pixels, IntPtr rowBytes, void* releaseProc, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_install_pixels));

	internal virtual bool sk_bitmap_install_pixels_with_pixmap (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_install_pixels_with_pixmap));

	internal virtual bool sk_bitmap_is_immutable (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_is_immutable));

	internal virtual bool sk_bitmap_is_null (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_is_null));

	internal virtual sk_shader_t sk_bitmap_make_shader (sk_bitmap_t cbitmap, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions* sampling, GfxMatrix* cmatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_make_shader));

	internal virtual sk_bitmap_t sk_bitmap_new () =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_new));

	internal virtual void sk_bitmap_notify_pixels_changed (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_notify_pixels_changed));

	internal virtual bool sk_bitmap_peek_pixels (sk_bitmap_t cbitmap, sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_peek_pixels));

	internal virtual bool sk_bitmap_ready_to_draw (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_ready_to_draw));

	internal virtual void sk_bitmap_reset (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_reset));

	internal virtual void sk_bitmap_set_immutable (sk_bitmap_t cbitmap) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_set_immutable));

	internal virtual void sk_bitmap_set_pixels (sk_bitmap_t cbitmap, void* pixels) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_set_pixels));

	internal virtual void sk_bitmap_swap (sk_bitmap_t cbitmap, sk_bitmap_t cother) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_swap));

	internal virtual bool sk_bitmap_try_alloc_pixels (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_try_alloc_pixels));

	internal virtual bool sk_bitmap_try_alloc_pixels_with_flags (sk_bitmap_t cbitmap, GfxImageInfoNative* requestedInfo, UInt32 flags) =>
		throw NativeBackend.NotSupported (nameof (sk_bitmap_try_alloc_pixels_with_flags));
}
