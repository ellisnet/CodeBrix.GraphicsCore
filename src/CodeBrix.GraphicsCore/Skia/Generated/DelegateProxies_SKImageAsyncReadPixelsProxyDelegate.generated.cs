using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_image_async_read_result_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_image_async_read_pixels_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, sk_image_async_read_result_t, void> GfxImageAsyncReadPixelsProxy = &GfxImageAsyncReadPixelsProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxImageAsyncReadPixelsProxyImplementation(void* context,sk_image_async_read_result_t result);

}
