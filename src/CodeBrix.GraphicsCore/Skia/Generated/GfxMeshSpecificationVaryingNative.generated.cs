using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_meshspecification_varying_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxMeshSpecificationVaryingNative : IEquatable<GfxMeshSpecificationVaryingNative> {
	// public sk_meshspecification_varying_type_t fType
	public GfxMeshSpecificationVaryingType fType;

	// public const char* fName
	public /* char */ void* fName;

	public readonly bool Equals (GfxMeshSpecificationVaryingNative obj) =>
#pragma warning disable CS8909
		fType == obj.fType && fName == obj.fName;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxMeshSpecificationVaryingNative f && Equals (f);

	public static bool operator == (GfxMeshSpecificationVaryingNative left, GfxMeshSpecificationVaryingNative right) =>
		left.Equals (right);

	public static bool operator != (GfxMeshSpecificationVaryingNative left, GfxMeshSpecificationVaryingNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fType);
		hash.Add (fName);
		return hash.ToHashCode ();
	}

}
