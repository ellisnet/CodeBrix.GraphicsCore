using System;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_manageddrawable_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_manageddrawable_t sk_manageddrawable_new (void* context) =>
		throw NativeBackend.NotSupported (nameof (sk_manageddrawable_new));

	internal virtual void sk_manageddrawable_set_procs (GfxManagedDrawableDelegates procs) =>
		throw NativeBackend.NotSupported (nameof (sk_manageddrawable_set_procs));

	internal virtual void sk_manageddrawable_unref (sk_manageddrawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_manageddrawable_unref));
}
