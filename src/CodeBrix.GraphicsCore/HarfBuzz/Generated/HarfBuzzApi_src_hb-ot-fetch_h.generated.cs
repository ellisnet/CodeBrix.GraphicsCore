using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-fetch.h

	// extern uint32_t hb_ot_fetch_bits(hb_face_t* face, hb_ot_bits_tag_t tag)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_fetch_bits")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_fetch_bits (hb_face_t face, OpenTypeBitsTag tag);

	// extern int32_t hb_ot_fetch_number(hb_face_t* face, hb_ot_number_tag_t tag)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_fetch_number")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 hb_ot_fetch_number (hb_face_t face, OpenTypeNumberTag tag);

	#endregion

}
