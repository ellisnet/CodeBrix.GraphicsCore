using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_graphite_recorder_t = System.IntPtr;
using sk_image_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_graphite_image_provider_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, sk_graphite_recorder_t, sk_image_t, Byte, sk_image_t> SKGraphiteImageProviderProxy = &SKGraphiteImageProviderProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial sk_image_t SKGraphiteImageProviderProxyImplementation(void* userData,sk_graphite_recorder_t recorder,sk_image_t image,Byte mipmapped);

}
