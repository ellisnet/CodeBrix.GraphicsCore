using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_filter_mode_t
/// <summary>Specifies the filtering algorithm for scaling and transforming images.</summary>
/// <remarks />
public enum GfxFilterMode {
	// NEAREST_SK_FILTER_MODE = 0
	/// <summary>Nearest-neighbor sampling that uses the color of the single closest pixel.</summary>
	Nearest = 0,
	// LINEAR_SK_FILTER_MODE = 1
	/// <summary>Bilinear interpolation that samples the four nearest pixels and blends them.</summary>
	Linear = 1,
}
