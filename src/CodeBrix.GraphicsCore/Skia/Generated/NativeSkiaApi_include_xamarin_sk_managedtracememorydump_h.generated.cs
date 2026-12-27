using System;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_managedtracememorydump_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_managedtracememorydump_delete (sk_managedtracememorydump_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_managedtracememorydump_delete));

	internal virtual sk_managedtracememorydump_t sk_managedtracememorydump_new (bool detailed, bool dumpWrapped, void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_managedtracememorydump_new));

	internal virtual void sk_managedtracememorydump_set_procs (GfxManagedTraceMemoryDumpDelegates procs) =>
		throw NativeBackend.NotSupported (nameof (sk_managedtracememorydump_set_procs));
}
