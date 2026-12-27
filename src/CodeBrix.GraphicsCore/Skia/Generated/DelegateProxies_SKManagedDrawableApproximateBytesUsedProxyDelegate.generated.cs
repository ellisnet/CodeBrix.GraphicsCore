using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_manageddrawable_approximateBytesUsed_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, /* size_t */ IntPtr> GfxManagedDrawableApproximateBytesUsedProxy = &GfxManagedDrawableApproximateBytesUsedProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial /* size_t */ IntPtr GfxManagedDrawableApproximateBytesUsedProxyImplementation(sk_manageddrawable_t d,void* context);

}
