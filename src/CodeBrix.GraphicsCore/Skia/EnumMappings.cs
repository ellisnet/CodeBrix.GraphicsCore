using System;
using System.ComponentModel;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

public static partial class GfxSkiaExtensions
{
	internal static GfxColorTypeNative ToNative (this GfxColorType colorType) =>
		colorType switch
		{
			GfxColorType.Unknown => GfxColorTypeNative.Unknown,
			GfxColorType.Alpha8 => GfxColorTypeNative.Alpha8,
			GfxColorType.Rgb565 => GfxColorTypeNative.Rgb565,
			GfxColorType.Argb4444 => GfxColorTypeNative.Argb4444,
			GfxColorType.Rgba8888 => GfxColorTypeNative.Rgba8888,
			GfxColorType.Rgb888x => GfxColorTypeNative.Rgb888x,
			GfxColorType.Bgra8888 => GfxColorTypeNative.Bgra8888,
			GfxColorType.Rgba1010102 => GfxColorTypeNative.Rgba1010102,
			GfxColorType.Rgb101010x => GfxColorTypeNative.Rgb101010x,
			GfxColorType.Gray8 => GfxColorTypeNative.Gray8,
			GfxColorType.RgbaF16Clamped => GfxColorTypeNative.RgbaF16Norm,
			GfxColorType.RgbaF16 => GfxColorTypeNative.RgbaF16,
			GfxColorType.RgbaF32 => GfxColorTypeNative.RgbaF32,
			GfxColorType.Rg88 => GfxColorTypeNative.R8g8Unorm,
			GfxColorType.AlphaF16 => GfxColorTypeNative.A16Float,
			GfxColorType.RgF16 => GfxColorTypeNative.R16g16Float,
			GfxColorType.Alpha16 => GfxColorTypeNative.A16Unorm,
			GfxColorType.Rg1616 => GfxColorTypeNative.R16g16Unorm,
			GfxColorType.Rgba16161616 => GfxColorTypeNative.R16g16b16a16Unorm,
			GfxColorType.Rgba10x6 => GfxColorTypeNative.Rgba10x6,
			GfxColorType.Bgra1010102 => GfxColorTypeNative.Bgra1010102,
			GfxColorType.Bgr101010x => GfxColorTypeNative.Bgr101010x,
			GfxColorType.Bgr101010xXR => GfxColorTypeNative.Bgr101010xXr,
			GfxColorType.Srgba8888 => GfxColorTypeNative.Srgba8888,
			GfxColorType.R8Unorm => GfxColorTypeNative.R8Unorm,
			GfxColorType.R16Unorm => GfxColorTypeNative.R16Unorm,
			GfxColorType.RF16 => GfxColorTypeNative.R16Float,
			GfxColorType.Bgra10101010XR => GfxColorTypeNative.Bgra10101010Xr,
			GfxColorType.RgbF16F16F16x => GfxColorTypeNative.RgbF16f16f16x,
			_ => throw new ArgumentOutOfRangeException (nameof (colorType), $"Unknown color type: '{colorType}'"),
		};

	internal static GfxColorType FromNative (this GfxColorTypeNative colorType) =>
		colorType switch
		{
			GfxColorTypeNative.Unknown => GfxColorType.Unknown,
			GfxColorTypeNative.Alpha8 => GfxColorType.Alpha8,
			GfxColorTypeNative.Rgb565 => GfxColorType.Rgb565,
			GfxColorTypeNative.Argb4444 => GfxColorType.Argb4444,
			GfxColorTypeNative.Rgba8888 => GfxColorType.Rgba8888,
			GfxColorTypeNative.Rgb888x => GfxColorType.Rgb888x,
			GfxColorTypeNative.Bgra8888 => GfxColorType.Bgra8888,
			GfxColorTypeNative.Rgba1010102 => GfxColorType.Rgba1010102,
			GfxColorTypeNative.Rgb101010x => GfxColorType.Rgb101010x,
			GfxColorTypeNative.Gray8 => GfxColorType.Gray8,
			GfxColorTypeNative.RgbaF16Norm => GfxColorType.RgbaF16Clamped,
			GfxColorTypeNative.RgbaF16 => GfxColorType.RgbaF16,
			GfxColorTypeNative.RgbaF32 => GfxColorType.RgbaF32,
			GfxColorTypeNative.R8g8Unorm => GfxColorType.Rg88,
			GfxColorTypeNative.A16Float => GfxColorType.AlphaF16,
			GfxColorTypeNative.R16g16Float => GfxColorType.RgF16,
			GfxColorTypeNative.A16Unorm => GfxColorType.Alpha16,
			GfxColorTypeNative.R16g16Unorm => GfxColorType.Rg1616,
			GfxColorTypeNative.R16g16b16a16Unorm => GfxColorType.Rgba16161616,
			GfxColorTypeNative.Rgba10x6 => GfxColorType.Rgba10x6,
			GfxColorTypeNative.Bgra1010102 => GfxColorType.Bgra1010102,
			GfxColorTypeNative.Bgr101010x => GfxColorType.Bgr101010x,
			GfxColorTypeNative.Bgr101010xXr => GfxColorType.Bgr101010xXR,
			GfxColorTypeNative.Srgba8888 => GfxColorType.Srgba8888,
			GfxColorTypeNative.R8Unorm => GfxColorType.R8Unorm,
			GfxColorTypeNative.R16Unorm => GfxColorType.R16Unorm,
			GfxColorTypeNative.R16Float => GfxColorType.RF16,
			GfxColorTypeNative.Bgra10101010Xr => GfxColorType.Bgra10101010XR,
			GfxColorTypeNative.RgbF16f16f16x => GfxColorType.RgbF16F16F16x,
			_ => throw new ArgumentOutOfRangeException (nameof (colorType), $"Unknown color type: '{colorType}'"),
		};
}
