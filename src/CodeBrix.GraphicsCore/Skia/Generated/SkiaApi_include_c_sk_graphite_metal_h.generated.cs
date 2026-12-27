using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphite_metal.h

	// sk_graphite_context_t* sk_graphite_context_make_metal(const sk_graphite_mtl_backend_context_init_t* init, const sk_graphite_context_options_t* opts)
	internal static sk_graphite_context_t sk_graphite_context_make_metal (GfxGpuMtlBackendContextInit* init, GfxGpuContextOptions* opts) =>
		Backend.sk_graphite_context_make_metal (init, opts);

	// sk_graphite_backend_texture_t* sk_graphite_mtl_backend_texture_new(int32_t width, int32_t height, void* mtlTexture)
	internal static sk_graphite_backend_texture_t sk_graphite_mtl_backend_texture_new (Int32 width, Int32 height, void* mtlTexture) =>
		Backend.sk_graphite_mtl_backend_texture_new (width, height, mtlTexture);

	#endregion

}
