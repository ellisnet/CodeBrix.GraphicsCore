using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKDrawableTests
{
    private class TestDrawable : SKDrawable
    {
        public int DrawCalls { get; private set; }
        protected override void OnDraw(SKCanvas canvas)
        {
            DrawCalls++;
            canvas.Save();
        }
        protected override SKRect OnGetBounds() => SKRect.Create(1, 2, 3, 4);

        public override SKDrawable Clone()
            => new TestDrawable();
    }

    [Fact]
    public void snapshot_uses_on_get_bounds()
    {
        //Arrange
        var drawable = new TestDrawable();
        //Act
        var picture = drawable.Snapshot();
        //Assert
        picture.CullRect.Should().Be(SKRect.Create(1, 2, 3, 4));
        drawable.DrawCalls.Should().Be(1);
        (picture.Commands!).Should().ContainSingle();
        picture.Commands![0].Should().BeOfType<SaveCanvasCommand>();
    }

    [Fact]
    public void snapshot_with_bounds_uses_provided_bounds()
    {
        //Arrange
        var drawable = new TestDrawable();
        var bounds = SKRect.Create(10, 10, 5, 5);
        //Act
        var picture = drawable.Snapshot(bounds);
        //Assert
        picture.CullRect.Should().Be(bounds);
        drawable.DrawCalls.Should().Be(1);
    }
}
