// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Collections.Generic;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Records drawing commands into a <see cref="GfxPicture"/>.
/// </summary>
public sealed class GfxPictureRecorder : ICloneable, IDeepCloneable<GfxPictureRecorder>
{
    /// <summary>Gets the recording bounds.</summary>
    public GfxRect CullRect { get; private set; }

    /// <summary>Gets the canvas that records drawing commands.</summary>
    public GfxCanvas RecordingCanvas { get; private set; }

    /// <summary>
    /// Begins recording drawing commands within the specified bounds.
    /// </summary>
    /// <param name="cullRect">The bounding rectangle for the recording.</param>
    /// <returns>A canvas to draw on.</returns>
    public GfxCanvas BeginRecording(GfxRect cullRect)
    {
        CullRect = cullRect;

        RecordingCanvas = new GfxCanvas(new List<CanvasCommand>(), GfxMatrix.Identity);

        return RecordingCanvas;
    }

    /// <summary>
    /// Finishes recording and returns the captured picture.
    /// </summary>
    /// <returns>A <see cref="GfxPicture"/> containing the recorded drawing commands.</returns>
    public GfxPicture EndRecording()
    {
        var picture = new GfxPicture(CullRect, RecordingCanvas?.Commands);

        CullRect = GfxRect.Empty;
        RecordingCanvas = null;

        return picture;
    }

    /// <summary>Creates a deep clone of this recorder.</summary>
    /// <returns>A new <see cref="GfxPictureRecorder"/> that is a deep copy.</returns>
    public GfxPictureRecorder Clone() => DeepClone(new CloneContext());

    /// <inheritdoc />
    public GfxPictureRecorder DeepClone() => Clone();

    object ICloneable.Clone() => Clone();

    internal GfxPictureRecorder DeepClone(CloneContext context)
    {
        if (context.TryGet(this, out GfxPictureRecorder existing))
        {
            return existing;
        }

        var clone = new GfxPictureRecorder();
        context.Add(this, clone);

        clone.CullRect = CullRect;
        clone.RecordingCanvas = RecordingCanvas?.DeepClone(context);

        return clone;
    }
}
