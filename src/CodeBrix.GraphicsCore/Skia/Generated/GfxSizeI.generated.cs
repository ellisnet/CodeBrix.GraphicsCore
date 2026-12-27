using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_isize_t
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct GfxSizeI : IEquatable<GfxSizeI> {
	// public int32_t w
	private Int32 w;
	/// <summary>Gets or sets the horizontal component of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <value>The horizontal component of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</value>
	/// <remarks />
	public Int32 Width {
		readonly get => w;
		set => w = value;
	}

	// public int32_t h
	private Int32 h;
	/// <summary>Gets or sets the vertical component of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <value>The vertical component of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</value>
	/// <remarks />
	public Int32 Height {
		readonly get => h;
		set => h = value;
	}

	/// <summary>Tests to see whether the specified object is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure with the same dimensions as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> has the same dimensions as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Equals (GfxSizeI obj) =>
#pragma warning disable CS8909
		w == obj.w && h == obj.h;
#pragma warning restore CS8909

	/// <summary>Tests to see whether the specified object is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure with the same dimensions as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="obj">The <see cref="T:System.Object" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> and has the same dimensions as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly override bool Equals (object obj) =>
		obj is GfxSizeI f && Equals (f);

	/// <summary>Tests whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structures are equal.</summary>
	/// <param name="left">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the left side of the equality operator.</param>
	/// <param name="right">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the right of the equality operator.</param>
	/// <returns><see langword="true" /> if both <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structures have equal <see cref="P:CodeBrix.GraphicsCore.Skia.GfxSizeI.Width" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxSizeI.Height" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator == (GfxSizeI left, GfxSizeI right) =>
		left.Equals (right);

	/// <summary>Tests whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structures are different.</summary>
	/// <param name="left">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure that is to the left of the inequality operator.</param>
	/// <param name="right">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure that is to the right of the inequality operator.</param>
	/// <returns><see langword="true" /> if either of the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxSizeI.Width" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxSizeI.Height" /> properties of the two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structures are unequal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator != (GfxSizeI left, GfxSizeI right) =>
		!left.Equals (right);

	/// <summary>Returns a hash code for this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <returns>An integer value that specifies a hash value for this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</returns>
	/// <remarks />
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (w);
		hash.Add (h);
		return hash.ToHashCode ();
	}

}
