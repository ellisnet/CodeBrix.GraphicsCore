using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A type of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> that provides a base type for canvases that do not need to rasterize.</summary>
/// <remarks>These canvases are not backed by any device/pixels and they use conservative clipping (clipping calls only use rectangles).</remarks>
public class GfxNoDrawCanvas : GfxCanvas
{
	internal GfxNoDrawCanvas (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxNoDrawCanvas" /> with the specified dimensions.</summary>
	/// <param name="width">The width of the canvas.</param>
	/// <param name="height">The height of the canvas.</param>
	/// <remarks />
	public GfxNoDrawCanvas (int width, int height)
		: this (IntPtr.Zero, true)
	{
		Handle = SkiaApi.sk_nodraw_canvas_new (width, height);
	}
}
