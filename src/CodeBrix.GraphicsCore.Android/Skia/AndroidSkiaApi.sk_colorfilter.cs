using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_colorfilter_new_color_matrix (float* array) =>
		HandleTable.Own (S.SKColorFilter.CreateColorMatrix (new ReadOnlySpan<float> (array, S.SKColorFilter.ColorMatrixSize)));

	internal override IntPtr sk_colorfilter_new_compose (IntPtr outer, IntPtr inner) =>
		Holding (HandleTable.Own (S.SKColorFilter.CreateCompose (ColorFilter (outer), ColorFilter (inner))), outer, inner);

	internal override IntPtr sk_colorfilter_new_high_contrast (GfxHighContrastConfig* config) =>
		HandleTable.Own (S.SKColorFilter.CreateHighContrast (*(S.SKHighContrastConfig*)config));

	internal override IntPtr sk_colorfilter_new_hsla_matrix (float* array) =>
		HandleTable.Own (S.SKColorFilter.CreateHslaColorMatrix (new ReadOnlySpan<float> (array, S.SKColorFilter.ColorMatrixSize)));

	internal override IntPtr sk_colorfilter_new_lerp (float weight, IntPtr filter0, IntPtr filter1) =>
		Holding (HandleTable.Own ((weight, filter0, filter1), static of => S.SKColorFilter.CreateLerp (of.weight, ColorFilter (of.filter0), ColorFilter (of.filter1))), filter0, filter1);

	internal override IntPtr sk_colorfilter_new_lighting (uint mul, uint add) =>
		HandleTable.Own (S.SKColorFilter.CreateLighting (new S.SKColor (mul), new S.SKColor (add)));

	internal override IntPtr sk_colorfilter_new_linear_to_srgb_gamma () =>
		HandleTable.OwnShared (static () => S.SKColorFilter.CreateLinearToSrgbGamma ());

	internal override IntPtr sk_colorfilter_new_luma_color () =>
		HandleTable.Own (0, static _ => S.SKColorFilter.CreateLumaColor ());

	internal override IntPtr sk_colorfilter_new_mode (uint c, GfxBlendMode mode) =>
		HandleTable.Own (S.SKColorFilter.CreateBlendMode (new S.SKColor (c), (S.SKBlendMode)mode));

	internal override IntPtr sk_colorfilter_new_overdraw (uint* colors) =>
		HandleTable.Own (S.SKColorFilter.CreateOverdraw (new ReadOnlySpan<S.SKColor> (colors, 6)));

	internal override IntPtr sk_colorfilter_new_srgb_to_linear_gamma () =>
		HandleTable.OwnShared (static () => S.SKColorFilter.CreateSrgbToLinearGamma ());

	internal override IntPtr sk_colorfilter_new_table (byte* table) =>
		HandleTable.Own (S.SKColorFilter.CreateTable (new ReadOnlySpan<byte> (table, S.SKColorFilter.TableMaxLength)));

	// A channel without a table keeps its values: the native function takes null, SkiaSharp an empty span.
	internal override IntPtr sk_colorfilter_new_table_argb (byte* tableA, byte* tableR, byte* tableG, byte* tableB) =>
		HandleTable.Own (S.SKColorFilter.CreateTable (Array<byte> (tableA, S.SKColorFilter.TableMaxLength), Array<byte> (tableR, S.SKColorFilter.TableMaxLength),
			Array<byte> (tableG, S.SKColorFilter.TableMaxLength), Array<byte> (tableB, S.SKColorFilter.TableMaxLength)));

	internal override void sk_colorfilter_unref (IntPtr filter) =>
		HandleTable.Release (filter);
}
