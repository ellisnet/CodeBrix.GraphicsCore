using System;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// Effects whose shaders read textures in a loop that can end early. Direct3D's shader compiler refuses such reads as
/// they are written, and one refused shader makes Skia drop the whole recording. Each effect is drawn by the GPU and by
/// the CPU, with a plain rectangle after it, and the two pictures are compared.
/// </summary>
public sealed class GfxGpuShaderLoopTests : GfxTest, IDisposable
{
	private const int Size = 96;

	private static readonly GfxImageInfo Info = new GfxImageInfo (Size, Size, GfxColorType.Rgba8888, GfxAlphaType.Premul);

	private readonly WebGpuDevice gpu;
	private readonly GfxGpuContext graphite;

	public GfxGpuShaderLoopTests ()
	{
		NativeLibraryPresence.RequireNative ();
		var created = WebGpuDevice.TryCreate (new WebGpuDeviceOptions { Label = nameof (GfxGpuShaderLoopTests) }, out gpu, out var reason);
		Assert.SkipUnless (created, "This machine has no usable adapter: " + reason);

		using var backend = new GfxWebGpuBackendContext {
			Instance = gpu.Instance.Handle,
			Device = gpu.Device.Handle,
			Queue = gpu.Queue.Handle,
		};
		graphite = GfxGpuContext.CreateWebGpu (backend);
		graphite.Should ().NotBeNull ();
	}

	public void Dispose ()
	{
		graphite?.Dispose ();
		gpu?.Dispose ();
	}

	[Theory]
	[InlineData (false, 1, false)]
	[InlineData (false, 4, false)]
	[InlineData (false, 4, true)]
	[InlineData (true, 1, false)]
	[InlineData (true, 4, false)]
	[InlineData (true, 4, true)]
	public void Perlin_noise_is_drawn (bool turbulence, int octaves, bool stitched)
	{
		//Arrange
		var tile = stitched ? new GfxSizeI (Size, Size) : GfxSizeI.Empty;
		using var shader = turbulence
			? GfxShader.CreatePerlinNoiseTurbulence (0.05f, 0.08f, octaves, 2, tile)
			: GfxShader.CreatePerlinNoiseFractalNoise (0.05f, 0.08f, octaves, 2, tile);
		using var paint = new GfxPaint { Shader = shader };

		//Act + Assert
		DrawnByTheGpuAsByTheCpu (canvas => canvas.DrawRect (new GfxRect (0, 0, Size, 64), paint));
	}

	[Theory]
	[InlineData (3, true)]
	[InlineData (3, false)]
	[InlineData (5, true)]
	[InlineData (5, false)]
	[InlineData (7, true)]
	[InlineData (9, false)]
	public void matrix_convolution_is_drawn (int size, bool convolveAlpha)
	{
		//Arrange
		var kernel = new float[size * size];
		Array.Fill (kernel, 1f);
		using var filter = GfxImageFilter.CreateMatrixConvolution (new GfxSizeI (size, size), kernel, 1f / kernel.Length, 0f,
			new GfxPointI (size / 2, size / 2), GfxShaderTileMode.Clamp, convolveAlpha, null);
		using var paint = new GfxPaint { ImageFilter = filter, Color = GfxColors.OrangeRed };

		//Act + Assert
		DrawnByTheGpuAsByTheCpu (canvas => canvas.DrawRect (new GfxRect (16, 16, 80, 56), paint));
	}

	[Fact]
	public void runtime_effect_that_leaves_its_loop_early_is_drawn ()
	{
		//Arrange
		using var effect = GfxRuntimeEffect.CreateShader (@"
			uniform int count;
			uniform shader child;
			half4 main(float2 p) {
				half4 sum = half4(0);
				for (int i = 0; i < 200; ++i) {
					if (i >= count) { break; }
					sum += child.eval(p + float2(float(i), 0));
				}
				return sum / half(count);
			}", out var errors);
		errors.Should ().BeNullOrEmpty ();
		using var bitmap = new GfxBitmap (Info);
		using (var canvas = new GfxCanvas (bitmap)) {
			canvas.Clear (GfxColors.CornflowerBlue);
			using var red = new GfxPaint { Color = GfxColors.Red };
			canvas.DrawRect (new GfxRect (30, 0, 60, Size), red);
		}
		using var image = GfxImage.FromBitmap (bitmap);
		using var child = image.ToShader (GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp);
		var uniforms = new GfxRuntimeEffectUniforms (effect) { ["count"] = 9 };
		var children = new GfxRuntimeEffectChildren (effect) { ["child"] = child };
		using var shader = effect.ToShader (uniforms, children);
		using var paint = new GfxPaint { Shader = shader };

		//Act + Assert
		DrawnByTheGpuAsByTheCpu (canvas => canvas.DrawRect (new GfxRect (0, 0, Size, 64), paint));
	}

	private void DrawnByTheGpuAsByTheCpu (Action<GfxCanvas> draw)
	{
		using var expected = new GfxBitmap (Info);
		using (var canvas = new GfxCanvas (expected))
			Draw (canvas, draw);

		using var actual = new GfxBitmap (Info);
		using (var cache = new GfxGpuImageCache ())
		using (var recorder = graphite.CreateRecorder (-1, cache.FindOrCreate))
		using (var surface = GfxSurface.Create (recorder, Info)) {
			Draw (surface.Canvas, draw);
			using var recording = recorder.Snap ();
			graphite.InsertRecording (recording).Should ().Be (GfxGpuInsertStatus.Success);
			var read = false;
			graphite.RequestReadPixels (surface, Info, new GfxRectI (0, 0, Size, Size), result => {
				result?.CopyPlaneTo (0, actual.GetPixelSpan ());
				read = result != null;
			});
			graphite.Submit ();
			for (var i = 0; i < 5000 && !read; i++) {
				graphite.CheckAsyncWorkCompletion ();
				Thread.Sleep (1);
			}
			read.Should ().BeTrue ();
		}

		// The effect itself, which must not be empty, and the rectangle drawn after it.
		var a = expected.GetPixelSpan ();
		var b = actual.GetPixelSpan ();
		long difference = 0, drawn = 0;
		for (var i = 0; i < a.Length; i++) {
			difference += Math.Abs (a[i] - b[i]);
			if (i < 64 * Size * 4)
				drawn += b[i];
		}

		drawn.Should ().BeGreaterThan (0);
		((double)difference / a.Length).Should ().BeLessThan (2.0);
		actual.GetPixel (Size / 2, 88).Should ().Be (GfxColors.Lime);
	}

	private static void Draw (GfxCanvas canvas, Action<GfxCanvas> draw)
	{
		canvas.Clear (GfxColors.Transparent);
		draw (canvas);
		using var after = new GfxPaint { Color = GfxColors.Lime };
		canvas.DrawRect (new GfxRect (0, 80, Size, Size), after);
	}
}
