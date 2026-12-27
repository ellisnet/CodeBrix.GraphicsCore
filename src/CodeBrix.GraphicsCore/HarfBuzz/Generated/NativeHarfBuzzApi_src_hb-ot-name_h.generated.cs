using System;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-name_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UInt32 hb_ot_name_get_utf16 (hb_face_t face, OpenTypeNameId name_id, IntPtr language, UInt32* text_size, UInt16* text) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_name_get_utf16));

	internal virtual UInt32 hb_ot_name_get_utf32 (hb_face_t face, OpenTypeNameId name_id, IntPtr language, UInt32* text_size, UInt32* text) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_name_get_utf32));

	internal virtual UInt32 hb_ot_name_get_utf8 (hb_face_t face, OpenTypeNameId name_id, IntPtr language, UInt32* text_size, void* text) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_name_get_utf8));

	internal virtual OpenTypeNameEntry* hb_ot_name_list_names (hb_face_t face, UInt32* num_entries) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_name_list_names));
}
