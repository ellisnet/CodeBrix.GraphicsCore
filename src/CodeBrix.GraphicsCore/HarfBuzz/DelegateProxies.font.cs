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

	// HarfBuzz sets what a function gives back to nothing before it calls it. So after a failure only the answer is
	// missing, except where a comment says something else.

	private static partial int FontGetFontExtentsProxyImplementation (IntPtr font, void* font_data, FontExtents* extents, void* user_data) =>
		CallFontFunction (user_data, font_data, (IntPtr)extents, static (FontExtentsDelegate del, FontUserData userData, IntPtr to) => {
			var result = del.Invoke (userData.Font, userData.FontData, out var extentsManaged);
			SetValue (to, extentsManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int FontGetNominalGlyphProxyImplementation (IntPtr font, void* font_data, uint unicode, uint* glyph, void* user_data) =>
		CallFontFunction (user_data, font_data, (Unicode: unicode, Glyph: (IntPtr)glyph), static (NominalGlyphDelegate del, FontUserData userData, (uint Unicode, IntPtr Glyph) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Unicode, out var glyphManaged);
			SetValue (a.Glyph, glyphManaged);
			return result ? 1 : 0;
		}, failure: 0);

	// After a failure none was found; HarfBuzz then asks for the glyphs one by one.
	private static partial uint FontGetNominalGlyphsProxyImplementation (IntPtr font, void* font_data, uint count, uint* first_unicode, uint unicode_stride, uint* first_glyph, uint glyph_stride, void* user_data) =>
		CallFontFunction (user_data, font_data,
			(Count: count, Unicodes: (IntPtr)first_unicode, UnicodeStride: unicode_stride, Glyphs: (IntPtr)first_glyph, GlyphStride: glyph_stride),
			static (NominalGlyphsDelegate del, FontUserData userData, (uint Count, IntPtr Unicodes, uint UnicodeStride, IntPtr Glyphs, uint GlyphStride) a) => {
				if (IsContiguous (a.Count, a.UnicodeStride) && IsContiguous (a.Count, a.GlyphStride)) {
					var unicodes = new ReadOnlySpan<uint> ((void*)a.Unicodes, (int)a.Count);
					var glyphs = new Span<uint> ((void*)a.Glyphs, (int)a.Count);
					return del.Invoke (userData.Font, userData.FontData, a.Count, unicodes, glyphs);
				}

				var unicodesArray = RentElements<uint> ((void*)a.Unicodes, a.Count, a.UnicodeStride);
				var glyphsArray = ArrayPool<uint>.Shared.Rent ((int)a.Count);
				var glyphsSpan = glyphsArray.AsSpan (0, (int)a.Count);
				glyphsSpan.Clear ();

				var found = del.Invoke (userData.Font, userData.FontData, a.Count, unicodesArray.AsSpan (0, (int)a.Count), glyphsSpan);

				// only the glyphs that were found are for the caller
				SetElements<uint> (glyphsSpan.Slice (0, (int)Math.Min (found, a.Count)), (void*)a.Glyphs, a.GlyphStride);
				ArrayPool<uint>.Shared.Return (unicodesArray);
				ArrayPool<uint>.Shared.Return (glyphsArray);
				return found;
			}, failure: 0u);

	private static partial int FontGetVariationGlyphProxyImplementation (IntPtr font, void* font_data, uint unicode, uint variation_selector, uint* glyph, void* user_data) =>
		CallFontFunction (user_data, font_data, (Unicode: unicode, Selector: variation_selector, Glyph: (IntPtr)glyph), static (VariationGlyphDelegate del, FontUserData userData, (uint Unicode, uint Selector, IntPtr Glyph) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Unicode, a.Selector, out var glyphManaged);
			SetValue (a.Glyph, glyphManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int FontGetGlyphAdvanceProxyImplementation (IntPtr font, void* font_data, uint glyph, void* user_data) =>
		CallFontFunction (user_data, font_data, glyph,
			static (GlyphAdvanceDelegate del, FontUserData userData, uint g) => del.Invoke (userData.Font, userData.FontData, g),
			failure: 0);

	private static partial void FontGetGlyphAdvancesProxyImplementation (IntPtr font, void* font_data, uint count, uint* first_glyph, uint glyph_stride, int* first_advance, uint advance_stride, void* user_data)
	{
		var succeeded = CallFontFunction (user_data, font_data,
			(Count: count, Glyphs: (IntPtr)first_glyph, GlyphStride: glyph_stride, Advances: (IntPtr)first_advance, AdvanceStride: advance_stride),
			static (GlyphAdvancesDelegate del, FontUserData userData, (uint Count, IntPtr Glyphs, uint GlyphStride, IntPtr Advances, uint AdvanceStride) a) => {
				if (IsContiguous (a.Count, a.GlyphStride) && IsContiguous (a.Count, a.AdvanceStride)) {
					var glyphs = new ReadOnlySpan<uint> ((void*)a.Glyphs, (int)a.Count);
					var advances = new Span<int> ((void*)a.Advances, (int)a.Count);
					del.Invoke (userData.Font, userData.FontData, a.Count, glyphs, advances);
					return true;
				}

				var glyphsArray = RentElements<uint> ((void*)a.Glyphs, a.Count, a.GlyphStride);
				var advancesArray = ArrayPool<int>.Shared.Rent ((int)a.Count);
				var advancesSpan = advancesArray.AsSpan (0, (int)a.Count);
				advancesSpan.Clear ();

				del.Invoke (userData.Font, userData.FontData, a.Count, glyphsArray.AsSpan (0, (int)a.Count), advancesSpan);

				SetElements<int> (advancesSpan, (void*)a.Advances, a.AdvanceStride);
				ArrayPool<uint>.Shared.Return (glyphsArray);
				ArrayPool<int>.Shared.Return (advancesArray);
				return true;
			}, failure: false);

		// Nobody else sets these, and there is no answer that says they are missing.
		for (nuint i = 0; !succeeded && i < count; i++)
			*(int*)((byte*)first_advance + i * advance_stride) = 0;
	}

	private static partial int FontGetGlyphOriginProxyImplementation (IntPtr font, void* font_data, uint glyph, int* x, int* y, void* user_data) =>
		CallFontFunction (user_data, font_data, (Glyph: glyph, X: (IntPtr)x, Y: (IntPtr)y), static (GlyphOriginDelegate del, FontUserData userData, (uint Glyph, IntPtr X, IntPtr Y) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Glyph, out var xManaged, out var yManaged);
			SetValue (a.X, xManaged);
			SetValue (a.Y, yManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int FontGetGlyphKerningProxyImplementation (IntPtr font, void* font_data, uint first_glyph, uint second_glyph, void* user_data) =>
		CallFontFunction (user_data, font_data, (First: first_glyph, Second: second_glyph),
			static (GlyphKerningDelegate del, FontUserData userData, (uint First, uint Second) a) => del.Invoke (userData.Font, userData.FontData, a.First, a.Second),
			failure: 0);

	private static partial int FontGetGlyphExtentsProxyImplementation (IntPtr font, void* font_data, uint glyph, GlyphExtents* extents, void* user_data) =>
		CallFontFunction (user_data, font_data, (Glyph: glyph, Extents: (IntPtr)extents), static (GlyphExtentsDelegate del, FontUserData userData, (uint Glyph, IntPtr Extents) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Glyph, out var extentsManaged);
			SetValue (a.Extents, extentsManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int FontGetGlyphContourPointProxyImplementation (IntPtr font, void* font_data, uint glyph, uint point_index, int* x, int* y, void* user_data) =>
		CallFontFunction (user_data, font_data, (Glyph: glyph, Point: point_index, X: (IntPtr)x, Y: (IntPtr)y), static (GlyphContourPointDelegate del, FontUserData userData, (uint Glyph, uint Point, IntPtr X, IntPtr Y) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Glyph, a.Point, out var xManaged, out var yManaged);
			SetValue (a.X, xManaged);
			SetValue (a.Y, yManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int FontGetGlyphNameProxyImplementation (IntPtr font, void* font_data, uint glyph, void* name, uint size, void* user_data) =>
		CallFontFunction (user_data, font_data, (Glyph: glyph, Name: (IntPtr)name, Size: size), static (GlyphNameDelegate del, FontUserData userData, (uint Glyph, IntPtr Name, uint Size) a) => {
			var result = del.Invoke (userData.Font, userData.FontData, a.Glyph, out var realName);
			if (!result)
				return 0;

			// the name is UTF-8, closed with a zero, and as long as the buffer allows
			if (a.Size > 0) {
				var bufferSpan = new Span<byte> ((void*)a.Name, (int)a.Size);
				Utf8.FromUtf16 (realName, bufferSpan.Slice (0, bufferSpan.Length - 1), out _, out var written);
				bufferSpan[written] = 0;
			}

			return 1;
		}, failure: 0);

	private static partial int FontGetGlyphFromNameProxyImplementation (IntPtr font, void* font_data, void* name, int len, uint* glyph, void* user_data) =>
		CallFontFunction (user_data, font_data, (Name: (IntPtr)name, Length: len, Glyph: (IntPtr)glyph), static (GlyphFromNameDelegate del, FontUserData userData, (IntPtr Name, int Length, IntPtr Glyph) a) => {
			var nameSpan = a.Length < 0
				? MemoryMarshal.CreateReadOnlySpanFromNullTerminated ((byte*)a.Name)
				: new ReadOnlySpan<byte> ((void*)a.Name, a.Length);
			var actualName = Encoding.UTF8.GetString (nameSpan);

			var result = del.Invoke (userData.Font, userData.FontData, actualName, out var glyphManaged);
			SetValue (a.Glyph, glyphManaged);
			return result ? 1 : 0;
		}, failure: 0);

	// What a callback gives back, unless the caller does not want it.
	private static void SetValue<T> (IntPtr address, T value)
		where T : unmanaged
	{
		if (address != IntPtr.Zero)
			*(T*)address = value;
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
