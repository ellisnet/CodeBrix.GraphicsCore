using System;
using System.ComponentModel;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A specialized <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> which generates SVG commands from its draw calls.</summary>
/// <remarks>The canvas may buffer some drawing calls, so the output is not guaranteed to be valid or complete until the canvas instance is deleted.</remarks>
public unsafe class GfxSvgCanvas
{
	private GfxSvgCanvas ()
	{
	}

	// Create

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> which generates SVG commands and writes them to the specified .NET stream.</summary>
	/// <param name="bounds">The initial SVG viewport (viewBox attribute on the root SVG element).</param>
	/// <param name="stream">The .NET stream to write the SVG data to.</param>
	/// <returns>Returns the new SVG canvas.</returns>
	/// <remarks>The canvas may buffer some drawing calls, so the output is not guaranteed to be valid or complete until the canvas instance is disposed. The stream must remain valid during the lifetime of the returned canvas.</remarks>
	public static GfxCanvas Create (GfxRect bounds, Stream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		var managed = new GfxManagedWStream (stream);
		return GfxObject.Owned (Create (bounds, managed), managed);
	}

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" /> which generates SVG commands and writes them to the specified stream.</summary>
	/// <param name="bounds">The initial SVG viewport (viewBox attribute on the root SVG element).</param>
	/// <param name="stream">The SkiaSharp stream to write the SVG data to.</param>
	/// <returns>Returns the new SVG canvas.</returns>
	/// <remarks>The canvas may buffer some drawing calls, so the output is not guaranteed to be valid or complete until the canvas instance is disposed. The stream must remain valid during the lifetime of the returned canvas.</remarks>
	public static GfxCanvas Create (GfxRect bounds, GfxWStream stream)
	{
		if (stream == null)
			throw new ArgumentNullException (nameof (stream));

		var canvas = GfxObject.Referenced (GfxCanvas.GetObject (SkiaApi.sk_svgcanvas_create_with_stream (&bounds, stream.Handle)), stream);
		if (canvas != null)
			canvas.output = new OutputStreamReference (stream);
		return canvas;
	}
}
