using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_blender_new_mode (GfxBlendMode mode) =>
		HandleTable.OwnShared (() => S.SKBlender.CreateBlendMode ((S.SKBlendMode)mode));

	internal override IntPtr sk_blender_new_arithmetic (float k1, float k2, float k3, float k4, bool enforcePremul) =>
		HandleTable.Own ((k1, k2, k3, k4, enforcePremul), static of => S.SKBlender.CreateArithmetic (of.k1, of.k2, of.k3, of.k4, of.enforcePremul));

	internal override void sk_blender_ref (IntPtr blender) =>
		HandleTable.AddReference (blender);

	internal override void sk_blender_unref (IntPtr blender) =>
		HandleTable.Release (blender);
}
