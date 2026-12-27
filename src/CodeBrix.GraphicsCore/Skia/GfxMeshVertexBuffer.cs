#nullable enable
using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents a CPU- or GPU-backed buffer holding the vertex data of a mesh.</summary>
/// <remarks />
public unsafe class GfxMeshVertexBuffer : GfxObject, IGfxReferenceCounted, IGfxSkipObjectRegistration
{
	internal GfxMeshVertexBuffer (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the buffer and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks />
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Creates a CPU-backed vertex buffer containing a copy of the supplied data.</summary>
	/// <param name="data">The bytes to copy into the buffer.</param>
	/// <returns>The new buffer, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxMeshVertexBuffer? Create (ReadOnlySpan<byte> data)
	{
		if (data.IsEmpty)
			throw new ArgumentException ("Data cannot be empty.", nameof (data));

		fixed (byte* d = data)
		{
			return Create ((IntPtr)d, data.Length);
		}
	}

	/// <summary>Creates a CPU-backed vertex buffer containing a copy of <paramref name="size" /> bytes read from <paramref name="data" />.</summary>
	/// <param name="data">A pointer to the bytes to copy.</param>
	/// <param name="size">The number of bytes to copy.</param>
	/// <returns>The new buffer, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxMeshVertexBuffer? Create (IntPtr data, int size)
	{
		if (data == IntPtr.Zero)
			throw new ArgumentNullException (nameof (data));
		if (size <= 0)
			throw new ArgumentOutOfRangeException (nameof (size));

		return CreateCore ((void*)data, size);
	}

	/// <summary>Creates a zero-initialized CPU-backed vertex buffer of the specified size.</summary>
	/// <param name="size">The size of the buffer, in bytes.</param>
	/// <returns>The new buffer, or <see langword="null" /> if it could not be created.</returns>
	/// <remarks />
	public static GfxMeshVertexBuffer? Create (int size)
	{
		if (size <= 0)
			throw new ArgumentOutOfRangeException (nameof (size));

		return CreateCore (null, size);
	}

	private static GfxMeshVertexBuffer? CreateCore (void* data, int size) =>
		GetObject (SkiaApi.sk_mesh_vertex_buffer_make (data, (IntPtr)size));

	/// <summary>Creates a CPU-backed copy of this vertex buffer.</summary>
	/// <returns>The copied buffer, or <see langword="null" /> if the buffer could not be copied.</returns>
	/// <remarks>Copying is only supported when the source buffer is CPU-backed.</remarks>
	public GfxMeshVertexBuffer? Copy ()
	{
		var cpuResult = GetObject (SkiaApi.sk_mesh_vertex_buffer_copy (Handle));
		GC.KeepAlive (this);
		return cpuResult;
	}

	/// <summary>Updates a region of a CPU-backed vertex buffer with the supplied bytes.</summary>
	/// <param name="data">The bytes to copy into the buffer.</param>
	/// <param name="offset">The byte offset in the buffer, which must be a multiple of 4.</param>
	/// <returns><see langword="true" /> if the update succeeded; otherwise <see langword="false" />.</returns>
	/// <remarks>Both <paramref name="offset" /> and <paramref name="data" /> length must be multiples of 4 bytes.</remarks>
	public bool Update (ReadOnlySpan<byte> data, int offset)
	{
		if (data.IsEmpty)
			throw new ArgumentException ("Data cannot be empty.", nameof (data));

		fixed (byte* d = data)
		{
			return Update ((IntPtr)d, offset, data.Length);
		}
	}

	/// <summary>Updates a region of a CPU-backed vertex buffer with <paramref name="size" /> bytes read from <paramref name="data" />.</summary>
	/// <param name="data">A pointer to the bytes to copy.</param>
	/// <param name="offset">The byte offset in the buffer, which must be a multiple of 4.</param>
	/// <param name="size">The number of bytes to copy, which must be a multiple of 4.</param>
	/// <returns><see langword="true" /> if the update succeeded; otherwise <see langword="false" />.</returns>
	/// <remarks />
	public bool Update (IntPtr data, int offset, int size)
	{
		if (data == IntPtr.Zero)
			throw new ArgumentNullException (nameof (data));
		if (offset < 0)
			throw new ArgumentOutOfRangeException (nameof (offset));
		if (size <= 0)
			throw new ArgumentOutOfRangeException (nameof (size));

		return UpdateCore ((void*)data, offset, size);
	}

	private bool UpdateCore (void* data, int offset, int size)
	{
		var result = SkiaApi.sk_mesh_vertex_buffer_update (Handle, IntPtr.Zero, data, (IntPtr)offset, (IntPtr)size);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Gets the size of the buffer, in bytes.</summary>
	/// <value>The size of the buffer, in bytes.</value>
	/// <remarks />
	public int Size => (int)SkiaApi.sk_mesh_vertex_buffer_get_size (Handle);

	internal static GfxMeshVertexBuffer? GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxMeshVertexBuffer (handle, true);
}
