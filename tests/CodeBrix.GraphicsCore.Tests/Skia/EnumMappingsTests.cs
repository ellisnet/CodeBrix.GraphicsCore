using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class EnumMappingsTests : GfxTest
{

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void sk_color_type_mappings_to_native(GfxColorType value)
	{
		//Act
		var native = value.ToNative();

		//Assert
		if (value == GfxColorType.RgbaF16Clamped)
			native.Should().Be(GfxColorTypeNative.RgbaF16Norm);
		else if (value == GfxColorType.Alpha16)
			native.Should().Be(GfxColorTypeNative.A16Unorm);
		else if (value == GfxColorType.Rgba16161616)
			native.Should().Be(GfxColorTypeNative.R16g16b16a16Unorm);
		else if (value == GfxColorType.Rg1616)
			native.Should().Be(GfxColorTypeNative.R16g16Unorm);
		else if (value == GfxColorType.Rg88)
			native.Should().Be(GfxColorTypeNative.R8g8Unorm);
		else if (value == GfxColorType.AlphaF16)
			native.Should().Be(GfxColorTypeNative.A16Float);
		else if (value == GfxColorType.RgF16)
			native.Should().Be(GfxColorTypeNative.R16g16Float);
		else if (value == GfxColorType.RF16)
			native.Should().Be(GfxColorTypeNative.R16Float);
		else if (value == GfxColorType.Bgra10101010XR)
			native.Should().Be(GfxColorTypeNative.Bgra10101010Xr);
		else if (value == GfxColorType.RgbF16F16F16x)
			native.Should().Be(GfxColorTypeNative.RgbF16f16f16x);
		else
			native.ToString().Should().BeEquivalentTo(value.ToString());
	}

	[Fact]
	public void sk_color_type_mappings_from_native()
	{
		foreach (GfxColorTypeNative value in Enum.GetValues(typeof(GfxColorTypeNative)))
		{
			var managed = value.FromNative();

			if (value == GfxColorTypeNative.RgbaF16Norm)
				managed.Should().Be(GfxColorType.RgbaF16Clamped);
			else if (value == GfxColorTypeNative.A16Unorm)
				managed.Should().Be(GfxColorType.Alpha16);
			else if (value == GfxColorTypeNative.R16g16b16a16Unorm)
				managed.Should().Be(GfxColorType.Rgba16161616);
			else if (value == GfxColorTypeNative.R16g16Unorm)
				managed.Should().Be(GfxColorType.Rg1616);
			else if (value == GfxColorTypeNative.R8g8Unorm)
				managed.Should().Be(GfxColorType.Rg88);
			else if (value == GfxColorTypeNative.A16Float)
				managed.Should().Be(GfxColorType.AlphaF16);
			else if (value == GfxColorTypeNative.R16g16Float)
				managed.Should().Be(GfxColorType.RgF16);
			else if (value == GfxColorTypeNative.R16Float)
				managed.Should().Be(GfxColorType.RF16);
			else if (value == GfxColorTypeNative.Bgra10101010Xr)
				managed.Should().Be(GfxColorType.Bgra10101010XR);
			else if (value == GfxColorTypeNative.RgbF16f16f16x)
				managed.Should().Be(GfxColorType.RgbF16F16F16x);
			else
				managed.ToString().Should().BeEquivalentTo(value.ToString());
		}
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_bytes_per_pixel_is_correct(GfxColorType value)
	{
		//Act
		var byteSize = value.GetBytesPerPixel();

		//Assert
		if (value == GfxColorType.Unknown)
			byteSize.Should().Be(0);
		else
			(byteSize > 0).Should().BeTrue();
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_bit_shift_per_pixel_is_correct(GfxColorType value)
	{
		//Arrange
		var byteSize = value.GetBytesPerPixel();
		//Act
		var bitShift = value.GetBitShiftPerPixel();

		//Assert
		if (value == GfxColorType.Unknown)
			bitShift.Should().Be(0);
		else
			Math.Pow(2, bitShift).Should().Be(byteSize);
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_alpha_type_mappings(GfxColorType value)
	{
		//Act
		var alphaType = value.GetAlphaType();

		//Assert
		if (value == GfxColorType.Unknown)
			alphaType.Should().Be(GfxAlphaType.Unknown);
		else
			alphaType.Should().NotBe(GfxAlphaType.Unknown);
	}
}
