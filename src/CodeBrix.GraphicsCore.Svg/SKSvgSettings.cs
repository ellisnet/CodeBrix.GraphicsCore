// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>Configuration settings for SVG rendering.</summary>
public class SKSvgSettings
{
    /// <summary>Gets or sets the alpha type used for rendering.</summary>
    public CodeBrix.GraphicsCore.Skia.SKAlphaType AlphaType { get; set; }

    /// <summary>Gets or sets the color type used for rendering.</summary>
    public CodeBrix.GraphicsCore.Skia.SKColorType ColorType { get; set; }

    /// <summary>Gets or sets the linear sRGB color space.</summary>
    public CodeBrix.GraphicsCore.Skia.SKColorSpace SrgbLinear { get; set; }

    /// <summary>Gets or sets the sRGB color space.</summary>
    public CodeBrix.GraphicsCore.Skia.SKColorSpace Srgb { get; set; }

    /// <summary>Gets or sets the list of typeface providers used for font resolution.</summary>
    public IList<ITypefaceProvider> TypefaceProviders { get; set; }

    /// <summary>Gets or sets the standalone viewport rectangle, or <c>null</c> to use the document viewport.</summary>
    public CodeBrix.GraphicsCore.Skia.SKRect? StandaloneViewport { get; set; }

    /// <summary>Gets or sets a value indicating whether SVG font elements are enabled.</summary>
    public bool EnableSvgFonts { get; set; }

    /// <summary>Gets or sets a value indicating whether text reference elements are enabled.</summary>
    public bool EnableTextReferences { get; set; }

    /// <summary>Initializes a new instance of the <see cref="SKSvgSettings"/> class with default values.</summary>
    public SKSvgSettings()
    {
        AlphaType = CodeBrix.GraphicsCore.Skia.SKAlphaType.Unpremul;

        ColorType = CodeBrix.GraphicsCore.Skia.SKImageInfo.PlatformColorType;

        SrgbLinear = CodeBrix.GraphicsCore.Skia.SKColorSpace.CreateRgb(CodeBrix.GraphicsCore.Skia.SKColorSpaceTransferFn.Linear, CodeBrix.GraphicsCore.Skia.SKColorSpaceXyz.Srgb); // CodeBrix.GraphicsCore.Skia.SKColorSpace.CreateSrgbLinear();

        Srgb = CodeBrix.GraphicsCore.Skia.SKColorSpace.CreateRgb(CodeBrix.GraphicsCore.Skia.SKColorSpaceTransferFn.Srgb, CodeBrix.GraphicsCore.Skia.SKColorSpaceXyz.Srgb); // CodeBrix.GraphicsCore.Skia.SKColorSpace.CreateSrgb();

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
