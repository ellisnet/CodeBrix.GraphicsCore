// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>
/// Represents a typeface (font face) identified by family name and style parameters.
/// </summary>
public class GfxTypeface : ICloneable, IDeepCloneable<GfxTypeface>
{
    /// <summary>Gets the font family name.</summary>
    public string FamilyName { get; private set; }
    /// <summary>Gets the font weight.</summary>
    public GfxFontStyleWeight FontWeight { get; private set; }
    /// <summary>Gets the font width.</summary>
    public GfxFontStyleWidth FontWidth { get; private set; }
    /// <summary>Gets the font slant.</summary>
    public GfxFontStyleSlant FontSlant { get; private set; }

    private GfxTypeface()
    {
    }

    /// <summary>
    /// Creates a typeface from the specified family name and style parameters.
    /// </summary>
    /// <param name="familyName">The font family name.</param>
    /// <param name="weight">The font weight.</param>
    /// <param name="width">The font width.</param>
    /// <param name="slant">The font slant.</param>
    /// <returns>A new <see cref="GfxTypeface"/>.</returns>
    public static GfxTypeface FromFamilyName(
        string familyName,
        GfxFontStyleWeight weight,
        GfxFontStyleWidth width,
        GfxFontStyleSlant slant)
    {
        return new()
        {
            FamilyName = familyName,
            FontWeight = weight,
            FontWidth = width,
            FontSlant = slant
        };
    }

    /// <summary>Creates a deep clone of this typeface.</summary>
    /// <returns>A new <see cref="GfxTypeface"/> that is a deep copy.</returns>
    public GfxTypeface Clone() => DeepClone(new CloneContext());

    /// <inheritdoc />
    public GfxTypeface DeepClone() => Clone();

    object ICloneable.Clone() => Clone();

    internal GfxTypeface DeepClone(CloneContext context)
    {
        if (context.TryGet(this, out GfxTypeface existing))
        {
            return existing;
        }

        var clone = new GfxTypeface();
        context.Add(this, clone);

        clone.FamilyName = FamilyName;
        clone.FontWeight = FontWeight;
        clone.FontWidth = FontWidth;
        clone.FontSlant = FontSlant;

        return clone;
    }
}
