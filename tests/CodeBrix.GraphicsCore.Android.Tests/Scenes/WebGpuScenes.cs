using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Work on a GPU device through the WebGPU API: the results of the two engines have to be the same.</summary>
internal static unsafe class WebGpuScenes
{
    private const uint Size = 64;

    private const string Picture =
        "struct Out { @builtin(position) position: vec4f, @location(0) color: vec4f, @location(1) uv: vec2f }\n"
        + "@vertex fn vs(@location(0) position: vec3f, @location(1) color: vec4f) -> Out {\n"
        + "  return Out(vec4f(position, 1.0), color, position.xy * 0.5 + 0.5);\n"
        + "}\n"
        + "@fragment fn colored(in: Out) -> @location(0) vec4f { return in.color; }\n"
        + "@group(0) @binding(0) var image: texture_2d<f32>;\n"
        + "@group(0) @binding(1) var filtering: sampler;\n"
        + "@fragment fn textured(in: Out) -> @location(0) vec4f { return textureSample(image, filtering, in.uv); }\n";

    // Two triangles, position and color of each corner; the second one lies behind the first.
    private static readonly float[] Triangles =
    {
        -0.8f, -0.8f, 0.2f, 1f, 0f, 0f, 1f,
        0.8f, -0.8f, 0.2f, 1f, 0f, 0f, 1f,
        0f, 0.8f, 0.2f, 1f, 0f, 0f, 1f,
        -0.8f, 0.6f, 0.6f, 0f, 0f, 1f, 0.5f,
        0.8f, 0.6f, 0.6f, 0f, 0f, 1f, 0.5f,
        0f, -0.9f, 0.6f, 0f, 0f, 1f, 0.5f,
    };

    [Scene]
    internal static byte[] a_compute_pass_changes_a_buffer()
    {
        using WebGpuDevice gpu = WebGpuDevice.Create();
        uint[] numbers = new uint[256];
        for (uint index = 0; index < numbers.Length; index++) numbers[index] = index * 7;
        Buffer storage = CreateBuffer(gpu, BufferUsage.Storage | BufferUsage.CopySrc | BufferUsage.CopyDst, 1024);
        fixed (uint* data = numbers) Gpu.QueueWriteBuffer(gpu.Queue, storage, 0, data, 1024);

        ShaderModule module = CreateShader(gpu, "@group(0) @binding(0) var<storage, read_write> data: array<u32>;\n@compute @workgroup_size(64) fn main(@builtin(global_invocation_id) id: vec3u) { data[id.x] = data[id.x] * 2u + id.x; }");
        ComputePipeline pipeline;
        fixed (byte* entry = "main"u8)
        {
            ComputePipelineDescriptor descriptor = default;
            descriptor.Compute.Module = module;
            descriptor.Compute.EntryPoint = WgpuString.FromPinned(entry, 4);
            pipeline = Gpu.DeviceCreateComputePipeline(gpu.Device, &descriptor);
        }

        BindGroupLayout layout = Gpu.ComputePipelineGetBindGroupLayout(pipeline, 0);
        BindGroupEntry binding = new BindGroupEntry { Buffer = storage, Size = 1024 };
        BindGroupDescriptor groupDescriptor = new BindGroupDescriptor { Layout = layout, EntryCount = 1, Entries = &binding };
        BindGroup group = Gpu.DeviceCreateBindGroup(gpu.Device, &groupDescriptor);
        CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(gpu.Device, null);
        ComputePassEncoder pass = Gpu.CommandEncoderBeginComputePass(encoder, null);
        Gpu.ComputePassEncoderSetPipeline(pass, pipeline);
        Gpu.ComputePassEncoderSetBindGroup(pass, 0, group, 0, null);
        Gpu.ComputePassEncoderDispatchWorkgroups(pass, 4, 1, 1);
        Gpu.ComputePassEncoderEnd(pass);
        Gpu.ComputePassEncoderRelease(pass);
        byte[] result = SubmitAndRead(gpu, encoder, storage, 1024);

        Gpu.BindGroupRelease(group);
        Gpu.BindGroupLayoutRelease(layout);
        Gpu.ComputePipelineRelease(pipeline);
        Gpu.ShaderModuleRelease(module);
        Gpu.BufferRelease(storage);
        return result;
    }

    [Scene]
    internal static byte[] a_buffer_is_written_through_its_mapped_memory()
    {
        using WebGpuDevice gpu = WebGpuDevice.Create();
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.MapWrite | BufferUsage.CopySrc, Size = 256, MappedAtCreation = 1 };
        Buffer source = Gpu.DeviceCreateBuffer(gpu.Device, &descriptor);
        byte* memory = (byte*)Gpu.BufferGetMappedRange(source, 0, 128);
        for (int index = 0; index < 128; index++) memory[index] = (byte)(index * 3);
        byte[] rest = new byte[128];
        for (int index = 0; index < rest.Length; index++) rest[index] = (byte)(255 - index);
        Status status;
        fixed (byte* bytes = rest) status = Gpu.BufferWriteMappedRange(source, 128, bytes, 128);
        BufferMapState before = Gpu.BufferGetMapState(source);
        Gpu.BufferUnmap(source);
        byte[] result = SubmitAndRead(gpu, Gpu.DeviceCreateCommandEncoder(gpu.Device, null), source, 256);
        string state = $"{status} {before} {Gpu.BufferGetMapState(source)} {Gpu.BufferGetSize(source)} {Gpu.BufferGetUsage(source)}";
        Gpu.BufferRelease(source);
        return [.. result, .. Encoding.UTF8.GetBytes(state)];
    }

    [Scene]
    internal static byte[] triangles_with_depth() => Render(blended: false, bundled: false, sampleCount: 1);

    [Scene]
    internal static byte[] triangles_blended() => Render(blended: true, bundled: false, sampleCount: 1);

    [Scene]
    internal static byte[] triangles_in_a_render_bundle() => Render(blended: true, bundled: true, sampleCount: 1);

    [Scene]
    internal static byte[] triangles_multisampled() => Render(blended: false, bundled: false, sampleCount: 4);

    [Scene]
    internal static byte[] a_filtered_texture()
    {
        using WebGpuDevice gpu = WebGpuDevice.Create();
        uint[] checks = { 0xFF0000FF, 0xFF00FF00, 0xFFFF0000, 0xFFFFFFFF };
        Texture image = CreateTexture(gpu, TextureFormat.RGBA8Unorm, TextureUsage.TextureBinding | TextureUsage.CopyDst, 2, 1);
        TexelCopyTextureInfo destination = new TexelCopyTextureInfo { Texture = image, Aspect = TextureAspect.All };
        TexelCopyBufferLayout layout = new TexelCopyBufferLayout { BytesPerRow = 8, RowsPerImage = 2 };
        Extent3D size = new Extent3D { Width = 2, Height = 2, DepthOrArrayLayers = 1 };
        fixed (uint* pixels = checks) Gpu.QueueWriteTexture(gpu.Queue, &destination, pixels, 16, &layout, &size);

        SamplerDescriptor samplerDescriptor = new SamplerDescriptor { MagFilter = FilterMode.Linear, MinFilter = FilterMode.Linear, LodMaxClamp = 32, MaxAnisotropy = 1 };
        Sampler sampler = Gpu.DeviceCreateSampler(gpu.Device, &samplerDescriptor);
        TextureView view = Gpu.TextureCreateView(image, null);
        RenderPipeline pipeline = CreatePipeline(gpu, "textured", blended: false, sampleCount: 1);
        BindGroupLayout groupLayout = Gpu.RenderPipelineGetBindGroupLayout(pipeline, 0);
        BindGroupEntry* entries = stackalloc BindGroupEntry[2];
        entries[0] = new BindGroupEntry { TextureView = view };
        entries[1] = new BindGroupEntry { Binding = 1, Sampler = sampler };
        BindGroupDescriptor descriptor = new BindGroupDescriptor { Layout = groupLayout, EntryCount = 2, Entries = entries };
        BindGroup group = Gpu.DeviceCreateBindGroup(gpu.Device, &descriptor);
        byte[] result = Draw(gpu, pipeline, group, bundled: false, sampleCount: 1);

        Gpu.BindGroupRelease(group);
        Gpu.BindGroupLayoutRelease(groupLayout);
        Gpu.RenderPipelineRelease(pipeline);
        Gpu.SamplerRelease(sampler);
        Gpu.TextureViewRelease(view);
        Gpu.TextureRelease(image);
        return result;
    }

    [Scene]
    internal static byte[] what_error_scopes_and_the_error_callback_receive()
    {
        List<string> uncaptured = new List<string>();
        using WebGpuDevice gpu = WebGpuDevice.Create(new WebGpuDeviceOptions { UncapturedError = (type, _) => uncaptured.Add(type.ToString()) });
        StringBuilder result = new StringBuilder();
        void Try(string what, Action<WebGpuDevice> act)
        {
            Gpu.DevicePushErrorScope(gpu.Device, ErrorFilter.OutOfMemory);
            Gpu.DevicePushErrorScope(gpu.Device, ErrorFilter.Validation);
            act(gpu);
            result.Append(what).Append(": ").Append(PopErrorScope(gpu)).Append(' ').Append(PopErrorScope(gpu)).Append('\n');
        }

        Try("nothing", static _ => { });
        Try("buffer", static gpu => Gpu.BufferRelease(CreateBuffer(gpu, BufferUsage.MapRead | BufferUsage.MapWrite, 16)));
        Try("texture", static gpu => Gpu.TextureRelease(CreateTexture(gpu, TextureFormat.RGBA8Unorm, TextureUsage.TextureBinding, 0, 1)));
        Try("shader", static gpu => Gpu.ShaderModuleRelease(CreateShader(gpu, "not wgsl")));
        Try("encoder", static gpu =>
        {
            CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(gpu.Device, null);
            Gpu.CommandEncoderPopDebugGroup(encoder);
            Gpu.CommandBufferRelease(Gpu.CommandEncoderFinish(encoder, null));
            Gpu.CommandEncoderRelease(encoder);
        });
        result.Append("too many pops: ").Append(PopErrorScope(gpu)).Append('\n');

        Gpu.BufferRelease(CreateBuffer(gpu, BufferUsage.MapRead | BufferUsage.MapWrite, 16));
        Gpu.PollDevice(gpu.Device, true, TimeSpan.FromSeconds(30));
        Gpu.InstanceProcessEvents(gpu.Instance);
        return Encoding.UTF8.GetBytes(result.Append("uncaptured: ").AppendJoin(' ', uncaptured).ToString());
    }

    private static byte[] Render(bool blended, bool bundled, uint sampleCount)
    {
        using WebGpuDevice gpu = WebGpuDevice.Create();
        RenderPipeline pipeline = CreatePipeline(gpu, "colored", blended, sampleCount);
        byte[] result = Draw(gpu, pipeline, BindGroup.Null, bundled, sampleCount);
        Gpu.RenderPipelineRelease(pipeline);
        return result;
    }

    // One render pass over a cleared picture, resolved when it is multisampled, and the picture's pixels.
    private static byte[] Draw(WebGpuDevice gpu, RenderPipeline pipeline, BindGroup group, bool bundled, uint sampleCount)
    {
        Texture target = CreateTexture(gpu, TextureFormat.RGBA8Unorm, TextureUsage.RenderAttachment | TextureUsage.CopySrc, Size, 1);
        Texture multisampled = sampleCount > 1 ? CreateTexture(gpu, TextureFormat.RGBA8Unorm, TextureUsage.RenderAttachment, Size, sampleCount) : Texture.Null;
        Texture depth = CreateTexture(gpu, TextureFormat.Depth24Plus, TextureUsage.RenderAttachment, Size, sampleCount);
        TextureView targetView = Gpu.TextureCreateView(target, null);
        TextureView multisampledView = sampleCount > 1 ? Gpu.TextureCreateView(multisampled, null) : TextureView.Null;
        TextureView depthView = Gpu.TextureCreateView(depth, null);
        Buffer vertices = CreateBuffer(gpu, BufferUsage.Vertex | BufferUsage.CopyDst, (ulong)Triangles.Length * sizeof(float));
        fixed (float* data = Triangles) Gpu.QueueWriteBuffer(gpu.Queue, vertices, 0, data, (nuint)Triangles.Length * sizeof(float));

        RenderPassColorAttachment color = new RenderPassColorAttachment
        {
            View = sampleCount > 1 ? multisampledView : targetView,
            ResolveTarget = sampleCount > 1 ? targetView : TextureView.Null,
            DepthSlice = Constants.DepthSliceUndefined,
            LoadOp = LoadOp.Clear,
            StoreOp = StoreOp.Store,
            ClearValue = new Color { R = 0.25, G = 0.5, B = 0.75, A = 1 },
        };
        RenderPassDepthStencilAttachment depthAttachment = new RenderPassDepthStencilAttachment { View = depthView, DepthLoadOp = LoadOp.Clear, DepthStoreOp = StoreOp.Discard, DepthClearValue = 1 };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &color, DepthStencilAttachment = &depthAttachment };
        CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(gpu.Device, null);
        RenderPassEncoder pass = Gpu.CommandEncoderBeginRenderPass(encoder, &descriptor);
        if (bundled)
        {
            RenderBundle bundle = Record(gpu, pipeline, vertices);
            Gpu.RenderPassEncoderExecuteBundles(pass, 1, &bundle);
            Gpu.RenderBundleRelease(bundle);
        }
        else
        {
            Gpu.RenderPassEncoderSetPipeline(pass, pipeline);
            if (!group.IsNull) Gpu.RenderPassEncoderSetBindGroup(pass, 0, group, 0, null);
            Gpu.RenderPassEncoderSetVertexBuffer(pass, 0, vertices, 0, Constants.WholeSize);
            Gpu.RenderPassEncoderSetScissorRect(pass, 2, 2, Size - 4, Size - 4);
            Gpu.RenderPassEncoderDraw(pass, 6, 1, 0, 0);
        }

        Gpu.RenderPassEncoderEnd(pass);
        Gpu.RenderPassEncoderRelease(pass);
        Buffer copy = CreateBuffer(gpu, BufferUsage.CopySrc | BufferUsage.CopyDst, Size * Size * 4);
        TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = target, Aspect = TextureAspect.All };
        TexelCopyBufferInfo destination = new TexelCopyBufferInfo { Buffer = copy, Layout = new TexelCopyBufferLayout { BytesPerRow = Size * 4, RowsPerImage = Size } };
        Extent3D extent = new Extent3D { Width = Size, Height = Size, DepthOrArrayLayers = 1 };
        Gpu.CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &extent);
        byte[] result = SubmitAndRead(gpu, encoder, copy, Size * Size * 4);

        Gpu.BufferRelease(copy);
        Gpu.BufferRelease(vertices);
        Gpu.TextureViewRelease(depthView);
        Gpu.TextureViewRelease(targetView);
        Gpu.TextureRelease(depth);
        Gpu.TextureRelease(target);
        if (sampleCount > 1)
        {
            Gpu.TextureViewRelease(multisampledView);
            Gpu.TextureRelease(multisampled);
        }

        return result;
    }

    private static RenderBundle Record(WebGpuDevice gpu, RenderPipeline pipeline, Buffer vertices)
    {
        TextureFormat format = TextureFormat.RGBA8Unorm;
        RenderBundleEncoderDescriptor descriptor = new RenderBundleEncoderDescriptor { ColorFormatCount = 1, ColorFormats = &format, DepthStencilFormat = TextureFormat.Depth24Plus, SampleCount = 1 };
        RenderBundleEncoder encoder = Gpu.DeviceCreateRenderBundleEncoder(gpu.Device, &descriptor);
        Gpu.RenderBundleEncoderSetPipeline(encoder, pipeline);
        Gpu.RenderBundleEncoderSetVertexBuffer(encoder, 0, vertices, 0, Constants.WholeSize);
        Gpu.RenderBundleEncoderDraw(encoder, 6, 1, 0, 0);
        RenderBundle bundle = Gpu.RenderBundleEncoderFinish(encoder, null);
        Gpu.RenderBundleEncoderRelease(encoder);
        return bundle;
    }

    private static RenderPipeline CreatePipeline(WebGpuDevice gpu, string fragmentEntry, bool blended, uint sampleCount)
    {
        ShaderModule module = CreateShader(gpu, Picture);
        VertexAttribute* attributes = stackalloc VertexAttribute[2];
        attributes[0] = new VertexAttribute { Format = VertexFormat.Float32x3 };
        attributes[1] = new VertexAttribute { Format = VertexFormat.Float32x4, Offset = 12, ShaderLocation = 1 };
        VertexBufferLayout layout = new VertexBufferLayout { StepMode = VertexStepMode.Vertex, ArrayStride = 28, AttributeCount = 2, Attributes = attributes };
        BlendState blend = new BlendState
        {
            Color = new BlendComponent { Operation = BlendOperation.Add, SrcFactor = BlendFactor.SrcAlpha, DstFactor = BlendFactor.OneMinusSrcAlpha },
            Alpha = new BlendComponent { Operation = BlendOperation.Add, SrcFactor = BlendFactor.One, DstFactor = BlendFactor.Zero },
        };
        ColorTargetState target = new ColorTargetState { Format = TextureFormat.RGBA8Unorm, Blend = blended ? &blend : null, WriteMask = ColorWriteMask.All };
        DepthStencilState depth = new DepthStencilState { Format = TextureFormat.Depth24Plus, DepthWriteEnabled = blended ? OptionalBool.False : OptionalBool.True, DepthCompare = blended ? CompareFunction.Always : CompareFunction.Less };
        byte[] fragmentName = Encoding.UTF8.GetBytes(fragmentEntry);
        fixed (byte* vertexText = "vs"u8)
        fixed (byte* fragmentText = fragmentName)
        {
            FragmentState fragment = new FragmentState { Module = module, EntryPoint = WgpuString.FromPinned(fragmentText, fragmentName.Length), TargetCount = 1, Targets = &target };
            RenderPipelineDescriptor descriptor = default;
            descriptor.Vertex.Module = module;
            descriptor.Vertex.EntryPoint = WgpuString.FromPinned(vertexText, 2);
            descriptor.Vertex.BufferCount = 1;
            descriptor.Vertex.Buffers = &layout;
            descriptor.Primitive.Topology = PrimitiveTopology.TriangleList;
            descriptor.DepthStencil = &depth;
            descriptor.Multisample.Count = sampleCount;
            descriptor.Multisample.Mask = uint.MaxValue;
            descriptor.Fragment = &fragment;
            RenderPipeline pipeline = Gpu.DeviceCreateRenderPipeline(gpu.Device, &descriptor);
            Gpu.ShaderModuleRelease(module);
            return pipeline;
        }
    }

    private static Buffer CreateBuffer(WebGpuDevice gpu, BufferUsage usage, ulong size)
    {
        BufferDescriptor descriptor = new BufferDescriptor { Usage = usage, Size = size };
        return Gpu.DeviceCreateBuffer(gpu.Device, &descriptor);
    }

    private static Texture CreateTexture(WebGpuDevice gpu, TextureFormat format, TextureUsage usage, uint size, uint sampleCount)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = usage,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = size, Height = size, DepthOrArrayLayers = 1 },
            Format = format,
            MipLevelCount = 1,
            SampleCount = sampleCount,
        };
        return Gpu.DeviceCreateTexture(gpu.Device, &descriptor);
    }

    private static ShaderModule CreateShader(WebGpuDevice gpu, string source)
    {
        byte[] code = Encoding.UTF8.GetBytes(source);
        fixed (byte* text = code)
        {
            ShaderSourceWGSL wgsl = new ShaderSourceWGSL { Code = WgpuString.FromPinned(text, code.Length) };
            wgsl.Chain.SType = ShaderSourceWGSL.StructType;
            ShaderModuleDescriptor descriptor = new ShaderModuleDescriptor { NextInChain = &wgsl.Chain };
            return Gpu.DeviceCreateShaderModule(gpu.Device, &descriptor);
        }
    }

    // Submits the encoder's work and returns what the buffer then holds.
    internal static byte[] SubmitAndRead(WebGpuDevice gpu, CommandEncoder encoder, Buffer source, uint size)
    {
        Buffer readable = CreateBuffer(gpu, BufferUsage.MapRead | BufferUsage.CopyDst, size);
        Gpu.CommandEncoderCopyBufferToBuffer(encoder, source, 0, readable, 0, size);
        CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
        Gpu.QueueSubmit(gpu.Queue, 1, &commands);
        Gpu.CommandBufferRelease(commands);
        Gpu.CommandEncoderRelease(encoder);

        MapAsyncStatus status = 0;
        Gpu.BufferMapAsync(readable, MapMode.Read, 0, size, new BufferMapCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnMapped, Userdata1 = &status });
        Gpu.PollDevice(gpu.Device, true, TimeSpan.FromSeconds(30));
        Gpu.InstanceProcessEvents(gpu.Instance);
        if (status != MapAsyncStatus.Success) throw new InvalidOperationException("The buffer was not mapped: " + status);
        byte[] result = new ReadOnlySpan<byte>(Gpu.BufferGetConstMappedRange(readable, 0, size), (int)size).ToArray();
        Gpu.BufferUnmap(readable);
        Gpu.BufferRelease(readable);
        return result;
    }

    private static string PopErrorScope(WebGpuDevice gpu)
    {
        (PopErrorScopeStatus Status, ErrorType Type) result = default;
        Gpu.DevicePopErrorScope(gpu.Device, new PopErrorScopeCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnPopped, Userdata1 = &result });
        Gpu.InstanceProcessEvents(gpu.Instance);
        return result.Status == PopErrorScopeStatus.Success ? result.Type.ToString() : result.Status.ToString();
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMapped(MapAsyncStatus status, StringView message, void* userdata1, void* userdata2) => *(MapAsyncStatus*)userdata1 = status;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnPopped(PopErrorScopeStatus status, ErrorType type, StringView message, void* userdata1, void* userdata2) =>
        *((PopErrorScopeStatus Status, ErrorType Type)*)userdata1 = (status, type);
}
