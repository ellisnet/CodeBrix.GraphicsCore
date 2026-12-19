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
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_add_table")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_face_builder_add_table (hb_face_t face, UInt32 tag, hb_blob_t blob);

	// extern hb_face_t* hb_face_builder_create()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_builder_create ();

	// extern void hb_face_builder_sort_tables(hb_face_t* face, const hb_tag_t* tags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_sort_tables")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_builder_sort_tables (hb_face_t face, UInt32* tags);

	// extern void hb_face_collect_nominal_glyph_mapping(hb_face_t* face, hb_map_t* mapping, hb_set_t* unicodes)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_nominal_glyph_mapping")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_collect_nominal_glyph_mapping (hb_face_t face, hb_map_t mapping, hb_set_t unicodes);

	// extern void hb_face_collect_unicodes(hb_face_t* face, hb_set_t* out)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_unicodes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_collect_unicodes (hb_face_t face, hb_set_t @out);

	// extern void hb_face_collect_variation_selectors(hb_face_t* face, hb_set_t* out)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_variation_selectors")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_collect_variation_selectors (hb_face_t face, hb_set_t @out);

	// extern void hb_face_collect_variation_unicodes(hb_face_t* face, hb_codepoint_t variation_selector, hb_set_t* out)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_variation_unicodes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_collect_variation_unicodes (hb_face_t face, UInt32 variation_selector, hb_set_t @out);

	// extern unsigned int hb_face_count(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_face_count (hb_blob_t blob);

	// extern hb_face_t* hb_face_create(hb_blob_t* blob, unsigned int index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create (hb_blob_t blob, UInt32 index);

	// extern hb_face_t* hb_face_create_for_tables(hb_reference_table_func_t reference_table_func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_for_tables")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy);

	// extern hb_face_t* hb_face_create_from_file_or_fail(const char* file_name, unsigned int index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_from_file_or_fail")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create_from_file_or_fail (/* char */ void* file_name, UInt32 index);

	// extern hb_face_t* hb_face_create_from_file_or_fail_using(const char* file_name, unsigned int index, const char* loader_name)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_from_file_or_fail_using")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create_from_file_or_fail_using (/* char */ void* file_name, UInt32 index, /* char */ void* loader_name);

	// extern hb_face_t* hb_face_create_or_fail(hb_blob_t* blob, unsigned int index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_or_fail")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create_or_fail (hb_blob_t blob, UInt32 index);

	// extern hb_face_t* hb_face_create_or_fail_using(hb_blob_t* blob, unsigned int index, const char* loader_name)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_or_fail_using")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_create_or_fail_using (hb_blob_t blob, UInt32 index, /* char */ void* loader_name);

	// extern void hb_face_destroy(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_destroy (hb_face_t face);

	// extern hb_face_t* hb_face_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_get_empty ();

	// extern unsigned int hb_face_get_glyph_count(const hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_glyph_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_face_get_glyph_count (hb_face_t face);

	// extern unsigned int hb_face_get_index(const hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_face_get_index (hb_face_t face);

	// extern unsigned int hb_face_get_table_tags(const hb_face_t* face, unsigned int start_offset, unsigned int* table_count, hb_tag_t* table_tags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_table_tags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_face_get_table_tags (hb_face_t face, UInt32 start_offset, UInt32* table_count, UInt32* table_tags);

	// extern unsigned int hb_face_get_upem(const hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_upem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_face_get_upem (hb_face_t face);

	// extern hb_bool_t hb_face_is_immutable(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_face_is_immutable (hb_face_t face);

	// extern const char** hb_face_list_loaders()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_list_loaders")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void** hb_face_list_loaders ();

	// extern void hb_face_make_immutable(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_make_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_make_immutable (hb_face_t face);

	// extern hb_face_t* hb_face_reference(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_face_t hb_face_reference (hb_face_t face);

	// extern hb_blob_t* hb_face_reference_blob(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference_blob")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_face_reference_blob (hb_face_t face);

	// extern hb_blob_t* hb_face_reference_table(const hb_face_t* face, hb_tag_t tag)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference_table")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_face_reference_table (hb_face_t face, UInt32 tag);

	// extern void hb_face_set_glyph_count(hb_face_t* face, unsigned int glyph_count)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_glyph_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_set_glyph_count (hb_face_t face, UInt32 glyph_count);

	// extern void hb_face_set_index(hb_face_t* face, unsigned int index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_index")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_set_index (hb_face_t face, UInt32 index);

	// extern void hb_face_set_upem(hb_face_t* face, unsigned int upem)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_upem")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_face_set_upem (hb_face_t face, UInt32 upem);

	#endregion

}
