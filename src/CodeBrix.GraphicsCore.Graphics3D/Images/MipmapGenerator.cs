using System.Collections.Generic;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D.Images;

/// <summary>
/// Generates mip levels on the GPU: each level is rendered from the one above with a full-screen triangle and a linear
/// clamp sampler (a 2 x 2 box filter for even sizes). sRGB textures filter in linear light because sampling decodes
/// and the attachment encodes. One pipeline per format, built lazily; owned by the context.
/// </summary>
internal sealed class MipmapGenerator
{
    private const string Wgsl = @"
@group(0) @binding(0) var source_texture: texture_2d<f32>;
@group(0) @binding(1) var source_sampler: sampler;

struct VertexOutput {
    @builtin(position) clip: vec4<f32>,
    @location(0) uv: vec2<f32>,
};

@vertex
fn vs_main(@builtin(vertex_index) index: u32) -> VertexOutput {
    let uv = vec2<f32>(f32((index << 1u) & 2u), f32(index & 2u));
    var output: VertexOutput;
    output.clip = vec4<f32>(uv.x * 2.0 - 1.0, 1.0 - uv.y * 2.0, 0.0, 1.0);
    output.uv = uv;
    return output;
}

@fragment
fn fs_main(input: VertexOutput) -> @location(0) vec4<f32> {
    return textureSample(source_texture, source_sampler, input.uv);
}
";

    private readonly GraphicsContext context;
    private readonly Dictionary<TextureFormat, GpuRenderPipeline> pipelines = new Dictionary<TextureFormat, GpuRenderPipeline>();
    private GpuShader shader;
    private GpuBindGroupLayout layout;

    /// <summary>Creates the generator (GPU objects are created on first use).</summary>
    /// <param name="context">The context.</param>
    public MipmapGenerator(GraphicsContext context)
    {
        this.context = context;
    }

    /// <summary>Fills mip levels 1..n of every layer of a texture from level 0, in one submitted frame.</summary>
    /// <param name="texture">The texture.</param>
    public void Generate(GpuTexture texture)
    {
        using FullScreenPasses passes = new FullScreenPasses(context, "A mip level view");
        AddPasses(texture, passes);
        using GraphicsFrame frame = context.BeginFrame();
        passes.Record(frame);
        frame.Submit();
    }

    /// <summary>Adds the passes that fill mip levels 1..n of every layer of a texture from level 0.</summary>
    /// <param name="texture">The texture.</param>
    /// <param name="passes">Receives the passes.</param>
    public void AddPasses(GpuTexture texture, FullScreenPasses passes)
    {
        GpuRenderPipeline pipeline = Pipeline(texture.Format);
        for (int layer = 0; layer < texture.DepthOrArrayLayers; layer++)
        {
            TextureView source = passes.CreateView(texture, TextureViewDimension.Dimension2D, 0, 1, layer, 1);
            for (int level = 1; level < texture.MipLevelCount; level++)
            {
                GpuBindGroup group = passes.Own(context.CreateBindGroup(layout, "mipmap source", BindingEntry.ForTextureView(0, source), BindingEntry.ForSampler(1, context.LinearClampSampler)));
                source = passes.Add(pipeline, group, null, texture, level, layer);
            }
        }
    }

    private GpuRenderPipeline Pipeline(TextureFormat format)
    {
        if (pipelines.TryGetValue(format, out GpuRenderPipeline pipeline) && !pipeline.IsDisposed) return pipeline;
        if (shader == null || shader.IsDisposed) shader = context.CreateShader(Wgsl, "mipmap generator");
        if (layout == null || layout.IsDisposed) layout = context.CreateBindGroupLayout("mipmap source", BindingLayoutEntry.Texture(0, ShaderStage.Fragment), BindingLayoutEntry.Sampler(1, ShaderStage.Fragment));
        pipeline = context.CreateRenderPipeline(shader)
            .WithLabel("mipmap " + format)
            .WithColorTarget(format)
            .WithBindGroupLayouts(layout)
            .Build();
        pipelines[format] = pipeline;
        return pipeline;
    }
}
