using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphite_dawn.h

	// sk_graphite_context_t* sk_graphite_context_make_dawn(const sk_graphite_dawn_backend_context_init_t* init, const sk_graphite_context_options_t* opts)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_dawn")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_context_t sk_graphite_context_make_dawn (SKGraphiteDawnBackendContextInit* init, SKGraphiteContextOptions* opts);

	// sk_graphite_backend_texture_t* sk_graphite_dawn_backend_texture_new(void* wgpuTexture)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_dawn_backend_texture_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_backend_texture_t sk_graphite_dawn_backend_texture_new (void* wgpuTexture);

	#endregion

}
