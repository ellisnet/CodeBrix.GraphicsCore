using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_flattenable_t = System.IntPtr;
using sk_mesh_index_buffer_t = System.IntPtr;
using sk_mesh_vertex_buffer_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_mesh_make_indexed_args_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxMeshMakeIndexedArgsNative : IEquatable<GfxMeshMakeIndexedArgsNative> {
	// public sk_mesh_mode_t fMode
	public GfxMeshMode fMode;

	// public sk_mesh_vertex_buffer_t* fVB
	public sk_mesh_vertex_buffer_t fVB;

	// public size_t fVCount
	public /* size_t */ IntPtr fVCount;

	// public size_t fVOffset
	public /* size_t */ IntPtr fVOffset;

	// public sk_mesh_index_buffer_t* fIB
	public sk_mesh_index_buffer_t fIB;

	// public size_t fICount
	public /* size_t */ IntPtr fICount;

	// public size_t fIOffset
	public /* size_t */ IntPtr fIOffset;

	// public const void* fUniformData
	public void* fUniformData;

	// public size_t fUniformSize
	public /* size_t */ IntPtr fUniformSize;

	// public sk_flattenable_t** fChildren
	public sk_flattenable_t* fChildren;

	// public size_t fChildCount
	public /* size_t */ IntPtr fChildCount;

	// public sk_rect_t fBounds
	public GfxRect fBounds;

	public readonly bool Equals (GfxMeshMakeIndexedArgsNative obj) =>
#pragma warning disable CS8909
		fMode == obj.fMode && fVB == obj.fVB && fVCount == obj.fVCount && fVOffset == obj.fVOffset && fIB == obj.fIB && fICount == obj.fICount && fIOffset == obj.fIOffset && fUniformData == obj.fUniformData && fUniformSize == obj.fUniformSize && fChildren == obj.fChildren && fChildCount == obj.fChildCount && fBounds == obj.fBounds;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxMeshMakeIndexedArgsNative f && Equals (f);

	public static bool operator == (GfxMeshMakeIndexedArgsNative left, GfxMeshMakeIndexedArgsNative right) =>
		left.Equals (right);

	public static bool operator != (GfxMeshMakeIndexedArgsNative left, GfxMeshMakeIndexedArgsNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fMode);
		hash.Add (fVB);
		hash.Add (fVCount);
		hash.Add (fVOffset);
		hash.Add (fIB);
		hash.Add (fICount);
		hash.Add (fIOffset);
		hash.Add (fUniformData);
		hash.Add (fUniformSize);
		hash.Add (fChildren);
		hash.Add (fChildCount);
		hash.Add (fBounds);
		return hash.ToHashCode ();
	}

}
