using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_path_effect_t = System.IntPtr;
using sk_path_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_patheffect.h

	// sk_path_effect_t* sk_path_effect_create_1d_path(const sk_path_t* path, float advance, float phase, sk_path_effect_1d_style_t style)
	internal static sk_path_effect_t sk_path_effect_create_1d_path (sk_path_t path, Single advance, Single phase, GfxPath1DPathEffectStyle style) =>
		Backend.sk_path_effect_create_1d_path (NativeHandle.Live (path, "GfxPath"), advance, phase, style);

	// sk_path_effect_t* sk_path_effect_create_2d_line(float width, const sk_matrix_t* matrix)
	internal static sk_path_effect_t sk_path_effect_create_2d_line (Single width, GfxMatrix* matrix) =>
		Backend.sk_path_effect_create_2d_line (width, matrix);

	// sk_path_effect_t* sk_path_effect_create_2d_path(const sk_matrix_t* matrix, const sk_path_t* path)
	internal static sk_path_effect_t sk_path_effect_create_2d_path (GfxMatrix* matrix, sk_path_t path) =>
		Backend.sk_path_effect_create_2d_path (matrix, NativeHandle.Live (path, "GfxPath"));

	// sk_path_effect_t* sk_path_effect_create_compose(sk_path_effect_t* outer, sk_path_effect_t* inner)
	internal static sk_path_effect_t sk_path_effect_create_compose (sk_path_effect_t outer, sk_path_effect_t inner) =>
		Backend.sk_path_effect_create_compose (outer, inner);

	// sk_path_effect_t* sk_path_effect_create_corner(float radius)
	internal static sk_path_effect_t sk_path_effect_create_corner (Single radius) =>
		Backend.sk_path_effect_create_corner (radius);

	// sk_path_effect_t* sk_path_effect_create_dash(const float[-1] intervals, int count, float phase)
	internal static sk_path_effect_t sk_path_effect_create_dash (Single* intervals, Int32 count, Single phase) =>
		Backend.sk_path_effect_create_dash (intervals, count, phase);

	// sk_path_effect_t* sk_path_effect_create_discrete(float segLength, float deviation, uint32_t seedAssist)
	internal static sk_path_effect_t sk_path_effect_create_discrete (Single segLength, Single deviation, UInt32 seedAssist) =>
		Backend.sk_path_effect_create_discrete (segLength, deviation, seedAssist);

	// sk_path_effect_t* sk_path_effect_create_sum(sk_path_effect_t* first, sk_path_effect_t* second)
	internal static sk_path_effect_t sk_path_effect_create_sum (sk_path_effect_t first, sk_path_effect_t second) =>
		Backend.sk_path_effect_create_sum (first, second);

	// sk_path_effect_t* sk_path_effect_create_trim(float start, float stop, sk_path_effect_trim_mode_t mode)
	internal static sk_path_effect_t sk_path_effect_create_trim (Single start, Single stop, GfxTrimPathEffectMode mode) =>
		Backend.sk_path_effect_create_trim (start, stop, mode);

	// void sk_path_effect_unref(sk_path_effect_t* t)
	internal static void sk_path_effect_unref (sk_path_effect_t t) =>
		Backend.sk_path_effect_unref (t);

	#endregion

}
