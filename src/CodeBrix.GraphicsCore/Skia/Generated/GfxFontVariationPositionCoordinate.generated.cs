using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_fontarguments_variation_position_coordinate_t
/// <summary>Represents a design-space value for a single variation axis.</summary>
/// <remarks><![CDATA[
/// ## Remarks
///
/// `GfxFontVariationPositionCoordinate` pairs an axis tag with a design-space value, used to specify a font's position along that axis. Arrays of these coordinates are passed to <xref:CodeBrix.GraphicsCore.Skia.GfxTypeface.Clone*> to create a variation instance of a variable font.
///
/// Instances are also returned by <xref:CodeBrix.GraphicsCore.Skia.GfxTypeface.VariationDesignPosition> and <xref:CodeBrix.GraphicsCore.Skia.GfxTypeface.GetVariationDesignPosition*>.
///
/// ## Examples
///
/// Setting the weight axis to bold (700):
///
/// ```csharp
/// var coord = new GfxFontVariationPositionCoordinate
/// {
///     Axis = GfxFourByteTag.Parse("wght"),
///     Value = 700f,
/// };
/// ```
/// ]]></remarks>
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct GfxFontVariationPositionCoordinate : IEquatable<GfxFontVariationPositionCoordinate> {
	// public sk_fourbytetag_t axis
	private GfxFourByteTag axis;
	/// <summary>Gets or sets the four-byte tag of the variation axis this coordinate applies to.</summary>
	/// <value>The four-byte tag identifying the variation axis (for example, <c>wght</c> for weight).</value>
	/// <remarks></remarks>
	public GfxFourByteTag Axis {
		readonly get => axis;
		set => axis = value;
	}

	// public float value
	private Single value;
	/// <summary>Gets or sets the design-space value for this axis coordinate.</summary>
	/// <value>The design-space value for the variation axis identified by <see cref="P:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate.Axis" />.</value>
	/// <remarks></remarks>
	public Single Value {
		readonly get => this.value;
		set => this.value = value;
	}

	/// <summary>Indicates whether this coordinate is equal to another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" />.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> to compare with this instance.</param>
	/// <returns><see langword="true" /> if both coordinates have the same axis tag and value; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public readonly bool Equals (GfxFontVariationPositionCoordinate obj) =>
#pragma warning disable CS8909
		axis == obj.axis && value == obj.value;
#pragma warning restore CS8909

	/// <summary>Indicates whether this coordinate is equal to the specified object.</summary>
	/// <param name="obj">The object to compare with this instance.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> with the same axis tag and value; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public readonly override bool Equals (object obj) =>
		obj is GfxFontVariationPositionCoordinate f && Equals (f);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> values are equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> to compare.</param>
	/// <returns><see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are equal; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public static bool operator == (GfxFontVariationPositionCoordinate left, GfxFontVariationPositionCoordinate right) =>
		left.Equals (right);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> values are not equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> to compare.</param>
	/// <returns><see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are not equal; otherwise, <see langword="false" />.</returns>
	/// <remarks></remarks>
	public static bool operator != (GfxFontVariationPositionCoordinate left, GfxFontVariationPositionCoordinate right) =>
		!left.Equals (right);

	/// <summary>Returns a hash code for this coordinate.</summary>
	/// <returns>A hash code for this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontVariationPositionCoordinate" /> instance.</returns>
	/// <remarks></remarks>
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (axis);
		hash.Add (value);
		return hash.ToHashCode ();
	}

}
