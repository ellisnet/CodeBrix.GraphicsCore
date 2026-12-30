using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_vertices_make_copy (GfxVertexMode vmode, int vertexCount, GfxPoint* positions, GfxPoint* texs, uint* colors, int indexCount, ushort* indices) =>
		HandleTable.Own (S.SKVertices.CreateCopy ((S.SKVertexMode)vmode, Items<S.SKPoint> (positions, vertexCount), Array<S.SKPoint> (texs, vertexCount),
			Array<S.SKColor> (colors, vertexCount), Array<ushort> (indices, indexCount)));

	internal override void sk_vertices_ref (IntPtr cvertices) =>
		HandleTable.AddReference (cvertices);

	internal override void sk_vertices_unref (IntPtr cvertices) =>
		HandleTable.Release (cvertices);
}
