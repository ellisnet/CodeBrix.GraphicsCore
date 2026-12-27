using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_imagefilter_new_compose (IntPtr outer, IntPtr inner) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateCompose (ImageFilter (outer), ImageFilter (inner))), outer, inner);

	internal override IntPtr sk_imagefilter_new_crop (GfxRect* rect, GfxShaderTileMode tileMode, IntPtr input) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateCrop (*(S.SKRect*)rect, (S.SKShaderTileMode)tileMode, ImageFilter (input))), input);

	internal override IntPtr sk_imagefilter_new_empty () =>
		HandleTable.Own (0, static _ => S.SKImageFilter.CreateEmpty ());

	internal override IntPtr sk_imagefilter_new_image (IntPtr image, GfxRect* srcRect, GfxRect* dstRect, GfxSamplingOptions* sampling) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateImage (Image (image), *(S.SKRect*)srcRect, *(S.SKRect*)dstRect, *(S.SKSamplingOptions*)sampling)), image);

	internal override IntPtr sk_imagefilter_new_image_simple (IntPtr image, GfxSamplingOptions* sampling) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateImage (Image (image), *(S.SKSamplingOptions*)sampling)), image);

	internal override IntPtr sk_imagefilter_new_matrix_transform (GfxMatrix* cmatrix, GfxSamplingOptions* sampling, IntPtr input) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateMatrix (in *(S.SKMatrix*)cmatrix, *(S.SKSamplingOptions*)sampling, ImageFilter (input))), input);

	internal override IntPtr sk_imagefilter_new_picture (IntPtr picture) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreatePicture (Picture (picture))), picture);

	internal override IntPtr sk_imagefilter_new_picture_with_rect (IntPtr picture, GfxRect* targetRect) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreatePicture (Picture (picture), *(S.SKRect*)targetRect)), picture);

	internal override IntPtr sk_imagefilter_new_tile (GfxRect* src, GfxRect* dst, IntPtr input) =>
		Holding (HandleTable.Own (S.SKImageFilter.CreateTile (*(S.SKRect*)src, *(S.SKRect*)dst, ImageFilter (input))), input);

	internal override IntPtr sk_imagefilter_new_merge (IntPtr* cfilters, int count, GfxRect* cropRect)
	{
		S.SKImageFilter[] filters = new S.SKImageFilter[count];
		for (int i = 0; i < count; i++)
			filters[i] = ImageFilter (cfilters[i]);
		return Holding (HandleTable.Own (cropRect == null ? S.SKImageFilter.CreateMerge (filters) : S.SKImageFilter.CreateMerge (filters, *(S.SKRect*)cropRect)), cfilters, count);
	}

	internal override IntPtr sk_imagefilter_new_arithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor, IntPtr background, IntPtr foreground, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateArithmetic (k1, k2, k3, k4, enforcePMColor, ImageFilter (background), ImageFilter (foreground))
			: S.SKImageFilter.CreateArithmetic (k1, k2, k3, k4, enforcePMColor, ImageFilter (background), ImageFilter (foreground), *(S.SKRect*)cropRect)), background, foreground);

	internal override IntPtr sk_imagefilter_new_blend (GfxBlendMode mode, IntPtr background, IntPtr foreground, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateBlendMode ((S.SKBlendMode)mode, ImageFilter (background), ImageFilter (foreground))
			: S.SKImageFilter.CreateBlendMode ((S.SKBlendMode)mode, ImageFilter (background), ImageFilter (foreground), *(S.SKRect*)cropRect)), background, foreground);

	internal override IntPtr sk_imagefilter_new_blender (IntPtr blender, IntPtr background, IntPtr foreground, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateBlendMode (Blender (blender), ImageFilter (background), ImageFilter (foreground))
			: S.SKImageFilter.CreateBlendMode (Blender (blender), ImageFilter (background), ImageFilter (foreground), *(S.SKRect*)cropRect)), blender, background, foreground);

	internal override IntPtr sk_imagefilter_new_blur (float sigmaX, float sigmaY, GfxShaderTileMode tileMode, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateBlur (sigmaX, sigmaY, (S.SKShaderTileMode)tileMode, ImageFilter (input))
			: S.SKImageFilter.CreateBlur (sigmaX, sigmaY, (S.SKShaderTileMode)tileMode, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_color_filter (IntPtr cf, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateColorFilter (ColorFilter (cf), ImageFilter (input))
			: S.SKImageFilter.CreateColorFilter (ColorFilter (cf), ImageFilter (input), *(S.SKRect*)cropRect)), cf, input);

	internal override IntPtr sk_imagefilter_new_dilate (float radiusX, float radiusY, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDilate (radiusX, radiusY, ImageFilter (input))
			: S.SKImageFilter.CreateDilate (radiusX, radiusY, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_displacement_map_effect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, float scale, IntPtr displacement, IntPtr color, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDisplacementMapEffect ((S.SKColorChannel)xChannelSelector, (S.SKColorChannel)yChannelSelector, scale, ImageFilter (displacement), ImageFilter (color))
			: S.SKImageFilter.CreateDisplacementMapEffect ((S.SKColorChannel)xChannelSelector, (S.SKColorChannel)yChannelSelector, scale, ImageFilter (displacement), ImageFilter (color), *(S.SKRect*)cropRect)), displacement, color);

	internal override IntPtr sk_imagefilter_new_distant_lit_diffuse (GfxPoint3* direction, uint lightColor, float surfaceScale, float kd, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDistantLitDiffuse (*(S.SKPoint3*)direction, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input))
			: S.SKImageFilter.CreateDistantLitDiffuse (*(S.SKPoint3*)direction, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_distant_lit_specular (GfxPoint3* direction, uint lightColor, float surfaceScale, float ks, float shininess, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDistantLitSpecular (*(S.SKPoint3*)direction, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input))
			: S.SKImageFilter.CreateDistantLitSpecular (*(S.SKPoint3*)direction, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_drop_shadow (float dx, float dy, float sigmaX, float sigmaY, uint color, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDropShadow (dx, dy, sigmaX, sigmaY, new S.SKColor (color), ImageFilter (input))
			: S.SKImageFilter.CreateDropShadow (dx, dy, sigmaX, sigmaY, new S.SKColor (color), ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_drop_shadow_only (float dx, float dy, float sigmaX, float sigmaY, uint color, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateDropShadowOnly (dx, dy, sigmaX, sigmaY, new S.SKColor (color), ImageFilter (input))
			: S.SKImageFilter.CreateDropShadowOnly (dx, dy, sigmaX, sigmaY, new S.SKColor (color), ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_erode (float radiusX, float radiusY, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateErode (radiusX, radiusY, ImageFilter (input))
			: S.SKImageFilter.CreateErode (radiusX, radiusY, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_magnifier (GfxRect* lensBounds, float zoomAmount, float inset, GfxSamplingOptions* sampling, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateMagnifier (*(S.SKRect*)lensBounds, zoomAmount, inset, *(S.SKSamplingOptions*)sampling, ImageFilter (input))
			: S.SKImageFilter.CreateMagnifier (*(S.SKRect*)lensBounds, zoomAmount, inset, *(S.SKSamplingOptions*)sampling, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_matrix_convolution (GfxSizeI* kernelSize, float* kernel, float gain, float bias, GfxPointI* kernelOffset, GfxShaderTileMode ctileMode, bool convolveAlpha, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateMatrixConvolution (*(S.SKSizeI*)kernelSize, new ReadOnlySpan<float> (kernel, checked (kernelSize->Width * kernelSize->Height)), gain, bias, *(S.SKPointI*)kernelOffset, (S.SKShaderTileMode)ctileMode, convolveAlpha, ImageFilter (input))
			: S.SKImageFilter.CreateMatrixConvolution (*(S.SKSizeI*)kernelSize, new ReadOnlySpan<float> (kernel, checked (kernelSize->Width * kernelSize->Height)), gain, bias, *(S.SKPointI*)kernelOffset, (S.SKShaderTileMode)ctileMode, convolveAlpha, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_merge_simple (IntPtr first, IntPtr second, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateMerge (ImageFilter (first), ImageFilter (second))
			: S.SKImageFilter.CreateMerge (ImageFilter (first), ImageFilter (second), *(S.SKRect*)cropRect)), first, second);

	internal override IntPtr sk_imagefilter_new_offset (float dx, float dy, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateOffset (dx, dy, ImageFilter (input))
			: S.SKImageFilter.CreateOffset (dx, dy, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_point_lit_diffuse (GfxPoint3* location, uint lightColor, float surfaceScale, float kd, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreatePointLitDiffuse (*(S.SKPoint3*)location, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input))
			: S.SKImageFilter.CreatePointLitDiffuse (*(S.SKPoint3*)location, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_point_lit_specular (GfxPoint3* location, uint lightColor, float surfaceScale, float ks, float shininess, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreatePointLitSpecular (*(S.SKPoint3*)location, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input))
			: S.SKImageFilter.CreatePointLitSpecular (*(S.SKPoint3*)location, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_shader (IntPtr shader, bool dither, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateShader (Shader (shader), dither)
			: S.SKImageFilter.CreateShader (Shader (shader), dither, *(S.SKRect*)cropRect)), shader);

	internal override IntPtr sk_imagefilter_new_spot_lit_diffuse (GfxPoint3* location, GfxPoint3* target, float specularExponent, float cutoffAngle, uint lightColor, float surfaceScale, float kd, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateSpotLitDiffuse (*(S.SKPoint3*)location, *(S.SKPoint3*)target, specularExponent, cutoffAngle, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input))
			: S.SKImageFilter.CreateSpotLitDiffuse (*(S.SKPoint3*)location, *(S.SKPoint3*)target, specularExponent, cutoffAngle, new S.SKColor (lightColor), surfaceScale, kd, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override IntPtr sk_imagefilter_new_spot_lit_specular (GfxPoint3* location, GfxPoint3* target, float specularExponent, float cutoffAngle, uint lightColor, float surfaceScale, float ks, float shininess, IntPtr input, GfxRect* cropRect) =>
		Holding (HandleTable.Own (cropRect == null
			? S.SKImageFilter.CreateSpotLitSpecular (*(S.SKPoint3*)location, *(S.SKPoint3*)target, specularExponent, cutoffAngle, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input))
			: S.SKImageFilter.CreateSpotLitSpecular (*(S.SKPoint3*)location, *(S.SKPoint3*)target, specularExponent, cutoffAngle, new S.SKColor (lightColor), surfaceScale, ks, shininess, ImageFilter (input), *(S.SKRect*)cropRect)), input);

	internal override void sk_imagefilter_unref (IntPtr cfilter) =>
		HandleTable.Release (cfilter);
}
