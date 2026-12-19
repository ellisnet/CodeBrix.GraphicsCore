using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_reference_table_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <hb_face_t, UInt32, void*, hb_blob_t> ReferenceTableProxy = &ReferenceTableProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial hb_blob_t ReferenceTableProxyImplementation(hb_face_t face,UInt32 tag,void* user_data);

}
