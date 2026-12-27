using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-face_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override bool hb_face_builder_add_table (hb_face_t face, UInt32 tag, hb_blob_t blob) =>
		Native.hb_face_builder_add_table (face, tag, blob);

	internal override hb_face_t hb_face_builder_create () =>
		Native.hb_face_builder_create ();

	internal override void hb_face_builder_sort_tables (hb_face_t face, UInt32* tags) =>
		Native.hb_face_builder_sort_tables (face, tags);

	internal override void hb_face_collect_nominal_glyph_mapping (hb_face_t face, hb_map_t mapping, hb_set_t unicodes) =>
		Native.hb_face_collect_nominal_glyph_mapping (face, mapping, unicodes);

	internal override void hb_face_collect_unicodes (hb_face_t face, hb_set_t @out) =>
		Native.hb_face_collect_unicodes (face, @out);

	internal override void hb_face_collect_variation_selectors (hb_face_t face, hb_set_t @out) =>
		Native.hb_face_collect_variation_selectors (face, @out);

	internal override void hb_face_collect_variation_unicodes (hb_face_t face, UInt32 variation_selector, hb_set_t @out) =>
		Native.hb_face_collect_variation_unicodes (face, variation_selector, @out);

	internal override UInt32 hb_face_count (hb_blob_t blob) =>
		Native.hb_face_count (blob);

	internal override hb_face_t hb_face_create (hb_blob_t blob, UInt32 index) =>
		Native.hb_face_create (blob, index);

	internal override hb_face_t hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy) =>
		Native.hb_face_create_for_tables (reference_table_func, user_data, destroy);

	internal override hb_face_t hb_face_create_from_file_or_fail (void* file_name, UInt32 index) =>
		Native.hb_face_create_from_file_or_fail (file_name, index);

	internal override hb_face_t hb_face_create_from_file_or_fail_using (void* file_name, UInt32 index, void* loader_name) =>
		Native.hb_face_create_from_file_or_fail_using (file_name, index, loader_name);

	internal override hb_face_t hb_face_create_or_fail (hb_blob_t blob, UInt32 index) =>
		Native.hb_face_create_or_fail (blob, index);

	internal override hb_face_t hb_face_create_or_fail_using (hb_blob_t blob, UInt32 index, void* loader_name) =>
		Native.hb_face_create_or_fail_using (blob, index, loader_name);

	internal override void hb_face_destroy (hb_face_t face) =>
		Native.hb_face_destroy (face);

	internal override hb_face_t hb_face_get_empty () =>
		Native.hb_face_get_empty ();

	internal override UInt32 hb_face_get_glyph_count (hb_face_t face) =>
		Native.hb_face_get_glyph_count (face);

	internal override UInt32 hb_face_get_index (hb_face_t face) =>
		Native.hb_face_get_index (face);

	internal override UInt32 hb_face_get_table_tags (hb_face_t face, UInt32 start_offset, UInt32* table_count, UInt32* table_tags) =>
		Native.hb_face_get_table_tags (face, start_offset, table_count, table_tags);

	internal override UInt32 hb_face_get_upem (hb_face_t face) =>
		Native.hb_face_get_upem (face);

	internal override bool hb_face_is_immutable (hb_face_t face) =>
		Native.hb_face_is_immutable (face);

	internal override void** hb_face_list_loaders () =>
		Native.hb_face_list_loaders ();

	internal override void hb_face_make_immutable (hb_face_t face) =>
		Native.hb_face_make_immutable (face);

	internal override hb_face_t hb_face_reference (hb_face_t face) =>
		Native.hb_face_reference (face);

	internal override hb_blob_t hb_face_reference_blob (hb_face_t face) =>
		Native.hb_face_reference_blob (face);

	internal override hb_blob_t hb_face_reference_table (hb_face_t face, UInt32 tag) =>
		Native.hb_face_reference_table (face, tag);

	internal override void hb_face_set_glyph_count (hb_face_t face, UInt32 glyph_count) =>
		Native.hb_face_set_glyph_count (face, glyph_count);

	internal override void hb_face_set_index (hb_face_t face, UInt32 index) =>
		Native.hb_face_set_index (face, index);

	internal override void hb_face_set_upem (hb_face_t face, UInt32 upem) =>
		Native.hb_face_set_upem (face, upem);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_add_table")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_face_builder_add_table (hb_face_t face, UInt32 tag, hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_builder_create ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_builder_sort_tables")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_builder_sort_tables (hb_face_t face, UInt32* tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_nominal_glyph_mapping")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_collect_nominal_glyph_mapping (hb_face_t face, hb_map_t mapping, hb_set_t unicodes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_unicodes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_collect_unicodes (hb_face_t face, hb_set_t @out);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_variation_selectors")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_collect_variation_selectors (hb_face_t face, hb_set_t @out);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_collect_variation_unicodes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_collect_variation_unicodes (hb_face_t face, UInt32 variation_selector, hb_set_t @out);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_face_count (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create (hb_blob_t blob, UInt32 index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_for_tables")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create_for_tables (void* reference_table_func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_from_file_or_fail")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create_from_file_or_fail (/* char */ void* file_name, UInt32 index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_from_file_or_fail_using")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create_from_file_or_fail_using (/* char */ void* file_name, UInt32 index, /* char */ void* loader_name);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_or_fail")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create_or_fail (hb_blob_t blob, UInt32 index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_create_or_fail_using")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_create_or_fail_using (hb_blob_t blob, UInt32 index, /* char */ void* loader_name);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_destroy (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_glyph_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_face_get_glyph_count (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_face_get_index (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_table_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_face_get_table_tags (hb_face_t face, UInt32 start_offset, UInt32* table_count, UInt32* table_tags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_get_upem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_face_get_upem (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_face_is_immutable (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_list_loaders")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void** hb_face_list_loaders ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_make_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_make_immutable (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_face_t hb_face_reference (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference_blob")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_face_reference_blob (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_reference_table")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_face_reference_table (hb_face_t face, UInt32 tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_glyph_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_set_glyph_count (hb_face_t face, UInt32 glyph_count);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_index")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_set_index (hb_face_t face, UInt32 index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_face_set_upem")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_face_set_upem (hb_face_t face, UInt32 upem);
	}
}
