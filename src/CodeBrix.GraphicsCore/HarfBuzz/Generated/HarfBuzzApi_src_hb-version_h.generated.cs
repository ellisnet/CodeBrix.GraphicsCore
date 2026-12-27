using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-version.h

	// extern void hb_version(unsigned int* major, unsigned int* minor, unsigned int* micro)
	internal static void hb_version (UInt32* major, UInt32* minor, UInt32* micro) =>
		Backend.hb_version (major, minor, micro);

	// extern hb_bool_t hb_version_atleast(unsigned int major, unsigned int minor, unsigned int micro)
	internal static bool hb_version_atleast (UInt32 major, UInt32 minor, UInt32 micro) =>
		Backend.hb_version_atleast (major, minor, micro);

	// extern const char* hb_version_string()
	internal static void* hb_version_string () =>
		Backend.hb_version_string ();

	#endregion

}
