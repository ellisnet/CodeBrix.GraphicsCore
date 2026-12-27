using System;
using System.Runtime.CompilerServices;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override IntPtr hb_font_create (IntPtr face) =>
		HandleTable.Own (new HB.Font (Face (face)));

	internal override IntPtr hb_font_create_sub_font (IntPtr parent) =>
		HandleTable.Own (new HB.Font (Font (parent)));

	internal override void hb_font_destroy (IntPtr font) =>
		HandleTable.Release (font);

	internal override void hb_font_set_scale (IntPtr font, int x_scale, int y_scale) =>
		Font (font).SetScale (x_scale, y_scale);

	internal override void hb_font_get_scale (IntPtr font, int* x_scale, int* y_scale) =>
		Font (font).GetScale (out *x_scale, out *y_scale);

	// The coordinates that hb_font_get_var_coords_normalized returned for a font: they stay where they are until they change.
	private static readonly ConditionalWeakTable<HB.Font, StrongBox<int[]>> Coordinates = new ConditionalWeakTable<HB.Font, StrongBox<int[]>> ();

	internal override bool hb_font_get_h_extents (IntPtr font, FontExtents* extents) =>
		Font (font).TryGetHorizontalFontExtents (out *(HB.FontExtents*)extents);

	internal override bool hb_font_get_v_extents (IntPtr font, FontExtents* extents) =>
		Font (font).TryGetVerticalFontExtents (out *(HB.FontExtents*)extents);

	internal override void hb_font_get_extents_for_direction (IntPtr font, Direction direction, FontExtents* extents) =>
		*(HB.FontExtents*)extents = Font (font).GetFontExtentsForDirection ((HB.Direction)direction);

	internal override bool hb_font_get_glyph (IntPtr font, uint unicode, uint variation_selector, uint* glyph) =>
		Font (font).TryGetGlyph (unicode, variation_selector, out *glyph);

	internal override bool hb_font_get_nominal_glyph (IntPtr font, uint unicode, uint* glyph) =>
		Font (font).TryGetNominalGlyph (unicode, out *glyph);

	internal override bool hb_font_get_variation_glyph (IntPtr font, uint unicode, uint variation_selector, uint* glyph) =>
		Font (font).TryGetVariationGlyph (unicode, variation_selector, out *glyph);

	internal override int hb_font_get_glyph_h_advance (IntPtr font, uint glyph) =>
		Font (font).GetHorizontalGlyphAdvance (glyph);

	internal override int hb_font_get_glyph_v_advance (IntPtr font, uint glyph) =>
		Font (font).GetVerticalGlyphAdvance (glyph);

	internal override void hb_font_get_glyph_h_advances (IntPtr font, uint count, uint* first_glyph, uint glyph_stride, int* first_advance, uint advance_stride) =>
		Write (Font (font).GetHorizontalGlyphAdvances (Read (first_glyph, count, glyph_stride)), first_advance, advance_stride);

	internal override void hb_font_get_glyph_v_advances (IntPtr font, uint count, uint* first_glyph, uint glyph_stride, int* first_advance, uint advance_stride) =>
		Write (Font (font).GetVerticalGlyphAdvances (Read (first_glyph, count, glyph_stride)), first_advance, advance_stride);

	internal override void hb_font_get_glyph_advance_for_direction (IntPtr font, uint glyph, Direction direction, int* x, int* y) =>
		Font (font).GetGlyphAdvanceForDirection (glyph, (HB.Direction)direction, out *x, out *y);

	internal override void hb_font_get_glyph_advances_for_direction (IntPtr font, Direction direction, uint count, uint* first_glyph, uint glyph_stride, int* first_advance, uint advance_stride) =>
		Write (Font (font).GetGlyphAdvancesForDirection (Read (first_glyph, count, glyph_stride), (HB.Direction)direction), first_advance, advance_stride);

	internal override bool hb_font_get_glyph_h_origin (IntPtr font, uint glyph, int* x, int* y) =>
		Font (font).TryGetHorizontalGlyphOrigin (glyph, out *x, out *y);

	internal override bool hb_font_get_glyph_v_origin (IntPtr font, uint glyph, int* x, int* y) =>
		Font (font).TryGetVerticalGlyphOrigin (glyph, out *x, out *y);

	internal override int hb_font_get_glyph_h_kerning (IntPtr font, uint left_glyph, uint right_glyph) =>
		Font (font).GetHorizontalGlyphKerning (left_glyph, right_glyph);

	internal override bool hb_font_get_glyph_extents (IntPtr font, uint glyph, GlyphExtents* extents) =>
		Font (font).TryGetGlyphExtents (glyph, out *(HB.GlyphExtents*)extents);

	internal override bool hb_font_get_glyph_contour_point (IntPtr font, uint glyph, uint point_index, int* x, int* y) =>
		Font (font).TryGetGlyphContourPoint (glyph, point_index, out *x, out *y);

	internal override bool hb_font_get_glyph_contour_point_for_origin (IntPtr font, uint glyph, uint point_index, Direction direction, int* x, int* y) =>
		Font (font).TryGetGlyphContourPointForOrigin (glyph, point_index, (HB.Direction)direction, out *x, out *y);

	internal override bool hb_font_get_glyph_name (IntPtr font, uint glyph, void* name, uint size)
	{
		bool found = Font (font).TryGetGlyphName (glyph, out string text);
		CopyText (found ? text : "", name, size);
		return found;
	}

	internal override bool hb_font_get_glyph_from_name (IntPtr font, string name, int len, uint* glyph)
	{
		// HarfBuzzSharp passes the number of characters where HarfBuzz wants the number of bytes. As many zeros at the
		// end as there are more bytes make them equal; HarfBuzz does not read the zeros.
		string text = FirstPart (name, len);
		return Font (font).TryGetGlyphFromName (text.PadRight (Encoding.UTF8.GetByteCount (text), '\0'), out *glyph);
	}

	internal override void hb_font_glyph_to_string (IntPtr font, uint glyph, void* s, uint size) =>
		CopyText (Font (font).GlyphToString (glyph), s, size);

	internal override bool hb_font_glyph_from_string (IntPtr font, string s, int len, uint* glyph) =>
		Font (font).TryGetGlyphFromString (FirstPart (s, len), out *glyph);

	internal override void hb_font_set_variations (IntPtr font, Variation* variations, uint variations_length) =>
		Font (font).SetVariations (new ReadOnlySpan<HB.Variation> (variations, checked ((int)variations_length)));

	internal override void hb_font_set_var_coords_design (IntPtr font, float* coords, uint coords_length) =>
		Font (font).SetVariationCoordsDesign (new ReadOnlySpan<float> (coords, checked ((int)coords_length)));

	internal override void hb_font_set_var_coords_normalized (IntPtr font, int* coords, uint coords_length) =>
		Font (font).SetVariationCoordsNormalized (new ReadOnlySpan<int> (coords, checked ((int)coords_length)));

	internal override void hb_font_set_var_named_instance (IntPtr font, uint instance_index) =>
		Font (font).SetVariationNamedInstance (checked ((int)instance_index));

	internal override int* hb_font_get_var_coords_normalized (IntPtr font, uint* length)
	{
		int[] current = Font (font).VariationCoordsNormalized;
		if (length != null) *length = (uint)current.Length;
		if (current.Length == 0) return null;
		StrongBox<int[]> returned = Coordinates.GetOrCreateValue (Font (font));
		lock (returned) {
			if (returned.Value == null || !returned.Value.AsSpan ().SequenceEqual (current)) {
				returned.Value = GC.AllocateUninitializedArray<int> (current.Length, pinned: true);
				current.CopyTo (returned.Value, 0);
			}

			return (int*)Unsafe.AsPointer (ref returned.Value[0]);
		}
	}

	internal override IntPtr hb_font_funcs_create () =>
		HandleTable.Own (new SettableFontFunctions ());

	internal override IntPtr hb_font_funcs_get_empty () =>
		HandleTable.OwnShared (static () => HB.FontFunctions.Empty);

	internal override void hb_font_funcs_destroy (IntPtr ffuncs) =>
		HandleTable.Release (ffuncs);

	internal override bool hb_font_funcs_is_immutable (IntPtr ffuncs) =>
		FontFunctions (ffuncs).IsImmutable;

	internal override void hb_font_funcs_make_immutable (IntPtr ffuncs) =>
		FontFunctions (ffuncs).MakeImmutable ();

	internal override void hb_font_set_funcs (IntPtr font, IntPtr klass, void* font_data, void* destroy) =>
		Font (font).SetFontFunctions (FontFunctions (klass), new FontData (font, font_data), WhenReleased (destroy, font_data));

	// Callbacks. "data" is the FontData of hb_font_set_funcs.

	internal override void hb_font_funcs_set_font_h_extents_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetHorizontalFontExtentsDelegate (
			(HB.Font _, object data, out HB.FontExtents extents) => {
				HB.FontExtents read = default;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, HB.FontExtents*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), &read, user_data);
				extents = read;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_font_v_extents_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetVerticalFontExtentsDelegate (
			(HB.Font _, object data, out HB.FontExtents extents) => {
				HB.FontExtents read = default;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, HB.FontExtents*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), &read, user_data);
				extents = read;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_variation_glyph_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetVariationGlyphDelegate (
			(HB.Font _, object data, uint unicode, uint selector, out uint glyph) => {
				uint read = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint, uint*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), unicode, selector, &read, user_data);
				glyph = read;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_h_origin_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetHorizontalGlyphOriginDelegate (
			(HB.Font _, object data, uint glyph, out int x, out int y) => {
				int readX = 0, readY = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, int*, int*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), glyph, &readX, &readY, user_data);
				(x, y) = (readX, readY);
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_v_origin_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetVerticalGlyphOriginDelegate (
			(HB.Font _, object data, uint glyph, out int x, out int y) => {
				int readX = 0, readY = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, int*, int*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), glyph, &readX, &readY, user_data);
				(x, y) = (readX, readY);
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_h_kerning_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetHorizontalGlyphKerningDelegate (
			(_, data, first, second) => ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), first, second, user_data),
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_extents_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetGlyphExtentsDelegate (
			(HB.Font _, object data, uint glyph, out HB.GlyphExtents extents) => {
				HB.GlyphExtents read = default;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, HB.GlyphExtents*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), glyph, &read, user_data);
				extents = read;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_contour_point_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetGlyphContourPointDelegate (
			(HB.Font _, object data, uint glyph, uint point, out int x, out int y) => {
				int readX = 0, readY = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint, int*, int*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), glyph, point, &readX, &readY, user_data);
				(x, y) = (readX, readY);
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_name_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetGlyphNameDelegate (
			(HB.Font _, object data, uint glyph, out string name) => {
				// Twice as long as the function is told, because the main library's writes UTF-16.
				byte* bytes = stackalloc byte[2 * GlyphNames.Size + 2];
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, void*, uint, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), glyph, bytes, GlyphNames.Size, user_data);
				name = result != 0 ? GlyphNames.ToHarfBuzzSharp (bytes) : "";
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_font_funcs_set_glyph_from_name_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		FontFunctions (ffuncs).SetGlyphFromNameDelegate (
			(HB.Font _, object data, string name, out uint glyph) => {
				uint read = 0;
				int result;
				fixed (byte* bytes = GlyphNames.FromHarfBuzzSharp (name, out int length))
					result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, void*, int, uint*, void*, int>)func) (FontData.FontOf (data), FontData.Of (data), bytes, length, &read, user_data);
				glyph = read;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	// Functions for one glyph, and the same for many at once.

	internal override void hb_font_funcs_set_nominal_glyph_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetNominalGlyph (func, user_data, destroy);

	internal override void hb_font_funcs_set_nominal_glyphs_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetNominalGlyphs (func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_advance_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetAdvance (horizontal: true, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_h_advances_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetAdvances (horizontal: true, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_v_advance_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetAdvance (horizontal: false, func, user_data, destroy);

	internal override void hb_font_funcs_set_glyph_v_advances_func (IntPtr ffuncs, void* func, void* user_data, void* destroy) =>
		SettableFontFunctions.From (ffuncs).SetAdvances (horizontal: false, func, user_data, destroy);

	private static ReadOnlySpan<uint> Read (uint* first, uint count, uint stride)
	{
		if (stride == sizeof (uint)) return new ReadOnlySpan<uint> (first, checked ((int)count));
		uint[] values = new uint[count];
		for (int i = 0; i < values.Length; i++)
			values[i] = *(uint*)((byte*)first + ((nint)i * stride));
		return values;
	}

	private static void Write (int[] values, int* first, uint stride)
	{
		for (int i = 0; i < values.Length; i++)
			*(int*)((byte*)first + ((nint)i * stride)) = values[i];
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_add_glyph_origin_for_direction (IntPtr font, uint glyph, Direction direction, int* x, int* y) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_changed (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_font_funcs_reference (IntPtr ffuncs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_font_get_empty () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_font_get_face (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_get_glyph_extents_for_origin (IntPtr font, uint glyph, Direction direction, GlyphExtents* extents) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_get_glyph_h_origins (IntPtr font, uint count, uint* first_glyph, uint glyph_stride, int* first_x, uint x_stride, int* first_y, uint y_stride) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_get_glyph_kerning_for_direction (IntPtr font, uint first_glyph, uint second_glyph, Direction direction, int* x, int* y) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_get_glyph_origin_for_direction (IntPtr font, uint glyph, Direction direction, int* x, int* y) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_get_glyph_v_origins (IntPtr font, uint count, uint* first_glyph, uint glyph_stride, int* first_x, uint x_stride, int* first_y, uint y_stride) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_font_get_nominal_glyphs (IntPtr font, uint count, uint* first_unicode, uint unicode_stride, uint* first_glyph, uint glyph_stride) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_font_get_parent (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_get_ppem (IntPtr font, uint* x_ppem, uint* y_ppem) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override float hb_font_get_ptem (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_font_get_serial (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_get_synthetic_bold (IntPtr font, float* x_embolden, float* y_embolden, bool* in_place) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override float hb_font_get_synthetic_slant (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override float* hb_font_get_var_coords_design (IntPtr font, uint* length) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_font_get_var_named_instance (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_is_immutable (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_is_synthetic (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void** hb_font_list_funcs () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_make_immutable (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_font_reference (IntPtr font) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_funcs_data (IntPtr font, void* font_data, void* destroy) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_font_set_funcs_using (IntPtr font, void* name) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_parent (IntPtr font, IntPtr parent) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_ppem (IntPtr font, uint x_ppem, uint y_ppem) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_ptem (IntPtr font, float ptem) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_synthetic_bold (IntPtr font, float x_embolden, float y_embolden, bool in_place) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_synthetic_slant (IntPtr font, float slant) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_set_variation (IntPtr font, uint tag, float value) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_font_subtract_glyph_origin_for_direction (IntPtr font, uint glyph, Direction direction, int* x, int* y) =>
		throw NotOnAndroid.Operation ();
}
