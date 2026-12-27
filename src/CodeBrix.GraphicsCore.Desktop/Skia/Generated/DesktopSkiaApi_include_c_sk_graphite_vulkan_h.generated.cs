using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;
using sk_graphite_texture_info_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_vulkan_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_graphite_context_t sk_graphite_context_make_vulkan (GfxGpuVkBackendContextNative init, GfxGpuContextOptions* opts) =>
		Native.sk_graphite_context_make_vulkan (init, opts);

	internal override sk_graphite_backend_texture_t sk_graphite_vk_backend_texture_new (Int32 width, Int32 height, GfxGpuVkTextureInfo* info, Int32 imageLayout, UInt32 queueFamilyIndex, void* vkImage) =>
		Native.sk_graphite_vk_backend_texture_new (width, height, info, imageLayout, queueFamilyIndex, vkImage);

	internal override sk_graphite_texture_info_t sk_graphite_vk_texture_info_new (GfxGpuVkTextureInfo* info) =>
		Native.sk_graphite_vk_texture_info_new (info);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_vulkan")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_context_t sk_graphite_context_make_vulkan (GfxGpuVkBackendContextNative init, GfxGpuContextOptions* opts);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_vk_backend_texture_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_backend_texture_t sk_graphite_vk_backend_texture_new (Int32 width, Int32 height, GfxGpuVkTextureInfo* info, Int32 imageLayout, UInt32 queueFamilyIndex, void* vkImage);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_vk_texture_info_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_texture_info_t sk_graphite_vk_texture_info_new (GfxGpuVkTextureInfo* info);
	}
}
