using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_path_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_glyph_path_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_path_t, GfxMatrix*, void*, void> GfxGlyphPathProxy = &GfxGlyphPathProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxGlyphPathProxyImplementation(sk_path_t pathOrNull,GfxMatrix* matrix,void* context);

}
