using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_blob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-blob.h

	// extern hb_blob_t* hb_blob_copy_writable_or_fail(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_copy_writable_or_fail")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_copy_writable_or_fail (hb_blob_t blob);

	// extern hb_blob_t* hb_blob_create(const char* data, unsigned int length, hb_memory_mode_t mode, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_create (/* char */ void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy);

	// extern hb_blob_t* hb_blob_create_from_file(const char* file_name)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_from_file")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_create_from_file ([MarshalAs (UnmanagedType.LPStr)] String file_name);

	// extern hb_blob_t* hb_blob_create_from_file_or_fail(const char* file_name)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_from_file_or_fail")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_create_from_file_or_fail (/* char */ void* file_name);

	// extern hb_blob_t* hb_blob_create_or_fail(const char* data, unsigned int length, hb_memory_mode_t mode, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_or_fail")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_create_or_fail (/* char */ void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy);

	// extern hb_blob_t* hb_blob_create_sub_blob(hb_blob_t* parent, unsigned int offset, unsigned int length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_create_sub_blob")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_create_sub_blob (hb_blob_t parent, UInt32 offset, UInt32 length);

	// extern void hb_blob_destroy(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_blob_destroy (hb_blob_t blob);

	// extern const char* hb_blob_get_data(hb_blob_t* blob, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_blob_get_data (hb_blob_t blob, UInt32* length);

	// extern char* hb_blob_get_data_writable(hb_blob_t* blob, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_data_writable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_blob_get_data_writable (hb_blob_t blob, UInt32* length);

	// extern hb_blob_t* hb_blob_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_get_empty ();

	// extern unsigned int hb_blob_get_length(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_get_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_blob_get_length (hb_blob_t blob);

	// extern hb_bool_t hb_blob_is_immutable(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_blob_is_immutable (hb_blob_t blob);

	// extern void hb_blob_make_immutable(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_make_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_blob_make_immutable (hb_blob_t blob);

	// extern hb_blob_t* hb_blob_reference(hb_blob_t* blob)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_blob_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_blob_t hb_blob_reference (hb_blob_t blob);

	#endregion

}
