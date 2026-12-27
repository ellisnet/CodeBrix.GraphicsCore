using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Meshes with their own vertex attributes, varyings, uniforms and children.</summary>
internal static class MeshScenes
{
    private const string PlainVertexShader = "Varyings main(const Attributes a) { Varyings v; v.position = a.position; return v; }";

    private const string PlainFragmentShader = "float2 main(const Varyings v) { return v.position; }";

    // Every type of attribute, and as many varyings as there can be: Skia adds the position.
    private const string VertexShader = """
        uniform float2 shift;
        uniform float3x3 turn;
        uniform float wave[2];
        Varyings main(const Attributes a) {
            Varyings v;
            v.position = (turn * float3(a.position + shift, 1)).xy + float2(0, wave[0] * a.size);
            v.size = a.size;
            v.place = a.position;
            v.normal = half3(a.normal);
            v.weights = a.weights;
            v.color = half4(a.color);
            return v;
        }
        """;

    private const string FragmentShader = """
        uniform float wave[2];
        layout(color) uniform half4 tint;
        uniform int mode;
        uniform shader image;
        uniform colorFilter filter_;
        uniform blender mix_;
        float2 main(const Varyings v, out half4 color) {
            half4 c = v.color * tint + half4(v.normal * 0.2, 0) * half(wave[1]);
            c.g += half(v.normal.x) * half(v.weights.x + v.weights.w) * 0.1 + half(v.size) * 0.05;
            if (mode == 1) c = mix_.eval(filter_.eval(image.eval(v.place)), c);
            color = half4(saturate(c.rgb), 1);
            return v.place;
        }
        """;

    private static GfxMeshSpecification Specify(out string errors, GfxColorSpace colorSpace = null, GfxAlphaType alphaType = GfxAlphaType.Premul, bool swapPrecision = false)
    {
        GfxMeshSpecificationBuilder builder = GfxMeshSpecification.CreateBuilder(VertexShader, FragmentShader);
        builder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
        builder.AddAttribute("size", GfxMeshSpecificationAttributeType.Float);
        builder.AddAttribute("normal", GfxMeshSpecificationAttributeType.Float3);
        builder.AddAttribute("weights", GfxMeshSpecificationAttributeType.Float4);
        builder.AddAttribute("color", GfxMeshSpecificationAttributeType.Ubyte4Unorm);
        builder.AddVarying("size", swapPrecision ? GfxMeshSpecificationVaryingType.Half : GfxMeshSpecificationVaryingType.Float);
        builder.AddVarying("place", swapPrecision ? GfxMeshSpecificationVaryingType.Half2 : GfxMeshSpecificationVaryingType.Float2);
        builder.AddVarying("normal", swapPrecision ? GfxMeshSpecificationVaryingType.Float3 : GfxMeshSpecificationVaryingType.Half3);
        builder.AddVarying("weights", GfxMeshSpecificationVaryingType.Float4);
        builder.AddVarying("color", GfxMeshSpecificationVaryingType.Half4);
        builder.ColorSpace = colorSpace ?? GfxColorSpace.CreateSrgb();
        builder.AlphaType = alphaType;
        return builder.Build(out errors) ?? throw new InvalidOperationException(errors);
    }

    // A grid of columns by rows points, 44 bytes for each.
    private static byte[] Vertices(int columns, int rows, float size)
    {
        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream);
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                writer.Write(column * size);
                writer.Write(row * size);
                writer.Write(MathF.Sin(column + row));
                foreach (float normal in new[] { column / 4f, row / 4f, 0.5f }) writer.Write(normal);
                foreach (float weight in new[] { 0.1f, 0.2f, 0.3f, 0.4f + (row * 0.2f) }) writer.Write(weight);
                writer.Write(new[] { (byte)(column * 60), (byte)(row * 80), (byte)(255 - (column * 50)), (byte)255 });
            }
        }

        return stream.ToArray();
    }

    private static ushort[] Indices(int columns, int rows) =>
        Enumerable.Range(0, (columns - 1) * (rows - 1))
            .Select(cell => (cell / (columns - 1) * columns) + (cell % (columns - 1)))
            .SelectMany(corner => new[] { corner, corner + 1, corner + columns, corner + 1, corner + columns + 1, corner + columns })
            .Select(index => (ushort)index).ToArray();

    /// <summary>Draws meshes with every kind of input. A canvas on a bitmap shows nothing of it: Skia draws meshes only with a GPU.</summary>
    /// <param name="canvas">The canvas.</param>
    public static void Draw(GfxCanvas canvas)
    {
        using GfxMeshSpecification specification = Specify(out _);
        using GfxMeshVertexBuffer vertices = GfxMeshVertexBuffer.Create(Vertices(4, 4, 40));
        using GfxMeshIndexBuffer indices = GfxMeshIndexBuffer.Create(MemoryMarshal.AsBytes(Indices(4, 4).AsSpan()));
        using GfxIndexedMeshBuilder builder = specification.CreateIndexedMeshBuilder();
        using GfxImage checkers = ImageScenes.Checkers(30, 20);
        using GfxShader image = checkers.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat);
        using GfxPaint paint = new GfxPaint { Color = GfxColors.Orange };
        builder.SetVertexBuffer(vertices);
        builder.SetIndexBuffer(indices);
        builder.Bounds = new GfxRect(0, 0, 200, 200);
        builder.Uniforms["shift"] = new GfxPoint(20, 10);
        builder.Uniforms["turn"] = new[] { 1f, 0.1f, 0, -0.1f, 1, 0, 0, 0, 1 };
        builder.Uniforms["wave"] = new[] { 6f, 1f };
        builder.Uniforms["tint"] = GfxColors.LightGoldenrodYellow;
        using (GfxMesh mesh = builder.Build()) canvas.DrawMesh(mesh, paint);

        // With children, part of the vertices, and a blender between the paint and the mesh.
        using GfxColorFilter filter = GfxColorFilter.CreateBlendMode(GfxColors.SkyBlue, GfxBlendMode.Multiply);
        using GfxBlender screen = GfxBlender.CreateBlendMode(GfxBlendMode.Screen);
        builder.Children["image"] = image;
        builder.Children["filter_"] = filter;
        builder.Children["mix_"] = screen;
        builder.Uniforms["mode"] = 1;
        builder.SetIndexBuffer(indices, 36, 36);
        canvas.Save();
        canvas.Translate(190, 0);
        using (GfxMesh mesh = builder.Build())
        using (GfxBlender multiply = GfxBlender.CreateBlendMode(GfxBlendMode.Multiply))
        {
            canvas.DrawMesh(mesh, multiply, paint);
        }

        canvas.Restore();

        // Without indexes, as a strip, and with the other types of varyings.
        using GfxMeshSpecification swapped = Specify(out _, swapPrecision: true);
        using GfxMeshBuilder strip = swapped.CreateMeshBuilder();
        strip.Mode = GfxMeshMode.TriangleStrip;
        strip.Bounds = new GfxRect(0, 0, 200, 200);
        strip.Uniforms["turn"] = GfxMatrix.CreateIdentity();
        strip.Uniforms["tint"] = GfxColors.White;
        using GfxMeshVertexBuffer copy = vertices.Copy();
        copy.Update(Vertices(2, 5, 25), 44 * 2);
        strip.SetVertexBuffer(copy, 10, 44 * 2);
        canvas.Translate(30, 180);
        using (GfxMesh mesh = strip.Build()) canvas.DrawMesh(mesh, new GfxPaint());
    }

    [Scene]
    private static byte[] meshes_with_every_kind_of_input()
    {
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        Draw(recorder.BeginRecording(new GfxRect(0, 0, 400, 300)));
        using GfxPicture picture = recorder.EndRecording();
        return Encoding.UTF8.GetBytes(picture.ApproximateOperationCount + " operations").Concat(Scene.Picture(canvas =>
        {
            Draw(canvas);
            canvas.DrawPicture(picture);
        })).ToArray();
    }

    [Scene]
    private static byte[] what_a_mesh_says()
    {
        StringBuilder text = new StringBuilder();
        using GfxColorSpace linear = GfxColorSpace.CreateSrgbLinear();
        foreach ((GfxColorSpace colorSpace, GfxAlphaType alphaType) in new[] { (null, GfxAlphaType.Premul), (linear, GfxAlphaType.Unpremul), (linear, GfxAlphaType.Opaque) })
        {
            using GfxMeshSpecification specification = Specify(out string errors, colorSpace, alphaType);
            using GfxColorSpace answer = specification.ColorSpace;
            using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(specification);
            text.AppendLine($"{errors} {specification.VertexStride} {specification.UniformSize} {answer.IsSrgb} {GfxColorSpace.Equal(answer, linear)} {EffectScenes.Describe(uniforms)} {string.Join(' ', specification.Children)}");
        }

        using GfxMeshSpecification mesh = Specify(out _);
        using GfxMeshVertexBuffer vertices = GfxMeshVertexBuffer.Create(Vertices(4, 4, 40));
        using GfxMeshVertexBuffer copy = vertices.Copy();
        using GfxMeshVertexBuffer empty = GfxMeshVertexBuffer.Create(440);
        using GfxMeshIndexBuffer indices = GfxMeshIndexBuffer.Create(MemoryMarshal.AsBytes(Indices(4, 4).AsSpan()));
        using GfxMeshIndexBuffer indexCopy = indices.Copy();
        using GfxMeshIndexBuffer noIndices = GfxMeshIndexBuffer.Create(12);
        byte[] some = new byte[4];
        text.AppendLine($"{vertices.Size} {copy.Size} {empty.Size} {indices.Size} {indexCopy.Size} {noIndices.Size} {empty.Update(some, 4)} {empty.Update(some, 438)} {noIndices.Update(some, 8)} {noIndices.Update(some, 9)}");
        using GfxRuntimeEffectUniforms values = new GfxRuntimeEffectUniforms(mesh);
        using GfxRuntimeEffectChildren children = new GfxRuntimeEffectChildren(mesh);
        GfxRect bounds = new GfxRect(1, 2, 300, 400);
        Say(text, mesh.ToMesh(GfxMeshMode.TriangleStrip, vertices, 5, 88, values, children, bounds, out string meshErrors), meshErrors);
        Say(text, mesh.ToMeshIndexed(GfxMeshMode.Triangles, vertices, 16, 0, indices, 12, 6, values, children, bounds, out meshErrors), meshErrors);

        // What does not fit.
        Say(text, mesh.ToMesh(GfxMeshMode.Triangles, vertices, 17, 0, values, children, bounds, out meshErrors), meshErrors);
        Say(text, mesh.ToMesh(GfxMeshMode.Triangles, vertices, 3, 5, values, children, bounds, out meshErrors), meshErrors);
        Say(text, mesh.ToMesh(GfxMeshMode.Triangles, vertices, 3, 0, null, children, bounds, out meshErrors), meshErrors);
        Say(text, mesh.ToMesh(GfxMeshMode.Triangles, vertices, 3, 0, values, null, bounds, out meshErrors), meshErrors);
        Say(text, mesh.ToMeshIndexed(GfxMeshMode.Triangles, vertices, 16, 0, noIndices, 12, 0, values, children, bounds, out meshErrors), meshErrors);
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] specifications_that_are_refused()
    {
        StringBuilder text = new StringBuilder();
        GfxMeshSpecificationAttribute[] position = new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "position") };
        foreach ((GfxMeshSpecificationAttribute[] attributes, int stride, string vertexShader, string fragmentShader) in new[]
        {
            (position, 8, PlainVertexShader, PlainFragmentShader),
            (position, 7, PlainVertexShader, PlainFragmentShader),
            (position, 4, PlainVertexShader, PlainFragmentShader),
            (new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 2, "position") }, 12, PlainVertexShader, PlainFragmentShader),
            (new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "p\u00F6sition") }, 8, PlainVertexShader, PlainFragmentShader),
            (position, 8, "uniform float a; " + PlainVertexShader, "uniform int a; " + PlainFragmentShader),
            (position, 8, "uniform half4 a; " + PlainVertexShader, "layout(color) uniform half4 a; " + PlainFragmentShader),
            (position, 8, "Varyings main() { }", PlainFragmentShader),
            (position, 8, PlainVertexShader, "float2 main(const Varyings v) { return v.nothing; }"),
        })
        {
            using GfxMeshSpecification specification = GfxMeshSpecification.Create(attributes, stride, ReadOnlySpan<GfxMeshSpecificationVarying>.Empty, vertexShader, fragmentShader, null, GfxAlphaType.Premul, out string errors);
            text.AppendLine($"{specification == null} {errors}");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    [Scene]
    private static byte[] the_uniforms_of_both_mesh_shaders()
    {
        StringBuilder text = new StringBuilder();
        GfxMeshSpecificationAttribute[] position = new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "position") };
        foreach ((string type, int columns, int rows) in EffectScenes.UniformTypes)
        {
            string shared = $"uniform {type} both[2]; const int N = 3;";
            using GfxMeshSpecification specification = GfxMeshSpecification.Create(
                position, 8, ReadOnlySpan<GfxMeshSpecificationVarying>.Empty,
                $"uniform float first; {shared} uniform {type} vertex; uniform {type} vertices[N]; {PlainVertexShader}",
                $"uniform {type} fragment; {shared} uniform int last[N]; {PlainFragmentShader}",
                null, GfxAlphaType.Premul, out string errors);
            using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(specification);
            EffectScenes.SetNumbers(uniforms, "both", EffectScenes.IsInt(type), isScalar: false, columns * rows * 2);
            EffectScenes.SetNumbers(uniforms, "fragment", EffectScenes.IsInt(type), columns * rows == 1, columns * rows, 100);
            using GfxData data = uniforms.ToData();
            text.AppendLine($"{type} {errors} {EffectScenes.Describe(uniforms)} {Convert.ToHexString(data.AsSpan())}");
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private static void Say(StringBuilder text, GfxMesh mesh, string errors)
    {
        using GfxMesh _ = mesh;
        text.AppendLine(mesh == null ? "no mesh: " + errors : $"{mesh.IsValid} {mesh.Mode} {mesh.VertexCount} {mesh.VertexOffset} {mesh.IndexCount} {mesh.IndexOffset} {mesh.Bounds} {errors}");
    }
}
