using System;
using hb_blob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-blob_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual hb_blob_t hb_blob_copy_writable_or_fail (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_copy_writable_or_fail));

	internal virtual hb_blob_t hb_blob_create (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_create));

	internal virtual hb_blob_t hb_blob_create_from_file (String file_name) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_create_from_file));

	internal virtual hb_blob_t hb_blob_create_from_file_or_fail (void* file_name) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_create_from_file_or_fail));

	internal virtual hb_blob_t hb_blob_create_or_fail (void* data, UInt32 length, MemoryMode mode, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_create_or_fail));

	internal virtual hb_blob_t hb_blob_create_sub_blob (hb_blob_t parent, UInt32 offset, UInt32 length) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_create_sub_blob));

	internal virtual void hb_blob_destroy (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_destroy));

	internal virtual void* hb_blob_get_data (hb_blob_t blob, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_get_data));

	internal virtual void* hb_blob_get_data_writable (hb_blob_t blob, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_get_data_writable));

	internal virtual hb_blob_t hb_blob_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_blob_get_empty));

	internal virtual UInt32 hb_blob_get_length (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_get_length));

	internal virtual bool hb_blob_is_immutable (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_is_immutable));

	internal virtual void hb_blob_make_immutable (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_make_immutable));

	internal virtual hb_blob_t hb_blob_reference (hb_blob_t blob) =>
		throw NativeBackend.NotSupported (nameof (hb_blob_reference));
}
