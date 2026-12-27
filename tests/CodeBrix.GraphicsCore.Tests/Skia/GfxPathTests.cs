using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using ParsePathTest = System.Tuple<System.String, CodeBrix.GraphicsCore.Skia.GfxRect>;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxPathTests : GfxTest
{
	private static readonly List<ParsePathTest> parsePathTestCases = new List<ParsePathTest> {
		new ParsePathTest (
			"M1,1 l-2.58-2.828-3.82-0.113, 1.9-3.3223-1.08-3.6702, 3.75,0.7744,3.16-2.1551,0.42,3.8008,3.02,2.3384-3.48,1.574-1.29,3.601z",
			new GfxRect (-5.39999962f, -10.3142f, 5.77000046f, 1.0f)),
		new ParsePathTest (
			"",
			new GfxRect (0, 0, 0, 0)),
		new ParsePathTest (
			"M0,0L10,10",
			new GfxRect (0, 0, 10f, 10f)),
		new ParsePathTest (
			"M-5.5,-0.5 Q 0 0 6,6.50",
			new GfxRect (-5.5f, -0.5f, 6, 6.5f)),
	};

	private static void TestToFromSvgPath(GfxPath path)
	{
		var str = path.ToSvgPathData();
		str.Should().NotBeNull();

		var path2 = GfxPath.ParseSvgPathData(str);
		path2.Should().NotBeNull();

		var str2 = path2.ToSvgPathData();
		str2.Should().NotBeNull();

		str2.Should().Be(str);
	}

	[Fact]
	public void path_points_are_correct()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		// set up the xamagon
		builder.MoveTo(71.4311121f, 56f);
		builder.CubicTo(68.6763107f, 56.0058575f, 65.9796704f, 57.5737917f, 64.5928855f, 59.965729f);
		builder.LineTo(43.0238921f, 97.5342563f);
		builder.CubicTo(41.6587026f, 99.9325978f, 41.6587026f, 103.067402f, 43.0238921f, 105.465744f);
		builder.LineTo(64.5928855f, 143.034271f);
		builder.CubicTo(65.9798162f, 145.426228f, 68.6763107f, 146.994582f, 71.4311121f, 147f);
		builder.LineTo(114.568946f, 147f);
		builder.CubicTo(117.323748f, 146.994143f, 120.020241f, 145.426228f, 121.407172f, 143.034271f);
		builder.LineTo(142.976161f, 105.465744f);
		builder.CubicTo(144.34135f, 103.067402f, 144.341209f, 99.9325978f, 142.976161f, 97.5342563f);
		builder.LineTo(121.407172f, 59.965729f);
		builder.CubicTo(120.020241f, 57.5737917f, 117.323748f, 56.0054182f, 114.568946f, 56f);
		builder.LineTo(71.4311121f, 56f);
		builder.Close();
		//Act
		using var path = builder.Detach();

		//Assert
		// the right number/count
		path.PointCount.Should().Be(25);
		path.Points.Length.Should().Be(25);

		// the right value
		path.GetPoint(1).Should().Be(new GfxPoint(68.6763107f, 56.0058575f));
		path.Points[1].Should().Be(new GfxPoint(68.6763107f, 56.0058575f));

		// the right segment masks
		path.SegmentMasks.Should().Be(GfxPathSegmentMask.Cubic | GfxPathSegmentMask.Line);
	}

	[Fact]
	public void path_contains_point()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.AddRect(GfxRect.Create(10, 10, 100, 100), GfxPathDirection.Clockwise);
		//Act
		using var path = builder.Detach();

		//Assert
		path.Contains(30, 30).Should().BeTrue();
		path.Contains(5, 30).Should().BeFalse();
	}

	[Fact]
	public void path_contains_point_in_round_rect()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		var rrect = new GfxRoundRect(GfxRect.Create(10, 10, 100, 100), 5, 5);
		builder.AddRoundRect(rrect);
		//Act
		using var path = builder.Detach();

		//Assert
		path.Contains(30, 30).Should().BeTrue();
		path.Contains(5, 30).Should().BeFalse();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void get_last_point()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(0, 0);
		builder.LineTo(10, 20);
		//Act
		using var path = builder.Detach();

		//Assert
		path.LastPoint.Should().Be(new GfxPoint(10, 20));
	}

	[Fact]
	public void thumbtack_shape_is_concave()
	{
		//Arrange
		// based on test_skbug_3469

		using var builder = new GfxPathBuilder();
		builder.MoveTo(20, 20);
		builder.QuadTo(20, 50, 80, 50);
		builder.QuadTo(20, 50, 20, 80);
		//Act
		using var path = builder.Detach();

		//Assert
		path.Convexity.Should().Be(GfxPathConvexity.Concave);
	}

	[Fact]
	public void raw_iterator_returns_correct_points_and_verb()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(20, 20);
		builder.QuadTo(20, 50, 80, 50);
		builder.QuadTo(20, 50, 20, 80);
		//Act
		using var path = builder.Detach();

		//Assert
		using (var iter = path.CreateRawIterator())
		{
			var points = new GfxPoint[4];

			var verb = iter.Next(points);
			verb.Should().Be(GfxPathVerb.Move);
			points.Should().Equal(new[] { new GfxPoint(20, 20), GfxPoint.Empty, GfxPoint.Empty, GfxPoint.Empty });

			verb = iter.Next(points);
			verb.Should().Be(GfxPathVerb.Quad);
			points.Should().Equal(new[] { new GfxPoint(20, 20), new GfxPoint(20, 50), new GfxPoint(80, 50), GfxPoint.Empty });

			verb = iter.Next(points);
			verb.Should().Be(GfxPathVerb.Quad);
			points.Should().Equal(new[] { new GfxPoint(80, 50), new GfxPoint(20, 50), new GfxPoint(20, 80), GfxPoint.Empty });

			verb = iter.Next(points);
			verb.Should().Be(GfxPathVerb.Done);
			// note: when the iteration is Done, it doesn't touch the points
			points.Should().Equal(new[] { new GfxPoint(80, 50), new GfxPoint(20, 50), new GfxPoint(20, 80), GfxPoint.Empty });
		}
	}

	[Fact]
	public void path_consistent_after_close()
	{
		//Arrange
		// based on test_path_close_issue1474

		// This test checks that r{Line,Quad,Conic,Cubic}To following a close()
		// are relative to the point we close to, not relative to the point we close from.
		GfxPoint last;

		// Test rLineTo().
		using var builder1 = new GfxPathBuilder();
		builder1.RLineTo(0, 100);
		builder1.RLineTo(100, 0);
		builder1.Close();          // Returns us back to 0,0.
		builder1.RLineTo(50, 50);  // This should go to 50,50.
		using var path1 = builder1.Detach();

		//Act
		last = path1.LastPoint;
		//Act + Assert
		last.X.Should().Be(50);
		last.Y.Should().Be(50);

		// Test rQuadTo().
		using var builder2 = new GfxPathBuilder();
		builder2.RLineTo(0, 100);
		builder2.RLineTo(100, 0);
		builder2.Close();
		builder2.RQuadTo(50, 50, 75, 75);
		using var path2 = builder2.Detach();

		last = path2.LastPoint;
		last.X.Should().Be(75);
		last.Y.Should().Be(75);

		// Test rConicTo().
		using var builder3 = new GfxPathBuilder();
		builder3.RLineTo(0, 100);
		builder3.RLineTo(100, 0);
		builder3.Close();
		builder3.RConicTo(50, 50, 85, 85, 2);
		using var path3 = builder3.Detach();

		last = path3.LastPoint;
		last.X.Should().Be(85);
		last.Y.Should().Be(85);

		// Test rCubicTo().
		using var builder4 = new GfxPathBuilder();
		builder4.RLineTo(0, 100);
		builder4.RLineTo(100, 0);
		builder4.Close();
		builder4.RCubicTo(50, 50, 85, 85, 95, 95);
		using var path4 = builder4.Detach();

		last = path4.LastPoint;
		last.X.Should().Be(95);
		last.Y.Should().Be(95);
	}

	[Fact]
	public void parse_path_returns_valid_path()
	{
		//Act + Assert
		// based on ParsePath

		foreach (var test in parsePathTestCases)
		{
			var path = GfxPath.ParseSvgPathData(test.Item1);

			path.Should().NotBeNull();
			path.Bounds.Should().Be(test.Item2);

			TestToFromSvgPath(path);
		}

		var r = GfxRect.Create(0, 0, 10, 10.5f);
		using var builder = new GfxPathBuilder();
		builder.AddRect(r);
		using var p1 = builder.Detach();
		TestToFromSvgPath(p1);

		builder.AddOval(r);
		using var p2 = builder.Detach();
		TestToFromSvgPath(p2);

		builder.AddRoundRect(r, 4, 4.5f);
		using var p3 = builder.Detach();
		TestToFromSvgPath(p3);
	}

	[Fact]
	public void path_bounds_and_region_bounds_match()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(10, 10);
		builder.LineTo(90, 90);
		var path = builder.Detach();

		//Act
		var bounds = path.Bounds;
		//Act + Assert
		bounds.Left.Should().Be(10f);
		bounds.Top.Should().Be(10f);
		bounds.Right.Should().Be(90f);
		bounds.Bottom.Should().Be(90f);

		var region = new GfxRegion();
		region.SetRect(new GfxRectI(10, 10, 90, 90));

		var regionBounds = region.Bounds;
		((float)regionBounds.Left).Should().Be(10f);
		((float)regionBounds.Top).Should().Be(10f);
		((float)regionBounds.Right).Should().Be(90f);
		((float)regionBounds.Bottom).Should().Be(90f);
	}

	[Fact]
	public void bounds_and_tight_bound_are_correct()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(-6.2157825e-7f, -25.814698f);
		builder.RCubicTo(-34.64102137842175f, 19.9999998f, 0f, 40f, 0f, 40f);
		using GfxPath path = builder.Detach();

		//Act
		var bounds = path.Bounds;
		//Act + Assert
		((double)bounds.Left).Should().BeApproximately((double)-34.641022f, 0.000001);
		((double)bounds.Top).Should().BeApproximately((double)-25.814698f, 0.000001);
		((double)bounds.Right).Should().BeApproximately((double)-6.215782e-07f, 0.000001);
		((double)bounds.Bottom).Should().BeApproximately((double)14.185303f, 0.000001);

		var tightBounds = path.TightBounds;
		((double)tightBounds.Left).Should().BeApproximately((double)-15.39601f, 0.000001);
		((double)tightBounds.Top).Should().BeApproximately((double)-25.814698f, 0.000001);
		((double)tightBounds.Right).Should().BeApproximately((double)-6.2157825e-7f, 0.000001);
		((double)tightBounds.Bottom).Should().BeApproximately((double)14.185303f, 0.000001);
	}

	[Fact]
	public void measuring_segements_works()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(10f, 10f);
		builder.LineTo(110f, 10f);
		//Act
		using GfxPath path = builder.Detach();

		//Act + Assert
		path.SegmentMasks.Should().Be(GfxPathSegmentMask.Line);

		var measure = new GfxPathMeasure(path);

		measure.Length.Should().Be(100f);

		using var segBuilder = new GfxPathBuilder();
		var result = measure.GetSegment(20, 50, segBuilder, true);
		result.Should().BeTrue();
		using var segment = segBuilder.Detach();
		segment.PointCount.Should().Be(2);
		segment.Points[0].Should().Be(new GfxPoint(30, 10));
		segment.Points[1].Should().Be(new GfxPoint(60, 10));
	}

	[Fact]
	public void tight_bounds_for_enclosed_path_is_not_zero()
	{
		//Arrange
		var rect = GfxRect.Create(10, 20, 28.889f, 28.889f);

		using var builder = new GfxPathBuilder();
		builder.MoveTo(10, 20);
		builder.CubicTo(10, 20, 30, 40, 30, 40);
		builder.CubicTo(50, 60, 30, 40, 30, 40);
		var path = builder.Detach();

		//Act
		var bounds = path.ComputeTightBounds();

		//Assert
		bounds.Left.Should().Be(rect.Left);
		bounds.Top.Should().Be(rect.Top);
		((double)bounds.Right).Should().BeApproximately((double)rect.Right, 0.001);
		((double)bounds.Bottom).Should().BeApproximately((double)rect.Bottom, 0.001);
	}

	[Fact]
	public void rect_path_is_rect()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		var rect = GfxRect.Create(10, 10, 100, 100);
		builder.AddRect(rect, GfxPathDirection.CounterClockwise);
		//Act
		using var path = builder.Detach();

		//Assert
		path.IsOval.Should().BeFalse();
		path.IsLine.Should().BeFalse();
		path.IsRect.Should().BeTrue();
		path.IsRoundRect.Should().BeFalse();
		path.GetRect(out var isClosed, out var dir).Should().Be(rect);
		isClosed.Should().BeTrue();
		dir.Should().Be(GfxPathDirection.CounterClockwise);
	}

	[Fact]
	public void round_rect_path_is_round_rect()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		var rrect = new GfxRoundRect(GfxRect.Create(10, 10, 100, 100), 5, 5);
		builder.AddRoundRect(rrect);
		//Act
		using var path = builder.Detach();

		//Assert
		path.IsOval.Should().BeFalse();
		path.IsLine.Should().BeFalse();
		path.IsRect.Should().BeFalse();
		path.IsRoundRect.Should().BeTrue();
		path.GetRoundRect().Rect.Should().Be(rrect.Rect);
		path.GetRoundRect().Radii.Should().Equal(rrect.Radii);
	}

	[Fact]
	public void line_path_is_line()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.LineTo(new GfxPoint(100, 100));
		//Act
		using var path = builder.Detach();

		//Assert
		path.IsOval.Should().BeFalse();
		path.IsLine.Should().BeTrue();
		path.IsRect.Should().BeFalse();
		path.IsRoundRect.Should().BeFalse();
		path.GetLine().Should().Equal(new[] { GfxPoint.Empty, new GfxPoint(100, 100) });
	}

	[Fact]
	public void oval_path_is_oval()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		var rect = GfxRect.Create(10, 10, 100, 100);
		builder.AddOval(rect);
		//Act
		using var path = builder.Detach();

		//Assert
		path.IsOval.Should().BeTrue();
		path.IsLine.Should().BeFalse();
		path.IsRect.Should().BeFalse();
		path.IsRoundRect.Should().BeFalse();
		path.GetOvalBounds().Should().Be(rect);
	}

	[Fact]
	public void trim_path_effect_works_inverted()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(0, 50);
		builder.LineTo(new GfxPoint(100, 50));
		//Act
		using var path = builder.Detach();

		//Assert
		using (var bitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var canvas = new GfxCanvas(bitmap))
		{
			canvas.Clear(GfxColors.White);

			// draw the base path
			using (var paint = new GfxPaint())
			{
				paint.Style = GfxPaintStyle.Stroke;
				paint.StrokeWidth = 20;
				paint.Color = GfxColors.Black;

				canvas.DrawPath(path, paint);
			}

			// should be black
			bitmap.GetPixel(10, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(50, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(90, 50).Should().Be(GfxColors.Black);

			// draw the path with an effect (reversed)
			using (var paint = new GfxPaint())
			{
				paint.Style = GfxPaintStyle.Stroke;
				paint.StrokeWidth = 20;
				paint.Color = GfxColors.Red;

				// attach the effect
				paint.PathEffect = GfxPathEffect.CreateTrim(0.3f, 0.7f, GfxTrimPathEffectMode.Inverted);

				canvas.DrawPath(path, paint);
			}

			// should be red
			bitmap.GetPixel(10, 50).Should().Be(GfxColors.Red);
			bitmap.GetPixel(50, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(90, 50).Should().Be(GfxColors.Red);
		}
	}

	[Fact]
	public void trim_path_effect_works()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(0, 50);
		builder.LineTo(new GfxPoint(100, 50));
		//Act
		using var path = builder.Detach();

		//Assert
		using (var bitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var canvas = new GfxCanvas(bitmap))
		{
			canvas.Clear(GfxColors.White);

			// draw the base path
			using (var paint = new GfxPaint())
			{
				paint.Style = GfxPaintStyle.Stroke;
				paint.StrokeWidth = 20;
				paint.Color = GfxColors.Black;

				canvas.DrawPath(path, paint);
			}

			// should be black
			bitmap.GetPixel(10, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(50, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(90, 50).Should().Be(GfxColors.Black);

			// draw the path with an effect
			using (var paint = new GfxPaint())
			{
				paint.Style = GfxPaintStyle.Stroke;
				paint.StrokeWidth = 20;
				paint.Color = GfxColors.Red;

				// attach the effect
				paint.PathEffect = GfxPathEffect.CreateTrim(0.3f, 0.7f);

				canvas.DrawPath(path, paint);
			}

			// should be red
			bitmap.GetPixel(10, 50).Should().Be(GfxColors.Black);
			bitmap.GetPixel(50, 50).Should().Be(GfxColors.Red);
			bitmap.GetPixel(90, 50).Should().Be(GfxColors.Black);
		}
	}

	[Fact]
	public void to_winding()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.AddRect(new GfxRect(1, 2, 3, 4));
		using var path = builder.Detach();

		using var result = new GfxPath();

		//Act
		path.FillType = GfxPathFillType.Winding;
		//Act + Assert
		path.ToWinding(result).Should().BeTrue();
		result.Should().NotBe(path);
		path.FillType.Should().Be(GfxPathFillType.Winding);

		path.FillType = GfxPathFillType.EvenOdd;
		path.ToWinding(result).Should().BeTrue();
		result.Should().NotBe(path);
		result.FillType.Should().Be(GfxPathFillType.Winding);
	}

	// --- Lazy-batching correctness -------------------------------------------------------
	// The following tests exercise the interaction between the [Obsolete] GfxPath mutation
	// methods (which batch into an internal GfxPathBuilder) and external/internal readers.
	// They fail if GfxPath.Handle does not flush the pending builder, or if the backward-
	// compat [Obsolete] overloads that take GfxPath dst don't correctly move geometry in.

#pragma warning disable CS0618 // Obsolete GfxPath mutation/dst APIs are intentional here.

	[Fact]
	public void batched_mutations_visible_through_sk_path_builder_add_path()
	{
		//Arrange
		// GfxPathBuilder.AddPath reads other.Handle directly in native code.
		// Without Handle-flush, the batched MoveTo/LineTo would be invisible.
		using var path = new GfxPath();
		path.MoveTo(10, 20);
		path.LineTo(30, 40);

		using var builder = new GfxPathBuilder();
		builder.AddPath(path);
		//Act
		using var snapshot = builder.Snapshot();

		//Assert
		snapshot.PointCount.Should().Be(2);
		snapshot.Points[0].Should().Be(new GfxPoint(10, 20));
		snapshot.Points[1].Should().Be(new GfxPoint(30, 40));
	}

	[Fact]
	public void batched_mutations_visible_to_sk_region_set_path()
	{
		//Arrange
		// GfxRegion.SetPath reads path.Handle in the C shim.
		using var path = new GfxPath();
		path.AddRect(new GfxRect(0, 0, 100, 100));

		using var clip = new GfxRegion();
		clip.SetRect(new GfxRectI(-10, -10, 200, 200));

		//Act
		using var region = new GfxRegion();
		//Assert
		region.SetPath(path, clip).Should().BeTrue();
		region.Bounds.Should().Be(new GfxRectI(0, 0, 100, 100));
	}

	[Fact]
	public void batched_mutations_visible_to_sk_canvas_draw_path()
	{
		//Arrange
		// GfxCanvas.DrawPath reads path.Handle. Without flush, the rect wouldn't be drawn.
		using var bitmap = new GfxBitmap(new GfxImageInfo(100, 100));
		using var canvas = new GfxCanvas(bitmap);
		canvas.Clear(GfxColors.White);

		using var path = new GfxPath();
		path.AddRect(new GfxRect(0, 0, 50, 50));

		using var paint = new GfxPaint { Color = GfxColors.Red, Style = GfxPaintStyle.Fill };
		//Act
		canvas.DrawPath(path, paint);

		//Assert
		bitmap.GetPixel(25, 25).Should().Be(GfxColors.Red);
		bitmap.GetPixel(75, 75).Should().Be(GfxColors.White);
	}

	[Fact]
	public void mutate_read_mutate_read_cycle_is_consistent()
	{
		//Arrange
		// Exercises the flush/swap/rebuild-builder/flush chain.
		using var path = new GfxPath();
		path.MoveTo(0, 0);
		path.LineTo(10, 0);
		var boundsBeforeFlush = path.Bounds;   // forces flush, builder disposed

		path.LineTo(10, 10);                    // EnsureBuilder copies flushed state into a new builder
		path.Close();
		//Act
		var boundsAfterFlush = path.Bounds;

		//Assert
		boundsBeforeFlush.Should().Be(new GfxRect(0, 0, 10, 0));
		boundsAfterFlush.Should().Be(new GfxRect(0, 0, 10, 10));
	}

	[Fact]
	public void fill_type_stays_consistent_across_flush()
	{
		//Arrange
		// FillType setter writes to both native path and builder (if any); getter reads
		// from the native path. The invariant must survive a flush.
		using var path = new GfxPath();
		//Act
		path.FillType = GfxPathFillType.EvenOdd;
		//Act + Assert
		path.FillType.Should().Be(GfxPathFillType.EvenOdd);

		path.MoveTo(0, 0);      // creates builder, builder copies FillType from path
		path.LineTo(10, 0);
		path.FillType.Should().Be(GfxPathFillType.EvenOdd);

		path.FillType = GfxPathFillType.Winding;   // mirror to both
		_ = path.Bounds;                           // force flush
		path.FillType.Should().Be(GfxPathFillType.Winding);
	}

	// --- GfxPath-as-destination tests -----------------------------------------------------
	// A destination GfxPath may hold pending batched mutations. The operation must
	// overwrite those mutations (matching the "destination is overwritten" contract).

	[Fact]
	public void transform_with_destination_overwrites_batched_mutations()
	{
		//Arrange
		using var src = new GfxPath();
		src.MoveTo(0, 0);
		src.LineTo(10, 0);

		using var dst = new GfxPath();
		dst.MoveTo(999, 999);   // batched; must be overwritten, not appended

		var matrix = GfxMatrix.CreateTranslation(5, 5);
		//Act
		src.Transform(matrix, dst);

		//Assert
		dst.PointCount.Should().Be(2);
		dst.Points[0].Should().Be(new GfxPoint(5, 5));
		dst.Points[1].Should().Be(new GfxPoint(15, 5));
	}

	[Fact]
	public void op_with_destination_overwrites_batched_mutations()
	{
		//Arrange
		using var a = new GfxPath();
		a.AddRect(new GfxRect(0, 0, 10, 10));

		using var b = new GfxPath();
		b.AddRect(new GfxRect(5, 5, 15, 15));

		using var result = new GfxPath();
		//Act
		result.MoveTo(999, 999);   // batched; must be overwritten

		//Assert
		a.Op(b, GfxPathOp.Union, result).Should().BeTrue();
		result.Bounds.Should().Be(new GfxRect(0, 0, 15, 15));
	}

	[Fact]
	public void simplify_with_destination_overwrites_batched_mutations()
	{
		//Arrange
		using var path = new GfxPath();
		path.AddRect(new GfxRect(0, 0, 10, 10));

		using var result = new GfxPath();
		//Act
		result.MoveTo(999, 999);

		//Assert
		path.Simplify(result).Should().BeTrue();
		result.Bounds.Should().Be(new GfxRect(0, 0, 10, 10));
	}

	[Fact]
	public void to_winding_with_destination_overwrites_batched_mutations()
	{
		//Arrange
		using var path = new GfxPath();
		path.AddRect(new GfxRect(0, 0, 10, 10));
		path.FillType = GfxPathFillType.EvenOdd;

		using var result = new GfxPath();
		//Act
		result.MoveTo(999, 999);

		//Assert
		path.ToWinding(result).Should().BeTrue();
		result.FillType.Should().Be(GfxPathFillType.Winding);
		result.Bounds.Should().Be(new GfxRect(0, 0, 10, 10));
	}

	[Fact]
	public void sk_paint_get_fill_path_with_sk_path_dst_overwrites_batched_mutations()
	{
		//Arrange
		// Backward-compat overload restored as [Obsolete]. Goes through a temp
		// GfxPathBuilder and GfxPath.ReplaceFromBuilder. Pre-fix: CS1503 at compile time.
		using var paint = new GfxPaint { Style = GfxPaintStyle.Stroke, StrokeWidth = 2 };

		using var src = new GfxPath();
		src.AddRect(new GfxRect(0, 0, 10, 10));

		using var dst = new GfxPath();
		//Act
		dst.MoveTo(999, 999);

		//Assert
		paint.GetFillPath(src, dst).Should().BeTrue();
		(dst.VerbCount > 0).Should().BeTrue();
		(dst.Bounds.Width >= 10).Should().BeTrue();
		// The stroke expanded the rect — the batched MoveTo(999,999) must be gone.
		dst.Points.Should().NotContain(new GfxPoint(999, 999));
	}

	[Fact]
	public void sk_path_measure_get_segment_with_sk_path_dst_overwrites_batched_mutations()
	{
		//Arrange
		// Backward-compat overload restored as [Obsolete]. Pre-fix: CS1503 at compile time.
		using var path = new GfxPath();
		path.MoveTo(0, 0);
		path.LineTo(100, 0);

		using var measure = new GfxPathMeasure(path);

		using var dst = new GfxPath();
		//Act
		dst.MoveTo(999, 999);

		//Assert
		measure.GetSegment(0, 50, dst, true).Should().BeTrue();
		(dst.VerbCount > 0).Should().BeTrue();
		dst.Points.Should().NotContain(new GfxPoint(999, 999));
	}

	[Fact]
	public void transform_in_place_when_src_equals_dst()
	{
		//Arrange
		// Edge case: path.Transform(matrix, path) — native code computes the result
		// before the self-assignment overwrites, so it's safe.
		using var path = new GfxPath();
		path.MoveTo(0, 0);
		path.LineTo(10, 0);
		_ = path.Bounds; // force flush

		var matrix = GfxMatrix.CreateTranslation(5, 5);
		//Act
		path.Transform(matrix, path);

		//Assert
		path.PointCount.Should().Be(2);
		path.Points[0].Should().Be(new GfxPoint(5, 5));
		path.Points[1].Should().Be(new GfxPoint(15, 5));
	}

#pragma warning restore CS0618

	[Fact]
	public void path_with_pending_builder_mutations_survives_finalization()
	{
		//Act + Assert
		// Reproduces a finalizer-ordering crash: GfxPath holds a private GfxPathBuilder
		// for batched mutations. Both are GfxObjects with their own finalizers, and the
		// CLR may finalize the builder first. When the path's finalizer then accesses
		// path.Handle, the override calls FlushBuilder, which calls
		// sk_pathbuilder_detach_path on the builder's already-freed handle.
		MakeAndAbandon();

		CollectGarbage();
		CollectGarbage();

		// If the bug is present, the second collect crashes the finalizer thread on
		// sk_pathbuilder_detach_path(IntPtr.Zero). Reaching here without an unhandled
		// native exception means the disposal path skipped FlushBuilder correctly.

		static void MakeAndAbandon()
		{
			var path = new GfxPath();
			#pragma warning disable CS0618 // exercises the obsolete GfxPath methods on purpose
			path.MoveTo(0, 0);
			path.LineTo(10, 10);
			#pragma warning restore CS0618
			// drop both references; the builder is private and goes with it
		}
	}
}
