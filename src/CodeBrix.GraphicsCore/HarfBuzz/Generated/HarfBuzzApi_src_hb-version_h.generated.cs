using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-version.h

	// extern void hb_version(unsigned int* major, unsigned int* minor, unsigned int* micro)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_version (UInt32* major, UInt32* minor, UInt32* micro);

	// extern hb_bool_t hb_version_atleast(unsigned int major, unsigned int minor, unsigned int micro)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version_atleast")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_version_atleast (UInt32 major, UInt32 minor, UInt32 micro);

	// extern const char* hb_version_string()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_version_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_version_string ();

	#endregion

}
