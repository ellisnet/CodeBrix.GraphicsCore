// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>
/// Provides data for the <see cref="GfxSvg"/> draw event.
/// </summary>
public class GfxSvgDrawEventArgs : EventArgs
{
    /// <summary>
    /// Gets the Skia canvas on which drawing is performed.
    /// </summary>
    public CodeBrix.GraphicsCore.Skia.GfxCanvas Canvas { get; }

    internal GfxSvgDrawEventArgs(CodeBrix.GraphicsCore.Skia.GfxCanvas canvas)
    {
        Canvas = canvas;
    }
}
