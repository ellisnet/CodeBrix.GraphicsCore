using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: SkiaSharp.HarfBuzz;

/// <summary>Provides extension methods for converting between SkiaSharp and HarfBuzz color types.</summary>
/// <remarks><![CDATA[
/// ## Remarks
///
/// `ColorExtensions` provides convenient extension methods for converting between <xref:CodeBrix.GraphicsCore.Skia.GfxColor>, <xref:CodeBrix.GraphicsCore.Skia.GfxColorF>, and <xref:CodeBrix.GraphicsCore.HarfBuzz.HBColor>.
///
/// ## Examples
///
/// Converting a `GfxColor` to an `HBColor` and back:
///
/// ```csharp
/// GfxColor skColor = GfxColors.CornflowerBlue;
/// HBColor hbColor = skColor.ToHBColor();
/// GfxColor restored = hbColor.ToGfxColor();
/// ```
/// ]]></remarks>
public static class ColorExtensions
{
	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" />.</summary>
	/// <param name="hbColor">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> to convert.</param>
	/// <returns>An <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> representing the same color.</returns>
	/// <remarks></remarks>
	public static GfxColor ToGfxColor (this HBColor hbColor)
	{
		return new GfxColor (hbColor.Red, hbColor.Green, hbColor.Blue, hbColor.Alpha);
	}

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" />.</summary>
	/// <param name="hbColor">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> to convert.</param>
	/// <returns>An <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" /> representing the same color with each channel normalized to the range [0, 1].</returns>
	/// <remarks></remarks>
	public static GfxColorF ToGfxColorF (this HBColor hbColor)
	{
		return new GfxColorF (
			hbColor.Red / 255f,
			hbColor.Green / 255f,
			hbColor.Blue / 255f,
			hbColor.Alpha / 255f);
	}

	/// <summary>Converts an array of <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> values to an array of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> values.</summary>
	/// <param name="hbColors">The array of <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> values to convert.</param>
	/// <returns>An array of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> values corresponding to each element of <paramref name="hbColors" />.</returns>
	/// <remarks></remarks>
	public static GfxColor[] ToGfxColors (this HBColor[] hbColors)
	{
		if (hbColors == null)
			return null;

		var result = new GfxColor[hbColors.Length];
		for (int i = 0; i < hbColors.Length; i++)
			result[i] = hbColors[i].ToGfxColor ();
		return result;
	}

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> to an <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" />.</summary>
	/// <param name="color">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> to convert.</param>
	/// <returns>An <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> representing the same color.</returns>
	/// <remarks></remarks>
	public static HBColor ToHBColor (this GfxColor color)
	{
		return new HBColor (color.Red, color.Green, color.Blue, color.Alpha);
	}

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" /> to an <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" />.</summary>
	/// <param name="color">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" /> to convert.</param>
	/// <returns>An <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.HBColor" /> representing the same color with each channel quantized to 8 bits.</returns>
	/// <remarks></remarks>
	public static HBColor ToHBColor (this GfxColorF color)
	{
		return new HBColor (
			ClampToByte (color.Red * 255f),
			ClampToByte (color.Green * 255f),
			ClampToByte (color.Blue * 255f),
			ClampToByte (color.Alpha * 255f));
	}

	private static byte ClampToByte (float value)
	{
		if (value <= 0f) return 0;
		if (value >= 255f) return 255;
		return (byte)(value + 0.5f);
	}
}
