using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_vertices_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_vertices.h

	// sk_vertices_t* sk_vertices_make_copy(sk_vertices_vertex_mode_t vmode, int vertexCount, const sk_point_t* positions, const sk_point_t* texs, const sk_color_t* colors, int indexCount, const uint16_t* indices)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_make_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_vertices_t sk_vertices_make_copy (SKVertexMode vmode, Int32 vertexCount, SKPoint* positions, SKPoint* texs, UInt32* colors, Int32 indexCount, UInt16* indices);

	// void sk_vertices_ref(sk_vertices_t* cvertices)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_vertices_ref (sk_vertices_t cvertices);

	// void sk_vertices_unref(sk_vertices_t* cvertices)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_vertices_unref (sk_vertices_t cvertices);

	#endregion

}
