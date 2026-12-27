using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.Tests.Common;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgInteractionDispatcherTests : SvgUnitTest
{
    private const string NestedSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <g id="group">
            <rect id="outer" x="0" y="0" width="100" height="100" fill="red" />
            <rect id="inner" x="25" y="25" width="50" height="50" fill="blue" />
          </g>
        </svg>
        """;

    private const string PointerEventsSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="0" y="0" width="100" height="100" fill="red" pointer-events="none" />
        </svg>
        """;

    private const string CursorSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <g id="group" cursor="pointer">
            <rect id="inner" x="10" y="10" width="50" height="50" fill="blue" />
          </g>
        </svg>
        """;

    private const string InheritedCursorSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <g id="group" cursor="pointer">
            <rect id="inner" x="10" y="10" width="50" height="50" fill="blue" cursor="inherit" />
          </g>
        </svg>
        """;

    private const string StrokePointerEventsSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="10" y="10" width="80" height="80" fill="none" stroke="red" stroke-width="10" pointer-events="stroke" />
        </svg>
        """;

    private const string FillPointerEventsSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="100" height="100">
          <rect id="back" x="0" y="0" width="100" height="100" fill="green" />
          <rect id="front" x="10" y="10" width="80" height="80" fill="none" stroke="red" stroke-width="10" pointer-events="fill" />
        </svg>
        """;

    private const string ClippedFrontSvg = """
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

    private const string UseInstanceSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="40"
             height="20">
          <defs>
            <rect id="template" x="0" y="0" width="10" height="8" fill="forestgreen" />
          </defs>
          <use id="instance" xlink:href="#template" />
        </svg>
        """;

    private const string SparseHitSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="20">
          <rect id="target" x="10" y="2" width="10" height="8" fill="forestgreen" />
        </svg>
        """;

    private const string AnimatedEventBridgeSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="40" viewBox="0 0 40 40">
          <rect id="target" x="0" y="0" width="5" height="5" fill="red">
            <animate attributeName="x" from="0" to="10" dur="2s" fill="freeze" />
          </rect>
          <circle id="trigger" cx="20" cy="20" r="4" fill="blue" />
        </svg>
        """;

    [Fact]
    public void hit_test_topmost_element_returns_topmost_leaf()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        //Act
        var element = svg.HitTestTopmostElement(new GfxPoint(30, 30));

        //Assert
        (element?.ID).Should().Be("inner");
    }

    [Fact]
    public void hit_test_topmost_element_skips_pointer_events_none()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(PointerEventsSvg);

        //Act
        var element = svg.HitTestTopmostElement(new GfxPoint(10, 10));

        //Assert
        (element?.ID).Should().Be("back");
    }

    [Fact]
    public void hit_test_topmost_element_uses_stroke_geometry_for_stroke_pointer_events()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(StrokePointerEventsSvg);

        var strokeElement = svg.HitTestTopmostElement(new GfxPoint(12, 50));
        //Act
        var interiorElement = svg.HitTestTopmostElement(new GfxPoint(50, 50));

        //Assert
        (strokeElement?.ID).Should().Be("front");
        (interiorElement?.ID).Should().Be("back");
    }

    [Fact]
    public void hit_test_topmost_element_uses_fill_geometry_for_fill_pointer_events()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(FillPointerEventsSvg);

        var fillElement = svg.HitTestTopmostElement(new GfxPoint(50, 50));
        //Act
        var strokeOnlyElement = svg.HitTestTopmostElement(new GfxPoint(7, 50));

        //Assert
        (fillElement?.ID).Should().Be("front");
        (strokeOnlyElement?.ID).Should().Be("back");
    }

    [Fact]
    public void hit_test_topmost_element_respects_clip_path()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(ClippedFrontSvg);

        var clippedElement = svg.HitTestTopmostElement(new GfxPoint(10, 10));
        //Act
        var visibleElement = svg.HitTestTopmostElement(new GfxPoint(50, 50));

        //Assert
        (clippedElement?.ID).Should().Be("back");
        (visibleElement?.ID).Should().Be("front");
    }

    [Fact]
    public void hit_test_topmost_element_does_not_return_structural_root_for_empty_space()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(SparseHitSvg);

        //Act
        var element = svg.HitTestTopmostElement(new GfxPoint(2, 2));

        //Assert
        element.Should().BeNull();
    }

    [Fact]
    public void hit_test_topmost_element_uses_owning_use_element_for_generated_content()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(UseInstanceSvg);

        //Act
        var element = svg.HitTestTopmostElement(new GfxPoint(2, 2));

        //Assert
        (element?.ID).Should().Be("instance");
    }

    [Fact]
    public void dispatcher_raises_shared_and_svg_element_events()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        //Act + Assert
        var inner = svg.HitTestTopmostElement(new GfxPoint(30, 30));
        inner.Should().NotBeNull();

        var dispatched = new List<SvgPointerEventType>();
        var clickCount = 0;
        var mouseDownCount = 0;
        var mouseUpCount = 0;
        var mouseMoveCount = 0;
        var mouseOverCount = 0;
        var mouseOutCount = 0;

        inner!.Click += (_, _) => clickCount++;
        inner.MouseDown += (_, _) => mouseDownCount++;
        inner.MouseUp += (_, _) => mouseUpCount++;
        inner.MouseMove += (_, _) => mouseMoveCount++;
        inner.MouseOver += (_, _) => mouseOverCount++;
        inner.MouseOut += (_, _) => mouseOutCount++;

        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if (ReferenceEquals(args.Element, inner))
            {
                dispatched.Add(args.EventType);
            }
        };

        var moveInput = CreateInput(30, 30, SvgMouseButton.None);
        var pressInput = CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1);
        var releaseInput = CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1);
        var exitInput = CreateInput(0, 0, SvgMouseButton.None);

        dispatcher.HandlePointerMoved(svg, moveInput);
        dispatcher.HandlePointerPressed(svg, pressInput);
        dispatcher.HandlePointerReleased(svg, releaseInput);
        dispatcher.HandlePointerExited(exitInput);

        dispatched.Should().Contain(SvgPointerEventType.Enter);
        dispatched.Should().Contain(SvgPointerEventType.Move);
        dispatched.Should().Contain(SvgPointerEventType.Press);
        dispatched.Should().Contain(SvgPointerEventType.Release);
        dispatched.Should().Contain(SvgPointerEventType.Click);
        dispatched.Should().Contain(SvgPointerEventType.Leave);
        clickCount.Should().Be(1);
        mouseDownCount.Should().Be(1);
        mouseUpCount.Should().Be(1);
        mouseMoveCount.Should().Be(1);
        mouseOverCount.Should().Be(1);
        mouseOutCount.Should().Be(1);
    }

    [Fact]
    public void dispatcher_routes_shared_events_through_tunnel_target_and_bubble()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        var routed = new List<(string ElementId, string TargetId, SvgPointerEventRoutePhase RoutePhase)>();
        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if (args.EventType == SvgPointerEventType.Press && args.Element?.ID is not null)
            {
                routed.Add((args.Element.ID, args.TargetElement?.ID, args.RoutePhase));
            }
        };

        //Act
        dispatcher.DispatchPointerPressed(svg, CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1));

        //Assert
        routed.Should().SatisfyRespectively(
            item =>
            {
                item.ElementId.Should().Be("group");
                item.TargetId.Should().Be("inner");
                item.RoutePhase.Should().Be(SvgPointerEventRoutePhase.Tunnel);
            },
            item =>
            {
                item.ElementId.Should().Be("inner");
                item.TargetId.Should().Be("inner");
                item.RoutePhase.Should().Be(SvgPointerEventRoutePhase.Target);
            },
            item =>
            {
                item.ElementId.Should().Be("group");
                item.TargetId.Should().Be("inner");
                item.RoutePhase.Should().Be(SvgPointerEventRoutePhase.Bubble);
            });
    }

    [Fact]
    public void dispatcher_bubbles_svg_element_events_to_ancestors()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        var inner = svg.HitTestTopmostElement(new GfxPoint(30, 30));
        //Act + Assert
        var group = inner?.Parent;

        inner.Should().NotBeNull();
        group.Should().NotBeNull();

        var innerMouseDownCount = 0;
        var groupMouseDownCount = 0;

        inner!.MouseDown += (_, _) => innerMouseDownCount++;
        group!.MouseDown += (_, _) => groupMouseDownCount++;

        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.DispatchPointerPressed(svg, CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1));

        innerMouseDownCount.Should().Be(1);
        groupMouseDownCount.Should().Be(1);
    }

    [Fact]
    public void dispatcher_keeps_original_element_handlers_after_animation_creates_clone()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(AnimatedEventBridgeSvg);

        //Act + Assert
        var sourceTrigger = svg.SourceDocument?.GetElementById("trigger");
        sourceTrigger.Should().NotBeNull();

        var clickCount = 0;
        sourceTrigger!.Click += (_, _) => clickCount++;

        svg.SetAnimationTime(TimeSpan.FromSeconds(1));
        svg.RetainedSceneGraph.Should().NotBeNull();
        svg.RetainedSceneGraph!.SourceDocument.Should().NotBeSameAs(svg.SourceDocument);

        var dispatcher = new SvgInteractionDispatcher();
        var clickInput = CreateInput(20, 20, SvgMouseButton.Left, clickCount: 1);

        dispatcher.DispatchPointerPressed(svg, clickInput);
        dispatcher.DispatchPointerReleased(svg, clickInput);

        clickCount.Should().Be(1);
    }

    [Fact]
    public void dispatcher_handled_stops_bubble_route()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        var routed = new List<string>();
        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if (args.EventType != SvgPointerEventType.Press || args.Element?.ID is null)
            {
                return;
            }

            routed.Add(args.Element.ID);
            if (args.Element.ID == "inner")
            {
                args.Handled = true;
            }
        };

        //Act
        var result = dispatcher.DispatchPointerPressed(svg, CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1));

        //Assert
        result.Handled.Should().BeTrue();
        routed.Should().Equal(new[] { "group", "inner" });
    }

    [Fact]
    public void dispatcher_handled_stops_route_when_ancestor_handles_tunnel_phase()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        var routed = new List<(string ElementId, SvgPointerEventRoutePhase RoutePhase)>();
        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if (args.EventType != SvgPointerEventType.Press || args.Element?.ID is null)
            {
                return;
            }

            routed.Add((args.Element.ID, args.RoutePhase));
            if (args.Element.ID == "group" && args.RoutePhase == SvgPointerEventRoutePhase.Tunnel)
            {
                args.Handled = true;
            }
        };

        //Act
        var result = dispatcher.DispatchPointerPressed(svg, CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1));

        //Assert
        result.Handled.Should().BeTrue();
        routed.Should().SatisfyRespectively(
            item =>
            {
                item.ElementId.Should().Be("group");
                item.RoutePhase.Should().Be(SvgPointerEventRoutePhase.Tunnel);
            });
    }

    [Fact]
    public void dispatcher_resolves_cursor_from_ancestors()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(CursorSvg);

        string eventCursor = null;
        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if (args.EventType == SvgPointerEventType.Move &&
                args.Element?.ID == "inner" &&
                args.RoutePhase == SvgPointerEventRoutePhase.Target)
            {
                eventCursor = args.Cursor;
            }
        };

        //Act
        var result = dispatcher.DispatchPointerMoved(svg, CreateInput(20, 20, SvgMouseButton.None));

        //Assert
        result.Cursor.Should().Be("pointer");
        dispatcher.CurrentCursor.Should().Be("pointer");
        eventCursor.Should().Be("pointer");
    }

    [Fact]
    public void dispatcher_resolves_inherited_cursor_from_ancestor()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(InheritedCursorSvg);

        var dispatcher = new SvgInteractionDispatcher();

        //Act
        var result = dispatcher.DispatchPointerMoved(svg, CreateInput(20, 20, SvgMouseButton.None));

        //Assert
        result.Cursor.Should().Be("pointer");
        dispatcher.CurrentCursor.Should().Be("pointer");
    }

    [Fact]
    public void dispatcher_captures_move_and_release_to_pressed_element_until_release()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        //Act + Assert
        var inner = svg.HitTestTopmostElement(new GfxPoint(30, 30));
        inner.Should().NotBeNull();

        var clickCount = 0;
        inner!.Click += (_, _) => clickCount++;

        var routed = new List<(SvgPointerEventType EventType, string ElementId, string TargetId)>();
        var dispatcher = new SvgInteractionDispatcher();
        dispatcher.Dispatched += (_, args) =>
        {
            if ((args.EventType == SvgPointerEventType.Move || args.EventType == SvgPointerEventType.Release || args.EventType == SvgPointerEventType.Click) &&
                args.RoutePhase == SvgPointerEventRoutePhase.Target)
            {
                routed.Add((args.EventType, args.Element?.ID, args.TargetElement?.ID));
            }
        };

        dispatcher.DispatchPointerPressed(svg, CreateInput(30, 30, SvgMouseButton.Left, clickCount: 1));
        (dispatcher.CapturedElement?.ID).Should().Be("inner");
        (dispatcher.HoveredElement?.ID).Should().Be("inner");

        dispatcher.DispatchPointerMoved(svg, CreateInput(10, 10, SvgMouseButton.None));
        (dispatcher.CapturedElement?.ID).Should().Be("inner");
        (dispatcher.HoveredElement?.ID).Should().Be("inner");

        dispatcher.DispatchPointerReleased(svg, CreateInput(10, 10, SvgMouseButton.Left, clickCount: 1));

        dispatcher.CapturedElement.Should().BeNull();
        (dispatcher.HoveredElement?.ID).Should().Be("outer");
        clickCount.Should().Be(0);
        routed.Should().SatisfyRespectively(
            item =>
            {
                item.EventType.Should().Be(SvgPointerEventType.Move);
                item.ElementId.Should().Be("inner");
                item.TargetId.Should().Be("inner");
            },
            item =>
            {
                item.EventType.Should().Be(SvgPointerEventType.Release);
                item.ElementId.Should().Be("inner");
                item.TargetId.Should().Be("inner");
            });
    }

    [Fact]
    public void dispatcher_tracks_hovered_element()
    {
        //Arrange
        using var svg = new GfxSvg();
        svg.FromSvg(NestedSvg);

        var dispatcher = new SvgInteractionDispatcher();

        //Act + Assert
        dispatcher.HandlePointerMoved(svg, CreateInput(30, 30, SvgMouseButton.None));
        (dispatcher.HoveredElement?.ID).Should().Be("inner");

        dispatcher.HandlePointerMoved(svg, CreateInput(10, 10, SvgMouseButton.None));
        (dispatcher.HoveredElement?.ID).Should().Be("outer");

        dispatcher.HandlePointerExited(CreateInput(0, 0, SvgMouseButton.None));
        dispatcher.HoveredElement.Should().BeNull();
    }

    private static SvgPointerInput CreateInput(float x, float y, SvgMouseButton button, int clickCount = 0)
    {
        return new SvgPointerInput(
            new GfxPoint(x, y),
            SvgPointerDeviceType.Mouse,
            button,
            clickCount,
            0,
            altKey: false,
            shiftKey: false,
            ctrlKey: false,
            sessionId: "mouse");
    }
}
