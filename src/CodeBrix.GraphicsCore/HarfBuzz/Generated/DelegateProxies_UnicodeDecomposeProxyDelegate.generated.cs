using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_unicode_decompose_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <hb_unicode_funcs_t, UInt32, UInt32*, UInt32*, void*, Int32> UnicodeDecomposeProxy = &UnicodeDecomposeProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial Int32 UnicodeDecomposeProxyImplementation(hb_unicode_funcs_t ufuncs,UInt32 ab,UInt32* a,UInt32* b,void* user_data);

}
