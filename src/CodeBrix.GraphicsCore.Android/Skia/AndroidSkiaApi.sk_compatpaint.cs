using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	// The text properties SKPaint once had. The main library reads them for its obsolete methods but has none that sets
	// one, so they are what a new paint has.
	internal override int sk_compatpaint_get_filter_quality (IntPtr paint) =>
		0;

	internal override GfxTextAlign sk_compatpaint_get_text_align (IntPtr paint) =>
		GfxTextAlign.Left;

	internal override GfxTextEncoding sk_compatpaint_get_text_encoding (IntPtr paint) =>
		GfxTextEncoding.Utf8;

	// The font belongs to the paint. SkiaSharp does not give out the one it has, so the paint gets another one that is the same.
	internal override IntPtr sk_compatpaint_get_font (IntPtr paint)
	{
		S.SKFont font = PaintFonts.GetValue (Paint (paint), static of => new S.SKFont ());
		SetFontEdging (Paint (paint));
		return HandleTable.Lend (font, paint);
	}

	private static readonly ConditionalWeakTable<S.SKPaint, S.SKFont> PaintFonts = new ConditionalWeakTable<S.SKPaint, S.SKFont> ();

	// Skia keeps the edging of a paint's font in step with the paint.
	private static void SetFontEdging (S.SKPaint paint)
	{
		if (PaintFonts.TryGetValue (paint, out S.SKFont font))
			font.Edging = paint.IsAntialias ? S.SKFontEdging.Antialias : S.SKFontEdging.Alias;
	}

	// The font belongs to the text properties that SKPaint once had. The main library has none of them, so SkiaSharp's own default does.
	internal override IntPtr sk_compatpaint_new_with_font (IntPtr font) =>
		HandleTable.Own (new S.SKPaint ());

	internal override IntPtr sk_compatpaint_clone (IntPtr paint) =>
		Holding (HandleTable.Own (Paint (paint).Clone ()), paint);

	internal override void sk_compatpaint_delete (IntPtr paint) =>
		HandleTable.Release (paint);

	internal override void sk_compatpaint_reset (IntPtr paint, IntPtr font) =>
		Paint (paint).Reset ();

	internal override void sk_compatpaint_set_is_antialias (IntPtr paint, bool antialias)
	{
		Paint (paint).IsAntialias = antialias;
		SetFontEdging (Paint (paint));
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool sk_compatpaint_get_lcd_render_text (IntPtr paint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr sk_compatpaint_make_font (IntPtr paint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_compatpaint_set_filter_quality (IntPtr paint, int quality) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_compatpaint_set_lcd_render_text (IntPtr paint, bool lcdRenderText) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_compatpaint_set_text_align (IntPtr paint, GfxTextAlign align) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_compatpaint_set_text_encoding (IntPtr paint, GfxTextEncoding encoding) =>
		throw NotOnAndroid.Operation ();
}
