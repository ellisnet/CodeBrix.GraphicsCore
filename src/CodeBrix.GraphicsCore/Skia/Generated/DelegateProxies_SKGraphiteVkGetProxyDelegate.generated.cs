using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using vk_device_t = System.IntPtr;
using vk_instance_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_graphite_vk_get_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, /* char */ void*, vk_instance_t, vk_device_t, IntPtr> SKGraphiteVkGetProxy = &SKGraphiteVkGetProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial IntPtr SKGraphiteVkGetProxyImplementation(void* userData,/* char */ void* name,vk_instance_t instance,vk_device_t device);

}
