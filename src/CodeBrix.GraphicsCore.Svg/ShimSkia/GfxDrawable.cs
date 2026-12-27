// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Base class for drawable objects that can produce a <see cref="GfxPicture"/> snapshot.
/// </summary>
public abstract class GfxDrawable : ICloneable, IDeepCloneable<GfxDrawable>
{
    /// <summary>Gets the bounding rectangle of the drawable content.</summary>
    public GfxRect Bounds => OnGetBounds();

    /// <summary>Creates a snapshot picture of this drawable using its own bounds.</summary>
    /// <returns>A <see cref="GfxPicture"/> containing the drawn content.</returns>
    public GfxPicture Snapshot() => Snapshot(OnGetBounds());

    /// <summary>
    /// Creates a snapshot picture of this drawable using the specified bounds.
    /// </summary>
    /// <param name="bounds">The recording bounds.</param>
    /// <returns>A <see cref="GfxPicture"/> containing the drawn content.</returns>
    public GfxPicture Snapshot(GfxRect bounds)
    {
        var skPictureRecorder = new GfxPictureRecorder();
        var skCanvas = skPictureRecorder.BeginRecording(bounds);
        OnDraw(skCanvas);
        return skPictureRecorder.EndRecording();
    }

    /// <summary>Called to draw the content onto a canvas.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    protected virtual void OnDraw(GfxCanvas canvas)
    {
    }

    /// <summary>Called to compute the bounding rectangle.</summary>
    /// <returns>The bounding rectangle.</returns>
    protected virtual GfxRect OnGetBounds() => GfxRect.Empty;

    /// <summary>Creates a deep clone of this drawable.</summary>
    /// <returns>A new <see cref="GfxDrawable"/> that is a deep copy.</returns>
    public abstract GfxDrawable Clone();

    /// <inheritdoc />
    public virtual GfxDrawable DeepClone() => Clone();

    object ICloneable.Clone() => Clone();
}
