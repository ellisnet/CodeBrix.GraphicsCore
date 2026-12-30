using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxColorSpaceTests : GfxTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_create_srgb()
	{
		//Act
		var colorspace = GfxColorSpace.CreateSrgb();

		//Assert
		colorspace.Should().NotBeNull();
		GfxColorSpace.Equal(colorspace, colorspace).Should().BeTrue();
	}

	[Fact]
	public void static_srgb_is_returned_as_the_static_instance()
	{
		//Arrange
		var expected = GfxColorSpace.CreateSrgb();
		//Act
		var handle = SkiaApi.sk_colorspace_new_srgb();
		//Assert
		try
		{
			var cs = GfxColorSpace.GetObject(handle, unrefExisting: false);
			cs.Should().BeSameAs(expected);
			cs.IgnorePublicDispose.Should().BeTrue();
		}
		finally
		{
			SkiaApi.sk_refcnt_safe_unref(handle);
		}
	}

	[Fact]
	public void image_info_has_color_space()
	{
		//Arrange
		var colorspace = GfxColorSpace.CreateSrgb();

		//Act
		var info = new GfxImageInfo(100, 100, GfxImageInfo.PlatformColorType, GfxAlphaType.Premul, colorspace);
		//Act + Assert
		info.ColorSpace.Should().BeSameAs(colorspace);

		var image = GfxImage.Create(info);
		image.PeekPixels().ColorSpace.Should().BeSameAs(colorspace);
	}

	[Fact]
	public void image_info_color_space_is_referenced_correctly()
	{
		AndroidLayer.Skip("SkiaSharp does not tell the reference count of a native object.");
		//Arrange
		SkipOnMono();

		var img = DoWork(out var colorspaceHandle);

		//Act
		CollectGarbage();

		//Act + Assert
		colorspaceHandle.GetReferenceCount(false).Should().Be(2);

		Check();

		CollectGarbage();

		colorspaceHandle.GetReferenceCount(false).Should().Be(2);

		GC.KeepAlive(img);

		void Check()
		{
			var peek = img.PeekPixels();
			colorspaceHandle.GetReferenceCount(false).Should().Be(3);

			// get the info and color space
			var info1 = peek.Info;
			var cs1 = info1.ColorSpace;
			colorspaceHandle.GetReferenceCount(false).Should().Be(4);
			cs1.Should().NotBeNull();

			// get the info and color space again and make sure we are all using the same things
			var info2 = peek.Info;
			var cs2 = info2.ColorSpace;
			colorspaceHandle.GetReferenceCount(false).Should().Be(4);
			cs2.Should().NotBeNull();

			cs2.Should().BeSameAs(cs1);
		}

		GfxImage DoWork(out IntPtr handle)
		{
			var colorspace = GfxColorSpace.CreateRgb(
				new GfxColorSpaceTransferFn { A = 0.6f, B = 0.5f, C = 0.4f, D = 0.3f, E = 0.2f, F = 0.1f },
				GfxColorSpaceXyz.Identity);

			colorspace.Should().NotBeNull();

			handle = colorspace.Handle;
			handle.GetReferenceCount(false).Should().Be(1);

			var info = new GfxImageInfo(100, 100, GfxImageInfo.PlatformColorType, GfxAlphaType.Premul, colorspace);
			handle.GetReferenceCount(false).Should().Be(1);

			var image = GfxImage.Create(info);
			handle.GetReferenceCount(false).Should().Be(3);

			return image;
		}
	}

	[Fact]
	public unsafe void references_counted_correctly()
	{
		AndroidLayer.Skip("SkiaSharp does not tell the reference count of a native object.");
		//Arrange
		var colorspace = GfxColorSpace.CreateRgb(
			new GfxColorSpaceTransferFn { A = 0.1f, B = 0.2f, C = 0.3f, D = 0.4f, E = 0.5f, F = 0.6f },
			GfxColorSpaceXyz.Identity);
		//Act
		var handle = colorspace.Handle;
		//Act + Assert
		handle.GetReferenceCount(false).Should().Be(1);

		var info = new GfxImageInfo(1, 1, GfxImageInfo.PlatformColorType, GfxAlphaType.Premul, colorspace);
		handle.GetReferenceCount(false).Should().Be(1);

		var pixels = new byte[info.BytesSize];
		fixed (byte* p = pixels)
		{
			var pixmap = new GfxPixmap(info, (IntPtr)p);
			handle.GetReferenceCount(false).Should().Be(2);

			pixmap.Dispose();
			handle.GetReferenceCount(false).Should().Be(1);
		}

		GC.KeepAlive(colorspace);
	}

	[Fact]
	public void color_space_is_not_disposed_prematurely()
	{
		AndroidLayer.Skip("SkiaSharp does not tell the reference count of a native object.");
		//Arrange
		SkipOnMono();

		var img = DoWork(out var colorSpaceHandle, out var weakColorspace);

		//Act
		CollectGarbage();

		//Act + Assert
		weakColorspace.Target.Should().BeNull();
		colorSpaceHandle.GetReferenceCount(false).Should().Be(2);

		CheckExistingImage(3, img, colorSpaceHandle);

		CollectGarbage();

		weakColorspace.Target.Should().BeNull();
		colorSpaceHandle.GetReferenceCount(false).Should().Be(2);

		CollectGarbage();

		colorSpaceHandle.GetReferenceCount(false).Should().Be(2);

		GC.KeepAlive(img);

		void CheckExistingImage(int expected, GfxImage image, IntPtr csh)
		{
			var peek = image.PeekPixels();
			csh.GetReferenceCount(false).Should().Be(expected);

			var info = peek.Info;
			csh.GetReferenceCount(false).Should().BeInRange(expected, expected + 1);

			var cs = info.ColorSpace;
			csh.GetReferenceCount(false).Should().BeInRange(expected, expected + 1);
			cs.Should().NotBeNull();
		}

		GfxImage DoWork(out IntPtr handle, out WeakReference weak)
		{
			var colorspace = GfxColorSpace.CreateRgb(
				new GfxColorSpaceTransferFn { A = 0.1f, B = 0.2f, C = 0.3f, D = 0.4f, E = 0.5f, F = 0.6f },
				GfxColorSpaceXyz.Identity);

			colorspace.Should().NotBeNull();

			handle = colorspace.Handle;
			weak = new WeakReference(colorspace);

			handle.GetReferenceCount(false).Should().Be(1);

			var info = new GfxImageInfo(100, 100, GfxImageInfo.PlatformColorType, GfxAlphaType.Premul, colorspace);

			handle.GetReferenceCount(false).Should().Be(1);

			var image = GfxImage.Create(info);

			handle.GetReferenceCount(false).Should().Be(3);
			weak.Target.Should().NotBeNull();

			CollectGarbage();
			CheckExistingImage(4, image, handle);
			GC.KeepAlive(colorspace);

			return image;
		}
	}

	[Fact]
	public void srgb_color_space_is_close_to_srgb()
	{
		//Act
		var colorspace = GfxColorSpace.CreateSrgb();

		//Assert
		colorspace.GammaIsCloseToSrgb.Should().BeTrue();
	}

	[Fact]
	public void color_space_correctly_references_srgb_singleton()
	{
		//Arrange
		var handle1 = SkiaApi.sk_colorspace_new_srgb();

		//Act
		var colorspace1 = GfxColorSpace.CreateSrgb();

		//Act + Assert
		handle1.Should().Be(colorspace1.Handle);

		var colorspace2 = GfxColorSpace.CreateSrgb();

		colorspace2.Should().BeSameAs(colorspace1);
		colorspace2.Handle.Should().Be(handle1);

		colorspace2.Dispose();
		colorspace2.IsDisposed.Should().BeFalse();
		colorspace1.IsDisposed.Should().BeFalse();

		SkiaApi.sk_refcnt_safe_unref(handle1);
	}

	[Fact]
	public void srgb_color_space_is_correct()
	{
		//Act
		var colorspace = GfxColorSpace.CreateSrgb();

		//Assert
		colorspace.IsSrgb.Should().BeTrue();
		colorspace.GammaIsCloseToSrgb.Should().BeTrue();
		colorspace.GammaIsLinear.Should().BeFalse();
		colorspace.GetNumericalTransferFunction().Should().Be(GfxColorSpaceTransferFn.Srgb);
		colorspace.ToColorSpaceXyz().Should().Be(GfxColorSpaceXyz.Srgb);
	}

	[Fact]
	public void linear_srgb_color_space_is_correct()
	{
		//Act
		var colorspace = GfxColorSpace.CreateSrgbLinear();

		//Assert
		colorspace.IsSrgb.Should().BeFalse();
		colorspace.GammaIsCloseToSrgb.Should().BeFalse();
		colorspace.GammaIsLinear.Should().BeTrue();
		colorspace.GetNumericalTransferFunction().Should().Be(GfxColorSpaceTransferFn.Linear);
		colorspace.ToColorSpaceXyz().Should().Be(GfxColorSpaceXyz.Srgb);
	}

	[Fact]
	public void cicp_srgb_color_space_is_correct()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.Rec709,
			GfxColorspaceTransferFnCicp.Iec6196621);

		//Assert
		colorspace.Should().NotBeNull();
		colorspace.IsSrgb.Should().BeTrue();
		colorspace.GammaIsCloseToSrgb.Should().BeTrue();
		colorspace.GammaIsLinear.Should().BeFalse();
		colorspace.GetNumericalTransferFunction().Should().Be(GfxColorSpaceTransferFn.Srgb);
		colorspace.ToColorSpaceXyz().Should().Be(GfxColorSpaceXyz.Srgb);
	}

	[Fact]
	public void cicp_pq_rec2020_creates_hdr_color_space()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.Rec2020,
			GfxColorspaceTransferFnCicp.Pq);

		//Act + Assert
		colorspace.Should().NotBeNull();
		colorspace.IsSrgb.Should().BeFalse();
		colorspace.GammaIsCloseToSrgb.Should().BeFalse();
		colorspace.GammaIsLinear.Should().BeFalse();

		// PQ (Perceptual Quantizer) is not sRGB
		var trfn = colorspace.GetNumericalTransferFunction();
		trfn.Should().NotBe(GfxColorSpaceTransferFn.Srgb);

		// Rec2020 primaries differ from sRGB
		colorspace.ToColorSpaceXyz().Should().NotBe(GfxColorSpaceXyz.Srgb);
	}

	[Fact]
	public void cicp_hlg_display_p3_creates_hdr_color_space()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.SmpteEg4321,
			GfxColorspaceTransferFnCicp.Hlg);

		//Assert
		colorspace.Should().NotBeNull();
		colorspace.IsSrgb.Should().BeFalse();
		colorspace.GammaIsCloseToSrgb.Should().BeFalse();
		colorspace.GammaIsLinear.Should().BeFalse();
	}

	[Fact]
	public void cicp_rec2020_linear_creates_wide_gamut_linear_color_space()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.Rec2020,
			GfxColorspaceTransferFnCicp.Linear);

		//Assert
		colorspace.Should().NotBeNull();
		colorspace.IsSrgb.Should().BeFalse();
		colorspace.GammaIsLinear.Should().BeTrue();

		// Rec2020 primaries differ from sRGB
		colorspace.ToColorSpaceXyz().Should().NotBe(GfxColorSpaceXyz.Srgb);
	}

	[Fact]
	public void cicp_unknown_primaries_returns_null()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.Unknown,
			GfxColorspaceTransferFnCicp.Iec6196621);

		//Assert
		colorspace.Should().BeNull();
	}

	[Fact]
	public void cicp_unknown_transfer_fn_returns_null()
	{
		//Act
		var colorspace = GfxColorSpace.CreateCicp(
			GfxColorspacePrimariesCicp.Rec709,
			GfxColorspaceTransferFnCicp.Unknown);

		//Assert
		colorspace.Should().BeNull();
	}

	private static void AssertMatrix(float[] expected, GfxMatrix44 actual)
	{
		var actualArray = actual
			.ToRowMajor()
			.Select(x => (float)Math.Round(x, 5))
			.ToArray();

		actualArray.Should().Equal(expected);
	}
}
