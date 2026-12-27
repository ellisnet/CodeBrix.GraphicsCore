using System;
using sk_vertices_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_vertices_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_vertices_t sk_vertices_make_copy (GfxVertexMode vmode, Int32 vertexCount, GfxPoint* positions, GfxPoint* texs, UInt32* colors, Int32 indexCount, UInt16* indices) =>
		throw NativeBackend.NotSupported (nameof (sk_vertices_make_copy));

	internal virtual void sk_vertices_ref (sk_vertices_t cvertices) =>
		throw NativeBackend.NotSupported (nameof (sk_vertices_ref));

	internal virtual void sk_vertices_unref (sk_vertices_t cvertices) =>
		throw NativeBackend.NotSupported (nameof (sk_vertices_unref));
}
