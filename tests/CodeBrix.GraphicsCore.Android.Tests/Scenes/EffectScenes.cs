using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Runtime effects: what the main library learns about their uniforms, and what they draw.</summary>
internal static class EffectScenes
{
    /// <summary>Every type a uniform can have, with the number of its components: columns and rows.</summary>
    public static readonly (string Name, int Columns, int Rows)[] UniformTypes = new[]
    {
        ("float", 1, 1), ("float2", 1, 2), ("float3", 1, 3), ("float4", 1, 4), ("float2x2", 2, 2), ("float3x3", 3, 3), ("float4x4", 4, 4),
        ("half", 1, 1), ("half2", 1, 2), ("half3", 1, 3), ("half4", 1, 4), ("half2x2", 2, 2), ("half3x3", 3, 3), ("half4x4", 4, 4),
        ("int", 1, 1), ("int2", 1, 2), ("int3", 1, 3), ("int4", 1, 4),
        ("vec2", 1, 2), ("vec3", 1, 3), ("vec4", 1, 4), ("mat2", 2, 2), ("mat3", 3, 3), ("mat4", 4, 4), ("mat2x2", 2, 2), ("mat3x3", 3, 3), ("mat4x4", 4, 4),
        ("ivec2", 1, 2), ("ivec3", 1, 3), ("ivec4", 1, 4),
        ("mediump float", 1, 1), ("lowp vec3", 1, 3), ("highp float2x2", 2, 2), ("mediump mat3", 3, 3), ("highp ivec2", 1, 2),
    };

    /// <summary>Declarations that are hard to read for anything but a compiler.</summary>
    private static readonly string[] Declarations = new[]
    {
        "uniform float a, b[2], c; uniform int d;",
        "uniform float2x2 matrix; uniform float2 pair[2]; uniform float four[4]; uniform float4 one[1]; uniform float4 vector; uniform half4 half_one[1];",
        "const int N = 3; uniform float4 a[N]; uniform int b[N + 1]; uniform float3x3 c[(2)]; uniform float d;",
        "const int N = 5; const int M = N - 2; uniform float a[M * 2]; uniform half2 b[N]; uniform int2 c[0x2]; uniform float d[010];",
        "layout(color) uniform half4 a; uniform float x; layout(color) uniform float4 b[2]; layout(color)uniform half3 c;",
        "uniform/**/float/* uniform int no; */a;uniform\n\tint\r\nb;// uniform float no;\nuniform float2 c;",
        "/***/ uniform float hidden; /* The comment before ends here. **/ uniform float hidden_too; /* and here */ uniform float a;",
        "uniform float a; /* **** */ uniform int b; /** // **/ uniform float4 not_there; /* */ uniform float2 c; //*\nuniform float d;",
        "struct uniform_struct { float a; float2 b; }; uniform float c; float uniform_function(float uniform_parameter) { float local; { local = uniform_parameter; } return local; } uniform float2 e;",
        "uniform shader s; uniform float a; uniform colorFilter f; uniform blender b; uniform int4 c;",
        "uniform float[2] a; uniform int3[3] b, c; uniform half2x2[1] d;",
        "uniform float _; uniform float __a1; uniform float floats; uniform float uniforms;",
        "half4 before(float2 p) { return half4(p.xy, 0, 1); } uniform half b; uniform float c;",
        "",
    };

    /// <summary>What the main library knows about each uniform.</summary>
    public static string Describe(GfxRuntimeEffectUniforms uniforms) =>
        uniforms.Size + ":" + string.Concat(uniforms.Variables.Select(variable => $" {variable.Name}@{variable.Offset} {variable.Type}*{variable.Count} [{variable.Flags}]"));

    /// <summary>The numbers 1, 2, 3 and so on, as the value of a uniform.</summary>
    public static void SetNumbers(GfxRuntimeEffectUniforms uniforms, string name, bool isInt, bool isScalar, int count, int first = 1)
    {
        int[] numbers = Enumerable.Range(first, count).ToArray();
        if (isInt && isScalar) uniforms[name] = numbers[0];
        else if (isInt) uniforms[name] = numbers;
        else if (isScalar) uniforms[name] = (float)numbers[0];
        else uniforms[name] = numbers.Select(number => (float)number).ToArray();
    }

    public static bool IsInt(string type) => type.Contains("int") || type.Contains("ivec");

    [Scene]
    private static byte[] the_uniforms_of_every_type()
    {
        StringBuilder text = new StringBuilder();
        foreach ((string type, int columns, int rows) in UniformTypes)
        {
            string[] parts = type.Split(' ');
            string bare = parts[^1];
            string precision = parts.Length == 2 ? parts[0] + " " : "";
            string source = $"uniform half before; uniform {type} a; {precision}uniform {bare} b[3]; uniform {precision}{bare}[2] c; uniform {type} d[1]; uniform int after;";
            foreach ((string kind, GfxRuntimeEffect effect, string errors) in Compile(source))
            {
                using GfxRuntimeEffect _ = effect;
                using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(effect);
                int size = columns * rows;
                SetNumbers(uniforms, "a", IsInt(type), size == 1, size);
                SetNumbers(uniforms, "b", IsInt(type), isScalar: false, size * 3, 100);
                SetNumbers(uniforms, "d", IsInt(type), isScalar: false, size, 200);
                using GfxData data = uniforms.ToData();
                text.AppendLine($"{type} {kind} {Describe(uniforms)} {Convert.ToHexString(data.AsSpan())} {errors}");
            }
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] the_uniforms_of_unusual_declarations()
    {
        StringBuilder text = new StringBuilder();
        foreach (string declarations in Declarations)
        {
            foreach ((string kind, GfxRuntimeEffect effect, string errors) in Compile(declarations))
            {
                text.Append(kind).Append(' ').AppendLine(errors);
                if (effect == null) continue;
                using GfxRuntimeEffect _ = effect;
                using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(effect);
                text.AppendLine(string.Join(' ', effect.Children)).AppendLine(Describe(uniforms));
            }
        }

        // A version directive has to come first.
        using GfxRuntimeEffect versioned = GfxRuntimeEffect.CreateShader("#version 100\nuniform float a; uniform int b[2];\nhalf4 main(float2 p) { return half4(half(a)); }", out string versionErrors);
        text.AppendLine(versionErrors);
        using GfxRuntimeEffectUniforms versionedUniforms = new GfxRuntimeEffectUniforms(versioned);
        text.AppendLine(Describe(versionedUniforms));
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] what_is_refused()
    {
        StringBuilder text = new StringBuilder();
        foreach (string source in new[] { "uniform bool a;", "uniform uint a;", "uniform float2x3 a;", "uniform short a;", "uniform float a = 1;", "uniform float a[0];", "uniform float a[2][2];", "uniform mediump int a;", "float", "é" })
        {
            foreach ((string kind, GfxRuntimeEffect effect, string errors) in Compile(source)) text.AppendLine($"{kind} {effect == null} {errors}");
        }

        using GfxRuntimeEffect some = GfxRuntimeEffect.CreateShader("uniform float a; uniform float b[2]; uniform float4 c; uniform float4 d[2]; uniform float2x2 e; uniform int f; uniform int2 g; uniform shader h; half4 main(float2 p) { return h.eval(p); }", out _);
        using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(some);
        foreach (string name in new[] { "a", "b", "c", "d", "e", "f", "g", "h", "i" })
        {
            Try(text, () => uniforms[name] = 1f);
            Try(text, () => uniforms[name] = 1);
            Try(text, () => uniforms[name] = new[] { 1f, 2f });
            Try(text, () => uniforms[name] = new[] { 1f, 2f, 3f, 4f });
            Try(text, () => uniforms[name] = new[] { 1, 2 });
            Try(text, () => uniforms[name] = GfxColors.Red);
        }

        // Data and children that do not fit: Skia gives no shader. No child of the right kind either.
        using GfxRuntimeEffect other = GfxRuntimeEffect.CreateShader("uniform float a; uniform colorFilter f; uniform blender b; half4 main(float2 p) { return half4(half(a)); }", out _);
        using GfxRuntimeEffectUniforms otherUniforms = new GfxRuntimeEffectUniforms(other);
        using GfxRuntimeEffectChildren children = new GfxRuntimeEffectChildren(some);
        using GfxRuntimeEffectChildren otherChildren = new GfxRuntimeEffectChildren(other);
        using GfxShader red = GfxShader.CreateColor(GfxColors.Red);
        otherChildren["f"] = red;
        foreach (GfxShader shader in new[] { some.ToShader(), some.ToShader(otherUniforms), some.ToShader(uniforms), some.ToShader(uniforms, otherChildren), some.ToShader(uniforms, children), other.ToShader(otherUniforms, otherChildren) })
        {
            text.AppendLine(shader == null ? "no shader" : "a shader");
            shader?.Dispose();
        }

        Try(text, () => some.ToColorFilter(uniforms)?.Dispose());
        Try(text, () => some.ToBlender(uniforms)?.Dispose());
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] every_component_of_a_uniform_reaches_the_shader()
    {
        // One row of pixels for each type; each pixel shows one component.
        using MemoryStream rows = new MemoryStream();
        foreach ((string type, int columns, int height) in UniformTypes)
        {
            int size = columns * height;
            StringBuilder body = new StringBuilder();
            int pixel = 0;
            for (int item = -1; item < 2; item++)
            {
                for (int column = 0; column < columns; column++)
                {
                    for (int row = 0; row < height; row++)
                    {
                        string component = (item < 0 ? "a" : $"b[{item}]") + (columns > 1 ? $"[{column}]" : "") + (height > 1 ? $"[{row}]" : "");
                        body.Append($"if (int(p.x) == {pixel++}) return half4(half(float({component}) / 255.0), half(before), half(float(after) / 255.0), 1);\n");
                    }
                }
            }

            using GfxRuntimeShaderBuilder builder = GfxRuntimeEffect.BuildShader($"uniform half before; uniform {type} a; uniform {type} b[2]; uniform int after; half4 main(float2 p) {{ {body} return half4(1); }}");
            builder.Uniforms["before"] = 0.25f;
            builder.Uniforms["after"] = 77;
            SetNumbers(builder.Uniforms, "a", IsInt(type), size == 1, size, 3);
            SetNumbers(builder.Uniforms, "b", IsInt(type), isScalar: false, size * 2, 60);
            using GfxShader shader = builder.Build();
            using GfxPaint paint = new GfxPaint { Shader = shader, BlendMode = GfxBlendMode.Src };
            rows.Write(Scene.Picture(canvas => canvas.DrawPaint(paint), 60, 1));
        }

        return rows.ToArray();
    }

    [Scene]
    private static byte[] shaders_with_children() => Scene.Picture(canvas =>
    {
        using GfxRuntimeShaderBuilder builder = GfxRuntimeEffect.BuildShader("""
            uniform shader image;
            uniform shader gradient;
            uniform colorFilter filter_;
            uniform blender mix_;
            uniform float2 center;
            layout(color) uniform half4 tint;
            uniform float3x3 turn;
            half4 main(float2 p) {
                float2 q = (turn * float3(p, 1)).xy;
                half4 one = image.eval(q);
                half4 other = filter_.eval(gradient.eval(p));
                return mix(mix_.eval(one, other), tint, half(smoothstep(20.0, 60.0, distance(p, center))) * 0.5);
            }
            """);
        using GfxImage checkers = ImageScenes.Checkers(40, 30);
        using GfxShader image = checkers.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Mirror);
        using GfxShader gradient = GfxShader.CreateLinearGradient(new GfxPoint(0, 0), new GfxPoint(200, 0), new[] { GfxColors.Red, GfxColors.Blue }, GfxShaderTileMode.Clamp);
        using GfxColorFilter filter = GfxColorFilter.CreateBlendMode(GfxColors.Yellow, GfxBlendMode.Screen);
        using GfxBlender blender = GfxBlender.CreateArithmetic(0.2f, 0.5f, 0.5f, 0, true);
        builder.Children["image"] = image;
        builder.Children["gradient"] = gradient;
        builder.Uniforms["center"] = new GfxPoint(80, 70);
        builder.Uniforms["tint"] = GfxColors.ForestGreen;
        builder.Uniforms["turn"] = GfxMatrix.CreateRotationDegrees(15);
        using GfxPaint paint = new GfxPaint();

        // Children that are not set: a filter and a blender that change nothing.
        using GfxShader without = builder.Build();
        paint.Shader = without;
        canvas.DrawRect(0, 0, 190, 140, paint);
        builder.Children["filter_"] = filter;
        builder.Children["mix_"] = blender;
        using GfxShader with = builder.Build();
        paint.Shader = with;
        canvas.DrawRect(200, 0, 190, 140, paint);
        using GfxShader moved = builder.Build(GfxMatrix.CreateScale(0.5f, 2).PostConcat(GfxMatrix.CreateTranslation(20, 160)));
        paint.Shader = moved;
        canvas.DrawRect(0, 150, 190, 140, paint);

        // An effect as the child of an effect, and a shader that outlives its builder.
        using GfxRuntimeShaderBuilder outer = GfxRuntimeEffect.BuildShader("uniform shader inner; uniform half2x2 m; half4 main(float2 p) { half4 c = inner.eval(p); c.rg = m * c.rg; return c; }");
        outer.Children["inner"] = moved;
        outer.Uniforms["m"] = new[] { 0f, 1f, 1f, 0f };
        using GfxShader nested = outer.Build();
        paint.Shader = nested;
        canvas.DrawRect(200, 150, 190, 140, paint);
    });

    [Scene]
    private static byte[] color_filters_and_blenders() => Scene.Picture(canvas =>
    {
        using GfxImage checkers = ImageScenes.Checkers(100, 80);
        using GfxRuntimeColorFilterBuilder filter = GfxRuntimeEffect.BuildColorFilter("""
            uniform half4x4 m;
            uniform float gains[3];
            uniform int swap;
            uniform colorFilter inner;
            uniform shader pattern;
            half4 main(half4 c) {
                c = inner.eval(m * c);
                c.rgb *= half3(half(gains[0]), half(gains[1]), half(gains[2]));
                return swap == 2 ? c.bgra : c;
            }
            """);
        using GfxColorFilter plain = GfxRuntimeEffect.CreateColorFilter("half4 main(half4 c) { return c.gbra; }", out _).ToColorFilter();
        using GfxColorFilter inner = GfxColorFilter.CreateLumaColor();
        filter.Uniforms["m"] = new[] { 1f, 0, 0, 0, 0, 0.5f, 0.2f, 0, 0.1f, 0, 0.9f, 0, 0, 0, 0, 1 };
        filter.Uniforms["gains"] = new[] { 1f, 0.8f, 0.3f };
        using GfxPaint paint = new GfxPaint { ColorFilter = plain };
        canvas.DrawImage(checkers, 0, 0, GfxSamplingOptions.Default, paint);
        using GfxColorFilter first = filter.Build();
        paint.ColorFilter = first;
        canvas.DrawImage(checkers, 110, 0, GfxSamplingOptions.Default, paint);
        filter.Uniforms["swap"] = 2;
        filter.Children["inner"] = inner;
        using GfxColorFilter second = filter.Build();
        paint.ColorFilter = second;
        canvas.DrawImage(checkers, 220, 0, GfxSamplingOptions.Default, paint);
        paint.ColorFilter = null;

        using GfxRuntimeBlenderBuilder blender = GfxRuntimeEffect.BuildBlender("""
            uniform float2 weights;
            uniform half3 tint;
            uniform blender other;
            half4 main(half4 src, half4 dst) { return half4(half3(src.rgb * half(weights.x) + other.eval(src, dst).rgb * half(weights.y)) * tint, 1); }
            """);
        using GfxBlender opaque = GfxRuntimeEffect.CreateBlender("half4 main(half4 src, half4 dst) { return half4(dst.rgb * src.a, 1); }", out _).ToBlender();
        blender.Uniforms["weights"] = new GfxSize(0.3f, 0.7f);
        blender.Uniforms["tint"] = new GfxPoint3(1, 0.9f, 0.5f);
        paint.Color = new GfxColor(200, 40, 90, 180);
        canvas.DrawImage(checkers, 0, 100, GfxSamplingOptions.Default);
        paint.Blender = opaque;
        canvas.DrawRect(20, 110, 60, 60, paint);
        using GfxBlender one = blender.Build();
        paint.Blender = one;
        canvas.DrawRect(110, 100, 80, 80, paint);
        using GfxBlender difference = GfxBlender.CreateBlendMode(GfxBlendMode.Difference);
        blender.Children["other"] = difference;
        using GfxBlender two = blender.Build();
        paint.Blender = two;
        canvas.DrawImage(checkers, 220, 100, GfxSamplingOptions.Default);
        canvas.DrawRect(230, 110, 80, 60, paint);
    });

    [Scene]
    private static byte[] cache_limits()
    {
        long[] limits = new[] { GfxGraphics.GetFontCacheLimit(), GfxGraphics.GetFontCacheCountLimit(), GfxGraphics.GetResourceCacheTotalByteLimit(), GfxGraphics.GetResourceCacheSingleAllocationByteLimit() };
        long[] changed = new long[]
        {
            GfxGraphics.SetFontCacheLimit(limits[0] + 100), GfxGraphics.SetFontCacheCountLimit((int)limits[1] + 10),
            GfxGraphics.SetResourceCacheTotalByteLimit(limits[2] + 1000), GfxGraphics.SetResourceCacheSingleAllocationByteLimit(limits[3] + 10000),
            GfxGraphics.SetFontCacheLimit(limits[0]), GfxGraphics.SetFontCacheCountLimit((int)limits[1]),
            GfxGraphics.SetResourceCacheTotalByteLimit(limits[2]), GfxGraphics.SetResourceCacheSingleAllocationByteLimit(limits[3]),
        };
        return Encoding.UTF8.GetBytes(string.Join(' ', limits.Concat(changed)));
    }

    // The same declarations in an effect of each kind.
    private static IEnumerable<(string Kind, GfxRuntimeEffect Effect, string Errors)> Compile(string declarations)
    {
        GfxRuntimeEffect effect = GfxRuntimeEffect.CreateShader(declarations + "\nhalf4 main(float2 p) { return half4(1); }", out string errors);
        yield return ("shader", effect, errors);
        effect = GfxRuntimeEffect.CreateColorFilter(declarations + "\nhalf4 main(half4 c) { return c; }", out errors);
        yield return ("color filter", effect, errors);
        effect = GfxRuntimeEffect.CreateBlender(declarations + "\nhalf4 main(half4 src, half4 dst) { return src; }", out errors);
        yield return ("blender", effect, errors);
    }

    private static void Try(StringBuilder text, Action action)
    {
        try
        {
            action();
            text.AppendLine("accepted");
        }
        catch (Exception exception)
        {
            text.AppendLine(exception.GetType().Name + " " + exception.Message);
        }
    }
}
