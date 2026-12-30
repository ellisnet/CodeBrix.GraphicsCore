using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_blob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-blob.h

	// extern hb_blob_t* hb_blob_copy_writable_or_fail(hb_blob_t* blob)
	internal static hb_blob_t hb_blob_copy_writable_or_fail (hb_blob_t blob) =>
		Backend.hb_blob_copy_writable_or_fail (NativeHandle.Live (blob, "Blob"));

	// extern hb_blob_t* hb_blob_create(const char* data, unsigned int length, hb_memory_mode_t mode, void* user_data, hb_destroy_func_t destroy)
	internal static hb_blob_t hb_blob_create (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		Backend.hb_blob_create (data, length, mode, user_data, destroy);

	// extern hb_blob_t* hb_blob_create_from_file(const char* file_name)
	internal static hb_blob_t hb_blob_create_from_file (String file_name) =>
		Backend.hb_blob_create_from_file (file_name);

	// extern hb_blob_t* hb_blob_create_from_file_or_fail(const char* file_name)
	internal static hb_blob_t hb_blob_create_from_file_or_fail (void* file_name) =>
		Backend.hb_blob_create_from_file_or_fail (file_name);

	// extern hb_blob_t* hb_blob_create_or_fail(const char* data, unsigned int length, hb_memory_mode_t mode, void* user_data, hb_destroy_func_t destroy)
	internal static hb_blob_t hb_blob_create_or_fail (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		Backend.hb_blob_create_or_fail (data, length, mode, user_data, destroy);

	// extern hb_blob_t* hb_blob_create_sub_blob(hb_blob_t* parent, unsigned int offset, unsigned int length)
	internal static hb_blob_t hb_blob_create_sub_blob (hb_blob_t parent, UInt32 offset, UInt32 length) =>
		Backend.hb_blob_create_sub_blob (NativeHandle.Live (parent, "Blob"), offset, length);

	// extern void hb_blob_destroy(hb_blob_t* blob)
	internal static void hb_blob_destroy (hb_blob_t blob) =>
		Backend.hb_blob_destroy (blob);

	// extern const char* hb_blob_get_data(hb_blob_t* blob, unsigned int* length)
	internal static void* hb_blob_get_data (hb_blob_t blob, UInt32* length) =>
		Backend.hb_blob_get_data (NativeHandle.Live (blob, "Blob"), length);

	// extern char* hb_blob_get_data_writable(hb_blob_t* blob, unsigned int* length)
	internal static void* hb_blob_get_data_writable (hb_blob_t blob, UInt32* length) =>
		Backend.hb_blob_get_data_writable (NativeHandle.Live (blob, "Blob"), length);

	// extern hb_blob_t* hb_blob_get_empty()
	internal static hb_blob_t hb_blob_get_empty () =>
		Backend.hb_blob_get_empty ();

	// extern unsigned int hb_blob_get_length(hb_blob_t* blob)
	internal static UInt32 hb_blob_get_length (hb_blob_t blob) =>
		Backend.hb_blob_get_length (NativeHandle.Live (blob, "Blob"));

	// extern hb_bool_t hb_blob_is_immutable(hb_blob_t* blob)
	internal static bool hb_blob_is_immutable (hb_blob_t blob) =>
		Backend.hb_blob_is_immutable (NativeHandle.Live (blob, "Blob"));

	// extern void hb_blob_make_immutable(hb_blob_t* blob)
	internal static void hb_blob_make_immutable (hb_blob_t blob) =>
		Backend.hb_blob_make_immutable (NativeHandle.Live (blob, "Blob"));

	// extern hb_blob_t* hb_blob_reference(hb_blob_t* blob)
	internal static hb_blob_t hb_blob_reference (hb_blob_t blob) =>
		Backend.hb_blob_reference (blob);

	#endregion

}
