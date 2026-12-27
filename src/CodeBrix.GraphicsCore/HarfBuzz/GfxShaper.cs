using System;
using CodeBrix.GraphicsCore.Skia;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: SkiaSharp.HarfBuzz;

/// <summary>Encapsulates basic text shaping.</summary>
/// <remarks />
public class GfxShaper : IDisposable
{
	internal const int FONT_SIZE_SCALE = 512;

	private Font hbFont;
	private Buffer hbBuffer;

	/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper" /> instance using the specified typeface.</summary>
	/// <param name="typeface">The typeface to use for the text shaping.</param>
	/// <remarks />
	public GfxShaper(GfxTypeface typeface)
	{
		Typeface = typeface ?? throw new ArgumentNullException(nameof(typeface));

		int index;
		using (var blob = Typeface.OpenStream(out index).ToHarfBuzzBlob())
		using (var face = new Face(blob, index))
		{
			face.Index = index;
			face.UnitsPerEm = Typeface.UnitsPerEm;

			hbFont = new Font(face);
			hbFont.SetScale(FONT_SIZE_SCALE, FONT_SIZE_SCALE);

			hbFont.SetFunctionsOpenType();
		}

		hbBuffer = new Buffer();
	}

	/// <summary>Gets the typeface used when creating the shaper.</summary>
	/// <value>The typeface used by the shaper.</value>
	/// <remarks />
	public GfxTypeface Typeface { get; private set; }

	/// <summary>Releases all resources used by this <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper" />.</summary>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	public void Dispose()
	{
		hbFont?.Dispose();
		hbBuffer?.Dispose();
	}

	/// <summary>Shapes the text in the specified buffer using the properties from the paint.</summary>
	/// <param name="buffer">The HarfBuzz buffer containing the text to shape.</param>
	/// <param name="paint">The paint to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	[Obsolete("Use Shape(Buffer buffer, GfxFont font) instead.", error: true)]
	public Result Shape(Buffer buffer, GfxPaint paint) =>
		Shape(buffer, 0, 0, paint.GetLegacyFont());

	/// <summary>Shapes the text in the specified buffer using the properties from the paint, with the specified offset.</summary>
	/// <param name="buffer">The HarfBuzz buffer containing the text to shape.</param>
	/// <param name="xOffset">The x-offset to apply to the glyph positions.</param>
	/// <param name="yOffset">The y-offset to apply to the glyph positions.</param>
	/// <param name="paint">The paint to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	[Obsolete("Use Shape(Buffer buffer, float xOffset, float yOffset, GfxFont font) instead.", error: true)]
	public Result Shape(Buffer buffer, float xOffset, float yOffset, GfxPaint paint) =>
		Shape(buffer, xOffset, yOffset, paint.GetLegacyFont());

	/// <summary>Shapes the text in the specified buffer using the font.</summary>
	/// <param name="buffer">The HarfBuzz buffer containing the text to shape.</param>
	/// <param name="font">The font to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	public Result Shape(Buffer buffer, GfxFont font) =>
		Shape(buffer, 0, 0, font);

	/// <summary>Shapes the text in the specified buffer using the font, with the specified offset.</summary>
	/// <param name="buffer">The HarfBuzz buffer containing the text to shape.</param>
	/// <param name="xOffset">The x-offset to apply to the glyph positions.</param>
	/// <param name="yOffset">The y-offset to apply to the glyph positions.</param>
	/// <param name="font">The font to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	public Result Shape(Buffer buffer, float xOffset, float yOffset, GfxFont font)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException(nameof(buffer));
		}

		if (font == null)
		{
			throw new ArgumentNullException(nameof(font));
		}

		// do the shaping
		hbFont.Shape(buffer);

		// get the shaping results
		var len = buffer.Length;
		var info = buffer.GetGlyphInfoSpan();
		var pos = buffer.GetGlyphPositionSpan();

		// get the sizes
		float textSizeY = font.Size / FONT_SIZE_SCALE;
		float textSizeX = textSizeY * font.ScaleX;

		var points = new GfxPoint[len];
		var clusters = new uint[len];
		var codepoints = new uint[len];
		var xOffsetStart = xOffset;

		for (var i = 0; i < len; i++)
		{
			codepoints[i] = info[i].Codepoint;

			clusters[i] = info[i].Cluster;

			points[i] = new GfxPoint(
				xOffset + pos[i].XOffset * textSizeX,
				yOffset - pos[i].YOffset * textSizeY);

			// move the cursor
			xOffset += pos[i].XAdvance * textSizeX;
			yOffset += pos[i].YAdvance * textSizeY;
		}

		var width = xOffset - xOffsetStart;

		return new Result(codepoints, clusters, points, width);
	}

	/// <summary>Shapes the specified text using the properties from the paint.</summary>
	/// <param name="text">The text to shape.</param>
	/// <param name="paint">The paint to use.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	[Obsolete("Use Shape(string text, GfxFont font) instead.", error: true)]
	public Result Shape(string text, GfxPaint paint) =>
		Shape(text, 0, 0, paint.GetLegacyFont());

	/// <summary>Shapes the specified text using the properties from the paint.</summary>
	/// <param name="text">The text to shape.</param>
	/// <param name="xOffset">The x-offset to use when creating the shaping result.</param>
	/// <param name="yOffset">The y-offset to use when creating the shaping result.</param>
	/// <param name="paint">The paint to use.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	[Obsolete("Use Shape(string text, float xOffset, float yOffset, GfxFont font) instead.", error: true)]
	public Result Shape(string text, float xOffset, float yOffset, GfxPaint paint)
	{
		if (string.IsNullOrEmpty(text))
		{
			return new Result();
		}

		using var buffer = new Buffer();

		switch (paint.GetLegacyTextEncoding())
		{
			case GfxTextEncoding.Utf8:
				buffer.AddUtf8(text);
				break;
			case GfxTextEncoding.Utf16:
				buffer.AddUtf16(text);
				break;
			case GfxTextEncoding.Utf32:
				buffer.AddUtf32(text);
				break;
			default:
				throw new NotSupportedException("TextEncoding of type GlyphId is not supported.");
		}

		buffer.GuessSegmentProperties();

		return Shape(buffer, xOffset, yOffset, paint);
	}

	/// <summary>Shapes the specified text using the font.</summary>
	/// <param name="text">The text to shape.</param>
	/// <param name="font">The font to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	public Result Shape(string text, GfxFont font) =>
		Shape(text, 0, 0, font);

	/// <summary>Shapes the specified text using the font, with the specified offset.</summary>
	/// <param name="text">The text to shape.</param>
	/// <param name="xOffset">The x-offset to apply to the glyph positions.</param>
	/// <param name="yOffset">The y-offset to apply to the glyph positions.</param>
	/// <param name="font">The font to use for shaping.</param>
	/// <returns>Returns the results of the shaping operation.</returns>
	/// <remarks />
	public Result Shape(string text, float xOffset, float yOffset, GfxFont font)
	{
		if (string.IsNullOrEmpty(text))
		{
			return new Result();
		}

		using var buffer = new Buffer();
		buffer.AddUtf8(text);

		buffer.GuessSegmentProperties();

		return Shape(buffer, xOffset, yOffset, font);
	}

	/// <summary>Represents the result of a shaping operation.</summary>
	/// <remarks />
	public class Result
	{
		/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper.Result" /> instance using empty values.</summary>
		/// <remarks />
		public Result()
		{
			Codepoints = new uint[0];
			Clusters = new uint[0];
			Points = new GfxPoint[0];
			Width = 0f;
		}

		/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper.Result" /> instance using the specified values.</summary>
		/// <param name="codepoints">The glyph Unicode code points.</param>
		/// <param name="clusters">The glyph clusters.</param>
		/// <param name="points">The glyph positions.</param>
		/// <remarks />
		public Result(uint[] codepoints, uint[] clusters, GfxPoint[] points)
		{
			Codepoints = codepoints;
			Clusters = clusters;
			Points = points;
			Width = 0;
		}

		/// <summary>Creates a new <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.GfxShaper.Result" /> instance using the specified values.</summary>
		/// <param name="codepoints">The glyph Unicode code points.</param>
		/// <param name="clusters">The glyph clusters.</param>
		/// <param name="points">The glyph positions.</param>
		/// <param name="width">The total width of the shaped text.</param>
		/// <remarks />
		public Result(uint[] codepoints, uint[] clusters, GfxPoint[] points, float width)
		{
			Codepoints = codepoints;
			Clusters = clusters;
			Points = points;
			Width = width;
		}

		/// <summary>Gets the glyph Unicode code points.</summary>
		/// <value>An array of Unicode code points.</value>
		/// <remarks />
		public uint[] Codepoints { get; }

		/// <summary>Gets the glyph clusters.</summary>
		/// <value>An array of glyph cluster indices.</value>
		/// <remarks />
		public uint[] Clusters { get; }

		/// <summary>Gets the glyph positions.</summary>
		/// <value>An array of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> values representing the glyph positions.</value>
		/// <remarks />
		public GfxPoint[] Points { get; }

		/// <summary>Gets the total width of the shaped text.</summary>
		/// <value>The width of the shaped text in pixels.</value>
		/// <remarks />
		public float Width { get; }
	}
}
