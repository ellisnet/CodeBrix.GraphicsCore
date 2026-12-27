using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_vertices_vertex_mode_t
/// <summary>Various mode with which to interpret triangles when invoking <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawVertices(CodeBrix.GraphicsCore.Skia.GfxVertexMode,CodeBrix.GraphicsCore.Skia.GfxPoint[],CodeBrix.GraphicsCore.Skia.GfxColor[],CodeBrix.GraphicsCore.Skia.GfxPaint)" />.</summary>
/// <remarks />
public enum GfxVertexMode {
	// TRIANGLES_SK_VERTICES_VERTEX_MODE = 0
	/// <summary>The vertices are a triangle list.</summary>
	Triangles = 0,
	// TRIANGLE_STRIP_SK_VERTICES_VERTEX_MODE = 1
	/// <summary>The vertices are a triangle strip.</summary>
	TriangleStrip = 1,
	// TRIANGLE_FAN_SK_VERTICES_VERTEX_MODE = 2
	/// <summary>The vertices are a triangle fan.</summary>
	TriangleFan = 2,
}
