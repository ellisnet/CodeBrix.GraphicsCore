using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_rsxform_t
[StructLayout (LayoutKind.Sequential)]
public unsafe partial struct GfxRotationScaleMatrix : IEquatable<GfxRotationScaleMatrix> {
	// public float fSCos
	private Single fSCos;
	/// <summary>Gets or sets the scaled cosine component (scale * cos(angle)).</summary>
	/// <value>The scaled cosine value representing the combined scale and rotation.</value>
	/// <remarks />
	public Single SCos {
		readonly get => fSCos;
		set => fSCos = value;
	}

	// public float fSSin
	private Single fSSin;
	/// <summary>Gets or sets the scaled sine component (scale * sin(angle)).</summary>
	/// <value>The scaled sine value representing the combined scale and rotation.</value>
	/// <remarks />
	public Single SSin {
		readonly get => fSSin;
		set => fSSin = value;
	}

	// public float fTX
	private Single fTX;
	/// <summary>Gets or sets the x-axis translation component.</summary>
	/// <value>The horizontal translation value.</value>
	/// <remarks />
	public Single TX {
		readonly get => fTX;
		set => fTX = value;
	}

	// public float fTY
	private Single fTY;
	/// <summary>Gets or sets the y-axis translation component.</summary>
	/// <value>The vertical translation value.</value>
	/// <remarks />
	public Single TY {
		readonly get => fTY;
		set => fTY = value;
	}

	/// <summary>Determines whether the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> is equal to the current instance.</summary>
	/// <param name="obj">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> to compare with the current instance.</param>
	/// <returns><see langword="true" /> if the specified matrix is equal to the current instance; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Equals (GfxRotationScaleMatrix obj) =>
#pragma warning disable CS8909
		fSCos == obj.fSCos && fSSin == obj.fSSin && fTX == obj.fTX && fTY == obj.fTY;
#pragma warning restore CS8909

	/// <summary>Determines whether the specified object is equal to the current instance.</summary>
	/// <param name="obj">The object to compare with the current instance.</param>
	/// <returns><see langword="true" /> if the specified object is a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> and is equal to the current instance; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly override bool Equals (object obj) =>
		obj is GfxRotationScaleMatrix f && Equals (f);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> instances are equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> to compare.</param>
	/// <returns><see langword="true" /> if the two matrices are equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator == (GfxRotationScaleMatrix left, GfxRotationScaleMatrix right) =>
		left.Equals (right);

	/// <summary>Determines whether two <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> instances are not equal.</summary>
	/// <param name="left">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> to compare.</param>
	/// <param name="right">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRotationScaleMatrix" /> to compare.</param>
	/// <returns><see langword="true" /> if the two matrices are not equal; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public static bool operator != (GfxRotationScaleMatrix left, GfxRotationScaleMatrix right) =>
		!left.Equals (right);

	/// <summary>Returns the hash code for this instance.</summary>
	/// <returns>A 32-bit signed integer hash code.</returns>
	/// <remarks />
	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fSCos);
		hash.Add (fSSin);
		hash.Add (fTX);
		hash.Add (fTY);
		return hash.ToHashCode ();
	}

}
