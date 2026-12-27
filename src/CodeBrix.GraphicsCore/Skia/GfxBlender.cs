#nullable enable
using System;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents a custom blending function that combines source and destination colors.</summary>
/// <remarks />
public unsafe class GfxBlender : GfxObject, IGfxReferenceCounted
{
	private static readonly Dictionary<GfxBlendMode, GfxBlender> blendModeBlenders;

	static GfxBlender ()
	{
		// Explicitly list all enum values to avoid reflection (AoT compatibility).
		var modes = new GfxBlendMode[] {
			GfxBlendMode.Clear,
			GfxBlendMode.Src,
			GfxBlendMode.Dst,
			GfxBlendMode.SrcOver,
			GfxBlendMode.DstOver,
			GfxBlendMode.SrcIn,
			GfxBlendMode.DstIn,
			GfxBlendMode.SrcOut,
			GfxBlendMode.DstOut,
			GfxBlendMode.SrcATop,
			GfxBlendMode.DstATop,
			GfxBlendMode.Xor,
			GfxBlendMode.Plus,
			GfxBlendMode.Modulate,
			GfxBlendMode.Screen,
			GfxBlendMode.Overlay,
			GfxBlendMode.Darken,
			GfxBlendMode.Lighten,
			GfxBlendMode.ColorDodge,
			GfxBlendMode.ColorBurn,
			GfxBlendMode.HardLight,
			GfxBlendMode.SoftLight,
			GfxBlendMode.Difference,
			GfxBlendMode.Exclusion,
			GfxBlendMode.Multiply,
			GfxBlendMode.Hue,
			GfxBlendMode.Saturation,
			GfxBlendMode.Color,
			GfxBlendMode.Luminosity,
		};

		blendModeBlenders = new Dictionary<GfxBlendMode, GfxBlender> (modes.Length);
		foreach (GfxBlendMode mode in modes) {
			// Immortal Skia singletons (SkNoDestructor<SkBlendModeBlender> per mode) — never unref them.
			// See GfxColorFilter.GetDisposeProtectedObject for the full teardown-crash rationale.
			blendModeBlenders[mode] = GetDisposeProtectedObject (SkiaApi.sk_blender_new_mode (mode), owns: false, unrefExisting: false);
		}
	}

	internal GfxBlender(IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBlender" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks />
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Creates a blender that applies the specified blend mode.</summary>
	/// <param name="mode">The blend mode to use.</param>
	/// <returns>A new blender that applies the blend mode.</returns>
	/// <remarks />
	public static GfxBlender CreateBlendMode (GfxBlendMode mode)
	{
		if (!blendModeBlenders.TryGetValue (mode, out var value))
			throw new ArgumentOutOfRangeException (nameof (mode));
		return value;
	}

	/// <summary>Creates a blender that applies the arithmetic formula: k1 * src * dst + k2 * src + k3 * dst + k4.</summary>
	/// <param name="k1">The coefficient for source * destination.</param>
	/// <param name="k2">The coefficient for source.</param>
	/// <param name="k3">The coefficient for destination.</param>
	/// <param name="k4">The constant offset added to the result.</param>
	/// <param name="enforcePMColor">If <see langword="true" />, clamps the result to valid premultiplied color values.</param>
	/// <returns>A new blender that applies the arithmetic combination.</returns>
	/// <remarks />
	public static GfxBlender CreateArithmetic (float k1, float k2, float k3, float k4, bool enforcePMColor) =>
		GetObject (SkiaApi.sk_blender_new_arithmetic (k1, k2, k3, k4, enforcePMColor));

	internal static GfxBlender GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxBlender (h, o));

	internal static GfxBlender GetDisposeProtectedObject (IntPtr handle, bool owns = true, bool unrefExisting = true) =>
		GetOrAddDisposeProtectedObject (handle, owns, unrefExisting, (h, o) => new GfxBlender (h, o));
}
