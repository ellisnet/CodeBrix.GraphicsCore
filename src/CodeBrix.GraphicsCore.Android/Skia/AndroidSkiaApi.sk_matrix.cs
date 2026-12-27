using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_matrix_concat (GfxMatrix* result, GfxMatrix* first, GfxMatrix* second) =>
		*(S.SKMatrix*)result = S.SKMatrix.Concat (*(S.SKMatrix*)first, *(S.SKMatrix*)second);

	internal override void sk_matrix_pre_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		*(S.SKMatrix*)result = ((S.SKMatrix*)result)->PreConcat (*(S.SKMatrix*)matrix);

	internal override void sk_matrix_post_concat (GfxMatrix* result, GfxMatrix* matrix) =>
		*(S.SKMatrix*)result = ((S.SKMatrix*)result)->PostConcat (*(S.SKMatrix*)matrix);

	internal override bool sk_matrix_try_invert (GfxMatrix* matrix, GfxMatrix* result)
	{
		if (result == null) return ((S.SKMatrix*)matrix)->IsInvertible;
		return ((S.SKMatrix*)matrix)->TryInvert (out *(S.SKMatrix*)result);
	}

	internal override void sk_matrix_map_points (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, int count) =>
		((S.SKMatrix*)matrix)->MapPoints (new Span<S.SKPoint> (dst, count), new ReadOnlySpan<S.SKPoint> (src, count));

	internal override void sk_matrix_map_vectors (GfxMatrix* matrix, GfxPoint* dst, GfxPoint* src, int count) =>
		((S.SKMatrix*)matrix)->MapVectors (new Span<S.SKPoint> (dst, count), new ReadOnlySpan<S.SKPoint> (src, count));

	internal override void sk_matrix_map_xy (GfxMatrix* matrix, float x, float y, GfxPoint* result) =>
		*(S.SKPoint*)result = ((S.SKMatrix*)matrix)->MapPoint (x, y);

	internal override void sk_matrix_map_vector (GfxMatrix* matrix, float x, float y, GfxPoint* result) =>
		*(S.SKPoint*)result = ((S.SKMatrix*)matrix)->MapVector (x, y);

	internal override void sk_matrix_map_rect (GfxMatrix* matrix, GfxRect* dest, GfxRect* source) =>
		*(S.SKRect*)dest = ((S.SKMatrix*)matrix)->MapRect (*(S.SKRect*)source);

	internal override float sk_matrix_map_radius (GfxMatrix* matrix, float radius) =>
		((S.SKMatrix*)matrix)->MapRadius (radius);
}
