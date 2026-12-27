using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_blob_t = System.IntPtr;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-meta_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override UInt32 hb_ot_meta_get_entry_tags (hb_face_t face, UInt32 start_offset, UInt32* entries_count, OpenTypeMetaTag* entries) =>
		Native.hb_ot_meta_get_entry_tags (face, start_offset, entries_count, entries);

	internal override hb_blob_t hb_ot_meta_reference_entry (hb_face_t face, OpenTypeMetaTag meta_tag) =>
		Native.hb_ot_meta_reference_entry (face, meta_tag);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_meta_get_entry_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_meta_get_entry_tags (hb_face_t face, UInt32 start_offset, UInt32* entries_count, OpenTypeMetaTag* entries);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_meta_reference_entry")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_blob_t hb_ot_meta_reference_entry (hb_face_t face, OpenTypeMetaTag meta_tag);
	}
}
