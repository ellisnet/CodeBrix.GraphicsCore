using System;
using System.Collections.Generic;
using System.Globalization;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

internal sealed class SvgSceneFilterSource : ISvgSceneFilterSource
{
    private readonly SvgSceneDocument _sceneDocument;
    private readonly SvgSceneNode _node;

    public SvgSceneFilterSource(SvgSceneDocument sceneDocument, SvgSceneNode node)
    {
        _sceneDocument = sceneDocument ?? throw new ArgumentNullException(nameof(sceneDocument));
        _node = node ?? throw new ArgumentNullException(nameof(node));
    }

    public GfxPicture SourceGraphic(GfxRect? clip)
    {
        return SvgSceneRenderer.RenderNodePicture(
            _sceneDocument,
            _node,
            clip,
            DrawAttributes.None, //was previously: DrawAttributes.Filter
            until: null,
            enableRootTransform: false,
            isSourceGraphic: true); //was previously: ignoreRootOpacity: true
    }

    public GfxPicture BackgroundImage(GfxRect? clip)
    {
        if (FindContainerParentBackground(_node, out var clipRect) is not { } containerNode)
        {
            return null;
        }

        var cullRect = clip ?? CreateLocalCullRect(_node.GeometryBounds);
        if (cullRect.IsEmpty)
        {
            return null;
        }

        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(cullRect);
        if (!clipRect.IsEmpty)
        {
            canvas.ClipRect(clipRect, GfxClipOperation.Intersect);
        }

        SvgSceneRenderer.RenderBackgroundToCanvas(_sceneDocument, containerNode, canvas, _node, enableTransform: false);
        return recorder.EndRecording();
    }

    public GfxPicture FillPaint(GfxRect? clip)
    {
        return RenderPaintPicture(_node.Fill, clip);
    }

    public GfxPicture StrokePaint(GfxRect? clip)
    {
        return RenderPaintPicture(_node.Stroke, clip);
    }

    private static SvgSceneNode FindContainerParentBackground(SvgSceneNode node, out GfxRect clipRect)
    {
        clipRect = GfxRect.Empty;

        for (var current = node.Parent; current is not null; current = current.Parent)
        {
            if (!current.CreatesBackgroundLayer)
            {
                continue;
            }

            if (current.BackgroundClip is { } backgroundClip)
            {
                clipRect = backgroundClip;
            }

            return current;
        }

        return null;
    }

    private static GfxRect CreateLocalCullRect(GfxRect bounds)
    {
        if (bounds.IsEmpty)
        {
            return GfxRect.Empty;
        }

        return GfxRect.Create(
            0f,
            0f,
            Math.Abs(bounds.Left) + bounds.Width,
            Math.Abs(bounds.Top) + bounds.Height);
    }

    private GfxPicture RenderPaintPicture(GfxPaint paint, GfxRect? clip)
    {
        if (paint is null)
        {
            return null;
        }

        var cullRect = clip ?? CreateLocalCullRect(_node.GeometryBounds);
        if (cullRect.IsEmpty)
        {
            return null;
        }

        var recorder = new GfxPictureRecorder();
        var canvas = recorder.BeginRecording(cullRect);

        // The FillPaint and StrokePaint images are the paint alone, without the shape (SVG 1.1, 15.7.2:
        // "conceptually infinite extent").
        //was previously: canvas.DrawPath(_node.HitTestPath, paint.DeepClone())
        var regionPaint = paint.DeepClone();
        regionPaint.Style = GfxPaintStyle.Fill;
        regionPaint.PathEffect = null;
        var region = new GfxPath();
        region.AddRect(cullRect);
        canvas.DrawPath(region, regionPaint);
        return recorder.EndRecording();
    }
}
