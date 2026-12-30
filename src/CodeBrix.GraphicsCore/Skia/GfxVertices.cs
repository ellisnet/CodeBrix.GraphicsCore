using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents an immutable set of vertex data that can be used with <see cref="M:CodeBrix.GraphicsCore.Skia.GfxCanvas.DrawVertices(CodeBrix.GraphicsCore.Skia.GfxVertices,CodeBrix.GraphicsCore.Skia.GfxBlendMode,CodeBrix.GraphicsCore.Skia.GfxPaint)" />.</summary>
/// <remarks />
public unsafe class GfxVertices : GfxObject, IGfxNonVirtualReferenceCounted, IGfxSkipObjectRegistration
{
	internal GfxVertices (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	void IGfxNonVirtualReferenceCounted.ReferenceNative () => SkiaApi.sk_vertices_ref (Handle);

	void IGfxNonVirtualReferenceCounted.UnreferenceNative () => SkiaApi.sk_vertices_unref (Handle);

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, making a copy of the vertices and related data.</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="positions">The array of vertices for the mesh.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, or <see langword="null" /> when there are no positions.</returns>
	/// <remarks />
	public static GfxVertices CreateCopy (GfxVertexMode vmode, GfxPoint[] positions, GfxColor[] colors)
	{
		return CreateCopy (vmode, positions, null, colors, null);
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, making a copy of the vertices and related data.</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="positions">The array of vertices for the mesh.</param>
	/// <param name="texs">The coordinates in texture space (not UV space) for each vertex. May be <see langword="null" />.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, or <see langword="null" /> when there are no positions.</returns>
	/// <remarks />
	public static GfxVertices CreateCopy (GfxVertexMode vmode, GfxPoint[] positions, GfxPoint[] texs, GfxColor[] colors)
	{
		return CreateCopy (vmode, positions, texs, colors, null);
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, making a copy of the vertices and related data.</summary>
	/// <param name="vmode">How to interpret the array of vertices.</param>
	/// <param name="positions">The array of vertices for the mesh.</param>
	/// <param name="texs">The coordinates in texture space (not UV space) for each vertex. May be <see langword="null" />.</param>
	/// <param name="colors">The color for each vertex, to be interpolated across the triangle. May be <see langword="null" />.</param>
	/// <param name="indices">The array of indices to reference into the vertex (texture coordinates, colors) array.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxVertices" /> instance, or <see langword="null" /> when there are no positions.</returns>
	/// <remarks />
	public static GfxVertices CreateCopy (GfxVertexMode vmode, GfxPoint[] positions, GfxPoint[] texs, GfxColor[] colors, UInt16[] indices)
	{
		if (positions == null)
			throw new ArgumentNullException (nameof (positions));

		if (texs != null && positions.Length != texs.Length)
			throw new ArgumentException ("The number of texture coordinates must match the number of vertices.", nameof (texs));
		if (colors != null && positions.Length != colors.Length)
			throw new ArgumentException ("The number of colors must match the number of vertices.", nameof (colors));

		var vertexCount = positions.Length;
		var indexCount = indices?.Length ?? 0;

		fixed (GfxPoint* p = positions)
		fixed (GfxPoint* t = texs)
		fixed (GfxColor* c = colors)
		fixed (UInt16* i = indices) {
			return GetObject (SkiaApi.sk_vertices_make_copy (vmode, vertexCount, p, t, (uint*)c, indexCount, i));
		}
	}

	internal static GfxVertices GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxVertices (handle, true);
}
