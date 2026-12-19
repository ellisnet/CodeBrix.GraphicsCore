using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-font.h

	// extern void hb_ot_font_set_funcs(hb_font_t* font)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_font_set_funcs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_ot_font_set_funcs (hb_font_t font);

	#endregion

}
