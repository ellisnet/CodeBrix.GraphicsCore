using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_highcontrastconfig_t
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct GfxHighContrastConfig : IEquatable<GfxHighContrastConfig> {
	// public bool fGrayscale
	private Byte fGrayscale;
	/// <summary>Gets or sets a value indicating whether the color will be converted to grayscale.</summary>
	/// <value><see langword="true" /> if the color will be converted to grayscale; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool Grayscale {
		readonly get => fGrayscale > 0;
		set => fGrayscale = value ? (byte)1 : (byte)0;
	}

	// public sk_highcontrastconfig_invertstyle_t fInvertStyle
	private GfxHighContrastConfigInvertStyle fInvertStyle;
	/// <summary>Gets or sets a value indicating whether to invert brightness, lightness, or neither.</summary>
	/// <value>One of the enumeration values that specifies the invert style.</value>
	/// <remarks />
	public GfxHighContrastConfigInvertStyle InvertStyle {
		readonly get => fInvertStyle;
		set => fInvertStyle = value;
	}

	// public float fContrast
	private Single fContrast;
	/// <summary>Gets or sets the amount to adjust the contrast by, in the range -1.0 through 1.0.</summary>
	/// <value>The contrast adjustment value.</value>
	/// <remarks />
	public Single Contrast {
		readonly get => fContrast;
		set => fContrast = value;
	}

	/// <summary>Determines whether the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> is equal to this instance.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> to compare with this instance.</param>
	/// <returns><see langword="true" /> if the specified object is equal to this instance; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Equals (GfxHighContrastConfig obj) =>
#pragma warning disable CS8909
		fGrayscale == obj.fGrayscale && fInvertStyle == obj.fInvertStyle && fContrast == obj.fContrast;
#pragma warning restore CS8909

	/// <summary>Determines whether the specified object is equal to this instance.</summary>
	/// <param name="obj">The object to compare with this instance.</param>
	/// <returns><see langword="true" /> if the specified object is equal to this instance; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly override bool Equals (object obj) =>
		obj is GfxHighContrastConfig f && Equals (f);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> instances are equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> to compare.</param>
	/// <returns><see langword="true" /> if the two instances are equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator == (GfxHighContrastConfig left, GfxHighContrastConfig right) =>
		left.Equals (right);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> instances are not equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxHighContrastConfig" /> to compare.</param>
	/// <returns><see langword="true" /> if the two instances are not equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator != (GfxHighContrastConfig left, GfxHighContrastConfig right) =>
		!left.Equals (right);

	/// <summary>Returns a hash code for this instance.</summary>
	/// <returns>A hash code for this instance.</returns>
	/// <remarks />
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fGrayscale);
		hash.Add (fInvertStyle);
		hash.Add (fContrast);
		return hash.ToHashCode ();
	}

}
