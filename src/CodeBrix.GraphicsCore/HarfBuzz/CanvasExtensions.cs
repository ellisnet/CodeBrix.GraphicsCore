using System;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: SkiaSharp.HarfBuzz;

/// <summary>Various extension methods to integrate a SkiaSharp <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> and HarfBuzz.</summary>
/// <remarks />
public static class CanvasExtensions
{
	/// <summary>Draws shaped text on the canvas at the specified point.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use DrawShapedText(string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: true)]
	public static void DrawShapedText(this GfxCanvas canvas, string text, GfxPoint p, GfxPaint paint) =>
		canvas.DrawShapedText(text, p.X, p.Y, paint.GetLegacyTextAlign(), paint.GetLegacyFont(), paint);

	/// <summary>Draws shaped text on the canvas at the specified point.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use the overload with GfxTextAlign parameter instead.")]
	public static void DrawShapedText(this GfxCanvas canvas, string text, GfxPoint p, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(text, p.X, p.Y, paint.GetLegacyTextAlign(), font, paint);

	/// <summary>Draws shaped text on the canvas at the specified point with the specified alignment.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="textAlign">The text alignment to use when drawing the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	public static void DrawShapedText(this GfxCanvas canvas, string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(text, p.X, p.Y, textAlign, font, paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use DrawShapedText(string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: true)]
	public static void DrawShapedText(this GfxCanvas canvas, string text, float x, float y, GfxPaint paint) =>
		canvas.DrawShapedText(text, x, y, paint.GetLegacyTextAlign(), paint.GetLegacyFont(), paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use the overload with GfxTextAlign parameter instead.")]
	public static void DrawShapedText(this GfxCanvas canvas, string text, float x, float y, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(text, x, y, paint.GetLegacyTextAlign(), font, paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates with the specified alignment.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="textAlign">The text alignment to use when drawing the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	public static void DrawShapedText(this GfxCanvas canvas, string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint)
	{
		if (string.IsNullOrEmpty(text))
			return;

		using var shaper = new GfxShaper(font.Typeface);
		canvas.DrawShapedText(shaper, text, x, y, textAlign, font, paint);
	}

	/// <summary>Draws shaped text on the canvas at the specified point using the provided shaper.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use DrawShapedText(GfxShaper shaper, string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: true)]
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, GfxPoint p, GfxPaint paint) =>
		canvas.DrawShapedText(shaper, text, p.X, p.Y, paint.GetLegacyTextAlign(), paint.GetLegacyFont(), paint);

	/// <summary>Draws shaped text on the canvas at the specified point using the provided shaper.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use the overload with GfxTextAlign parameter instead.")]
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, GfxPoint p, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(shaper, text, p.X, p.Y, paint.GetLegacyTextAlign(), font, paint);

	/// <summary>Draws shaped text on the canvas at the specified point with the specified alignment using the provided shaper.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="p">The point at which to draw the text.</param>
	/// <param name="textAlign">The text alignment to use when drawing the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, GfxPoint p, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(shaper, text, p.X, p.Y, textAlign, font, paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use DrawShapedText(GfxShaper shaper, string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint) instead.", error: true)]
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, float x, float y, GfxPaint paint) =>
		canvas.DrawShapedText(shaper, text, x, y, paint.GetLegacyTextAlign(), paint.GetLegacyFont(), paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates using the provided shaper.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	[Obsolete("Use the overload with GfxTextAlign parameter instead.")]
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, float x, float y, GfxFont font, GfxPaint paint) =>
		canvas.DrawShapedText(shaper, text, x, y, paint.GetLegacyTextAlign(), font, paint);

	/// <summary>Draws shaped text on the canvas at the specified coordinates with the specified alignment using the provided shaper.</summary>
	/// <param name="canvas">The canvas to draw on.</param>
	/// <param name="shaper">The text shaper to use when shaping the text.</param>
	/// <param name="text">The text to draw.</param>
	/// <param name="x">The x-coordinate of the origin of the text being drawn.</param>
	/// <param name="y">The y-coordinate of the origin of the text being drawn.</param>
	/// <param name="textAlign">The text alignment to use when drawing the text.</param>
	/// <param name="font">The font to use when shaping and drawing the text.</param>
	/// <param name="paint">The paint to use when drawing the text.</param>
	/// <remarks />
	public static void DrawShapedText(this GfxCanvas canvas, GfxShaper shaper, string text, float x, float y, GfxTextAlign textAlign, GfxFont font, GfxPaint paint)
	{
		if (string.IsNullOrEmpty(text))
			return;

		if (canvas == null)
			throw new ArgumentNullException(nameof(canvas));
		if (shaper == null)
			throw new ArgumentNullException(nameof(shaper));
		if (paint == null)
			throw new ArgumentNullException(nameof(paint));

		font.Typeface = shaper.Typeface;

		// shape the text
		var result = shaper.Shape(text, x, y, font);

		// create the text blob
		using var builder = new GfxTextBlobBuilder();
		var run = builder.AllocateRawPositionedRun(font, result.Codepoints.Length, null);

		// copy the glyphs
		var g = run.Glyphs;
		var p = run.Positions;
		for (var i = 0; i < result.Codepoints.Length; i++)
		{
			g[i] = (ushort)result.Codepoints[i];
			p[i] = result.Points[i];
		}

		// build
		using var textBlob = builder.Build();

		// adjust alignment
		var xOffset = 0f;
		if (textAlign != GfxTextAlign.Left)
		{
			var width = result.Width;
			if (textAlign == GfxTextAlign.Center)
				width *= 0.5f;
			xOffset -= width;
		}

		// draw the text
		canvas.DrawText(textBlob, xOffset, 0, paint);
	}
}
