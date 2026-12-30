using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	private static GfxManagedDrawableDelegates drawableProcs;

	internal override IntPtr sk_manageddrawable_new (void* context) =>
		HandleTable.Own (new ManagedDrawable (context));

	internal override void sk_manageddrawable_set_procs (GfxManagedDrawableDelegates procs) =>
		drawableProcs = procs;

	/// <summary>Calls a GfxDrawable that the application derived. The functions know it by the context; none uses the drawable's own handle.</summary>
	private sealed class ManagedDrawable : S.SKDrawable
	{
		// A recording can draw the drawable after the application disposed its GfxDrawable. That works as long as the
		// GfxDrawable object exists, so this object has to exist as long.
		private static readonly ConditionalWeakTable<GfxDrawable, ManagedDrawable> KeptAlive = new ConditionalWeakTable<GfxDrawable, ManagedDrawable> ();

		private readonly Context context;

		public ManagedDrawable (void* context)
		{
			this.context = new Context (context);
			KeptAlive.Add (DelegateProxies.GetUserData<GfxDrawable> ((IntPtr)context, out _), this);
		}

		protected override void OnDraw (S.SKCanvas canvas)
		{
			using HandleTable.BorrowedHandle borrowed = HandleTable.Borrow (canvas);
			drawableProcs.fDraw (IntPtr.Zero, context.Pointer, borrowed.Handle);
		}

		protected override S.SKRect OnGetBounds ()
		{
			S.SKRect bounds = default;
			drawableProcs.fGetBounds (IntPtr.Zero, context.Pointer, (GfxRect*)&bounds);
			return bounds;
		}

		protected override int OnGetApproximateBytesUsed () =>
			Size (drawableProcs.fApproximateBytesUsed (IntPtr.Zero, context.Pointer));

		/// <summary>Whether the drawable gave no picture when it was last asked for a snapshot.</summary>
		public bool HasNoSnapshot { get; private set; }

		// The main library lends the picture; SkiaSharp takes its own reference to it.
		//
		// Without a picture SkiaSharp's Skia drops the snapshots of all drawables of a recording, and drawing the recorded
		// picture then ends the process. The desktop library is patched (patches/codebrix/0013). An empty picture has the
		// same effect: this drawable draws nothing, the others are drawn.
		protected override S.SKPicture OnSnapshot ()
		{
			S.SKPicture picture = Picture (drawableProcs.fMakePictureSnapshot (IntPtr.Zero, context.Pointer));
			HasNoSnapshot = picture == null;
			return picture ?? Empty.Value;
		}

		private static readonly Lazy<S.SKPicture> Empty = new Lazy<S.SKPicture> (static () => {
			using S.SKPictureRecorder recorder = new S.SKPictureRecorder ();
			recorder.BeginRecording (S.SKRect.Empty);
			return recorder.EndRecording ();
		});

		/// <summary>
		/// Ends the main library's context. Skia does that when the native object ends, which SkiaSharp does not tell; it is
		/// done here when nothing can call the drawable any more.
		/// </summary>
		private sealed class Context (void* pointer)
		{
			public void* Pointer { get; } = pointer;

			~Context () => drawableProcs.fDestroy (IntPtr.Zero, Pointer);
		}
	}

	internal override void sk_manageddrawable_unref (IntPtr param0) =>
		HandleTable.Release (param0);
}
