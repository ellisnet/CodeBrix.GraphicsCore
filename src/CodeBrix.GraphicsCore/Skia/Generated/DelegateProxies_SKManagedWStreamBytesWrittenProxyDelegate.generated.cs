using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_wstream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_managedwstream_bytesWritten_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_wstream_managedstream_t, void*, /* size_t */ IntPtr> GfxManagedWStreamBytesWrittenProxy = &GfxManagedWStreamBytesWrittenProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial /* size_t */ IntPtr GfxManagedWStreamBytesWrittenProxyImplementation(sk_wstream_managedstream_t s,void* context);

}
