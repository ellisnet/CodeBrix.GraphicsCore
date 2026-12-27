using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A canvas that captures all drawing commands, and rather than draw the actual content, it increments the alpha channel of each pixel every time it would have been touched by a draw call.</summary>
/// <remarks>This is useful for detecting overdraw.</remarks>
public class GfxOverdrawCanvas : GfxNWayCanvas
{
	internal GfxOverdrawCanvas (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxOverdrawCanvas" /> that wraps the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <remarks>This canvas keeps the other one, and with it its surface, from being collected.</remarks>
	public GfxOverdrawCanvas (GfxCanvas canvas)
		: this (IntPtr.Zero, true)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		Handle = SkiaApi.sk_overdraw_canvas_new (canvas.Handle);
		KeepTarget (canvas);
	}
}
