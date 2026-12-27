// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Represents paint settings used when drawing shapes, text, and images.
/// </summary>
public sealed class GfxPaint : ICloneable, IDeepCloneable<GfxPaint>
{
    /// <summary>Gets or sets whether to fill, stroke, or both.</summary>
    public GfxPaintStyle Style { get; set; } = GfxPaintStyle.Fill;

    /// <summary>Gets or sets whether anti-aliasing is enabled.</summary>
    public bool IsAntialias { get; set; } = false;

    /// <summary>Gets or sets whether dithering is enabled.</summary>
    public bool IsDither { get; set; } = false;

    /// <summary>Gets or sets the stroke width.</summary>
    public float StrokeWidth { get; set; } = 0;

    /// <summary>Gets or sets the stroke cap style.</summary>
    public GfxStrokeCap StrokeCap { get; set; } = GfxStrokeCap.Butt;

    /// <summary>Gets or sets the stroke join style.</summary>
    public GfxStrokeJoin StrokeJoin { get; set; } = GfxStrokeJoin.Miter;

    /// <summary>Gets or sets the stroke miter limit.</summary>
    public float StrokeMiter { get; set; } = 4;

    /// <summary>Gets or sets the typeface used for text rendering.</summary>
    public GfxTypeface Typeface { get; set; } = null;

    /// <summary>Gets or sets the text size in points.</summary>
    public float TextSize { get; set; } = 12;

    /// <summary>Gets or sets the text alignment.</summary>
    public GfxTextAlign TextAlign { get; set; } = GfxTextAlign.Left;

    /// <summary>Gets or sets whether LCD text rendering is enabled.</summary>
    public bool LcdRenderText { get; set; } = false;

    /// <summary>Gets or sets whether sub-pixel text positioning is enabled.</summary>
    public bool SubpixelText { get; set; } = false;

    /// <summary>Gets or sets the text encoding.</summary>
    public GfxTextEncoding TextEncoding { get; set; } = GfxTextEncoding.Utf8;

    /// <summary>Gets or sets the paint color.</summary>
    public GfxColor? Color { get; set; } = new GfxColor(0x00, 0x00, 0x00, 0xFF);

    /// <summary>Gets or sets the shader used for filling.</summary>
    public GfxShader Shader { get; set; } = null;

    /// <summary>Gets or sets the color filter applied to colors.</summary>
    public GfxColorFilter ColorFilter { get; set; } = null;

    /// <summary>Gets or sets the image filter applied during drawing.</summary>
    public GfxImageFilter ImageFilter { get; set; } = null;

    /// <summary>Gets or sets the path effect applied to strokes.</summary>
    public GfxPathEffect PathEffect { get; set; } = null;

    /// <summary>Gets or sets the blend mode used for compositing.</summary>
    public GfxBlendMode BlendMode { get; set; } = GfxBlendMode.SrcOver;

    /// <summary>Gets or sets the filter quality for image scaling.</summary>
    public GfxFilterQuality FilterQuality { get; set; } = GfxFilterQuality.None;

    /// <summary>Creates a deep clone of this paint.</summary>
    /// <returns>A new <see cref="GfxPaint"/> that is a deep copy.</returns>
    public GfxPaint Clone() => DeepClone(new CloneContext());

    /// <inheritdoc />
    public GfxPaint DeepClone() => Clone();

    object ICloneable.Clone() => Clone();

    internal GfxPaint DeepClone(CloneContext context)
    {
        if (context.TryGet(this, out GfxPaint existing))
        {
            return existing;
        }

        var clone = new GfxPaint();
        context.Add(this, clone);

        clone.Style = Style;
        clone.IsAntialias = IsAntialias;
        clone.IsDither = IsDither;
        clone.StrokeWidth = StrokeWidth;
        clone.StrokeCap = StrokeCap;
        clone.StrokeJoin = StrokeJoin;
        clone.StrokeMiter = StrokeMiter;
        clone.Typeface = Typeface?.DeepClone(context);
        clone.TextSize = TextSize;
        clone.TextAlign = TextAlign;
        clone.LcdRenderText = LcdRenderText;
        clone.SubpixelText = SubpixelText;
        clone.TextEncoding = TextEncoding;
        clone.Color = Color;
        clone.Shader = Shader?.DeepClone(context);
        clone.ColorFilter = ColorFilter?.DeepClone(context);
        clone.ImageFilter = ImageFilter?.DeepClone(context);
        clone.PathEffect = PathEffect?.DeepClone(context);
        clone.BlendMode = BlendMode;
        clone.FilterQuality = FilterQuality;

        return clone;
    }
}
