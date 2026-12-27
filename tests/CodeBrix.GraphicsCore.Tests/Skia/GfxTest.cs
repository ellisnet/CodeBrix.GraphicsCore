using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public abstract class GfxTest : BaseTest
{
	protected const float EPSILON = 0.0001f;
	protected const int PRECISION = 4;

	private static readonly Random random = new Random();

	private static int nextPtr = 1000;

	protected GfxTest()
	{
	}

	protected GfxTest(ITestOutputHelper output)
		: base(output)
	{
	}

	protected static IntPtr GetNextPtr() =>
		(IntPtr)Interlocked.Increment(ref nextPtr);

	protected static Stream CreateTestStream(int length = 1024)
	{
		var bytes = new byte[length];
		random.NextBytes(bytes);
		return new MemoryStream(bytes);
	}

	protected static byte[] CreateTestData(int length = 1024)
	{
		var bytes = new byte[length];
		random.NextBytes(bytes);
		return bytes;
	}

	protected static GfxStreamAsset CreateTestGfxStream(int length = 1024)
	{
		var bytes = new byte[length];
		random.NextBytes(bytes);
		return new GfxMemoryStream(bytes);
	}

	protected static void SaveSurface(GfxSurface surface, string filename = "output.png")
	{
		using var image = surface.Snapshot();
		SaveImage(image, filename);
	}

	protected static void SaveBitmap(GfxBitmap bmp, string filename = "output.png")
	{
		using var image = GfxImage.FromBitmap(bmp);
		SaveImage(image, filename);
	}

	protected static void SaveImage(GfxImage img, string filename = "output.png")
	{
		using var bitmap = new GfxBitmap(img.Width, img.Height);
		using var canvas = new GfxCanvas(bitmap);

		canvas.Clear(GfxColors.Transparent);
		canvas.DrawImage(img, 0, 0, GfxSamplingOptions.Default);
		canvas.Flush();

		using var stream = File.OpenWrite(Path.Combine(PathToImages, filename));
		using var image = GfxImage.FromBitmap(bitmap);
		using var data = image.Encode();

		data.SaveTo(stream);
	}

	protected void WriteOutput(GfxSurface surface, string message = null)
	{
		using var image = surface.Snapshot();
		WriteOutput(image, message);
	}

	protected void WriteOutput(GfxBitmap bmp, string message = null)
	{
		using var image = GfxImage.FromBitmap(bmp);
		WriteOutput(image, message);
	}

	protected void WriteOutput(GfxImage img, string message = null)
	{
		using var surface = GfxSurface.Create(new GfxImageInfo(img.Width, img.Height));
		var canvas = surface.Canvas;

		canvas.Clear(GfxColors.Transparent);
		canvas.DrawImage(img, 0, 0, GfxSamplingOptions.Default);
		canvas.Flush();

		using var snap = surface.Snapshot();
		using var data = snap.Encode();

		var base64 = Convert.ToBase64String(data.ToArray());

		WriteOutput("--------------------------------------------------");
		if (!string.IsNullOrEmpty(message))
			WriteOutput(message);
		WriteOutput($"Size: [{img.Width}, {img.Height}]");
		WriteOutput("Base 64 Image: (decode using https://base64-to-image.com/)");
		WriteOutput(base64);
		WriteOutput("--------------------------------------------------");
	}

	protected static GfxBitmap CreateTestBitmap(byte alpha = 255)
	{
		var bmp = new GfxBitmap(40, 40);
		bmp.Erase(GfxColors.Transparent);

		using (var canvas = new GfxCanvas(bmp))
		{
			DrawTestBitmap(canvas, 40, 40, alpha);
		}

		return bmp;
	}

	protected static GfxPicture CreateTestPicture(byte alpha = 255)
	{
		using var recorder = new GfxPictureRecorder();
		using var canvas = recorder.BeginRecording(GfxRect.Create(0, 0, 40, 40));

		DrawTestBitmap(canvas, 40, 40, alpha);

		return recorder.EndRecording();
	}

	protected static void DrawTestBitmap(GfxCanvas canvas, int width, int height, byte alpha = 255)
	{
		using var paint = new GfxPaint();

		var x = width / 2;
		var y = height / 2;

		canvas.Clear(GfxColors.Transparent);

		paint.Color = GfxColors.Red.WithAlpha(alpha);
		canvas.DrawRect(GfxRect.Create(0, 0, x, y), paint);

		paint.Color = GfxColors.Green.WithAlpha(alpha);
		canvas.DrawRect(GfxRect.Create(x, 0, x, y), paint);

		paint.Color = GfxColors.Blue.WithAlpha(alpha);
		canvas.DrawRect(GfxRect.Create(0, y, x, y), paint);

		paint.Color = GfxColors.Yellow.WithAlpha(alpha);
		canvas.DrawRect(GfxRect.Create(x, y, x, y), paint);
	}

	protected static void ValidateTestBitmap(GfxBitmap bmp, byte alpha = 255)
	{
		bmp.Should().NotBeNull();
		bmp.Width.Should().Be(40);
		bmp.Height.Should().Be(40);

		bmp.GetPixel(10, 10).Should().Be(GfxColors.Red.WithAlpha(alpha));
		bmp.GetPixel(30, 10).Should().Be(GfxColors.Green.WithAlpha(alpha));
		bmp.GetPixel(10, 30).Should().Be(GfxColors.Blue.WithAlpha(alpha));
		bmp.GetPixel(30, 30).Should().Be(GfxColors.Yellow.WithAlpha(alpha));
	}

	protected static void ValidateTestPixmap(GfxPixmap pix, byte alpha = 255)
	{
		pix.Should().NotBeNull();
		pix.Width.Should().Be(40);
		pix.Height.Should().Be(40);

		pix.GetPixelColor(10, 10).Should().Be(GfxColors.Red.WithAlpha(alpha));
		pix.GetPixelColor(30, 10).Should().Be(GfxColors.Green.WithAlpha(alpha));
		pix.GetPixelColor(10, 30).Should().Be(GfxColors.Blue.WithAlpha(alpha));
		pix.GetPixelColor(30, 30).Should().Be(GfxColors.Yellow.WithAlpha(alpha));
	}

	protected static void AssertSimilar(ReadOnlySpan<float> expected, ReadOnlySpan<float> actual, int precision = PRECISION)
	{
		var eTrimmed = expected.ToArray()
			.Select(v => Math.Round(v, precision))
			.ToArray();

		var aTrimmed = actual.ToArray()
			.Select(v => Math.Round(v, precision))
			.ToArray();

		aTrimmed.Should().Equal(eTrimmed);
	}

	protected static void AssertSimilarColor(GfxColor expected, GfxColor actual, int tolerance = 1)
	{
		(Math.Abs(expected.Alpha - actual.Alpha) <= tolerance).Should().BeTrue($"Alpha differs: expected {expected.Alpha}, actual {actual.Alpha} (tolerance {tolerance})");
		(Math.Abs(expected.Red - actual.Red) <= tolerance).Should().BeTrue($"Red differs: expected {expected.Red}, actual {actual.Red} (tolerance {tolerance})");
		(Math.Abs(expected.Green - actual.Green) <= tolerance).Should().BeTrue($"Green differs: expected {expected.Green}, actual {actual.Green} (tolerance {tolerance})");
		(Math.Abs(expected.Blue - actual.Blue) <= tolerance).Should().BeTrue($"Blue differs: expected {expected.Blue}, actual {actual.Blue} (tolerance {tolerance})");
	}

	public static IEnumerable<object[]> GetAllColorTypes()
	{
		foreach (GfxColorType ct in Enum.GetValues(typeof(GfxColorType)))
			yield return new object[] { ct };
	}
}
