using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_imagefilter_t = System.IntPtr;
using sk_paint_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_canvas_savelayerrec_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxCanvasSaveLayerRecNative : IEquatable<GfxCanvasSaveLayerRecNative> {
	// public sk_rect_t* fBounds
	public GfxRect* fBounds;

	// public sk_paint_t* fPaint
	public sk_paint_t fPaint;

	// public sk_imagefilter_t* fBackdrop
	public sk_imagefilter_t fBackdrop;

	// public sk_canvas_savelayerrec_flags_t fFlags
	public GfxCanvasSaveLayerRecFlags fFlags;

	public readonly bool Equals (GfxCanvasSaveLayerRecNative obj) =>
#pragma warning disable CS8909
		fBounds == obj.fBounds && fPaint == obj.fPaint && fBackdrop == obj.fBackdrop && fFlags == obj.fFlags;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxCanvasSaveLayerRecNative f && Equals (f);

	public static bool operator == (GfxCanvasSaveLayerRecNative left, GfxCanvasSaveLayerRecNative right) =>
		left.Equals (right);

	public static bool operator != (GfxCanvasSaveLayerRecNative left, GfxCanvasSaveLayerRecNative right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fBounds);
		hash.Add (fPaint);
		hash.Add (fBackdrop);
		hash.Add (fFlags);
		return hash.ToHashCode ();
	}

}
