using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class EditingHelpersTests
{
    [Fact]
    public void find_commands_returns_matching_commands()
    {
        //Arrange
        var picture = new GfxPicture(
            GfxRect.Create(0, 0, 10, 10),
            new List<CanvasCommand>
            {
                new DrawPathCanvasCommand(CloneTestData.CreatePath(), CloneTestData.CreatePaint()),
                new SaveCanvasCommand(1)
            });

        //Act
        var commands = picture.FindCommands<DrawPathCanvasCommand>().ToList();

        //Assert
        commands.Should().ContainSingle();
        commands[0].Should().BeOfType<DrawPathCanvasCommand>();
    }

    [Fact]
    public void replace_commands_removes_and_replaces()
    {
        //Arrange
        var originalPath = CloneTestData.CreatePath();
        var newPath = CloneTestData.CreatePath();
        var commands = new List<CanvasCommand>
        {
            new DrawTextCanvasCommand("Text", 1, 2, null),
            new DrawPathCanvasCommand(originalPath, null)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act
        var replaced = picture.ReplaceCommands(command =>
            command is DrawTextCanvasCommand
                ? null
                : new DrawPathCanvasCommand(newPath, null));

        //Assert
        replaced.Should().Be(2);
        commands.Should().ContainSingle();
        var drawPath = commands[0].Should().BeOfType<DrawPathCanvasCommand>().Which;
        drawPath.Path.Should().BeSameAs(newPath);
    }

    [Fact]
    public void find_commands_traverses_nested_pictures()
    {
        //Arrange
        var nestedPicture = new GfxPicture(
            GfxRect.Create(0, 0, 10, 10),
            new List<CanvasCommand>
            {
                new DrawPathCanvasCommand(CloneTestData.CreatePath(), CloneTestData.CreatePaint())
            });
        var picture = new GfxPicture(
            GfxRect.Create(0, 0, 10, 10),
            new List<CanvasCommand>
            {
                new DrawPictureCanvasCommand(nestedPicture)
            });

        //Act
        var commands = picture.FindCommands<DrawPathCanvasCommand>().ToList();

        //Assert
        commands.Should().ContainSingle();
    }

    [Fact]
    public void update_paints_in_place_updates_unique_paints()
    {
        //Arrange
        var sharedPaint = CloneTestData.CreatePaint();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), sharedPaint),
            new DrawImageCanvasCommand(CloneTestData.CreateImage(), GfxRect.Create(0, 0, 1, 1), GfxRect.Create(0, 0, 1, 1), sharedPaint)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act
        var updated = picture.UpdatePaints(
            paint => paint.Color is { },
            paint => paint.Color = new GfxColor(9, 9, 9, 9));

        //Assert
        updated.Should().Be(1);
        sharedPaint.Color.Should().Be(new GfxColor(9, 9, 9, 9));
        ((DrawPathCanvasCommand)commands[0]).Paint.Should().BeSameAs(sharedPaint);
    }

    [Fact]
    public void update_paints_clone_on_write_shared_paint_uses_clone()
    {
        //Arrange
        var sharedPaint = CloneTestData.CreatePaint();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), sharedPaint),
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), sharedPaint)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act + Assert
        var updated = picture.UpdatePaints(
            paint => paint.Color is { },
            paint => paint.Color = new GfxColor(7, 7, 7, 7),
            EditMode.CloneOnWrite);

        updated.Should().Be(1);
        var first = ((DrawPathCanvasCommand)commands[0]).Paint!;
        var second = ((DrawPathCanvasCommand)commands[1]).Paint!;
        first.Should().NotBeSameAs(sharedPaint);
        second.Should().BeSameAs(first);
        sharedPaint.Color.Should().Be(new GfxColor(1, 2, 3, 4));
        first.Color.Should().Be(new GfxColor(7, 7, 7, 7));
    }

    [Fact]
    public void update_paints_clone_on_write_leaves_non_matching_paints()
    {
        //Arrange
        var paintA = CloneTestData.CreatePaint();
        var paintB = CloneTestData.CreatePaint();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), paintA),
            new DrawPathCanvasCommand(CloneTestData.CreatePath(), paintB)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        //Act + Assert
        var updated = picture.UpdatePaints(
            paint => ReferenceEquals(paint, paintA),
            paint => paint.Color = new GfxColor(4, 4, 4, 4),
            EditMode.CloneOnWrite);

        updated.Should().Be(1);
        var updatedPaint = ((DrawPathCanvasCommand)commands[0]).Paint!;
        var untouchedPaint = ((DrawPathCanvasCommand)commands[1]).Paint!;
        updatedPaint.Should().NotBeSameAs(paintA);
        untouchedPaint.Should().BeSameAs(paintB);
    }

    [Fact]
    public void update_paths_in_place_updates_unique_paths()
    {
        //Arrange
        var sharedPath = CloneTestData.CreatePath();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(sharedPath, null),
            new DrawTextOnPathCanvasCommand("Text", sharedPath, 0, 0, null)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);
        var originalCount = sharedPath.Commands!.Count;

        //Act
        var updated = picture.UpdatePaths(
            path => ReferenceEquals(path, sharedPath),
            path => path.LineTo(9, 9));

        //Assert
        updated.Should().Be(1);
        sharedPath.Commands!.Count.Should().Be(originalCount + 1);
        ((DrawPathCanvasCommand)commands[0]).Path.Should().BeSameAs(sharedPath);
    }

    [Fact]
    public void update_paths_clone_on_write_clones_shared_path()
    {
        //Arrange
        var sharedPath = CloneTestData.CreatePath();
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(sharedPath, null),
            new DrawPathCanvasCommand(sharedPath, null)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);
        var originalCount = sharedPath.Commands!.Count;

        //Act + Assert
        var updated = picture.UpdatePaths(
            path => ReferenceEquals(path, sharedPath),
            path => path.LineTo(9, 9),
            EditMode.CloneOnWrite);

        updated.Should().Be(1);
        var first = ((DrawPathCanvasCommand)commands[0]).Path!;
        var second = ((DrawPathCanvasCommand)commands[1]).Path!;
        first.Should().NotBeSameAs(sharedPath);
        second.Should().BeSameAs(first);
        sharedPath.Commands!.Count.Should().Be(originalCount);
        first.Commands!.Count.Should().Be(originalCount + 1);
    }

    [Fact]
    public void update_paths_clone_on_write_updates_clip_paths()
    {
        //Arrange
        var clipPath = CloneTestData.CreateClipPath();
        var commands = new List<CanvasCommand>
        {
            new ClipPathCanvasCommand(clipPath, GfxClipOperation.Intersect, false)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);

        var updated = picture.UpdatePaths(
            path => path.Commands is { Count: > 0 },
            path => path.LineTo(5, 5),
            EditMode.CloneOnWrite);

        //Act
        var updatedClip = ((ClipPathCanvasCommand)commands[0]).ClipPath!;
        //Assert
        updatedClip.Should().NotBeSameAs(clipPath);
        updated.Should().Be(2);
    }

    [Fact]
    public void update_paths_clone_on_write_shared_path_updates_once()
    {
        //Arrange
        var sharedPath = CloneTestData.CreatePath();
        var clipPath = new ClipPath();
        clipPath.Clips!.Add(new PathClip { Path = sharedPath });
        var commands = new List<CanvasCommand>
        {
            new DrawPathCanvasCommand(sharedPath, null),
            new ClipPathCanvasCommand(clipPath, GfxClipOperation.Intersect, false)
        };
        var picture = new GfxPicture(GfxRect.Create(0, 0, 10, 10), commands);
        var originalCount = sharedPath.Commands!.Count;

        //Act + Assert
        var updated = picture.UpdatePaths(
            path => ReferenceEquals(path, sharedPath),
            path => path.LineTo(5, 5),
            EditMode.CloneOnWrite);

        updated.Should().Be(1);
        var updatedDrawPath = ((DrawPathCanvasCommand)commands[0]).Path!;
        var updatedClipPath = ((ClipPathCanvasCommand)commands[1]).ClipPath!;
        var updatedClipPathPath = updatedClipPath.Clips![0].Path!;
        updatedDrawPath.Should().NotBeSameAs(sharedPath);
        updatedClipPathPath.Should().BeSameAs(updatedDrawPath);
        updatedDrawPath.Commands!.Count.Should().Be(originalCount + 1);
        sharedPath.Commands!.Count.Should().Be(originalCount);
    }

    [Fact]
    public void path_update_commands_replaces_matching_commands()
    {
        //Arrange
        var path = new GfxPath();
        path.MoveTo(1, 2);
        path.LineTo(3, 4);

        //Act
        var updated = path.UpdateCommands(
            command => command is MoveToPathCommand,
            command => new MoveToPathCommand(9, 10));

        //Assert
        updated.Should().Be(1);
        var move = path.Commands![0].Should().BeOfType<MoveToPathCommand>().Which;
        move.X.Should().Be(9);
        move.Y.Should().Be(10);
    }

    [Fact]
    public void path_transform_maps_commands()
    {
        //Arrange
        var path = new GfxPath();
        path.MoveTo(1, 2);
        path.LineTo(3, 4);
        path.AddCircle(1, 1, 2);

        var matrix = GfxMatrix.CreateTranslation(2, 3);
        //Act
        path.Transform(matrix);

        //Assert
        var move = path.Commands![0].Should().BeOfType<MoveToPathCommand>().Which;
        var line = path.Commands![1].Should().BeOfType<LineToPathCommand>().Which;
        var circle = path.Commands![2].Should().BeOfType<AddCirclePathCommand>().Which;
        move.X.Should().Be(3);
        move.Y.Should().Be(5);
        line.X.Should().Be(5);
        line.Y.Should().Be(7);
        circle.X.Should().Be(3);
        circle.Y.Should().Be(4);
    }

    [Fact]
    public void path_transform_converts_circle_to_oval_on_non_uniform_scale()
    {
        //Arrange
        var path = new GfxPath();
        path.AddCircle(1, 1, 2);

        var matrix = GfxMatrix.CreateScale(2, 3);
        //Act
        path.Transform(matrix);

        //Assert
        path.Commands![0].Should().BeOfType<AddOvalPathCommand>();
    }

    [Fact]
    public void path_transform_throws_on_rotation()
    {
        //Arrange
        var path = new GfxPath();
        //Act
        path.MoveTo(1, 2);

        //Assert
        FluentActions.Invoking(() => path.Transform(GfxMatrix.CreateRotationDegrees(90))).Should().ThrowExactly<NotSupportedException>();
    }

    [Fact]
    public void path_transform_flips_arc_sweep_on_reflection()
    {
        //Arrange
        var path = new GfxPath();
        path.ArcTo(2, 3, 0, GfxPathArcSize.Small, GfxPathDirection.Clockwise, 4, 5);

        //Act
        path.Transform(GfxMatrix.CreateScale(-1, 1));

        //Assert
        var arc = path.Commands![0].Should().BeOfType<ArcToPathCommand>().Which;
        arc.Sweep.Should().Be(GfxPathDirection.CounterClockwise);
    }

    [Fact]
    public void apply_color_transform_updates_color()
    {
        //Arrange
        var paint = CloneTestData.CreatePaint();

        //Act
        paint.ApplyColorTransform(color => new GfxColor(8, 8, 8, color.Alpha));

        //Assert
        paint.Color.Should().Be(new GfxColor(8, 8, 8, 4));
    }

    [Fact]
    public void apply_shader_transform_updates_shader()
    {
        //Arrange
        var paint = CloneTestData.CreatePaint();
        var newShader = GfxShader.CreateColor(new GfxColor(9, 9, 9, 9), GfxColorSpace.Srgb);

        //Act
        paint.ApplyShaderTransform(_ => newShader);

        //Assert
        paint.Shader.Should().BeSameAs(newShader);
    }

    [Fact]
    public void canvas_command_visitor_visits_expected_command()
    {
        //Arrange
        var visited = new List<string>();
        var visitor = new TrackingVisitor(visited);
        var command = new DrawTextCanvasCommand("Text", 1, 2, null);

        //Act
        command.Accept(visitor);

        //Assert
        visited.Should().ContainSingle();
        visited[0].Should().Be(nameof(DrawTextCanvasCommand));
    }

    private sealed class TrackingVisitor : ICanvasCommandVisitor
    {
        private readonly IList<string> _visited;

        public TrackingVisitor(IList<string> visited) => _visited = visited;

        public void Visit(ClipPathCanvasCommand cmd) => _visited.Add(nameof(ClipPathCanvasCommand));
        public void Visit(ClipRectCanvasCommand cmd) => _visited.Add(nameof(ClipRectCanvasCommand));
        public void Visit(DrawImageCanvasCommand cmd) => _visited.Add(nameof(DrawImageCanvasCommand));
        public void Visit(DrawPictureCanvasCommand cmd) => _visited.Add(nameof(DrawPictureCanvasCommand));
        public void Visit(DrawPathCanvasCommand cmd) => _visited.Add(nameof(DrawPathCanvasCommand));
        public void Visit(DrawTextBlobCanvasCommand cmd) => _visited.Add(nameof(DrawTextBlobCanvasCommand));
        public void Visit(DrawTextCanvasCommand cmd) => _visited.Add(nameof(DrawTextCanvasCommand));
        public void Visit(DrawTextOnPathCanvasCommand cmd) => _visited.Add(nameof(DrawTextOnPathCanvasCommand));
        public void Visit(RestoreCanvasCommand cmd) => _visited.Add(nameof(RestoreCanvasCommand));
        public void Visit(SaveCanvasCommand cmd) => _visited.Add(nameof(SaveCanvasCommand));
        public void Visit(SaveLayerCanvasCommand cmd) => _visited.Add(nameof(SaveLayerCanvasCommand));
        public void Visit(SetMatrixCanvasCommand cmd) => _visited.Add(nameof(SetMatrixCanvasCommand));
    }
}
