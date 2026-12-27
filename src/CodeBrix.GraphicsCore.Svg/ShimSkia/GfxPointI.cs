// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Represents a point in 2D space with integer coordinates.
/// </summary>
public readonly struct GfxPointI
{
    /// <summary>Gets the X coordinate.</summary>
    public int X { get; }

    /// <summary>Gets the Y coordinate.</summary>
    public int Y { get; }

    /// <summary>An empty point at the origin.</summary>
    public static readonly GfxPointI Empty;

    /// <summary>Gets a value indicating whether both coordinates are zero.</summary>
    public readonly bool IsEmpty => X == default && Y == default;

    /// <summary>
    /// Initializes a new <see cref="GfxPointI"/> with the specified coordinates.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    public GfxPointI(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <inheritdoc />
    public override string ToString()
        => FormattableString.Invariant($"{X}, {Y}");
}
