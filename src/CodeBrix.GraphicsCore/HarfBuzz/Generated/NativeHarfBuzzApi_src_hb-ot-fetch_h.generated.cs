using System;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-fetch_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UInt32 hb_ot_fetch_bits (hb_face_t face, OpenTypeBitsTag tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_fetch_bits));

	internal virtual Int32 hb_ot_fetch_number (hb_face_t face, OpenTypeNumberTag tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_fetch_number));
}
