using System;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Recorded drawing operations made to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> to be played back at a later time.</summary>
/// <remarks>This base class handles serialization and a few other miscellany.</remarks>
public unsafe class GfxPicture : GfxObject, IGfxReferenceCounted
{
	internal GfxPicture (IntPtr h, bool owns)
		: base (h, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPicture" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Gets the non-zero value unique among all pictures.</summary>
	/// <value>The unique identifier for this picture.</value>
	/// <remarks />
	public uint UniqueId {
		get {
			var result = SkiaApi.sk_picture_get_unique_id (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the culling rectangle for this picture.</summary>
	/// <value>The culling rectangle used to optimize drawing.</value>
	/// <remarks>Operations recorded into this picture that attempt to draw outside the culling rectangle might not be drawn.</remarks>
	public GfxRect CullRect {
		get {
			GfxRect rect;
			SkiaApi.sk_picture_get_cull_rect (Handle, &rect);
			GC.KeepAlive (this);
			return rect;
		}
	}

	/// <summary>Gets the approximate number of bytes used by this picture.</summary>
	/// <value>The approximate byte count.</value>
	/// <remarks />
	public int ApproximateBytesUsed {
		get {
			var result = (int)SkiaApi.sk_picture_approximate_bytes_used (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the approximate number of drawing operations recorded in this picture.</summary>
	/// <value>The approximate operation count.</value>
	/// <remarks />
	public int ApproximateOperationCount =>
		GetApproximateOperationCount (false);

	/// <summary>Gets the approximate number of drawing operations recorded in this picture.</summary>
	/// <param name="includeNested">Whether to include operations from nested pictures.</param>
	/// <returns>The approximate operation count.</returns>
	/// <remarks />
	public int GetApproximateOperationCount(bool includeNested)
	{
		var result = SkiaApi.sk_picture_approximate_op_count (Handle, includeNested);
		GC.KeepAlive (this);
		return result;
	}

	// Serialize

	/// <summary>Serializes the picture into a GfxData object.</summary>
	/// <returns>A GfxData object containing the serialized picture.</returns>
	/// <remarks />
	public GfxData Serialize ()
	{
		var result = GfxData.GetObject (SkiaApi.sk_picture_serialize_to_data (Handle));
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Serializes the picture to the specified .NET stream.</summary>
	/// <param name="stream">The .NET stream to write the serialized picture to.</param>
	/// <remarks />
	/// <exception cref="T:System.Exception">The first exception that the stream threw while the picture was written, for example a <see cref="T:System.IO.IOException" />. What is in the stream is incomplete.</exception>
	public void Serialize (Stream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		using var managed = new GfxManagedWStream (stream);
		Serialize (managed);
	}

	/// <summary>Serializes the picture to the specified stream.</summary>
	/// <param name="stream">The GfxWStream to write the serialized picture to.</param>
	/// <remarks />
	/// <exception cref="T:System.IO.IOException">The file of a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFileWStream" /> could not be written completely, or a stream class of your own returned <see langword="false" /> from <see cref="M:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream.OnWrite(System.IntPtr,System.IntPtr)" />.</exception>
	/// <exception cref="T:System.Exception">The first exception that a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream" /> threw while the picture was written. What is in the stream is incomplete.</exception>
	public void Serialize (GfxWStream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		var failures = WriteFailureWatch.Start (stream);
		SkiaApi.sk_picture_serialize_to_stream (Handle, stream.Handle);
		GC.KeepAlive (stream);
		GC.KeepAlive (this);
		failures?.ThrowFailure ();
	}

	// Playback

	/// <summary>Replays the recorded drawing commands onto the specified canvas.</summary>
	/// <param name="canvas">The canvas to play the drawing commands onto.</param>
	/// <remarks />
	public void Playback (GfxCanvas canvas)
	{
		if (canvas is null)
			throw new ArgumentNullException (nameof (canvas));

		SkiaApi.sk_picture_playback (Handle, canvas.Handle);
		GC.KeepAlive (canvas);
		GC.KeepAlive (this);
	}

	// ToShader

	/// <summary>Creates a shader from this picture using the cull rect as the tile boundary.</summary>
	/// <returns>A new shader that renders this picture.</returns>
	/// <remarks />
	public GfxShader ToShader () =>
		ToShader (GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp, GfxFilterMode.Nearest, null, null);

	/// <summary>Creates a shader from this picture with specified tile modes.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <returns>A new shader that renders this picture.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy) =>
		ToShader (tmx, tmy, GfxFilterMode.Nearest, null, null);

	/// <summary>Creates a shader from this picture with specified tile and filter modes.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <param name="filterMode">The filter mode to apply when scaling.</param>
	/// <returns>A new shader that renders this picture.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode) =>
		ToShader (tmx, tmy, filterMode, null, null);

	/// <summary>Creates a shader from this picture with specified tile modes and boundary.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <param name="tile">The rectangle defining the tile boundary.</param>
	/// <returns>A new shader that renders this picture.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxRect tile) =>
		ToShader (tmx, tmy, GfxFilterMode.Nearest, null, &tile);

	/// <summary>Creates a shader from this picture with specified tile modes, filter mode, and boundary.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <param name="filterMode">The filter mode to apply when scaling.</param>
	/// <param name="tile">The rectangle defining the tile boundary.</param>
	/// <returns>A new shader that renders this picture.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode, GfxRect tile) =>
		ToShader (tmx, tmy, filterMode, null, &tile);

	/// <summary>Creates a shader from this picture with specified tile modes, transformation, and boundary.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <param name="localMatrix">The local transformation matrix to apply.</param>
	/// <param name="tile">The rectangle defining the tile boundary.</param>
	/// <returns>A new shader that renders this picture, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix, GfxRect tile) =>
		ToShader (tmx, tmy, GfxFilterMode.Nearest, &localMatrix, &tile);

	/// <summary>Creates a shader from this picture with specified tile modes, filter mode, transformation, and boundary.</summary>
	/// <param name="tmx">The tile mode for the X axis.</param>
	/// <param name="tmy">The tile mode for the Y axis.</param>
	/// <param name="filterMode">The filter mode to apply when scaling.</param>
	/// <param name="localMatrix">The local transformation matrix to apply.</param>
	/// <param name="tile">The rectangle defining the tile boundary.</param>
	/// <returns>A new shader that renders this picture, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode, GfxMatrix localMatrix, GfxRect tile) =>
		ToShader (tmx, tmy, filterMode, &localMatrix, &tile);

	private GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxFilterMode filterMode, GfxMatrix* localMatrix, GfxRect* tile)
	{
		var result = GfxShader.GetObject (SkiaApi.sk_picture_make_shader (Handle, tmx, tmy, filterMode, localMatrix, tile));
		GC.KeepAlive (this);
		return result;
	}

	// Deserialize

	/// <summary>Deserializes a picture from a native memory pointer.</summary>
	/// <param name="data">The pointer to the serialized picture data.</param>
	/// <param name="length">The length of the data in bytes.</param>
	/// <returns>The deserialized picture, or <see langword="null" /> if deserialization fails.</returns>
	/// <remarks />
	public static GfxPicture Deserialize (IntPtr data, int length)
	{
		if (data == IntPtr.Zero)
			throw new ArgumentNullException (nameof (data));

		if (length == 0)
			return null;

		return GetObject (SkiaApi.sk_picture_deserialize_from_memory ((void*)data, (IntPtr)length));
	}

	/// <summary>Deserializes a picture from a byte span.</summary>
	/// <param name="data">The byte span containing the serialized picture.</param>
	/// <returns>The deserialized picture, or <see langword="null" /> if deserialization fails.</returns>
	/// <remarks />
	public static GfxPicture Deserialize (ReadOnlySpan<byte> data)
	{
		if (data.Length == 0)
			return null;

		fixed (void* ptr = data) {
			return GetObject (SkiaApi.sk_picture_deserialize_from_memory (ptr, (IntPtr)data.Length));
		}
	}

	/// <summary>Deserializes a picture from serialized data.</summary>
	/// <param name="data">The GfxData object containing the serialized picture.</param>
	/// <returns>The deserialized picture, or <see langword="null" /> if deserialization fails.</returns>
	/// <remarks />
	public static GfxPicture Deserialize (GfxData data)
	{
		if (data == null)
			throw new ArgumentNullException (nameof (data));

		var picture = GetObject (SkiaApi.sk_picture_deserialize_from_data (data.Handle));
		GC.KeepAlive (data);
		return picture;
	}

	/// <summary>Deserializes a picture from a .NET stream.</summary>
	/// <param name="stream">The .NET stream containing the serialized picture.</param>
	/// <returns>The deserialized picture, or <see langword="null" /> if deserialization fails.</returns>
	/// <remarks />
	public static GfxPicture Deserialize (Stream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		using var managed = new GfxManagedStream (stream);
		return Deserialize (managed);
	}

	/// <summary>Deserializes a picture from a stream.</summary>
	/// <param name="stream">The GfxStream containing the serialized picture.</param>
	/// <returns>The deserialized picture, or <see langword="null" /> if deserialization fails.</returns>
	/// <remarks />
	public static GfxPicture Deserialize (GfxStream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		var picture = GetObject (SkiaApi.sk_picture_deserialize_from_stream (stream.Handle));
		GC.KeepAlive (stream);
		return picture;
	}

	//

	internal static GfxPicture GetObject (IntPtr handle, bool owns = true, bool unrefExisting = true) =>
		GetOrAddObject (handle, owns, unrefExisting, (h, o) => new GfxPicture (h, o));
}
