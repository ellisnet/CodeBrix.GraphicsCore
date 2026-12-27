// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.IO;
using System.Linq;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.TypefaceProviders; //Was previously: namespace Svg.Skia.TypefaceProviders;

/// <summary>
/// A typeface provider that serves a single custom typeface loaded from a file, stream, or data.
/// </summary>
public sealed class CustomTypefaceProvider : ITypefaceProvider, IDisposable
{
    /// <summary>Characters trimmed from font family names during matching.</summary>
    public static readonly char[] s_fontFamilyTrim = { '\'' };

    /// <summary>Gets or sets the loaded typeface.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxTypeface Typeface { get; set; }

    /// <summary>Gets or sets the family name of the loaded typeface.</summary>
    public string FamilyName { get; set; }

    /// <summary>
    /// Initializes a new <see cref="CustomTypefaceProvider"/> from a stream.
    /// </summary>
    /// <param name="stream">The stream containing the font data.</param>
    /// <param name="index">The index of the face within the font file.</param>
    public CustomTypefaceProvider(Stream stream, int index = 0)
    {
        Typeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromStream(stream, index);
        FamilyName = Typeface.FamilyName;
    }

    /// <summary>
    /// Initializes a new <see cref="CustomTypefaceProvider"/> from a Skia stream asset.
    /// </summary>
    /// <param name="stream">The stream asset containing the font data.</param>
    /// <param name="index">The index of the face within the font file.</param>
    public CustomTypefaceProvider(CodeBrix.GraphicsCore.Skia.GfxStreamAsset stream, int index = 0)
    {
        Typeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromStream(stream, index);
        FamilyName = Typeface.FamilyName;
    }

    /// <summary>
    /// Initializes a new <see cref="CustomTypefaceProvider"/> from a file path.
    /// </summary>
    /// <param name="path">The path to the font file.</param>
    /// <param name="index">The index of the face within the font file.</param>
    public CustomTypefaceProvider(string path, int index = 0)
    {
        Typeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromFile(path, index);
        FamilyName = Typeface.FamilyName;
    }

    /// <summary>
    /// Initializes a new <see cref="CustomTypefaceProvider"/> from Skia data.
    /// </summary>
    /// <param name="data">The data containing the font.</param>
    /// <param name="index">The index of the face within the font file.</param>
    public CustomTypefaceProvider(CodeBrix.GraphicsCore.Skia.GfxData data, int index = 0)
    {
        Typeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromData(data, index);
        FamilyName = Typeface.FamilyName;
    }

    /// <inheritdoc />
    public CodeBrix.GraphicsCore.Skia.GfxTypeface FromFamilyName(string fontFamily, CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight fontWeight, CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth fontWidth, CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant fontStyle)
    {
        if (Typeface is null)
        {
            return null;
        }
        var skTypeface = default(CodeBrix.GraphicsCore.Skia.GfxTypeface);
        var fontFamilyNames = fontFamily?.Split(',')?.Select(x => x.Trim().Trim(s_fontFamilyTrim))?.ToArray();
        if (fontFamilyNames is { } && fontFamilyNames.Length > 0)
        {
            foreach (var fontFamilyName in fontFamilyNames)
            {
                if (fontFamilyName == FamilyName
                    && Typeface.FontStyle.Width == (int)fontWidth
                    && Typeface.FontStyle.Weight == (int)fontWeight
                    && Typeface.FontStyle.Slant == fontStyle)
                {
                    skTypeface = Typeface;
                    break;
                }
            }
        }
        return skTypeface;
    }

    /// <summary>Releases the loaded typeface.</summary>
    public void Dispose()
    {
        Typeface?.Dispose();
        Typeface = null;
    }
}
