using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_path_effect_t = System.IntPtr;
using sk_path_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_patheffect_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_path_effect_t sk_path_effect_create_1d_path (sk_path_t path, Single advance, Single phase, GfxPath1DPathEffectStyle style) =>
		Native.sk_path_effect_create_1d_path (path, advance, phase, style);

	internal override sk_path_effect_t sk_path_effect_create_2d_line (Single width, GfxMatrix* matrix) =>
		Native.sk_path_effect_create_2d_line (width, matrix);

	internal override sk_path_effect_t sk_path_effect_create_2d_path (GfxMatrix* matrix, sk_path_t path) =>
		Native.sk_path_effect_create_2d_path (matrix, path);

	internal override sk_path_effect_t sk_path_effect_create_compose (sk_path_effect_t outer, sk_path_effect_t inner) =>
		Native.sk_path_effect_create_compose (outer, inner);

	internal override sk_path_effect_t sk_path_effect_create_corner (Single radius) =>
		Native.sk_path_effect_create_corner (radius);

	internal override sk_path_effect_t sk_path_effect_create_dash (Single* intervals, Int32 count, Single phase) =>
		Native.sk_path_effect_create_dash (intervals, count, phase);

	internal override sk_path_effect_t sk_path_effect_create_discrete (Single segLength, Single deviation, UInt32 seedAssist) =>
		Native.sk_path_effect_create_discrete (segLength, deviation, seedAssist);

	internal override sk_path_effect_t sk_path_effect_create_sum (sk_path_effect_t first, sk_path_effect_t second) =>
		Native.sk_path_effect_create_sum (first, second);

	internal override sk_path_effect_t sk_path_effect_create_trim (Single start, Single stop, GfxTrimPathEffectMode mode) =>
		Native.sk_path_effect_create_trim (start, stop, mode);

	internal override void sk_path_effect_unref (sk_path_effect_t t) =>
		Native.sk_path_effect_unref (t);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_1d_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_1d_path (sk_path_t path, Single advance, Single phase, GfxPath1DPathEffectStyle style);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_2d_line")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_2d_line (Single width, GfxMatrix* matrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_2d_path")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_2d_path (GfxMatrix* matrix, sk_path_t path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_compose")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_compose (sk_path_effect_t outer, sk_path_effect_t inner);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_corner")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_corner (Single radius);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_dash")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_dash (Single* intervals, Int32 count, Single phase);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_discrete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_discrete (Single segLength, Single deviation, UInt32 seedAssist);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_sum")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_sum (sk_path_effect_t first, sk_path_effect_t second);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_create_trim")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_path_effect_t sk_path_effect_create_trim (Single start, Single stop, GfxTrimPathEffectMode mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_path_effect_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_path_effect_unref (sk_path_effect_t t);
	}
}
