using System;
using System.Diagnostics;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.WebGpu.Native;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	// The instance and the queue follow from the device.
	internal override IntPtr sk_graphite_context_make_dawn (GfxWebGpuBackendContextInit* init, GfxGpuContextOptions* opts)
	{
		SharedGpuDevice device = SharedGpuDevice.Attach (new Device ((IntPtr)init->Device));
		GraphiteContext context = null;
		string problem = "the WebGPU device does not run on Vulkan";
		if (device != null) {
			try {
				device.NoteQueue (new Queue ((IntPtr)init->Queue));
				context = GpuSharing.GraphiteContext.Create (device, *(S.SKGraphiteContextOptions*)opts, out problem);
			} finally {
				device.RemoveReference ();
			}
		}

		// The caller gets null, as from the desktop library, which has no message either.
		if (context == null) Trace.TraceWarning ("CodeBrix.GraphicsCore: no GfxGpuContext on the WebGPU device: " + problem + ".");
		return HandleTable.Own (context);
	}

	internal override IntPtr sk_graphite_dawn_backend_texture_new (void* wgpuTexture) =>
		HandleTable.Own (new GraphiteBackendTexture (new Texture ((IntPtr)wgpuTexture)));
}
