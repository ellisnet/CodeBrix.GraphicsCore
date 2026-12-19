using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-shape.h

	// extern void hb_shape(hb_font_t* font, hb_buffer_t* buffer, const hb_feature_t* features, unsigned int num_features)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_shape")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_shape (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features);

	// extern hb_bool_t hb_shape_full(hb_font_t* font, hb_buffer_t* buffer, const hb_feature_t* features, unsigned int num_features, const char* const* shaper_list)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_shape_full")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_shape_full (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, /* char */ void** shaper_list);

	// extern const char** hb_shape_list_shapers()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_shape_list_shapers")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void** hb_shape_list_shapers ();

	#endregion

}
