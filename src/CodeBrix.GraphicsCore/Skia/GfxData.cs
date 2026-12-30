using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using CodeBrix.GraphicsCore.Skia.Internals;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> holds an immutable data buffer.</summary>
/// <remarks><para>Not only is the data immutable, but the actual pointer that is returned by the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxData.Data" /> property is guaranteed to always be the same for the life of this instance.</para><para>The <see cref="M:CodeBrix.GraphicsCore.Skia.GfxData.AsStream" /> method can be used to return a <see cref="T:System.IO.Stream" /> that wraps this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> and allows for .NET APIs to scan the contents of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> as a stream.</para></remarks>
public unsafe class GfxData : GfxObject, IGfxNonVirtualReferenceCounted
{
	// We pick a value that is the largest multiple of 4096 that is still smaller than the large object heap threshold (85K).
	// The CopyTo/CopyToAsync buffer is short-lived and is likely to be collected at Gen0, and it offers a significant
	// improvement in Copy performance.
	internal const int CopyBufferSize = 81920;

	private static GfxData empty;
	private static bool emptyInitialized;
	private static object emptyLock = new object ();

	internal GfxData (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Releases the resources associated with the data.</summary>
	/// <param name="disposing">Specify true to release both managed and unmanaged resources, false to release only unmanaged resources.</param>
	/// <remarks />
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	void IGfxNonVirtualReferenceCounted.ReferenceNative ()
	{
		SkiaApi.sk_data_ref (Handle);
		GC.KeepAlive (this);
	}

	void IGfxNonVirtualReferenceCounted.UnreferenceNative ()
	{
		SkiaApi.sk_data_unref (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Gets a reference to the empty data instance.</summary>
	/// <value>The empty data instance.</value>
	/// <remarks />
	public static GfxData Empty =>
		LazyInitializer.EnsureInitialized (
			ref empty, ref emptyInitialized, ref emptyLock,
			// Immortal Skia singleton (SkData::MakeEmpty's function-local static) — never unref it.
			// See GfxColorFilter.GetDisposeProtectedObject for the full teardown-crash rationale.
			() => GetDisposeProtectedObject (SkiaApi.sk_data_new_empty (), owns: false, unrefExisting: false));

	// CreateCopy

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte buffer.</summary>
	/// <param name="bytes">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (IntPtr bytes, int length) =>
		CreateCopy (bytes, (ulong)length);

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte buffer.</summary>
	/// <param name="bytes">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (IntPtr bytes, long length) =>
		CreateCopy (bytes, (ulong)length);

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte buffer.</summary>
	/// <param name="bytes">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (IntPtr bytes, ulong length)
	{
		if (!PlatformConfiguration.Is64Bit && length > UInt32.MaxValue)
			throw new ArgumentOutOfRangeException (nameof (length), "The length exceeds the size of pointers.");
		return GetObject (SkiaApi.sk_data_new_with_copy ((void*)bytes, (IntPtr)length));
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte array.</summary>
	/// <param name="bytes">The array of bytes that will be copied.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (byte[] bytes) =>
		CreateCopy (bytes, (ulong)bytes.Length);

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte array.</summary>
	/// <param name="bytes">The array of bytes that will be copied.</param>
	/// <param name="length">The size of the buffer to create.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (byte[] bytes, ulong length)
	{
		if (length > (ulong)(bytes?.LongLength ?? 0))
			throw new ArgumentOutOfRangeException (nameof (length), "The length exceeds the size of the array.");

		fixed (byte* b = bytes) {
			return GetObject (SkiaApi.sk_data_new_with_copy (b, (IntPtr)length));
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the provided byte span.</summary>
	/// <param name="bytes">The span of bytes that will be copied.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data.</returns>
	/// <remarks />
	public static GfxData CreateCopy (ReadOnlySpan<byte> bytes)
	{
		fixed (byte* b = bytes) {
			return CreateCopy ((IntPtr)b, (ulong)bytes.Length);
		}
	}

	// Create

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with uninitialized data.</summary>
	/// <param name="size">The size of the data buffer to create.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (int size) =>
		GetObject (SkiaApi.sk_data_new_uninitialized ((IntPtr)size));

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with uninitialized data.</summary>
	/// <param name="size">The size of the data buffer to create.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (long size) =>
		GetObject (SkiaApi.sk_data_new_uninitialized ((IntPtr)size));

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with uninitialized data.</summary>
	/// <param name="size">The size of the data buffer to create.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (ulong size)
	{
		if (!PlatformConfiguration.Is64Bit && size > UInt32.MaxValue)
			throw new ArgumentOutOfRangeException (nameof (size), "The size exceeds the size of pointers.");

		return GetObject (SkiaApi.sk_data_new_uninitialized ((IntPtr)size));
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with the data from the file.</summary>
	/// <param name="filename">The file to open.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (string filename)
	{
		if (string.IsNullOrEmpty (filename))
			throw new ArgumentException ("The filename cannot be empty.", nameof (filename));

		var utf8path = StringUtilities.GetEncodedText (filename, GfxTextEncoding.Utf8, true);
		fixed (byte* u = utf8path) {
			return GetObject (SkiaApi.sk_data_new_from_file (u));
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (Stream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));
		if (stream.CanSeek) {
			return Create (stream, stream.Length - stream.Position);
		} else {
			using var memory = new GfxDynamicMemoryWStream ();
			using (var managed = new GfxManagedStream (stream)) {
				managed.CopyTo (memory);
			}
			return memory.DetachAsData ();
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (Stream stream, int length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		using (var managed = new GfxManagedStream (stream))
			return Create (managed, length);
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (Stream stream, ulong length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		using (var managed = new GfxManagedStream (stream))
			return Create (managed, length);
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (Stream stream, long length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		using (var managed = new GfxManagedStream (stream))
			return Create (managed, length);
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (GfxStream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		if (stream.HasLength)
			return Create (stream, stream.Length);

		// How much there is shows only when it is read.
		using var memory = new GfxDynamicMemoryWStream ();
		using var buffer = Utils.RentArray<byte> (CopyBufferSize);
		int read;
		while ((read = stream.Read ((byte[])buffer, buffer.Length)) > 0)
			memory.Write ((byte[])buffer, read);
		return memory.DetachAsData ();
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (GfxStream stream, int length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		try {
			return GetObject (SkiaApi.sk_data_new_from_stream (stream.Handle, (IntPtr)length));
		} finally {
			GC.KeepAlive(stream);
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (GfxStream stream, ulong length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		try {
			return GetObject (SkiaApi.sk_data_new_from_stream (stream.Handle, (IntPtr)length));
		} finally {
			GC.KeepAlive(stream);
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with a copy of the data from the stream.</summary>
	/// <param name="stream">The stream to read.</param>
	/// <param name="length">The amount of data to read.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</returns>
	/// <remarks />
	public static GfxData Create (GfxStream stream, long length)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		try {
			return GetObject (SkiaApi.sk_data_new_from_stream (stream.Handle, (IntPtr)length));
		} finally {
			GC.KeepAlive(stream);
		}
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</summary>
	/// <param name="address">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</returns>
	/// <remarks>The caller is responsible for ensuring the data buffer lives as long as the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</remarks>
	public static GfxData Create (IntPtr address, int length)
	{
		return Create (address, length, null, null);
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</summary>
	/// <param name="address">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <param name="releaseProc">The delegate to invoke when the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance is ready to be discarded.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</returns>
	/// <remarks>The caller is responsible for ensuring the data buffer lives as long as the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</remarks>
	public static GfxData Create (IntPtr address, int length, GfxDataReleaseDelegate releaseProc)
	{
		return Create (address, length, releaseProc, null);
	}

	/// <summary>Returns a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</summary>
	/// <param name="address">The pointer to a buffer.</param>
	/// <param name="length">The length of the buffer.</param>
	/// <param name="releaseProc">The delegate to invoke when the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance is ready to be discarded.</param>
	/// <param name="context">The user state to pass to the delegate when it is invoked.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance with reference to the specified data.</returns>
	/// <remarks>The caller is responsible for ensuring the data buffer lives as long as the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> instance.</remarks>
	public static GfxData Create (IntPtr address, int length, GfxDataReleaseDelegate releaseProc, object context)
	{
		var del = releaseProc != null && context != null
			? new GfxDataReleaseDelegate ((addr, _) => releaseProc (addr, context))
			: releaseProc;
		DelegateProxies.Create (del, out _, out var ctx);
		var proxy = del is not null ? DelegateProxies.GfxDataReleaseProxy : null;
		return GetObject (SkiaApi.sk_data_new_with_proc ((void*)address, (IntPtr)length, proxy, (void*)ctx));
	}

	internal static GfxData FromCString (string str)
	{
		var span = str.AsSpan ();
		var byteCount = Encoding.ASCII.GetByteCount (span);
		var data = GfxData.Create (byteCount + 1);
		var bytes = data.Data.AsSpan (byteCount + 1);
		Encoding.ASCII.GetBytes (span, bytes);
		bytes[byteCount] = 0;
		return data;
	}

	// Subset

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> that points to a slice in this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />.</summary>
	/// <param name="offset">The offset of the data.</param>
	/// <param name="length">The length for the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />.</param>
	/// <returns>A new data object representing the slice, or <see langword="null" /> if the slice is invalid.</returns>
	/// <remarks />
	public GfxData Subset (ulong offset, ulong length)
	{
		if (!PlatformConfiguration.Is64Bit) {
			if (length > UInt32.MaxValue)
				throw new ArgumentOutOfRangeException (nameof (length), "The length exceeds the size of pointers.");
			if (offset > UInt32.MaxValue)
				throw new ArgumentOutOfRangeException (nameof (offset), "The offset exceeds the size of pointers.");
		}
		var result = GetObject (SkiaApi.sk_data_new_subset (Handle, (IntPtr)offset, (IntPtr)length));
		GC.KeepAlive (this);
		return result;
	}

	// ToArray

	/// <summary>Copies the data object into a byte array.</summary>
	/// <returns>Returns the byte array of the data.</returns>
	/// <remarks />
	public byte[] ToArray ()
	{
		var array = AsSpan ().ToArray ();
		GC.KeepAlive (this);
		return array;
	}

	// properties

	/// <summary>Gets a value indicating whether or not the data is empty.</summary>
	/// <value><see langword="true" /> if the data is empty; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsEmpty => Size == 0;

	/// <summary>Gets the size of this data object in bytes.</summary>
	/// <value>The size in bytes.</value>
	/// <remarks />
	public long Size {
		get {
			var result = (long)SkiaApi.sk_data_get_size (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a pointer to the data wrapped by this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" />.</summary>
	/// <value>A pointer to the data.</value>
	/// <remarks />
	public IntPtr Data {
		get {
			var result = (IntPtr)SkiaApi.sk_data_get_data (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a writable span that wraps the underlying data.</summary>
	/// <value>A span over the data buffer.</value>
	/// <remarks>This span is only valid as long as the data is valid.</remarks>
	public Span<byte> Span => new Span<byte> ((void*)Data, (int)Size);

	// AsStream

	/// <summary>Wraps the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> as a <see cref="T:System.IO.Stream" />.</summary>
	/// <returns>Returns the new <see cref="T:System.IO.Stream" />.</returns>
	/// <remarks />
	public Stream AsStream () =>
		new GfxDataStream (this, false);

	/// <summary>Wraps the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> as a <see cref="T:System.IO.Stream" />.</summary>
	/// <param name="streamDisposesData"><see langword="true" /> to dispose the data object when the stream is disposed; otherwise, <see langword="false" />.</param>
	/// <returns>Returns the new <see cref="T:System.IO.Stream" />.</returns>
	/// <remarks />
	public Stream AsStream (bool streamDisposesData) =>
		new GfxDataStream (this, streamDisposesData);

	// AsSpan

	/// <summary>Returns a span that wraps the underlying data.</summary>
	/// <returns>Returns the data as a span.</returns>
	/// <remarks>This span is only valid as long as the data is valid.</remarks>
	public ReadOnlySpan<byte> AsSpan ()
	{
		return new ReadOnlySpan<byte> ((void*)Data, (int)Size);
	}

	// SaveTo

	/// <summary>Saves the buffer into the provided stream.</summary>
	/// <param name="target">The stream to save the data into.</param>
	/// <remarks />
	public void SaveTo (Stream target)
	{
		if (target == null)
			throw new ArgumentNullException (nameof (target));

		var ptr = Data;
		var total = Size;
		// Write native memory straight to the stream: no intermediate managed buffer and no
		// Marshal.Copy, so the pixel/encoded bytes are copied once instead of twice.
		var src = (byte*)ptr;
		for (var left = total; left > 0;) {
			var copyCount = (int)Math.Min (CopyBufferSize, left);
			target.Write (new ReadOnlySpan<byte> (src, copyCount));
			left -= copyCount;
			src += copyCount;
		}
		GC.KeepAlive (this);
	}

	internal static GfxData GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxData (h, o));

	internal static GfxData GetDisposeProtectedObject (IntPtr handle, bool owns = true, bool unrefExisting = true) =>
		GetOrAddDisposeProtectedObject (handle, owns, unrefExisting, (h, o) => new GfxData (h, o));

	//

	private class GfxDataStream : UnmanagedMemoryStream
	{
		private GfxData host;
		private readonly bool disposeHost;

		public unsafe GfxDataStream (GfxData host, bool disposeHost = false)
			: base ((byte*)host.Data, host.Size, host.Size, FileAccess.ReadWrite)
		{
			this.host = host;
			this.disposeHost = disposeHost;
		}

		protected override void Dispose (bool disposing)
		{
			base.Dispose (disposing);

			if (disposeHost) {
				host?.Dispose ();
			}
			host = null;
		}
	}

}
