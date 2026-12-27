using System;
using sk_compatpaint_t = System.IntPtr;
using sk_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_compatpaint_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_compatpaint_t sk_compatpaint_clone (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_clone));

	internal virtual void sk_compatpaint_delete (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_delete));

	internal virtual Int32 sk_compatpaint_get_filter_quality (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_get_filter_quality));

	internal virtual sk_font_t sk_compatpaint_get_font (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_get_font));

	internal virtual bool sk_compatpaint_get_lcd_render_text (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_get_lcd_render_text));

	internal virtual GfxTextAlign sk_compatpaint_get_text_align (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_get_text_align));

	internal virtual GfxTextEncoding sk_compatpaint_get_text_encoding (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_get_text_encoding));

	internal virtual sk_font_t sk_compatpaint_make_font (sk_compatpaint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_make_font));

	internal virtual sk_compatpaint_t sk_compatpaint_new_with_font (sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_new_with_font));

	internal virtual void sk_compatpaint_reset (sk_compatpaint_t paint, sk_font_t font) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_reset));

	internal virtual void sk_compatpaint_set_filter_quality (sk_compatpaint_t paint, Int32 quality) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_set_filter_quality));

	internal virtual void sk_compatpaint_set_is_antialias (sk_compatpaint_t paint, bool antialias) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_set_is_antialias));

	internal virtual void sk_compatpaint_set_lcd_render_text (sk_compatpaint_t paint, bool lcdRenderText) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_set_lcd_render_text));

	internal virtual void sk_compatpaint_set_text_align (sk_compatpaint_t paint, GfxTextAlign align) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_set_text_align));

	internal virtual void sk_compatpaint_set_text_encoding (sk_compatpaint_t paint, GfxTextEncoding encoding) =>
		throw NativeBackend.NotSupported (nameof (sk_compatpaint_set_text_encoding));
}
