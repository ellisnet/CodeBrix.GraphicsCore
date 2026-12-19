using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_unicode_compose_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <hb_unicode_funcs_t, UInt32, UInt32, UInt32*, void*, Int32> UnicodeComposeProxy = &UnicodeComposeProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial Int32 UnicodeComposeProxyImplementation(hb_unicode_funcs_t ufuncs,UInt32 a,UInt32 b,UInt32* ab,void* user_data);

}
