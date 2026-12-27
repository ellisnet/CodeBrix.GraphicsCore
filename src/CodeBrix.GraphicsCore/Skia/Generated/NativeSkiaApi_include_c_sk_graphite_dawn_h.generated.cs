using System;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_dawn_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_graphite_context_t sk_graphite_context_make_dawn (GfxWebGpuBackendContextInit* init, GfxGpuContextOptions* opts) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_make_dawn));

	internal virtual sk_graphite_backend_texture_t sk_graphite_dawn_backend_texture_new (void* wgpuTexture) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_dawn_backend_texture_new));
}
