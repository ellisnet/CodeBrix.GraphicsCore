using System;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-meta_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UInt32 hb_ot_meta_get_entry_tags (hb_face_t face, UInt32 start_offset, UInt32* entries_count, OpenTypeMetaTag* entries) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_meta_get_entry_tags));

	internal virtual hb_blob_t hb_ot_meta_reference_entry (hb_face_t face, OpenTypeMetaTag meta_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_meta_reference_entry));
}
