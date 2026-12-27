using System;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

internal static class SvgSceneNodeBoundsService
{
    public static GfxRect GetRenderableBounds(SvgSceneNode node)
    {
        if (node is null)
        {
            return GfxRect.Empty;
        }

        var bounds = node.IsRenderable ? node.TransformedBounds : GfxRect.Empty;
        for (var i = 0; i < node.Children.Count; i++)
        {
            bounds = UnionNonEmpty(bounds, GetRenderableBounds(node.Children[i]));
        }

        return bounds;
    }

    public static GfxRect GetRenderablePaintBounds(SvgSceneNode node)
    {
        if (node is null)
        {
            return GfxRect.Empty;
        }

        var bounds = node.IsRenderable
            ? GetInflatedBounds(node, node.TransformedBounds)
            : GfxRect.Empty;

        for (var i = 0; i < node.Children.Count; i++)
        {
            bounds = UnionNonEmpty(bounds, GetRenderablePaintBounds(node.Children[i]));
        }

        return bounds;
    }

    public static GfxRect GetPixelAlignedBounds(GfxRect bounds)
    {
        if (bounds.IsEmpty)
        {
            return bounds;
        }

        var left = (float)Math.Floor(bounds.Left);
        var top = (float)Math.Floor(bounds.Top);
        var right = (float)Math.Ceiling(bounds.Right);
        var bottom = (float)Math.Ceiling(bounds.Bottom);

        if (right <= left || bottom <= top)
        {
            return bounds;
        }

        return GfxRect.Create(left, top, right - left, bottom - top);
    }

    public static GfxRect GetInflatedBounds(SvgSceneNode node, GfxRect bounds)
    {
        if (bounds.IsEmpty || node.StrokeWidth <= 0f)
        {
            return bounds;
        }

        var scaleX = Math.Sqrt((node.TotalTransform.ScaleX * node.TotalTransform.ScaleX) + (node.TotalTransform.SkewY * node.TotalTransform.SkewY));
        var scaleY = Math.Sqrt((node.TotalTransform.SkewX * node.TotalTransform.SkewX) + (node.TotalTransform.ScaleY * node.TotalTransform.ScaleY));
        var inflation = (float)(Math.Max(scaleX, scaleY) * node.StrokeWidth / 2f);
        if (inflation <= 0f)
        {
            return bounds;
        }

        bounds.Left -= inflation;
        bounds.Top -= inflation;
        bounds.Right += inflation;
        bounds.Bottom += inflation;
        return bounds;
    }

    public static GfxRect UnionNonEmpty(GfxRect current, GfxRect candidate)
    {
        if (candidate.IsEmpty)
        {
            return current;
        }

        return current.IsEmpty
            ? candidate
            : GfxRect.Union(current, candidate);
    }
}
