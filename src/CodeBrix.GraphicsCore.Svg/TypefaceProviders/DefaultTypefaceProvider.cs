// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Linq;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.TypefaceProviders; //Was previously: namespace Svg.Skia.TypefaceProviders;

/// <summary>
/// A typeface provider that resolves typefaces using <see cref="CodeBrix.GraphicsCore.Skia.GfxTypeface.FromFamilyName(string, CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight, CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth, CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant)"/>.
/// </summary>
public sealed class DefaultTypefaceProvider : ITypefaceProvider
{
    /// <summary>Characters trimmed from font family names during matching.</summary>
    public static readonly char[] s_fontFamilyTrim = { '\'' };

    private static bool IsGenericFamilyName(string familyName)
    {
        return familyName.Equals("serif", StringComparison.OrdinalIgnoreCase) ||
               familyName.Equals("sans-serif", StringComparison.OrdinalIgnoreCase) ||
               familyName.Equals("monospace", StringComparison.OrdinalIgnoreCase) ||
               familyName.Equals("cursive", StringComparison.OrdinalIgnoreCase) ||
               familyName.Equals("fantasy", StringComparison.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public CodeBrix.GraphicsCore.Skia.GfxTypeface FromFamilyName(string fontFamily, CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight fontWeight, CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth fontWidth, CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant fontStyle)
    {
        var skTypeface = default(CodeBrix.GraphicsCore.Skia.GfxTypeface);
        var fontFamilyNames = fontFamily?.Split(',')?.Select(x => x.Trim().Trim(s_fontFamilyTrim))?.ToArray();
        if (fontFamilyNames is { } && fontFamilyNames.Length > 0)
        {
            var defaultName = CodeBrix.GraphicsCore.Skia.GfxTypeface.Default.FamilyName;

            foreach (var fontFamilyName in fontFamilyNames)
            {
                skTypeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromFamilyName(fontFamilyName, fontWeight, fontWidth, fontStyle);
                if (skTypeface is { })
                {
                    var requestedExplicitDefault = defaultName.Equals(fontFamilyName, StringComparison.OrdinalIgnoreCase);
                    var resolvedRequestedFamily = skTypeface.FamilyName.Equals(fontFamilyName, StringComparison.OrdinalIgnoreCase);
                    var resolvedExplicitDefault = defaultName.Equals(skTypeface.FamilyName, StringComparison.OrdinalIgnoreCase);
                    var requestedGenericFamily = IsGenericFamilyName(fontFamilyName);
                    if (!resolvedRequestedFamily &&
                        !(requestedExplicitDefault && resolvedExplicitDefault) &&
                        !(requestedGenericFamily && !resolvedExplicitDefault))
                    {
                        skTypeface.Dispose();
                        skTypeface = null;
                        continue;
                    }
                    break;
                }
            }
        }
        return skTypeface;
    }
}
