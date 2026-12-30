#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents multiple text runs of glyphs and positions.</summary>
/// <remarks />
public unsafe class GfxTextBlob : GfxObject, IGfxNonVirtualReferenceCounted, IGfxSkipObjectRegistration
{
	internal GfxTextBlob (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlob" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlob" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	void IGfxNonVirtualReferenceCounted.ReferenceNative ()
	{
		SkiaApi.sk_textblob_ref (Handle);
		GC.KeepAlive (this);
	}

	void IGfxNonVirtualReferenceCounted.UnreferenceNative ()
	{
		SkiaApi.sk_textblob_unref (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Gets the conservative blob bounding box.</summary>
	/// <value>The bounding rectangle of the text blob.</value>
	/// <remarks />
	public GfxRect Bounds {
		get {
			GfxRect bounds;
			SkiaApi.sk_textblob_get_bounds (Handle, &bounds);
			GC.KeepAlive (this);
			return bounds;
		}
	}

	/// <summary>Gets the unique, non-zero value representing the text blob.</summary>
	/// <value>The unique identifier for this text blob.</value>
	/// <remarks />
	public uint UniqueId {
		get {
			var r = SkiaApi.sk_textblob_get_unique_id (Handle);
			GC.KeepAlive (this);
			return r;
		}
	}

	// Create

	/// <summary>Creates a new text blob from the specified text.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="origin">The origin point for the text blob.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? Create (string text, GfxFont font, GfxPoint origin = default) =>
		Create (text.AsSpan (), font, origin);

	/// <summary>Creates a new text blob from the specified text.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="origin">The origin point for the text blob.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? Create (ReadOnlySpan<char> text, GfxFont font, GfxPoint origin = default)
	{
		fixed (void* t = text) {
			return Create (t, text.Length * 2, GfxTextEncoding.Utf16, font, origin);
		}
	}

	/// <summary>Creates a new text blob from the specified encoded text pointer.</summary>
	/// <param name="text">A pointer to the encoded text data.</param>
	/// <param name="length">The length of the text data in bytes.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="origin">The origin point for the text blob.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? Create (IntPtr text, int length, GfxTextEncoding encoding, GfxFont font, GfxPoint origin = default) =>
		Create (text.AsReadOnlySpan (length), encoding, font, origin);

	/// <summary>Creates a new text blob from the specified encoded text.</summary>
	/// <param name="text">The encoded text bytes to shape and render.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="origin">The origin point for the text blob.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? Create (ReadOnlySpan<byte> text, GfxTextEncoding encoding, GfxFont font, GfxPoint origin = default)
	{
		fixed (void* t = text) {
			return Create (t, text.Length, encoding, font, origin);
		}
	}

	internal static GfxTextBlob? Create (void* text, int length, GfxTextEncoding encoding, GfxFont font, GfxPoint origin)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		var count = font.CountGlyphs (text, length, encoding);
		if (count <= 0)
			return null;

		using var builder = new GfxTextBlobBuilder ();
		var buffer = builder.AllocateRawPositionedRun (font, count);
		font.GetGlyphs (text, length, encoding, buffer.Glyphs);
		font.GetGlyphPositions (buffer.Glyphs, buffer.Positions, origin);
		return builder.Build ();
	}

	// CreateHorizontal

	/// <summary>Creates a new horizontally-positioned text blob.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The horizontal X positions for each glyph.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateHorizontal (string text, GfxFont font, ReadOnlySpan<float> positions, float y) =>
		CreateHorizontal (text.AsSpan (), font, positions, y);

	/// <summary>Creates a new horizontally-positioned text blob.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The horizontal X positions for each glyph.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateHorizontal (ReadOnlySpan<char> text, GfxFont font, ReadOnlySpan<float> positions, float y)
	{
		fixed (void* t = text) {
			return CreateHorizontal (t, text.Length * 2, GfxTextEncoding.Utf16, font, positions, y);
		}
	}

	/// <summary>Creates a new horizontally-positioned text blob from encoded text pointer.</summary>
	/// <param name="text">A pointer to the encoded text data.</param>
	/// <param name="length">The length of the text data in bytes.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The horizontal X positions for each glyph.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateHorizontal (IntPtr text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<float> positions, float y) =>
		CreateHorizontal (text.AsReadOnlySpan (length), encoding, font, positions, y);

	/// <summary>Creates a new horizontally-positioned text blob from encoded text.</summary>
	/// <param name="text">The encoded text bytes to shape and render.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The horizontal X positions for each glyph.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateHorizontal (ReadOnlySpan<byte> text, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<float> positions, float y)
	{
		fixed (void* t = text) {
			return CreateHorizontal (t, text.Length, encoding, font, positions, y);
		}
	}

	internal static GfxTextBlob? CreateHorizontal (void* text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<float> positions, float y)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		var count = font.CountGlyphs (text, length, encoding);
		if (count <= 0)
			return null;

		using var builder = new GfxTextBlobBuilder ();
		var buffer = builder.AllocateRawHorizontalRun (font, count, y);
		font.GetGlyphs (text, length, encoding, buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		return builder.Build ();
	}

	// CreatePositioned

	/// <summary>Creates a new fully-positioned text blob.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreatePositioned (string text, GfxFont font, ReadOnlySpan<GfxPoint> positions) =>
		CreatePositioned (text.AsSpan (), font, positions);

	/// <summary>Creates a new fully-positioned text blob.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreatePositioned (ReadOnlySpan<char> text, GfxFont font, ReadOnlySpan<GfxPoint> positions)
	{
		fixed (void* t = text) {
			return CreatePositioned (t, text.Length * 2, GfxTextEncoding.Utf16, font, positions);
		}
	}

	/// <summary>Creates a new fully-positioned text blob from encoded text pointer.</summary>
	/// <param name="text">A pointer to the encoded text data.</param>
	/// <param name="length">The length of the text data in bytes.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreatePositioned (IntPtr text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxPoint> positions) =>
		CreatePositioned (text.AsReadOnlySpan (length), encoding, font, positions);

	/// <summary>Creates a new fully-positioned text blob from encoded text.</summary>
	/// <param name="text">The encoded text bytes to shape and render.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreatePositioned (ReadOnlySpan<byte> text, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxPoint> positions)
	{
		fixed (void* t = text) {
			return CreatePositioned (t, text.Length, encoding, font, positions);
		}
	}

	internal static GfxTextBlob? CreatePositioned (void* text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxPoint> positions)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		var count = font.CountGlyphs (text, length, encoding);
		if (count <= 0)
			return null;

		using var builder = new GfxTextBlobBuilder ();
		var buffer = builder.AllocateRawPositionedRun (font, count);
		font.GetGlyphs (text, length, encoding, buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		return builder.Build ();
	}

	// CreateRotationScale

	/// <summary>Creates a new text blob with rotation and scale transformations for each glyph.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The rotation-scale matrices for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateRotationScale (string text, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions) =>
		CreateRotationScale (text.AsSpan (), font, positions);

	/// <summary>Creates a new text blob with rotation and scale transformations for each glyph.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The rotation-scale matrices for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateRotationScale (ReadOnlySpan<char> text, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions)
	{
		fixed (void* t = text) {
			return CreateRotationScale (t, text.Length * 2, GfxTextEncoding.Utf16, font, positions);
		}
	}

	/// <summary>Creates a new text blob with rotation and scale transformations from encoded text pointer.</summary>
	/// <param name="text">A pointer to the encoded text data.</param>
	/// <param name="length">The length of the text data in bytes.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The rotation-scale matrices for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateRotationScale (IntPtr text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions) =>
		CreateRotationScale (text.AsReadOnlySpan (length), encoding, font, positions);

	/// <summary>Creates a new text blob with rotation and scale transformations from encoded text.</summary>
	/// <param name="text">The encoded text bytes to shape and render.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="positions">The rotation-scale matrices for each glyph.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks />
	public static GfxTextBlob? CreateRotationScale (ReadOnlySpan<byte> text, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions)
	{
		fixed (void* t = text) {
			return CreateRotationScale (t, text.Length, encoding, font, positions);
		}
	}

	internal static GfxTextBlob? CreateRotationScale (void* text, int length, GfxTextEncoding encoding, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		var count = font.CountGlyphs (text, length, encoding);
		if (count <= 0)
			return null;

		using var builder = new GfxTextBlobBuilder ();
		var buffer = builder.AllocateRotationScaleRun (font, count);
		font.GetGlyphs (text, length, encoding, buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		return builder.Build ();
	}

	// CreatePathPositioned

	/// <summary>Creates a new text blob positioned along a path.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="path">The path along which the text is positioned.</param>
	/// <param name="textAlign">The alignment of the text along the path.</param>
	/// <param name="origin">The starting point along the path.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public static GfxTextBlob? CreatePathPositioned (string text, GfxFont font, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left, GfxPoint origin = default) =>
		CreatePathPositioned (text.AsSpan (), font, path, textAlign, origin);

	/// <summary>Creates a new text blob positioned along a path.</summary>
	/// <param name="text">The text to shape and render.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="path">The path along which the text is positioned.</param>
	/// <param name="textAlign">The alignment of the text along the path.</param>
	/// <param name="origin">The starting point along the path.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public static GfxTextBlob? CreatePathPositioned (ReadOnlySpan<char> text, GfxFont font, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left, GfxPoint origin = default)
	{
		fixed (void* t = text) {
			return CreatePathPositioned (t, text.Length * 2, GfxTextEncoding.Utf16, font, path, textAlign, origin);
		}
	}

	/// <summary>Creates a new text blob positioned along a path from encoded text pointer.</summary>
	/// <param name="text">A pointer to the encoded text data.</param>
	/// <param name="length">The length of the text data in bytes.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="path">The path along which the text is positioned.</param>
	/// <param name="textAlign">The alignment of the text along the path.</param>
	/// <param name="origin">The starting point along the path.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public static GfxTextBlob? CreatePathPositioned (IntPtr text, int length, GfxTextEncoding encoding, GfxFont font, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left, GfxPoint origin = default) =>
		CreatePathPositioned (text.AsReadOnlySpan (length), encoding, font, path, textAlign, origin);

	/// <summary>Creates a new text blob positioned along a path from encoded text.</summary>
	/// <param name="text">The encoded text bytes to shape and render.</param>
	/// <param name="encoding">The text encoding of the input text.</param>
	/// <param name="font">The font used to shape the text.</param>
	/// <param name="path">The path along which the text is positioned.</param>
	/// <param name="textAlign">The alignment of the text along the path.</param>
	/// <param name="origin">The starting point along the path.</param>
	/// <returns>A new text blob, or <see langword="null" /> if creation fails.</returns>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public static GfxTextBlob? CreatePathPositioned (ReadOnlySpan<byte> text, GfxTextEncoding encoding, GfxFont font, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left, GfxPoint origin = default)
	{
		fixed (void* t = text) {
			return CreatePathPositioned (t, text.Length, encoding, font, path, textAlign, origin);
		}
	}

	internal static GfxTextBlob? CreatePathPositioned (void* text, int length, GfxTextEncoding encoding, GfxFont font, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left, GfxPoint origin = default)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		var count = font.CountGlyphs (text, length, encoding);
		if (count <= 0)
			return null;

		// we use temporary arrays because we might only use part of the text
		using var glyphs = Utils.RentArray<ushort> (count);
		using var glyphWidths = Utils.RentArray<float> (glyphs.Length);
		using var glyphOffsets = Utils.RentArray<GfxPoint> (glyphs.Length);

		font.GetGlyphs (text, length, encoding, glyphs);
		font.GetGlyphWidths (glyphs, glyphWidths, Span<GfxRect>.Empty);
		font.GetGlyphPositions (glyphs, glyphOffsets, origin);

		using var builder = new GfxTextBlobBuilder ();
		builder.AddPathPositionedRun (glyphs, font, glyphWidths, glyphOffsets, path, textAlign);
		return builder.Build ();
	}

	// GetIntercepts

	/// <summary>Returns the intervals that intersect the specified bounds.</summary>
	/// <param name="upperBounds">The upper Y bound of the horizontal band.</param>
	/// <param name="lowerBounds">The lower Y bound of the horizontal band.</param>
	/// <param name="paint">Optional paint used to modify the text blob's intercepts.</param>
	/// <returns>An array of intercept pairs (start, end) for the horizontal band.</returns>
	/// <remarks />
	public float[] GetIntercepts (float upperBounds, float lowerBounds, GfxPaint? paint = null)
	{
		var n = CountIntercepts (upperBounds, lowerBounds, paint);
		var intervals = new float[n];
		GetIntercepts (upperBounds, lowerBounds, intervals, paint);
		return intervals;
	}

	/// <summary>Fills the intervals span with the intercepts that intersect the specified bounds.</summary>
	/// <param name="upperBounds">The upper Y bound of the horizontal band.</param>
	/// <param name="lowerBounds">The lower Y bound of the horizontal band.</param>
	/// <param name="intervals">The span to receive the intercept pairs (start, end).</param>
	/// <param name="paint">Optional paint used to modify the text blob's intercepts.</param>
	/// <remarks />
	public void GetIntercepts (float upperBounds, float lowerBounds, Span<float> intervals, GfxPaint? paint = null)
	{
		var bounds = stackalloc float[2];
		bounds[0] = upperBounds;
		bounds[1] = lowerBounds;
		fixed (float* i = intervals) {
			SkiaApi.sk_textblob_get_intercepts (Handle, bounds, i, paint?.Handle ?? IntPtr.Zero);
			GC.KeepAlive (paint);
			GC.KeepAlive (this);
		}
	}

	// CountIntercepts

	/// <summary>Returns the number of intervals that intersect the specified bounds.</summary>
	/// <param name="upperBounds">The upper Y bound of the horizontal band.</param>
	/// <param name="lowerBounds">The lower Y bound of the horizontal band.</param>
	/// <param name="paint">Optional paint used to modify the text blob's intercepts.</param>
	/// <returns>The number of intercepts.</returns>
	/// <remarks />
	public int CountIntercepts (float upperBounds, float lowerBounds, GfxPaint? paint = null)
	{
		var bounds = stackalloc float[2];
		bounds[0] = upperBounds;
		bounds[1] = lowerBounds;
		var result = SkiaApi.sk_textblob_get_intercepts (Handle, bounds, null, paint?.Handle ?? IntPtr.Zero);
		GC.KeepAlive (paint);
		GC.KeepAlive (this);
		return result;
	}

	//

	internal static GfxTextBlob? GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxTextBlob (handle, true);
}

/// <summary>A builder object that is used to create a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlob" />.</summary>
/// <remarks />
public unsafe class GfxTextBlobBuilder : GfxObject, IGfxSkipObjectRegistration
{
	// The builders with a run that the application may still fill through a GfxRawRunBuffer. That struct has only pointers
	// into the memory of the builder, so the builder must not be collected before it makes the blob or is disposed.
	private static readonly ConcurrentDictionary<GfxTextBlobBuilder, byte> withRuns = new (ReferenceEqualityComparer.Instance);

	internal GfxTextBlobBuilder (IntPtr x, bool owns)
		: base (x, owns)
	{
	}

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlobBuilder" />.</summary>
	/// <remarks />
	public GfxTextBlobBuilder ()
		: this (SkiaApi.sk_textblob_builder_new (), true)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlobBuilder" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlobBuilder" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing)
	{
		withRuns.TryRemove (this, out _);
		base.Dispose (disposing);
	}

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative ()
	{
		SkiaApi.sk_textblob_builder_delete (Handle);
		GC.KeepAlive (this);
	}

	// Build

	/// <summary>Create the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlob" /> from all the added runs.</summary>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxTextBlob" /> if there were runs, otherwise <see langword="null" />.</returns>
	/// <remarks />
	public GfxTextBlob? Build ()
	{
		var blob = SkiaApi.sk_textblob_builder_make (Handle);
		// The memory of the runs is the blob's now, or there was none.
		withRuns.TryRemove (this, out _);
		GC.KeepAlive (this);
		return GfxTextBlob.GetObject (blob);
	}

	// AddRun

	/// <summary>Adds a new run to the builder at the specified origin.</summary>
	/// <param name="glyphs">The glyph IDs for this run.</param>
	/// <param name="font">The font used for this run.</param>
	/// <param name="origin">The origin point for the run.</param>
	/// <remarks />
	public void AddRun (ReadOnlySpan<ushort> glyphs, GfxFont font, GfxPoint origin = default)
	{
		var buffer = NewPositionedRun (font, glyphs.Length);
		glyphs.CopyTo (buffer.Glyphs);
		font.GetGlyphPositions (buffer.Glyphs, buffer.Positions, origin);
		GC.KeepAlive (this);
	}

	// AddHorizontalRun

	/// <summary>Adds a new horizontally-positioned run to the builder.</summary>
	/// <param name="glyphs">The glyph IDs for this run.</param>
	/// <param name="font">The font used for this run.</param>
	/// <param name="positions">The horizontal X positions for each glyph.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <remarks />
	public void AddHorizontalRun (ReadOnlySpan<ushort> glyphs, GfxFont font, ReadOnlySpan<float> positions, float y)
	{
		var buffer = NewHorizontalRun (font, glyphs.Length, y);
		glyphs.CopyTo (buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		GC.KeepAlive (this);
	}

	// AddPositionedRun

	/// <summary>Adds a new fully-positioned run to the builder.</summary>
	/// <param name="glyphs">The glyph IDs for this run.</param>
	/// <param name="font">The font used for this run.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <remarks />
	public void AddPositionedRun (ReadOnlySpan<ushort> glyphs, GfxFont font, ReadOnlySpan<GfxPoint> positions)
	{
		var buffer = NewPositionedRun (font, glyphs.Length);
		glyphs.CopyTo (buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		GC.KeepAlive (this);
	}

	// AddRotationScaleRun 

	/// <summary>Adds a new run with rotation and scale transformations.</summary>
	/// <param name="glyphs">The glyph IDs for this run.</param>
	/// <param name="font">The font used for this run.</param>
	/// <param name="positions">The positions for each glyph.</param>
	/// <remarks />
	public void AddRotationScaleRun (ReadOnlySpan<ushort> glyphs, GfxFont font, ReadOnlySpan<GfxRotationScaleMatrix> positions)
	{
		var buffer = NewRotationScaleRun (font, glyphs.Length);
		glyphs.CopyTo (buffer.Glyphs);
		positions.CopyTo (buffer.Positions);
		GC.KeepAlive (this);
	}

	// AddPathPositionedRun

	/// <summary>Adds a new run positioned along a path.</summary>
	/// <param name="glyphs">The glyph IDs for this run.</param>
	/// <param name="font">The font used for this run.</param>
	/// <param name="glyphWidths">The widths for each glyph.</param>
	/// <param name="glyphOffsets">The offsets for each glyph.</param>
	/// <param name="path">The path along which glyphs are positioned.</param>
	/// <param name="textAlign">The text alignment along the path.</param>
	/// <remarks>The text follows the first contour of the path only. A path with several contours needs a call for each.</remarks>
	public void AddPathPositionedRun (ReadOnlySpan<ushort> glyphs, GfxFont font, ReadOnlySpan<float> glyphWidths, ReadOnlySpan<GfxPoint> glyphOffsets, GfxPath path, GfxTextAlign textAlign = GfxTextAlign.Left)
	{
		using var pathMeasure = new GfxPathMeasure (path);

		var contourLength = pathMeasure.Length;

		var textLength = glyphOffsets[glyphs.Length - 1].X + glyphWidths[glyphs.Length - 1];
		var alignment = (int)textAlign * 0.5f;
		var startOffset = glyphOffsets[0].X + (contourLength - textLength) * alignment;

		var firstGlyphIndex = 0;
		var pathGlyphCount = 0;

		using var glyphTransforms = Utils.RentArray<GfxRotationScaleMatrix> (glyphs.Length);

		// TODO: deal with multiple contours?
		for (var index = 0; index < glyphOffsets.Length; index++) {
			var glyphOffset = glyphOffsets[index];
			var halfWidth = glyphWidths[index] * 0.5f;
			var pathOffset = startOffset + glyphOffset.X + halfWidth;

			// TODO: clip glyphs on both ends of paths
			if (pathOffset >= 0 && pathOffset < contourLength && pathMeasure.GetPositionAndTangent (pathOffset, out var position, out var tangent)) {
				if (pathGlyphCount == 0)
					firstGlyphIndex = index;

				var tx = tangent.X;
				var ty = tangent.Y;

				var px = position.X;
				var py = position.Y;

				// horizontally offset the position using the tangent vector
				px -= tx * halfWidth;
				py -= ty * halfWidth;

				// vertically offset the position using the normal vector  (-ty, tx)
				var dy = glyphOffset.Y;
				px -= dy * ty;
				py += dy * tx;

				glyphTransforms.Span[pathGlyphCount++] = new GfxRotationScaleMatrix (tx, ty, px, py);
			}
		}

		var glyphSubset = glyphs.Slice (firstGlyphIndex, pathGlyphCount);
		var positions = glyphTransforms.Span.Slice (0, pathGlyphCount);

		AddRotationScaleRun (glyphSubset, font, positions);
	}

	// Allocate*

	private GfxRawRunBuffer<T> HandOut<T> (GfxRawRunBuffer<T> run)
	{
		withRuns.TryAdd (this, 0);
		return run;
	}

	// Allocate*Run

	/// <summary>Allocates a buffer for a run at a fixed origin.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="x">The horizontal X position for the origin.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph data.</returns>
	/// <remarks />
	public GfxRunBuffer AllocateRun (GfxFont font, int count, float x, float y, GfxRect? bounds = null)
	{
		var buffer = NewRun (font, count, x, y, bounds);
		return new GfxRunBuffer (buffer.buffer, count) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a run at the specified position.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="x">The horizontal X position for the origin.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<float> AllocateRawRun (GfxFont font, int count, float x, float y, GfxRect? bounds = null) =>
		HandOut (NewRun (font, count, x, y, bounds));

	private GfxRawRunBuffer<float> NewRun (GfxFont font, int count, float x, float y, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run (Handle, font.Handle, count, x, y, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run (Handle, font.Handle, count, x, y, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<float> (runbuffer, count, 0, 0);
	}

	/// <summary>Allocates a buffer for a run with text storage at the specified position.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="x">The horizontal X position for the origin.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph data.</returns>
	/// <remarks />
	public GfxTextRunBuffer AllocateTextRun (GfxFont font, int count, float x, float y, int textByteCount, GfxRect? bounds = null)
	{
		var buffer = NewTextRun (font, count, x, y, textByteCount, bounds);
		return new GfxTextRunBuffer (buffer.buffer, count, textByteCount) { builder = this };
	}

	/// <summary>Allocates a buffer for a rotation-scale run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="x">The horizontal X position for the origin.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and rotation-scale matrix data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<float> AllocateRawTextRun (GfxFont font, int count, float x, float y, int textByteCount, GfxRect? bounds = null) =>
		HandOut (NewTextRun (font, count, x, y, textByteCount, bounds));

	private GfxRawRunBuffer<float> NewTextRun (GfxFont font, int count, float x, float y, int textByteCount, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_text (Handle, font.Handle, count, x, y, textByteCount, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_text (Handle, font.Handle, count, x, y, textByteCount, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<float> (runbuffer, count, 0, textByteCount);
	}

	// Allocate*HorizontalRun

	/// <summary>Allocates a buffer for a horizontally-positioned run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxHorizontalRunBuffer AllocateHorizontalRun (GfxFont font, int count, float y, GfxRect? bounds = null)
	{
		var buffer = NewHorizontalRun (font, count, y, bounds);
		return new GfxHorizontalRunBuffer (buffer.buffer, count) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a horizontal run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph and X position data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<float> AllocateRawHorizontalRun (GfxFont font, int count, float y, GfxRect? bounds = null) =>
		HandOut (NewHorizontalRun (font, count, y, bounds));

	private GfxRawRunBuffer<float> NewHorizontalRun (GfxFont font, int count, float y, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_pos_h (Handle, font.Handle, count, y, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_pos_h (Handle, font.Handle, count, y, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<float> (runbuffer, count, count, 0);
	}

	/// <summary>Allocates a buffer for a fully-positioned run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxHorizontalTextRunBuffer AllocateHorizontalTextRun (GfxFont font, int count, float y, int textByteCount, GfxRect? bounds = null)
	{
		var buffer = NewHorizontalTextRun (font, count, y, textByteCount, bounds);
		return new GfxHorizontalTextRunBuffer (buffer.buffer, count, textByteCount) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a horizontally-positioned run with text storage.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="y">The vertical Y position for the text baseline.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw buffer containing glyph IDs, horizontal positions, and text data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<float> AllocateRawHorizontalTextRun (GfxFont font, int count, float y, int textByteCount, GfxRect? bounds = null) =>
		HandOut (NewHorizontalTextRun (font, count, y, textByteCount, bounds));

	private GfxRawRunBuffer<float> NewHorizontalTextRun (GfxFont font, int count, float y, int textByteCount, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_text_pos_h (Handle, font.Handle, count, y, textByteCount, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_text_pos_h (Handle, font.Handle, count, y, textByteCount, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<float> (runbuffer, count, count, textByteCount);

	}

	// AllocatePositionedRun

	/// <summary>Allocates a buffer for a fully-positioned run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxPositionedRunBuffer AllocatePositionedRun (GfxFont font, int count, GfxRect? bounds = null)
	{
		var buffer = NewPositionedRun (font, count, bounds);
		return new GfxPositionedRunBuffer (buffer.buffer, count) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a positioned run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<GfxPoint> AllocateRawPositionedRun (GfxFont font, int count, GfxRect? bounds = null) =>
		HandOut (NewPositionedRun (font, count, bounds));

	private GfxRawRunBuffer<GfxPoint> NewPositionedRun (GfxFont font, int count, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_pos (Handle, font.Handle, count, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_pos (Handle, font.Handle, count, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<GfxPoint> (runbuffer, count, count, 0);
	}

	/// <summary>Allocates a buffer for a positioned run with text storage.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxPositionedTextRunBuffer AllocatePositionedTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null)
	{
		var buffer = NewPositionedTextRun (font, count, textByteCount, bounds);
		return new GfxPositionedTextRunBuffer (buffer.buffer, count, textByteCount) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a positioned run with text storage.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<GfxPoint> AllocateRawPositionedTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null) =>
		HandOut (NewPositionedTextRun (font, count, textByteCount, bounds));

	private GfxRawRunBuffer<GfxPoint> NewPositionedTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_text_pos (Handle, font.Handle, count, textByteCount, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_text_pos (Handle, font.Handle, count, textByteCount, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<GfxPoint> (runbuffer, count, count, textByteCount);
	}

	// AllocateRotationScaleRun

	/// <summary>Allocates a buffer for a rotation-scale text run with cluster data.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A text run buffer for writing glyph, rotation-scale, cluster, and text data.</returns>
	/// <remarks />
	public GfxRotationScaleRunBuffer AllocateRotationScaleRun (GfxFont font, int count, GfxRect? bounds = null)
	{
		var buffer = NewRotationScaleRun (font, count, bounds);
		return new GfxRotationScaleRunBuffer (buffer.buffer, count) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a rotation-scale run.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph and rotation-scale matrix data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<GfxRotationScaleMatrix> AllocateRawRotationScaleRun (GfxFont font, int count, GfxRect? bounds = null) =>
		HandOut (NewRotationScaleRun (font, count, bounds));

	private GfxRawRunBuffer<GfxRotationScaleMatrix> NewRotationScaleRun (GfxFont font, int count, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_rsxform (Handle, font.Handle, count, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_rsxform (Handle, font.Handle, count, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<GfxRotationScaleMatrix> (runbuffer, count, count, 0);
	}

	/// <summary>Allocates a buffer for a positioned run with text storage.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A run buffer for writing glyph and position data.</returns>
	/// <remarks />
	public GfxRotationScaleTextRunBuffer AllocateRotationScaleTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null)
	{
		var buffer = NewRotationScaleTextRun (font, count, textByteCount, bounds);
		return new GfxRotationScaleTextRunBuffer (buffer.buffer, count, textByteCount) { builder = this };
	}

	/// <summary>Allocates a raw buffer for a rotation-scale run with text storage.</summary>
	/// <param name="font">The font used for this run.</param>
	/// <param name="count">The number of glyphs to allocate in the buffer.</param>
	/// <param name="textByteCount">The number of bytes to allocate for text storage.</param>
	/// <param name="bounds">Optional bounds for the run.</param>
	/// <returns>A raw run buffer for writing glyph and rotation-scale matrix data.</returns>
	/// <remarks />
	public GfxRawRunBuffer<GfxRotationScaleMatrix> AllocateRawRotationScaleTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null) =>
		HandOut (NewRotationScaleTextRun (font, count, textByteCount, bounds));

	private GfxRawRunBuffer<GfxRotationScaleMatrix> NewRotationScaleTextRun (GfxFont font, int count, int textByteCount, GfxRect? bounds = null)
	{
		if (font == null)
			throw new ArgumentNullException (nameof (font));

		GfxRunBufferInternal runbuffer;
		if (bounds is GfxRect b)
			SkiaApi.sk_textblob_builder_alloc_run_text_rsxform (Handle, font.Handle, count, textByteCount, &b, &runbuffer);
		else
			SkiaApi.sk_textblob_builder_alloc_run_text_rsxform (Handle, font.Handle, count, textByteCount, null, &runbuffer);

		GC.KeepAlive (font);
		GC.KeepAlive (this);
		return new GfxRawRunBuffer<GfxRotationScaleMatrix> (runbuffer, count, count, textByteCount);
	}
}
