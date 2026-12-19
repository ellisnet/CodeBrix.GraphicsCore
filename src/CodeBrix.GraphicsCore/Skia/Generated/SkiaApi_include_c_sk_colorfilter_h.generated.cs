using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorfilter_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_colorfilter.h

	// sk_colorfilter_t* sk_colorfilter_new_color_matrix(const float[20] array = 20)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_color_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_color_matrix (Single* array);

	// sk_colorfilter_t* sk_colorfilter_new_compose(sk_colorfilter_t* outer, sk_colorfilter_t* inner)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_compose")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_compose (sk_colorfilter_t outer, sk_colorfilter_t inner);

	// sk_colorfilter_t* sk_colorfilter_new_high_contrast(const sk_highcontrastconfig_t* config)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_high_contrast")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_high_contrast (SKHighContrastConfig* config);

	// sk_colorfilter_t* sk_colorfilter_new_hsla_matrix(const float[20] array = 20)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_hsla_matrix")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_hsla_matrix (Single* array);

	// sk_colorfilter_t* sk_colorfilter_new_lerp(float weight, sk_colorfilter_t* filter0, sk_colorfilter_t* filter1)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_lerp")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_lerp (Single weight, sk_colorfilter_t filter0, sk_colorfilter_t filter1);

	// sk_colorfilter_t* sk_colorfilter_new_lighting(sk_color_t mul, sk_color_t add)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_lighting")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_lighting (UInt32 mul, UInt32 add);

	// sk_colorfilter_t* sk_colorfilter_new_linear_to_srgb_gamma()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_linear_to_srgb_gamma")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_linear_to_srgb_gamma ();

	// sk_colorfilter_t* sk_colorfilter_new_luma_color()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_luma_color")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_luma_color ();

	// sk_colorfilter_t* sk_colorfilter_new_mode(sk_color_t c, sk_blendmode_t mode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_mode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_mode (UInt32 c, SKBlendMode mode);

	// sk_colorfilter_t* sk_colorfilter_new_overdraw(const sk_color_t[6] colors = 6)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_overdraw")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_overdraw (UInt32* colors);

	// sk_colorfilter_t* sk_colorfilter_new_srgb_to_linear_gamma()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_srgb_to_linear_gamma")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_srgb_to_linear_gamma ();

	// sk_colorfilter_t* sk_colorfilter_new_table(const uint8_t[256] table = 256)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_table")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_table (Byte* table);

	// sk_colorfilter_t* sk_colorfilter_new_table_argb(const uint8_t[256] tableA = 256, const uint8_t[256] tableR = 256, const uint8_t[256] tableG = 256, const uint8_t[256] tableB = 256)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_table_argb")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_colorfilter_t sk_colorfilter_new_table_argb (Byte* tableA, Byte* tableR, Byte* tableG, Byte* tableB);

	// void sk_colorfilter_unref(sk_colorfilter_t* filter)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_colorfilter_unref (sk_colorfilter_t filter);

	#endregion

}
