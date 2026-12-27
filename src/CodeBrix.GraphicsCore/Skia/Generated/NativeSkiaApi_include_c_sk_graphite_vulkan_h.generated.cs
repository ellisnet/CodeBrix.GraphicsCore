using System;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;
using sk_graphite_texture_info_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_vulkan_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_graphite_context_t sk_graphite_context_make_vulkan (GfxGpuVkBackendContextNative init, GfxGpuContextOptions* opts) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_make_vulkan));

	internal virtual sk_graphite_backend_texture_t sk_graphite_vk_backend_texture_new (Int32 width, Int32 height, GfxGpuVkTextureInfo* info, Int32 imageLayout, UInt32 queueFamilyIndex, void* vkImage) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_vk_backend_texture_new));

	internal virtual sk_graphite_texture_info_t sk_graphite_vk_texture_info_new (GfxGpuVkTextureInfo* info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_vk_texture_info_new));
}
