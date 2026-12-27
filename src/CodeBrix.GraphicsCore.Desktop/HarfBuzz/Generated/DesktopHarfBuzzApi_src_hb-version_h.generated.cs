using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-version_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void hb_version (UInt32* major, UInt32* minor, UInt32* micro) =>
		Native.hb_version (major, minor, micro);

	internal override bool hb_version_atleast (UInt32 major, UInt32 minor, UInt32 micro) =>
		Native.hb_version_atleast (major, minor, micro);

	internal override void* hb_version_string () =>
		Native.hb_version_string ();

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_version (UInt32* major, UInt32* minor, UInt32* micro);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version_atleast")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_version_atleast (UInt32 major, UInt32 minor, UInt32 micro);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_version_string ();
	}
}
