using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-fetch.h

	// extern uint32_t hb_ot_fetch_bits(hb_face_t* face, hb_ot_bits_tag_t tag)
	internal static UInt32 hb_ot_fetch_bits (hb_face_t face, OpenTypeBitsTag tag) =>
		Backend.hb_ot_fetch_bits (NativeHandle.Live (face, "Face"), tag);

	// extern int32_t hb_ot_fetch_number(hb_face_t* face, hb_ot_number_tag_t tag)
	internal static Int32 hb_ot_fetch_number (hb_face_t face, OpenTypeNumberTag tag) =>
		Backend.hb_ot_fetch_number (NativeHandle.Live (face, "Face"), tag);

	#endregion

}
