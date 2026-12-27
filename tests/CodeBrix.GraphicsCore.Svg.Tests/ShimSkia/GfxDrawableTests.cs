using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class GfxDrawableTests
{
    private class TestDrawable : GfxDrawable
    {
        public int DrawCalls { get; private set; }
        protected override void OnDraw(GfxCanvas canvas)
        {
            DrawCalls++;
            canvas.Save();
        }
        protected override GfxRect OnGetBounds() => GfxRect.Create(1, 2, 3, 4);

        public override GfxDrawable Clone()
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
        picture.CullRect.Should().Be(GfxRect.Create(1, 2, 3, 4));
        drawable.DrawCalls.Should().Be(1);
        (picture.Commands!).Should().ContainSingle();
        picture.Commands![0].Should().BeOfType<SaveCanvasCommand>();
    }

    [Fact]
    public void snapshot_with_bounds_uses_provided_bounds()
    {
        //Arrange
        var drawable = new TestDrawable();
        var bounds = GfxRect.Create(10, 10, 5, 5);
        //Act
        var picture = drawable.Snapshot(bounds);
        //Assert
        picture.CullRect.Should().Be(bounds);
        drawable.DrawCalls.Should().Be(1);
    }
}
