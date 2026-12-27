// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Primitives;

namespace CodeBrix.GraphicsCore.Svg.Model; //Was previously: namespace Svg.Model;

internal class SvgFilterResult
{
    public string Key { get; }

    public GfxImageFilter Filter { get; }

    public SvgColorInterpolation ColorSpace { get; }

    public SvgFilterResult(string key, GfxImageFilter filter, SvgColorInterpolation colorSpace)
    {
        Key = key;
        Filter = filter;
        ColorSpace = colorSpace;
    }
}
