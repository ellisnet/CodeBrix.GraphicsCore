using System;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A type of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> that draws to multiple canvases at the same time.</summary>
/// <remarks />
public class GfxNWayCanvas : GfxNoDrawCanvas
{
	// The native canvas has only the addresses of the canvases it draws to. So they must not be collected before this one,
	// and when one ends it has to be taken out first. SkiaSharp does neither. In the order and as often as they were added.
	private readonly List<Target> targets = new List<Target> ();

	// The canvas object can be disposed while its native canvas lives on in a surface, a document or a picture recorder. So
	// what is kept, and asked to say when it ends, is Lifetime.
	private readonly record struct Target (GfxCanvas Canvas, IntPtr Handle, GfxObject Lifetime);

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
	/// <remarks>This canvas keeps the added one, and with it its surface, from being collected. When the added canvas ends, because it or its surface, document or picture recorder is disposed, it is removed, and drawing goes on to the others.</remarks>
	/// <exception cref="ArgumentException"><paramref name="canvas" /> is this canvas, or draws to this canvas.</exception>
	public void AddCanvas (GfxCanvas canvas)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));
		if (DrawsTo (canvas, this))
			throw new ArgumentException ("A canvas cannot draw to itself, also not through another canvas.", nameof (canvas));

		var self = NativeHandle.Live (Handle, nameof (GfxNWayCanvas));
		var target = canvas.Handle;

		// A disposed canvas gets nothing drawn, here as elsewhere.
		if (target == IntPtr.Zero)
			return;
		if (targets.Count == 0)
			RemoveStandIn ();
		SkiaApi.sk_nway_canvas_add_canvas (self, target);
		KeepTarget (canvas);
		GC.KeepAlive (canvas);
		GC.KeepAlive (this);
	}

	/// <summary>Removes a canvas from the list of canvases receiving drawing commands.</summary>
	/// <param name="canvas">The canvas to remove.</param>
	/// <remarks />
	public void RemoveCanvas (GfxCanvas canvas)
	{
		if (canvas == null)
			throw new ArgumentNullException (nameof (canvas));

		// The same native canvas can have another object by now, and the object can be disposed while the native canvas is not.
		var self = NativeHandle.Live (Handle, nameof (GfxNWayCanvas));
		var target = canvas.Handle;
		var index = targets.FindIndex (known => known.Canvas == canvas || known.Handle == target);
		if (index < 0)
			return;
		SkiaApi.sk_nway_canvas_remove_canvas (self, targets[index].Handle);
		Forget (index);
		GC.KeepAlive (canvas);
		GC.KeepAlive (this);
	}

	/// <summary>Remove all canvases.</summary>
	/// <remarks />
	public void RemoveAll ()
	{
		SkiaApi.sk_nway_canvas_remove_all (Handle);
		ForgetAll ();
		AddStandIn ();
		GC.KeepAlive (this);
	}

	private protected void KeepTarget (GfxCanvas canvas)
	{
		var lifetime = canvas.NativeLifetime;
		targets.Add (new Target (canvas, canvas.Handle, lifetime));
		lifetime.JoinNWayCanvas (this);
	}

	// Called right before the native canvases of the object are deleted.
	internal void RemoveTargetsOf (GfxObject lifetime)
	{
		for (var index = targets.Count - 1; index >= 0; index--) {
			if (targets[index].Lifetime != lifetime)
				continue;
			SkiaApi.sk_nway_canvas_remove_canvas (Handle, targets[index].Handle);
			Forget (index);
		}
		GC.KeepAlive (this);
	}

	internal override void ForgetTargets () =>
		ForgetAll ();

	// A canvas whose native code draws to the first of its canvases without looking whether there is one gets another one
	// while it has none.
	private protected virtual void AddStandIn ()
	{
	}

	private protected virtual void RemoveStandIn ()
	{
	}

	private void Forget (int index)
	{
		var lifetime = targets[index].Lifetime;
		targets.RemoveAt (index);
		if (!targets.Exists (other => other.Lifetime == lifetime))
			lifetime.LeaveNWayCanvas (this);
		if (targets.Count == 0)
			AddStandIn ();
	}

	private void ForgetAll ()
	{
		foreach (var target in targets)
			target.Lifetime.LeaveNWayCanvas (this);
		targets.Clear ();
	}

	private static bool DrawsTo (GfxCanvas canvas, GfxNWayCanvas searched) =>
		canvas == searched || canvas is GfxNWayCanvas several && several.targets.Exists (target => DrawsTo (target.Canvas, searched));
}
