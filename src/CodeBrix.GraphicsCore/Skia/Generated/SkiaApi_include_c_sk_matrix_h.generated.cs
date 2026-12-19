using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_matrix.h

	// void sk_matrix_concat(sk_matrix_t* result, sk_matrix_t* first, sk_matrix_t* second)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_concat")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_concat (SKMatrix* result, SKMatrix* first, SKMatrix* second);

	// void sk_matrix_map_points(sk_matrix_t* matrix, sk_point_t* dst, sk_point_t* src, int count)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_points")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_map_points (SKMatrix* matrix, SKPoint* dst, SKPoint* src, Int32 count);

	// float sk_matrix_map_radius(sk_matrix_t* matrix, float radius)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_radius")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Single sk_matrix_map_radius (SKMatrix* matrix, Single radius);

	// void sk_matrix_map_rect(sk_matrix_t* matrix, sk_rect_t* dest, sk_rect_t* source)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_rect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_map_rect (SKMatrix* matrix, SKRect* dest, SKRect* source);

	// void sk_matrix_map_vector(sk_matrix_t* matrix, float x, float y, sk_point_t* result)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_vector")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_map_vector (SKMatrix* matrix, Single x, Single y, SKPoint* result);

	// void sk_matrix_map_vectors(sk_matrix_t* matrix, sk_point_t* dst, sk_point_t* src, int count)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_vectors")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_map_vectors (SKMatrix* matrix, SKPoint* dst, SKPoint* src, Int32 count);

	// void sk_matrix_map_xy(sk_matrix_t* matrix, float x, float y, sk_point_t* result)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_map_xy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_map_xy (SKMatrix* matrix, Single x, Single y, SKPoint* result);

	// void sk_matrix_post_concat(sk_matrix_t* result, sk_matrix_t* matrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_post_concat")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_post_concat (SKMatrix* result, SKMatrix* matrix);

	// void sk_matrix_pre_concat(sk_matrix_t* result, sk_matrix_t* matrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_pre_concat")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_matrix_pre_concat (SKMatrix* result, SKMatrix* matrix);

	// bool sk_matrix_try_invert(sk_matrix_t* matrix, sk_matrix_t* result)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_matrix_try_invert")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_matrix_try_invert (SKMatrix* matrix, SKMatrix* result);

	#endregion

}
