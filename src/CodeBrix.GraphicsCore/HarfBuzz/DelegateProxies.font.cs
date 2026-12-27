using System;
using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

/// <summary>The delegate that is invoked when <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.TryGetHorizontalFontExtents(CodeBrix.GraphicsCore.HarfBuzz.FontExtents@)" /> or <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.TryGetVerticalFontExtents(CodeBrix.GraphicsCore.HarfBuzz.FontExtents@)" /> is invoked.</summary>
/// <param name="font">The font.</param>
/// <param name="fontData">The additional data passed to <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.SetFontFunctions(CodeBrix.GraphicsCore.HarfBuzz.FontFunctions,System.Object,CodeBrix.GraphicsCore.HarfBuzz.ReleaseDelegate)" /> when the functions were set.</param>
/// <param name="extents">The font extents.</param>
/// <returns>Returns <see langword="true" /> if the <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> has extents; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool FontExtentsDelegate (Font font, object fontData, out FontExtents extents);

/// <summary>A callback delegate used to retrieve the nominal glyph identifier for a Unicode code point.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="unicode">The Unicode code point to map.</param>
/// <param name="glyph">When this method returns, contains the glyph identifier for the code point.</param>
/// <returns><see langword="true" /> if a glyph was found for the code point; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool NominalGlyphDelegate (Font font, object fontData, uint unicode, out uint glyph);

/// <summary>A callback delegate used to map multiple Unicode code points to their nominal glyph identifiers in a single batch operation.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="count">The number of code points to map.</param>
/// <param name="codepoints">A read-only span of Unicode code points to map to glyphs.</param>
/// <param name="glyphs">A span to receive the resulting glyph identifiers.</param>
/// <returns>The number of code points successfully mapped to glyphs.</returns>
/// <remarks />
public delegate uint NominalGlyphsDelegate (Font font, object fontData, uint count, ReadOnlySpan<uint> codepoints, Span<uint> glyphs);

/// <summary>A callback delegate used to retrieve the glyph identifier for a Unicode code point with a specific variation selector.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="unicode">The Unicode code point to map.</param>
/// <param name="variationSelector">The Unicode variation selector code point.</param>
/// <param name="glyph">When this method returns, contains the glyph identifier for the variation.</param>
/// <returns><see langword="true" /> if a variation glyph was found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool VariationGlyphDelegate (Font font, object fontData, uint unicode, uint variationSelector, out uint glyph);

/// <summary>The delegate that is invoked when <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.GetHorizontalGlyphAdvance(System.UInt32)" /> or <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.GetVerticalGlyphAdvance(System.UInt32)" /> is invoked.</summary>
/// <param name="font">The font.</param>
/// <param name="fontData">The additional data passed to <see cref="M:CodeBrix.GraphicsCore.HarfBuzz.Font.SetFontFunctions(CodeBrix.GraphicsCore.HarfBuzz.FontFunctions,System.Object,CodeBrix.GraphicsCore.HarfBuzz.ReleaseDelegate)" /> when the functions were set.</param>
/// <param name="glyph">The glyph.</param>
/// <returns>Returns the advance amount.</returns>
/// <remarks />
public delegate int GlyphAdvanceDelegate (Font font, object fontData, uint glyph);

/// <summary>A callback delegate used to retrieve the advance widths or heights for multiple glyphs in a single batch operation.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="count">The number of glyphs to process.</param>
/// <param name="glyphs">A read-only span of glyph identifiers to query.</param>
/// <param name="advances">A span to receive the advance widths or heights in font units for each glyph.</param>
/// <remarks />
public delegate void GlyphAdvancesDelegate (Font font, object fontData, uint count, ReadOnlySpan<uint> glyphs, Span<int> advances);

/// <summary>A callback delegate used to retrieve the origin coordinates of a glyph for horizontal or vertical layout.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="glyph">The glyph identifier to query.</param>
/// <param name="x">When this method returns, contains the X coordinate of the glyph origin in font units.</param>
/// <param name="y">When this method returns, contains the Y coordinate of the glyph origin in font units.</param>
/// <returns><see langword="true" /> if the origin was found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool GlyphOriginDelegate (Font font, object fontData, uint glyph, out int x, out int y);

/// <summary>Represents a callback method that retrieves the kerning adjustment between two glyphs.</summary>
/// <param name="font">The font being queried.</param>
/// <param name="fontData">User-supplied font data.</param>
/// <param name="firstGlyph">The first glyph in the pair.</param>
/// <param name="secondGlyph">The second glyph in the pair.</param>
/// <returns>The horizontal kerning adjustment in font units.</returns>
/// <remarks />
public delegate int GlyphKerningDelegate (Font font, object fontData, uint firstGlyph, uint secondGlyph);

/// <summary>Represents a callback method that retrieves the extents (bounding box) of a glyph.</summary>
/// <param name="font">The font being queried.</param>
/// <param name="fontData">User-supplied font data.</param>
/// <param name="glyph">The glyph identifier.</param>
/// <param name="extents">When this method returns, contains the glyph extents.</param>
/// <returns><see langword="true" /> if the extents were found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool GlyphExtentsDelegate (Font font, object fontData, uint glyph, out GlyphExtents extents);

/// <summary>A callback delegate used to retrieve the coordinates of a specific contour point within a glyph outline.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="glyph">The glyph identifier to query.</param>
/// <param name="pointIndex">The zero-based index of the contour point to retrieve.</param>
/// <param name="x">When this method returns, contains the X coordinate of the contour point in font units.</param>
/// <param name="y">When this method returns, contains the Y coordinate of the contour point in font units.</param>
/// <returns><see langword="true" /> if the contour point was found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool GlyphContourPointDelegate (Font font, object fontData, uint glyph, uint pointIndex, out int x, out int y);

/// <summary>A callback delegate used to retrieve the name of a glyph.</summary>
/// <param name="font">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Font" /> instance invoking this callback.</param>
/// <param name="fontData">The user-specified font data associated with the font.</param>
/// <param name="glyph">The glyph identifier to query.</param>
/// <param name="name">When this method returns, contains the name of the glyph.</param>
/// <returns><see langword="true" /> if the glyph name was found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool GlyphNameDelegate (Font font, object fontData, uint glyph, out string name);

/// <summary>Represents a callback method that retrieves a glyph identifier from a glyph name.</summary>
/// <param name="font">The font being queried.</param>
/// <param name="fontData">User-supplied font data.</param>
/// <param name="name">The glyph name to look up.</param>
/// <param name="glyph">When this method returns, contains the glyph identifier if found.</param>
/// <returns><see langword="true" /> if the glyph was found; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool GlyphFromNameDelegate (Font font, object fontData, string name, out uint glyph);

internal static unsafe partial class DelegateProxies
{
	// internal proxy implementations

	private static partial int FontGetFontExtentsProxyImplementation (IntPtr font, void* font_data, FontExtents* extents, void* user_data)
	{
		var del = GetMulti<FontExtentsDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, out var extentsManaged);
		if (extents != null)
			*extents = extentsManaged;
		return result ? 1 : 0;
	}

	private static partial int FontGetNominalGlyphProxyImplementation (IntPtr font, void* font_data, uint unicode, uint* glyph, void* user_data)
	{
		var del = GetMulti<NominalGlyphDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, unicode, out var glyphManaged);
		if (glyph != null)
			*glyph = glyphManaged;
		return result ? 1 : 0;
	}

	private static partial uint FontGetNominalGlyphsProxyImplementation (IntPtr font, void* font_data, uint count, uint* first_unicode, uint unicode_stride, uint* first_glyph, uint glyph_stride, void* user_data)
	{
		var del = GetMulti<NominalGlyphsDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		if (IsContiguous (count, unicode_stride) && IsContiguous (count, glyph_stride)) {
			var unicodes = new ReadOnlySpan<uint> (first_unicode, (int)count);
			var glyphs = new Span<uint> (first_glyph, (int)count);
			return del.Invoke (userData.Font, userData.FontData, count, unicodes, glyphs);
		}

		var unicodesArray = RentElements<uint> (first_unicode, count, unicode_stride);
		var glyphsArray = ArrayPool<uint>.Shared.Rent ((int)count);
		var glyphsSpan = glyphsArray.AsSpan (0, (int)count);
		glyphsSpan.Clear ();

		var found = del.Invoke (userData.Font, userData.FontData, count, unicodesArray.AsSpan (0, (int)count), glyphsSpan);

		// only the glyphs that were found are for the caller
		SetElements<uint> (glyphsSpan.Slice (0, (int)Math.Min (found, count)), first_glyph, glyph_stride);
		ArrayPool<uint>.Shared.Return (unicodesArray);
		ArrayPool<uint>.Shared.Return (glyphsArray);
		return found;
	}

	private static partial int FontGetVariationGlyphProxyImplementation (IntPtr font, void* font_data, uint unicode, uint variation_selector, uint* glyph, void* user_data)
	{
		var del = GetMulti<VariationGlyphDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, unicode, variation_selector, out var glyphManaged);
		if (glyph != null)
			*glyph = glyphManaged;
		return result ? 1 : 0;
	}

	private static partial int FontGetGlyphAdvanceProxyImplementation (IntPtr font, void* font_data, uint glyph, void* user_data)
	{
		var del = GetMulti<GlyphAdvanceDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		return del.Invoke (userData.Font, userData.FontData, glyph);
	}

	private static partial void FontGetGlyphAdvancesProxyImplementation (IntPtr font, void* font_data, uint count, uint* first_glyph, uint glyph_stride, int* first_advance, uint advance_stride, void* user_data)
	{
		var del = GetMulti<GlyphAdvancesDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		if (IsContiguous (count, glyph_stride) && IsContiguous (count, advance_stride)) {
			var glyphs = new ReadOnlySpan<uint> (first_glyph, (int)count);
			var advances = new Span<int> (first_advance, (int)count);
			del.Invoke (userData.Font, userData.FontData, count, glyphs, advances);
			return;
		}

		var glyphsArray = RentElements<uint> (first_glyph, count, glyph_stride);
		var advancesArray = ArrayPool<int>.Shared.Rent ((int)count);
		var advancesSpan = advancesArray.AsSpan (0, (int)count);
		advancesSpan.Clear ();

		del.Invoke (userData.Font, userData.FontData, count, glyphsArray.AsSpan (0, (int)count), advancesSpan);

		SetElements<int> (advancesSpan, first_advance, advance_stride);
		ArrayPool<uint>.Shared.Return (glyphsArray);
		ArrayPool<int>.Shared.Return (advancesArray);
	}

	private static partial int FontGetGlyphOriginProxyImplementation (IntPtr font, void* font_data, uint glyph, int* x, int* y, void* user_data)
	{
		var del = GetMulti<GlyphOriginDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, glyph, out var xManaged, out var yManaged);
		if (x != null)
			*x = xManaged;
		if (y != null)
			*y = yManaged;
		return result ? 1 : 0;
	}

	private static partial int FontGetGlyphKerningProxyImplementation (IntPtr font, void* font_data, uint first_glyph, uint second_glyph, void* user_data)
	{
		var del = GetMulti<GlyphKerningDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		return del.Invoke (userData.Font, userData.FontData, first_glyph, second_glyph);
	}

	private static partial int FontGetGlyphExtentsProxyImplementation (IntPtr font, void* font_data, uint glyph, GlyphExtents* extents, void* user_data)
	{
		var del = GetMulti<GlyphExtentsDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, glyph, out var extentsManaged);
		if (extents != null)
			*extents = extentsManaged;
		return result ? 1 : 0;
	}

	private static partial int FontGetGlyphContourPointProxyImplementation (IntPtr font, void* font_data, uint glyph, uint point_index, int* x, int* y, void* user_data)
	{
		var del = GetMulti<GlyphContourPointDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, glyph, point_index, out var xManaged, out var yManaged);
		if (x != null)
			*x = xManaged;
		if (y != null)
			*y = yManaged;
		return result ? 1 : 0;
	}

	private static partial int FontGetGlyphNameProxyImplementation (IntPtr font, void* font_data, uint glyph, void* name, uint size, void* user_data)
	{
		var del = GetMulti<GlyphNameDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);
		var result = del.Invoke (userData.Font, userData.FontData, glyph, out var realName);
		if (!result)
			return 0;

		// the name is UTF-8, closed with a zero, and as long as the buffer allows
		if (size > 0) {
			var bufferSpan = new Span<byte> (name, (int)size);
			Utf8.FromUtf16 (realName, bufferSpan.Slice (0, bufferSpan.Length - 1), out _, out var written);
			bufferSpan[written] = 0;
		}

		return 1;
	}

	private static partial int FontGetGlyphFromNameProxyImplementation (IntPtr font, void* font_data, void* name, int len, uint* glyph, void* user_data)
	{
		var del = GetMulti<GlyphFromNameDelegate> ((IntPtr)user_data, out _);
		var userData = GetMultiUserData<FontUserData> ((IntPtr)font_data, out _);

		var nameSpan = len < 0
			? MemoryMarshal.CreateReadOnlySpanFromNullTerminated ((byte*)name)
			: new ReadOnlySpan<byte> (name, len);
		var actualName = Encoding.UTF8.GetString (nameSpan);

		var result = del.Invoke (userData.Font, userData.FontData, actualName, out var glyphManaged);
		if (glyph != null)
			*glyph = glyphManaged;
		return result ? 1 : 0;
	}

	// HarfBuzz passes the elements of its own arrays of structs, so the distance between two of them (the stride, in
	// bytes) is usually more than the size of one. A single element can come with a stride of zero.

	private static bool IsContiguous (uint count, uint stride) =>
		count <= 1 || stride == sizeof (uint);

	private static T[] RentElements<T> (void* first, uint count, uint stride)
		where T : unmanaged
	{
		var elements = ArrayPool<T>.Shared.Rent ((int)count);
		for (nuint i = 0; i < count; i++)
			elements[i] = *(T*)((byte*)first + i * stride);
		return elements;
	}

	private static void SetElements<T> (ReadOnlySpan<T> elements, void* first, uint stride)
		where T : unmanaged
	{
		for (var i = 0; i < elements.Length; i++)
			*(T*)((byte*)first + (nuint)i * stride) = elements[i];
	}
}
