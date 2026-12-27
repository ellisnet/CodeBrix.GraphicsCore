using System;
using System.Numerics;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents an ordered pair of floating-point x- and y-coordinates that defines a point in a two-dimensional plane.</summary>
/// <remarks>To convert a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />, use <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPointI.Round(CodeBrix.GraphicsCore.Skia.GfxPoint)" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPointI.Truncate(CodeBrix.GraphicsCore.Skia.GfxPoint)" />.</remarks>
public partial struct GfxPoint
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxPoint Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> struct with the specified coordinates.</summary>
	/// <param name="x">The horizontal position of the point.</param>
	/// <param name="y">The vertical position of the point.</param>
	/// <remarks />
	public GfxPoint (float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	/// <summary>Gets a value indicating whether this point is empty.</summary>
	/// <value><see langword="true" /> if both X and Y are 0; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Gets the Euclidean distance from the origin (0, 0).</summary>
	/// <value>The Euclidean distance from the origin (0, 0).</value>
	/// <remarks />
	public readonly float Length => (float)Math.Sqrt (x * x + y * y);

	/// <summary>Gets the Euclidean distance squared from the origin (0, 0).</summary>
	/// <value>The Euclidean distance squared from the origin (0, 0).</value>
	/// <remarks />
	public readonly float LengthSquared => x * x + y * y;

	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="p">The offset value.</param>
	/// <remarks />
	public void Offset (GfxPoint p)
	{
		x += p.x;
		y += p.y;
	}

	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="dx">The offset in the x-direction.</param>
	/// <param name="dy">The offset in the y-direction.</param>
	/// <remarks />
	public void Offset (float dx, float dy)
	{
		x += dx;
		y += dy;
	}

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public readonly override string ToString () => $"{{X={x}, Y={y}}}";

	/// <summary>Returns a point with the same direction as the specified point, but with a length of one.</summary>
	/// <param name="point">The point to normalize.</param>
	/// <returns>Returns a point with a length of one.</returns>
	/// <remarks />
	public static GfxPoint Normalize (GfxPoint point)
	{
		var ls = point.x * point.x + point.y * point.y;
		var invNorm = 1.0 / Math.Sqrt (ls);
		return new GfxPoint ((float)(point.x * invNorm), (float)(point.y * invNorm));
	}

	/// <summary>Calculate the Euclidean distance between two points.</summary>
	/// <param name="point">The first point.</param>
	/// <param name="other">The second point.</param>
	/// <returns>Returns the Euclidean distance between two points.</returns>
	/// <remarks />
	public static float Distance (GfxPoint point, GfxPoint other)
	{
		var dx = point.x - other.x;
		var dy = point.y - other.y;
		var ls = dx * dx + dy * dy;
		return (float)Math.Sqrt (ls);
	}

	/// <summary>Calculate the Euclidean distance squared between two points.</summary>
	/// <param name="point">The first point.</param>
	/// <param name="other">The second point.</param>
	/// <returns>Returns the Euclidean distance squared between two points.</returns>
	/// <remarks />
	public static float DistanceSquared (GfxPoint point, GfxPoint other)
	{
		var dx = point.x - other.x;
		var dy = point.y - other.y;
		return dx * dx + dy * dy;
	}

	/// <summary>Returns the reflection of a point off a surface that has the specified normal.</summary>
	/// <param name="point">The point to reflect.</param>
	/// <param name="normal">The normal.</param>
	/// <returns>Returns the reflection of a point.</returns>
	/// <remarks />
	public static GfxPoint Reflect (GfxPoint point, GfxPoint normal)
	{
		var dot = point.x * point.x + point.y * point.y;
		return new GfxPoint (
			point.x - 2.0f * dot * normal.x,
			point.y - 2.0f * dot * normal.y);
	}

	/// <summary>Translates a given point by a specified size.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset size.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint Add (GfxPoint pt, GfxSizeI sz) => pt + sz;
	/// <summary>Translates a given point by a specified size.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset size.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint Add (GfxPoint pt, GfxSize sz) => pt + sz;
	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint Add (GfxPoint pt, GfxPointI sz) => pt + sz;
	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint Add (GfxPoint pt, GfxPoint sz) => pt + sz;

	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> by the negative of a specified size.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint Subtract (GfxPoint pt, GfxSizeI sz) => pt - sz;
	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> by the negative of a specified size.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint Subtract (GfxPoint pt, GfxSize sz) => pt - sz;
	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The offset that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint Subtract (GfxPoint pt, GfxPointI sz) => pt - sz;
	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The offset that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint Subtract (GfxPoint pt, GfxPoint sz) => pt - sz;

	/// <summary>Translates a given point by a specified size.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset size.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint operator + (GfxPoint pt, GfxSizeI sz) =>
		new GfxPoint (pt.x + sz.Width, pt.y + sz.Height);
	/// <summary>Translates a given point by a specified size.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset size.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint operator + (GfxPoint pt, GfxSize sz) =>
		new GfxPoint (pt.x + sz.Width, pt.y + sz.Height);
	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint operator + (GfxPoint pt, GfxPointI sz) =>
		new GfxPoint (pt.x + sz.X, pt.y + sz.Y);
	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint operator + (GfxPoint pt, GfxPoint sz) =>
		new GfxPoint (pt.x + sz.X, pt.y + sz.Y);

	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> by the negative of a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint operator - (GfxPoint pt, GfxSizeI sz) =>
		new GfxPoint (pt.X - sz.Width, pt.Y - sz.Height);
	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> by the negative of a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint operator - (GfxPoint pt, GfxSize sz) =>
		new GfxPoint (pt.X - sz.Width, pt.Y - sz.Height);
	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The point that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint operator - (GfxPoint pt, GfxPointI sz) =>
		new GfxPoint (pt.X - sz.X, pt.Y - sz.Y);
	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to translate.</param>
	/// <param name="sz">The point that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static GfxPoint operator - (GfxPoint pt, GfxPoint sz) =>
		new GfxPoint (pt.X - sz.X, pt.Y - sz.Y);

	/// <summary>Converts a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a <see cref="T:System.Numerics.Vector2" />.</summary>
	/// <param name="point">The point to convert.</param>
	/// <returns>The <see cref="T:System.Numerics.Vector2" /> equivalent of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static implicit operator Vector2 (GfxPoint point) =>
		new Vector2 (point.x, point.y);

	/// <summary>Converts a <see cref="T:System.Numerics.Vector2" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <param name="vector">The vector to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> equivalent of the <see cref="T:System.Numerics.Vector2" />.</returns>
	/// <remarks />
	public static implicit operator GfxPoint (Vector2 vector) =>
		new GfxPoint (vector.X, vector.Y);
}

/// <summary>Represents an ordered pair of integer x- and y-coordinates that defines a point in a two-dimensional plane.</summary>
/// <remarks />
public partial struct GfxPointI
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxPointI Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> class from a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="sz">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that specifies the coordinates for the new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</param>
	/// <remarks />
	public GfxPointI (GfxSizeI sz)
	{
		x = sz.Width;
		y = sz.Height;
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> struct with the specified coordinates.</summary>
	/// <param name="x">The horizontal position of the point.</param>
	/// <param name="y">The vertical position of the point.</param>
	/// <remarks />
	public GfxPointI (int x, int y)
	{
		this.x = x;
		this.y = y;
	}

	/// <summary>Gets a value indicating whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> is empty.</summary>
	/// <value><see langword="true" /> if both X and Y are 0; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Gets the Euclidean distance from the origin (0, 0).</summary>
	/// <value>The Euclidean distance from the origin (0, 0).</value>
	/// <remarks />
	public readonly int Length => (int)Math.Sqrt (x * x + y * y);

	/// <summary>Gets the Euclidean distance squared from the origin (0, 0).</summary>
	/// <value>The Euclidean distance squared from the origin (0, 0).</value>
	/// <remarks />
	public readonly int LengthSquared => x * x + y * y;

	/// <summary>Translates this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</summary>
	/// <param name="p">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> used to offset this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</param>
	/// <remarks>This method adjusts the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPointI.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPointI.Y" /> values of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to the sum of the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPointI.X" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxPointI.Y" /> values of this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> and <paramref name="p" />.</remarks>
	public void Offset (GfxPointI p)
	{
		x += p.X;
		y += p.Y;
	}

	/// <summary>Translates this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the specified amount.</summary>
	/// <param name="dx">The amount to offset the x-coordinate.</param>
	/// <param name="dy">The amount to offset the y-coordinate.</param>
	/// <remarks />
	public void Offset (int dx, int dy)
	{
		x += dx;
		y += dy;
	}

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</returns>
	/// <remarks />
	public readonly override string ToString () => $"{{X={x},Y={y}}}";

	/// <summary>Returns a point with the same direction as the specified point, but with a length of one.</summary>
	/// <param name="point">The point to normalize.</param>
	/// <returns>Returns a point with a length of one.</returns>
	/// <remarks />
	public static GfxPointI Normalize (GfxPointI point)
	{
		var ls = point.x * point.x + point.y * point.y;
		var invNorm = 1.0 / Math.Sqrt (ls);
		return new GfxPointI ((int)(point.x * invNorm), (int)(point.y * invNorm));
	}

	/// <summary>Calculate the Euclidean distance between two points.</summary>
	/// <param name="point">The first point.</param>
	/// <param name="other">The second point.</param>
	/// <returns>Returns the Euclidean distance between two points.</returns>
	/// <remarks />
	public static float Distance (GfxPointI point, GfxPointI other)
	{
		var dx = point.x - other.x;
		var dy = point.y - other.y;
		var ls = dx * dx + dy * dy;
		return (float)Math.Sqrt (ls);
	}

	/// <summary>Calculate the Euclidean distance squared between two points.</summary>
	/// <param name="point">The first point.</param>
	/// <param name="other">The second point.</param>
	/// <returns>Returns the Euclidean distance squared between two points.</returns>
	/// <remarks />
	public static float DistanceSquared (GfxPointI point, GfxPointI other)
	{
		var dx = point.x - other.x;
		var dy = point.y - other.y;
		return dx * dx + dy * dy;
	}

	/// <summary>Returns the reflection of a point off a surface that has the specified normal.</summary>
	/// <param name="point">The point to reflect.</param>
	/// <param name="normal">The normal.</param>
	/// <returns>Returns the reflection of a point.</returns>
	/// <remarks />
	public static GfxPointI Reflect (GfxPointI point, GfxPointI normal)
	{
		var dot = point.x * point.x + point.y * point.y;
		return new GfxPointI (
			(int)(point.x - 2.0f * dot * normal.x),
			(int)(point.y - 2.0f * dot * normal.y));
	}

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by rounding the values of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to the next higher integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> this method converts to.</returns>
	/// <remarks />
	public static GfxPointI Ceiling (GfxPoint value)
	{
		int x, y;
		checked {
			x = (int)Math.Ceiling (value.X);
			y = (int)Math.Ceiling (value.Y);
		}

		return new GfxPointI (x, y);
	}

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> object by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> values to the nearest integer.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> this method converts to.</returns>
	/// <remarks />
	public static GfxPointI Round (GfxPoint value)
	{
		int x, y;
		checked {
			x = (int)Math.Round (value.X);
			y = (int)Math.Round (value.Y);
		}

		return new GfxPointI (x, y);
	}

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by truncating the values of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> this method converts to.</returns>
	/// <remarks />
	public static GfxPointI Truncate (GfxPoint value)
	{
		int x, y;
		checked {
			x = (int)value.X;
			y = (int)value.Y;
		}

		return new GfxPointI (x, y);
	}

	/// <summary>Translates a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The size that specifies the number to add to the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated point.</returns>
	/// <remarks />
	public static GfxPointI Add (GfxPointI pt, GfxSizeI sz) => pt + sz;
	/// <summary>Translates a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the specified point.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The point that specifies the number to add to the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated point.</returns>
	/// <remarks />
	public static GfxPointI Add (GfxPointI pt, GfxPointI sz) => pt + sz;

	/// <summary>Returns the result of subtracting specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> from the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to be subtracted from.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> to subtract from the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxPointI Subtract (GfxPointI pt, GfxSizeI sz) => pt - sz;
	/// <summary>Returns the result of subtracting specified point from the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to be subtracted from.</param>
	/// <param name="sz">The point to subtract from the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxPointI Subtract (GfxPointI pt, GfxPointI sz) => pt - sz;

	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to translate.</param>
	/// <param name="sz">A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that specifies the pair of numbers to add to the coordinates of <paramref name="pt" />.</param>
	/// <returns>Returns the translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</returns>
	/// <remarks />
	public static GfxPointI operator + (GfxPointI pt, GfxSizeI sz) =>
		new GfxPointI (pt.X + sz.Width, pt.Y + sz.Height);
	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by a given offset.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to translate.</param>
	/// <param name="sz">A point that specifies the pair of numbers to add to the coordinates of <paramref name="pt" />.</param>
	/// <returns>Returns the translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</returns>
	/// <remarks />
	public static GfxPointI operator + (GfxPointI pt, GfxPointI sz) =>
		new GfxPointI (pt.X + sz.X, pt.Y + sz.Y);

	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the negative of a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to translate.</param>
	/// <param name="sz">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</returns>
	/// <remarks />
	public static GfxPointI operator - (GfxPointI pt, GfxSizeI sz) =>
		new GfxPointI (pt.X - sz.Width, pt.Y - sz.Height);
	/// <summary>Translates a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> by the negative of a given point.</summary>
	/// <param name="pt">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to translate.</param>
	/// <param name="sz">The point that specifies the numbers to subtract from the coordinates of <paramref name="pt" />.</param>
	/// <returns>The translated <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" />.</returns>
	/// <remarks />
	public static GfxPointI operator - (GfxPointI pt, GfxPointI sz) =>
		new GfxPointI (pt.X - sz.X, pt.Y - sz.Y);

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> into an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</summary>
	/// <param name="p">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to convert.</param>
	/// <returns>The new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</returns>
	/// <remarks />
	public static explicit operator GfxSizeI (GfxPointI p) =>
		new GfxSizeI (p.X, p.Y);
	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> into an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</summary>
	/// <param name="p">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to convert.</param>
	/// <returns>The new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" />.</returns>
	/// <remarks />
	public static implicit operator GfxPoint (GfxPointI p) =>
		new GfxPoint (p.X, p.Y);

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to a <see cref="T:System.Numerics.Vector2" />.</summary>
	/// <param name="point">The integer point to convert.</param>
	/// <returns>A new <see cref="T:System.Numerics.Vector2" /> with the same coordinates as the point.</returns>
	/// <remarks />
	public static implicit operator Vector2 (GfxPointI point) =>
		new Vector2 (point.x, point.y);
}

/// <summary>Represents an ordered pair of floating-point x-, y- and z-coordinates that defines a point in a three-dimensional plane.</summary>
/// <remarks />
public partial struct GfxPoint3
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxPoint3 Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> struct with the specified coordinates.</summary>
	/// <param name="x">The x-coordinate of the point.</param>
	/// <param name="y">The y-coordinate of the point.</param>
	/// <param name="z">The z-coordinate of the point.</param>
	/// <remarks />
	public GfxPoint3 (float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	/// <summary>Gets a value indicating whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> is empty.</summary>
	/// <value><see langword="true" /> if the x-, y-, and z-coordinates are all zero; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" />.</returns>
	/// <remarks />
	public readonly override string ToString () => $"{{X={x}, Y={y}, Z={z}}}";

	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint3 Add (GfxPoint3 pt, GfxPoint3 sz) => pt + sz;

	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint3 Subtract (GfxPoint3 pt, GfxPoint3 sz) => pt - sz;

	/// <summary>Translates a given point by a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint3 operator + (GfxPoint3 pt, GfxPoint3 sz) =>
		new GfxPoint3 (pt.X + sz.X, pt.Y + sz.Y, pt.Z + sz.Z);

	/// <summary>Translates a given point by the negative of a specified offset.</summary>
	/// <param name="pt">The point to translate.</param>
	/// <param name="sz">The offset value.</param>
	/// <returns>Returns the translated point.</returns>
	/// <remarks />
	public static GfxPoint3 operator - (GfxPoint3 pt, GfxPoint3 sz) =>
		new GfxPoint3 (pt.X - sz.X, pt.Y - sz.Y, pt.Z - sz.Z);

	/// <summary>Converts a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> to a <see cref="T:System.Numerics.Vector3" />.</summary>
	/// <param name="point">The point to convert.</param>
	/// <returns>The <see cref="T:System.Numerics.Vector3" /> equivalent of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" />.</returns>
	/// <remarks />
	public static implicit operator Vector3 (GfxPoint3 point) =>
		new Vector3 (point.x, point.y, point.z);

	/// <summary>Converts a <see cref="T:System.Numerics.Vector3" /> to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" />.</summary>
	/// <param name="vector">The vector to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> equivalent of the <see cref="T:System.Numerics.Vector3" />.</returns>
	/// <remarks />
	public static implicit operator GfxPoint3 (Vector3 vector) =>
		new GfxPoint3 (vector.X, vector.Y, vector.Z);
}

/// <summary>Stores an ordered pair of floating-point numbers describing the width and height of a rectangle.</summary>
/// <remarks />
public partial struct GfxSize
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxSize Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> struct with a given width and height.</summary>
	/// <param name="width">The width.</param>
	/// <param name="height">The height.</param>
	/// <remarks />
	public GfxSize (float width, float height)
	{
		w = width;
		h = height;
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> struct from the offset of a point.</summary>
	/// <param name="pt">The offset to use as the dimensions of the new point.</param>
	/// <remarks />
	public GfxSize (GfxPoint pt)
	{
		w = pt.X;
		h = pt.Y;
	}

	/// <summary>Gets a value that indicates whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure has zero width and height.</summary>
	/// <value><see langword="true" /> if both width and height are 0; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Converts a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structure.</summary>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structure.</returns>
	/// <remarks />
	public readonly GfxPoint ToPoint () =>
		new GfxPoint (w, h);

	/// <summary>Converts a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</returns>
	/// <remarks />
	public readonly GfxSizeI ToSizeI ()
	{
		int w, h;
		checked {
			w = (int)this.w;
			h = (int)this.h;
		}

		return new GfxSizeI (w, h);
	}

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" />.</returns>
	/// <remarks />
	public readonly override string ToString () =>
		$"{{Width={w}, Height={h}}}";

	/// <summary>Adds the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure.</summary>
	/// <param name="sz1">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to add.</param>
	/// <param name="sz2">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to add.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure that is the result of the addition operation.</returns>
	/// <remarks />
	public static GfxSize Add (GfxSize sz1, GfxSize sz2) => sz1 + sz2;

	/// <summary>Subtracts the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure from the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure.</summary>
	/// <param name="sz1">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure on the left side of the subtraction operator.</param>
	/// <param name="sz2">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure on the right side of the subtraction operator.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxSize Subtract (GfxSize sz1, GfxSize sz2) => sz1 - sz2;

	/// <summary>Adds the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure.</summary>
	/// <param name="sz1">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to add.</param>
	/// <param name="sz2">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to add.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure that is the result of the addition operation.</returns>
	/// <remarks />
	public static GfxSize operator + (GfxSize sz1, GfxSize sz2) =>
		new GfxSize (sz1.Width + sz2.Width, sz1.Height + sz2.Height);

	/// <summary>Subtracts the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure from the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure.</summary>
	/// <param name="sz1">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure on the left side of the subtraction operator.</param>
	/// <param name="sz2">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure on the right side of the subtraction operator.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxSize operator - (GfxSize sz1, GfxSize sz2) =>
		new GfxSize (sz1.Width - sz2.Width, sz1.Height - sz2.Height);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structure.</summary>
	/// <param name="size">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to be converted.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> structure to which this operator converts.</returns>
	/// <remarks />
	public static explicit operator GfxPoint (GfxSize size) =>
		new GfxPoint (size.Width, size.Height);
	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure.</summary>
	/// <param name="size">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to be converted.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> structure to which this operator converts.</returns>
	/// <remarks />
	public static implicit operator GfxSize (GfxSizeI size) =>
		new GfxSize (size.Width, size.Height);
}

/// <summary>Stores an ordered pair of integers describing the width and height of a rectangle.</summary>
/// <remarks />
public partial struct GfxSizeI
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxSizeI Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> struct with a given width and height.</summary>
	/// <param name="width">The width.</param>
	/// <param name="height">The height.</param>
	/// <remarks />
	public GfxSizeI (int width, int height)
	{
		w = width;
		h = height;
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> struct from the offset of a point.</summary>
	/// <param name="pt">The offset to use as the dimensions of the new point.</param>
	/// <remarks />
	public GfxSizeI (GfxPointI pt)
	{
		w = pt.X;
		h = pt.Y;
	}

	/// <summary>Gets a value that indicates whether this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure has zero width and height.</summary>
	/// <value><see langword="true" /> if both width and height are 0; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Converts a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> structure.</summary>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> structure.</returns>
	/// <remarks />
	public readonly GfxPointI ToPointI () => new GfxPointI (w, h);

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" />.</returns>
	/// <remarks />
	public readonly override string ToString () =>
		$"{{Width={w}, Height={h}}}";

	/// <summary>Adds the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="sz1">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to add.</param>
	/// <param name="sz2">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to add.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure that is the result of the addition operation.</returns>
	/// <remarks />
	public static GfxSizeI Add (GfxSizeI sz1, GfxSizeI sz2) => sz1 + sz2;

	/// <summary>Subtracts the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure from the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="sz1">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the left side of the subtraction operator.</param>
	/// <param name="sz2">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the right side of the subtraction operator.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxSizeI Subtract (GfxSizeI sz1, GfxSizeI sz2) => sz1 - sz2;

	/// <summary>Adds the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="sz1">The first <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to add.</param>
	/// <param name="sz2">The second <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to add.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure that is the result of the addition operation.</returns>
	/// <remarks />
	public static GfxSizeI operator + (GfxSizeI sz1, GfxSizeI sz2) =>
		new GfxSizeI (sz1.Width + sz2.Width, sz1.Height + sz2.Height);

	/// <summary>Subtracts the width and height of one <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure from the width and height of another <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure.</summary>
	/// <param name="sz1">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the left side of the subtraction operator.</param>
	/// <param name="sz2">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure on the right side of the subtraction operator.</param>
	/// <returns>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> that is the result of the subtraction operation.</returns>
	/// <remarks />
	public static GfxSizeI operator - (GfxSizeI sz1, GfxSizeI sz2) =>
		new GfxSizeI (sz1.Width - sz2.Width, sz1.Height - sz2.Height);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> structure.</summary>
	/// <param name="size">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> structure to be converted.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> structure to which this operator converts.</returns>
	/// <remarks />
	public static explicit operator GfxPointI (GfxSizeI size) =>
		new GfxPointI (size.Width, size.Height);
}

/// <summary>Stores a set of four floating-point numbers that represent the upper-left corner and lower-right corner of a rectangle.</summary>
/// <remarks />
public partial struct GfxRect
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxRect Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> class with the specified upper-left corner and lower-right corner.</summary>
	/// <param name="left">The left coordinate.</param>
	/// <param name="top">The top coordinate.</param>
	/// <param name="right">The right coordinate.</param>
	/// <param name="bottom">The bottom coordinate.</param>
	/// <remarks />
	public GfxRect (float left, float top, float right, float bottom)
	{
		this.left = left;
		this.right = right;
		this.top = top;
		this.bottom = bottom;
	}

	/// <summary>Gets the x-coordinate of the middle of this rectangle.</summary>
	/// <value>The x-coordinate of the middle of the rectangle.</value>
	/// <remarks />
	public readonly float MidX => left + (Width / 2f);

	/// <summary>Gets the y-coordinate of the middle of this rectangle.</summary>
	/// <value>The y-coordinate of the middle of the rectangle.</value>
	/// <remarks />
	public readonly float MidY => top + (Height / 2f);

	/// <summary>Gets the width of the rectangle.</summary>
	/// <value>The width of the rectangle.</value>
	/// <remarks />
	public readonly float Width => right - left;

	/// <summary>Gets the height of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" />.</summary>
	/// <value>The height of the rectangle.</value>
	/// <remarks />
	public readonly float Height => bottom - top;

	/// <summary>Gets a value indicating whether this rectangle has a zero size and location.</summary>
	/// <value><see langword="true" /> if this rectangle has a zero size and location; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Gets or sets the size of the rectangle.</summary>
	/// <value>The size of the rectangle.</value>
	/// <remarks />
	public GfxSize Size {
		readonly get => new GfxSize (Width, Height);
		set {
			right = left + value.Width;
			bottom = top + value.Height;
		}
	}

	/// <summary>Gets or sets the offset of the rectangle.</summary>
	/// <value>The offset of the rectangle.</value>
	/// <remarks />
	public GfxPoint Location {
		readonly get => new GfxPoint (left, top);
		set => this = GfxRect.Create (value, Size);
	}

	/// <summary>Gets this rectangle and a new rectangle with a positive width and height.</summary>
	/// <value>The standardized rectangle.</value>
	/// <remarks />
	public readonly GfxRect Standardized {
		get {
			if (left > right) {
				if (top > bottom) {
					return new GfxRect (right, bottom, left, top);
				} else {
					return new GfxRect (right, top, left, bottom);
				}
			} else {
				if (top > bottom) {
					return new GfxRect (left, bottom, right, top);
				} else {
					return new GfxRect (left, top, right, bottom);
				}
			}
		}
	}

	/// <summary>Calculates the largest rectangle that will fit inside the current rectangle using the specified size.</summary>
	/// <param name="size">The size of the existing rectangle.</param>
	/// <returns>Returns the largest rectangle that will fit inside the current rectangle.</returns>
	/// <remarks />
	public readonly GfxRect AspectFit (GfxSize size) => AspectResize (size, true);

	/// <summary>Calculates the smallest rectangle that will fill the current rectangle using the specified size.</summary>
	/// <param name="size">The size of the existing rectangle.</param>
	/// <returns>Returns the smallest rectangle that will fill the current rectangle.</returns>
	/// <remarks />
	public readonly GfxRect AspectFill (GfxSize size) => AspectResize (size, false);

	private readonly GfxRect AspectResize (GfxSize size, bool fit)
	{
		if (size.Width == 0 || size.Height == 0 || Width == 0 || Height == 0)
			return Create (MidX, MidY, 0, 0);

		var aspectWidth = size.Width;
		var aspectHeight = size.Height;
		var imgAspect = aspectWidth / aspectHeight;
		var fullRectAspect = Width / Height;

		var compare = fit ? (fullRectAspect > imgAspect) : (fullRectAspect < imgAspect);
		if (compare) {
			aspectHeight = Height;
			aspectWidth = aspectHeight * imgAspect;
		} else {
			aspectWidth = Width;
			aspectHeight = aspectWidth / imgAspect;
		}
		var aspectLeft = MidX - (aspectWidth / 2f);
		var aspectTop = MidY - (aspectHeight / 2f);

		return Create (aspectLeft, aspectTop, aspectWidth, aspectHeight);
	}

	/// <summary>Creates and returns an enlarged copy of the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure. The copy is enlarged by the specified amount and the original rectangle remains unmodified.</summary>
	/// <param name="rect">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> to be copied. This rectangle is not modified.</param>
	/// <param name="x">The amount to enlarge the copy of the rectangle horizontally.</param>
	/// <param name="y">The amount to enlarge the copy of the rectangle vertically.</param>
	/// <returns>The enlarged <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" />.</returns>
	/// <remarks />
	public static GfxRect Inflate (GfxRect rect, float x, float y)
	{
		var r = new GfxRect (rect.left, rect.top, rect.right, rect.bottom);
		r.Inflate (x, y);
		return r;
	}

	/// <summary>Enlarges this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure by the specified amount.</summary>
	/// <param name="size">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" />.</param>
	/// <remarks />
	public void Inflate (GfxSize size) =>
		Inflate (size.Width, size.Height);

	/// <summary>Enlarges this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure by the specified amount.</summary>
	/// <param name="x">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure horizontally.</param>
	/// <param name="y">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure vertically.</param>
	/// <remarks />
	public void Inflate (float x, float y)
	{
		left -= x;
		top -= y;
		right += x;
		bottom += y;
	}

	/// <summary>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure that represents the intersection of two rectangles. If there is no intersection, and empty <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> is returned.</summary>
	/// <param name="a">A rectangle to intersect.</param>
	/// <param name="b">A rectangle to intersect.</param>
	/// <returns>A third <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure the size of which represents the overlapped area of the two specified rectangles.</returns>
	/// <remarks />
	public static GfxRect Intersect (GfxRect a, GfxRect b)
	{
		if (!a.IntersectsWithInclusive (b)) {
			return Empty;
		}
		return new GfxRect (
			Math.Max (a.left, b.left),
			Math.Max (a.top, b.top),
			Math.Min (a.right, b.right),
			Math.Min (a.bottom, b.bottom));
	}

	/// <summary>Replaces this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure with the intersection of itself and the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure.</summary>
	/// <param name="rect">The rectangle to intersect.</param>
	/// <remarks />
	public void Intersect (GfxRect rect) =>
		this = Intersect (this, rect);

	/// <summary>Creates the smallest possible third rectangle that can contain both of two rectangles that form a union.</summary>
	/// <param name="a">A rectangle to union.</param>
	/// <param name="b">A rectangle to union.</param>
	/// <returns>A third <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure that contains both of the two rectangles that form the union.</returns>
	/// <remarks />
	public static GfxRect Union (GfxRect a, GfxRect b) =>
		new GfxRect (
			Math.Min (a.left, b.left),
			Math.Min (a.top, b.top),
			Math.Max (a.right, b.right),
			Math.Max (a.bottom, b.bottom));

	/// <summary>Replaces this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure with the union of itself and the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure.</summary>
	/// <param name="rect">A rectangle to union.</param>
	/// <remarks />
	public void Union (GfxRect rect) =>
		this = Union (this, rect);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure.</summary>
	/// <param name="r">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure to convert.</param>
	/// <returns>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure that is converted from the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure.</returns>
	/// <remarks />
	public static implicit operator GfxRect (GfxRectI r) =>
		new GfxRect (r.Left, r.Top, r.Right, r.Bottom);

	/// <summary>Determines whether the specified coordinates are inside this rectangle.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <returns><see langword="true" /> if the coordinates are inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (float x, float y) =>
		(x >= left) && (x < right) && (y >= top) && (y < bottom);

	/// <summary>Determines whether the specified point is inside this rectangle.</summary>
	/// <param name="pt">The point to test.</param>
	/// <returns><see langword="true" /> if the point is inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (GfxPoint pt) =>
		Contains (pt.X, pt.Y);

	/// <summary>Determines whether the specified rectangle is inside this rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if the rectangle is inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (GfxRect rect) =>
		(left <= rect.left) && (right >= rect.right) &&
		(top <= rect.top) && (bottom >= rect.bottom);

	/// <summary>Determines if this rectangle intersects with another rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if there is any intersection; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool IntersectsWith (GfxRect rect) =>
		(left < rect.right) && (right > rect.left) && (top < rect.bottom) && (bottom > rect.top);

	/// <summary>Determines if this rectangle intersects with another rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if there is any intersection; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool IntersectsWithInclusive (GfxRect rect) =>
		(left <= rect.right) && (right >= rect.left) && (top <= rect.bottom) && (bottom >= rect.top);

	/// <summary>Translates the this rectangle by the specified amount.</summary>
	/// <param name="x">The amount to offset the location horizontally.</param>
	/// <param name="y">The amount to offset the location vertically.</param>
	/// <remarks />
	public void Offset (float x, float y)
	{
		left += x;
		top += y;
		right += x;
		bottom += y;
	}

	/// <summary>Translates the this rectangle by the specified amount.</summary>
	/// <param name="pos">The amount to offset the rectangle.</param>
	/// <remarks />
	public void Offset (GfxPoint pos) => Offset (pos.X, pos.Y);

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" />.</returns>
	/// <remarks />
	public readonly override string ToString () =>
		$"{{Left={Left},Top={Top},Width={Width},Height={Height}}}";

	/// <summary>Creates a new rectangle with the specified location and size.</summary>
	/// <param name="location">The rectangle location.</param>
	/// <param name="size">The rectangle size.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRect Create (GfxPoint location, GfxSize size) =>
		Create (location.X, location.Y, size.Width, size.Height);

	/// <summary>Creates a new rectangle with the specified size.</summary>
	/// <param name="size">The rectangle size.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRect Create (GfxSize size) =>
		Create (GfxPoint.Empty, size);

	/// <summary>Creates a new rectangle with the specified size.</summary>
	/// <param name="width">The rectangle width.</param>
	/// <param name="height">The rectangle height.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRect Create (float width, float height) =>
		new GfxRect (GfxPoint.Empty.X, GfxPoint.Empty.Y, width, height);

	/// <summary>Creates a new rectangle with the specified location and size.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <param name="width">The rectangle width.</param>
	/// <param name="height">The rectangle height.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRect Create (float x, float y, float width, float height) =>
		new GfxRect (x, y, x + width, y + height);
}

/// <summary>Stores a set of four integers that represent the upper-left corner and lower-right corner of a rectangle.</summary>
/// <remarks />
public partial struct GfxRectI
{
	/// <summary>Represents a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> class with member data left uninitialized.</summary>
	/// <remarks />
	public static readonly GfxRectI Empty;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> class with the specified upper-left corner and lower-right corner.</summary>
	/// <param name="left">The left coordinate.</param>
	/// <param name="top">The top coordinate.</param>
	/// <param name="right">The right coordinate.</param>
	/// <param name="bottom">The bottom coordinate.</param>
	/// <remarks />
	public GfxRectI (int left, int top, int right, int bottom)
	{
		this.left = left;
		this.right = right;
		this.top = top;
		this.bottom = bottom;
	}

	/// <summary>Gets the x-coordinate of the middle of this rectangle.</summary>
	/// <value>The x-coordinate of the middle of the rectangle.</value>
	/// <remarks />
	public readonly int MidX => left + (Width / 2);

	/// <summary>Gets the y-coordinate of the middle of this rectangle.</summary>
	/// <value>The y-coordinate of the middle of the rectangle.</value>
	/// <remarks />
	public readonly int MidY => top + (Height / 2);

	/// <summary>Gets the width of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</summary>
	/// <value>The width of the rectangle.</value>
	/// <remarks />
	public readonly int Width => right - left;

	/// <summary>Gets the height of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</summary>
	/// <value>The height of the rectangle.</value>
	/// <remarks />
	public readonly int Height => bottom - top;

	/// <summary>Gets a value indicating whether this rectangle has a zero size and location.</summary>
	/// <value><see langword="true" /> if this rectangle has a zero size and location; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public readonly bool IsEmpty => this == Empty;

	/// <summary>Gets or sets the size of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</summary>
	/// <value>The size of the rectangle.</value>
	/// <remarks />
	public GfxSizeI Size {
		readonly get => new GfxSizeI (Width, Height);
		set {
			right = left + value.Width;
			bottom = top + value.Height;
		}
	}

	/// <summary>Gets or sets the offset of the rectangle.</summary>
	/// <value>The offset of the rectangle.</value>
	/// <remarks />
	public GfxPointI Location {
		readonly get => new GfxPointI (left, top);
		set => this = GfxRectI.Create (value, Size);
	}

	/// <summary>Gets this rectangle and a new rectangle with a positive width and height.</summary>
	/// <value>The standardized rectangle.</value>
	/// <remarks />
	public readonly GfxRectI Standardized {
		get {
			if (left > right) {
				if (top > bottom) {
					return new GfxRectI (right, bottom, left, top);
				} else {
					return new GfxRectI (right, top, left, bottom);
				}
			} else {
				if (top > bottom) {
					return new GfxRectI (left, bottom, right, top);
				} else {
					return new GfxRectI (left, top, right, bottom);
				}
			}
		}
	}

	/// <summary>Calculates the largest rectangle that will fit inside the current rectangle using the specified size.</summary>
	/// <param name="size">The size of the existing rectangle.</param>
	/// <returns>Returns the largest rectangle that will fit inside the current rectangle.</returns>
	/// <remarks />
	public readonly GfxRectI AspectFit (GfxSizeI size) =>
		Floor (((GfxRect)this).AspectFit (size));

	/// <summary>Calculates the smallest rectangle that will fill the current rectangle using the specified size.</summary>
	/// <param name="size">The size of the existing rectangle.</param>
	/// <returns>Returns the smallest rectangle that will fill the current rectangle.</returns>
	/// <remarks />
	public readonly GfxRectI AspectFill (GfxSizeI size) =>
		Floor (((GfxRect)this).AspectFill (size));

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values to the next higher integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to be converted.</param>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Ceiling (GfxRect value) =>
		Ceiling (value, false);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values to the next higher integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to be converted.</param>
	/// <param name="outwards"><see langword="true" /> to round outwards (away from center); otherwise, <see langword="false" />.</param>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Ceiling (GfxRect value, bool outwards)
	{
		int x, y, r, b;
		checked {
			x = (int)(outwards && value.Width > 0 ? Math.Floor (value.Left) : Math.Ceiling (value.Left));
			y = (int)(outwards && value.Height > 0 ? Math.Floor (value.Top) : Math.Ceiling (value.Top));
			r = (int)(outwards && value.Width < 0 ? Math.Floor (value.Right) : Math.Ceiling (value.Right));
			b = (int)(outwards && value.Height < 0 ? Math.Floor (value.Bottom) : Math.Ceiling (value.Bottom));
		}

		return new GfxRectI (x, y, r, b);
	}

	/// <summary>Creates and returns an enlarged copy of the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure. The copy is enlarged by the specified amount and the original rectangle remains unmodified.</summary>
	/// <param name="rect">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> to be copied. This rectangle is not modified.</param>
	/// <param name="x">The amount to enlarge the copy of the rectangle horizontally.</param>
	/// <param name="y">The amount to enlarge the copy of the rectangle vertically.</param>
	/// <returns>The enlarged <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Inflate (GfxRectI rect, int x, int y)
	{
		var r = new GfxRectI (rect.left, rect.top, rect.right, rect.bottom);
		r.Inflate (x, y);
		return r;
	}

	/// <summary>Enlarges this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by the specified amount.</summary>
	/// <param name="size">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</param>
	/// <remarks />
	public void Inflate (GfxSizeI size) =>
		Inflate (size.Width, size.Height);

	/// <summary>Enlarges this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by the specified amount.</summary>
	/// <param name="width">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure horizontally.</param>
	/// <param name="height">The amount to inflate this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure vertically.</param>
	/// <remarks />
	public void Inflate (int width, int height)
	{
		left -= width;
		top -= height;
		right += width;
		bottom += height;
	}

	/// <summary>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure that represents the intersection of two rectangles. If there is no intersection, and empty <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> is returned.</summary>
	/// <param name="a">A rectangle to intersect.</param>
	/// <param name="b">A rectangle to intersect.</param>
	/// <returns>A third <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure the size of which represents the overlapped area of the two specified rectangles.</returns>
	/// <remarks />
	public static GfxRectI Intersect (GfxRectI a, GfxRectI b)
	{
		if (!a.IntersectsWithInclusive (b))
			return Empty;

		return new GfxRectI (
			Math.Max (a.left, b.left),
			Math.Max (a.top, b.top),
			Math.Min (a.right, b.right),
			Math.Min (a.bottom, b.bottom));
	}

	/// <summary>Replaces this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure with the intersection of itself and the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure.</summary>
	/// <param name="rect">The rectangle to intersect.</param>
	/// <remarks />
	public void Intersect (GfxRectI rect) =>
		this = Intersect (this, rect);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values to the nearest integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to be converted.</param>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Round (GfxRect value)
	{
		int x, y, r, b;
		checked {
			x = (int)Math.Round (value.Left);
			y = (int)Math.Round (value.Top);
			r = (int)Math.Round (value.Right);
			b = (int)Math.Round (value.Bottom);
		}

		return new GfxRectI (x, y, r, b);
	}

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values to the closest lower integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to be converted.</param>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Floor (GfxRect value) => Floor (value, false);

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by rounding the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values to the closest lower integer values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to be converted.</param>
	/// <param name="inwards"><see langword="true" /> to round inwards (towards center); otherwise, <see langword="false" />.</param>
	/// <returns>Returns a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Floor (GfxRect value, bool inwards)
	{
		int x, y, r, b;
		checked {
			x = (int)(inwards && value.Width > 0 ? Math.Ceiling (value.Left) : Math.Floor (value.Left));
			y = (int)(inwards && value.Height > 0 ? Math.Ceiling (value.Top) : Math.Floor (value.Top));
			r = (int)(inwards && value.Width < 0 ? Math.Ceiling (value.Right) : Math.Floor (value.Right));
			b = (int)(inwards && value.Height < 0 ? Math.Ceiling (value.Bottom) : Math.Floor (value.Bottom));
		}

		return new GfxRectI (x, y, r, b);
	}

	/// <summary>Converts the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> structure to a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure by truncating the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> values.</summary>
	/// <param name="value">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRect" /> to be converted.</param>
	/// <returns>The truncated value of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public static GfxRectI Truncate (GfxRect value)
	{
		int x, y, r, b;
		checked {
			x = (int)value.Left;
			y = (int)value.Top;
			r = (int)value.Right;
			b = (int)value.Bottom;
		}

		return new GfxRectI (x, y, r, b);
	}

	/// <summary>Creates the smallest possible third rectangle that can contain both of two rectangles that form a union.</summary>
	/// <param name="a">A rectangle to union.</param>
	/// <param name="b">A rectangle to union.</param>
	/// <returns>A third <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure that contains both of the two rectangles that form the union.</returns>
	/// <remarks />
	public static GfxRectI Union (GfxRectI a, GfxRectI b) =>
		new GfxRectI (
			Math.Min (a.Left, b.Left),
			Math.Min (a.Top, b.Top),
			Math.Max (a.Right, b.Right),
			Math.Max (a.Bottom, b.Bottom));

	/// <summary>Replaces this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure with the union of itself and the specified <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> structure.</summary>
	/// <param name="rect">A rectangle to union.</param>
	/// <remarks />
	public void Union (GfxRectI rect) =>
		this = Union (this, rect);

	/// <summary>Determines whether the specified coordinates are inside this rectangle.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <returns><see langword="true" /> if the coordinates are inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (int x, int y) =>
		(x >= left) && (x < right) && (y >= top) && (y < bottom);

	/// <summary>Determines whether the specified point is inside this rectangle.</summary>
	/// <param name="pt">The point to test.</param>
	/// <returns><see langword="true" /> if the point is inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (GfxPointI pt) =>
		Contains (pt.X, pt.Y);

	/// <summary>Determines whether the specified rectangle is inside this rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if the rectangle is inside this rectangle; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool Contains (GfxRectI rect) =>
		(left <= rect.left) && (right >= rect.right) &&
		(top <= rect.top) && (bottom >= rect.bottom);

	/// <summary>Determines if this rectangle intersects with another rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if there is any intersection; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool IntersectsWith (GfxRectI rect) =>
		(left < rect.right) && (right > rect.left) && (top < rect.bottom) && (bottom > rect.top);

	/// <summary>Determines if this rectangle intersects with another rectangle.</summary>
	/// <param name="rect">The rectangle to test.</param>
	/// <returns><see langword="true" /> if there is any intersection; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public readonly bool IntersectsWithInclusive (GfxRectI rect) =>
		(left <= rect.right) && (right >= rect.left) && (top <= rect.bottom) && (bottom >= rect.top);

	/// <summary>Translates the this rectangle by the specified amount.</summary>
	/// <param name="x">The amount to offset the location horizontally.</param>
	/// <param name="y">The amount to offset the location vertically.</param>
	/// <remarks />
	public void Offset (int x, int y)
	{
		left += x;
		top += y;
		right += x;
		bottom += y;
	}

	/// <summary>Translates the this rectangle by the specified amount.</summary>
	/// <param name="pos">The amount to offset the rectangle.</param>
	/// <remarks />
	public void Offset (GfxPointI pos) => Offset (pos.X, pos.Y);

	/// <summary>Converts this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" /> to a human readable string.</summary>
	/// <returns>A string that represents this <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRectI" />.</returns>
	/// <remarks />
	public readonly override string ToString () =>
		$"{{Left={Left},Top={Top},Width={Width},Height={Height}}}";

	/// <summary>Creates a new rectangle with the specified size.</summary>
	/// <param name="size">The rectangle size.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRectI Create (GfxSizeI size) =>
		Create (GfxPointI.Empty.X, GfxPointI.Empty.Y, size.Width, size.Height);

	/// <summary>Creates a new rectangle with the specified location and size.</summary>
	/// <param name="location">The rectangle location.</param>
	/// <param name="size">The rectangle size.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRectI Create (GfxPointI location, GfxSizeI size) =>
		Create (location.X, location.Y, size.Width, size.Height);

	/// <summary>Creates a new rectangle with the specified width and height.</summary>
	/// <param name="width">The rectangle width.</param>
	/// <param name="height">The rectangle height.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRectI Create (int width, int height) =>
		new GfxRectI (GfxPointI.Empty.X, GfxPointI.Empty.X, width, height);

	/// <summary>Creates a new rectangle with the specified location and size.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <param name="width">The rectangle width.</param>
	/// <param name="height">The rectangle height.</param>
	/// <returns>Returns the new rectangle.</returns>
	/// <remarks />
	public static GfxRectI Create (int x, int y, int width, int height) =>
		new GfxRectI (x, y, x + width, y + height);
}
