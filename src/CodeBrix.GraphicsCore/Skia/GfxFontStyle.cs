using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents a particular style (bold, italic, condensed) of a typeface.</summary>
/// <remarks />
public class GfxFontStyle : GfxObject, IGfxSkipObjectRegistration
{
	private static readonly GfxFontStyle normal =
		MakeDisposeProtected (GfxFontStyleWeight.Normal, GfxFontStyleSlant.Upright);
	private static readonly GfxFontStyle bold =
		MakeDisposeProtected (GfxFontStyleWeight.Bold, GfxFontStyleSlant.Upright);
	private static readonly GfxFontStyle italic =
		MakeDisposeProtected (GfxFontStyleWeight.Normal, GfxFontStyleSlant.Italic);
	private static readonly GfxFontStyle boldItalic =
		MakeDisposeProtected (GfxFontStyleWeight.Bold, GfxFontStyleSlant.Italic);

	private static GfxFontStyle MakeDisposeProtected (GfxFontStyleWeight weight, GfxFontStyleSlant slant)
	{
		var style = new GfxFontStyle (weight, GfxFontStyleWidth.Normal, slant);
		// The PreventPublicDisposal call here doesn't suffer from the case of skia
		// giving us the same handle as a return value of another pinvoke call,
		// because these are created by us and not returned by skia.
		style.PreventPublicDisposal ();
		return style;
	}

	internal GfxFontStyle (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyle" /> with a normal weight, a normal width and upright.</summary>
	/// <remarks />
	public GfxFontStyle ()
		: this (GfxFontStyleWeight.Normal, GfxFontStyleWidth.Normal, GfxFontStyleSlant.Upright)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyle" /> with the specified weight, width and slant.</summary>
	/// <param name="weight">The weight (light or bold).</param>
	/// <param name="width">The width (condensed or expanded).</param>
	/// <param name="slant">The slant (italic).</param>
	/// <remarks />
	public GfxFontStyle (GfxFontStyleWeight weight, GfxFontStyleWidth width, GfxFontStyleSlant slant)
		: this ((int)weight, (int)width, slant)
	{
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyle" /> with the specified weight, width and slant.</summary>
	/// <param name="weight">The weight (light or bold).</param>
	/// <param name="width">The width (condensed or expanded).</param>
	/// <param name="slant">The slant (italic).</param>
	/// <remarks />
	public GfxFontStyle (int weight, int width, GfxFontStyleSlant slant)
		: this (SkiaApi.sk_fontstyle_new (weight, width, slant), true)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyle" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyle" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_fontstyle_delete (Handle);

	/// <summary>Gets the weight of this style.</summary>
	/// <value>The weight of this style.</value>
	/// <remarks>The weight could potentially be one of the values of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight" />.</remarks>
	public int Weight => SkiaApi.sk_fontstyle_get_weight (Handle);

	/// <summary>Gets the width of this style.</summary>
	/// <value>The width of this style.</value>
	/// <remarks>The weight could potentially be one of the values of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth" />.</remarks>
	public int Width => SkiaApi.sk_fontstyle_get_width (Handle);

	/// <summary>Gets the slant of this style.</summary>
	/// <value>The slant of this style.</value>
	/// <remarks />
	public GfxFontStyleSlant Slant => SkiaApi.sk_fontstyle_get_slant (Handle);

	/// <summary>Gets a new normal (upright and not bold) font style.</summary>
	/// <value>A new normal font style.</value>
	/// <remarks />
	public static GfxFontStyle Normal => normal;

	/// <summary>Gets a new upright font style that is bold.</summary>
	/// <value>A new upright bold font style.</value>
	/// <remarks />
	public static GfxFontStyle Bold => bold;

	/// <summary>Gets a new italic font style.</summary>
	/// <value>A new italic font style.</value>
	/// <remarks />
	public static GfxFontStyle Italic => italic;

	/// <summary>Gets a new italic font style that is bold.</summary>
	/// <value>A new bold italic font style.</value>
	/// <remarks />
	public static GfxFontStyle BoldItalic => boldItalic;

	//

	internal static GfxFontStyle GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxFontStyle (handle, true);
}
