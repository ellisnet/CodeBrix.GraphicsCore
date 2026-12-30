#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial IntPtr GfxManagedStreamDuplicateProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnDuplicate), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnDuplicate (),
			failure: IntPtr.Zero);

	private static partial IntPtr GfxManagedStreamForkProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnFork), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnFork (),
			failure: IntPtr.Zero);

	private static partial /* size_t */ IntPtr GfxManagedStreamGetLengthProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnGetLength), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnGetLength (),
			failure: IntPtr.Zero);

	private static partial /* size_t */ IntPtr GfxManagedStreamGetPositionProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnGetPosition), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnGetPosition (),
			failure: IntPtr.Zero);

	private static partial byte GfxManagedStreamHasLengthProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnHasLength), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnHasLength () ? (byte)1 : (byte)0,
			failure: (byte)0);

	private static partial void GfxManagedStreamDestroyProxyImplementation (IntPtr s, void* context) =>
		DestroyObject (context, static (GfxAbstractManagedStream stream) => {
			Interlocked.Exchange (ref stream.fromNative, 1);
			stream.Dispose ();
		});

	private static partial byte GfxManagedStreamHasPositionProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnHasPosition), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.OnHasPosition () ? (byte)1 : (byte)0,
			failure: (byte)0);

	// "At the end" is the answer that stops a reader. Some native code reads until the stream is at its end and does not
	// look at how much it got (the WebP decoder, SkStreamPriv::CopyStreamToData). It would never stop reading a stream that
	// fails, or that gives nothing more although its length says there is more, such as a file that was cut short.
	private static partial byte GfxManagedStreamIsAtEndProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnIsAtEnd), 0,
			static (GfxAbstractManagedStream stream, int _) => stream.readNothing || stream.OnIsAtEnd () ? (byte)1 : (byte)0,
			failure: (byte)1);

	private static partial byte GfxManagedStreamMoveProxyImplementation (IntPtr s, void* context, int offset) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnMove), offset,
			static (GfxAbstractManagedStream stream, int o) => HasMoved (stream, stream.OnMove (o)),
			failure: (byte)0);

	private static partial /* size_t */
		IntPtr GfxManagedStreamPeekProxyImplementation (IntPtr s, void* context, void* buffer, /* size_t */ IntPtr size) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnPeek), (Buffer: (IntPtr)buffer, Size: size),
			static (GfxAbstractManagedStream stream, (IntPtr Buffer, IntPtr Size) to) => stream.OnPeek (to.Buffer, to.Size),
			failure: IntPtr.Zero);

	private static partial /* size_t */
		IntPtr GfxManagedStreamReadProxyImplementation (IntPtr s, void* context, void* buffer, /* size_t */ IntPtr size) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnRead), (Buffer: (IntPtr)buffer, Size: size),
			static (GfxAbstractManagedStream stream, (IntPtr Buffer, IntPtr Size) to) => {
				try {
					var read = stream.OnRead (to.Buffer, to.Size);
					if (to.Size > 0)
						stream.readNothing = read == 0;
					return read;
				} catch {
					stream.readNothing = true;
					throw;
				}
			},
			failure: IntPtr.Zero);

	private static partial byte GfxManagedStreamRewindProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnRewind), 0,
			static (GfxAbstractManagedStream stream, int _) => HasMoved (stream, stream.OnRewind ()),
			failure: (byte)0);

	private static partial byte GfxManagedStreamSeekProxyImplementation (IntPtr s, void* context, /* size_t */
		IntPtr position) =>
		CallObject (context, nameof (GfxAbstractManagedStream.OnSeek), position,
			static (GfxAbstractManagedStream stream, IntPtr p) => HasMoved (stream, stream.OnSeek (p)),
			failure: (byte)0);

	// A stream that was moved may be read again from there.
	private static byte HasMoved (GfxAbstractManagedStream stream, bool moved)
	{
		if (moved)
			stream.readNothing = false;
		return moved ? (byte)1 : (byte)0;
	}
}
