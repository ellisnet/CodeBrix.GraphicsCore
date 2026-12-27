using System;
using System.ComponentModel;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Describes properties and constraints of a given <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurface" />.</summary>
/// <remarks>The rendering engine can parse these during drawing, and can sometimes optimize its performance (e.g. disabling an expensive feature).</remarks>
public class GfxSurfaceProperties : GfxObject
{
	internal GfxSurfaceProperties (IntPtr h, bool owns)
		: base (h, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" /> instance.</summary>
	/// <param name="pixelGeometry">The description of how the LCD strips are arranged for each pixel.</param>
	/// <remarks />
	public GfxSurfaceProperties (GfxPixelGeometry pixelGeometry)
		: this ((uint)0, pixelGeometry)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" /> instance.</summary>
	/// <param name="flags">The flags to use when creating the surface.</param>
	/// <param name="pixelGeometry">The LCD geometry of each pixel on the surface.</param>
	/// <remarks />
	public GfxSurfaceProperties (uint flags, GfxPixelGeometry pixelGeometry)
		: this (SkiaApi.sk_surfaceprops_new (flags, pixelGeometry), true)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" /> instance.</summary>
	/// <param name="flags">The flags to use when creating the surface.</param>
	/// <param name="pixelGeometry">The LCD geometry of each pixel on the surface.</param>
	/// <remarks />
	public GfxSurfaceProperties (GfxSurfacePropsFlags flags, GfxPixelGeometry pixelGeometry)
		: this (SkiaApi.sk_surfaceprops_new ((uint)flags, pixelGeometry), true)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSurfaceProperties" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_surfaceprops_delete (Handle);

	/// <summary>Gets the flags.</summary>
	/// <value>The surface property flags.</value>
	/// <remarks />
	public GfxSurfacePropsFlags Flags {
		get {
			var result = (GfxSurfacePropsFlags)SkiaApi.sk_surfaceprops_get_flags (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the LCD geometry of each pixel on the surface.</summary>
	/// <value>The LCD geometry of each pixel on the surface.</value>
	/// <remarks />
	public GfxPixelGeometry PixelGeometry {
		get {
			var result = SkiaApi.sk_surfaceprops_get_pixel_geometry (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a value indicating whether the surface should use device independent fonts.</summary>
	/// <value><see langword="true" /> if the surface should use device independent fonts; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsUseDeviceIndependentFonts =>
		Flags.HasFlag (GfxSurfacePropsFlags.UseDeviceIndependentFonts);

	internal static GfxSurfaceProperties GetObject (IntPtr handle, bool owns = true) =>
		GetOrAddObject (handle, owns, (h, o) => new GfxSurfaceProperties (h, o));
}
