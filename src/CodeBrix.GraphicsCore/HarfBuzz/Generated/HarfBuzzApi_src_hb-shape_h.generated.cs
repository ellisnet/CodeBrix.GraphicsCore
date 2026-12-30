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
	internal static void hb_shape (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features) =>
		Backend.hb_shape (NativeHandle.Live (font, "Font"), NativeHandle.Live (buffer, "Buffer"), features, num_features);

	// extern hb_bool_t hb_shape_full(hb_font_t* font, hb_buffer_t* buffer, const hb_feature_t* features, unsigned int num_features, const char* const* shaper_list)
	internal static bool hb_shape_full (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, void** shaper_list) =>
		Backend.hb_shape_full (NativeHandle.Live (font, "Font"), NativeHandle.Live (buffer, "Buffer"), features, num_features, shaper_list);

	// extern const char** hb_shape_list_shapers()
	internal static void** hb_shape_list_shapers () =>
		Backend.hb_shape_list_shapers ();

	#endregion

}
