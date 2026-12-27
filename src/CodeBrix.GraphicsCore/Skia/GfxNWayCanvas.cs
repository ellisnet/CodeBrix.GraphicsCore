using System;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A type of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> that draws to multiple canvases at the same time.</summary>
/// <remarks />
public class GfxNWayCanvas : GfxNoDrawCanvas
{
	// The native canvas has only the addresses of the canvases it draws to, so they must not be collected before this
	// one. In the order and as often as they were added, like the native list. SkiaSharp does not keep them.
	private readonly List<GfxCanvas> targets = new List<GfxCanvas> ();

	internal GfxNWayCanvas (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxNWayCanvas" /> with the specified dimensions.</summary>
	/// <param name="width">The width of the canvas.</param>
	/// <param name="height">The height of the canvas.</param>
	/// <remarks />
	public GfxNWayCanvas (int width, int height)
		: this (IntPtr.Zero, true)
	{
		Handle = SkiaApi.sk_nway_canvas_new (width, height);
	}

	/// <summary>Adds a canvas to forward drawing commands to.</summary>
	/// <param name="canvas">The canvas to add.</param>
	/// <remarks>This canvas keeps the added one, and with it its surface, from being collected. Remove it before you dispose it or its surface.</remarks>
	public void AddCanvas (GfxCanvas canvas)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		SkiaApi.sk_nway_canvas_add_canvas (Handle, canvas.Handle);
		KeepTarget (canvas);
		GC.KeepAlive (this);
	}

	/// <summary>Removes a canvas from the list of canvases receiving drawing commands.</summary>
	/// <param name="canvas">The canvas to remove.</param>
	/// <remarks />
	public void RemoveCanvas (GfxCanvas canvas)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		SkiaApi.sk_nway_canvas_remove_canvas (Handle, canvas.Handle);
		targets.Remove (canvas);
		GC.KeepAlive (canvas);
		GC.KeepAlive (this);
	}

	/// <summary>Remove all canvases.</summary>
	/// <remarks />
	public void RemoveAll ()
	{
		SkiaApi.sk_nway_canvas_remove_all (Handle);
		targets.Clear ();
		GC.KeepAlive (this);
	}

	private protected void KeepTarget (GfxCanvas canvas) =>
		targets.Add (canvas);
}
