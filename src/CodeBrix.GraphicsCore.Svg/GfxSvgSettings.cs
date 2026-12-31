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
    /// <remarks>
    /// As soon as it has a provider of the application, such as a <see cref="CustomTypefaceProvider"/>, the fonts of the
    /// system are not used, unless <see cref="EnableSystemFonts"/> is <c>true</c>. Text then has the registered face of
    /// its family with the closest style, or the first registered font when its family is not registered.
    /// </remarks>
    public IList<ITypefaceProvider> TypefaceProviders { get; set; }

    /// <summary>Gets or sets a value indicating whether the fonts of the system are used beside registered ones.</summary>
    /// <remarks>
    /// <para>
    /// The default is <c>false</c>: an application that registers a font gets the same fonts on every machine. A family
    /// or a character that no registered font has is reported by a warning of
    /// <see cref="System.Diagnostics.Trace"/>, and the character is drawn as the sign of the font for a missing one.
    /// </para>
    /// <para>
    /// When <c>true</c>, what the registered fonts do not have is looked for in the system. The setting has no effect
    /// when no font is registered: the fonts of the system are used then. Set it before the load.
    /// </para>
    /// </remarks>
    public bool EnableSystemFonts { get; set; }

    /// <summary>Gets or sets the standalone viewport rectangle, or <c>null</c> to use the document viewport.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxRect? StandaloneViewport { get; set; }

    /// <summary>Gets or sets a value indicating whether SVG font elements are enabled.</summary>
    public bool EnableSvgFonts { get; set; }

    /// <summary>Gets or sets a value indicating whether text reference elements are enabled.</summary>
    public bool EnableTextReferences { get; set; }

    /// <summary>Gets or sets a value indicating whether a document may fetch what it links to outside itself.</summary>
    /// <remarks>
    /// <para>
    /// This is about pictures, elements of other documents, fonts and style sheets that a document names by a web
    /// address or a file. When <c>false</c>, none of them is fetched, and what needs them is left out, without an
    /// exception. <c>data:</c> links and references inside the document work as before. The document the application
    /// itself loads is not affected.
    /// </para>
    /// <para>
    /// The default is <c>true</c>: the resources are fetched on the calling thread, during the load. Set it to
    /// <c>false</c> before the load when the documents come from people the application does not know.
    /// </para>
    /// </remarks>
    public bool EnableExternalResources { get; set; }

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

        EnableSystemFonts = false;
        StandaloneViewport = null;
        EnableSvgFonts = true;
        EnableTextReferences = true;
        EnableExternalResources = true;
    }
}
