using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_stream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_managedstream_procs_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxManagedStreamDelegates : IEquatable<GfxManagedStreamDelegates> {
	// public sk_managedstream_read_proc fRead
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, void*, /* size_t */ IntPtr, /* size_t */ IntPtr> fRead;

	// public sk_managedstream_peek_proc fPeek
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, void*, /* size_t */ IntPtr, /* size_t */ IntPtr> fPeek;

	// public sk_managedstream_isAtEnd_proc fIsAtEnd
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, Byte> fIsAtEnd;

	// public sk_managedstream_hasPosition_proc fHasPosition
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, Byte> fHasPosition;

	// public sk_managedstream_hasLength_proc fHasLength
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, Byte> fHasLength;

	// public sk_managedstream_rewind_proc fRewind
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, Byte> fRewind;

	// public sk_managedstream_getPosition_proc fGetPosition
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, /* size_t */ IntPtr> fGetPosition;

	// public sk_managedstream_seek_proc fSeek
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, /* size_t */ IntPtr, Byte> fSeek;

	// public sk_managedstream_move_proc fMove
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, Int32, Byte> fMove;

	// public sk_managedstream_getLength_proc fGetLength
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, /* size_t */ IntPtr> fGetLength;

	// public sk_managedstream_duplicate_proc fDuplicate
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, sk_stream_managedstream_t> fDuplicate;

	// public sk_managedstream_fork_proc fFork
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, sk_stream_managedstream_t> fFork;

	// public sk_managedstream_destroy_proc fDestroy
	public delegate* unmanaged[Cdecl] <sk_stream_managedstream_t, void*, void> fDestroy;

	public readonly bool Equals (GfxManagedStreamDelegates obj) =>
#pragma warning disable CS8909
		fRead == obj.fRead && fPeek == obj.fPeek && fIsAtEnd == obj.fIsAtEnd && fHasPosition == obj.fHasPosition && fHasLength == obj.fHasLength && fRewind == obj.fRewind && fGetPosition == obj.fGetPosition && fSeek == obj.fSeek && fMove == obj.fMove && fGetLength == obj.fGetLength && fDuplicate == obj.fDuplicate && fFork == obj.fFork && fDestroy == obj.fDestroy;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxManagedStreamDelegates f && Equals (f);

	public static bool operator == (GfxManagedStreamDelegates left, GfxManagedStreamDelegates right) =>
		left.Equals (right);

	public static bool operator != (GfxManagedStreamDelegates left, GfxManagedStreamDelegates right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fRead);
		hash.Add (fPeek);
		hash.Add (fIsAtEnd);
		hash.Add (fHasPosition);
		hash.Add (fHasLength);
		hash.Add (fRewind);
		hash.Add (fGetPosition);
		hash.Add (fSeek);
		hash.Add (fMove);
		hash.Add (fGetLength);
		hash.Add (fDuplicate);
		hash.Add (fFork);
		hash.Add (fDestroy);
		return hash.ToHashCode ();
	}

}
