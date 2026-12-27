using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: SkiaSharp.HarfBuzz.Tests;

public class GfxShaperTests : GfxTest
{
	[Fact]
	public void draw_shaped_text_extension_method_draws()
	{
		using (var bitmap = new GfxBitmap(new GfxImageInfo(512, 512)))
		using (var canvas = new GfxCanvas(bitmap))
		using (var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf")))
		using (var shaper = new GfxShaper(tf))
		using (var paint = new GfxPaint { IsAntialias = true })
		using (var font = new GfxFont { Size = 64, Typeface = tf })
		{
			canvas.Clear(GfxColors.White);

			canvas.DrawShapedText(shaper, "متن", 100, 200, GfxTextAlign.Left, font, paint);

			canvas.Flush();

			bitmap.GetPixel(110, 210).Should().Be(GfxColors.Black);
			bitmap.GetPixel(127, 196).Should().Be(GfxColors.Black);
			bitmap.GetPixel(142, 197).Should().Be(GfxColors.Black);
			bitmap.GetPixel(155, 195).Should().Be(GfxColors.Black);
			bitmap.GetPixel(131, 181).Should().Be(GfxColors.Black);
			bitmap.GetPixel(155, 190).Should().Be(GfxColors.White);
			bitmap.GetPixel(110, 200).Should().Be(GfxColors.White);
		}
	}

	[Fact]
	public void correctly_shapes_arabic_script_at_an_offset()
	{
		//Arrange
		var clusters = new uint[] { 4, 2, 0 };
		var codepoints = new uint[] { 629, 668, 891 };
		//Act
		var points = new GfxPoint[] { new GfxPoint(100, 200), new GfxPoint(128.375f, 200), new GfxPoint(142.125f, 200) };

		//Assert
		using (var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf")))
		using (var shaper = new GfxShaper(tf))
		using (var font = new GfxFont { Size = 64, Typeface = tf })
		{
			var result = shaper.Shape("متن", 100, 200, font);

			result.Clusters.Should().Equal(clusters);
			result.Codepoints.Should().Equal(codepoints);
			result.Points.Should().Equal(points);
		}
	}

	[Fact]
	public void correctly_shapes_arabic_script()
	{
		//Arrange
		var clusters = new uint[] { 4, 2, 0 };
		var codepoints = new uint[] { 629, 668, 891 };
		//Act
		var points = new GfxPoint[] { new GfxPoint(0, 0), new GfxPoint(28.375f, 0), new GfxPoint(42.125f, 0) };

		//Assert
		using (var tf = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf")))
		using (var shaper = new GfxShaper(tf))
		using (var font = new GfxFont { Size = 64, Typeface = tf })
		{
			var result = shaper.Shape("متن", font);

			result.Clusters.Should().Equal(clusters);
			result.Codepoints.Should().Equal(codepoints);
			result.Points.Should().Equal(points);
		}
	}

	[Fact]
	public void can_create_face_shaper_from_typeface()
	{
		//Arrange
		var skiaTypeface = GfxTypeface.FromFile(Path.Combine(PathToFonts, "content-font.ttf"));

		var clusters = new uint[] { 4, 2, 0 };
		//Act
		var codepoints = new uint[] { 629, 668, 891 };

		//Act + Assert
		using (var face = new Face(GetFaceBlob, () => skiaTypeface.Dispose()))
		using (var font = new Font(face))
		using (var buffer = new CodeBrix.GraphicsCore.HarfBuzz.Buffer())
		{
			buffer.AddUtf8("متن");
			buffer.GuessSegmentProperties();

			font.Shape(buffer);

			buffer.GlyphInfos.Select(i => i.Cluster).Should().Equal(clusters);
			buffer.GlyphInfos.Select(i => i.Codepoint).Should().Equal(codepoints);
		}

		Blob GetFaceBlob(Face face, Tag tag)
		{
			var size = skiaTypeface.GetTableSize(tag);
			var data = Marshal.AllocCoTaskMem(size);
			skiaTypeface.TryGetTableData(tag, 0, size, data);
			return new Blob(data, size, MemoryMode.Writeable, () => Marshal.FreeCoTaskMem(data));
		}
	}

	private static void AssertTextAlign(GfxBitmap bitmap, int x, int y)
	{
		// [S]kia[S]har[p]

		bitmap.GetPixel(x + 6, y + 66).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 28, y + 87).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 28, y + 66).Should().Be(GfxColors.White);
		bitmap.GetPixel(x + 6, y + 87).Should().Be(GfxColors.White);

		bitmap.GetPixel(x + 120, y + 66).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 142, y + 87).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 142, y + 66).Should().Be(GfxColors.White);
		bitmap.GetPixel(x + 120, y + 87).Should().Be(GfxColors.White);

		bitmap.GetPixel(x + 246, y + 70).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 246, y + 113).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 271, y + 83).Should().Be(GfxColors.Black);
		bitmap.GetPixel(x + 258, y + 83).Should().Be(GfxColors.White);
		bitmap.GetPixel(x + 258, y + 113).Should().Be(GfxColors.White);
	}

	[Fact]
	public void to_harf_buzz_blob_disposes_non_memory_backed_stream()
	{
		//Arrange
		// A non-memory-backed GfxStreamAsset takes the copy-into-native path in
		// ToHarfBuzzBlob. The blob owns the copied buffer and, having consumed the
		// stream, must also dispose the asset when it is released — otherwise the
		// asset's native handle leaks until finalization.
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "content-font.ttf"));

		//Act
		var asset = new GfxManagedStream(new MemoryStream(bytes), true);

		//Assert
		// Confirm the non-memory-backed branch is exercised.
		asset.GetMemoryBase().Should().Be(IntPtr.Zero);

		using (var blob = asset.ToHarfBuzzBlob())
		{
			// The blob has taken ownership of the consumed asset but has not
			// released it yet, so it must still be alive.
			asset.IsDisposed.Should().BeFalse();
		}

		// Releasing the blob must dispose the owned asset.
		asset.IsDisposed.Should().BeTrue();
	}
}
