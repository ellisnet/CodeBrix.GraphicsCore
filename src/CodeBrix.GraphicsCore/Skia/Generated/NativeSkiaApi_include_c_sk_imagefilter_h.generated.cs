using System;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_imagefilter_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_imagefilter_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_imagefilter_t sk_imagefilter_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePMColor, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_arithmetic));

	internal virtual sk_imagefilter_t sk_imagefilter_new_blend (GfxBlendMode mode, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_blend));

	internal virtual sk_imagefilter_t sk_imagefilter_new_blender (sk_blender_t blender, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_blender));

	internal virtual sk_imagefilter_t sk_imagefilter_new_blur (Single sigmaX, Single sigmaY, GfxShaderTileMode tileMode, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_blur));

	internal virtual sk_imagefilter_t sk_imagefilter_new_color_filter (sk_colorfilter_t cf, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_color_filter));

	internal virtual sk_imagefilter_t sk_imagefilter_new_compose (sk_imagefilter_t outer, sk_imagefilter_t inner) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_compose));

	internal virtual sk_imagefilter_t sk_imagefilter_new_crop (GfxRect* rect, GfxShaderTileMode tileMode, sk_imagefilter_t input) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_crop));

	internal virtual sk_imagefilter_t sk_imagefilter_new_dilate (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_dilate));

	internal virtual sk_imagefilter_t sk_imagefilter_new_displacement_map_effect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, Single scale, sk_imagefilter_t displacement, sk_imagefilter_t color, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_displacement_map_effect));

	internal virtual sk_imagefilter_t sk_imagefilter_new_distant_lit_diffuse (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_distant_lit_diffuse));

	internal virtual sk_imagefilter_t sk_imagefilter_new_distant_lit_specular (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_distant_lit_specular));

	internal virtual sk_imagefilter_t sk_imagefilter_new_drop_shadow (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_drop_shadow));

	internal virtual sk_imagefilter_t sk_imagefilter_new_drop_shadow_only (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_drop_shadow_only));

	internal virtual sk_imagefilter_t sk_imagefilter_new_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_empty));

	internal virtual sk_imagefilter_t sk_imagefilter_new_erode (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_erode));

	internal virtual sk_imagefilter_t sk_imagefilter_new_image (sk_image_t image, GfxRect* srcRect, GfxRect* dstRect, GfxSamplingOptions* sampling) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_image));

	internal virtual sk_imagefilter_t sk_imagefilter_new_image_simple (sk_image_t image, GfxSamplingOptions* sampling) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_image_simple));

	internal virtual sk_imagefilter_t sk_imagefilter_new_magnifier (GfxRect* lensBounds, Single zoomAmount, Single inset, GfxSamplingOptions* sampling, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_magnifier));

	internal virtual sk_imagefilter_t sk_imagefilter_new_matrix_convolution (GfxSizeI* kernelSize, Single* kernel, Single gain, Single bias, GfxPointI* kernelOffset, GfxShaderTileMode ctileMode, bool convolveAlpha, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_matrix_convolution));

	internal virtual sk_imagefilter_t sk_imagefilter_new_matrix_transform (GfxMatrix* cmatrix, GfxSamplingOptions* sampling, sk_imagefilter_t input) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_matrix_transform));

	internal virtual sk_imagefilter_t sk_imagefilter_new_merge (sk_imagefilter_t* cfilters, Int32 count, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_merge));

	internal virtual sk_imagefilter_t sk_imagefilter_new_merge_simple (sk_imagefilter_t first, sk_imagefilter_t second, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_merge_simple));

	internal virtual sk_imagefilter_t sk_imagefilter_new_offset (Single dx, Single dy, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_offset));

	internal virtual sk_imagefilter_t sk_imagefilter_new_picture (sk_picture_t picture) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_picture));

	internal virtual sk_imagefilter_t sk_imagefilter_new_picture_with_rect (sk_picture_t picture, GfxRect* targetRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_picture_with_rect));

	internal virtual sk_imagefilter_t sk_imagefilter_new_point_lit_diffuse (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_point_lit_diffuse));

	internal virtual sk_imagefilter_t sk_imagefilter_new_point_lit_specular (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_point_lit_specular));

	internal virtual sk_imagefilter_t sk_imagefilter_new_shader (sk_shader_t shader, bool dither, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_shader));

	internal virtual sk_imagefilter_t sk_imagefilter_new_spot_lit_diffuse (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_spot_lit_diffuse));

	internal virtual sk_imagefilter_t sk_imagefilter_new_spot_lit_specular (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_spot_lit_specular));

	internal virtual sk_imagefilter_t sk_imagefilter_new_tile (GfxRect* src, GfxRect* dst, sk_imagefilter_t input) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_new_tile));

	internal virtual void sk_imagefilter_unref (sk_imagefilter_t cfilter) =>
		throw NativeBackend.NotSupported (nameof (sk_imagefilter_unref));
}
