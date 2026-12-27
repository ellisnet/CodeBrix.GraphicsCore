using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>One texture that WebGPU and Skia both use, without a copy: the pixels are right whatever the order.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class SharedTextureTests
{
    private static readonly GfxColor Green = new GfxColor(0, 255, 0);

    [Fact]
    public void WebGPU_clears_Skia_draws_and_WebGPU_samples()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue, IsAntialias = true };
        Texture shared = gpu.Texture(256, 128);
        Texture result = gpu.Texture(256, 128, TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 200; frame++)
        {
            int red = (frame % 200) + 50;
            int x = frame % 180;
            gpu.Clear(shared, red / 255.0, 0, 0);
            using (GfxSurface surface = gpu.Surface(shared))
            {
                surface.Canvas.DrawRect(x, 20, 40, 40, blue);
                gpu.Insert();
            }

            gpu.Submit();
            gpu.Sample(shared, result);
            uint[] pixels = gpu.Read(result, 256, 128);
            if (!Near(pixels[(100 * 256) + 5], Pixel(red, 0, 0)) || !Near(pixels[(40 * 256) + x + 20], Pixel(0, 0, 255))) wrong++;
        }

        //Assert
        wrong.Should().Be(0);
        gpu.Statistics.HandOvers.Should().BeGreaterThan(0);
        Gpu.TextureRelease(shared);
        Gpu.TextureRelease(result);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void both_draw_into_one_picture_in_turns()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue, IsAntialias = true };
        Texture shared = gpu.Texture(256, 256);
        Texture green = gpu.Texture(256, 256);
        gpu.Clear(green, 0, 1, 0);
        TextureView greenView = Gpu.TextureCreateView(green, null);
        TextureView target = Gpu.TextureCreateView(shared, null);
        BindGroup group = gpu.SampleGroup(greenView);
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 60; frame++)
        {
            int red = frame + 50;
            gpu.Clear(shared, red / 255.0, 0, 0);
            using GfxSurface surface = gpu.Surface(shared);
            for (int turn = 0; turn < 8; turn++)
            {
                surface.Canvas.DrawRect(turn * 32, 0, 16, 256, blue);
                gpu.Insert();
                gpu.Submit();
                CommandEncoder encoder = gpu.Encoder();
                gpu.RecordSample(encoder, group, target, default, GfxRectI.Create((turn * 32) + 8, 100, 16, 50));
                gpu.Finish(encoder);
            }

            uint[] pixels = gpu.Read(shared, 256, 256);
            for (int turn = 0; turn < 8; turn++)
            {
                if (!Near(pixels[(20 * 256) + (turn * 32) + 4], Pixel(0, 0, 255)) || !Near(pixels[(120 * 256) + (turn * 32) + 12], Pixel(0, 255, 0)) || !Near(pixels[(20 * 256) + (turn * 32) + 28], Pixel(red, 0, 0))) wrong++;
            }
        }

        //Assert
        wrong.Should().Be(0);
        Gpu.BindGroupRelease(group);
        Gpu.TextureViewRelease(greenView);
        Gpu.TextureViewRelease(target);
        Gpu.TextureRelease(green);
        Gpu.TextureRelease(shared);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void Skia_samples_what_WebGPU_rendered_and_what_WebGPU_wrote()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxSurface screen = gpu.Screen(256, 128);
        Texture rendered = gpu.Texture(100, 100);
        Texture written = gpu.Texture(100, 100, TextureUsage.TextureBinding | TextureUsage.CopyDst);
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 200; frame++)
        {
            int red = frame + 50;
            int blue = 255 - (frame % 90);
            gpu.Clear(rendered, red / 255.0, 0.2, 0);
            gpu.Write(written, 100, 100, Pixel(3, 4, blue));
            gpu.SubmitNothing();
            using (GfxImage first = gpu.Image(rendered))
            using (GfxImage second = gpu.Image(written))
            {
                screen.Canvas.Clear(GfxColors.White);
                screen.Canvas.DrawImage(first, 10, 10, GfxSamplingOptions.Default);
                screen.Canvas.DrawImage(second, 130, 10, GfxSamplingOptions.Default);
                gpu.Insert();
            }

            uint[] pixels = gpu.Read(screen, 256, 128);
            if (!Near(pixels[(50 * 256) + 50], Pixel(red, 51, 0)) || !Near(pixels[(50 * 256) + 180], Pixel(3, 4, blue)) || pixels[0] != uint.MaxValue) wrong++;
        }

        //Assert
        wrong.Should().Be(0);
        Gpu.TextureRelease(rendered);
        Gpu.TextureRelease(written);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void video_planes_that_are_new_for_every_frame_and_dropped_at_once()
    {
        //Arrange
        const int width = 1280;
        const int height = 720;
        using SharedGpu gpu = new SharedGpu();
        using GfxRuntimeEffect effect = GfxRuntimeEffect.CreateShader(
            "uniform shader y; uniform shader c; half4 main(float2 p) { half Y = y.eval(p).a; half2 C = c.eval(p * 0.5).rg; return half4(Y, C.r, C.g, 1); }", out string errors);
        errors.Should().BeNullOrEmpty();
        using GfxSurface screen = gpu.Screen(width, height);
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 60; frame++)
        {
            byte luma = (byte)(40 + frame);
            byte chroma = (byte)(100 + frame);
            Texture lumaTexture = gpu.Texture(width, height, TextureUsage.TextureBinding | TextureUsage.CopyDst, TextureFormat.R8Unorm);
            Texture chromaTexture = gpu.Texture(width / 2, height / 2, TextureUsage.TextureBinding | TextureUsage.CopyDst, TextureFormat.RG8Unorm);
            gpu.Write(lumaTexture, width, height, Enumerable.Repeat(luma, width * height).ToArray());
            gpu.Write(chromaTexture, width / 2, height / 2, Enumerable.Repeat((ushort)(chroma | 128 << 8), width * height / 4).ToArray());
            gpu.SubmitNothing();
            using (GfxImage lumaImage = gpu.Image(lumaTexture, GfxColorType.Alpha8))
            using (GfxImage chromaImage = gpu.Image(chromaTexture, GfxColorType.Rg88, GfxAlphaType.Opaque))
            using (GfxShader lumaShader = lumaImage.ToRawShader())
            using (GfxShader chromaShader = chromaImage.ToRawShader())
            using (GfxRuntimeEffectChildren children = new GfxRuntimeEffectChildren(effect) { ["y"] = lumaShader, ["c"] = chromaShader })
            using (GfxShader shader = effect.ToShader(new GfxRuntimeEffectUniforms(effect), children))
            using (GfxPaint paint = new GfxPaint { Shader = shader })
            {
                Gpu.TextureRelease(lumaTexture);
                Gpu.TextureRelease(chromaTexture);
                screen.Canvas.DrawRect(0, 0, width, height, paint);
                gpu.Insert();
            }

            gpu.Submit();
            if (frame % 6 == 0 && !Near(gpu.Read(screen, width, height)[(500 * width) + 700], Pixel(luma, chroma, 128))) wrong++;
        }

        //Assert
        wrong.Should().Be(0);
        gpu.ShouldBeDrained();
    }

    // Everything Skia can do with a texture that ends in another layout than drawing does, and what must not need care.
    public static TheoryData<string> Uses() => new TheoryData<string>(
        "snapshot", "snapshot of a part", "snapshot inserted later", "read-back", "draw then sample", "sample then draw", "surface drawn on another", "destination read", "kept surface", "backdrop filter", "copy of an image");

    [Theory]
    [MemberData(nameof(Uses))]
    public void a_texture_is_right_for_WebGPU_after(string use)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        using GfxPaint difference = new GfxPaint { Color = new GfxColor(255, 255, 0), BlendMode = GfxBlendMode.Difference };
        using GfxSurface screen = gpu.Screen(200, 200);
        Texture shared = gpu.Texture(200, 200);
        Texture result = gpu.Texture(200, 200, TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        GfxSurface kept = null;
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 30; frame++)
        {
            int red = frame + 50;
            uint square = Pixel(0, 0, 255);
            uint onScreen = square;
            gpu.Clear(shared, red / 255.0, 0, 0);
            screen.Canvas.Clear(GfxColors.Black);
            switch (use)
            {
                case "snapshot":
                case "snapshot of a part":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        using GfxImage snapshot = use == "snapshot" ? surface.Snapshot() : surface.Snapshot(new GfxRectI(0, 0, 100, 100));
                        screen.Canvas.DrawImage(snapshot, 0, 0, GfxSamplingOptions.Default);
                        gpu.Insert();
                    }

                    break;
                case "snapshot inserted later":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        // The note about the snapshot must wait for its recording, not go with the submit in between.
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        using GfxImage snapshot = surface.Snapshot();
                        screen.Canvas.DrawImage(snapshot, 0, 0, GfxSamplingOptions.Default);
                        using GfxGpuRecording recording = gpu.Recorder.Snap();
                        gpu.Submit();
                        gpu.Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
                    }

                    break;
                case "read-back":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        gpu.Insert();
                        if (!Near(gpu.Read(surface, 200, 200)[(60 * 200) + 60], square)) wrong++;
                    }

                    onScreen = Pixel(0, 0, 0);
                    break;
                case "draw then sample":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        gpu.Insert();
                        using GfxImage image = gpu.Image(shared);
                        screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                        gpu.Insert();
                    }

                    break;
                case "sample then draw":
                    using (GfxImage image = gpu.Image(shared))
                    {
                        screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                        gpu.Insert();
                        using GfxSurface surface = gpu.Surface(shared);
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        gpu.Insert();
                    }

                    onScreen = Pixel(red, 0, 0);
                    break;
                case "surface drawn on another":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        surface.Canvas.DrawRect(50, 50, 50, 50, blue);
                        screen.Canvas.DrawSurface(surface, 0, 0);
                        gpu.Insert();
                    }

                    break;
                case "destination read":
                    using (GfxSurface surface = gpu.Surface(shared))
                    {
                        surface.Canvas.DrawRect(50, 50, 50, 50, difference);
                        square = Pixel(255 - red, 255, 0);
                        gpu.Insert();
                    }

                    onScreen = Pixel(0, 0, 0);
                    break;
                case "kept surface":
                    kept ??= gpu.Surface(shared);
                    kept.Canvas.DrawRect(50, 50, 50, 50, blue);
                    gpu.Insert();
                    onScreen = Pixel(0, 0, 0);
                    break;
                case "backdrop filter":
                    using (GfxSurface surface = gpu.Surface(shared))
                    using (GfxImageFilter blur = GfxImageFilter.CreateBlur(3, 3))
                    {
                        surface.Canvas.DrawRect(40, 40, 70, 70, blue);
                        surface.Canvas.SaveLayer(new GfxCanvasSaveLayerRec { Backdrop = blur });
                        surface.Canvas.Restore();
                        gpu.Insert();
                    }

                    onScreen = Pixel(0, 0, 0);
                    break;
                case "copy of an image":
                    using (GfxImage image = gpu.Image(shared))
                    using (GfxImage mipped = image.ToTextureImage(gpu.Recorder, true))
                    {
                        mipped.Should().NotBeNull();
                        screen.Canvas.DrawImage(mipped, 0, 0, GfxSamplingOptions.Default);
                        gpu.Insert();
                        square = onScreen = Pixel(red, 0, 0);
                    }

                    break;
            }

            gpu.Submit();
            gpu.Sample(shared, result);
            uint[] pixels = gpu.Read(result, 200, 200);
            if (!Near(pixels[(60 * 200) + 60], square) || !Near(pixels[0], Pixel(red, 0, 0))) wrong++;
            if (!Near(gpu.Read(screen, 200, 200)[(60 * 200) + 60], onScreen)) wrong++;
        }

        //Assert
        wrong.Should().Be(0);
        kept?.Dispose();
        Gpu.TextureRelease(shared);
        Gpu.TextureRelease(result);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_new_texture_is_black_and_an_early_write_stays()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        int wrong = 0;

        //Act
        for (int loop = 0; loop < 60; loop++)
        {
            // Memory with something in it, which the driver is likely to give to the next image.
            Texture dirty = gpu.Texture(300, 300);
            gpu.Clear(dirty, 1, 1, 1);
            Gpu.TextureRelease(dirty);
            Gpu.DevicePoll(gpu.Device.Device, 1, null);
            gpu.Shared.Collect();
            Texture fresh = gpu.Texture(300, 300);
            if (loop % 2 == 1) gpu.Write(fresh, 300, 10, 0x11223344);
            uint[] pixels = gpu.Read(fresh, 300, 300);
            if (pixels[300 * 20] != 0 || pixels[5] != (loop % 2 == 1 ? 0x11223344u : 0)) wrong++;
            Gpu.TextureRelease(fresh);
        }

        //Assert
        wrong.Should().Be(0);
        gpu.ShouldBeDrained();
    }

    // The engine clears a texture before the first use it knows of. It knows nothing of Skia, and would clear what Skia drew.
    [Fact]
    public void what_Skia_draws_first_into_a_new_texture_stays()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        Texture result = gpu.Texture(300, 300);
        int wrong = 0;

        //Act
        for (int loop = 0; loop < 60; loop++)
        {
            Texture dirty = gpu.Texture(300, 300);
            gpu.Clear(dirty, 1, 1, 1);
            Gpu.TextureRelease(dirty);
            Gpu.DevicePoll(gpu.Device.Device, 1, null);
            Texture fresh = gpu.Texture(300, 300);
            using (GfxSurface surface = gpu.Surface(fresh))
            {
                surface.Canvas.DrawRect(100, 100, 50, 50, blue);
                gpu.Insert();
            }

            gpu.Submit();
            if (loop % 2 == 0) gpu.Sample(fresh, result);
            uint[] pixels = gpu.Read(loop % 2 == 0 ? result : fresh, 300, 300);
            if (pixels[(120 * 300) + 120] != Pixel(0, 0, 255) || pixels[(200 * 300) + 200] != 0) wrong++;
            Gpu.TextureRelease(fresh);
        }

        //Assert
        wrong.Should().Be(0);
        Gpu.TextureRelease(result);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void Skia_sees_a_write_to_a_texture_it_already_uses_without_a_WebGPU_submit()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxSurface screen = gpu.Screen(64, 64);
        Texture texture = gpu.Texture(64, 64, TextureUsage.TextureBinding | TextureUsage.CopyDst);
        gpu.Write(texture, 64, 64, Pixel(1, 2, 3));
        using GfxImage image = gpu.Image(texture);
        List<uint> seen = new List<uint>();

        //Act
        for (int frame = 0; frame < 3; frame++)
        {
            gpu.Write(texture, 64, 64, Pixel(frame, 100, 200));
            screen.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
            gpu.Insert();
            seen.Add(gpu.Read(screen, 64, 64)[100]);
        }

        //Assert
        seen.Should().Equal(Pixel(0, 100, 200), Pixel(1, 100, 200), Pixel(2, 100, 200));
        Gpu.TextureRelease(texture);
    }

    [Theory]
    [InlineData(TextureFormat.R8Unorm, GfxColorType.Alpha8, 0xFF0000FFu)]
    [InlineData(TextureFormat.RG8Unorm, GfxColorType.Rg88, 0xFF000000u)]
    [InlineData(TextureFormat.RGBA8Unorm, GfxColorType.Rgba8888, 0xFFFF0000u)]
    [InlineData(TextureFormat.RGBA8UnormSrgb, GfxColorType.Srgba8888, 0xFFFF0000u)]
    [InlineData(TextureFormat.BGRA8Unorm, GfxColorType.Bgra8888, 0xFFFF0000u)]
    [InlineData(TextureFormat.RGB10A2Unorm, GfxColorType.Rgba1010102, 0xFFFF0000u)]
    [InlineData(TextureFormat.RGBA16Float, GfxColorType.RgbaF16, 0xFFFF0000u)]
    public void Skia_draws_into_every_format_that_can_be_shared(TextureFormat format, GfxColorType colorType, uint blueForWebGpu)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        Texture texture = gpu.Texture(64, 64, SharedGpu.AllUsages, format);
        Texture result = gpu.Texture(64, 64);
        gpu.Clear(texture, 1, 0, 0);

        //Act
        using (GfxSurface surface = gpu.Surface(texture, colorType))
        {
            surface.Canvas.DrawRect(20, 20, 20, 20, blue);
            gpu.Insert();
        }

        gpu.Submit();
        gpu.Sample(texture, result);
        uint[] pixels = gpu.Read(result, 64, 64);

        //Assert
        Near(pixels[0], Pixel(255, 0, 0)).Should().BeTrue();
        Near(pixels[(30 * 64) + 30], blueForWebGpu).Should().BeTrue($"it is {pixels[(30 * 64) + 30]:X8}");
        Gpu.TextureGetFormat(texture).Should().Be(format);
        Gpu.TextureRelease(texture);
        Gpu.TextureRelease(result);
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void a_shared_texture_says_the_usage_it_was_created_with()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Texture texture = gpu.Texture(16, 16, TextureUsage.RenderAttachment);

        //Act
        TextureUsage usage = Gpu.TextureGetUsage(texture);

        //Assert
        gpu.Statistics.LiveTextures.Should().Be(1);
        usage.Should().Be(TextureUsage.RenderAttachment);
        Gpu.TextureRelease(texture);
    }

    [Fact]
    public void a_texture_Skia_cannot_draw_into_is_refused_with_what_to_change()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Texture texture = gpu.Texture(16, 16, TextureUsage.TextureBinding | TextureUsage.CopyDst);
        int released = 0;
        using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);

        //Act
        Action draw = () => GfxSurface.Create(gpu.Recorder, wrapped, GfxColorType.Rgba8888, null, null, () => released++);

        //Assert
        draw.Should().Throw<PlatformNotSupportedException>().Which.Message.Should().Contain("RenderAttachment").And.Contain("16 x 16").And.Contain("copy it with WebGPU");
        released.Should().Be(1);
        Gpu.TextureRelease(texture);
    }

    public static TheoryData<string> NotToSample() => new TheoryData<string>("usage", "mip levels", "samples", "layers");

    [Theory]
    [MemberData(nameof(NotToSample))]
    public void a_texture_Skia_cannot_sample_is_refused_with_what_to_change(string because)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Dimension = TextureDimension.Dimension2D, Format = TextureFormat.RGBA8Unorm, MipLevelCount = because == "mip levels" ? 3u : 1, SampleCount = because == "samples" ? 4u : 1,
            Usage = because switch { "usage" => TextureUsage.CopyDst, "samples" => TextureUsage.TextureBinding | TextureUsage.RenderAttachment, _ => TextureUsage.TextureBinding },
            Size = new Extent3D { Width = 16, Height = 16, DepthOrArrayLayers = because == "layers" ? 2u : 1 },
        };
        Texture texture = Gpu.DeviceCreateTexture(gpu.Device.Device, &descriptor);

        //Act
        Action sample = () => gpu.Image(texture);

        //Assert
        sample.Should().Throw<PlatformNotSupportedException>().Which.Message.Should().Contain("TextureBinding").And.Contain(because switch { "usage" => "its usage", "mip levels" => "3 mip levels", "samples" => "multisampled", _ => "one layer" });
        gpu.Errors.Should().BeEmpty();
        Gpu.TextureRelease(texture);
    }

    [Fact]
    public void a_wrong_descriptor_gets_the_engines_message()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();

        //Act
        Texture tooLarge = gpu.Texture(1_000_000, 16);
        Texture storage = gpu.Texture(16, 16, SharedGpu.AllUsages | TextureUsage.StorageBinding, TextureFormat.RGBA8UnormSrgb);

        //Assert
        gpu.Errors.Should().HaveCount(2);
        foreach (Texture texture in new[] { tooLarge, storage }.Where(texture => !texture.IsNull)) Gpu.TextureRelease(texture);
    }

    [Fact]
    public void one_texture_is_used_by_one_context_at_a_time()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxGpuContext other = gpu.CreateContext();
        using GfxGpuRecorder otherRecorder = other.CreateRecorder();
        Texture texture = gpu.Texture(16, 16);
        GfxSurface surface = gpu.Surface(texture);

        //Act
        Action both = () => gpu.Surface(texture, recorder: otherRecorder);
        both.Should().Throw<InvalidOperationException>().Which.Message.Should().Contain("Another GfxGpuContext");
        surface.Dispose();
        gpu.Recorder.Snap()?.Dispose();
        gpu.Submit(sync: true);
        using GfxSurface afterwards = gpu.Surface(texture, recorder: otherRecorder);

        //Assert
        afterwards.Should().NotBeNull();
        Gpu.TextureRelease(texture);
    }
}
