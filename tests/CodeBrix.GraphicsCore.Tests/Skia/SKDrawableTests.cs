using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKDrawableTests : SKTest
{
	[Fact]
	public void can_instantiate_drawable()
	{
		using (var drawable = new TestDrawable())
		{
		}
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_access_bounds()
	{
		using (var drawable = new TestDrawable())
		{
			drawable.Bounds.Should().Be(SKRect.Create(100, 100));
			drawable.BoundsFireCount.Should().Be(1);
		}
	}

	[Fact]
	public void can_access_approx_bytes()
	{
		using (var drawable = new TestDrawable())
		{
			drawable.ApproximateBytesUsed.Should().Be(123);
			drawable.ApproxBytesCount.Should().Be(1);
		}
	}

	[Fact]
	public void can_create_snapshot()
	{
		//Act
		SkipOnPlatform(IsMac || IsIOS || IsMacCatalyst, "sk_sp<SkPicture> SkDrawable::onMakePictureSnapshot() is causing issues on Apple platforms");

		//Assert
		using (var drawable = new TestDrawable())
		{
			var picture = drawable.Snapshot();
			picture.Should().NotBeNull();
			drawable.SnapshotFireCount.Should().Be(1);
		}
	}

	[Fact]
	public void can_use_all_members()
	{
		//Act
		SkipOnPlatform(IsMac || IsIOS || IsMacCatalyst, "sk_sp<SkPicture> SkDrawable::onMakePictureSnapshot() is causing issues on Apple platforms");

		//Assert
		using (var drawable = new TestDrawable())
		{
			drawable.Bounds.Should().Be(SKRect.Create(100, 100));
			drawable.BoundsFireCount.Should().Be(1);

			using (var bmp = new SKBitmap(100, 100))
			using (var canvas = new SKCanvas(bmp))
			{
				drawable.Draw(canvas, 0, 0);
				drawable.DrawFireCount.Should().Be(1);

				canvas.DrawDrawable(drawable, 0, 0);
				drawable.DrawFireCount.Should().Be(2);
			}

			var picture = drawable.Snapshot();
			picture.Should().NotBeNull();
			drawable.SnapshotFireCount.Should().Be(1);
		}
	}

	[Fact]
	public void drawable_draw_draws()
	{
		using (var drawable = new TestDrawable())
		using (var bmp = new SKBitmap(100, 100))
		using (var canvas = new SKCanvas(bmp))
		{
			drawable.Draw(canvas, 0, 0);

			bmp.GetPixel(50, 50).Should().Be(SKColors.Blue);
		}
	}

	[Fact]
	public void canvas_draws_drawable()
	{
		using (var drawable = new TestDrawable())
		using (var bmp = new SKBitmap(100, 100))
		using (var canvas = new SKCanvas(bmp))
		{
			canvas.DrawDrawable(drawable, 0, 0);

			bmp.GetPixel(50, 50).Should().Be(SKColors.Blue);
		}
	}

	[Fact]
	public void canvas_the_application_has_is_passed_to_on_draw()
	{
		//Arrange
		using var drawable = new TestDrawable();
		using var bmp = new SKBitmap(100, 100);
		using var canvas = new SKCanvas(bmp);

		//Act
		drawable.Draw(canvas, 0, 0);

		//Assert
		drawable.LastCanvas.Should().BeSameAs(canvas);
		canvas.IsDisposed.Should().BeFalse();
	}

	[Fact]
	public unsafe void lent_canvas_ends_with_on_draw()
	{
		//Arrange
		using var drawable = new TestDrawable();
		using var bmp = new SKBitmap(100, 100);
		var native = SkiaApi.sk_canvas_new_from_bitmap(bmp.Handle);

		//Act
		SkiaApi.sk_drawable_draw(drawable.Handle, native, null);
		var isRegistered = HandleDictionary.GetInstance<SKCanvas>(native, out _);
		SkiaApi.sk_canvas_destroy(native);
		Action use = () => drawable.LastCanvas.Clear();

		//Assert
		bmp.GetPixel(50, 50).Should().Be(SKColors.Blue);
		isRegistered.Should().BeFalse();
		use.Should().Throw<ObjectDisposedException>();
	}
}

class TestDrawable : SKDrawable
{
	public SKCanvas LastCanvas;
	public int DrawFireCount;
	public int BoundsFireCount;
	public int SnapshotFireCount;
	public int ApproxBytesCount;

	protected internal override void OnDraw(SKCanvas canvas)
	{
		DrawFireCount++;
		LastCanvas = canvas;

		canvas.DrawColor(SKColors.Blue);
	}

	protected internal override SKRect OnGetBounds()
	{
		BoundsFireCount++;

		return SKRect.Create(100, 100);
	}

	protected internal override SKPicture OnSnapshot()
	{
		SnapshotFireCount++;

		return base.OnSnapshot();
	}

	protected internal override int OnGetApproximateBytesUsed ()
	{
		ApproxBytesCount++;

		return 123;
	}
}
