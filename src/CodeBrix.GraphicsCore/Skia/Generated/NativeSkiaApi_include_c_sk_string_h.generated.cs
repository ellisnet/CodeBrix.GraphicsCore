using System;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_string_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_string_destructor (sk_string_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_string_destructor));

	internal virtual void* sk_string_get_c_str (sk_string_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_string_get_c_str));

	internal virtual IntPtr sk_string_get_size (sk_string_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_string_get_size));

	internal virtual sk_string_t sk_string_new_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_string_new_empty));

	internal virtual sk_string_t sk_string_new_with_copy (void* src, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_string_new_with_copy));
}
