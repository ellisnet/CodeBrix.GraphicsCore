using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_blender_t = System.IntPtr;
using sk_colorfilter_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_shader_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_shader_t sk_shader_new_blend (GfxBlendMode mode, sk_shader_t dst, sk_shader_t src) =>
		Native.sk_shader_new_blend (mode, dst, src);

	internal override sk_shader_t sk_shader_new_blender (sk_blender_t blender, sk_shader_t dst, sk_shader_t src) =>
		Native.sk_shader_new_blender (blender, dst, src);

	internal override sk_shader_t sk_shader_new_color (UInt32 color) =>
		Native.sk_shader_new_color (color);

	internal override sk_shader_t sk_shader_new_color4f (GfxColorF* color, sk_colorspace_t colorspace) =>
		Native.sk_shader_new_color4f (color, colorspace);

	internal override sk_shader_t sk_shader_new_empty () =>
		Native.sk_shader_new_empty ();

	internal override sk_shader_t sk_shader_new_linear_gradient (GfxPoint* points, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_linear_gradient (points, colors, colorPos, colorCount, tileMode, localMatrix);

	internal override sk_shader_t sk_shader_new_linear_gradient_color4f (GfxPoint* points, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_linear_gradient_color4f (points, colors, colorspace, colorPos, colorCount, tileMode, localMatrix);

	internal override sk_shader_t sk_shader_new_perlin_noise_fractal_noise (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize) =>
		Native.sk_shader_new_perlin_noise_fractal_noise (baseFrequencyX, baseFrequencyY, numOctaves, seed, tileSize);

	internal override sk_shader_t sk_shader_new_perlin_noise_turbulence (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize) =>
		Native.sk_shader_new_perlin_noise_turbulence (baseFrequencyX, baseFrequencyY, numOctaves, seed, tileSize);

	internal override sk_shader_t sk_shader_new_radial_gradient (GfxPoint* center, Single radius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_radial_gradient (center, radius, colors, colorPos, colorCount, tileMode, localMatrix);

	internal override sk_shader_t sk_shader_new_radial_gradient_color4f (GfxPoint* center, Single radius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_radial_gradient_color4f (center, radius, colors, colorspace, colorPos, colorCount, tileMode, localMatrix);

	internal override sk_shader_t sk_shader_new_sweep_gradient (GfxPoint* center, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_sweep_gradient (center, colors, colorPos, colorCount, tileMode, startAngle, endAngle, localMatrix);

	internal override sk_shader_t sk_shader_new_sweep_gradient_color4f (GfxPoint* center, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_sweep_gradient_color4f (center, colors, colorspace, colorPos, colorCount, tileMode, startAngle, endAngle, localMatrix);

	internal override sk_shader_t sk_shader_new_two_point_conical_gradient (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_two_point_conical_gradient (start, startRadius, end, endRadius, colors, colorPos, colorCount, tileMode, localMatrix);

	internal override sk_shader_t sk_shader_new_two_point_conical_gradient_color4f (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix) =>
		Native.sk_shader_new_two_point_conical_gradient_color4f (start, startRadius, end, endRadius, colors, colorspace, colorPos, colorCount, tileMode, localMatrix);

	internal override void sk_shader_ref (sk_shader_t shader) =>
		Native.sk_shader_ref (shader);

	internal override void sk_shader_unref (sk_shader_t shader) =>
		Native.sk_shader_unref (shader);

	internal override sk_shader_t sk_shader_with_color_filter (sk_shader_t shader, sk_colorfilter_t filter) =>
		Native.sk_shader_with_color_filter (shader, filter);

	internal override sk_shader_t sk_shader_with_local_matrix (sk_shader_t shader, GfxMatrix* localMatrix) =>
		Native.sk_shader_with_local_matrix (shader, localMatrix);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_blend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_blend (GfxBlendMode mode, sk_shader_t dst, sk_shader_t src);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_blender")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_blender (sk_blender_t blender, sk_shader_t dst, sk_shader_t src);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_color (UInt32 color);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_color4f (GfxColorF* color, sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_linear_gradient")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_linear_gradient (GfxPoint* points, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_linear_gradient_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_linear_gradient_color4f (GfxPoint* points, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_perlin_noise_fractal_noise")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_perlin_noise_fractal_noise (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_perlin_noise_turbulence")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_perlin_noise_turbulence (Single baseFrequencyX, Single baseFrequencyY, Int32 numOctaves, Single seed, GfxSizeI* tileSize);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_radial_gradient")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_radial_gradient (GfxPoint* center, Single radius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_radial_gradient_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_radial_gradient_color4f (GfxPoint* center, Single radius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_sweep_gradient")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_sweep_gradient (GfxPoint* center, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_sweep_gradient_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_sweep_gradient_color4f (GfxPoint* center, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, Single startAngle, Single endAngle, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_two_point_conical_gradient")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_two_point_conical_gradient (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, UInt32* colors, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_new_two_point_conical_gradient_color4f")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_new_two_point_conical_gradient_color4f (GfxPoint* start, Single startRadius, GfxPoint* end, Single endRadius, GfxColorF* colors, sk_colorspace_t colorspace, Single* colorPos, Int32 colorCount, GfxShaderTileMode tileMode, GfxMatrix* localMatrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_shader_ref (sk_shader_t shader);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_shader_unref (sk_shader_t shader);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_with_color_filter")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_with_color_filter (sk_shader_t shader, sk_colorfilter_t filter);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_shader_with_local_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_shader_t sk_shader_with_local_matrix (sk_shader_t shader, GfxMatrix* localMatrix);
	}
}
