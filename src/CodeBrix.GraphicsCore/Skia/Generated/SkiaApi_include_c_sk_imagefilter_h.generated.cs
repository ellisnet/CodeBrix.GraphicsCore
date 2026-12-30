using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_imagefilter_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_imagefilter.h

	// sk_imagefilter_t* sk_imagefilter_new_arithmetic(float k1, float k2, float k3, float k4, bool enforcePMColor, const sk_imagefilter_t* background, const sk_imagefilter_t* foreground, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePMColor, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_arithmetic (k1, k2, k3, k4, enforcePMColor, background, foreground, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_blend(sk_blendmode_t mode, const sk_imagefilter_t* background, const sk_imagefilter_t* foreground, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_blend (GfxBlendMode mode, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_blend (mode, background, foreground, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_blender(sk_blender_t* blender, const sk_imagefilter_t* background, const sk_imagefilter_t* foreground, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_blender (sk_blender_t blender, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_blender (NativeHandle.Live (blender, "GfxBlender"), background, foreground, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_blur(float sigmaX, float sigmaY, sk_shader_tilemode_t tileMode, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_blur (Single sigmaX, Single sigmaY, GfxShaderTileMode tileMode, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_blur (sigmaX, sigmaY, tileMode, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_color_filter(sk_colorfilter_t* cf, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_color_filter (sk_colorfilter_t cf, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_color_filter (cf, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_compose(const sk_imagefilter_t* outer, const sk_imagefilter_t* inner)
	internal static sk_imagefilter_t sk_imagefilter_new_compose (sk_imagefilter_t outer, sk_imagefilter_t inner) =>
		Backend.sk_imagefilter_new_compose (outer, inner);

	// sk_imagefilter_t* sk_imagefilter_new_crop(const sk_rect_t* rect, sk_shader_tilemode_t tileMode, const sk_imagefilter_t* input)
	internal static sk_imagefilter_t sk_imagefilter_new_crop (GfxRect* rect, GfxShaderTileMode tileMode, sk_imagefilter_t input) =>
		Backend.sk_imagefilter_new_crop (rect, tileMode, input);

	// sk_imagefilter_t* sk_imagefilter_new_dilate(float radiusX, float radiusY, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_dilate (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_dilate (radiusX, radiusY, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_displacement_map_effect(sk_color_channel_t xChannelSelector, sk_color_channel_t yChannelSelector, float scale, const sk_imagefilter_t* displacement, const sk_imagefilter_t* color, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_displacement_map_effect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, Single scale, sk_imagefilter_t displacement, sk_imagefilter_t color, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_displacement_map_effect (xChannelSelector, yChannelSelector, scale, displacement, color, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_distant_lit_diffuse(const sk_point3_t* direction, sk_color_t lightColor, float surfaceScale, float kd, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_distant_lit_diffuse (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_distant_lit_diffuse (direction, lightColor, surfaceScale, kd, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_distant_lit_specular(const sk_point3_t* direction, sk_color_t lightColor, float surfaceScale, float ks, float shininess, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_distant_lit_specular (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_distant_lit_specular (direction, lightColor, surfaceScale, ks, shininess, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_drop_shadow(float dx, float dy, float sigmaX, float sigmaY, sk_color_t color, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_drop_shadow (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_drop_shadow (dx, dy, sigmaX, sigmaY, color, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_drop_shadow_only(float dx, float dy, float sigmaX, float sigmaY, sk_color_t color, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_drop_shadow_only (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_drop_shadow_only (dx, dy, sigmaX, sigmaY, color, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_empty()
	internal static sk_imagefilter_t sk_imagefilter_new_empty () =>
		Backend.sk_imagefilter_new_empty ();

	// sk_imagefilter_t* sk_imagefilter_new_erode(float radiusX, float radiusY, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_erode (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_erode (radiusX, radiusY, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_image(sk_image_t* image, const sk_rect_t* srcRect, const sk_rect_t* dstRect, const sk_sampling_options_t* sampling)
	internal static sk_imagefilter_t sk_imagefilter_new_image (sk_image_t image, GfxRect* srcRect, GfxRect* dstRect, GfxSamplingOptions* sampling) =>
		Backend.sk_imagefilter_new_image (image, srcRect, dstRect, sampling);

	// sk_imagefilter_t* sk_imagefilter_new_image_simple(sk_image_t* image, const sk_sampling_options_t* sampling)
	internal static sk_imagefilter_t sk_imagefilter_new_image_simple (sk_image_t image, GfxSamplingOptions* sampling) =>
		Backend.sk_imagefilter_new_image_simple (image, sampling);

	// sk_imagefilter_t* sk_imagefilter_new_magnifier(const sk_rect_t* lensBounds, float zoomAmount, float inset, const sk_sampling_options_t* sampling, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_magnifier (GfxRect* lensBounds, Single zoomAmount, Single inset, GfxSamplingOptions* sampling, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_magnifier (lensBounds, zoomAmount, inset, sampling, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_matrix_convolution(const sk_isize_t* kernelSize, const float[-1] kernel, float gain, float bias, const sk_ipoint_t* kernelOffset, sk_shader_tilemode_t ctileMode, bool convolveAlpha, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_matrix_convolution (GfxSizeI* kernelSize, Single* kernel, Single gain, Single bias, GfxPointI* kernelOffset, GfxShaderTileMode ctileMode, bool convolveAlpha, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_matrix_convolution (kernelSize, kernel, gain, bias, kernelOffset, ctileMode, convolveAlpha, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_matrix_transform(const sk_matrix_t* cmatrix, const sk_sampling_options_t* sampling, const sk_imagefilter_t* input)
	internal static sk_imagefilter_t sk_imagefilter_new_matrix_transform (GfxMatrix* cmatrix, GfxSamplingOptions* sampling, sk_imagefilter_t input) =>
		Backend.sk_imagefilter_new_matrix_transform (cmatrix, sampling, input);

	// sk_imagefilter_t* sk_imagefilter_new_merge(const sk_imagefilter_t*[-1] cfilters, int count, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_merge (sk_imagefilter_t* cfilters, Int32 count, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_merge (cfilters, count, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_merge_simple(const sk_imagefilter_t* first, const sk_imagefilter_t* second, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_merge_simple (sk_imagefilter_t first, sk_imagefilter_t second, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_merge_simple (first, second, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_offset(float dx, float dy, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_offset (Single dx, Single dy, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_offset (dx, dy, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_picture(const sk_picture_t* picture)
	internal static sk_imagefilter_t sk_imagefilter_new_picture (sk_picture_t picture) =>
		Backend.sk_imagefilter_new_picture (picture);

	// sk_imagefilter_t* sk_imagefilter_new_picture_with_rect(const sk_picture_t* picture, const sk_rect_t* targetRect)
	internal static sk_imagefilter_t sk_imagefilter_new_picture_with_rect (sk_picture_t picture, GfxRect* targetRect) =>
		Backend.sk_imagefilter_new_picture_with_rect (picture, targetRect);

	// sk_imagefilter_t* sk_imagefilter_new_point_lit_diffuse(const sk_point3_t* location, sk_color_t lightColor, float surfaceScale, float kd, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_point_lit_diffuse (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_point_lit_diffuse (location, lightColor, surfaceScale, kd, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_point_lit_specular(const sk_point3_t* location, sk_color_t lightColor, float surfaceScale, float ks, float shininess, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_point_lit_specular (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_point_lit_specular (location, lightColor, surfaceScale, ks, shininess, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_shader(const sk_shader_t* shader, bool dither, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_shader (sk_shader_t shader, bool dither, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_shader (shader, dither, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_spot_lit_diffuse(const sk_point3_t* location, const sk_point3_t* target, float specularExponent, float cutoffAngle, sk_color_t lightColor, float surfaceScale, float kd, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_spot_lit_diffuse (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_spot_lit_diffuse (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, kd, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_spot_lit_specular(const sk_point3_t* location, const sk_point3_t* target, float specularExponent, float cutoffAngle, sk_color_t lightColor, float surfaceScale, float ks, float shininess, const sk_imagefilter_t* input, const sk_rect_t* cropRect)
	internal static sk_imagefilter_t sk_imagefilter_new_spot_lit_specular (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Backend.sk_imagefilter_new_spot_lit_specular (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, ks, shininess, input, cropRect);

	// sk_imagefilter_t* sk_imagefilter_new_tile(const sk_rect_t* src, const sk_rect_t* dst, const sk_imagefilter_t* input)
	internal static sk_imagefilter_t sk_imagefilter_new_tile (GfxRect* src, GfxRect* dst, sk_imagefilter_t input) =>
		Backend.sk_imagefilter_new_tile (src, dst, input);

	// void sk_imagefilter_unref(sk_imagefilter_t* cfilter)
	internal static void sk_imagefilter_unref (sk_imagefilter_t cfilter) =>
		Backend.sk_imagefilter_unref (cfilter);

	#endregion

}
