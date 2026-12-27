using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_colorfilter_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_colorfilter_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_colorfilter_t sk_colorfilter_new_color_matrix (Single* array) =>
		Native.sk_colorfilter_new_color_matrix (array);

	internal override sk_colorfilter_t sk_colorfilter_new_compose (sk_colorfilter_t outer, sk_colorfilter_t inner) =>
		Native.sk_colorfilter_new_compose (outer, inner);

	internal override sk_colorfilter_t sk_colorfilter_new_high_contrast (GfxHighContrastConfig* config) =>
		Native.sk_colorfilter_new_high_contrast (config);

	internal override sk_colorfilter_t sk_colorfilter_new_hsla_matrix (Single* array) =>
		Native.sk_colorfilter_new_hsla_matrix (array);

	internal override sk_colorfilter_t sk_colorfilter_new_lerp (Single weight, sk_colorfilter_t filter0, sk_colorfilter_t filter1) =>
		Native.sk_colorfilter_new_lerp (weight, filter0, filter1);

	internal override sk_colorfilter_t sk_colorfilter_new_lighting (UInt32 mul, UInt32 add) =>
		Native.sk_colorfilter_new_lighting (mul, add);

	internal override sk_colorfilter_t sk_colorfilter_new_linear_to_srgb_gamma () =>
		Native.sk_colorfilter_new_linear_to_srgb_gamma ();

	internal override sk_colorfilter_t sk_colorfilter_new_luma_color () =>
		Native.sk_colorfilter_new_luma_color ();

	internal override sk_colorfilter_t sk_colorfilter_new_mode (UInt32 c, GfxBlendMode mode) =>
		Native.sk_colorfilter_new_mode (c, mode);

	internal override sk_colorfilter_t sk_colorfilter_new_overdraw (UInt32* colors) =>
		Native.sk_colorfilter_new_overdraw (colors);

	internal override sk_colorfilter_t sk_colorfilter_new_srgb_to_linear_gamma () =>
		Native.sk_colorfilter_new_srgb_to_linear_gamma ();

	internal override sk_colorfilter_t sk_colorfilter_new_table (Byte* table) =>
		Native.sk_colorfilter_new_table (table);

	internal override sk_colorfilter_t sk_colorfilter_new_table_argb (Byte* tableA, Byte* tableR, Byte* tableG, Byte* tableB) =>
		Native.sk_colorfilter_new_table_argb (tableA, tableR, tableG, tableB);

	internal override void sk_colorfilter_unref (sk_colorfilter_t filter) =>
		Native.sk_colorfilter_unref (filter);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_color_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_color_matrix (Single* array);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_compose")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_compose (sk_colorfilter_t outer, sk_colorfilter_t inner);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_high_contrast")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_high_contrast (GfxHighContrastConfig* config);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_hsla_matrix")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_hsla_matrix (Single* array);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_lerp")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_lerp (Single weight, sk_colorfilter_t filter0, sk_colorfilter_t filter1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_lighting")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_lighting (UInt32 mul, UInt32 add);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_linear_to_srgb_gamma")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_linear_to_srgb_gamma ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_luma_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_luma_color ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_mode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_mode (UInt32 c, GfxBlendMode mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_overdraw")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_overdraw (UInt32* colors);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_srgb_to_linear_gamma")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_srgb_to_linear_gamma ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_table")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_table (Byte* table);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_new_table_argb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorfilter_t sk_colorfilter_new_table_argb (Byte* tableA, Byte* tableR, Byte* tableG, Byte* tableB);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorfilter_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorfilter_unref (sk_colorfilter_t filter);
	}
}
