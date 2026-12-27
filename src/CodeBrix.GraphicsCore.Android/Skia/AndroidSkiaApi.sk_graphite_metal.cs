using System;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	private const string NoMetal = "Metal exists on Apple's systems only.";

	[NotOnAndroid (NoMetal)]
	internal override IntPtr sk_graphite_context_make_metal (GfxGpuMtlBackendContextInit* init, GfxGpuContextOptions* opts) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NoMetal)]
	internal override IntPtr sk_graphite_mtl_backend_texture_new (int width, int height, void* mtlTexture) =>
		throw NotOnAndroid.Operation ();
}
