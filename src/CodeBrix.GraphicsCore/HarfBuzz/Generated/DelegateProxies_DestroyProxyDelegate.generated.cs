using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_destroy_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <void*, void> DestroyProxy = &DestroyProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void DestroyProxyImplementation(void* user_data);

/// Proxy for hb_destroy_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <void*, void> DestroyProxyForMulti = &DestroyProxyImplementationForMulti;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial void DestroyProxyImplementationForMulti(void* user_data);

}
