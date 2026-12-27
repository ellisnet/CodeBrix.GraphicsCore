using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// Base

/// <summary>A run buffer that provides access to glyph data for a text run.</summary>
/// <remarks />
public unsafe class GfxRunBuffer
{
	internal readonly GfxRunBufferInternal internalBuffer;

	// The memory belongs to the builder, which must not be collected while the application still fills it.
	internal GfxTextBlobBuilder builder;

	internal GfxRunBuffer (GfxRunBufferInternal buffer, int size)
	{
		internalBuffer = buffer;
		Size = size;
	}

	/// <summary>Gets the number of glyphs in the run.</summary>
	/// <value>The number of glyphs in the run.</value>
	/// <remarks />
	public int Size { get; }

	/// <summary>Gets the span of glyph IDs for the run.</summary>
	/// <value>A span containing the glyph IDs.</value>
	/// <remarks />
	public Span<ushort> Glyphs => new (internalBuffer.glyphs, Size);

	/// <summary>Sets the glyph IDs for the run.</summary>
	/// <param name="glyphs">The glyph IDs to set.</param>
	/// <remarks />
	public void SetGlyphs (ReadOnlySpan<ushort> glyphs) => glyphs.CopyTo (Glyphs);

}

/// <summary>A run buffer for horizontally-positioned text where glyphs share a common Y coordinate.</summary>
/// <remarks />
public sealed unsafe class GfxHorizontalRunBuffer : GfxRunBuffer
{
	internal GfxHorizontalRunBuffer (GfxRunBufferInternal buffer, int size)
		: base (buffer, size)
	{
	}

	/// <summary>Gets the span of horizontal X positions for each glyph.</summary>
	/// <value>A span containing the horizontal positions.</value>
	/// <remarks />
	public Span<float> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the horizontal X positions for each glyph in the run.</summary>
	/// <param name="positions">The horizontal X positions to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<float> positions) => positions.CopyTo (Positions);

}

/// <summary>A run buffer for fully-positioned text where each glyph has an independent X and Y position.</summary>
/// <remarks />
public sealed unsafe class GfxPositionedRunBuffer : GfxRunBuffer
{
	internal GfxPositionedRunBuffer (GfxRunBufferInternal buffer, int size)
		: base (buffer, size)
	{
	}

	/// <summary>Gets the span of positions for each glyph.</summary>
	/// <value>A span containing the positions.</value>
	/// <remarks />
	public Span<GfxPoint> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the positions for each glyph in the run.</summary>
	/// <param name="positions">The positions to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<GfxPoint> positions) => positions.CopyTo (Positions);

}

/// <summary>A run buffer for text with rotation and scale transformations applied to each glyph.</summary>
/// <remarks />
public sealed unsafe class GfxRotationScaleRunBuffer : GfxRunBuffer
{
	internal GfxRotationScaleRunBuffer (GfxRunBufferInternal buffer, int size)
		: base (buffer, size)
	{
	}

	/// <summary>Gets the span of rotation-scale matrices for each glyph.</summary>
	/// <value>A span containing the rotation-scale matrices.</value>
	/// <remarks />
	public Span<GfxRotationScaleMatrix> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the rotation-scale matrices for each glyph in the run.</summary>
	/// <param name="positions">The rotation-scale matrices to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<GfxRotationScaleMatrix> positions) => positions.CopyTo (Positions);

}

// Text

/// <summary>A buffer for storing a text run with glyph IDs, positions, clusters, and text data.</summary>
/// <remarks />
public unsafe class GfxTextRunBuffer : GfxRunBuffer
{
	internal GfxTextRunBuffer (GfxRunBufferInternal buffer, int size, int textSize)
		: base (buffer, size)
	{
		TextSize = textSize;
	}

	/// <summary>Gets the size of the text buffer in bytes.</summary>
	/// <value>The size of the text buffer.</value>
	/// <remarks />
	public int TextSize { get; }

	/// <summary>Gets the span of UTF-8 encoded source text bytes for the run.</summary>
	/// <value>A span containing the UTF-8 text bytes.</value>
	/// <remarks />
	public Span<byte> Text => new (internalBuffer.utf8text, TextSize);

	/// <summary>Gets the span of cluster indices that map glyphs to their source text positions.</summary>
	/// <value>A span containing the cluster indices.</value>
	/// <remarks />
	public Span<uint> Clusters => new (internalBuffer.clusters, Size);

	/// <summary>Sets the source text bytes for the run.</summary>
	/// <param name="text">The UTF-8 encoded text bytes to set.</param>
	/// <remarks />
	public void SetText (ReadOnlySpan<byte> text) => text.CopyTo (Text);

	/// <summary>Sets the cluster indices that map glyphs to their source text positions.</summary>
	/// <param name="clusters">The cluster indices to set.</param>
	/// <remarks />
	public void SetClusters (ReadOnlySpan<uint> clusters) => clusters.CopyTo (Clusters);
}

/// <summary>A buffer for horizontally-positioned text runs with cluster and text data.</summary>
/// <remarks />
public sealed unsafe class GfxHorizontalTextRunBuffer : GfxTextRunBuffer
{
	internal GfxHorizontalTextRunBuffer (GfxRunBufferInternal buffer, int size, int textSize)
		: base (buffer, size, textSize)
	{
	}

	/// <summary>Gets the span of horizontal X positions for each glyph.</summary>
	/// <value>A span containing the horizontal positions.</value>
	/// <remarks />
	public Span<float> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the horizontal X positions for each glyph in the run.</summary>
	/// <param name="positions">The horizontal X positions to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<float> positions) => positions.CopyTo (Positions);
}

/// <summary>A buffer for fully-positioned text runs with cluster and text data.</summary>
/// <remarks />
public sealed unsafe class GfxPositionedTextRunBuffer : GfxTextRunBuffer
{
	internal GfxPositionedTextRunBuffer (GfxRunBufferInternal buffer, int size, int textSize)
		: base (buffer, size, textSize)
	{
	}

	/// <summary>Gets the span of positions for each glyph.</summary>
	/// <value>A span containing the positions.</value>
	/// <remarks />
	public Span<GfxPoint> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the positions for each glyph in the run.</summary>
	/// <param name="positions">The positions to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<GfxPoint> positions) => positions.CopyTo (Positions);
}

/// <summary>A buffer for storing a text run with rotation and scale transformations applied to each glyph.</summary>
/// <remarks />
public sealed unsafe class GfxRotationScaleTextRunBuffer : GfxTextRunBuffer
{
	internal GfxRotationScaleTextRunBuffer (GfxRunBufferInternal buffer, int size, int textSize)
		: base (buffer, size, textSize)
	{
	}

	/// <summary>Gets the span of rotation-scale matrices for each glyph in the run.</summary>
	/// <value>A span containing the rotation-scale matrices for positioning and transforming each glyph.</value>
	/// <remarks />
	public Span<GfxRotationScaleMatrix> Positions => new (internalBuffer.pos, Size);

	/// <summary>Sets the rotation-scale matrices for each glyph in the run.</summary>
	/// <param name="positions">The rotation-scale matrices to set for each glyph.</param>
	/// <remarks />
	public void SetPositions (ReadOnlySpan<GfxRotationScaleMatrix> positions) => positions.CopyTo (Positions);
}

// Raw / Struct

/// <summary>A raw run buffer providing direct access to glyph, position, cluster, and text data.</summary>
/// <typeparam name="T">The type of position data used for each glyph.</typeparam>
/// <remarks />
public unsafe readonly struct GfxRawRunBuffer<T>
{
	internal readonly GfxRunBufferInternal buffer;
	private readonly int size;
	private readonly int posSize;
	private readonly int textSize;

	internal GfxRawRunBuffer (GfxRunBufferInternal buffer, int size, int posSize, int textSize)
	{
		this.buffer = buffer;
		this.size = size;
		this.posSize = posSize;
		this.textSize = textSize;
	}

	/// <summary>Gets the span of glyph IDs for the run.</summary>
	/// <value>A span containing the glyph IDs.</value>
	/// <remarks />
	public Span<ushort> Glyphs => new (buffer.glyphs, size);

	/// <summary>Gets the span of positions for each glyph.</summary>
	/// <value>A span containing the positions of type T.</value>
	/// <remarks />
	public Span<T> Positions => new (buffer.pos, posSize);

	/// <summary>Gets the span of UTF-8 encoded source text bytes for the run.</summary>
	/// <value>A span containing the UTF-8 text bytes.</value>
	/// <remarks />
	public Span<byte> Text => new (buffer.utf8text, textSize);

	/// <summary>Gets the span of cluster indices that map glyphs to their source text positions.</summary>
	/// <value>A span containing the cluster indices.</value>
	/// <remarks />
	public Span<uint> Clusters => new (buffer.clusters, size);
}
