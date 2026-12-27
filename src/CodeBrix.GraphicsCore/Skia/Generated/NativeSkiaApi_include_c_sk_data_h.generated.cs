using System;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_data_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual Byte* sk_data_get_bytes (sk_data_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_data_get_bytes));

	internal virtual void* sk_data_get_data (sk_data_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_data_get_data));

	internal virtual IntPtr sk_data_get_size (sk_data_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_data_get_size));

	internal virtual sk_data_t sk_data_new_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_empty));

	internal virtual sk_data_t sk_data_new_from_file (void* path) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_from_file));

	internal virtual sk_data_t sk_data_new_from_stream (sk_stream_t stream, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_from_stream));

	internal virtual sk_data_t sk_data_new_subset (sk_data_t src, IntPtr offset, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_subset));

	internal virtual sk_data_t sk_data_new_uninitialized (IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_uninitialized));

	internal virtual sk_data_t sk_data_new_with_copy (void* src, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_with_copy));

	internal virtual sk_data_t sk_data_new_with_proc (void* ptr, IntPtr length, void* proc, void* ctx) =>
		throw NativeBackend.NotSupported (nameof (sk_data_new_with_proc));

	internal virtual void sk_data_ref (sk_data_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_data_ref));

	internal virtual void sk_data_unref (sk_data_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_data_unref));
}
