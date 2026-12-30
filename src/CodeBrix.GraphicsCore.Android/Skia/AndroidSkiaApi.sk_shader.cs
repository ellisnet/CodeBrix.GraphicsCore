using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_shader_new_blend (GfxBlendMode mode, IntPtr dst, IntPtr src) =>
		Holding (HandleTable.Own (S.SKShader.CreateBlend ((S.SKBlendMode)mode, Shader (dst), Shader (src))), dst, src);

	internal override IntPtr sk_shader_new_blender (IntPtr blender, IntPtr dst, IntPtr src) =>
		Holding (HandleTable.Own (S.SKShader.CreateBlend (Blender (blender), Shader (dst), Shader (src))), blender, dst, src);

	internal override IntPtr sk_shader_new_color (uint color) =>
		HandleTable.Own (S.SKShader.CreateColor (new S.SKColor (color)));

	internal override IntPtr sk_shader_new_color4f (GfxColorF* color, IntPtr colorspace) =>
		HandleTable.Own (S.SKShader.CreateColor (*(S.SKColorF*)color, ColorSpace (colorspace)));

	internal override IntPtr sk_shader_new_empty () =>
		HandleTable.Own (0, static _ => S.SKShader.CreateEmpty ());

	internal override IntPtr sk_shader_new_perlin_noise_fractal_noise (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxSizeI* tileSize) =>
		HandleTable.Own (tileSize == null
			? S.SKShader.CreatePerlinNoiseFractalNoise (baseFrequencyX, baseFrequencyY, numOctaves, seed)
			: S.SKShader.CreatePerlinNoiseFractalNoise (baseFrequencyX, baseFrequencyY, numOctaves, seed, *(S.SKSizeI*)tileSize));

	internal override IntPtr sk_shader_new_perlin_noise_turbulence (float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxSizeI* tileSize) =>
		HandleTable.Own (tileSize == null
			? S.SKShader.CreatePerlinNoiseTurbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed)
			: S.SKShader.CreatePerlinNoiseTurbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed, *(S.SKSizeI*)tileSize));

	internal override IntPtr sk_shader_with_color_filter (IntPtr shader, IntPtr filter) =>
		Holding (HandleTable.Own ((shader, filter), static of => Shader (of.shader).WithColorFilter (ColorFilter (of.filter))), shader, filter);

	internal override IntPtr sk_shader_with_local_matrix (IntPtr shader, GfxMatrix* localMatrix) =>
		Holding (HandleTable.Own ((Shader: Shader (shader), Matrix: *(S.SKMatrix*)localMatrix), static of => of.Shader.WithLocalMatrix (of.Matrix)), shader);

	internal override IntPtr sk_shader_new_linear_gradient (GfxPoint* points, uint* colors, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateLinearGradient (((S.SKPoint*)points)[0], ((S.SKPoint*)points)[1], Items<S.SKColor> (colors, colorCount), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_linear_gradient_color4f (GfxPoint* points, GfxColorF* colors, IntPtr colorspace, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateLinearGradient (((S.SKPoint*)points)[0], ((S.SKPoint*)points)[1], Items<S.SKColorF> (colors, colorCount), ColorSpace (colorspace), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_radial_gradient (GfxPoint* center, float radius, uint* colors, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateRadialGradient (*(S.SKPoint*)center, radius, Items<S.SKColor> (colors, colorCount), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_radial_gradient_color4f (GfxPoint* center, float radius, GfxColorF* colors, IntPtr colorspace, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateRadialGradient (*(S.SKPoint*)center, radius, Items<S.SKColorF> (colors, colorCount), ColorSpace (colorspace), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_sweep_gradient (GfxPoint* center, uint* colors, float* colorPos, int colorCount, GfxShaderTileMode tileMode, float startAngle, float endAngle, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateSweepGradient (*(S.SKPoint*)center, Items<S.SKColor> (colors, colorCount), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode, startAngle, endAngle,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_sweep_gradient_color4f (GfxPoint* center, GfxColorF* colors, IntPtr colorspace, float* colorPos, int colorCount, GfxShaderTileMode tileMode, float startAngle, float endAngle, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateSweepGradient (*(S.SKPoint*)center, Items<S.SKColorF> (colors, colorCount), ColorSpace (colorspace), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode, startAngle, endAngle,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_two_point_conical_gradient (GfxPoint* start, float startRadius, GfxPoint* end, float endRadius, uint* colors, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateTwoPointConicalGradient (*(S.SKPoint*)start, startRadius, *(S.SKPoint*)end, endRadius, Items<S.SKColor> (colors, colorCount), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override IntPtr sk_shader_new_two_point_conical_gradient_color4f (GfxPoint* start, float startRadius, GfxPoint* end, float endRadius, GfxColorF* colors, IntPtr colorspace, float* colorPos, int colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		HandleTable.Own (S.SKShader.CreateTwoPointConicalGradient (*(S.SKPoint*)start, startRadius, *(S.SKPoint*)end, endRadius, Items<S.SKColorF> (colors, colorCount), ColorSpace (colorspace), Array<float> (colorPos, colorCount), (S.SKShaderTileMode)tileMode,
			localMatrix == null ? S.SKMatrix.Identity : *(S.SKMatrix*)localMatrix));

	internal override void sk_shader_ref (IntPtr shader) =>
		HandleTable.AddReference (shader);

	internal override void sk_shader_unref (IntPtr shader) =>
		HandleTable.Release (shader);
}
