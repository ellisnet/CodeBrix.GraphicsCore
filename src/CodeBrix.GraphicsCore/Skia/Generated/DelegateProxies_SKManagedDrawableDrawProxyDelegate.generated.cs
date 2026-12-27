using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_manageddrawable_draw_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, sk_canvas_t, void> GfxManagedDrawableDrawProxy = &GfxManagedDrawableDrawProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxManagedDrawableDrawProxyImplementation(sk_manageddrawable_t d,void* context,sk_canvas_t ccanvas);

}
