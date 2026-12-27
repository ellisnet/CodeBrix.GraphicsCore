using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_surfaceprops_flags_t
/// <summary>Flags for the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" />.</summary>
/// <remarks />
[Flags]
public enum GfxSurfacePropsFlags {
	// NONE_SK_SURFACE_PROPS_FLAGS = 0
	/// <summary>Use default properties.</summary>
	None = 0,
	// USE_DEVICE_INDEPENDENT_FONTS_SK_SURFACE_PROPS_FLAGS = 1 << 0
	/// <summary>Use device independent fonts.</summary>
	UseDeviceIndependentFonts = 1,
}
