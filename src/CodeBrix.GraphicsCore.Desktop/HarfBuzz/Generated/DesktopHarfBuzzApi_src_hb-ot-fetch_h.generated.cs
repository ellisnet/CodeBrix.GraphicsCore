using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-fetch_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override UInt32 hb_ot_fetch_bits (hb_face_t face, OpenTypeBitsTag tag) =>
		Native.hb_ot_fetch_bits (face, tag);

	internal override Int32 hb_ot_fetch_number (hb_face_t face, OpenTypeNumberTag tag) =>
		Native.hb_ot_fetch_number (face, tag);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_fetch_bits")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_fetch_bits (hb_face_t face, OpenTypeBitsTag tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_fetch_number")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_fetch_number (hb_face_t face, OpenTypeNumberTag tag);
	}
}
