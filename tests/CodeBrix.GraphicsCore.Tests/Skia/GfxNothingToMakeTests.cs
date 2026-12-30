using System;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// What the library answers when there is nothing to make or to draw: null where the documentation says so, and no
/// exception. The Android library runs these tests too, because SkiaSharp throws in some of the cases.
/// </summary>
public sealed class GfxNothingToMakeTests : GfxTest
{
	private const GfxShaderTileMode Repeat = GfxShaderTileMode.Repeat;
	private static readonly GfxRect Tile = new GfxRect(0, 0, 4, 4);
	private static readonly GfxMatrix Good = GfxMatrix.CreateScale(2, 2);

	public static readonly TheoryData<float> BadScales = new TheoryData<float>(0, float.NaN);

	[Theory]
	[MemberData(nameof(BadScales))]
	public void a_picture_shader_with_a_matrix_that_cannot_be_inverted_is_null(float scale)
	{
		//Arrange
		using var picture = RedPicture();
		var bad = GfxMatrix.CreateScale(scale, 1);

		//Act + Assert
		Answer(picture.ToShader(Repeat, Repeat, bad, Tile)).Should().BeFalse();
		Answer(GfxShader.CreatePicture(picture, Repeat, Repeat, bad, Tile)).Should().BeFalse();
		Answer(GfxShader.CreatePicture(picture, Repeat, Repeat, GfxFilterMode.Linear, bad, Tile)).Should().BeFalse();
		Answer(GfxShader.CreatePicture(picture, Repeat, Repeat, Good, Tile)).Should().BeTrue();
	}

	[Theory]
	[MemberData(nameof(BadScales))]
	public void a_bitmap_shader_with_a_matrix_that_cannot_be_inverted_is_null(float scale)
	{
		//Arrange
		using var bitmap = RedBitmap();
		var bad = GfxMatrix.CreateScale(scale, 1);

		//Act + Assert
		Answer(bitmap.ToShader(Repeat, Repeat, bad)).Should().BeFalse();
		Answer(GfxShader.CreateBitmap(bitmap, Repeat, Repeat, bad)).Should().BeFalse();
		Answer(GfxShader.CreateBitmap(bitmap, Repeat, Repeat, Good)).Should().BeTrue();
	}

	[Fact]
	public void an_image_shader_with_an_impossible_cubic_resampler_is_null()
	{
		//Arrange
		using var bitmap = RedBitmap();
		using var image = GfxImage.FromBitmap(bitmap);
		var bad = new GfxSamplingOptions(new GfxCubicResampler(2, 2));

		//Act + Assert
		Answer(image.ToShader(Repeat, Repeat, bad)).Should().BeFalse();
		Answer(GfxShader.CreateImage(image, Repeat, Repeat, bad)).Should().BeFalse();
		Answer(GfxShader.CreateImage(image, Repeat, Repeat, bad, Good)).Should().BeFalse();
		Answer(GfxShader.CreateImage(image, Repeat, Repeat, new GfxSamplingOptions(GfxCubicResampler.Mitchell), Good)).Should().BeTrue();
	}

	[Fact]
	public void a_shader_of_no_picture_image_or_bitmap_throws_for_the_argument()
	{
		//Arrange
		Action[] calls =
		{
			() => GfxShader.CreatePicture(null),
			() => GfxShader.CreatePicture(null, Repeat, Repeat, Good, Tile),
			() => GfxShader.CreateImage(null),
			() => GfxShader.CreateImage(null, Repeat, Repeat, Good),
			() => GfxShader.CreateBitmap(null),
			() => GfxShader.CreateBitmap(null, Repeat, Repeat, Good),
		};

		//Act + Assert
		foreach (var call in calls) call.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("src");
	}

	[Fact]
	public void the_shader_of_an_empty_picture_tile_or_bitmap_draws_nothing()
	{
		//Arrange
		using var picture = RedPicture();
		using var recorder = new GfxPictureRecorder();
		recorder.BeginRecording(GfxRect.Empty);
		using var noSize = recorder.EndRecording();
		using var noPixels = new GfxBitmap();
		GfxShader[] shaders = { GfxShader.CreatePicture(noSize), GfxShader.CreatePicture(picture, Repeat, Repeat, GfxRect.Empty), GfxShader.CreateBitmap(noPixels) };

		//Act
		var colors = shaders.Select(shader => ColorOf(shader)).ToArray();

		//Assert
		colors.Should().Equal(GfxColor.Empty, GfxColor.Empty, GfxColor.Empty);
		foreach (var shader in shaders) shader.Dispose();
	}

	[Fact]
	public void gradients_that_cannot_be_made_are_null()
	{
		//Arrange
		GfxPoint start = new GfxPoint(0, 0), end = new GfxPoint(4, 4);
		var none = Array.Empty<GfxColor>();
		var noneF = Array.Empty<GfxColorF>();
		var colors = new[] { GfxColors.Red, GfxColors.Blue };
		var flat = GfxMatrix.CreateScale(0, 0);

		//Act
		GfxShader[] shaders =
		{
			GfxShader.CreateLinearGradient(start, end, none, Repeat),
			GfxShader.CreateLinearGradient(start, end, noneF, null, Repeat),
			GfxShader.CreateRadialGradient(start, 4, none, Repeat),
			GfxShader.CreateRadialGradient(start, 4, noneF, null, Repeat),
			GfxShader.CreateSweepGradient(start, none),
			GfxShader.CreateSweepGradient(start, noneF, null),
			GfxShader.CreateTwoPointConicalGradient(start, 1, end, 4, none, Repeat),
			GfxShader.CreateTwoPointConicalGradient(start, 1, end, 4, noneF, null, Repeat),
			GfxShader.CreateLinearGradient(start, end, colors, null, Repeat, flat),
			GfxShader.CreateRadialGradient(start, -1, colors, Repeat),
			GfxShader.CreateSweepGradient(start, colors, null, flat),
			GfxShader.CreatePerlinNoiseTurbulence(-1, -1, 1, 0),
		};

		//Assert
		shaders.Should().OnlyContain(shader => shader == null);
	}

	[Fact]
	public void drawing_no_points_no_sprites_and_no_cells_draws_nothing()
	{
		//Arrange
		using var bitmap = new GfxBitmap(new GfxImageInfo(4, 4));
		using var canvas = new GfxCanvas(bitmap);
		using var red = RedBitmap();
		using var image = GfxImage.FromBitmap(red);
		using var paint = new GfxPaint();

		//Act
		foreach (var mode in Enum.GetValues<GfxPointMode>()) canvas.DrawPoints(mode, Array.Empty<GfxPoint>(), paint);
		canvas.DrawAtlas(image, Array.Empty<GfxRect>(), Array.Empty<GfxRotationScaleMatrix>(), GfxSamplingOptions.Default, paint);
		var untouched = bitmap.GetPixel(1, 1);
		canvas.DrawImageLattice(image, Array.Empty<int>(), Array.Empty<int>(), Tile, paint);

		//Assert
		untouched.Should().Be(GfxColor.Empty);
		bitmap.GetPixel(1, 1).Should().Be(GfxColors.Red, "a lattice without lines is the whole image");
	}

	[Fact]
	public void vertices_and_dashes_of_nothing_are_null()
	{
		//Act
		using var vertices = GfxVertices.CreateCopy(GfxVertexMode.Triangles, Array.Empty<GfxPoint>(), Array.Empty<GfxColor>());
		using var dash = GfxPathEffect.CreateDash(Array.Empty<float>(), 0);

		//Assert
		vertices.Should().BeNull();
		dash.Should().BeNull();
	}

	// SkiaSharp does the same. The documentation of the methods says so.
	[Fact]
	public void text_on_a_path_follows_the_first_contour_only()
	{
		//Arrange
		using var builder = new GfxPathBuilder();
		builder.MoveTo(0, 30);
		builder.LineTo(40, 30);
		builder.MoveTo(0, 90);
		builder.LineTo(400, 90);
		using var path = builder.Detach();
		using var font = new GfxFont { Size = 20 };

		//Act
		using var outline = font.GetTextPathOnPath("HHHHHHHHHH", path);
		using var blob = GfxTextBlob.CreatePathPositioned("HHHHHHHHHH", font, path);

		//Assert
		outline.IsEmpty.Should().BeFalse();
		outline.Bounds.Bottom.Should().BeLessThan(40);
		blob.Bounds.Bottom.Should().BeLessThan(70);
	}

	[Theory]
	[InlineData(0.5f, 128)]
	[InlineData(1f, 255)]
	[InlineData(128f, 255)]
	public void the_fifth_column_of_a_color_matrix_goes_from_0_to_1(float added, int red)
	{
		//Arrange
		var matrix = new[] { 1, 0, 0, 0, added, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0 };
		using var bitmap = new GfxBitmap(new GfxImageInfo(4, 4));
		using var canvas = new GfxCanvas(bitmap);
		using var filter = GfxColorFilter.CreateColorMatrix(matrix);
		using var paint = new GfxPaint { Color = GfxColors.Black, ColorFilter = filter };

		//Act
		canvas.DrawPaint(paint);

		//Assert
		bitmap.GetPixel(1, 1).Should().Be(new GfxColor((byte)red, 0, 0));
		matrix[4] = float.NaN;
		GfxColorFilter.CreateColorMatrix(matrix).Should().BeNull();
	}

	private static bool Answer(GfxShader shader)
	{
		shader?.Dispose();
		return shader != null;
	}

	private static GfxColor ColorOf(GfxShader shader)
	{
		using var bitmap = new GfxBitmap(new GfxImageInfo(4, 4));
		using var canvas = new GfxCanvas(bitmap);
		using var paint = new GfxPaint { Shader = shader };
		canvas.DrawPaint(paint);
		return bitmap.GetPixel(1, 1);
	}

	private static GfxBitmap RedBitmap()
	{
		var bitmap = new GfxBitmap(new GfxImageInfo(4, 4));
		bitmap.Erase(GfxColors.Red);
		return bitmap;
	}

	private static GfxPicture RedPicture()
	{
		using var recorder = new GfxPictureRecorder();
		recorder.BeginRecording(Tile).Clear(GfxColors.Red);
		return recorder.EndRecording();
	}
}
