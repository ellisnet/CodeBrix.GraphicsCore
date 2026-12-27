using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxRegionTests : GfxTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void empty_region_is_empty()
	{
		//Act
		using var region = new GfxRegion();

		//Assert
		region.IsEmpty.Should().BeTrue();
		region.IsRect.Should().BeFalse();
		region.IsComplex.Should().BeFalse();
	}

	[Fact]
	public void rect_region_is_rect()
	{
		//Act
		using var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.IsRect.Should().BeTrue();
		region.IsComplex.Should().BeFalse();
	}

	[Fact]
	public void two_rect_region_is_complex()
	{
		//Arrange
		using var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));
		//Act
		region.Op(GfxRectI.Create(50, 50, 100, 100), GfxRegionOperation.Union);

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.IsRect.Should().BeFalse();
		region.IsComplex.Should().BeTrue();
	}

	[Fact]
	public void quick_contains_is_correct()
	{
		//Act
		using var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));

		//Assert
		region.QuickContains(GfxRectI.Create(50, 50, 100, 100)).Should().BeFalse();
		region.QuickContains(GfxRectI.Create(20, 20, 50, 50)).Should().BeTrue();
		region.QuickContains(GfxRectI.Create(200, 20, 50, 50)).Should().BeFalse();
	}

	[Fact]
	public void quick_reject_is_correct()
	{
		//Act
		using var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));

		//Assert
		region.QuickReject(GfxRectI.Create(50, 50, 100, 100)).Should().BeFalse();
		region.QuickReject(GfxRectI.Create(20, 20, 50, 50)).Should().BeFalse();
		region.QuickReject(GfxRectI.Create(200, 20, 50, 50)).Should().BeTrue();
	}

	[Fact]
	public void get_boundary_path_returns_not_null_path()
	{
		//Arrange
		using var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));
		region.Op(GfxRectI.Create(50, 50, 100, 100), GfxRegionOperation.Union);

		//Act
		using var path = region.GetBoundaryPath();

		//Assert
		path.Should().NotBeNull();
	}

	[Fact]
	public void from_path_without_clip_does_not_create_empty_region()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.AddRect(GfxRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		//Act
		using var region = new GfxRegion(path);

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.Bounds.Should().NotBe(GfxRectI.Empty);
		region.Bounds.Should().Be(GfxRectI.Truncate(path.Bounds));
	}

	[Fact]
	public void set_path_without_clip_does_not_create_empty_region()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.AddRect(GfxRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		using var region = new GfxRegion();
		//Act
		var isNonEmpty = region.SetPath(path);

		//Assert
		isNonEmpty.Should().BeTrue();
		region.Bounds.Should().Be(GfxRectI.Truncate(path.Bounds));
	}

	[Fact]
	public void set_path_with_empty_clip_does_creates_empty_region()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.AddRect(GfxRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		using var region = new GfxRegion();
		//Act
		var isNonEmpty = region.SetPath(path, new GfxRegion());

		//Assert
		region.IsEmpty.Should().BeTrue();
		isNonEmpty.Should().BeFalse();
		region.Bounds.Should().Be(GfxRectI.Empty);
	}

	[Fact]
	public void set_path_with_clip_does_creates_correct_region()
	{
		//Arrange
		var clipRect = new GfxRectI(25, 25, 50, 50);
		using var clip = new GfxRegion();
		clip.SetRect(clipRect);

		var rect = new GfxRectI(10, 20, 30, 40);
		using var builder = new GfxPathBuilder();
		builder.AddRect(rect);
		using var path = builder.Detach();

		using var region = new GfxRegion();
		//Act
		var isNonEmpty = region.SetPath(path, clip);

		//Assert
		isNonEmpty.Should().BeTrue();
		region.Bounds.Should().Be(GfxRectI.Intersect(clipRect, rect));
	}

	[Fact]
	public void empty_region_does_not_intersects_with_rect_i()
	{
		//Arrange
		using var region = new GfxRegion();

		//Act
		var rect = new GfxRectI(10, 20, 30, 40);

		//Assert
		region.Intersects(rect).Should().BeFalse();
	}

	// This was added for https://github.com/mono/SkiaSharp/issues/770
	[Fact]
	public void region_intersects_with_rect_i()
	{
		//Arrange
		using var region = new GfxRegion();
		region.SetRect(new GfxRectI(25, 25, 50, 50));

		//Act
		var rect = new GfxRectI(10, 20, 30, 40);

		//Assert
		region.Intersects(rect).Should().BeTrue();
	}

	[Fact]
	public void contains_returns_false_if_it_does_not_contain()
	{
		//Arrange
		using var region = new GfxRegion(new GfxRectI(30, 30, 40, 40));
		//Act
		using var region2 = new GfxRegion(new GfxRectI(25, 25, 50, 50));

		//Assert
		region.Contains(region2).Should().BeFalse();
	}

	[Fact]
	public void contains_returns_true_if_it_does_contain()
	{
		//Arrange
		using var region = new GfxRegion(new GfxRectI(25, 25, 50, 50));
		//Act
		using var region2 = new GfxRegion(new GfxRectI(30, 30, 40, 40));

		//Assert
		region.Contains(region2).Should().BeTrue();
	}

	[Fact]
	public void contains_returns_false_if_it_does_not_contain_point()
	{
		//Act
		using var region = new GfxRegion(new GfxRectI(30, 30, 40, 40));

		//Assert
		region.Contains(60, 60).Should().BeFalse();
	}

	[Fact]
	public void contains_returns_true_if_it_does_contain_point()
	{
		//Act
		using var region = new GfxRegion(new GfxRectI(25, 25, 50, 50));

		//Assert
		region.Contains(40, 40).Should().BeTrue();
	}

	[Fact]
	public void quick_contains_returns_true_if_it_does_contain()
	{
		//Act
		using var region = new GfxRegion(new GfxRectI(25, 25, 50, 50));

		//Assert
		region.QuickContains(new GfxRectI(30, 30, 40, 40)).Should().BeTrue();
	}

	[Fact]
	public void rect_iterator_has_correct_rects_for_empty()
	{
		//Arrange
		using var region = new GfxRegion();

		//Act
		using var iterator = region.CreateRectIterator();

		//Assert
		iterator.Next(out var rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);
	}

	[Fact]
	public void rect_iterator_has_correct_rects()
	{
		//Arrange
		var rectA = GfxRectI.Create(10, 10, 100, 100);
		var rectB = GfxRectI.Create(50, 50, 100, 100);

		using var region = new GfxRegion(rectA);
		region.Op(rectB, GfxRegionOperation.Union);

		//Act
		using var iterator = region.CreateRectIterator();

		//Assert
		iterator.Next(out var rect).Should().BeTrue();
		rect.Should().Be(GfxRectI.Create(10, 10, 100, 40));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(GfxRectI.Create(10, 50, 140, 60));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(GfxRectI.Create(50, 110, 100, 40));

		iterator.Next(out rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);
	}

	[Fact]
	public void clip_iterator_has_correct_rects()
	{
		//Arrange
		var rectA = GfxRectI.Create(10, 10, 100, 100);
		var rectB = GfxRectI.Create(50, 50, 100, 100);

		using var region = new GfxRegion(rectA);
		region.Op(rectB, GfxRegionOperation.Union);

		//Act
		using var iterator = region.CreateClipIterator(GfxRectI.Create(5, 5, 65, 65));

		//Assert
		iterator.Next(out var rect).Should().BeTrue();
		rect.Should().Be(GfxRectI.Create(10, 10, 100, 40));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(GfxRectI.Create(10, 50, 140, 60));

		iterator.Next(out rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((GfxRect)rect).Should().Be(GfxRect.Empty);
	}

	[Fact]
	public void span_iterator_has_correct_intercepts()
	{
		//Arrange
		var rectA = GfxRectI.Create(10, 10, 100, 100);
		var rectB = GfxRectI.Create(50, 50, 100, 100);

		using var region = new GfxRegion(rectA);
		region.Op(rectB, GfxRegionOperation.Union);

		//Act
		using var iterator = region.CreateSpanIterator(30, 5, 200);

		//Assert
		iterator.Next(out var left, out var right).Should().BeTrue();
		left.Should().Be(10);
		right.Should().Be(110);

		iterator.Next(out left, out right).Should().BeFalse();
		left.Should().Be(0);
		right.Should().Be(0);

		iterator.Next(out left, out right).Should().BeFalse();
		left.Should().Be(0);
		right.Should().Be(0);
	}

	// Regression test for the GfxRegion.SpanIterator native use-after-free.
	//
	// The native SkRegion::Spanerator keeps a raw pointer into the region's run data, so
	// the managed SpanIterator must root its GfxRegion for the iterator's whole lifetime -
	// exactly like the sibling RectIterator and ClipIterator already do. If it does not,
	// the region can be finalized while the iterator is still alive, freeing the native
	// runs the spanerator still points at -> use-after-free.
	[Fact]
	public void span_iterator_keeps_its_region_alive()
	{
		//Arrange
		var iterator = CreateDoomedSpanIterator(out var weakRegion);

		//Act
		// Finalize anything unrooted. Without the fix the region has no root once the
		// helper returns, so it is collected here even though the iterator lives on.
		CollectGarbage();

		//Act + Assert
		// The live iterator must keep its source region rooted (as its siblings do).
		weakRegion.IsAlive.Should().BeTrue("The GfxRegion was collected while its SpanIterator was still alive.");

		// The iterator must also still be usable: reading it must not touch freed memory.
		iterator.Next(out var left, out var right).Should().BeTrue();
		left.Should().Be(10);
		right.Should().Be(110);

		iterator.Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static GfxRegion.SpanIterator CreateDoomedSpanIterator(out WeakReference weakRegion)
	{
		// A two-rect (complex) region so the native spanerator points into real run data.
		var region = new GfxRegion(GfxRectI.Create(10, 10, 100, 100));
		region.Op(GfxRectI.Create(50, 50, 100, 100), GfxRegionOperation.Union);

		weakRegion = new WeakReference(region);

		// Only the returned iterator can keep `region` alive from here on.
		return region.CreateSpanIterator(30, 5, 200);
	}
}
