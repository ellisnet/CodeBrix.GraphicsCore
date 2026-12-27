using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_imagefilter_t = System.IntPtr;
using sk_picture_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_imagefilter_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_imagefilter_t sk_imagefilter_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePMColor, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_arithmetic (k1, k2, k3, k4, enforcePMColor, background, foreground, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_blend (GfxBlendMode mode, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_blend (mode, background, foreground, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_blender (sk_blender_t blender, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_blender (blender, background, foreground, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_blur (Single sigmaX, Single sigmaY, GfxShaderTileMode tileMode, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_blur (sigmaX, sigmaY, tileMode, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_color_filter (sk_colorfilter_t cf, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_color_filter (cf, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_compose (sk_imagefilter_t outer, sk_imagefilter_t inner) =>
		Native.sk_imagefilter_new_compose (outer, inner);

	internal override sk_imagefilter_t sk_imagefilter_new_crop (GfxRect* rect, GfxShaderTileMode tileMode, sk_imagefilter_t input) =>
		Native.sk_imagefilter_new_crop (rect, tileMode, input);

	internal override sk_imagefilter_t sk_imagefilter_new_dilate (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_dilate (radiusX, radiusY, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_displacement_map_effect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, Single scale, sk_imagefilter_t displacement, sk_imagefilter_t color, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_displacement_map_effect (xChannelSelector, yChannelSelector, scale, displacement, color, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_distant_lit_diffuse (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_distant_lit_diffuse (direction, lightColor, surfaceScale, kd, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_distant_lit_specular (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_distant_lit_specular (direction, lightColor, surfaceScale, ks, shininess, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_drop_shadow (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_drop_shadow (dx, dy, sigmaX, sigmaY, color, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_drop_shadow_only (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_drop_shadow_only (dx, dy, sigmaX, sigmaY, color, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_empty () =>
		Native.sk_imagefilter_new_empty ();

	internal override sk_imagefilter_t sk_imagefilter_new_erode (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_erode (radiusX, radiusY, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_image (sk_image_t image, GfxRect* srcRect, GfxRect* dstRect, GfxSamplingOptions* sampling) =>
		Native.sk_imagefilter_new_image (image, srcRect, dstRect, sampling);

	internal override sk_imagefilter_t sk_imagefilter_new_image_simple (sk_image_t image, GfxSamplingOptions* sampling) =>
		Native.sk_imagefilter_new_image_simple (image, sampling);

	internal override sk_imagefilter_t sk_imagefilter_new_magnifier (GfxRect* lensBounds, Single zoomAmount, Single inset, GfxSamplingOptions* sampling, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_magnifier (lensBounds, zoomAmount, inset, sampling, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_matrix_convolution (GfxSizeI* kernelSize, Single* kernel, Single gain, Single bias, GfxPointI* kernelOffset, GfxShaderTileMode ctileMode, bool convolveAlpha, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_matrix_convolution (kernelSize, kernel, gain, bias, kernelOffset, ctileMode, convolveAlpha, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_matrix_transform (GfxMatrix* cmatrix, GfxSamplingOptions* sampling, sk_imagefilter_t input) =>
		Native.sk_imagefilter_new_matrix_transform (cmatrix, sampling, input);

	internal override sk_imagefilter_t sk_imagefilter_new_merge (sk_imagefilter_t* cfilters, Int32 count, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_merge (cfilters, count, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_merge_simple (sk_imagefilter_t first, sk_imagefilter_t second, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_merge_simple (first, second, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_offset (Single dx, Single dy, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_offset (dx, dy, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_picture (sk_picture_t picture) =>
		Native.sk_imagefilter_new_picture (picture);

	internal override sk_imagefilter_t sk_imagefilter_new_picture_with_rect (sk_picture_t picture, GfxRect* targetRect) =>
		Native.sk_imagefilter_new_picture_with_rect (picture, targetRect);

	internal override sk_imagefilter_t sk_imagefilter_new_point_lit_diffuse (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_point_lit_diffuse (location, lightColor, surfaceScale, kd, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_point_lit_specular (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_point_lit_specular (location, lightColor, surfaceScale, ks, shininess, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_shader (sk_shader_t shader, bool dither, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_shader (shader, dither, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_spot_lit_diffuse (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_spot_lit_diffuse (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, kd, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_spot_lit_specular (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect) =>
		Native.sk_imagefilter_new_spot_lit_specular (location, target, specularExponent, cutoffAngle, lightColor, surfaceScale, ks, shininess, input, cropRect);

	internal override sk_imagefilter_t sk_imagefilter_new_tile (GfxRect* src, GfxRect* dst, sk_imagefilter_t input) =>
		Native.sk_imagefilter_new_tile (src, dst, input);

	internal override void sk_imagefilter_unref (sk_imagefilter_t cfilter) =>
		Native.sk_imagefilter_unref (cfilter);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_arithmetic")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_arithmetic (Single k1, Single k2, Single k3, Single k4, [MarshalAs (UnmanagedType.I1)] bool enforcePMColor, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_blend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_blend (GfxBlendMode mode, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_blender (sk_blender_t blender, sk_imagefilter_t background, sk_imagefilter_t foreground, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_blur")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_blur (Single sigmaX, Single sigmaY, GfxShaderTileMode tileMode, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_color_filter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_color_filter (sk_colorfilter_t cf, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_compose")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_compose (sk_imagefilter_t outer, sk_imagefilter_t inner);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_crop")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_crop (GfxRect* rect, GfxShaderTileMode tileMode, sk_imagefilter_t input);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_dilate")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_dilate (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_displacement_map_effect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_displacement_map_effect (GfxColorChannel xChannelSelector, GfxColorChannel yChannelSelector, Single scale, sk_imagefilter_t displacement, sk_imagefilter_t color, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_distant_lit_diffuse")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_distant_lit_diffuse (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_distant_lit_specular")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_distant_lit_specular (GfxPoint3* direction, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_drop_shadow")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_drop_shadow (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_drop_shadow_only")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_drop_shadow_only (Single dx, Single dy, Single sigmaX, Single sigmaY, UInt32 color, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_erode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_erode (Single radiusX, Single radiusY, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_image")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_image (sk_image_t image, GfxRect* srcRect, GfxRect* dstRect, GfxSamplingOptions* sampling);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_image_simple")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_image_simple (sk_image_t image, GfxSamplingOptions* sampling);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_magnifier")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_magnifier (GfxRect* lensBounds, Single zoomAmount, Single inset, GfxSamplingOptions* sampling, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_matrix_convolution")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_matrix_convolution (GfxSizeI* kernelSize, Single* kernel, Single gain, Single bias, GfxPointI* kernelOffset, GfxShaderTileMode ctileMode, [MarshalAs (UnmanagedType.I1)] bool convolveAlpha, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_matrix_transform")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_matrix_transform (GfxMatrix* cmatrix, GfxSamplingOptions* sampling, sk_imagefilter_t input);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_merge")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_merge (sk_imagefilter_t* cfilters, Int32 count, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_merge_simple")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_merge_simple (sk_imagefilter_t first, sk_imagefilter_t second, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_offset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_offset (Single dx, Single dy, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_picture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_picture (sk_picture_t picture);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_picture_with_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_picture_with_rect (sk_picture_t picture, GfxRect* targetRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_point_lit_diffuse")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_point_lit_diffuse (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_point_lit_specular")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_point_lit_specular (GfxPoint3* location, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_shader (sk_shader_t shader, [MarshalAs (UnmanagedType.I1)] bool dither, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_spot_lit_diffuse")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_spot_lit_diffuse (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single kd, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_spot_lit_specular")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_spot_lit_specular (GfxPoint3* location, GfxPoint3* target, Single specularExponent, Single cutoffAngle, UInt32 lightColor, Single surfaceScale, Single ks, Single shininess, sk_imagefilter_t input, GfxRect* cropRect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_new_tile")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_imagefilter_t sk_imagefilter_new_tile (GfxRect* src, GfxRect* dst, sk_imagefilter_t input);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_imagefilter_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_imagefilter_unref (sk_imagefilter_t cfilter);
	}
}
