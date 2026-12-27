#nullable enable
using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Specifies arguments for customizing a typeface clone, including the collection index, color palette, palette overrides, and variation design position.</summary>
/// <remarks><![CDATA[
/// ## Remarks
///
/// `GfxFontArguments` is a `ref struct` that groups the parameters passed to <xref:CodeBrix.GraphicsCore.Skia.GfxTypeface.Clone*> when creating a customized typeface instance. Because it is a `ref struct`, it cannot be stored on the heap or used across async boundaries.
///
/// Typically you create an instance, set its properties, and pass it directly to `Clone`.
///
/// ## Examples
///
/// Cloning a variable font at a specific weight:
///
/// ```csharp
/// using var typeface = GfxTypeface.FromFile("variable-font.ttf");
///
/// var wghtTag = GfxFourByteTag.Parse("wght");
/// var args = new GfxFontArguments
/// {
///     VariationDesignPosition = new[]
///     {
///         new GfxFontVariationPositionCoordinate { Axis = wghtTag, Value = 700 },
///     },
/// };
/// using var bold = typeface.Clone(args);
/// ```
/// ]]></remarks>
public ref struct GfxFontArguments
{
	/// <summary>Gets or sets the variation design position to apply to the cloned typeface.</summary>
	/// <value>A read-only span of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> values specifying a design-space value for each variation axis.</value>
	/// <remarks></remarks>
	public ReadOnlySpan<GfxFontVariationPositionCoordinate> VariationDesignPosition { get; set; }

	/// <summary>Gets or sets the index of the desired typeface within a font collection.</summary>
	/// <value>The zero-based index of the typeface within a TTC (TrueType Collection) font file.</value>
	/// <remarks></remarks>
	public int CollectionIndex { get; set; }

	/// <summary>Gets or sets the color palette index to use when cloning the typeface.</summary>
	/// <value>The zero-based index of the color palette from the font's CPAL table to use.</value>
	/// <remarks></remarks>
	public int PaletteIndex { get; set; }

	/// <summary>Gets or sets the per-entry color overrides to apply to the palette.</summary>
	/// <value>A read-only span of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontPaletteOverride" /> values that override specific color entries in the chosen palette.</value>
	/// <remarks></remarks>
	public ReadOnlySpan<GfxFontPaletteOverride> PaletteOverrides { get; set; }
}
