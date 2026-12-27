using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_codec_options_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxCodecOptionsInternal : IEquatable<GfxCodecOptionsInternal> {
	// public sk_codec_zero_initialized_t fZeroInitialized
	public GfxZeroInitialized fZeroInitialized;

	// public sk_irect_t* fSubset
	public GfxRectI* fSubset;

	// public int fFrameIndex
	public Int32 fFrameIndex;

	// public int fPriorFrame
	public Int32 fPriorFrame;

	// public size_t fMaxDecodeMemory
	public /* size_t */ IntPtr fMaxDecodeMemory;

	public readonly bool Equals (GfxCodecOptionsInternal obj) =>
#pragma warning disable CS8909
		fZeroInitialized == obj.fZeroInitialized && fSubset == obj.fSubset && fFrameIndex == obj.fFrameIndex && fPriorFrame == obj.fPriorFrame && fMaxDecodeMemory == obj.fMaxDecodeMemory;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxCodecOptionsInternal f && Equals (f);

	public static bool operator == (GfxCodecOptionsInternal left, GfxCodecOptionsInternal right) =>
		left.Equals (right);

	public static bool operator != (GfxCodecOptionsInternal left, GfxCodecOptionsInternal right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fZeroInitialized);
		hash.Add (fSubset);
		hash.Add (fFrameIndex);
		hash.Add (fPriorFrame);
		hash.Add (fMaxDecodeMemory);
		return hash.ToHashCode ();
	}

}
