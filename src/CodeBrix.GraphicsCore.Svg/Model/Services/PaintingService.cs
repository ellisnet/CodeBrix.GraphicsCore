// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Primitives;

namespace CodeBrix.GraphicsCore.Svg.Model.Services; //Was previously: namespace Svg.Model.Services;

internal static class PaintingService
{
    internal static float AdjustSvgOpacity(float opacity)
    {
        return Math.Min(Math.Max(opacity, 0), 1);
    }

    internal static byte CombineWithOpacity(byte alpha, float opacity)
    {
        return (byte)Math.Round(opacity * (alpha / 255.0) * 255);
    }

    internal static GfxColor GetColor(SvgColorServer SvgColorServer, float opacity, DrawAttributes ignoreAttributes)
    {
        var colour = SvgColorServer.ColorValue;
        var alpha = ignoreAttributes.HasFlag(DrawAttributes.Opacity) ?
            SvgColorServer.ColorValue.A :
            CombineWithOpacity(SvgColorServer.ColorValue.A, opacity);

        return new GfxColor(colour.R, colour.G, colour.B, alpha);
    }

    internal static GfxColor? GetColor(SvgElement svgVisualElement, SvgPaintServer server)
    {
        if (server is SvgDeferredPaintServer svgDeferredPaintServer)
        {
            server = SvgDeferredPaintServer.TryGet<SvgPaintServer>(svgDeferredPaintServer, svgVisualElement);
        }

        if (server is SvgColorServer stopColorSvgColorServer)
        {
            return GetColor(stopColorSvgColorServer, 1f, DrawAttributes.None);
        }

        return new GfxColor(0x00, 0x00, 0x00, 0xFF);
    }

    internal static bool IsAntialias(SvgElement svgElement)
    {
        return svgElement.ShapeRendering switch
        {
            SvgShapeRendering.Inherit => true,
            SvgShapeRendering.Auto => true,
            SvgShapeRendering.GeometricPrecision => true,
            SvgShapeRendering.OptimizeSpeed => false,
            SvgShapeRendering.CrispEdges => false,
            _ => true
        };
    }

    internal static bool IsValidFill(SvgElement svgElement)
    {
        var fill = svgElement.Fill;
        return fill is { }
            && fill != SvgPaintServer.None;
    }

    internal static bool IsValidStroke(SvgElement svgElement, GfxRect skBounds)
    {
        var stroke = svgElement.Stroke;
        var strokeWidth = svgElement.StrokeWidth;
        return stroke is { }
            && stroke != SvgPaintServer.None
            && strokeWidth.ToDeviceValue(UnitRenderingType.Other, svgElement, skBounds) > 0f;
    }

    internal static GfxPaint GetOpacityPaint(float opacity)
    {
        if (opacity < 1f)
        {
            return new GfxPaint
            {
                IsAntialias = true,
                Color = new GfxColor(255, 255, 255, (byte)Math.Round(opacity * 255)),
                Style = GfxPaintStyle.StrokeAndFill
            };
        }
        return default;
    }

    internal static GfxFontStyleWeight ToFontStyleWeight(SvgFontWeight svgFontWeight)
    {
        var fontWeight = GfxFontStyleWeight.Normal;

        switch (svgFontWeight)
        {
            // Inherit, Bolder and Lighter are resolved by ResolveFontWeight before.
            case SvgFontWeight.W100:
                fontWeight = GfxFontStyleWeight.Thin;
                break;

            case SvgFontWeight.W200:
                fontWeight = GfxFontStyleWeight.ExtraLight;
                break;

            case SvgFontWeight.W300:
                fontWeight = GfxFontStyleWeight.Light;
                break;

            case SvgFontWeight.Normal:
            case SvgFontWeight.W400:
                fontWeight = GfxFontStyleWeight.Normal;
                break;

            case SvgFontWeight.W500:
                fontWeight = GfxFontStyleWeight.Medium;
                break;

            case SvgFontWeight.W600:
                fontWeight = GfxFontStyleWeight.SemiBold;
                break;

            case SvgFontWeight.Bold:
            case SvgFontWeight.W700:
                fontWeight = GfxFontStyleWeight.Bold;
                break;

            case SvgFontWeight.W800:
                fontWeight = GfxFontStyleWeight.ExtraBold;
                break;

            case SvgFontWeight.W900:
                fontWeight = GfxFontStyleWeight.Black;
                break;
        }

        return fontWeight;
    }

    internal static SvgFontWeight ResolveFontWeight(SvgElement svgElement, SvgFontWeight requestedWeight)
    {
        svgElement = GetDeclaringElement(svgElement, "font-weight", requestedWeight);
        if (requestedWeight == SvgFontWeight.Inherit)
        {
            return GetComputedFontWeight(svgElement.Parent);
        }

        if (requestedWeight == SvgFontWeight.Bolder)
        {
            return NormalizeRelativeFontWeight(GetComputedFontWeight(svgElement.Parent)) switch
            {
                SvgFontWeight.W100 => SvgFontWeight.Normal,
                SvgFontWeight.W200 => SvgFontWeight.Normal,
                SvgFontWeight.W300 => SvgFontWeight.Normal,
                SvgFontWeight.W400 => SvgFontWeight.Bold,
                SvgFontWeight.W500 => SvgFontWeight.Bold,
                SvgFontWeight.W600 => SvgFontWeight.W900,
                SvgFontWeight.W700 => SvgFontWeight.W900,
                SvgFontWeight.W800 => SvgFontWeight.W900,
                SvgFontWeight.W900 => SvgFontWeight.W900,
                _ => SvgFontWeight.Bold
            };
        }

        if (requestedWeight == SvgFontWeight.Lighter)
        {
            return NormalizeRelativeFontWeight(GetComputedFontWeight(svgElement.Parent)) switch
            {
                SvgFontWeight.W100 => SvgFontWeight.W100,
                SvgFontWeight.W200 => SvgFontWeight.W100,
                SvgFontWeight.W300 => SvgFontWeight.W100,
                SvgFontWeight.W400 => SvgFontWeight.W100,
                SvgFontWeight.W500 => SvgFontWeight.W100,
                SvgFontWeight.W600 => SvgFontWeight.Normal,
                SvgFontWeight.W700 => SvgFontWeight.Normal,
                SvgFontWeight.W800 => SvgFontWeight.Bold,
                SvgFontWeight.W900 => SvgFontWeight.Bold,
                _ => SvgFontWeight.Normal
            };
        }

        return requestedWeight;
    }

    // A relative value is relative to the parent of the element that has it, and what is inherited is the result.
    //was previously: an element that inherits "bolder" was taken for one that has it, so each level of tspan was
    // bolder than the one around it
    private static SvgElement GetDeclaringElement<T>(SvgElement svgElement, string name, T value)
        where T : struct, Enum
    {
        for (var current = svgElement; current is not null; current = current.Parent)
        {
            if (current.Attributes.TryGetValue(name, out var declared) && declared is T declaredValue)
            {
                return declaredValue.Equals(value) ? current : svgElement;
            }
        }

        return svgElement;
    }

    private static SvgFontWeight GetComputedFontWeight(SvgElement svgElement)
    {
        if (svgElement is null)
        {
            return SvgFontWeight.Normal;
        }

        return NormalizeRelativeFontWeight(ResolveFontWeight(svgElement, svgElement.FontWeight));
    }

    private static SvgFontWeight NormalizeRelativeFontWeight(SvgFontWeight fontWeight)
    {
        return fontWeight switch
        {
            SvgFontWeight.Normal => SvgFontWeight.W400,
            SvgFontWeight.Bold => SvgFontWeight.W700,
            _ => fontWeight
        };
    }

    // SVG 1.1, 10.10 and CSS 2: "wider" and "narrower" are one step from the width of the parent.
    //was previously: "wider", "narrower" and "inherit" gave the normal width
    internal static SvgFontStretch ResolveFontStretch(SvgElement svgElement, SvgFontStretch requestedStretch)
    {
        if (requestedStretch is not (SvgFontStretch.Inherit or SvgFontStretch.Wider or SvgFontStretch.Narrower))
        {
            return requestedStretch;
        }

        var parent = GetDeclaringElement(svgElement, "font-stretch", requestedStretch).Parent;
        var parentStretch = parent is null ? SvgFontStretch.Normal : ResolveFontStretch(parent, parent.FontStretch);
        return (requestedStretch, parentStretch) switch
        {
            (SvgFontStretch.Wider, SvgFontStretch.UltraCondensed) => SvgFontStretch.ExtraCondensed,
            (SvgFontStretch.Wider, SvgFontStretch.ExtraCondensed) => SvgFontStretch.Condensed,
            (SvgFontStretch.Wider, SvgFontStretch.Condensed) => SvgFontStretch.SemiCondensed,
            (SvgFontStretch.Wider, SvgFontStretch.SemiCondensed) => SvgFontStretch.Normal,
            (SvgFontStretch.Wider, SvgFontStretch.Normal) => SvgFontStretch.SemiExpanded,
            (SvgFontStretch.Wider, SvgFontStretch.SemiExpanded) => SvgFontStretch.Expanded,
            (SvgFontStretch.Wider, SvgFontStretch.Expanded) => SvgFontStretch.ExtraExpanded,
            (SvgFontStretch.Wider, SvgFontStretch.ExtraExpanded) => SvgFontStretch.UltraExpanded,
            (SvgFontStretch.Narrower, SvgFontStretch.UltraExpanded) => SvgFontStretch.ExtraExpanded,
            (SvgFontStretch.Narrower, SvgFontStretch.ExtraExpanded) => SvgFontStretch.Expanded,
            (SvgFontStretch.Narrower, SvgFontStretch.Expanded) => SvgFontStretch.SemiExpanded,
            (SvgFontStretch.Narrower, SvgFontStretch.SemiExpanded) => SvgFontStretch.Normal,
            (SvgFontStretch.Narrower, SvgFontStretch.Normal) => SvgFontStretch.SemiCondensed,
            (SvgFontStretch.Narrower, SvgFontStretch.SemiCondensed) => SvgFontStretch.Condensed,
            (SvgFontStretch.Narrower, SvgFontStretch.Condensed) => SvgFontStretch.ExtraCondensed,
            (SvgFontStretch.Narrower, SvgFontStretch.ExtraCondensed) => SvgFontStretch.UltraCondensed,
            _ => parentStretch // "inherit", and the two ends of the scale
        };
    }

    internal static GfxFontStyleWidth ToFontStyleWidth(SvgFontStretch svgFontStretch)
    {
        var fontWidth = GfxFontStyleWidth.Normal;

        switch (svgFontStretch)
        {
            // Inherit, Wider and Narrower are resolved by ResolveFontStretch before.
            case SvgFontStretch.Normal:
                fontWidth = GfxFontStyleWidth.Normal;
                break;

            case SvgFontStretch.UltraCondensed:
                fontWidth = GfxFontStyleWidth.UltraCondensed;
                break;

            case SvgFontStretch.ExtraCondensed:
                fontWidth = GfxFontStyleWidth.ExtraCondensed;
                break;

            case SvgFontStretch.Condensed:
                fontWidth = GfxFontStyleWidth.Condensed;
                break;

            case SvgFontStretch.SemiCondensed:
                fontWidth = GfxFontStyleWidth.SemiCondensed;
                break;

            case SvgFontStretch.SemiExpanded:
                fontWidth = GfxFontStyleWidth.SemiExpanded;
                break;

            case SvgFontStretch.Expanded:
                fontWidth = GfxFontStyleWidth.Expanded;
                break;

            case SvgFontStretch.ExtraExpanded:
                fontWidth = GfxFontStyleWidth.ExtraExpanded;
                break;

            case SvgFontStretch.UltraExpanded:
                fontWidth = GfxFontStyleWidth.UltraExpanded;
                break;
        }

        return fontWidth;
    }

    internal static bool IsRightToLeft(SvgTextBase svgText)
    {
        for (SvgElement current = svgText; current is not null; current = current.Parent)
        {
            if (current.TryGetAttribute("direction", out var direction) &&
                !string.IsNullOrWhiteSpace(direction))
            {
                return direction.Equals("rtl", StringComparison.OrdinalIgnoreCase);
            }

            //was previously: writing-mode "rl" and "rl-tb" gave the text the right-to-left direction too, as SVG 1.1, 10.7.2 has it.
            // CSS Writing Modes reads both as horizontal text, whose direction is the one of "direction"
        }

        return false;
    }

    internal static bool IsVerticalWritingMode(SvgTextBase svgText)
    {
        for (SvgElement current = svgText; current is not null; current = current.Parent)
        {
            if (current is SvgTextSpan &&
                current.TryGetAttribute("writing-mode", out _))
            {
                continue;
            }

            if (!current.TryGetAttribute("writing-mode", out var writingMode) ||
                string.IsNullOrWhiteSpace(writingMode))
            {
                continue;
            }

            return writingMode.Trim().ToLowerInvariant() is "tb" or "tb-rl" or "vertical-rl" or "vertical-lr";
        }

        return false;
    }

    internal static GfxTextAlign ToTextAlign(SvgTextAnchor textAnchor, bool isRightToLeft)
    {
        return textAnchor switch
        {
            SvgTextAnchor.Middle => GfxTextAlign.Center,
            SvgTextAnchor.End => isRightToLeft ? GfxTextAlign.Left : GfxTextAlign.Right,
            _ => isRightToLeft ? GfxTextAlign.Right : GfxTextAlign.Left,
        };
    }

    internal static GfxFontStyleSlant ToFontStyleSlant(SvgFontStyle fontStyle)
    {
        return fontStyle switch
        {
            SvgFontStyle.Oblique => GfxFontStyleSlant.Oblique,
            SvgFontStyle.Italic => GfxFontStyleSlant.Italic,
            _ => GfxFontStyleSlant.Upright,
        };
    }

    private static void SetTypeface(SvgTextBase svgText, GfxPaint skPaint)
    {
        var fontFamily = svgText.FontFamily;
        var fontWeight = ToFontStyleWeight(ResolveFontWeight(svgText, svgText.FontWeight));
        var fontWidth = ToFontStyleWidth(ResolveFontStretch(svgText, svgText.FontStretch));
        var fontStyle = ToFontStyleSlant(svgText.FontStyle);
        skPaint.Typeface = GfxTypeface.FromFamilyName(fontFamily, fontWeight, fontWidth, fontStyle);
    }

    internal static void SetPaintText(SvgTextBase svgText, GfxRect skBounds, GfxPaint skPaint)
    {
        skPaint.LcdRenderText = true;
        skPaint.SubpixelText = true;
        skPaint.TextEncoding = GfxTextEncoding.Utf16;

        var isVertical = IsVerticalWritingMode(svgText);
        skPaint.TextAlign = ToTextAlign(svgText.TextAnchor, isVertical ? false : IsRightToLeft(svgText));

        skPaint.TextSize = TransformsService.GetFontSize(svgText); //was previously: svgText.FontSize.ToDeviceValue(UnitRenderingType.Vertical, svgText, skBounds)

        SetTypeface(svgText, skPaint);
    }
}
