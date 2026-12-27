using System;
using sk_stream_managedstream_t = System.IntPtr;
using sk_wstream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_managedstream_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_managedstream_destroy (sk_stream_managedstream_t s) =>
		throw NativeBackend.NotSupported (nameof (sk_managedstream_destroy));

	internal virtual sk_stream_managedstream_t sk_managedstream_new (void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_managedstream_new));

	internal virtual void sk_managedstream_set_procs (GfxManagedStreamDelegates procs) =>
		throw NativeBackend.NotSupported (nameof (sk_managedstream_set_procs));

	internal virtual void sk_managedwstream_destroy (sk_wstream_managedstream_t s) =>
		throw NativeBackend.NotSupported (nameof (sk_managedwstream_destroy));

	internal virtual sk_wstream_managedstream_t sk_managedwstream_new (void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_managedwstream_new));

	internal virtual void sk_managedwstream_set_procs (GfxManagedWStreamDelegates procs) =>
		throw NativeBackend.NotSupported (nameof (sk_managedwstream_set_procs));
}
