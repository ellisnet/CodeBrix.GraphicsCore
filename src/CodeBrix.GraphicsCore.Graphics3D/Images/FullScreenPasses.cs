using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D.Images;

/// <summary>
/// A list of passes that each fill one level of one layer of a texture with a full-screen triangle, together with the
/// views, bind groups and buffers they use. Record it once and dispose it, or keep it and record it into one frame after
/// the other: recording makes no GPU objects and no garbage.
/// </summary>
internal sealed unsafe class FullScreenPasses : IDisposable
{
    private readonly GraphicsContext context;
    private readonly string viewName;
    private readonly List<TextureView> views = new List<TextureView>();
    private readonly List<GraphicsResource> resources = new List<GraphicsResource>();
    private readonly List<FullScreenPass> passes = new List<FullScreenPass>();
    private readonly RenderPass reusedPass = new RenderPass();

    /// <summary>Creates an empty list.</summary>
    /// <param name="context">The context.</param>
    /// <param name="viewName">What its views are, for the message of a failure ("A mip level view").</param>
    public FullScreenPasses(GraphicsContext context, string viewName)
    {
        this.context = context;
        this.viewName = viewName;
    }

    /// <summary>Hands over a bind group or buffer: it is disposed with the list.</summary>
    /// <typeparam name="T">The kind of resource.</typeparam>
    /// <param name="resource">The resource.</param>
    /// <returns>The same resource.</returns>
    public T Own<T>(T resource)
        where T : GraphicsResource
    {
        resources.Add(resource);
        return resource;
    }

    /// <summary>Creates a view that lives as long as the list.</summary>
    /// <param name="texture">The texture.</param>
    /// <param name="dimension">The view's dimension.</param>
    /// <param name="baseLevel">The first mip level.</param>
    /// <param name="levels">The mip levels.</param>
    /// <param name="baseLayer">The first layer.</param>
    /// <param name="layers">The layers.</param>
    /// <returns>The view.</returns>
    public TextureView CreateView(GpuTexture texture, TextureViewDimension dimension, int baseLevel, int levels, int baseLayer, int layers)
    {
        TextureViewDescriptor descriptor = new TextureViewDescriptor
        {
            Format = texture.Format,
            Dimension = dimension,
            BaseMipLevel = (uint)baseLevel,
            MipLevelCount = (uint)levels,
            BaseArrayLayer = (uint)baseLayer,
            ArrayLayerCount = (uint)layers,
            Aspect = TextureAspect.All,
        };
        context.BeginGuard();
        TextureView view = WebGpu.Native.WebGpu.TextureCreateView(texture.Handle, &descriptor);
        string error = context.EndGuard();
        if (error != null || view.IsNull)
        {
            if (!view.IsNull) WebGpu.Native.WebGpu.TextureViewRelease(view);
            throw new GraphicsException(viewName + " could not be created: " + (error ?? "wgpuTextureCreateView returned null."));
        }

        views.Add(view);
        return view;
    }

    /// <summary>Adds a pass into one level of one layer.</summary>
    /// <param name="pipeline">The pipeline (not owned).</param>
    /// <param name="group">The bind group at index 0.</param>
    /// <param name="offset">The offset of the group's dynamic uniform binding, or null for a group without one.</param>
    /// <param name="texture">The texture.</param>
    /// <param name="level">The mip level.</param>
    /// <param name="layer">The layer.</param>
    /// <returns>The view of that level and layer.</returns>
    public TextureView Add(GpuRenderPipeline pipeline, GpuBindGroup group, uint? offset, GpuTexture texture, int level, int layer)
    {
        TextureView view = CreateView(texture, TextureViewDimension.Dimension2D, level, 1, layer, 1);
        passes.Add(new FullScreenPass(pipeline, group, offset, new RenderTargetView(view, texture.Format, Math.Max(1, texture.Width >> level), Math.Max(1, texture.Height >> level))));
        return view;
    }

    /// <summary>Records every pass, in the order they were added.</summary>
    /// <param name="frame">The frame (outside any pass).</param>
    public void Record(GraphicsFrame frame)
    {
        RenderPassOptions options = default;
        Span<uint> offsets = stackalloc uint[1];
        foreach (FullScreenPass pass in passes)
        {
            using RenderPass renderPass = frame.BeginRenderPass(pass.Target, Color4.Transparent, null, in options, reusedPass);
            renderPass.SetPipeline(pass.Pipeline);
            if (pass.Offset.HasValue)
            {
                offsets[0] = pass.Offset.Value;
                renderPass.SetBindGroup(0, pass.Group, offsets);
            }
            else
            {
                renderPass.SetBindGroup(0, pass.Group);
            }

            renderPass.Draw(3);
        }
    }

    /// <summary>Releases the views, bind groups and buffers.</summary>
    public void Dispose()
    {
        passes.Clear();
        foreach (GraphicsResource resource in resources) resource.Dispose();
        resources.Clear();
        foreach (TextureView view in views) WebGpu.Native.WebGpu.TextureViewRelease(view);
        views.Clear();
    }

    /// <summary>One pass.</summary>
    private readonly record struct FullScreenPass(GpuRenderPipeline Pipeline, GpuBindGroup Group, uint? Offset, RenderTargetView Target);
}
