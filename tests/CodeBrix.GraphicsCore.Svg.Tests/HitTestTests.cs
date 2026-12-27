using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Svg;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class HitTestTests : SvgUnitTest
{
    private const string StrokeOnlyHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="10" y="10" width="80" height="80" fill="none" stroke="red" stroke-width="10" />
        </svg>
        """;

    private const string ClipPathHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <defs>
            <clipPath id="clip">
              <circle cx="50" cy="50" r="20" />
            </clipPath>
          </defs>
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="0" y="0" width="100" height="100" fill="red" clip-path="url(#clip)" />
        </svg>
        """;

    private const string ReferencedClipPathHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <defs>
            <clipPath id="clip-base">
              <circle cx="50" cy="50" r="20" />
            </clipPath>
            <clipPath id="clip-ref" clip-path="url(#clip-base)">
            </clipPath>
          </defs>
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="0" y="0" width="100" height="100" fill="red" clip-path="url(#clip-ref)" />
        </svg>
        """;

    private const string MaskHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="40">
          <defs>
            <mask id="half-mask" maskUnits="userSpaceOnUse" x="0" y="0" width="40" height="40">
              <rect x="0" y="0" width="20" height="40" fill="white" />
            </mask>
          </defs>
          <rect id="target" x="0" y="0" width="40" height="40" fill="red" mask="url(#half-mask)" />
        </svg>
        """;

    private const string MaskPointerEventsHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="40">
          <defs>
            <mask id="half-mask" maskUnits="userSpaceOnUse" x="0" y="0" width="40" height="40">
              <rect x="0" y="0" width="20" height="40" fill="white" pointer-events="none" />
            </mask>
          </defs>
          <rect id="target" x="0" y="0" width="40" height="40" fill="red" mask="url(#half-mask)" />
        </svg>
        """;

    private const string UseHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="20"
             height="20"
             viewBox="0 0 20 20">
          <defs>
            <rect id="template" x="0" y="0" width="10" height="10" fill="red" />
          </defs>
          <use id="instance" xlink:href="#template" />
        </svg>
        """;

    private const string RetainedPointerEventsSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24">
          <rect id="target"
                x="2"
                y="2"
                width="20"
                height="20"
                fill="red"
                stroke="black"
                stroke-width="2"
                pointer-events="none" />
        </svg>
        """;

    private const string HiddenContainerHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="20">
          <rect id="back" x="0" y="0" width="40" height="20" fill="green" />
          <g id="hidden-group" display="none">
            <rect id="hidden-front" x="0" y="0" width="40" height="20" fill="red" />
          </g>
        </svg>
        """;

    private const string InvalidFilterHitTestSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="20">
          <defs>
            <filter id="invalid-filter">
              <feDiffuseLighting />
            </filter>
          </defs>
          <rect id="back" x="0" y="0" width="40" height="20" fill="green" />
          <rect id="filtered-front" x="0" y="0" width="40" height="20" fill="red" filter="url(#invalid-filter)" />
        </svg>
        """;

    private static string GetSvgPath(string name)
        => TestPaths.Asset("Svg", name);

    [Fact]
    public void hit_test_point_inner()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTest.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(40, 40));
        //Assert
        results.Select(e => e.ID).Should().Contain("inner");
    }

    [Fact]
    public void hit_test_point_outer_only()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTest.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(10, 10)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Equal(new[] { "outer" });
    }

    [Fact]
    public void intersects_with_works()
    {
        //Arrange
        var a = GfxRect.Create(0, 0, 10, 10);
        //Act + Assert
        var b = GfxRect.Create(5, 5, 5, 5);
        IntersectsWith(a, b).Should().BeTrue();
        var c = GfxRect.Create(20, 20, 5, 5);
        IntersectsWith(a, c).Should().BeFalse();
    }

    [Fact]
    public void hit_test_text_point()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTestText.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(12, 20)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Contain("hello");
    }

    [Fact]
    public void hit_test_line_point()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTestLine.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(50, 12)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Contain("line");
    }

    [Fact]
    public void hit_test_path_quad_point()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTestQuad.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(50, 50)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Contain("quad");
    }

    [Fact]
    public void hit_test_path_cubic_point()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTestCubic.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(50, 30)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Contain("cubic");
    }

    [Fact]
    public void hit_test_path_arc_point()
    {
        //Arrange
        var svg = new GfxSvg();
        using var _ = svg.Load(GetSvgPath("HitTestArc.svg"));

        //Act
        var results = svg.HitTestElements(new GfxPoint(50, 10)).Select(e => e.ID).ToList();
        //Assert
        results.Should().Contain("arc");
    }

    [Fact]
    public void hit_test_point_stroke_only_shape_excludes_interior()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(StrokeOnlyHitTestSvg);

        //Act
        var results = svg.HitTestElements(new GfxPoint(50, 50)).Select(e => e.ID).ToList();

        //Assert
        results.Should().NotContain("front");
        results.Should().Contain("back");
    }

    [Fact]
    public void hit_test_point_clip_path_excludes_outside_clip()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ClipPathHitTestSvg);

        //Act
        var results = svg.HitTestElements(new GfxPoint(10, 10)).Select(e => e.ID).ToList();

        //Assert
        results.Should().NotContain("front");
        results.Should().Contain("back");
    }

    [Fact]
    public void hit_test_point_referenced_clip_path_uses_referenced_geometry()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ReferencedClipPathHitTestSvg);

        var insideResults = svg.HitTestElements(new GfxPoint(50, 50)).Select(e => e.ID).ToList();
        //Act
        var outsideResults = svg.HitTestElements(new GfxPoint(10, 10)).Select(e => e.ID).ToList();

        //Assert
        insideResults.Should().Contain("front");
        outsideResults.Should().NotContain("front");
        outsideResults.Should().Contain("back");
    }

    [Fact]
    public void hit_test_point_mask_container_without_paint_does_not_count_as_visible()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(MaskHitTestSvg);

        var insideResults = svg.HitTestElements(new GfxPoint(10, 20)).Select(e => e.ID).ToList();
        //Act
        var outsideResults = svg.HitTestElements(new GfxPoint(30, 20)).Select(e => e.ID).ToList();

        //Assert
        insideResults.Should().Contain("target");
        outsideResults.Should().NotContain("target");
    }

    [Fact]
    public void hit_test_point_mask_coverage_ignores_pointer_event_semantics()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(MaskPointerEventsHitTestSvg);

        var insideResults = svg.HitTestElements(new GfxPoint(10, 20)).Select(e => e.ID).ToList();
        //Act
        var outsideResults = svg.HitTestElements(new GfxPoint(30, 20)).Select(e => e.ID).ToList();

        //Assert
        insideResults.Should().Contain("target");
        outsideResults.Should().NotContain("target");
    }

    [Fact]
    public void hit_test_point_use_element_returns_owning_use_element()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseHitTestSvg);

        //Act
        var results = svg.HitTestElements(new GfxPoint(2, 2)).Select(e => e.ID).ToList();

        //Assert
        results.Should().Contain("instance");
        results.Should().NotContain("template");
    }

    [Fact]
    public void hit_test_point_uses_retained_pointer_event_state_not_live_dom_state()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(RetainedPointerEventsSvg);

        //Act + Assert
        var scene = svg.RetainedSceneGraph;
        scene.Should().NotBeNull();

        var sourceDocument = scene!.SourceDocument;
        sourceDocument.Should().NotBeNull();

        var target = sourceDocument.GetElementById("target").Should().BeOfType<SvgRectangle>().Which;
        var initialTarget = svg.HitTestTopmostElement(new GfxPoint(12, 12));
        initialTarget.Should().BeNull();

        target.PointerEvents = SvgPointerEvents.All;

        var retainedTarget = svg.HitTestTopmostElement(new GfxPoint(12, 12));
        retainedTarget.Should().BeNull();
    }

    [Fact]
    public void hit_test_point_hidden_container_descendants_are_not_interactable()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(HiddenContainerHitTestSvg);

        var hitElements = svg.HitTestElements(new GfxPoint(10, 10)).Select(e => e.ID).ToList();
        var topmostElement = svg.HitTestTopmostElement(new GfxPoint(10, 10));
        //Act
        var topmostNode = svg.HitTestTopmostSceneNode(new GfxPoint(10, 10));

        //Assert
        hitElements.Should().NotContain("hidden-front");
        topmostElement.Should().NotBeNull();
        topmostElement!.ID.Should().Be("back");
        topmostNode.Should().NotBeNull();
        topmostNode!.ElementId.Should().Be("back");
    }

    [Fact]
    public void hit_test_point_invalid_filter_subtree_is_not_interactable()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(InvalidFilterHitTestSvg);

        var hitElements = svg.HitTestElements(new GfxPoint(10, 10)).Select(e => e.ID).ToList();
        var topmostElement = svg.HitTestTopmostElement(new GfxPoint(10, 10));
        //Act
        var topmostNode = svg.HitTestTopmostSceneNode(new GfxPoint(10, 10));

        //Assert
        hitElements.Should().NotContain("filtered-front");
        topmostElement.Should().NotBeNull();
        topmostElement!.ID.Should().Be("back");
        topmostNode.Should().NotBeNull();
        topmostNode!.ElementId.Should().Be("back");
    }

    private static bool IntersectsWith(GfxRect a, GfxRect b)
    {
        return a.Left < b.Right && a.Right > b.Left &&
               a.Top < b.Bottom && a.Bottom > b.Top;
    }
}
