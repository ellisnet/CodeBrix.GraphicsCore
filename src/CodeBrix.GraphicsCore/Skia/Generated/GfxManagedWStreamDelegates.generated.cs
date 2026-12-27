using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_wstream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_managedwstream_procs_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxManagedWStreamDelegates : IEquatable<GfxManagedWStreamDelegates> {
	// public sk_managedwstream_write_proc fWrite
	public delegate* unmanaged[Cdecl] <sk_wstream_managedstream_t, void*, void*, /* size_t */ IntPtr, Byte> fWrite;

	// public sk_managedwstream_flush_proc fFlush
	public delegate* unmanaged[Cdecl] <sk_wstream_managedstream_t, void*, void> fFlush;

	// public sk_managedwstream_bytesWritten_proc fBytesWritten
	public delegate* unmanaged[Cdecl] <sk_wstream_managedstream_t, void*, /* size_t */ IntPtr> fBytesWritten;

	// public sk_managedwstream_destroy_proc fDestroy
	public delegate* unmanaged[Cdecl] <sk_wstream_managedstream_t, void*, void> fDestroy;

	public readonly bool Equals (GfxManagedWStreamDelegates obj) =>
#pragma warning disable CS8909
		fWrite == obj.fWrite && fFlush == obj.fFlush && fBytesWritten == obj.fBytesWritten && fDestroy == obj.fDestroy;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxManagedWStreamDelegates f && Equals (f);

	public static bool operator == (GfxManagedWStreamDelegates left, GfxManagedWStreamDelegates right) =>
		left.Equals (right);

	public static bool operator != (GfxManagedWStreamDelegates left, GfxManagedWStreamDelegates right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fWrite);
		hash.Add (fFlush);
		hash.Add (fBytesWritten);
		hash.Add (fDestroy);
		return hash.ToHashCode ();
	}

}
