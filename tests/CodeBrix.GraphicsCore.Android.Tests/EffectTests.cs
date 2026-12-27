using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>What runtime effects, meshes and Skia's caches do on Android that a comparison with the desktop library cannot show.</summary>
public class EffectTests
{
    [Fact]
    public void nothing_is_guessed_about_a_uniform_that_the_source_does_not_declare()
    {
        //Arrange
        using SkiaSharp.SKRuntimeEffect effect = SkiaSharp.SKRuntimeEffect.CreateShader("uniform float3 a; uniform float2x2 b[2]; half4 main(float2 p) { return half4(1); }", out _);
        using SkiaSharp.SKRuntimeEffectUniforms uniforms = new SkiaSharp.SKRuntimeEffectUniforms(effect);

        foreach (string source in new[] { "", "uniform float3 a;", "uniform float4 a; uniform float2x2 b[2];", "uniform int3 a; uniform float2x2 b[2];", "uniform float3 a; uniform float2x2 b[3];", "uniform float3 a; uniform float3x3 b[N];" })
        {
            //Act
            Action read = () => UniformLayout.Read(uniforms, new[] { (source, GfxRuntimeEffectUniformFlagsNative.None) }, "sk_test");

            //Assert
            read.Should().Throw<PlatformNotSupportedException>().WithMessage("*operation sk_test is not supported on Android with the uniform '*");
        }
    }

    [Fact]
    public void uniform_data_arrive_bit_by_bit()
    {
        //Arrange
        byte[] bytes = Enumerable.Range(0, 1024).Select(i => (byte)(i * 7)).Concat(new byte[] { 0x01, 0x00, 0x80, 0x7F, 0xFF, 0xFF, 0xFF, 0xFF }).ToArray();

        //Act
        using SkiaSharp.SKRuntimeEffectUniforms uniforms = EffectInputs.Uniforms(bytes);
        using SkiaSharp.SKData data = uniforms.ToData();
        Action odd = () => EffectInputs.Uniforms(new byte[5], "sk_test");

        //Assert
        data.ToArray().Should().Equal(bytes);
        odd.Should().Throw<PlatformNotSupportedException>();
    }

    [Fact]
    public void the_memory_dump_calls_the_application()
    {
        //Arrange
        using Dump dump = new Dump();
        using (GfxBitmap bitmap = new GfxBitmap(50, 50))
        using (GfxCanvas canvas = new GfxCanvas(bitmap))
        using (GfxTypeface typeface = GfxTypeface.FromFile(Scene.Content("fonts/content-font.ttf")))
        using (GfxFont font = new GfxFont(typeface, 20))
        using (GfxPaint paint = new GfxPaint())
        {
            canvas.DrawText("a", 10, 30, GfxTextAlign.Left, font, paint);

            //Act
            GfxGraphics.DumpMemoryStatistics(dump);
        }

        //Assert
        dump.Numbers.Should().Contain(line => line.StartsWith("skia/sk_glyph_cache") && line.EndsWith("bytes"));
        dump.Texts.Should().OnlyContain(line => !line.Contains("null"));
    }

    [Fact]
    public void caches_can_be_emptied()
    {
        //Act
        Action purge = () =>
        {
            GfxGraphics.PurgeFontCache();
            GfxGraphics.PurgeResourceCache();
            GfxGraphics.PurgeAllCaches();
        };

        //Assert
        purge.Should().NotThrow();
        GfxGraphics.GetFontCacheUsed().Should().BeLessThanOrEqualTo(GfxGraphics.GetFontCacheLimit());
        GfxGraphics.GetFontCacheCountUsed().Should().BeLessThanOrEqualTo(GfxGraphics.GetFontCacheCountLimit());
        GfxGraphics.GetResourceCacheTotalBytesUsed().Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void effects_can_be_used_by_several_threads()
    {
        //Arrange
        using GfxRuntimeEffect effect = GfxRuntimeEffect.CreateShader("uniform half4 color; uniform float other[3]; half4 main(float2 p) { return color; }", out _);

        //Act
        uint[] colors = ParallelEnumerable.Range(0, 200).AsOrdered().WithDegreeOfParallelism(8).Select(i =>
        {
            using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(effect) { ["color"] = new GfxColor((byte)i, 10, 20) };
            using GfxShader shader = effect.ToShader(uniforms);
            using GfxPaint paint = new GfxPaint { Shader = shader };
            using GfxBitmap bitmap = new GfxBitmap(1, 1);
            using GfxCanvas canvas = new GfxCanvas(bitmap);
            canvas.DrawPaint(paint);
            return (uint)bitmap.GetPixel(0, 0);
        }).ToArray();

        //Assert
        colors.Should().Equal(Enumerable.Range(0, 200).Select(i => (uint)new GfxColor((byte)i, 10, 20)));
    }

    private sealed class Dump() : GfxTraceMemoryDump(detailedDump: true, dumpWrappedObjects: true)
    {
        public List<string> Numbers { get; } = new List<string>();

        public List<string> Texts { get; } = new List<string>();

        protected internal override void OnDumpNumericValue(string dumpName, string valueName, string units, ulong value) => Numbers.Add($"{dumpName ?? "null"} {valueName ?? "null"} {value} {units ?? "null"}");

        protected internal override void OnDumpStringValue(string dumpName, string valueName, string value) => Texts.Add($"{dumpName ?? "null"} {valueName ?? "null"} {value ?? "null"}");
    }
}
