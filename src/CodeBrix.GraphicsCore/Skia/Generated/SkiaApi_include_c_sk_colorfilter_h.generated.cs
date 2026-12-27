using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorfilter_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_colorfilter.h

	// sk_colorfilter_t* sk_colorfilter_new_color_matrix(const float[20] array = 20)
	internal static sk_colorfilter_t sk_colorfilter_new_color_matrix (Single* array) =>
		Backend.sk_colorfilter_new_color_matrix (array);

	// sk_colorfilter_t* sk_colorfilter_new_compose(sk_colorfilter_t* outer, sk_colorfilter_t* inner)
	internal static sk_colorfilter_t sk_colorfilter_new_compose (sk_colorfilter_t outer, sk_colorfilter_t inner) =>
		Backend.sk_colorfilter_new_compose (outer, inner);

	// sk_colorfilter_t* sk_colorfilter_new_high_contrast(const sk_highcontrastconfig_t* config)
	internal static sk_colorfilter_t sk_colorfilter_new_high_contrast (GfxHighContrastConfig* config) =>
		Backend.sk_colorfilter_new_high_contrast (config);

	// sk_colorfilter_t* sk_colorfilter_new_hsla_matrix(const float[20] array = 20)
	internal static sk_colorfilter_t sk_colorfilter_new_hsla_matrix (Single* array) =>
		Backend.sk_colorfilter_new_hsla_matrix (array);

	// sk_colorfilter_t* sk_colorfilter_new_lerp(float weight, sk_colorfilter_t* filter0, sk_colorfilter_t* filter1)
	internal static sk_colorfilter_t sk_colorfilter_new_lerp (Single weight, sk_colorfilter_t filter0, sk_colorfilter_t filter1) =>
		Backend.sk_colorfilter_new_lerp (weight, filter0, filter1);

	// sk_colorfilter_t* sk_colorfilter_new_lighting(sk_color_t mul, sk_color_t add)
	internal static sk_colorfilter_t sk_colorfilter_new_lighting (UInt32 mul, UInt32 add) =>
		Backend.sk_colorfilter_new_lighting (mul, add);

	// sk_colorfilter_t* sk_colorfilter_new_linear_to_srgb_gamma()
	internal static sk_colorfilter_t sk_colorfilter_new_linear_to_srgb_gamma () =>
		Backend.sk_colorfilter_new_linear_to_srgb_gamma ();

	// sk_colorfilter_t* sk_colorfilter_new_luma_color()
	internal static sk_colorfilter_t sk_colorfilter_new_luma_color () =>
		Backend.sk_colorfilter_new_luma_color ();

	// sk_colorfilter_t* sk_colorfilter_new_mode(sk_color_t c, sk_blendmode_t mode)
	internal static sk_colorfilter_t sk_colorfilter_new_mode (UInt32 c, GfxBlendMode mode) =>
		Backend.sk_colorfilter_new_mode (c, mode);

	// sk_colorfilter_t* sk_colorfilter_new_overdraw(const sk_color_t[6] colors = 6)
	internal static sk_colorfilter_t sk_colorfilter_new_overdraw (UInt32* colors) =>
		Backend.sk_colorfilter_new_overdraw (colors);

	// sk_colorfilter_t* sk_colorfilter_new_srgb_to_linear_gamma()
	internal static sk_colorfilter_t sk_colorfilter_new_srgb_to_linear_gamma () =>
		Backend.sk_colorfilter_new_srgb_to_linear_gamma ();

	// sk_colorfilter_t* sk_colorfilter_new_table(const uint8_t[256] table = 256)
	internal static sk_colorfilter_t sk_colorfilter_new_table (Byte* table) =>
		Backend.sk_colorfilter_new_table (table);

	// sk_colorfilter_t* sk_colorfilter_new_table_argb(const uint8_t[256] tableA = 256, const uint8_t[256] tableR = 256, const uint8_t[256] tableG = 256, const uint8_t[256] tableB = 256)
	internal static sk_colorfilter_t sk_colorfilter_new_table_argb (Byte* tableA, Byte* tableR, Byte* tableG, Byte* tableB) =>
		Backend.sk_colorfilter_new_table_argb (tableA, tableR, tableG, tableB);

	// void sk_colorfilter_unref(sk_colorfilter_t* filter)
	internal static void sk_colorfilter_unref (sk_colorfilter_t filter) =>
		Backend.sk_colorfilter_unref (filter);

	#endregion

}
