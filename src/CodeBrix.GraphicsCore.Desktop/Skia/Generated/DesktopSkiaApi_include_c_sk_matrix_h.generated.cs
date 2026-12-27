using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_matrix_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_matrix_concat (GfxMatrix* result, GfxMatrix* first, GfxMatrix* second) =>
		Native.sk_matrix_concat (result, first, second);

	internal override void sk_matrix_map_points (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		Native.sk_matrix_map_points (matrix, dst, src, count);

	internal override Single sk_matrix_map_radius (GfxMatrix* matrix, Single radius) =>
		Native.sk_matrix_map_radius (matrix, radius);

	internal override void sk_matrix_map_rect (GfxMatrix* matrix, GfxRect* dest, GfxRect* source) =>
		Native.sk_matrix_map_rect (matrix, dest, source);

	internal override void sk_matrix_map_vector (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		Native.sk_matrix_map_vector (matrix, x, y, result);

	internal override void sk_matrix_map_vectors (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		Native.sk_matrix_map_vectors (matrix, dst, src, count);

	internal override void sk_matrix_map_xy (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		Native.sk_matrix_map_xy (matrix, x, y, result);

	internal override void sk_matrix_post_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		Native.sk_matrix_post_concat (result, matrix);

	internal override void sk_matrix_pre_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		Native.sk_matrix_pre_concat (result, matrix);

	internal override bool sk_matrix_try_invert (GfxMatrix* matrix, GfxMatrix* result) =>
		Native.sk_matrix_try_invert (matrix, result);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_concat")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_concat (GfxMatrix* result, GfxMatrix* first, GfxMatrix* second);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_points")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_map_points (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_radius")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_matrix_map_radius (GfxMatrix* matrix, Single radius);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_map_rect (GfxMatrix* matrix, GfxRect* dest, GfxRect* source);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_vector")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_map_vector (GfxMatrix* matrix, Single x, Single y, GfxPoint* result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_vectors")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_map_vectors (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_xy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_map_xy (GfxMatrix* matrix, Single x, Single y, GfxPoint* result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_post_concat")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_post_concat (GfxMatrix* result, GfxMatrix* matrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_pre_concat")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_matrix_pre_concat (GfxMatrix* result, GfxMatrix* matrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_try_invert")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_matrix_try_invert (GfxMatrix* matrix, GfxMatrix* result);
	}
}
