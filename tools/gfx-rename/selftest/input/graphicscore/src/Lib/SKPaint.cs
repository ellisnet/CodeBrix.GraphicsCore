using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>See <see cref="SKPaint" />, <see cref="T:CodeBrix.GraphicsCore.Skia.SKPaintStyle" /> and SKPaints.</summary>
public unsafe class SKPaint : SKObject, ISKSkipObjectRegistration
{
	//was previously: SKPaint was made with SKPaint.GetObject,
	// and this line continues the SKPaint note.

	// An ordinary comment about SKPaint.
	public SKPaintStyle Style { get; set; }

	public Dictionary<SKPaintStyle, List<SKPaint>> Map; //was previously: Dictionary<SKPaintStyle, SKPaint>
	public string Name => nameof(SKPaint) + "\tSKPaint and \"SKPaintStyle\"" + $"{nameof (SKPaint.Style)} of SKPaint";
	private const string SKIA = "CodeBrixSkia"; // SKINNED, SKIP_THIS, SKSL, sk_paint_t
	public static void Free (IntPtr p) => SkiaApi.sk_paint_delete (p); // codebrix_sk_paint_delete
	// FILL_SK_PAINT_STYLE = 0, SkiaSharpX, MySKPaintBox, SKPaint_Something, SkiaSharp.SKPaint
	public string Link = "https://github.com/mono/SkiaSharp/issues/1";
}
