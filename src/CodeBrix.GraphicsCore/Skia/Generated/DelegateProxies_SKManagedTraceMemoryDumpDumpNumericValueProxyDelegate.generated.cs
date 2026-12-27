using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_managedtraceMemoryDump_dumpNumericValue_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_managedtracememorydump_t, void*, /* char */ void*, /* char */ void*, /* char */ void*, UInt64, void> GfxManagedTraceMemoryDumpDumpNumericValueProxy = &GfxManagedTraceMemoryDumpDumpNumericValueProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void GfxManagedTraceMemoryDumpDumpNumericValueProxyImplementation(sk_managedtracememorydump_t d,void* context,/* char */ void* dumpName,/* char */ void* valueName,/* char */ void* units,UInt64 value);

}
