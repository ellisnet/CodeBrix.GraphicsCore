using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_maskfilter_new_blur (GfxBlurStyle param0, float sigma) =>
		HandleTable.Own (S.SKMaskFilter.CreateBlur ((S.SKBlurStyle)param0, sigma));

	internal override IntPtr sk_maskfilter_new_blur_with_flags (GfxBlurStyle param0, float sigma, bool respectCTM) =>
		HandleTable.Own (S.SKMaskFilter.CreateBlur ((S.SKBlurStyle)param0, sigma, respectCTM));

	internal override IntPtr sk_maskfilter_new_clip (byte min, byte max) =>
		HandleTable.Own (S.SKMaskFilter.CreateClip (min, max));

	internal override IntPtr sk_maskfilter_new_gamma (float gamma) =>
		HandleTable.Own (S.SKMaskFilter.CreateGamma (gamma));

	internal override IntPtr sk_maskfilter_new_shader (IntPtr cshader) =>
		Holding (HandleTable.Own (S.SKMaskFilter.CreateShader (Shader (cshader))), cshader);

	internal override IntPtr sk_maskfilter_new_table (byte* table) =>
		HandleTable.Own (S.SKMaskFilter.CreateTable (Array<byte> (table, S.SKMaskFilter.TableMaxLength)));

	internal override void sk_maskfilter_ref (IntPtr param0) =>
		HandleTable.AddReference (param0);

	internal override void sk_maskfilter_unref (IntPtr param0) =>
		HandleTable.Release (param0);
}
