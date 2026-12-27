using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_point_t
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct GfxPoint : IEquatable<GfxPoint> {
	// public float x
	private Single x;
	/// <summary>Gets or sets the x-coordinate of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <value>The x-coordinate of this point.</value>
	/// <remarks />
	public Single X {
		readonly get => x;
		set => x = value;
	}

	// public float y
	private Single y;
	/// <summary>Gets or sets the x-coordinate of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <value>The y-coordinate of this point.</value>
	/// <remarks />
	public Single Y {
		readonly get => y;
		set => y = value;
	}

	/// <summary>Specifies whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> contains the same coordinates as the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> has the same coordinates as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Equals (GfxPoint obj) =>
#pragma warning disable CS8909
		x == obj.x && y == obj.y;
#pragma warning restore CS8909

	/// <summary>Specifies whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> contains the same coordinates as the specified <see cref="T:System.Object" />.</summary>
	/// <param name="obj">The <see cref="T:System.Object" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> and has the same coordinates as this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly override bool Equals (object obj) =>
		obj is GfxPoint f && Equals (f);

	/// <summary>Compares two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structures. The result specifies whether the values of the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.Y" /> properties of the two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structures are equal.</summary>
	/// <param name="left">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to compare.</param>
	/// <param name="right">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to compare.</param>
	/// <returns><see langword="true" /> if the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.Y" /> values of the left and right <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structures are equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator == (GfxPoint left, GfxPoint right) =>
		left.Equals (right);

	/// <summary>Determines whether the coordinates of the specified points are not equal.</summary>
	/// <param name="left">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to compare.</param>
	/// <param name="right">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to compare.</param>
	/// <returns><see langword="true" /> if the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPoint.Y" /> values of the left and right <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structures differ; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator != (GfxPoint left, GfxPoint right) =>
		!left.Equals (right);

	/// <summary>Calculates the hashcode for this point.</summary>
	/// <returns>Returns the hashcode for this point.</returns>
	/// <remarks>You should avoid depending on GetHashCode for unique values, as two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> objects with the same values for their X and Y properties may return the same hash code. This behavior could change in a future release.</remarks>
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (x);
		hash.Add (y);
		return hash.ToHashCode ();
	}

}
