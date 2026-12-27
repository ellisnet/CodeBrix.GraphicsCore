using System;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_metal_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_graphite_context_t sk_graphite_context_make_metal (GfxGpuMtlBackendContextInit* init, GfxGpuContextOptions* opts) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_make_metal));

	internal virtual sk_graphite_backend_texture_t sk_graphite_mtl_backend_texture_new (Int32 width, Int32 height, void* mtlTexture) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_mtl_backend_texture_new));
}
