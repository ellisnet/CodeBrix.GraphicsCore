using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>See <see cref="GfxPaint" />, <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPaintStyle" /> and GfxPaints.</summary>
public unsafe class GfxPaint : GfxObject, IGfxSkipObjectRegistration
{
	//was previously: SKPaint was made with SKPaint.GetObject,
	// and this line continues the SKPaint note.

	// An ordinary comment about GfxPaint.
	public GfxPaintStyle Style { get; set; }

	public Dictionary<GfxPaintStyle, List<GfxPaint>> Map; //was previously: Dictionary<SKPaintStyle, SKPaint>
	public string Name => nameof(GfxPaint) + "\tGfxPaint and \"GfxPaintStyle\"" + $"{nameof (GfxPaint.Style)} of GfxPaint";
	private const string SKIA = "CodeBrixSkia"; // SKINNED, SKIP_THIS, SKSL, sk_paint_t
	public static void Free (IntPtr p) => SkiaApi.sk_paint_delete (p); // codebrix_sk_paint_delete
	// FILL_SK_PAINT_STYLE = 0, SkiaSharpX, MySKPaintBox, SKPaint_Something, SkiaSharp.SKPaint
	public string Link = "https://github.com/mono/SkiaSharp/issues/1";
}
