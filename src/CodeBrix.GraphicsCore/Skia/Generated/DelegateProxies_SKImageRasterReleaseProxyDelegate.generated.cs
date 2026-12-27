using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_image_raster_release_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, void*, void> GfxImageRasterReleaseProxy = &GfxImageRasterReleaseProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxImageRasterReleaseProxyImplementation(void* addr,void* context);

/// Proxy for sk_image_raster_release_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, void*, void> GfxImageRasterReleaseProxyForCoTaskMem = &GfxImageRasterReleaseProxyImplementationForCoTaskMem;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxImageRasterReleaseProxyImplementationForCoTaskMem(void* addr,void* context);

}
