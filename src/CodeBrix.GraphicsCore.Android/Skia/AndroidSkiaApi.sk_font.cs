using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_font_new_with_values (IntPtr typeface, float size, float scaleX, float skewX) =>
		HandleTable.Own (new S.SKFont (Typeface (typeface) ?? S.SKTypeface.Empty, size, scaleX, skewX));

	internal override void sk_font_delete (IntPtr font) =>
		HandleTable.Release (font);

	internal override GfxFontEdging sk_font_get_edging (IntPtr font) =>
		(GfxFontEdging)Font (font).Edging;

	internal override void sk_font_set_edging (IntPtr font, GfxFontEdging value) =>
		Font (font).Edging = (S.SKFontEdging)value;

	internal override GfxFontHinting sk_font_get_hinting (IntPtr font) =>
		(GfxFontHinting)Font (font).Hinting;

	internal override void sk_font_set_hinting (IntPtr font, GfxFontHinting value) =>
		Font (font).Hinting = (S.SKFontHinting)value;

	internal override float sk_font_get_size (IntPtr font) =>
		Font (font).Size;

	internal override void sk_font_set_size (IntPtr font, float value) =>
		Font (font).Size = value;

	internal override float sk_font_get_scale_x (IntPtr font) =>
		Font (font).ScaleX;

	internal override void sk_font_set_scale_x (IntPtr font, float value) =>
		Font (font).ScaleX = value;

	internal override float sk_font_get_skew_x (IntPtr font) =>
		Font (font).SkewX;

	internal override void sk_font_set_skew_x (IntPtr font, float value) =>
		Font (font).SkewX = value;

	internal override bool sk_font_is_baseline_snap (IntPtr font) =>
		Font (font).BaselineSnap;

	internal override void sk_font_set_baseline_snap (IntPtr font, bool value) =>
		Font (font).BaselineSnap = value;

	internal override bool sk_font_is_embedded_bitmaps (IntPtr font) =>
		Font (font).EmbeddedBitmaps;

	internal override void sk_font_set_embedded_bitmaps (IntPtr font, bool value) =>
		Font (font).EmbeddedBitmaps = value;

	internal override bool sk_font_is_embolden (IntPtr font) =>
		Font (font).Embolden;

	internal override void sk_font_set_embolden (IntPtr font, bool value) =>
		Font (font).Embolden = value;

	internal override bool sk_font_is_force_auto_hinting (IntPtr font) =>
		Font (font).ForceAutoHinting;

	internal override void sk_font_set_force_auto_hinting (IntPtr font, bool value) =>
		Font (font).ForceAutoHinting = value;

	internal override bool sk_font_is_linear_metrics (IntPtr font) =>
		Font (font).LinearMetrics;

	internal override void sk_font_set_linear_metrics (IntPtr font, bool value) =>
		Font (font).LinearMetrics = value;

	internal override bool sk_font_is_subpixel (IntPtr font) =>
		Font (font).Subpixel;

	internal override void sk_font_set_subpixel (IntPtr font, bool value) =>
		Font (font).Subpixel = value;

	internal override IntPtr sk_font_get_typeface (IntPtr font) =>
		HandleTable.Own (Font (font), static of => of.Typeface);

	internal override void sk_font_set_typeface (IntPtr font, IntPtr value) =>
		Font (font).Typeface = Typeface (value);

	internal override void sk_font_get_pos (IntPtr font, ushort* glyphs, int count, GfxPoint* pos, GfxPoint* origin) =>
		Font (font).GetGlyphPositions (new ReadOnlySpan<ushort> (glyphs, count), new Span<S.SKPoint> (pos, count), origin == null ? default : *(S.SKPoint*)origin);

	internal override void sk_font_get_xpos (IntPtr font, ushort* glyphs, int count, float* xpos, float origin) =>
		Font (font).GetGlyphOffsets (new ReadOnlySpan<ushort> (glyphs, count), new Span<float> (xpos, count), origin);

	internal override void sk_font_get_widths_bounds (IntPtr font, ushort* glyphs, int count, float* widths, GfxRect* bounds, IntPtr paint) =>
		Font (font).GetGlyphWidths (new ReadOnlySpan<ushort> (glyphs, count), new Span<float> (widths, widths == null ? 0 : count), new Span<S.SKRect> (bounds, bounds == null ? 0 : count), Paint (paint));

	internal override ushort sk_font_unichar_to_glyph (IntPtr font, int uni) =>
		Font (font).GetGlyph (uni);

	internal override void sk_font_unichars_to_glyphs (IntPtr font, int* uni, int count, ushort* glyphs) =>
		Font (font).GetGlyphs (new ReadOnlySpan<int> (uni, count), new Span<ushort> (glyphs, count));

	internal override bool sk_font_get_path (IntPtr font, ushort glyph, IntPtr path) =>
		Fill (path, Font (font).GetGlyphPath (glyph));

	internal override void sk_text_utils_get_path (void* text, IntPtr length, GfxTextEncoding encoding, float x, float y, IntPtr font, IntPtr path) =>
		Fill (path, Font (font).GetTextPath ((IntPtr)text, Size (length), (S.SKTextEncoding)encoding, new S.SKPoint (x, y)));

	internal override float sk_font_get_metrics (IntPtr font, GfxFontMetrics* metrics)
	{
		float spacing = Font (font).GetFontMetrics (out S.SKFontMetrics found);
		if (metrics != null) *(S.SKFontMetrics*)metrics = found;
		return spacing;
	}

	internal override void sk_font_measure_text_no_return (IntPtr font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, IntPtr paint, float* measuredWidth)
	{
		if (bounds == null)
			*measuredWidth = Font (font).MeasureText ((IntPtr)text, Size (byteLength), (S.SKTextEncoding)encoding, Paint (paint));
		else
			*measuredWidth = Font (font).MeasureText ((IntPtr)text, Size (byteLength), (S.SKTextEncoding)encoding, out *(S.SKRect*)bounds, Paint (paint));
	}

	internal override IntPtr sk_font_break_text (IntPtr font, void* text, IntPtr byteLength, GfxTextEncoding encoding, float maxWidth, float* measuredWidth, IntPtr paint)
	{
		int bytes = Font (font).BreakText ((IntPtr)text, Size (byteLength), (S.SKTextEncoding)encoding, maxWidth, out float width, Paint (paint));
		if (measuredWidth != null) *measuredWidth = width;
		return bytes;
	}

	internal override int sk_font_text_to_glyphs (IntPtr font, void* text, IntPtr byteLength, GfxTextEncoding encoding, ushort* glyphs, int maxGlyphCount)
	{
		// As the native function, it returns how many glyphs the text has, also when there is room for fewer.
		int count = Font (font).CountGlyphs ((IntPtr)text, Size (byteLength), (S.SKTextEncoding)encoding);
		if (glyphs != null && count > 0)
			Font (font).GetGlyphs ((IntPtr)text, Size (byteLength), (S.SKTextEncoding)encoding, new Span<ushort> (glyphs, maxGlyphCount));
		return count;
	}

	internal override void sk_font_get_paths (IntPtr font, ushort* glyphs, int count, void* glyphPathProc, void* context)
	{
		delegate* unmanaged[Cdecl]<IntPtr, GfxMatrix*, void*, void> proc = (delegate* unmanaged[Cdecl]<IntPtr, GfxMatrix*, void*, void>)glyphPathProc;
		Font (font).GetGlyphPaths (new ReadOnlySpan<ushort> (glyphs, count), (path, matrix) => {
			using HandleTable.BorrowedHandle borrowed = HandleTable.Borrow (path);
			proc (borrowed.Handle, (GfxMatrix*)&matrix, context);
		});
	}

	internal override void sk_text_utils_get_pos_path (void* text, IntPtr length, GfxTextEncoding encoding, GfxPoint* pos, IntPtr font, IntPtr path)
	{
		int count = Font (font).CountGlyphs ((IntPtr)text, Size (length), (S.SKTextEncoding)encoding);
		Fill (path, Font (font).GetTextPath ((IntPtr)text, Size (length), (S.SKTextEncoding)encoding, new ReadOnlySpan<S.SKPoint> (pos, count)));
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override float sk_font_measure_text (IntPtr font, void* text, IntPtr byteLength, GfxTextEncoding encoding, GfxRect* bounds, IntPtr paint) =>
		throw NotOnAndroid.Operation ();
}
