using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_maskfilter_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_maskfilter.h

	// sk_maskfilter_t* sk_maskfilter_new_blur(sk_blurstyle_t, float sigma)
	internal static sk_maskfilter_t sk_maskfilter_new_blur (GfxBlurStyle param0, Single sigma) =>
		Backend.sk_maskfilter_new_blur (param0, sigma);

	// sk_maskfilter_t* sk_maskfilter_new_blur_with_flags(sk_blurstyle_t, float sigma, bool respectCTM)
	internal static sk_maskfilter_t sk_maskfilter_new_blur_with_flags (GfxBlurStyle param0, Single sigma, bool respectCTM) =>
		Backend.sk_maskfilter_new_blur_with_flags (param0, sigma, respectCTM);

	// sk_maskfilter_t* sk_maskfilter_new_clip(uint8_t min, uint8_t max)
	internal static sk_maskfilter_t sk_maskfilter_new_clip (Byte min, Byte max) =>
		Backend.sk_maskfilter_new_clip (min, max);

	// sk_maskfilter_t* sk_maskfilter_new_gamma(float gamma)
	internal static sk_maskfilter_t sk_maskfilter_new_gamma (Single gamma) =>
		Backend.sk_maskfilter_new_gamma (gamma);

	// sk_maskfilter_t* sk_maskfilter_new_shader(sk_shader_t* cshader)
	internal static sk_maskfilter_t sk_maskfilter_new_shader (sk_shader_t cshader) =>
		Backend.sk_maskfilter_new_shader (cshader);

	// sk_maskfilter_t* sk_maskfilter_new_table(const uint8_t[256] table = 256)
	internal static sk_maskfilter_t sk_maskfilter_new_table (Byte* table) =>
		Backend.sk_maskfilter_new_table (table);

	// void sk_maskfilter_ref(sk_maskfilter_t*)
	internal static void sk_maskfilter_ref (sk_maskfilter_t param0) =>
		Backend.sk_maskfilter_ref (param0);

	// void sk_maskfilter_unref(sk_maskfilter_t*)
	internal static void sk_maskfilter_unref (sk_maskfilter_t param0) =>
		Backend.sk_maskfilter_unref (param0);

	#endregion

}
