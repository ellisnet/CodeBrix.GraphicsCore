using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_vertices_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_vertices_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_vertices_t sk_vertices_make_copy (GfxVertexMode vmode, Int32 vertexCount, GfxPoint* positions, GfxPoint* texs, UInt32* colors, Int32 indexCount, UInt16* indices) =>
		Native.sk_vertices_make_copy (vmode, vertexCount, positions, texs, colors, indexCount, indices);

	internal override void sk_vertices_ref (sk_vertices_t cvertices) =>
		Native.sk_vertices_ref (cvertices);

	internal override void sk_vertices_unref (sk_vertices_t cvertices) =>
		Native.sk_vertices_unref (cvertices);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_make_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_vertices_t sk_vertices_make_copy (GfxVertexMode vmode, Int32 vertexCount, GfxPoint* positions, GfxPoint* texs, UInt32* colors, Int32 indexCount, UInt16* indices);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_vertices_ref (sk_vertices_t cvertices);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_vertices_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_vertices_unref (sk_vertices_t cvertices);
	}
}
