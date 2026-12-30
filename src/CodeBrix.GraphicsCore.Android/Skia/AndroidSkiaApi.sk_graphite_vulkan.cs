using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_graphite_context_make_vulkan (GfxGpuVkBackendContextNative init, GfxGpuContextOptions* opts)
	{
		// Skia looks its functions up while the context is made, and not later: the caller may free the user data once
		// it has let go of the context, while something made with the context still keeps it.
		VulkanLookup lookup = init.fGetProc == null ? null : new VulkanLookup (DelegateProxies.Get<GfxGpuVkGetProcedureAddressDelegate> ((IntPtr)init.fGetProcUserData, out _));
		if (lookup != null && !lookup.Prepare (init.fInstance))
			return IntPtr.Zero;
		using S.SKGraphiteVkBackendContext description = new S.SKGraphiteVkBackendContext {
			VkInstance = init.fInstance,
			VkPhysicalDevice = init.fPhysicalDevice,
			VkDevice = init.fDevice,
			VkQueue = init.fQueue,
			GraphicsQueueIndex = init.fGraphicsQueueIndex,
			MaxApiVersion = init.fMaxAPIVersion,
			ProtectedContext = init.fProtectedContext != 0,
			GetProcedureAddress = lookup == null ? null : lookup.Resolve,
		};
		GpuSharing.GraphiteContext context = GpuSharing.GraphiteContext.Create (description, *(S.SKGraphiteContextOptions*)opts);
		try {
			lookup?.ThrowFailure ();
		} catch {
			context?.Dispose ();
			throw;
		}
		return HandleTable.Own (context);
	}

	internal override IntPtr sk_graphite_vk_backend_texture_new (int width, int height, GfxGpuVkTextureInfo* info, int imageLayout, uint queueFamilyIndex, void* vkImage)
	{
		S.SKGraphiteBackendTexture texture = S.SKGraphiteBackendTexture.CreateVulkan (width, height, *(S.SKGraphiteVkTextureInfo*)info, imageLayout, queueFamilyIndex, (IntPtr)vkImage);
		return texture == null ? IntPtr.Zero : HandleTable.Own (new GpuSharing.GraphiteBackendTexture (texture));
	}

	internal override IntPtr sk_graphite_vk_texture_info_new (GfxGpuVkTextureInfo* info) =>
		HandleTable.Own (S.SKGraphiteTextureInfo.CreateVulkan (*(S.SKGraphiteVkTextureInfo*)info));
}
