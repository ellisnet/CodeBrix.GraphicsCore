using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_blender_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_blender.h

	// sk_blender_t* sk_blender_new_arithmetic(float k1, float k2, float k3, float k4, bool enforcePremul)
	internal static sk_blender_t sk_blender_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePremul) =>
		Backend.sk_blender_new_arithmetic (k1, k2, k3, k4, enforcePremul);

	// sk_blender_t* sk_blender_new_mode(sk_blendmode_t mode)
	internal static sk_blender_t sk_blender_new_mode (GfxBlendMode mode) =>
		Backend.sk_blender_new_mode (mode);

	// void sk_blender_ref(sk_blender_t* blender)
	internal static void sk_blender_ref (sk_blender_t blender) =>
		Backend.sk_blender_ref (blender);

	// void sk_blender_unref(sk_blender_t* blender)
	internal static void sk_blender_unref (sk_blender_t blender) =>
		Backend.sk_blender_unref (blender);

	#endregion

}
