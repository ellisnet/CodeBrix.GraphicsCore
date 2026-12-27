using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_graphite_release_proc native function.
public static readonly delegate* unmanaged[Cdecl] <void*, void> GfxGpuReleaseProxy = &GfxGpuReleaseProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxGpuReleaseProxyImplementation(void* releaseContext);

}
