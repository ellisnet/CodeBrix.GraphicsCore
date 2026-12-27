using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_clipop_t
/// <summary>The logical operations that can be performed when combining two regions.</summary>
/// <remarks />
public enum GfxClipOperation {
	// DIFFERENCE_SK_CLIPOP = 0
	/// <summary>Subtract the op region from the first region.</summary>
	Difference = 0,
	// INTERSECT_SK_CLIPOP = 1
	/// <summary>Intersect the two regions.</summary>
	Intersect = 1,
}
