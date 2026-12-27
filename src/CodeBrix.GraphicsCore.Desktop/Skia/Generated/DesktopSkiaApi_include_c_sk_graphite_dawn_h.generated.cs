using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_dawn_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_graphite_context_t sk_graphite_context_make_dawn (GfxWebGpuBackendContextInit* init, GfxGpuContextOptions* opts) =>
		Native.sk_graphite_context_make_dawn (init, opts);

	internal override sk_graphite_backend_texture_t sk_graphite_dawn_backend_texture_new (void* wgpuTexture) =>
		Native.sk_graphite_dawn_backend_texture_new (wgpuTexture);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_dawn")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_context_t sk_graphite_context_make_dawn (GfxWebGpuBackendContextInit* init, GfxGpuContextOptions* opts);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_dawn_backend_texture_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_backend_texture_t sk_graphite_dawn_backend_texture_new (void* wgpuTexture);
	}
}
