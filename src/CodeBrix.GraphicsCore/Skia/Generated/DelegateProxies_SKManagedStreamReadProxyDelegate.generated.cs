using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_stream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_managedstream_read_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, void*, /* size_t */ IntPtr, /* size_t */ IntPtr> GfxManagedStreamReadProxy = &GfxManagedStreamReadProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial /* size_t */ IntPtr GfxManagedStreamReadProxyImplementation(sk_stream_managedstream_t s,void* context,void* buffer,/* size_t */ IntPtr size);

}
