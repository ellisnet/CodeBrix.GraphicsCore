using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_blob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-blob_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override hb_blob_t hb_blob_copy_writable_or_fail (hb_blob_t blob) =>
		Native.hb_blob_copy_writable_or_fail (blob);

	internal override hb_blob_t hb_blob_create (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		Native.hb_blob_create (data, length, mode, user_data, destroy);

	internal override hb_blob_t hb_blob_create_from_file (String file_name) =>
		Native.hb_blob_create_from_file (file_name);

	internal override hb_blob_t hb_blob_create_from_file_or_fail (void* file_name) =>
		Native.hb_blob_create_from_file_or_fail (file_name);

	internal override hb_blob_t hb_blob_create_or_fail (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		Native.hb_blob_create_or_fail (data, length, mode, user_data, destroy);

	internal override hb_blob_t hb_blob_create_sub_blob (hb_blob_t parent, UInt32 offset, UInt32 length) =>
		Native.hb_blob_create_sub_blob (parent, offset, length);

	internal override void hb_blob_destroy (hb_blob_t blob) =>
		Native.hb_blob_destroy (blob);

	internal override void* hb_blob_get_data (hb_blob_t blob, UInt32* length) =>
		Native.hb_blob_get_data (blob, length);

	internal override void* hb_blob_get_data_writable (hb_blob_t blob, UInt32* length) =>
		Native.hb_blob_get_data_writable (blob, length);

	internal override hb_blob_t hb_blob_get_empty () =>
		Native.hb_blob_get_empty ();

	internal override UInt32 hb_blob_get_length (hb_blob_t blob) =>
		Native.hb_blob_get_length (blob);

	internal override bool hb_blob_is_immutable (hb_blob_t blob) =>
		Native.hb_blob_is_immutable (blob);

	internal override void hb_blob_make_immutable (hb_blob_t blob) =>
		Native.hb_blob_make_immutable (blob);

	internal override hb_blob_t hb_blob_reference (hb_blob_t blob) =>
		Native.hb_blob_reference (blob);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_copy_writable_or_fail")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_copy_writable_or_fail (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_create (/* char */ void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_from_file")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_create_from_file ([MarshalAs (UnmanagedType.LPUTF8Str)] String file_name);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_from_file_or_fail")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_create_from_file_or_fail (/* char */ void* file_name);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_or_fail")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_create_or_fail (/* char */ void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_sub_blob")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_create_sub_blob (hb_blob_t parent, UInt32 offset, UInt32 length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_blob_destroy (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_blob_get_data (hb_blob_t blob, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_data_writable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_blob_get_data_writable (hb_blob_t blob, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_blob_get_length (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_blob_is_immutable (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_make_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_blob_make_immutable (hb_blob_t blob);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_blob_reference (hb_blob_t blob);
	}
}
