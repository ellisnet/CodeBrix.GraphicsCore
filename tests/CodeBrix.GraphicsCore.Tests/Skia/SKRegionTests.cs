using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKRegionTests : SKTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void empty_region_is_empty()
	{
		//Act
		using var region = new SKRegion();

		//Assert
		region.IsEmpty.Should().BeTrue();
		region.IsRect.Should().BeFalse();
		region.IsComplex.Should().BeFalse();
	}

	[Fact]
	public void rect_region_is_rect()
	{
		//Act
		using var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.IsRect.Should().BeTrue();
		region.IsComplex.Should().BeFalse();
	}

	[Fact]
	public void two_rect_region_is_complex()
	{
		//Arrange
		using var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));
		//Act
		region.Op(SKRectI.Create(50, 50, 100, 100), SKRegionOperation.Union);

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.IsRect.Should().BeFalse();
		region.IsComplex.Should().BeTrue();
	}

	[Fact]
	public void quick_contains_is_correct()
	{
		//Act
		using var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));

		//Assert
		region.QuickContains(SKRectI.Create(50, 50, 100, 100)).Should().BeFalse();
		region.QuickContains(SKRectI.Create(20, 20, 50, 50)).Should().BeTrue();
		region.QuickContains(SKRectI.Create(200, 20, 50, 50)).Should().BeFalse();
	}

	[Fact]
	public void quick_reject_is_correct()
	{
		//Act
		using var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));

		//Assert
		region.QuickReject(SKRectI.Create(50, 50, 100, 100)).Should().BeFalse();
		region.QuickReject(SKRectI.Create(20, 20, 50, 50)).Should().BeFalse();
		region.QuickReject(SKRectI.Create(200, 20, 50, 50)).Should().BeTrue();
	}

	[Fact]
	public void get_boundary_path_returns_not_null_path()
	{
		//Arrange
		using var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));
		region.Op(SKRectI.Create(50, 50, 100, 100), SKRegionOperation.Union);

		//Act
		using var path = region.GetBoundaryPath();

		//Assert
		path.Should().NotBeNull();
	}

	[Fact]
	public void from_path_without_clip_does_not_create_empty_region()
	{
		//Arrange
		using var builder = new SKPathBuilder();
		builder.AddRect(SKRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		//Act
		using var region = new SKRegion(path);

		//Assert
		region.IsEmpty.Should().BeFalse();
		region.Bounds.Should().NotBe(SKRectI.Empty);
		region.Bounds.Should().Be(SKRectI.Truncate(path.Bounds));
	}

	[Fact]
	public void set_path_without_clip_does_not_create_empty_region()
	{
		//Arrange
		using var builder = new SKPathBuilder();
		builder.AddRect(SKRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		using var region = new SKRegion();
		//Act
		var isNonEmpty = region.SetPath(path);

		//Assert
		isNonEmpty.Should().BeTrue();
		region.Bounds.Should().Be(SKRectI.Truncate(path.Bounds));
	}

	[Fact]
	public void set_path_with_empty_clip_does_creates_empty_region()
	{
		//Arrange
		using var builder = new SKPathBuilder();
		builder.AddRect(SKRect.Create(10, 20, 30, 40));
		using var path = builder.Detach();

		using var region = new SKRegion();
		//Act
		var isNonEmpty = region.SetPath(path, new SKRegion());

		//Assert
		region.IsEmpty.Should().BeTrue();
		isNonEmpty.Should().BeFalse();
		region.Bounds.Should().Be(SKRectI.Empty);
	}

	[Fact]
	public void set_path_with_clip_does_creates_correct_region()
	{
		//Arrange
		var clipRect = new SKRectI(25, 25, 50, 50);
		using var clip = new SKRegion();
		clip.SetRect(clipRect);

		var rect = new SKRectI(10, 20, 30, 40);
		using var builder = new SKPathBuilder();
		builder.AddRect(rect);
		using var path = builder.Detach();

		using var region = new SKRegion();
		//Act
		var isNonEmpty = region.SetPath(path, clip);

		//Assert
		isNonEmpty.Should().BeTrue();
		region.Bounds.Should().Be(SKRectI.Intersect(clipRect, rect));
	}

	[Fact]
	public void empty_region_does_not_intersects_with_rect_i()
	{
		//Arrange
		using var region = new SKRegion();

		//Act
		var rect = new SKRectI(10, 20, 30, 40);

		//Assert
		region.Intersects(rect).Should().BeFalse();
	}

	// This was added for https://github.com/mono/SkiaSharp/issues/770
	[Fact]
	public void region_intersects_with_rect_i()
	{
		//Arrange
		using var region = new SKRegion();
		region.SetRect(new SKRectI(25, 25, 50, 50));

		//Act
		var rect = new SKRectI(10, 20, 30, 40);

		//Assert
		region.Intersects(rect).Should().BeTrue();
	}

	[Fact]
	public void contains_returns_false_if_it_does_not_contain()
	{
		//Arrange
		using var region = new SKRegion(new SKRectI(30, 30, 40, 40));
		//Act
		using var region2 = new SKRegion(new SKRectI(25, 25, 50, 50));

		//Assert
		region.Contains(region2).Should().BeFalse();
	}

	[Fact]
	public void contains_returns_true_if_it_does_contain()
	{
		//Arrange
		using var region = new SKRegion(new SKRectI(25, 25, 50, 50));
		//Act
		using var region2 = new SKRegion(new SKRectI(30, 30, 40, 40));

		//Assert
		region.Contains(region2).Should().BeTrue();
	}

	[Fact]
	public void contains_returns_false_if_it_does_not_contain_point()
	{
		//Act
		using var region = new SKRegion(new SKRectI(30, 30, 40, 40));

		//Assert
		region.Contains(60, 60).Should().BeFalse();
	}

	[Fact]
	public void contains_returns_true_if_it_does_contain_point()
	{
		//Act
		using var region = new SKRegion(new SKRectI(25, 25, 50, 50));

		//Assert
		region.Contains(40, 40).Should().BeTrue();
	}

	[Fact]
	public void quick_contains_returns_true_if_it_does_contain()
	{
		//Act
		using var region = new SKRegion(new SKRectI(25, 25, 50, 50));

		//Assert
		region.QuickContains(new SKRectI(30, 30, 40, 40)).Should().BeTrue();
	}

	[Fact]
	public void rect_iterator_has_correct_rects_for_empty()
	{
		//Arrange
		using var region = new SKRegion();

		//Act
		using var iterator = region.CreateRectIterator();

		//Assert
		iterator.Next(out var rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);
	}

	[Fact]
	public void rect_iterator_has_correct_rects()
	{
		//Arrange
		var rectA = SKRectI.Create(10, 10, 100, 100);
		var rectB = SKRectI.Create(50, 50, 100, 100);

		using var region = new SKRegion(rectA);
		region.Op(rectB, SKRegionOperation.Union);

		//Act
		using var iterator = region.CreateRectIterator();

		//Assert
		iterator.Next(out var rect).Should().BeTrue();
		rect.Should().Be(SKRectI.Create(10, 10, 100, 40));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(SKRectI.Create(10, 50, 140, 60));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(SKRectI.Create(50, 110, 100, 40));

		iterator.Next(out rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);
	}

	[Fact]
	public void clip_iterator_has_correct_rects()
	{
		//Arrange
		var rectA = SKRectI.Create(10, 10, 100, 100);
		var rectB = SKRectI.Create(50, 50, 100, 100);

		using var region = new SKRegion(rectA);
		region.Op(rectB, SKRegionOperation.Union);

		//Act
		using var iterator = region.CreateClipIterator(SKRectI.Create(5, 5, 65, 65));

		//Assert
		iterator.Next(out var rect).Should().BeTrue();
		rect.Should().Be(SKRectI.Create(10, 10, 100, 40));

		iterator.Next(out rect).Should().BeTrue();
		rect.Should().Be(SKRectI.Create(10, 50, 140, 60));

		iterator.Next(out rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);

		iterator.Next(out rect).Should().BeFalse();
		((SKRect)rect).Should().Be(SKRect.Empty);
	}

	[Fact]
	public void span_iterator_has_correct_intercepts()
	{
		//Arrange
		var rectA = SKRectI.Create(10, 10, 100, 100);
		var rectB = SKRectI.Create(50, 50, 100, 100);

		using var region = new SKRegion(rectA);
		region.Op(rectB, SKRegionOperation.Union);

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

	// Regression test for the SKRegion.SpanIterator native use-after-free.
	//
	// The native SkRegion::Spanerator keeps a raw pointer into the region's run data, so
	// the managed SpanIterator must root its SKRegion for the iterator's whole lifetime -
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
		weakRegion.IsAlive.Should().BeTrue("The SKRegion was collected while its SpanIterator was still alive.");

		// The iterator must also still be usable: reading it must not touch freed memory.
		iterator.Next(out var left, out var right).Should().BeTrue();
		left.Should().Be(10);
		right.Should().Be(110);

		iterator.Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static SKRegion.SpanIterator CreateDoomedSpanIterator(out WeakReference weakRegion)
	{
		// A two-rect (complex) region so the native spanerator points into real run data.
		var region = new SKRegion(SKRectI.Create(10, 10, 100, 100));
		region.Op(SKRectI.Create(50, 50, 100, 100), SKRegionOperation.Union);

		weakRegion = new WeakReference(region);

		// Only the returned iterator can keep `region` alive from here on.
		return region.CreateSpanIterator(30, 5, 200);
	}
}
