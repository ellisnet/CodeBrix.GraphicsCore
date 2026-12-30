using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	private static GfxManagedStreamDelegates streamProcs;

	internal override IntPtr sk_managedstream_new (void* context) =>
		HandleTable.Own (new ManagedStream (context));

	internal override void sk_managedstream_destroy (IntPtr s) =>
		HandleTable.Release (s);

	internal override void sk_managedstream_set_procs (GfxManagedStreamDelegates procs) =>
		streamProcs = procs;

	/// <summary>Reads from a GfxAbstractManagedStream. The functions know it by the context; none uses the stream's own handle.</summary>
	private sealed class ManagedStream (void* context) : S.SKAbstractManagedStream
	{
		private readonly void* context = context;
		private bool ended;

		// The last read gave nothing, and the stream was not moved since. Two loops of Skia read until a stream is at its end
		// and do not look at how much they got. The desktop library is patched (patches/codebrix/0015).
		private bool readNothing;

		protected override IntPtr OnRead (IntPtr buffer, IntPtr size)
		{
			IntPtr count = ended ? IntPtr.Zero : streamProcs.fRead (IntPtr.Zero, context, (void*)buffer, size);
			readNothing = count == 0 && size != 0;
			return count;
		}

		protected override IntPtr OnPeek (IntPtr buffer, IntPtr size) =>
			ended ? IntPtr.Zero : streamProcs.fPeek (IntPtr.Zero, context, (void*)buffer, size);

		protected override bool OnIsAtEnd () =>
			ended || readNothing || streamProcs.fIsAtEnd (IntPtr.Zero, context) != 0;

		protected override bool OnHasPosition () =>
			!ended && streamProcs.fHasPosition (IntPtr.Zero, context) != 0;

		protected override bool OnHasLength () =>
			!ended && streamProcs.fHasLength (IntPtr.Zero, context) != 0;

		protected override bool OnRewind () =>
			!ended && Moved (streamProcs.fRewind (IntPtr.Zero, context) != 0);

		protected override IntPtr OnGetPosition () =>
			ended ? IntPtr.Zero : streamProcs.fGetPosition (IntPtr.Zero, context);

		protected override IntPtr OnGetLength () =>
			ended ? IntPtr.Zero : streamProcs.fGetLength (IntPtr.Zero, context);

		protected override bool OnSeek (IntPtr position) =>
			!ended && Moved (streamProcs.fSeek (IntPtr.Zero, context, position) != 0);

		protected override bool OnMove (int offset) =>
			!ended && Moved (streamProcs.fMove (IntPtr.Zero, context, offset) != 0);

		private bool Moved (bool moved)
		{
			readNothing &= !moved;
			return moved;
		}

		// Only the base class's OnDuplicate and OnFork call this, and both are overridden.
		protected override IntPtr OnCreateNew () =>
			IntPtr.Zero;

		protected override IntPtr OnDuplicate () =>
			ForwardingStream.Create (Duplicate ());

		protected override IntPtr OnFork () =>
			ForwardingStream.Create (Fork ());

		/// <summary>Asks the main library for a second stream from the start.</summary>
		/// <returns>Its handle, with a reference, or zero.</returns>
		public IntPtr Duplicate () =>
			ended ? IntPtr.Zero : streamProcs.fDuplicate (IntPtr.Zero, context);

		/// <summary>Asks the main library for a second stream from this position.</summary>
		/// <returns>Its handle, with a reference, or zero.</returns>
		public IntPtr Fork () =>
			ended ? IntPtr.Zero : streamProcs.fFork (IntPtr.Zero, context);

		protected override void Dispose (bool disposing)
		{
			base.Dispose (disposing);
			if (ended) return;
			ended = true;
			streamProcs.fDestroy (IntPtr.Zero, context);
		}
	}

	/// <summary>
	/// A stream that Skia owns. The main library answers a duplicate with a stream it gives away; the SkiaSharp object of
	/// that one cannot be given away by its public API, so Skia gets this one, which reads from it and ends it.
	/// </summary>
	private sealed class ForwardingStream : S.SKAbstractManagedStream
	{
		// Skia refers to the native object only, so something has to hold this one until Skia ends it.
		private static readonly ConcurrentDictionary<ForwardingStream, IntPtr> InUse = new ConcurrentDictionary<ForwardingStream, IntPtr> (ReferenceEqualityComparer.Instance);

		private readonly S.SKStream source;

		private ForwardingStream (S.SKStream source)
			: base (owns: false)
			=> this.source = source;

		/// <summary>Creates one for Skia.</summary>
		/// <param name="handle">The stream the main library gives away, or zero.</param>
		/// <returns>The native stream, or zero.</returns>
		public static IntPtr Create (IntPtr handle)
		{
			if (handle == IntPtr.Zero) return IntPtr.Zero;
			ForwardingStream stream = new ForwardingStream (Stream (handle));
			InUse[stream] = handle;
			return stream.Handle;
		}

		protected override IntPtr OnRead (IntPtr buffer, IntPtr size) => buffer == IntPtr.Zero ? source.Skip (Size (size)) : source.Read (buffer, Size (size));

		protected override IntPtr OnPeek (IntPtr buffer, IntPtr size) => source.Peek (buffer, Size (size));

		protected override bool OnIsAtEnd () => source.IsAtEnd;

		protected override bool OnHasPosition () => source.HasPosition;

		protected override bool OnHasLength () => source.HasLength;

		protected override bool OnRewind () => source.Rewind ();

		protected override IntPtr OnGetPosition () => source.Position;

		protected override IntPtr OnGetLength () => source.Length;

		protected override bool OnSeek (IntPtr position) => source.Seek (Size (position));

		protected override bool OnMove (int offset) => source.Move (offset);

		// SkiaSharp's public API cannot duplicate the source. Skia then does without a second reader.
		protected override IntPtr OnCreateNew () => IntPtr.Zero;

		protected override IntPtr OnDuplicate () => IntPtr.Zero;

		protected override IntPtr OnFork () => IntPtr.Zero;

		protected override void Dispose (bool disposing)
		{
			base.Dispose (disposing);
			if (InUse.TryRemove (this, out IntPtr handle)) HandleTable.Release (handle);
		}
	}

	private static GfxManagedWStreamDelegates wstreamProcs;

	internal override IntPtr sk_managedwstream_new (void* context) =>
		HandleTable.Own (new ManagedWStream (context));

	internal override void sk_managedwstream_destroy (IntPtr s) =>
		HandleTable.Release (s);

	internal override void sk_managedwstream_set_procs (GfxManagedWStreamDelegates procs) =>
		wstreamProcs = procs;

	/// <summary>Writes to a GfxAbstractManagedWStream. The functions know it by the context; none uses the stream's own handle.</summary>
	private sealed class ManagedWStream (void* context) : S.SKAbstractManagedWStream
	{
		private readonly void* context = context;
		private bool ended;

		protected override bool OnWrite (IntPtr buffer, IntPtr size) =>
			!ended && wstreamProcs.fWrite (IntPtr.Zero, context, (void*)buffer, size) != 0;

		protected override void OnFlush ()
		{
			if (!ended) wstreamProcs.fFlush (IntPtr.Zero, context);
		}

		protected override IntPtr OnBytesWritten () =>
			ended ? IntPtr.Zero : wstreamProcs.fBytesWritten (IntPtr.Zero, context);

		protected override void Dispose (bool disposing)
		{
			base.Dispose (disposing);
			if (ended) return;
			ended = true;
			wstreamProcs.fDestroy (IntPtr.Zero, context);
		}
	}
}
