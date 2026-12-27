using System;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_linker_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_linker_keep_alive () =>
		throw NativeBackend.NotSupported (nameof (sk_linker_keep_alive));
}
