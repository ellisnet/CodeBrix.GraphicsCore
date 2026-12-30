using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>The picture recorder is used to record drawing operations made to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> and stored in a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />.</summary>
/// <remarks />
public unsafe class GfxPictureRecorder : GfxObject, IGfxSkipObjectRegistration
{
	// The native recorder gives its commands to the picture and forgets them, but its canvas goes on adding to them: to a
	// finished picture, or, when that is gone, to freed memory. And it cannot end a recording without commands to give away.
	// So after each recording an empty one is begun and ended, whose commands stay with the recorder. What is drawn to the
	// canvas between two recordings goes there and is thrown away. SkiaSharp does not do that.
	private bool isRecording;
	private bool hasOwnCommands;
	private GfxRect cullRect;
	internal GfxPictureRecorder (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder" />.</summary>
	/// <remarks />
	public GfxPictureRecorder ()
		: this (SkiaApi.sk_picture_recorder_new (), true)
	{
		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to create a new GfxPictureRecorder instance.");
		}
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_picture_recorder_delete (Handle);

	/// <summary>Start the recording process and return the recording canvas.</summary>
	/// <param name="cullRect">The culling rectangle for the new picture.</param>
	/// <returns>Returns the current recording canvas. The same can be retrieved using <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.RecordingCanvas" />.</returns>
	/// <remarks />
	public GfxCanvas BeginRecording (GfxRect cullRect)
	{
		Begin (cullRect);
		var result = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_picture_recorder_begin_recording (Handle, &cullRect), false), this);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Start the recording process with optional R-Tree bounding box hierarchy and return the recording canvas.</summary>
	/// <param name="cullRect">The culling rectangle for the new picture.</param>
	/// <param name="useRTree">Whether to use an R-Tree for spatial indexing to optimize playback.</param>
	/// <returns>Returns the current recording canvas. The same can be retrieved using <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.RecordingCanvas" />.</returns>
	/// <remarks>Using an R-Tree can improve playback performance when drawing pictures that contain many primitives, as it allows skipping draw operations that don't intersect with the current clip.</remarks>
	public GfxCanvas BeginRecording (GfxRect cullRect, bool useRTree)
	{
		// no R-Tree is being used, so use the default path
		if (!useRTree) {
			return BeginRecording (cullRect);
		}

		Begin (cullRect);

		// an R-Tree was requested, so create the R-Tree BBH factory
		var rtreeHandle = IntPtr.Zero;
		try {
			rtreeHandle = SkiaApi.sk_rtree_factory_new ();
			var result = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_picture_recorder_begin_recording_with_bbh_factory (Handle, &cullRect, rtreeHandle), false), this);
			GC.KeepAlive (this);
			return result;
		} finally {
			if (rtreeHandle != IntPtr.Zero) {
				SkiaApi.sk_rtree_factory_delete (rtreeHandle);
			}
		}
	}

	private void Begin (GfxRect rect)
	{
		if (!isRecording && hasOwnCommands)
			DropRecording ();
		isRecording = true;
		cullRect = rect;
	}

	// The picture or drawable is with the application now, and the canvas gets commands that belong to the recorder.
	private void End ()
	{
		var rect = cullRect;
		SkiaApi.sk_picture_recorder_begin_recording (Handle, &rect);
		DropRecording ();
		isRecording = false;
		hasOwnCommands = true;
	}

	// The commands stay with the recorder when there are none, and go away with the picture when there are some.
	private void DropRecording () =>
		SkiaApi.sk_picture_unref (SkiaApi.sk_picture_recorder_end_recording (Handle));

	// Nothing is being recorded, so there is nothing to give.
	private void RequireRecording ()
	{
		if (isRecording)
			return;
		var rect = cullRect;
		Begin (rect);
		SkiaApi.sk_picture_recorder_begin_recording (Handle, &rect);
	}

	/// <summary>Signal that the caller is done recording.</summary>
	/// <returns>Returns the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" /> containing the recorded content. It is empty when nothing is being recorded.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// This invalidates the canvas returned by
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.BeginRecording%2A> and
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.RecordingCanvas>.
	/// ]]></format></remarks>
	public GfxPicture EndRecording ()
	{
		RequireRecording ();
		var result = GfxPicture.GetObject (SkiaApi.sk_picture_recorder_end_recording (Handle));
		End ();
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Signal that the caller is done recording.</summary>
	/// <returns>Returns the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDrawable" /> containing the recorded content. It is empty when nothing is being recorded.</returns>
	/// <remarks><format type="text/markdown"><![CDATA[
	/// ## Remarks
	///
	/// This invalidates the canvas returned by
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.BeginRecording%2A> and
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.RecordingCanvas>.
	///
	/// Unlike <xref:CodeBrix.GraphicsCore.Skia.GfxPictureRecorder.EndRecording%2A>, which returns an
	/// immutable picture, the returned drawable may contain live references to other
	/// drawables (if they were added to the recording canvas) and therefore this
	/// drawable will reflect the current state of those nested drawables anytime it
	/// is drawn or a new picture is snapped from it (by calling
	/// <xref:CodeBrix.GraphicsCore.Skia.GfxDrawable.Snapshot%2A>).
	/// ]]></format></remarks>
	public GfxDrawable EndRecordingAsDrawable ()
	{
		RequireRecording ();
		var result = GfxDrawable.GetObject (SkiaApi.sk_picture_recorder_end_recording_as_drawable (Handle));
		End ();
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Gets the current recording canvas.</summary>
	/// <value>The recording canvas.</value>
	/// <remarks />
	public GfxCanvas RecordingCanvas {
		get {
			var result = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_picture_get_recording_canvas (Handle), false), this);
			GC.KeepAlive (this);
			return result;
		}
	}
}
