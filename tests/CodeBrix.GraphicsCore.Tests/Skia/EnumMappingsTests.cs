using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class EnumMappingsTests : SKTest
{

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void sk_color_type_mappings_to_native(SKColorType value)
	{
		//Act
		var native = value.ToNative();

		//Assert
		if (value == SKColorType.RgbaF16Clamped)
			native.Should().Be(SKColorTypeNative.RgbaF16Norm);
		else if (value == SKColorType.Alpha16)
			native.Should().Be(SKColorTypeNative.A16Unorm);
		else if (value == SKColorType.Rgba16161616)
			native.Should().Be(SKColorTypeNative.R16g16b16a16Unorm);
		else if (value == SKColorType.Rg1616)
			native.Should().Be(SKColorTypeNative.R16g16Unorm);
		else if (value == SKColorType.Rg88)
			native.Should().Be(SKColorTypeNative.R8g8Unorm);
		else if (value == SKColorType.AlphaF16)
			native.Should().Be(SKColorTypeNative.A16Float);
		else if (value == SKColorType.RgF16)
			native.Should().Be(SKColorTypeNative.R16g16Float);
		else if (value == SKColorType.RF16)
			native.Should().Be(SKColorTypeNative.R16Float);
		else if (value == SKColorType.Bgra10101010XR)
			native.Should().Be(SKColorTypeNative.Bgra10101010Xr);
		else if (value == SKColorType.RgbF16F16F16x)
			native.Should().Be(SKColorTypeNative.RgbF16f16f16x);
		else
			native.ToString().Should().BeEquivalentTo(value.ToString());
	}

	[Fact]
	public void sk_color_type_mappings_from_native()
	{
		foreach (SKColorTypeNative value in Enum.GetValues(typeof(SKColorTypeNative)))
		{
			var managed = value.FromNative();

			if (value == SKColorTypeNative.RgbaF16Norm)
				managed.Should().Be(SKColorType.RgbaF16Clamped);
			else if (value == SKColorTypeNative.A16Unorm)
				managed.Should().Be(SKColorType.Alpha16);
			else if (value == SKColorTypeNative.R16g16b16a16Unorm)
				managed.Should().Be(SKColorType.Rgba16161616);
			else if (value == SKColorTypeNative.R16g16Unorm)
				managed.Should().Be(SKColorType.Rg1616);
			else if (value == SKColorTypeNative.R8g8Unorm)
				managed.Should().Be(SKColorType.Rg88);
			else if (value == SKColorTypeNative.A16Float)
				managed.Should().Be(SKColorType.AlphaF16);
			else if (value == SKColorTypeNative.R16g16Float)
				managed.Should().Be(SKColorType.RgF16);
			else if (value == SKColorTypeNative.R16Float)
				managed.Should().Be(SKColorType.RF16);
			else if (value == SKColorTypeNative.Bgra10101010Xr)
				managed.Should().Be(SKColorType.Bgra10101010XR);
			else if (value == SKColorTypeNative.RgbF16f16f16x)
				managed.Should().Be(SKColorType.RgbF16F16F16x);
			else
				managed.ToString().Should().BeEquivalentTo(value.ToString());
		}
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_bytes_per_pixel_is_correct(SKColorType value)
	{
		//Act
		var byteSize = value.GetBytesPerPixel();

		//Assert
		if (value == SKColorType.Unknown)
			byteSize.Should().Be(0);
		else
			(byteSize > 0).Should().BeTrue();
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_bit_shift_per_pixel_is_correct(SKColorType value)
	{
		//Arrange
		var byteSize = value.GetBytesPerPixel();
		//Act
		var bitShift = value.GetBitShiftPerPixel();

		//Assert
		if (value == SKColorType.Unknown)
			bitShift.Should().Be(0);
		else
			Math.Pow(2, bitShift).Should().Be(byteSize);
	}

	[Theory]
	[MemberData(nameof(GetAllColorTypes))]
	public void get_alpha_type_mappings(SKColorType value)
	{
		//Act
		var alphaType = value.GetAlphaType();

		//Assert
		if (value == SKColorType.Unknown)
			alphaType.Should().Be(SKAlphaType.Unknown);
		else
			alphaType.Should().NotBe(SKAlphaType.Unknown);
	}
}
