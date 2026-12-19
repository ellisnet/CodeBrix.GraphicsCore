using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for hb_font_get_glyph_from_name_func_t native function.
public static readonly delegate* unmanaged[Cdecl] <hb_font_t, void*, /* char */ void*, Int32, UInt32*, void*, Int32> FontGetGlyphFromNameProxy = &FontGetGlyphFromNameProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial Int32 FontGetGlyphFromNameProxyImplementation(hb_font_t font,void* font_data,/* char */ void* name,Int32 len,UInt32* glyph,void* user_data);

}
