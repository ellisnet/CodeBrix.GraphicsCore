// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.FilterEffects;

namespace CodeBrix.GraphicsCore.Svg.Model; //Was previously: namespace Svg.Model;

internal class SvgFilterPrimitiveContext
{
    public SvgFilterPrimitiveContext(SvgFilterPrimitive svgFilterPrimitive)
    {
        FilterPrimitive = svgFilterPrimitive;
    }

    public SvgFilterPrimitive FilterPrimitive { get; }

    public GfxRect Boundaries { get; set; }

    public bool IsXValid { get; set; }

    public bool IsYValid { get; set; }

    public bool IsWidthValid { get; set; }

    public bool IsHeightValid { get; set; }

    public SvgUnit X { get; set; }

    public SvgUnit Y { get; set; }

    public SvgUnit Width { get; set; }

    public SvgUnit Height { get; set; }
}
