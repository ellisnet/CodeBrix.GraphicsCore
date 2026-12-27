// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>Configuration settings for SVG rendering.</summary>
public class GfxSvgSettings
{
    /// <summary>Gets or sets the alpha type used for rendering.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxAlphaType AlphaType { get; set; }

    /// <summary>Gets or sets the color type used for rendering.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxColorType ColorType { get; set; }

    /// <summary>Gets or sets the linear sRGB color space.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxColorSpace SrgbLinear { get; set; }

    /// <summary>Gets or sets the sRGB color space.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxColorSpace Srgb { get; set; }

    /// <summary>Gets or sets the list of typeface providers used for font resolution.</summary>
    public IList<ITypefaceProvider> TypefaceProviders { get; set; }

    /// <summary>Gets or sets the standalone viewport rectangle, or <c>null</c> to use the document viewport.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxRect? StandaloneViewport { get; set; }

    /// <summary>Gets or sets a value indicating whether SVG font elements are enabled.</summary>
    public bool EnableSvgFonts { get; set; }

    /// <summary>Gets or sets a value indicating whether text reference elements are enabled.</summary>
    public bool EnableTextReferences { get; set; }

    /// <summary>Initializes a new instance of the <see cref="GfxSvgSettings"/> class with default values.</summary>
    public GfxSvgSettings()
    {
        AlphaType = CodeBrix.GraphicsCore.Skia.GfxAlphaType.Unpremul;

        ColorType = CodeBrix.GraphicsCore.Skia.GfxImageInfo.PlatformColorType;

        SrgbLinear = CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateRgb(CodeBrix.GraphicsCore.Skia.GfxColorSpaceTransferFn.Linear, CodeBrix.GraphicsCore.Skia.GfxColorSpaceXyz.Srgb); // CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateSrgbLinear();

        Srgb = CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateRgb(CodeBrix.GraphicsCore.Skia.GfxColorSpaceTransferFn.Srgb, CodeBrix.GraphicsCore.Skia.GfxColorSpaceXyz.Srgb); // CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateSrgb();

        TypefaceProviders = new List<ITypefaceProvider>
        {
            new FontManagerTypefaceProvider(),
            new DefaultTypefaceProvider()
        };

        StandaloneViewport = null;
        EnableSvgFonts = true;
        EnableTextReferences = true;
    }
}
