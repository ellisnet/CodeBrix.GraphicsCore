using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_manageddrawable_getBounds_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, GfxRect*, void> GfxManagedDrawableGetBoundsProxy = &GfxManagedDrawableGetBoundsProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxManagedDrawableGetBoundsProxyImplementation(sk_manageddrawable_t d,void* context,GfxRect* rect);

}
