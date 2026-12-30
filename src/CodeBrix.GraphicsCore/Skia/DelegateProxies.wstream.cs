#nullable enable
using System;
using System.IO;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	// A stream that cannot tell its position, such as a network stream, has still taken what was written through this
	// object. That number is the right answer: a PDF document's cross-reference table is made of it. A stream that is
	// broken says so at the next write.
	private static partial /* size_t */ IntPtr GfxManagedWStreamBytesWrittenProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedWStream.OnBytesWritten), 0,
			static (GfxAbstractManagedWStream stream, int _) => {
				try {
					return stream.OnBytesWritten ();
				} catch (Exception) {
					return (IntPtr)stream.acceptedBytes;
				}
			},
			failure: IntPtr.Zero);

	private static partial void GfxManagedWStreamDestroyProxyImplementation (IntPtr s, void* context) =>
		DestroyObject (context, static (GfxAbstractManagedWStream stream) => {
			Interlocked.Exchange (ref stream.fromNative, 1);
			stream.Dispose ();
		});

	// Native code hears nothing of a flush that failed, so the stream remembers it for the managed call.
	private static partial void GfxManagedWStreamFlushProxyImplementation (IntPtr s, void* context) =>
		CallObject (context, nameof (GfxAbstractManagedWStream.OnFlush), 0,
			static (GfxAbstractManagedWStream stream, int _) => {
				stream.flushFailed = true;
				try {
					stream.OnFlush ();
				} catch (Exception exception) when (WriteFailureWatch.Take (stream, nameof (GfxAbstractManagedWStream.OnFlush), exception)) {
					return false;
				}
				stream.flushFailed = false;
				return true;
			},
			failure: false);

	private static partial byte GfxManagedWStreamWriteProxyImplementation (IntPtr s, void* context,
		void* buffer, /* size_t */ IntPtr size) =>
		CallObject (context, nameof (GfxAbstractManagedWStream.OnWrite), (Buffer: (IntPtr)buffer, Size: size),
			static (GfxAbstractManagedWStream stream, (IntPtr Buffer, IntPtr Size) from) => {
				try {
					if (!stream.OnWrite (from.Buffer, from.Size)) {
						WriteFailureWatch.Take (stream, null, new IOException (
							$"The stream did not take the data: {stream.GetType ().Name}.{nameof (GfxAbstractManagedWStream.OnWrite)} returned false."));
						return (byte)0;
					}
				} catch (Exception exception) when (WriteFailureWatch.Take (stream, nameof (GfxAbstractManagedWStream.OnWrite), exception)) {
					return (byte)0;
				}
				stream.acceptedBytes += (long)from.Size;
				return (byte)1;
			},
			failure: (byte)0);
}
