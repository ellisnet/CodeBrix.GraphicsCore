using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_matrix.h

	// void sk_matrix_concat(sk_matrix_t* result, sk_matrix_t* first, sk_matrix_t* second)
	internal static void sk_matrix_concat (GfxMatrix* result, GfxMatrix* first, GfxMatrix* second) =>
		Backend.sk_matrix_concat (result, first, second);

	// void sk_matrix_map_points(sk_matrix_t* matrix, sk_point_t* dst, sk_point_t* src, int count)
	internal static void sk_matrix_map_points (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		Backend.sk_matrix_map_points (matrix, dst, src, count);

	// float sk_matrix_map_radius(sk_matrix_t* matrix, float radius)
	internal static Single sk_matrix_map_radius (GfxMatrix* matrix, Single radius) =>
		Backend.sk_matrix_map_radius (matrix, radius);

	// void sk_matrix_map_rect(sk_matrix_t* matrix, sk_rect_t* dest, sk_rect_t* source)
	internal static void sk_matrix_map_rect (GfxMatrix* matrix, GfxRect* dest, GfxRect* source) =>
		Backend.sk_matrix_map_rect (matrix, dest, source);

	// void sk_matrix_map_vector(sk_matrix_t* matrix, float x, float y, sk_point_t* result)
	internal static void sk_matrix_map_vector (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		Backend.sk_matrix_map_vector (matrix, x, y, result);

	// void sk_matrix_map_vectors(sk_matrix_t* matrix, sk_point_t* dst, sk_point_t* src, int count)
	internal static void sk_matrix_map_vectors (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, Int32 count) =>
		Backend.sk_matrix_map_vectors (matrix, dst, src, count);

	// void sk_matrix_map_xy(sk_matrix_t* matrix, float x, float y, sk_point_t* result)
	internal static void sk_matrix_map_xy (GfxMatrix* matrix, Single x, Single y, GfxPoint* result) =>
		Backend.sk_matrix_map_xy (matrix, x, y, result);

	// void sk_matrix_post_concat(sk_matrix_t* result, sk_matrix_t* matrix)
	internal static void sk_matrix_post_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		Backend.sk_matrix_post_concat (result, matrix);

	// void sk_matrix_pre_concat(sk_matrix_t* result, sk_matrix_t* matrix)
	internal static void sk_matrix_pre_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		Backend.sk_matrix_pre_concat (result, matrix);

	// bool sk_matrix_try_invert(sk_matrix_t* matrix, sk_matrix_t* result)
	internal static bool sk_matrix_try_invert (GfxMatrix* matrix, GfxMatrix* result) =>
		Backend.sk_matrix_try_invert (matrix, result);

	#endregion

}
