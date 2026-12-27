using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_manageddrawable_t = System.IntPtr;
using sk_picture_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_manageddrawable_procs_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxManagedDrawableDelegates : IEquatable<GfxManagedDrawableDelegates> {
	// public sk_manageddrawable_draw_proc fDraw
	public delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, sk_canvas_t, void> fDraw;

	// public sk_manageddrawable_getBounds_proc fGetBounds
	public delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, GfxRect*, void> fGetBounds;

	// public sk_manageddrawable_approximateBytesUsed_proc fApproximateBytesUsed
	public delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, /* size_t */ IntPtr> fApproximateBytesUsed;

	// public sk_manageddrawable_makePictureSnapshot_proc fMakePictureSnapshot
	public delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, sk_picture_t> fMakePictureSnapshot;

	// public sk_manageddrawable_destroy_proc fDestroy
	public delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, void> fDestroy;

	public readonly bool Equals (GfxManagedDrawableDelegates obj) =>
#pragma warning disable CS8909
		fDraw == obj.fDraw && fGetBounds == obj.fGetBounds && fApproximateBytesUsed == obj.fApproximateBytesUsed && fMakePictureSnapshot == obj.fMakePictureSnapshot && fDestroy == obj.fDestroy;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxManagedDrawableDelegates f && Equals (f);

	public static bool operator == (GfxManagedDrawableDelegates left, GfxManagedDrawableDelegates right) =>
		left.Equals (right);

	public static bool operator != (GfxManagedDrawableDelegates left, GfxManagedDrawableDelegates right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fDraw);
		hash.Add (fGetBounds);
		hash.Add (fApproximateBytesUsed);
		hash.Add (fMakePictureSnapshot);
		hash.Add (fDestroy);
		return hash.ToHashCode ();
	}

}
