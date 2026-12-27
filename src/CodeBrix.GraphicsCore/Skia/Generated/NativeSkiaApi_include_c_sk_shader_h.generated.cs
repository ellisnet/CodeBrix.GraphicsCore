using System;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_shader_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_shader_t sk_shader_new_blend (GfxBlendMode mode, sk_shader_t dst, sk_shader_t src) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_blend));

	internal virtual sk_shader_t sk_shader_new_blender (sk_blender_t blender, sk_shader_t dst, sk_shader_t src) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_blender));

	internal virtual sk_shader_t sk_shader_new_color (UInt32 color) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_color));

	internal virtual sk_shader_t sk_shader_new_color4f (GfxColorF* color, sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_color4f));

	internal virtual sk_shader_t sk_shader_new_empty () =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_empty));

	internal virtual sk_shader_t sk_shader_new_linear_gradient (GfxPoint* points, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_linear_gradient));

	internal virtual sk_shader_t sk_shader_new_linear_gradient_color4f (GfxPoint* points, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_linear_gradient_color4f));

	internal virtual sk_shader_t sk_shader_new_perlin_noise_fractal_noise (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_perlin_noise_fractal_noise));

	internal virtual sk_shader_t sk_shader_new_perlin_noise_turbulence (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_perlin_noise_turbulence));

	internal virtual sk_shader_t sk_shader_new_radial_gradient (GfxPoint* center, Single radius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_radial_gradient));

	internal virtual sk_shader_t sk_shader_new_radial_gradient_color4f (GfxPoint* center, Single radius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_radial_gradient_color4f));

	internal virtual sk_shader_t sk_shader_new_sweep_gradient (GfxPoint* center, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_sweep_gradient));

	internal virtual sk_shader_t sk_shader_new_sweep_gradient_color4f (GfxPoint* center, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_sweep_gradient_color4f));

	internal virtual sk_shader_t sk_shader_new_two_point_conical_gradient (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_two_point_conical_gradient));

	internal virtual sk_shader_t sk_shader_new_two_point_conical_gradient_color4f (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_new_two_point_conical_gradient_color4f));

	internal virtual void sk_shader_ref (sk_shader_t shader) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_ref));

	internal virtual void sk_shader_unref (sk_shader_t shader) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_unref));

	internal virtual sk_shader_t sk_shader_with_color_filter (sk_shader_t shader, sk_colorfilter_t filter) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_with_color_filter));

	internal virtual sk_shader_t sk_shader_with_local_matrix (sk_shader_t shader, GfxMatrix* localMatrix) =>
		throw NativeBackend.NotSupported (nameof (sk_shader_with_local_matrix));
}
