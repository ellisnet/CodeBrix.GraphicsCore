#nullable enable
using System;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial IntPtr GfxManagedStreamDuplicateProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnDuplicate ();
	}

	private static partial IntPtr GfxManagedStreamForkProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnFork ();
	}

	private static partial /* size_t */ IntPtr GfxManagedStreamGetLengthProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnGetLength ();
	}

	private static partial /* size_t */ IntPtr GfxManagedStreamGetPositionProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnGetPosition ();
	}

	private static partial byte GfxManagedStreamHasLengthProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnHasLength () ? (byte)1 : (byte)0;
	}

	private static partial void GfxManagedStreamDestroyProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out var gch);
		if (stream != null) {
			Interlocked.Exchange (ref stream.fromNative, 1);
			stream.Dispose ();
		}
		gch.Free ();
	}

	private static partial byte GfxManagedStreamHasPositionProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnHasPosition () ? (byte)1 : (byte)0;
	}

	private static partial byte GfxManagedStreamIsAtEndProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnIsAtEnd () ? (byte)1 : (byte)0;
	}

	private static partial byte GfxManagedStreamMoveProxyImplementation (IntPtr s, void* context, int offset)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnMove (offset) ? (byte)1 : (byte)0;
	}

	private static partial /* size_t */
		IntPtr GfxManagedStreamPeekProxyImplementation (IntPtr s, void* context, void* buffer, /* size_t */ IntPtr size)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnPeek ((IntPtr)buffer, size);
	}

	private static partial /* size_t */
		IntPtr GfxManagedStreamReadProxyImplementation (IntPtr s, void* context, void* buffer, /* size_t */ IntPtr size)
	{

		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnRead ((IntPtr)buffer, size);
	}

	private static partial byte GfxManagedStreamRewindProxyImplementation (IntPtr s, void* context)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnRewind () ? (byte)1 : (byte)0;
	}

	private static partial byte GfxManagedStreamSeekProxyImplementation (IntPtr s, void* context, /* size_t */
		IntPtr position)
	{
		var stream = GetUserData<GfxAbstractManagedStream> ((IntPtr)context, out _);
		return stream.OnSeek (position) ? (byte)1 : (byte)0;
	}
}
