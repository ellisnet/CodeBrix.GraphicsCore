using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-face.h

	// extern hb_bool_t hb_face_builder_add_table(hb_face_t* face, hb_tag_t tag, hb_blob_t* blob)
	internal static bool hb_face_builder_add_table (hb_face_t face, UInt32 tag, hb_blob_t blob) =>
		Backend.hb_face_builder_add_table (NativeHandle.Live (face, "Face"), tag, NativeHandle.Live (blob, "Blob"));

	// extern hb_face_t* hb_face_builder_create()
	internal static hb_face_t hb_face_builder_create () =>
		Backend.hb_face_builder_create ();

	// extern void hb_face_builder_sort_tables(hb_face_t* face, const hb_tag_t* tags)
	internal static void hb_face_builder_sort_tables (hb_face_t face, UInt32* tags) =>
		Backend.hb_face_builder_sort_tables (NativeHandle.Live (face, "Face"), tags);

	// extern void hb_face_collect_nominal_glyph_mapping(hb_face_t* face, hb_map_t* mapping, hb_set_t* unicodes)
	internal static void hb_face_collect_nominal_glyph_mapping (hb_face_t face, hb_map_t mapping, hb_set_t unicodes) =>
		Backend.hb_face_collect_nominal_glyph_mapping (NativeHandle.Live (face, "Face"), NativeHandle.Live (mapping, "Map"), NativeHandle.Live (unicodes, "Set"));

	// extern void hb_face_collect_unicodes(hb_face_t* face, hb_set_t* out)
	internal static void hb_face_collect_unicodes (hb_face_t face, hb_set_t @out) =>
		Backend.hb_face_collect_unicodes (NativeHandle.Live (face, "Face"), NativeHandle.Live (@out, "Set"));

	// extern void hb_face_collect_variation_selectors(hb_face_t* face, hb_set_t* out)
	internal static void hb_face_collect_variation_selectors (hb_face_t face, hb_set_t @out) =>
		Backend.hb_face_collect_variation_selectors (NativeHandle.Live (face, "Face"), NativeHandle.Live (@out, "Set"));

	// extern void hb_face_collect_variation_unicodes(hb_face_t* face, hb_codepoint_t variation_selector, hb_set_t* out)
	internal static void hb_face_collect_variation_unicodes (hb_face_t face, UInt32 variation_selector, hb_set_t @out) =>
		Backend.hb_face_collect_variation_unicodes (NativeHandle.Live (face, "Face"), variation_selector, NativeHandle.Live (@out, "Set"));

	// extern unsigned int hb_face_count(hb_blob_t* blob)
	internal static UInt32 hb_face_count (hb_blob_t blob) =>
		Backend.hb_face_count (blob);

	// extern hb_face_t* hb_face_create(hb_blob_t* blob, unsigned int index)
	internal static hb_face_t hb_face_create (hb_blob_t blob, UInt32 index) =>
		Backend.hb_face_create (blob, index);

	// extern hb_face_t* hb_face_create_for_tables(hb_reference_table_func_t reference_table_func, void* user_data, hb_destroy_func_t destroy)
	internal static hb_face_t hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy) =>
		Backend.hb_face_create_for_tables (reference_table_func, user_data, destroy);

	// extern hb_face_t* hb_face_create_from_file_or_fail(const char* file_name, unsigned int index)
	internal static hb_face_t hb_face_create_from_file_or_fail (void* file_name, UInt32 index) =>
		Backend.hb_face_create_from_file_or_fail (file_name, index);

	// extern hb_face_t* hb_face_create_from_file_or_fail_using(const char* file_name, unsigned int index, const char* loader_name)
	internal static hb_face_t hb_face_create_from_file_or_fail_using (void* file_name, UInt32 index, void* loader_name) =>
		Backend.hb_face_create_from_file_or_fail_using (file_name, index, loader_name);

	// extern hb_face_t* hb_face_create_or_fail(hb_blob_t* blob, unsigned int index)
	internal static hb_face_t hb_face_create_or_fail (hb_blob_t blob, UInt32 index) =>
		Backend.hb_face_create_or_fail (NativeHandle.Live (blob, "Blob"), index);

	// extern hb_face_t* hb_face_create_or_fail_using(hb_blob_t* blob, unsigned int index, const char* loader_name)
	internal static hb_face_t hb_face_create_or_fail_using (hb_blob_t blob, UInt32 index, void* loader_name) =>
		Backend.hb_face_create_or_fail_using (NativeHandle.Live (blob, "Blob"), index, loader_name);

	// extern void hb_face_destroy(hb_face_t* face)
	internal static void hb_face_destroy (hb_face_t face) =>
		Backend.hb_face_destroy (face);

	// extern hb_face_t* hb_face_get_empty()
	internal static hb_face_t hb_face_get_empty () =>
		Backend.hb_face_get_empty ();

	// extern unsigned int hb_face_get_glyph_count(const hb_face_t* face)
	internal static UInt32 hb_face_get_glyph_count (hb_face_t face) =>
		Backend.hb_face_get_glyph_count (NativeHandle.Live (face, "Face"));

	// extern unsigned int hb_face_get_index(const hb_face_t* face)
	internal static UInt32 hb_face_get_index (hb_face_t face) =>
		Backend.hb_face_get_index (NativeHandle.Live (face, "Face"));

	// extern unsigned int hb_face_get_table_tags(const hb_face_t* face, unsigned int start_offset, unsigned int* table_count, hb_tag_t* table_tags)
	internal static UInt32 hb_face_get_table_tags (hb_face_t face, UInt32 start_offset, UInt32* table_count, UInt32* table_tags) =>
		Backend.hb_face_get_table_tags (NativeHandle.Live (face, "Face"), start_offset, table_count, table_tags);

	// extern unsigned int hb_face_get_upem(const hb_face_t* face)
	internal static UInt32 hb_face_get_upem (hb_face_t face) =>
		Backend.hb_face_get_upem (NativeHandle.Live (face, "Face"));

	// extern hb_bool_t hb_face_is_immutable(hb_face_t* face)
	internal static bool hb_face_is_immutable (hb_face_t face) =>
		Backend.hb_face_is_immutable (NativeHandle.Live (face, "Face"));

	// extern const char** hb_face_list_loaders()
	internal static void** hb_face_list_loaders () =>
		Backend.hb_face_list_loaders ();

	// extern void hb_face_make_immutable(hb_face_t* face)
	internal static void hb_face_make_immutable (hb_face_t face) =>
		Backend.hb_face_make_immutable (NativeHandle.Live (face, "Face"));

	// extern hb_face_t* hb_face_reference(hb_face_t* face)
	internal static hb_face_t hb_face_reference (hb_face_t face) =>
		Backend.hb_face_reference (face);

	// extern hb_blob_t* hb_face_reference_blob(hb_face_t* face)
	internal static hb_blob_t hb_face_reference_blob (hb_face_t face) =>
		Backend.hb_face_reference_blob (NativeHandle.Live (face, "Face"));

	// extern hb_blob_t* hb_face_reference_table(const hb_face_t* face, hb_tag_t tag)
	internal static hb_blob_t hb_face_reference_table (hb_face_t face, UInt32 tag) =>
		Backend.hb_face_reference_table (NativeHandle.Live (face, "Face"), tag);

	// extern void hb_face_set_glyph_count(hb_face_t* face, unsigned int glyph_count)
	internal static void hb_face_set_glyph_count (hb_face_t face, UInt32 glyph_count) =>
		Backend.hb_face_set_glyph_count (NativeHandle.Live (face, "Face"), glyph_count);

	// extern void hb_face_set_index(hb_face_t* face, unsigned int index)
	internal static void hb_face_set_index (hb_face_t face, UInt32 index) =>
		Backend.hb_face_set_index (NativeHandle.Live (face, "Face"), index);

	// extern void hb_face_set_upem(hb_face_t* face, unsigned int upem)
	internal static void hb_face_set_upem (hb_face_t face, UInt32 upem) =>
		Backend.hb_face_set_upem (NativeHandle.Live (face, "Face"), upem);

	#endregion

}
