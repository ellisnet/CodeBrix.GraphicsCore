using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWStream" /> (a writeable Skia stream).</summary>
/// <remarks />
public unsafe abstract class GfxAbstractManagedWStream : GfxWStream
{
	private static readonly GfxManagedWStreamDelegates delegates;

	internal int fromNative;

	// The bytes that OnWrite has taken, and whether the last flush failed. Set by DelegateProxies.
	internal long acceptedBytes;
	internal bool flushFailed;

	static GfxAbstractManagedWStream ()
	{
		delegates = new GfxManagedWStreamDelegates {
			fWrite = DelegateProxies.GfxManagedWStreamWriteProxy,
			fFlush = DelegateProxies.GfxManagedWStreamFlushProxy,
			fBytesWritten = DelegateProxies.GfxManagedWStreamBytesWrittenProxy,
			fDestroy = DelegateProxies.GfxManagedWStreamDestroyProxy
		};

		SkiaApi.sk_managedwstream_set_procs (delegates);
	}

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" />.</summary>
	/// <remarks />
	protected GfxAbstractManagedWStream ()
		: this (true)
	{
	}

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" />.</summary>
	/// <param name="owns">The value indicating whether this object should destroy the underlying native object.</param>
	/// <remarks />
	protected GfxAbstractManagedWStream (bool owns)
		: base (IntPtr.Zero, owns)
	{
		var ctx = DelegateProxies.CreateUserData (this, true);
		Handle = SkiaApi.sk_managedwstream_new ((void*)ctx);
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative ()
	{
		if (Interlocked.CompareExchange (ref fromNative, 0, 0) == 0)
			SkiaApi.sk_managedwstream_destroy (Handle);
	}

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" /> types to copy the specified number of bytes from the specified buffer into the underlying stream.</summary>
	/// <param name="buffer">The buffer to copy into the underlying stream.</param>
	/// <param name="size">The number of bytes to copy from the buffer.</param>
	/// <returns>Returns <see langword="true" /> on success, otherwise <see langword="false" />.</returns>
	/// <remarks />
	protected internal abstract bool OnWrite (IntPtr buffer, IntPtr size);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" /> types to flush the bytes to the underlying stream.</summary>
	/// <remarks />
	protected internal abstract void OnFlush ();

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" /> types to specify the number of bytes currently written to the stream.</summary>
	/// <returns>Returns the number of bytes currently written to the stream.</returns>
	/// <remarks />
	protected internal abstract IntPtr OnBytesWritten ();
}
