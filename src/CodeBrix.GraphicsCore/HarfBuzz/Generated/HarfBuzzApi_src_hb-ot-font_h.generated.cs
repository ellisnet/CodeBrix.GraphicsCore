using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-font.h

	// extern void hb_ot_font_set_funcs(hb_font_t* font)
	internal static void hb_ot_font_set_funcs (hb_font_t font) =>
		Backend.hb_ot_font_set_funcs (NativeHandle.Live (font, "Font"));

	#endregion

}
