using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_compatpaint_t = System.IntPtr;
using sk_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_compatpaint.h

	// sk_compatpaint_t* sk_compatpaint_clone(const sk_compatpaint_t* paint)
	internal static sk_compatpaint_t sk_compatpaint_clone (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_clone (NativeHandle.Live (paint, "GfxPaint"));

	// void sk_compatpaint_delete(sk_compatpaint_t* paint)
	internal static void sk_compatpaint_delete (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_delete (paint);

	// int sk_compatpaint_get_filter_quality(const sk_compatpaint_t* paint)
	internal static Int32 sk_compatpaint_get_filter_quality (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_get_filter_quality (NativeHandle.Live (paint, "GfxPaint"));

	// sk_font_t* sk_compatpaint_get_font(sk_compatpaint_t* paint)
	internal static sk_font_t sk_compatpaint_get_font (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_get_font (NativeHandle.Live (paint, "GfxPaint"));

	// bool sk_compatpaint_get_lcd_render_text(const sk_compatpaint_t* paint)
	internal static bool sk_compatpaint_get_lcd_render_text (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_get_lcd_render_text (NativeHandle.Live (paint, "GfxPaint"));

	// sk_text_align_t sk_compatpaint_get_text_align(const sk_compatpaint_t* paint)
	internal static GfxTextAlign sk_compatpaint_get_text_align (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_get_text_align (NativeHandle.Live (paint, "GfxPaint"));

	// sk_text_encoding_t sk_compatpaint_get_text_encoding(const sk_compatpaint_t* paint)
	internal static GfxTextEncoding sk_compatpaint_get_text_encoding (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_get_text_encoding (NativeHandle.Live (paint, "GfxPaint"));

	// sk_font_t* sk_compatpaint_make_font(sk_compatpaint_t* paint)
	internal static sk_font_t sk_compatpaint_make_font (sk_compatpaint_t paint) =>
		Backend.sk_compatpaint_make_font (NativeHandle.Live (paint, "GfxPaint"));

	// sk_compatpaint_t* sk_compatpaint_new_with_font(const sk_font_t* font)
	internal static sk_compatpaint_t sk_compatpaint_new_with_font (sk_font_t font) =>
		Backend.sk_compatpaint_new_with_font (NativeHandle.Live (font, "GfxFont"));

	// void sk_compatpaint_reset(sk_compatpaint_t* paint, const sk_font_t* font)
	internal static void sk_compatpaint_reset (sk_compatpaint_t paint, sk_font_t font) =>
		Backend.sk_compatpaint_reset (NativeHandle.Live (paint, "GfxPaint"), NativeHandle.Live (font, "GfxFont"));

	// void sk_compatpaint_set_filter_quality(sk_compatpaint_t* paint, int quality)
	internal static void sk_compatpaint_set_filter_quality (sk_compatpaint_t paint, Int32 quality) =>
		Backend.sk_compatpaint_set_filter_quality (NativeHandle.Live (paint, "GfxPaint"), quality);

	// void sk_compatpaint_set_is_antialias(sk_compatpaint_t* paint, bool antialias)
	internal static void sk_compatpaint_set_is_antialias (sk_compatpaint_t paint, bool antialias) =>
		Backend.sk_compatpaint_set_is_antialias (NativeHandle.Live (paint, "GfxPaint"), antialias);

	// void sk_compatpaint_set_lcd_render_text(sk_compatpaint_t* paint, bool lcdRenderText)
	internal static void sk_compatpaint_set_lcd_render_text (sk_compatpaint_t paint, bool lcdRenderText) =>
		Backend.sk_compatpaint_set_lcd_render_text (NativeHandle.Live (paint, "GfxPaint"), lcdRenderText);

	// void sk_compatpaint_set_text_align(sk_compatpaint_t* paint, sk_text_align_t align)
	internal static void sk_compatpaint_set_text_align (sk_compatpaint_t paint, GfxTextAlign align) =>
		Backend.sk_compatpaint_set_text_align (NativeHandle.Live (paint, "GfxPaint"), align);

	// void sk_compatpaint_set_text_encoding(sk_compatpaint_t* paint, sk_text_encoding_t encoding)
	internal static void sk_compatpaint_set_text_encoding (sk_compatpaint_t paint, GfxTextEncoding encoding) =>
		Backend.sk_compatpaint_set_text_encoding (NativeHandle.Live (paint, "GfxPaint"), encoding);

	#endregion

}
