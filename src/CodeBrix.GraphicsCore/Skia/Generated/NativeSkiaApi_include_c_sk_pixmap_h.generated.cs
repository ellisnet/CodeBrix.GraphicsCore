using System;
using sk_colorspace_t = System.IntPtr;
using sk_pixmap_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_pixmap_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_color_get_bit_shift (Int32* a, Int32* r, Int32* g, Int32* b) =>
		throw NativeBackend.NotSupported (nameof (sk_color_get_bit_shift));

	internal virtual UInt32 sk_color_premultiply (UInt32 color) =>
		throw NativeBackend.NotSupported (nameof (sk_color_premultiply));

	internal virtual void sk_color_premultiply_array (UInt32* colors, Int32 size, UInt32* pmcolors) =>
		throw NativeBackend.NotSupported (nameof (sk_color_premultiply_array));

	internal virtual UInt32 sk_color_unpremultiply (UInt32 pmcolor) =>
		throw NativeBackend.NotSupported (nameof (sk_color_unpremultiply));

	internal virtual void sk_color_unpremultiply_array (UInt32* pmcolors, Int32 size, UInt32* colors) =>
		throw NativeBackend.NotSupported (nameof (sk_color_unpremultiply_array));

	internal virtual bool sk_jpegencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxJpegEncoderOptions* options) =>
		throw NativeBackend.NotSupported (nameof (sk_jpegencoder_encode));

	internal virtual bool sk_pixmap_compute_is_opaque (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_compute_is_opaque));

	internal virtual void sk_pixmap_destructor (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_destructor));

	internal virtual bool sk_pixmap_erase_color (sk_pixmap_t cpixmap, UInt32 color, GfxRectI* subset) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_erase_color));

	internal virtual bool sk_pixmap_erase_color4f (sk_pixmap_t cpixmap, GfxColorF* color, GfxRectI* subset) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_erase_color4f));

	internal virtual bool sk_pixmap_extract_subset (sk_pixmap_t cpixmap, sk_pixmap_t result, GfxRectI* subset) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_extract_subset));

	internal virtual sk_colorspace_t sk_pixmap_get_colorspace (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_colorspace));

	internal virtual void sk_pixmap_get_info (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_info));

	internal virtual Single sk_pixmap_get_pixel_alphaf (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_pixel_alphaf));

	internal virtual UInt32 sk_pixmap_get_pixel_color (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_pixel_color));

	internal virtual void sk_pixmap_get_pixel_color4f (sk_pixmap_t cpixmap, Int32 x, Int32 y, GfxColorF* color) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_pixel_color4f));

	internal virtual IntPtr sk_pixmap_get_row_bytes (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_row_bytes));

	internal virtual void* sk_pixmap_get_writable_addr (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_writable_addr));

	internal virtual void* sk_pixmap_get_writeable_addr_with_xy (sk_pixmap_t cpixmap, Int32 x, Int32 y) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_get_writeable_addr_with_xy));

	internal virtual sk_pixmap_t sk_pixmap_new () =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_new));

	internal virtual sk_pixmap_t sk_pixmap_new_with_params (GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_new_with_params));

	internal virtual bool sk_pixmap_read_pixels (sk_pixmap_t cpixmap, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, Int32 srcX, Int32 srcY) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_read_pixels));

	internal virtual void sk_pixmap_reset (sk_pixmap_t cpixmap) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_reset));

	internal virtual void sk_pixmap_reset_with_params (sk_pixmap_t cpixmap, GfxImageInfoNative* cinfo, void* addr, IntPtr rowBytes) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_reset_with_params));

	internal virtual bool sk_pixmap_scale_pixels (sk_pixmap_t cpixmap, sk_pixmap_t dst, GfxSamplingOptions* sampling) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_scale_pixels));

	internal virtual void sk_pixmap_set_colorspace (sk_pixmap_t cpixmap, sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_pixmap_set_colorspace));

	internal virtual bool sk_pngencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxPngEncoderOptions* options) =>
		throw NativeBackend.NotSupported (nameof (sk_pngencoder_encode));

	internal virtual void sk_swizzle_swap_rb (UInt32* dest, UInt32* src, Int32 count) =>
		throw NativeBackend.NotSupported (nameof (sk_swizzle_swap_rb));

	internal virtual bool sk_webpencoder_encode (sk_wstream_t dst, sk_pixmap_t src, GfxWebpEncoderOptions* options) =>
		throw NativeBackend.NotSupported (nameof (sk_webpencoder_encode));

	internal virtual bool sk_webpencoder_encode_animated (sk_wstream_t dst, GfxWebpEncoderFrameNative* src, Int32 count, GfxWebpEncoderOptions* options) =>
		throw NativeBackend.NotSupported (nameof (sk_webpencoder_encode_animated));
}
