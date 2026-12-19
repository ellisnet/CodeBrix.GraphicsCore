using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_point_t
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct SKPoint : IEquatable<SKPoint> {
	// public float x
	private Single x;
	/// <summary>Gets or sets the x-coordinate of this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" />.</summary>
	/// <value>The x-coordinate of this point.</value>
	/// <remarks />
	public Single X {
		readonly get => x;
		set => x = value;
	}

	// public float y
	private Single y;
	/// <summary>Gets or sets the x-coordinate of this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" />.</summary>
	/// <value>The y-coordinate of this point.</value>
	/// <remarks />
	public Single Y {
		readonly get => y;
		set => y = value;
	}

	/// <summary>Specifies whether this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> contains the same coordinates as the specified <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" />.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> has the same coordinates as this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Equals (SKPoint obj) =>
#pragma warning disable CS8909
		x == obj.x && y == obj.y;
#pragma warning restore CS8909

	/// <summary>Specifies whether this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> contains the same coordinates as the specified <see cref="T:System.Object" />.</summary>
	/// <param name="obj">The <see cref="T:System.Object" /> to test.</param>
	/// <returns><see langword="true" /> if <paramref name="obj" /> is a <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> and has the same coordinates as this <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" />; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly override bool Equals (object obj) =>
		obj is SKPoint f && Equals (f);

	/// <summary>Compares two <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> structures. The result specifies whether the values of the <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.Y" /> properties of the two <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> structures are equal.</summary>
	/// <param name="left">A <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> to compare.</param>
	/// <param name="right">A <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> to compare.</param>
	/// <returns><see langword="true" /> if the <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.Y" /> values of the left and right <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> structures are equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator == (SKPoint left, SKPoint right) =>
		left.Equals (right);

	/// <summary>Determines whether the coordinates of the specified points are not equal.</summary>
	/// <param name="left">A <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> to compare.</param>
	/// <param name="right">A <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> to compare.</param>
	/// <returns><see langword="true" /> if the <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.SKPoint.Y" /> values of the left and right <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> structures differ; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator != (SKPoint left, SKPoint right) =>
		!left.Equals (right);

	/// <summary>Calculates the hashcode for this point.</summary>
	/// <returns>Returns the hashcode for this point.</returns>
	/// <remarks>You should avoid depending on GetHashCode for unique values, as two <see cref="T:CodeBrix.GraphicsCore.Skia.SKPoint" /> objects with the same values for their X and Y properties may return the same hash code. This behavior could change in a future release.</remarks>
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (x);
		hash.Add (y);
		return hash.ToHashCode ();
	}

}
