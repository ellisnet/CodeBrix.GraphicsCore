// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Represents a positioned text blob containing text or glyphs at specified positions.
/// </summary>
public sealed class GfxTextBlob : ICloneable, IDeepCloneable<GfxTextBlob>
{
    /// <summary>Gets the text content, or <c>null</c> if glyphs are used.</summary>
    public string Text { get; private set; }
    /// <summary>Gets the glyph identifiers, or <c>null</c> if text is used.</summary>
    public ushort[] Glyphs { get; private set; }
    /// <summary>Gets the positions for each character or glyph.</summary>
    public GfxPoint[] Points { get; private set; }

    private GfxTextBlob()
    {
    }

    /// <summary>
    /// Creates a positioned text blob from text and point positions.
    /// </summary>
    /// <param name="text">The text content.</param>
    /// <param name="points">The position of each character.</param>
    /// <returns>A new <see cref="GfxTextBlob"/>.</returns>
    public static GfxTextBlob CreatePositioned(string text, GfxPoint[] points)
        => new() { Text = text, Points = points };

    /// <summary>
    /// Creates a positioned text blob from glyph identifiers and point positions.
    /// </summary>
    /// <param name="glyphs">The glyph identifiers.</param>
    /// <param name="points">The position of each glyph.</param>
    /// <returns>A new <see cref="GfxTextBlob"/>.</returns>
    public static GfxTextBlob CreatePositionedGlyphs(ushort[] glyphs, GfxPoint[] points)
        => new() { Glyphs = glyphs, Points = points };

    /// <summary>Creates a deep clone of this text blob.</summary>
    /// <returns>A new <see cref="GfxTextBlob"/> that is a deep copy.</returns>
    public GfxTextBlob Clone() => DeepClone(new CloneContext());

    /// <inheritdoc />
    public GfxTextBlob DeepClone() => Clone();

    object ICloneable.Clone() => Clone();

    internal GfxTextBlob DeepClone(CloneContext context)
    {
        if (context.TryGet(this, out GfxTextBlob existing))
        {
            return existing;
        }

        var clone = new GfxTextBlob();
        context.Add(this, clone);

        clone.Text = Text;
        clone.Glyphs = CloneHelpers.CloneArray(Glyphs, context);
        clone.Points = CloneHelpers.CloneArray(Points, context);

        return clone;
    }
}
