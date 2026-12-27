using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_pixmap_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_webpencoder_frame_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxWebpEncoderFrameNative : IEquatable<GfxWebpEncoderFrameNative> {
	// public const sk_pixmap_t* pixmap
	public sk_pixmap_t pixmap;

	// public int duration
	public Int32 duration;

	public readonly bool Equals (GfxWebpEncoderFrameNative obj) =>
#pragma warning disable CS8909
		pixmap == obj.pixmap && duration == obj.duration;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxWebpEncoderFrameNative f && Equals (f);

	public static bool operator == (GfxWebpEncoderFrameNative left, GfxWebpEncoderFrameNative right) =>
		left.Equals (right);

	public static bool operator != (GfxWebpEncoderFrameNative left, GfxWebpEncoderFrameNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (pixmap);
		hash.Add (duration);
		return hash.ToHashCode ();
	}

}
