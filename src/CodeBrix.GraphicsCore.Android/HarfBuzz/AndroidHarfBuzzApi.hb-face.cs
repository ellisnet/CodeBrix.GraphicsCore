using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override IntPtr hb_face_create (IntPtr blob, uint index) =>
		HandleTable.Own (new HB.Face (Blob (blob), index));

	internal override IntPtr hb_face_get_empty () =>
		HandleTable.OwnShared (static () => HB.Face.Empty);

	internal override void hb_face_destroy (IntPtr face) =>
		HandleTable.Release (face);

	internal override void hb_face_set_index (IntPtr face, uint index) =>
		Face (face).Index = checked ((int)index);

	internal override void hb_face_set_upem (IntPtr face, uint upem) =>
		Face (face).UnitsPerEm = checked ((int)upem);

	internal override IntPtr hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy)
	{
		FaceTables tables = new FaceTables (reference_table_func, user_data);
		tables.Face = HandleTable.Own (new HB.Face (tables.GetTable, WhenReleased (destroy, user_data)));
		return tables.Face;
	}

	internal override IntPtr hb_face_reference_table (IntPtr face, uint tag) =>
		FaceTables.Reference (Face (face), tag);

	internal override uint hb_face_count (IntPtr blob) =>
		(uint)Blob (blob).FaceCount;

	internal override uint hb_face_get_glyph_count (IntPtr face) =>
		(uint)Face (face).GlyphCount;

	internal override void hb_face_set_glyph_count (IntPtr face, uint glyph_count) =>
		Face (face).GlyphCount = checked ((int)glyph_count);

	internal override uint hb_face_get_index (IntPtr face) =>
		(uint)Face (face).Index;

	internal override uint hb_face_get_upem (IntPtr face) =>
		(uint)Face (face).UnitsPerEm;

	internal override bool hb_face_is_immutable (IntPtr face) =>
		Face (face).IsImmutable;

	internal override void hb_face_make_immutable (IntPtr face) =>
		Face (face).MakeImmutable ();

	internal override uint hb_face_get_table_tags (IntPtr face, uint start_offset, uint* table_count, uint* table_tags) =>
		CopyPart (Array.ConvertAll (Face (face).Tables, static tag => (uint)tag), start_offset, table_count, table_tags);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_face_builder_add_table (IntPtr face, uint tag, IntPtr blob) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_builder_create () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_face_builder_sort_tables (IntPtr face, uint* tags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_face_collect_nominal_glyph_mapping (IntPtr face, IntPtr mapping, IntPtr unicodes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_face_collect_unicodes (IntPtr face, IntPtr @out) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_face_collect_variation_selectors (IntPtr face, IntPtr @out) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_face_collect_variation_unicodes (IntPtr face, uint variation_selector, IntPtr @out) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_create_from_file_or_fail (void* file_name, uint index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_create_from_file_or_fail_using (void* file_name, uint index, void* loader_name) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_create_or_fail (IntPtr blob, uint index) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_create_or_fail_using (IntPtr blob, uint index, void* loader_name) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void** hb_face_list_loaders () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_reference (IntPtr face) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_face_reference_blob (IntPtr face) =>
		throw NotOnAndroid.Operation ();
}
