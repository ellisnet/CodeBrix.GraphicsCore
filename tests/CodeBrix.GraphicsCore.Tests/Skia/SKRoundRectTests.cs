using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKRoundRectTests : SKTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_construct_empty()
	{
		//Act
		var rrect = new SKRoundRect();

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Empty);

		rrect.Width.Should().Be(0f);
		rrect.Height.Should().Be(0f);
		rrect.Rect.Should().Be(SKRect.Empty);
	}

	[Fact]
	public void can_construct_rect()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);

		//Act
		var rrect = new SKRoundRect(rect);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Rect);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);
	}

	[Fact]
	public void can_construct_oval()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);

		var rrect = new SKRoundRect();
		//Act
		rrect.SetOval(rect);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Oval);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);
	}

	[Fact]
	public void can_construct_simple()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);

		//Act
		var rrect = new SKRoundRect(rect, 5, 5);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Simple);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);
	}

	[Fact]
	public void can_construct_nine_patch()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);

		var rrect = new SKRoundRect();
		//Act
		rrect.SetNinePatch(rect, 5, 10, 5, 5);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.NinePatch);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);
	}

	[Fact]
	public void can_not_construct_rect_with_invalid_radii()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var radii = new[]
		{
			new SKPoint(1, 2),
			new SKPoint(3, 4)
		};

		//Act
		var rrect = new SKRoundRect();
		//Assert
		FluentActions.Invoking(() => rrect.SetRectRadii(rect, radii)).Should().ThrowExactly<ArgumentException>();
	}

	[Fact]
	public void can_construct_rect_with_radii()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var radii = new[]
		{
			new SKPoint(1, 2),
			new SKPoint(3, 4),
			new SKPoint(5, 6),
			new SKPoint(7, 8)
		};

		var rrect = new SKRoundRect();
		//Act
		rrect.SetRectRadii(rect, radii);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Complex);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);

		rrect.GetRadii(SKRoundRectCorner.UpperLeft).Should().Be(radii[0]);
		rrect.GetRadii(SKRoundRectCorner.UpperRight).Should().Be(radii[1]);
		rrect.GetRadii(SKRoundRectCorner.LowerRight).Should().Be(radii[2]);
		rrect.GetRadii(SKRoundRectCorner.LowerLeft).Should().Be(radii[3]);
	}

	[Fact]
	public void can_copy()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);

		var original = new SKRoundRect(rect, 5, 5);
		//Act
		var rrect = new SKRoundRect(original);

		//Assert
		rrect.Should().NotBeNull();
		rrect.IsValid.Should().BeTrue();

		rrect.Type.Should().Be(SKRoundRectType.Simple);

		rrect.Width.Should().Be(100f);
		rrect.Height.Should().Be(100f);
		rrect.Rect.Should().Be(rect);
	}

	[Fact]
	public void contains_rect()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var rrect = new SKRoundRect(rect, 5, 5);

		//Act
		var contains = rrect.Contains(SKRect.Create(20, 20, 20, 20));
		//Assert
		contains.Should().BeTrue();
	}

	[Fact]
	public void can_get_radii()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		//Act
		var rrect = new SKRoundRect(rect, 5, 7);

		//Assert
		rrect.GetRadii(SKRoundRectCorner.UpperLeft).Should().Be(new SKPoint(5, 7));
		rrect.GetRadii(SKRoundRectCorner.UpperRight).Should().Be(new SKPoint(5, 7));
		rrect.GetRadii(SKRoundRectCorner.LowerRight).Should().Be(new SKPoint(5, 7));
		rrect.GetRadii(SKRoundRectCorner.LowerLeft).Should().Be(new SKPoint(5, 7));
	}

	[Fact]
	public void check_all_corners_circular()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		//Act
		var rrect = new SKRoundRect(rect, 5, 5);

		//Assert
		rrect.AllCornersCircular.Should().BeTrue();
	}

	[Fact]
	public void check_all_corners_circular_with_tolerance()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		//Act
		var rrect = new SKRoundRect(rect, 5, 7);

		//Assert
		rrect.AllCornersCircular.Should().BeFalse();
		rrect.CheckAllCornersCircular(2f).Should().BeTrue();
	}

	[Fact]
	public void can_inflate()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var inflated = SKRect.Inflate(rect, 2, 2);

		var rrect = new SKRoundRect(rect, 5, 5);
		//Act
		rrect.Inflate(2, 2);

		//Assert
		rrect.Rect.Should().Be(inflated);
	}

	[Fact]
	public void can_offset()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var offset = rect;
		offset.Offset(2, 2);

		var rrect = new SKRoundRect(rect, 5, 5);
		//Act
		rrect.Offset(2, 2);

		//Assert
		rrect.Rect.Should().Be(offset);
	}

	[Fact]
	public void will_fail_to_transform_with_invalid_transformation()
	{
		//Arrange
		var rect = SKRect.Create(10, 10, 100, 100);
		var offset = rect;
		offset.Offset(2, 2);

		var rrect = new SKRoundRect(rect, 5, 5);
		//Act
		var transformed = rrect.Transform(SKMatrix.CreateRotationDegrees(30));

		//Assert
		transformed.Should().BeNull();
	}

	[Fact]
	public void can_transform()
	{
		//Arrange
		var radii = new[] { new SKPoint(5, 5), new SKPoint(5, 5), new SKPoint(5, 5), new SKPoint(5, 5) };

		var rect = SKRect.Create(10, 10, 100, 100);
		var offset = rect;
		offset.Offset(2, 2);

		var rrect = new SKRoundRect(rect, 5, 5);
		//Act
		var transformed = rrect.Transform(SKMatrix.CreateTranslation(2, 2));

		//Assert
		transformed.Rect.Should().Be(offset);
		transformed.Radii.Should().Equal(radii);
	}
}
