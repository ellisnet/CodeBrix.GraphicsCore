using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorspace_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_imageinfo_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxImageInfoNative : IEquatable<GfxImageInfoNative> {
	// public sk_colorspace_t* colorspace
	public sk_colorspace_t colorspace;

	// public int32_t width
	public Int32 width;

	// public int32_t height
	public Int32 height;

	// public sk_colortype_t colorType
	public GfxColorTypeNative colorType;

	// public sk_alphatype_t alphaType
	public GfxAlphaType alphaType;

	public readonly bool Equals (GfxImageInfoNative obj) =>
#pragma warning disable CS8909
		colorspace == obj.colorspace && width == obj.width && height == obj.height && colorType == obj.colorType && alphaType == obj.alphaType;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxImageInfoNative f && Equals (f);

	public static bool operator == (GfxImageInfoNative left, GfxImageInfoNative right) =>
		left.Equals (right);

	public static bool operator != (GfxImageInfoNative left, GfxImageInfoNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (colorspace);
		hash.Add (width);
		hash.Add (height);
		hash.Add (colorType);
		hash.Add (alphaType);
		return hash.ToHashCode ();
	}

}
