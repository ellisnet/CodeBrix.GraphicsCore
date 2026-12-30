using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A canvas that captures all drawing commands, and rather than draw the actual content, it increments the alpha channel of each pixel every time it would have been touched by a draw call.</summary>
/// <remarks>This is useful for detecting overdraw.</remarks>
public class GfxOverdrawCanvas : GfxNWayCanvas
{
	// Skia's overdraw canvas draws to the first of its canvases without looking whether there is one, which ends the
	// process. While it has none it draws to this one.
	private GfxNoDrawCanvas standIn;

	internal GfxOverdrawCanvas (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxOverdrawCanvas" /> that wraps the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <remarks>This canvas keeps the other one, and with it its surface, from being collected. When the other canvas ends, because it or its surface, document or picture recorder is disposed, this one draws nothing any more.</remarks>
	public GfxOverdrawCanvas (GfxCanvas canvas)
		: this (IntPtr.Zero, true)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		Handle = SkiaApi.sk_overdraw_canvas_new (canvas.Handle);
		KeepTarget (canvas);
	}

	internal override void ForgetTargets ()
	{
		base.ForgetTargets ();
		standIn?.Dispose ();
	}

	private protected override void AddStandIn ()
	{
		if (Handle == IntPtr.Zero)
			return;
		RemoveStandIn ();
		standIn = new GfxNoDrawCanvas (1, 1);
		SkiaApi.sk_nway_canvas_add_canvas (Handle, standIn.Handle);
	}

	private protected override void RemoveStandIn ()
	{
		if (standIn == null)
			return;
		SkiaApi.sk_nway_canvas_remove_canvas (Handle, standIn.Handle);
		standIn.Dispose ();
		standIn = null;
	}
}
