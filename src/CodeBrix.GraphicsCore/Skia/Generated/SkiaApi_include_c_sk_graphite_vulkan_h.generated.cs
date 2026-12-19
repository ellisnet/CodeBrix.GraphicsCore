using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;
using sk_graphite_texture_info_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphite_vulkan.h

	// sk_graphite_context_t* sk_graphite_context_make_vulkan(const sk_graphite_vk_backend_context_init_t init, const sk_graphite_context_options_t* opts)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_vulkan")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_context_t sk_graphite_context_make_vulkan (SKGraphiteVkBackendContextNative init, SKGraphiteContextOptions* opts);

	// sk_graphite_backend_texture_t* sk_graphite_vk_backend_texture_new(int32_t width, int32_t height, const sk_graphite_vk_texture_info_t* info, int32_t imageLayout, uint32_t queueFamilyIndex, void* vkImage)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_vk_backend_texture_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_backend_texture_t sk_graphite_vk_backend_texture_new (Int32 width, Int32 height, SKGraphiteVkTextureInfo* info, Int32 imageLayout, UInt32 queueFamilyIndex, void* vkImage);

	// sk_graphite_texture_info_t* sk_graphite_vk_texture_info_new(const sk_graphite_vk_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_vk_texture_info_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_texture_info_t sk_graphite_vk_texture_info_new (SKGraphiteVkTextureInfo* info);

	#endregion

}
