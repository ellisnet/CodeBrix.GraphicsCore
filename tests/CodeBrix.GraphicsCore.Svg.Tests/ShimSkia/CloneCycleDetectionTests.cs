using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneCycleDetectionTests
{
    [Fact]
    public void sk_image_filter_deep_clone_throws_on_self_referential_filter_array()
    {
        //Arrange
        var filters = new GfxImageFilter[1];
        var merge = new MergeImageFilter(filters, null);
        //Act
        filters[0] = merge;

        //Assert
        FluentActions.Invoking(() => merge.DeepClone()).Should().ThrowExactly<NotSupportedException>();
    }

    [Fact]
    public void sk_picture_deep_clone_throws_on_self_referential_shader_graph()
    {
        //Arrange
        var paint = new GfxPaint();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), paint)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act
        paint.Shader = GfxShader.CreatePicture(
            picture,
            GfxShaderTileMode.Clamp,
            GfxShaderTileMode.Clamp,
            GfxMatrix.Identity,
            GfxRect.Create(0, 0, 10, 10));

        //Assert
        FluentActions.Invoking(() => picture.DeepClone()).Should().ThrowExactly<NotSupportedException>();
    }
}
