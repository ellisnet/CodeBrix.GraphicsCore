using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_runtimeeffect_child_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxRuntimeEffectChildNative : IEquatable<GfxRuntimeEffectChildNative> {
	// public const char* fName
	public /* char */ void* fName;

	// public size_t fNameLength
	public /* size_t */ IntPtr fNameLength;

	// public sk_runtimeeffect_child_type_t fType
	public GfxRuntimeEffectChildTypeNative fType;

	// public int fIndex
	public Int32 fIndex;

	public readonly bool Equals (GfxRuntimeEffectChildNative obj) =>
#pragma warning disable CS8909
		fName == obj.fName && fNameLength == obj.fNameLength && fType == obj.fType && fIndex == obj.fIndex;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxRuntimeEffectChildNative f && Equals (f);

	public static bool operator == (GfxRuntimeEffectChildNative left, GfxRuntimeEffectChildNative right) =>
		left.Equals (right);

	public static bool operator != (GfxRuntimeEffectChildNative left, GfxRuntimeEffectChildNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fName);
		hash.Add (fNameLength);
		hash.Add (fType);
		hash.Add (fIndex);
		return hash.ToHashCode ();
	}

}
