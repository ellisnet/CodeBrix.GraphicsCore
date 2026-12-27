using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxCanvasTests : GfxTest
{

	[Fact]
	public void raster_canvas_references_same_surface()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;

		//Act
		var canvasSurface = canvas.Surface;
		//Assert
		canvasSurface.Should().NotBeNull();
		canvasSurface.Should().BeSameAs(surface);
	}

	[Fact]
	public void surface_the_application_has_gains_no_reference()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(16, 16));
		var references = surface.GetReferenceCount();

		//Act
		_ = surface.Canvas.Surface;
		_ = surface.Canvas.Surface;

		//Assert
		surface.GetReferenceCount().Should().Be(references);
		surface.OwnsHandle.Should().BeTrue();
		surface.IsDisposed.Should().BeFalse();
	}

	[Fact]
	public void canvas_without_a_surface_has_none()
	{
		//Arrange
		using var recorder = new GfxPictureRecorder();

		//Act
		var canvas = recorder.BeginRecording(GfxRect.Create(16, 16));

		//Assert
		canvas.Surface.Should().BeNull();
	}

	[Fact]
	public void surface_only_native_code_has_lives_as_long_as_the_object_for_it()
	{
		//Arrange
		var native = CreateNativeSurface();
		using var canvas = GfxCanvas.GetObject(SkiaApi.sk_surface_get_canvas(native), owns: false, unrefExisting: false);

		//Act
		using var surface = canvas.Surface;
		var references = surface.GetReferenceCount();
		var again = canvas.Surface;

		//Assert
		surface.OwnsHandle.Should().BeTrue();
		references.Should().Be(2);
		again.Should().BeSameAs(surface);
		surface.GetReferenceCount().Should().Be(2);

		SkiaApi.sk_surface_unref(native);
		surface.GetReferenceCount().Should().Be(1);
		using var snapshot = surface.Snapshot();
		snapshot.Width.Should().Be(16);
	}

	[Fact]
	public void new_surface_never_gets_the_object_of_a_freed_surface()
	{
		//Arrange
		var given = new List<GfxSurface>();
		var wrong = 0;

		//Act
		for (var i = 0; i < 50 && wrong == 0; i++)
		{
			var native = CreateNativeSurface();
			using (var canvas = GfxCanvas.GetObject(SkiaApi.sk_surface_get_canvas(native), owns: false, unrefExisting: false))
				given.Add(canvas.Surface);
			SkiaApi.sk_surface_unref(native);

			// Without a reference of the object's own, the native surface is gone here and its address free.
			var next = GfxSurface.Create(new GfxImageInfo(16, 16));
			if (given.Any(surface => ReferenceEquals(surface, next)))
				wrong++;
			else
				next.Dispose();
		}

		//Assert
		wrong.Should().Be(0);
		given.ForEach(surface => surface.Dispose());
	}

	[Fact]
	public void object_for_the_surface_of_a_raster_canvas_is_released_by_its_finalizer()
	{
		//Arrange
		SkipOnMono();
		var native = CreateNativeSurface();

		//Act
		var whileTheObjectIsThere = DropTheSurfaceOfTheCanvas(native);
		CollectGarbage();

		//Assert
		whileTheObjectIsThere.Should().Be(2);
		native.GetReferenceCount(true).Should().Be(1);
		SkiaApi.sk_surface_unref(native);
	}

	// Not inlined, so that no register or stack slot of the test keeps the object alive.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int DropTheSurfaceOfTheCanvas(IntPtr native)
	{
		using var canvas = GfxCanvas.GetObject(SkiaApi.sk_surface_get_canvas(native), owns: false, unrefExisting: false);
		var surface = canvas.Surface;
		var references = surface.GetReferenceCount();
		GC.KeepAlive(surface);
		return references;
	}

	private static unsafe IntPtr CreateNativeSurface()
	{
		var info = new GfxImageInfo(16, 16);
		var native = GfxImageInfoNative.FromManaged(ref info);
		return SkiaApi.sk_surface_new_raster(&native, IntPtr.Zero, IntPtr.Zero);
	}

	[Theory]
	[InlineData(GfxTextAlign.Left)]
	//[InlineData(GfxTextAlign.Center)]
	//[InlineData(GfxTextAlign.Right)]
	public void draw_text_blob_is_the_same_as_draw_text(GfxTextAlign align)
	{
		//Arrange
		var info = new GfxImageInfo(300, 300);
		var text = "SkiaSharp";

		byte[] textPixels;
		using (var bmp = new GfxBitmap(info))
		using (var canvas = new GfxCanvas(bmp))
		using (var paint = new GfxPaint())
		using (var font = new GfxFont())
		{
			font.Size = 50;

			canvas.Clear(GfxColors.White);
			canvas.DrawText(text, 150, 175, align, font, paint);

			textPixels = bmp.Bytes;
		}

		byte[] glyphsPixels;
		//Act
		using (var bmp = new GfxBitmap(info))
		using (var canvas = new GfxCanvas(bmp))
		using (var paint = new GfxPaint())
		using (var font = new GfxFont())
		{
			ushort[] glyphs;
			using (var glyphsp = new GfxFont())
				glyphs = glyphsp.GetGlyphs(text);

			font.Size = 50;

			canvas.Clear(GfxColors.White);
			using (var builder = new GfxTextBlobBuilder())
			{
				var run = builder.AllocateRun(font, glyphs.Length, 0, 0);
				run.SetGlyphs(glyphs);
				canvas.DrawText(builder.Build(), 150, 175, paint);
			}

			glyphsPixels = bmp.Bytes;
		}

		//Assert
		glyphsPixels.Should().Equal(textPixels);
	}

	[Fact]
	public void can_draw_round_rect_difference()
	{
		//Arrange
		using var outer = new GfxRoundRect(GfxRect.Create(50, 50, 200, 200), 20);
		using var inner = new GfxRoundRect(GfxRect.Create(100, 100, 100, 100), 20);

		using var paint = new GfxPaint();

		GfxColor[] diff;
		using (var bmp = new GfxBitmap(new GfxImageInfo(300, 300)))
		using (var canvas = new GfxCanvas(bmp))
		{
			canvas.Clear(GfxColors.Transparent);
			canvas.DrawRoundRectDifference(outer, inner, paint);

			diff = bmp.Pixels;
		}

		GfxColor[] paths;
		//Act
		using (var bmp = new GfxBitmap(new GfxImageInfo(300, 300)))
		using (var canvas = new GfxCanvas(bmp))
		{
			canvas.Clear(GfxColors.Transparent);

			using var pathBuilder = new GfxPathBuilder();
			pathBuilder.AddRoundRect(outer);
			pathBuilder.AddRoundRect(inner);
			pathBuilder.FillType = GfxPathFillType.EvenOdd;
			using var path = pathBuilder.Detach();

			canvas.DrawPath(path, paint);

			paths = bmp.Pixels;
		}

		//Assert
		diff.Should().Equal(paths);
	}

	[Fact]
	public void draw_atlas_throws_on_mismatching_args()
	{
		//Arrange
		using var bmp = new GfxBitmap(new GfxImageInfo(300, 300));
		using var img = GfxImage.FromBitmap(bmp);
		using var canvas = new GfxCanvas(bmp);

		using var paint = new GfxPaint();
		var sprites = new[] { GfxRect.Empty, GfxRect.Empty };
		//Act
		var transforms = new[] { GfxRotationScaleMatrix.Empty };

		//Assert
		#pragma warning disable CS0618 // exercises the DrawAtlas overload without sampling options on purpose
		FluentActions.Invoking(() => canvas.DrawAtlas(img, sprites, transforms, paint)).Should().ThrowExactly<ArgumentException>().WithParameterName("transforms");
		#pragma warning restore CS0618
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_draw_text()
	{
		using (var bmp = new GfxBitmap(new GfxImageInfo(300, 300)))
		using (var canvas = new GfxCanvas(bmp))
		using (var paint = new GfxPaint())
		using (var font = new GfxFont())
		{
			canvas.DrawText("text", 150, 175, GfxTextAlign.Left, font, paint);
		}
	}

	[Fact]
	public void can_draw_empty_text()
	{
		using (var bmp = new GfxBitmap(new GfxImageInfo(300, 300)))
		using (var canvas = new GfxCanvas(bmp))
		using (var paint = new GfxPaint())
		using (var font = new GfxFont())
		{
			canvas.DrawText("", 150, 175, GfxTextAlign.Left, font, paint);
		}
	}

	[Fact]
	public void canvas_can_clip_round_rect()
	{
		using (var canvas = new GfxNWayCanvas(100, 100))
		{
			canvas.ClipRoundRect(new GfxRoundRect(new GfxRect(10, 10, 50, 50), 5, 5));
		}
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void canvas_can_draw_round_rect()
	{
		using (var canvas = new GfxNWayCanvas(100, 100))
		using (var paint = new GfxPaint())
		{
			canvas.DrawRoundRect(new GfxRoundRect(new GfxRect(10, 10, 50, 50), 5, 5), paint);
		}
	}

	[Fact]
	public void n_way_canvas_can_be_constructed()
	{
		using (var canvas = new GfxNWayCanvas(100, 100))
		{
			canvas.Should().NotBeNull();
		}
	}

	[Fact]
	public void n_way_canvas_draws_to_multiple_canvases()
	{
		using (var firstBitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var first = new GfxCanvas(firstBitmap))
		using (var secondBitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var second = new GfxCanvas(secondBitmap))
		{
			first.Clear(GfxColors.Red);
			second.Clear(GfxColors.Green);

			using (var canvas = new GfxNWayCanvas(100, 100))
			{
				canvas.AddCanvas(first);
				canvas.AddCanvas(second);

				canvas.Clear(GfxColors.Blue);

				firstBitmap.GetPixel(0, 0).Should().Be(GfxColors.Blue);
				secondBitmap.GetPixel(0, 0).Should().Be(GfxColors.Blue);

				canvas.Clear(GfxColors.Orange);
			}

			firstBitmap.GetPixel(0, 0).Should().Be(GfxColors.Orange);
			secondBitmap.GetPixel(0, 0).Should().Be(GfxColors.Orange);
		}
	}

	[Fact]
	public void overdraw_canvas_draws_properly()
	{
		using (var bitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var canvas = new GfxCanvas(bitmap))
		using (var overdraw = new GfxOverdrawCanvas(canvas))
		{
			bitmap.Erase(GfxColors.Transparent);

			overdraw.DrawRect(GfxRect.Create(10, 10, 30, 30), new GfxPaint());
			overdraw.DrawRect(GfxRect.Create(20, 20, 30, 30), new GfxPaint());

			((int)bitmap.GetPixel(5, 5).Alpha).Should().Be(0);
			((int)bitmap.GetPixel(15, 15).Alpha).Should().Be(1);
			((int)bitmap.GetPixel(25, 25).Alpha).Should().Be(2);
			((int)bitmap.GetPixel(45, 45).Alpha).Should().Be(1);
		}
	}

	[Fact]
	public void draw_atlas_supports_transforms()
	{
		//Arrange
		var target = new GfxRect(50, 50, 80, 90);
		var rec = new[]
		{
			(Scale: 1, Degrees:   0, TX:  10, TY: 10), // just translate
			(Scale: 2, Degrees:   0, TX: 110, TY: 10), // scale + translate
			(Scale: 1, Degrees:  30, TX: 210, TY: 10), // rotate + translate
			(Scale: 2, Degrees: -30, TX: 310, TY: 30), // scale + rotate + translate
		};

		var N = rec.Length;
		var xform = new GfxRotationScaleMatrix[N];
		var tex = new GfxRect[N];
		var colors = new GfxColor[N];

		for (var i = 0; i < N; ++i)
		{
			xform[i] = Apply(rec[i]);
			tex[i] = target;
			colors[i] = 0x80FF0000 + (uint)(i * 40 * 256);
		}

		using var atlas = CreateAtlas(target);

		using var bitmap = new GfxBitmap(new GfxImageInfo(640, 480));
		using var canvas = new GfxCanvas(bitmap);

		using var paint = new GfxPaint
		{
			IsAntialias = true
		};

		canvas.Clear(GfxColors.White);
		#pragma warning disable CS0618 // exercises the DrawAtlas overloads without sampling options on purpose
		canvas.DrawAtlas(atlas, tex, xform, paint);
		canvas.Translate(0, 100);
		//Act
		canvas.DrawAtlas(atlas, tex, xform, colors, GfxBlendMode.SrcIn, paint);
		#pragma warning restore CS0618

		//Act + Assert
		bitmap.GetPixel(32, 41).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(156, 77).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(201, 45).Should().Be(GfxColors.Blue);
		bitmap.GetPixel(374, 80).Should().Be(GfxColors.Blue);

		bitmap.GetPixel(32, 141).Should().Be((GfxColor)0xFF7F7FFF);
		bitmap.GetPixel(156, 177).Should().Be((GfxColor)0xFF7F7FFF);
		bitmap.GetPixel(201, 145).Should().Be((GfxColor)0xFF7F7FFF);
		bitmap.GetPixel(374, 180).Should().Be((GfxColor)0xFF7F7FFF);

		static GfxRotationScaleMatrix Apply((float Scale, float Degrees, float TX, float TY) rec)
		{
			var rad = GfxMatrix.DegreesToRadians * rec.Degrees;
			return new GfxRotationScaleMatrix(
				rec.Scale * (float)Math.Cos(rad),
				rec.Scale * (float)Math.Sin(rad),
				rec.TX,
				rec.TY);
		}

		static GfxImage CreateAtlas(GfxRect target)
		{
			var info = new GfxImageInfo(100, 100);

			using var surface = GfxSurface.Create(info);
			using var canvas = surface.Canvas;

			// draw red everywhere, but we don't expect to see it in the draw, testing the notion
			// that drawAtlas draws a subset-region of the atlas.
			canvas.Clear(GfxColors.Red);

			using var paint = new GfxPaint
			{
				BlendMode = GfxBlendMode.Clear
			};

			// zero out a place (with a 1-pixel border) to land our drawing.
			var r = target;
			r.Inflate(1, 1);
			canvas.DrawRect(r, paint);

			paint.BlendMode = GfxBlendMode.SrcOver;
			paint.Color = GfxColors.Blue;
			paint.IsAntialias = true;
			canvas.DrawOval(target, paint);

			return surface.Snapshot();
		}
	}

	[Fact]
	public void total_matrix_is_correct()
	{
		using (var bitmap = new GfxBitmap(new GfxImageInfo(100, 100)))
		using (var canvas = new GfxCanvas(bitmap))
		{
			canvas.Translate(10, 20);
			canvas.TotalMatrix.Should().Be(GfxMatrix.CreateTranslation(10, 20));
			canvas.TotalMatrix44.Should().Be(GfxMatrix44.CreateTranslation(10, 20, 0));

			canvas.Translate(10, 20);
			canvas.TotalMatrix.Should().Be(GfxMatrix.CreateTranslation(20, 40));
			canvas.TotalMatrix44.Should().Be(GfxMatrix44.CreateTranslation(20, 40, 0));
		}
	}

	[Fact]
	public void svg_canvas_saves_file()
	{
		//Arrange
		var stream = new MemoryStream();

		using (var svg = GfxSvgCanvas.Create(GfxRect.Create(100, 100), stream))
		{
			var paint = new GfxPaint
			{
				Color = GfxColors.Red,
				Style = GfxPaintStyle.Fill
			};
			svg.DrawRect(GfxRect.Create(10, 10, 80, 80), paint);
		}

		//Act
		stream.Position = 0;

		//Assert
		using (var reader = new StreamReader(stream))
		{
			var xml = reader.ReadToEnd();
			var xdoc = XDocument.Parse(xml);

			var svg = xdoc.Root;
			var ns = svg.Name.Namespace;

			svg.Name.Should().Be(ns + "svg");
			(svg.Attribute("width")?.Value).Should().Be("100");
			(svg.Attribute("height")?.Value).Should().Be("100");

			var rect = svg.Element(ns + "rect");
			rect.Name.Should().Be(ns + "rect");
			(rect.Attribute("fill")?.Value).Should().Be("red");
			(rect.Attribute("stroke")?.Value).Should().BeNull();
			(rect.Attribute("x")?.Value).Should().Be("10");
			(rect.Attribute("y")?.Value).Should().Be("10");
			(rect.Attribute("width")?.Value).Should().Be("80");
			(rect.Attribute("height")?.Value).Should().Be("80");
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

	[Theory]
	[InlineData(0xFFFF0000, 0xFFFF0000)]
	[InlineData(0xFFFF0000, 0xFF00FF00)]
	[InlineData(0xAAFF0000, 0xFF00FF00)]
	[InlineData(0xFFFF0000, 0xAA00FF00)]
	[InlineData(0xAAFF0000, 0xAA00FF00)]
	public void draw_point_replaces_color(uint initial, uint color)
	{
		//Arrange
		using var bmp = new GfxBitmap(new GfxImageInfo(1, 1));
		using var canvas = new GfxCanvas(bmp);

		//Act
		canvas.Clear(initial);
		//Act + Assert
		bmp.GetPixel(0, 0).Should().Be((GfxColor)initial);

		canvas.DrawPoint(0, 0, color);
		bmp.GetPixel(0, 0).Should().Be((GfxColor)color);
	}

	[Fact]
	public void save_layer_rec_with_paint_is_correct()
	{
		//Arrange
		using var bmp = new GfxBitmap(100, 100);
		using var canvas = new GfxCanvas(bmp);
		canvas.Clear(GfxColors.Green);

		var rec = new GfxCanvasSaveLayerRec
		{
			Paint = new GfxPaint
			{
				BlendMode = GfxBlendMode.Plus
			},
			Flags = GfxCanvasSaveLayerRecFlags.InitializeWithPrevious
		};
		canvas.SaveLayer(rec);

		using var paint = new GfxPaint
		{
			BlendMode = GfxBlendMode.Clear
		};
		canvas.DrawCircle(50, 50, 40, paint);

		//Act
		canvas.Restore();

		//Assert
		bmp.GetPixel(50, 50).Should().Be(GfxColors.Green);
		bmp.GetPixel(15, 50).Should().Be(GfxColors.Green);
		bmp.GetPixel(15, 15).Should().Be((GfxColor)0xFF00FF00);
	}

	[Fact]
	public void save_layer_rec_with_image_filter_is_correct()
	{
		//Arrange
		using var bmp = new GfxBitmap(80, 80);
		using var canvas = new GfxCanvas(bmp);
		canvas.Clear(GfxColors.White);

		canvas.DrawCircle(10, 10, 10, new GfxPaint { Color = GfxColors.Red });

		var rec = new GfxCanvasSaveLayerRec
		{
			Backdrop = GfxImageFilter.CreateMatrix(GfxMatrix.CreateScale(4, 4), GfxSamplingOptions.Default),
		};
		canvas.SaveLayer(rec);

		canvas.DrawCircle(40, 40, 10, new GfxPaint { Color = GfxColors.Green });

		//Act
		canvas.Restore();

		//Assert
		bmp.GetPixel(25, 40).Should().Be(GfxColors.Red);
		bmp.GetPixel(40, 25).Should().Be(GfxColors.Red);
		bmp.GetPixel(40, 40).Should().Be(GfxColors.Green);
	}
}
