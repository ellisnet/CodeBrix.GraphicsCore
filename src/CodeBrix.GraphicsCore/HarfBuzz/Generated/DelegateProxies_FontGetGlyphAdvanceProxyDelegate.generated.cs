using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_font_get_glyph_advance_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <hb_font_t, void*, UInt32, void*, Int32> FontGetGlyphAdvanceProxy = &FontGetGlyphAdvanceProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial Int32 FontGetGlyphAdvanceProxyImplementation(hb_font_t font,void* font_data,UInt32 glyph,void* user_data);

}
