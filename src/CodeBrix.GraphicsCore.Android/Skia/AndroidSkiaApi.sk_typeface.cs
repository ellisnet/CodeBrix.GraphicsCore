using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override int sk_fontmgr_count_families (IntPtr param0) =>
		FontManager (param0).FontFamilyCount;

	internal override void sk_fontmgr_get_family_name (IntPtr param0, int index, IntPtr familyName) =>
		HandleTable.Get<NativeText> (familyName).Set (FontManager (param0).GetFamilyName (index));

	internal override IntPtr sk_fontmgr_create_styleset (IntPtr param0, int index) =>
		HandleTable.Own (FontManager (param0).GetFontStyles (index));

	internal override IntPtr sk_fontmgr_match_family_style_character (IntPtr param0, IntPtr familyName, IntPtr style, String[] bcp47, int bcp47Count, int character) =>
		HandleTable.Own ((Manager: FontManager (param0), Name: Marshal.PtrToStringUTF8 (familyName), Style: FontStyle (style), bcp47, character),
			static of => of.Manager.MatchCharacter (of.Name, of.Style, of.bcp47, of.character));

	internal override IntPtr sk_fontstyleset_create_empty () =>
		HandleTable.Own (new S.SKFontStyleSet ());

	internal override int sk_fontstyleset_get_count (IntPtr fss) =>
		HandleTable.Get<S.SKFontStyleSet> (fss).Count;

	internal override IntPtr sk_fontstyleset_create_typeface (IntPtr fss, int index) =>
		HandleTable.Own ((Set: HandleTable.Get<S.SKFontStyleSet> (fss), index), static of => of.Set.CreateTypeface (of.index));

	internal override IntPtr sk_fontstyleset_match_style (IntPtr fss, IntPtr style) =>
		HandleTable.Own ((Set: HandleTable.Get<S.SKFontStyleSet> (fss), Style: FontStyle (style)), static of => of.Set.CreateTypeface (of.Style));

	internal override void sk_fontstyleset_get_style (IntPtr fss, int index, IntPtr fs, IntPtr style)
	{
		S.SKFontStyleSet set = HandleTable.Get<S.SKFontStyleSet> (fss);
		if (fs != IntPtr.Zero) HandleTable.Replace (fs, set[index]);
		if (style != IntPtr.Zero) HandleTable.Get<NativeText> (style).Set (set.GetStyleName (index));
	}

	internal override IntPtr sk_typeface_create_empty () =>
		HandleTable.OwnShared (static () => S.SKTypeface.Empty);

	internal override int sk_typeface_count_glyphs (IntPtr typeface) =>
		Typeface (typeface).GlyphCount;

	internal override int sk_typeface_count_tables (IntPtr typeface) =>
		Typeface (typeface).TableCount;

	internal override IntPtr sk_typeface_get_family_name (IntPtr typeface) =>
		HandleTable.Own (new NativeText (Typeface (typeface).FamilyName));

	internal override IntPtr sk_typeface_get_post_script_name (IntPtr typeface) =>
		HandleTable.Own (new NativeText (Typeface (typeface).PostScriptName));

	internal override GfxFontStyleSlant sk_typeface_get_font_slant (IntPtr typeface) =>
		(GfxFontStyleSlant)Typeface (typeface).FontSlant;

	internal override int sk_typeface_get_font_weight (IntPtr typeface) =>
		Typeface (typeface).FontWeight;

	internal override int sk_typeface_get_font_width (IntPtr typeface) =>
		Typeface (typeface).FontWidth;

	internal override IntPtr sk_typeface_get_fontstyle (IntPtr typeface) =>
		HandleTable.Own (Typeface (typeface).FontStyle);

	internal override bool sk_typeface_is_fixed_pitch (IntPtr typeface) =>
		Typeface (typeface).IsFixedPitch;

	internal override bool sk_typeface_get_kerning_pair_adjustments (IntPtr typeface, ushort* glyphs, int count, int* adjustments) =>
		count == 0
			? Typeface (typeface).HasGetKerningPairAdjustments
			: Typeface (typeface).GetKerningPairAdjustments (new ReadOnlySpan<ushort> (glyphs, count), new Span<int> (adjustments, count - 1));

	internal override IntPtr sk_typeface_get_table_size (IntPtr typeface, uint tag) =>
		Typeface (typeface).GetTableSize (tag);

	internal override int sk_typeface_get_table_tags (IntPtr typeface, uint* tags)
	{
		if (tags == null) return Typeface (typeface).TableCount;
		if (!Typeface (typeface).TryGetTableTags (out uint[] found)) return 0;
		found.CopyTo (new Span<uint> (tags, found.Length));
		return found.Length;
	}

	internal override IntPtr sk_typeface_get_table_data (IntPtr typeface, uint tag, IntPtr offset, IntPtr length, void* data)
	{
		// The native function returns how many bytes there are from the offset on, at most the length.
		long available = Math.Clamp (Typeface (typeface).GetTableSize (tag) - (long)offset, 0, (long)length);
		if (available == 0) return IntPtr.Zero;
		return data == null || Typeface (typeface).TryGetTableData (tag, Size (offset), Size (length), (IntPtr)data) ? (IntPtr)available : IntPtr.Zero;
	}

	internal override int sk_typeface_get_variation_design_parameters (IntPtr typeface, GfxFontVariationAxis* parameters, int parameterCount) =>
		parameters == null
			? Typeface (typeface).VariationDesignParameterCount
			: Typeface (typeface).GetVariationDesignParameters (new Span<S.SKFontVariationAxis> (parameters, parameterCount));

	internal override int sk_typeface_get_variation_design_position (IntPtr typeface, GfxFontVariationPositionCoordinate* coordinates, int coordinateCount) =>
		coordinates == null
			? Typeface (typeface).VariationDesignPositionCount
			: Typeface (typeface).GetVariationDesignPosition (new Span<S.SKFontVariationPositionCoordinate> (coordinates, coordinateCount));

	internal override IntPtr sk_typeface_clone_with_arguments (IntPtr typeface, GfxFontVariationPositionCoordinate* coordinates, int coordinateCount, int collectionIndex, int paletteIndex, GfxFontPaletteOverride* paletteOverrides, int paletteOverrideCount)
	{
		S.SKFontArguments arguments = new S.SKFontArguments {
			VariationDesignPosition = new ReadOnlySpan<S.SKFontVariationPositionCoordinate> (coordinates, coordinateCount),
			CollectionIndex = collectionIndex,
			PaletteIndex = paletteIndex,
			PaletteOverrides = new ReadOnlySpan<S.SKFontPaletteOverride> (paletteOverrides, paletteOverrideCount),
		};
		return HandleTable.Own (Typeface (typeface).Clone (arguments));
	}

	internal override IntPtr sk_fontmgr_create_default () =>
		HandleTable.Own (S.SKFontManager.CreateDefault ());

	// The main library asks for the default typeface only, by a null name and the normal style. Skia's rules for another
	// name (take the default when there is no match) are not in SkiaSharp's public API.
	internal override IntPtr sk_fontmgr_legacy_create_typeface (IntPtr param0, IntPtr familyName, IntPtr style)
	{
		S.SKFontStyle wanted = FontStyle (style);
		if (familyName != IntPtr.Zero || wanted.Weight != S.SKFontStyle.Normal.Weight || wanted.Width != S.SKFontStyle.Normal.Width || wanted.Slant != S.SKFontStyle.Normal.Slant)
			throw NotOnAndroid.With ("a family name or a style");
		return HandleTable.Own (0, static _ => S.SKTypeface.CreateDefault ());
	}

	internal override IntPtr sk_fontmgr_match_family (IntPtr param0, IntPtr familyName) =>
		HandleTable.Own (FontManager (param0).GetFontStyles (Marshal.PtrToStringUTF8 (familyName)));

	internal override IntPtr sk_fontmgr_match_family_style (IntPtr param0, IntPtr familyName, IntPtr style) =>
		HandleTable.Own ((Manager: FontManager (param0), Name: Marshal.PtrToStringUTF8 (familyName), Style: FontStyle (style)), static of => of.Manager.MatchFamily (of.Name, of.Style));

	internal override IntPtr sk_fontmgr_create_from_data (IntPtr param0, IntPtr data, int index) =>
		HandleTable.Own (FontManager (param0).CreateTypeface (Data (data), index));

	internal override IntPtr sk_fontmgr_create_from_file (IntPtr param0, void* path, int index) =>
		HandleTable.Own (FontManager (param0).CreateTypeface (Marshal.PtrToStringUTF8 ((IntPtr)path), index));

	internal override IntPtr sk_fontmgr_create_from_stream (IntPtr param0, IntPtr stream, int index)
	{
		IntPtr typeface = HandleTable.Own (FontManager (param0).CreateTypeface (StreamAsset (stream), index));
		HandleTable.GiveTo (stream, typeface);
		return typeface;
	}

	internal override IntPtr sk_fontstyle_new (int weight, int width, GfxFontStyleSlant slant) =>
		HandleTable.Own (new S.SKFontStyle (weight, width, (S.SKFontStyleSlant)slant));

	internal override void sk_fontstyle_delete (IntPtr fs) =>
		HandleTable.Release (fs);

	internal override GfxFontStyleSlant sk_fontstyle_get_slant (IntPtr fs) =>
		(GfxFontStyleSlant)FontStyle (fs).Slant;

	internal override int sk_fontstyle_get_weight (IntPtr fs) =>
		FontStyle (fs).Weight;

	internal override int sk_fontstyle_get_width (IntPtr fs) =>
		FontStyle (fs).Width;

	internal override int sk_typeface_get_units_per_em (IntPtr typeface) =>
		Typeface (typeface).UnitsPerEm;

	internal override IntPtr sk_typeface_open_stream (IntPtr typeface, int* ttcIndex) =>
		HandleTable.Own (Typeface (typeface).OpenStream (out *ttcIndex));

	internal override void sk_fontmgr_unref (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override void sk_fontstyleset_unref (IntPtr fss) =>
		HandleTable.Release (fss);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr sk_typeface_copy_table_data (IntPtr typeface, uint tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override ushort sk_typeface_unichar_to_glyph (IntPtr typeface, int unichar) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_typeface_unichars_to_glyphs (IntPtr typeface, int* unichars, int count, ushort* glyphs) =>
		throw NotOnAndroid.Operation ();

	internal override void sk_typeface_unref (IntPtr typeface) =>
		HandleTable.Release (typeface);
}
