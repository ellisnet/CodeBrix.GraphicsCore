using System;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-face_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual bool hb_face_builder_add_table (hb_face_t face, UInt32 tag, hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_face_builder_add_table));

	internal virtual hb_face_t hb_face_builder_create () =>
		throw NativeBackend.NotSupported (nameof (hb_face_builder_create));

	internal virtual void hb_face_builder_sort_tables (hb_face_t face, UInt32* tags) =>
		throw NativeBackend.NotSupported (nameof (hb_face_builder_sort_tables));

	internal virtual void hb_face_collect_nominal_glyph_mapping (hb_face_t face, hb_map_t mapping, hb_set_t unicodes) =>
		throw NativeBackend.NotSupported (nameof (hb_face_collect_nominal_glyph_mapping));

	internal virtual void hb_face_collect_unicodes (hb_face_t face, hb_set_t @out) =>
		throw NativeBackend.NotSupported (nameof (hb_face_collect_unicodes));

	internal virtual void hb_face_collect_variation_selectors (hb_face_t face, hb_set_t @out) =>
		throw NativeBackend.NotSupported (nameof (hb_face_collect_variation_selectors));

	internal virtual void hb_face_collect_variation_unicodes (hb_face_t face, UInt32 variation_selector, hb_set_t @out) =>
		throw NativeBackend.NotSupported (nameof (hb_face_collect_variation_unicodes));

	internal virtual UInt32 hb_face_count (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_face_count));

	internal virtual hb_face_t hb_face_create (hb_blob_t blob, UInt32 index) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create));

	internal virtual hb_face_t hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create_for_tables));

	internal virtual hb_face_t hb_face_create_from_file_or_fail (void* file_name, UInt32 index) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create_from_file_or_fail));

	internal virtual hb_face_t hb_face_create_from_file_or_fail_using (void* file_name, UInt32 index, void* loader_name) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create_from_file_or_fail_using));

	internal virtual hb_face_t hb_face_create_or_fail (hb_blob_t blob, UInt32 index) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create_or_fail));

	internal virtual hb_face_t hb_face_create_or_fail_using (hb_blob_t blob, UInt32 index, void* loader_name) =>
		throw NativeBackend.NotSupported (nameof (hb_face_create_or_fail_using));

	internal virtual void hb_face_destroy (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_destroy));

	internal virtual hb_face_t hb_face_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_face_get_empty));

	internal virtual UInt32 hb_face_get_glyph_count (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_get_glyph_count));

	internal virtual UInt32 hb_face_get_index (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_get_index));

	internal virtual UInt32 hb_face_get_table_tags (hb_face_t face, UInt32 start_offset, UInt32* table_count, UInt32* table_tags) =>
		throw NativeBackend.NotSupported (nameof (hb_face_get_table_tags));

	internal virtual UInt32 hb_face_get_upem (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_get_upem));

	internal virtual bool hb_face_is_immutable (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_is_immutable));

	internal virtual void** hb_face_list_loaders () =>
		throw NativeBackend.NotSupported (nameof (hb_face_list_loaders));

	internal virtual void hb_face_make_immutable (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_make_immutable));

	internal virtual hb_face_t hb_face_reference (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_reference));

	internal virtual hb_blob_t hb_face_reference_blob (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_face_reference_blob));

	internal virtual hb_blob_t hb_face_reference_table (hb_face_t face, UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (hb_face_reference_table));

	internal virtual void hb_face_set_glyph_count (hb_face_t face, UInt32 glyph_count) =>
		throw NativeBackend.NotSupported (nameof (hb_face_set_glyph_count));

	internal virtual void hb_face_set_index (hb_face_t face, UInt32 index) =>
		throw NativeBackend.NotSupported (nameof (hb_face_set_index));

	internal virtual void hb_face_set_upem (hb_face_t face, UInt32 upem) =>
		throw NativeBackend.NotSupported (nameof (hb_face_set_upem));
}
