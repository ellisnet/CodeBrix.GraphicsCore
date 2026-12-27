using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_vertices_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_vertices.h

	// sk_vertices_t* sk_vertices_make_copy(sk_vertices_vertex_mode_t vmode, int vertexCount, const sk_point_t* positions, const sk_point_t* texs, const sk_color_t* colors, int indexCount, const uint16_t* indices)
	internal static sk_vertices_t sk_vertices_make_copy (GfxVertexMode vmode, Int32 vertexCount, GfxPoint* positions, GfxPoint* texs, UInt32* colors, Int32 indexCount, UInt16* indices) =>
		Backend.sk_vertices_make_copy (vmode, vertexCount, positions, texs, colors, indexCount, indices);

	// void sk_vertices_ref(sk_vertices_t* cvertices)
	internal static void sk_vertices_ref (sk_vertices_t cvertices) =>
		Backend.sk_vertices_ref (cvertices);

	// void sk_vertices_unref(sk_vertices_t* cvertices)
	internal static void sk_vertices_unref (sk_vertices_t cvertices) =>
		Backend.sk_vertices_unref (cvertices);

	#endregion

}
