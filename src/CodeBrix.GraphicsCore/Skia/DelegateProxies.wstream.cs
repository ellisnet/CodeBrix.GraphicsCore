#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial /* size_t */ IntPtr GfxManagedWStreamBytesWrittenProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedWStream> ((IntPtr)context, out _);
		return stream.OnBytesWritten ();
	}

	private static partial void GfxManagedWStreamDestroyProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedWStream> ((IntPtr)context, out var gch);
		if (stream != null) {
			Interlocked.Exchange (ref stream.fromNative, 1);
			stream.Dispose ();
		}
		gch.Free ();
	}

	private static partial void GfxManagedWStreamFlushProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedWStream> ((IntPtr)context, out _);
		stream.OnFlush ();
	}

	private static partial byte GfxManagedWStreamWriteProxyImplementation (IntPtr s, void* context,
		void* buffer, /* size_t */ IntPtr size)
	{
		var stream = GetUserData<GfxAbstractManagedWStream> ((IntPtr)context, out _);
		return stream.OnWrite ((IntPtr)buffer, size) ? (byte)1 : (byte)0;
	}
}
