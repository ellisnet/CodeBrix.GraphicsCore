using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxDrawableTests : GfxTest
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
			drawable.Bounds.Should().Be(GfxRect.Create(100, 100));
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
	public void snapshot_holds_the_only_reference_to_its_picture()
	{
		//Arrange
		SkipOnPlatform(IsMac || IsIOS || IsMacCatalyst, "sk_sp<SkPicture> SkDrawable::onMakePictureSnapshot() is causing issues on Apple platforms");
		using var drawable = new TestDrawable();

		//Act
		using var picture = drawable.Snapshot();

		//Assert
		// Another reference would keep the native picture after Dispose.
		picture.GetReferenceCount().Should().Be(1);
	}

	[Fact]
	public unsafe void snapshot_is_not_collected_before_the_native_side_has_its_reference()
	{
		//Arrange
		using var drawable = new TestDrawable();
		var context = DelegateProxies.CreateUserData(drawable, true);

		//Act
		// What the native side calls; it adds its own reference after this returns. The reference added here only keeps
		// the memory valid for the check.
		var picture = DelegateProxies.GfxManagedDrawableMakePictureSnapshotProxy(IntPtr.Zero, (void*)context);
		SkiaApi.sk_refcnt_safe_ref(picture);
		CollectGarbage();
		var references = picture.GetReferenceCount(true);
		DelegateProxies.GetUserData<GfxDrawable>(context, out var handle);
		handle.Free();

		//Assert
		SkiaApi.sk_refcnt_safe_unref(picture);
		references.Should().Be(2);
	}

	[Fact]
	public void snapshots_of_a_picture_the_drawable_keeps_add_no_references()
	{
		//Arrange
		SkipOnPlatform(IsMac || IsIOS || IsMacCatalyst, "sk_sp<SkPicture> SkDrawable::onMakePictureSnapshot() is causing issues on Apple platforms");
		using var recorder = new GfxPictureRecorder();
		recorder.BeginRecording(GfxRect.Create(100, 100)).DrawColor(GfxColors.Blue);
		using var kept = recorder.EndRecording();
		using var drawable = new KeptPictureDrawable(kept);

		for (var i = 0; i < 10; i++)
		{
			//Act
			var picture = drawable.Snapshot();

			//Assert
			picture.Should().BeSameAs(kept);
			kept.GetReferenceCount().Should().Be(1);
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
			drawable.Bounds.Should().Be(GfxRect.Create(100, 100));
			drawable.BoundsFireCount.Should().Be(1);

			using (var bmp = new GfxBitmap(100, 100))
			using (var canvas = new GfxCanvas(bmp))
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
		using (var bmp = new GfxBitmap(100, 100))
		using (var canvas = new GfxCanvas(bmp))
		{
			drawable.Draw(canvas, 0, 0);

			bmp.GetPixel(50, 50).Should().Be(GfxColors.Blue);
		}
	}

	[Fact]
	public void canvas_draws_drawable()
	{
		using (var drawable = new TestDrawable())
		using (var bmp = new GfxBitmap(100, 100))
		using (var canvas = new GfxCanvas(bmp))
		{
			canvas.DrawDrawable(drawable, 0, 0);

			bmp.GetPixel(50, 50).Should().Be(GfxColors.Blue);
		}
	}

	[Fact]
	public void canvas_the_application_has_is_passed_to_on_draw()
	{
		//Arrange
		using var drawable = new TestDrawable();
		using var bmp = new GfxBitmap(100, 100);
		using var canvas = new GfxCanvas(bmp);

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
		using var bmp = new GfxBitmap(100, 100);
		var native = SkiaApi.sk_canvas_new_from_bitmap(bmp.Handle);

		//Act
		SkiaApi.sk_drawable_draw(drawable.Handle, native, null);
		var isRegistered = HandleDictionary.GetInstance<GfxCanvas>(native, out _);
		SkiaApi.sk_canvas_destroy(native);
		Action use = () => drawable.LastCanvas.Clear();

		//Assert
		bmp.GetPixel(50, 50).Should().Be(GfxColors.Blue);
		isRegistered.Should().BeFalse();
		use.Should().Throw<ObjectDisposedException>();
	}
}

class KeptPictureDrawable(GfxPicture picture) : GfxDrawable
{
	protected internal override GfxPicture OnSnapshot() => picture;
}

class TestDrawable : GfxDrawable
{
	public GfxCanvas LastCanvas;
	public int DrawFireCount;
	public int BoundsFireCount;
	public int SnapshotFireCount;
	public int ApproxBytesCount;

	protected internal override void OnDraw(GfxCanvas canvas)
	{
		DrawFireCount++;
		LastCanvas = canvas;

		canvas.DrawColor(GfxColors.Blue);
	}

	protected internal override GfxRect OnGetBounds()
	{
		BoundsFireCount++;

		return GfxRect.Create(100, 100);
	}

	protected internal override GfxPicture OnSnapshot()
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
