using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_path_effect_create_1d_path (IntPtr path, float advance, float phase, GfxPath1DPathEffectStyle style) =>
		HandleTable.Own (S.SKPathEffect.Create1DPath (Path (path), advance, phase, (S.SKPath1DPathEffectStyle)style));

	internal override IntPtr sk_path_effect_create_2d_line (float width, GfxMatrix* matrix) =>
		HandleTable.Own (S.SKPathEffect.Create2DLine (width, *(S.SKMatrix*)matrix));

	internal override IntPtr sk_path_effect_create_2d_path (GfxMatrix* matrix, IntPtr path) =>
		HandleTable.Own (S.SKPathEffect.Create2DPath (*(S.SKMatrix*)matrix, Path (path)));

	internal override IntPtr sk_path_effect_create_compose (IntPtr outer, IntPtr inner) =>
		HandleTable.Own (S.SKPathEffect.CreateCompose (PathEffect (outer), PathEffect (inner)));

	internal override IntPtr sk_path_effect_create_corner (float radius) =>
		HandleTable.Own (S.SKPathEffect.CreateCorner (radius));

	internal override IntPtr sk_path_effect_create_dash (float* intervals, int count, float phase) =>
		HandleTable.Own (S.SKPathEffect.CreateDash (Array<float> (intervals, count), phase));

	internal override IntPtr sk_path_effect_create_discrete (float segLength, float deviation, uint seedAssist) =>
		HandleTable.Own (S.SKPathEffect.CreateDiscrete (segLength, deviation, seedAssist));

	internal override IntPtr sk_path_effect_create_sum (IntPtr first, IntPtr second) =>
		HandleTable.Own (S.SKPathEffect.CreateSum (PathEffect (first), PathEffect (second)));

	internal override IntPtr sk_path_effect_create_trim (float start, float stop, GfxTrimPathEffectMode mode) =>
		HandleTable.Own (S.SKPathEffect.CreateTrim (start, stop, (S.SKTrimPathEffectMode)mode));

	internal override void sk_path_effect_unref (IntPtr t) =>
		HandleTable.Release (t);
}
