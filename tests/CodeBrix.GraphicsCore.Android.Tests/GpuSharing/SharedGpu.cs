using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Engine = CodeBrix.WebGpu.Native;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>
/// One WebGPU device with a Skia context on it, both through the public API of CodeBrix.GraphicsCore, and small ways to draw
/// and to read back with either.
/// </summary>
internal sealed unsafe class SharedGpu : IDisposable
{
    public const TextureUsage AllUsages = TextureUsage.RenderAttachment | TextureUsage.TextureBinding | TextureUsage.CopySrc | TextureUsage.CopyDst;

    private RenderPipeline samplePipeline;
    private BindGroupLayout sampleLayout;

    public SharedGpu(bool withContext = true)
    {
        bool created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions { UncapturedError = (type, message) => Errors.Enqueue(type + ": " + message) }, out WebGpuDevice device, out string reason);
        Assert.SkipUnless(created, "This machine has no usable adapter: " + reason);
        Device = device;
        Assert.SkipUnless(device.Backend == BackendType.Vulkan, "The device is not on Vulkan.");
        Shared = SharedGpuDevice.Find(new Engine.Device(device.Device.Handle));
        Shared.Should().NotBeNull();
        if (!withContext) return;
        Context = CreateContext();
        Recorder = Context.CreateRecorder();
    }

    public ConcurrentQueue<string> Errors { get; } = new ConcurrentQueue<string>();

    public WebGpuDevice Device { get; }

    public SharedGpuDevice Shared { get; }

    public GfxGpuContext Context { get; }

    public GfxGpuRecorder Recorder { get; }

    public SharedGpuStatistics Statistics => Shared.GetStatistics();

    public static uint Pixel(int red, int green, int blue) => (uint)(red | green << 8 | blue << 16) | 0xFF000000u;

    public static bool Near(uint one, uint other) =>
        Enumerable.Range(0, 4).All(channel => Math.Abs((int)(one >> (channel * 8) & 255) - (int)(other >> (channel * 8) & 255)) <= 1);

    public GfxGpuContext CreateContext()
    {
        using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext { Instance = Device.Instance.Handle, Device = Device.Device.Handle, Queue = Device.Queue.Handle };
        return GfxGpuContext.CreateWebGpu(backend);
    }

    // ---- WebGPU ----------------------------------------------------------------------------------------------------

    public Texture Texture(uint width, uint height, TextureUsage usage = AllUsages, TextureFormat format = TextureFormat.RGBA8Unorm)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Dimension = TextureDimension.Dimension2D, Format = format, MipLevelCount = 1, SampleCount = 1, Usage = usage,
            Size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 },
        };
        return Gpu.DeviceCreateTexture(Device.Device, &descriptor);
    }

    public CommandEncoder Encoder() => Gpu.DeviceCreateCommandEncoder(Device.Device, null);

    public void RecordClear(CommandEncoder encoder, TextureView view, double red, double green, double blue)
    {
        RenderPassColorAttachment attachment = new RenderPassColorAttachment
        {
            View = view, LoadOp = LoadOp.Clear, StoreOp = StoreOp.Store, DepthSlice = Constants.DepthSliceUndefined, ClearValue = new Color { R = red, G = green, B = blue, A = 1 },
        };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        RenderPassEncoder pass = Gpu.CommandEncoderBeginRenderPass(encoder, &descriptor);
        Gpu.RenderPassEncoderEnd(pass);
        Gpu.RenderPassEncoderRelease(pass);
    }

    public void Clear(Texture texture, double red, double green, double blue)
    {
        TextureView view = Gpu.TextureCreateView(texture, null);
        CommandEncoder encoder = Encoder();
        RecordClear(encoder, view, red, green, blue);
        Finish(encoder);
        Gpu.TextureViewRelease(view);
    }

    public void Finish(CommandEncoder encoder)
    {
        CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
        Gpu.CommandEncoderRelease(encoder);
        Gpu.QueueSubmit(Device.Queue, 1, &commands);
        Gpu.CommandBufferRelease(commands);
    }

    public void SubmitNothing() => Gpu.QueueSubmit(Device.Queue, 0, null);

    public RenderPipeline SamplePipeline()
    {
        if (!samplePipeline.IsNull) return samplePipeline;
        byte[] wgsl = Encoding.UTF8.GetBytes(
            "@group(0) @binding(0) var t: texture_2d<f32>;\n"
            + "@vertex fn vs(@builtin(vertex_index) i: u32) -> @builtin(position) vec4f { return vec4f(f32(i & 1u) * 4.0 - 1.0, f32(i >> 1u) * 4.0 - 1.0, 0, 1); }\n"
            + "@fragment fn fs(@builtin(position) p: vec4f) -> @location(0) vec4f { return textureLoad(t, vec2i(p.xy), 0); }");
        fixed (byte* code = wgsl)
        fixed (byte* vs = "vs"u8)
        fixed (byte* fs = "fs"u8)
        {
            ShaderSourceWGSL source = new ShaderSourceWGSL { Code = WgpuString.FromPinned(code, wgsl.Length) };
            source.Chain.SType = ShaderSourceWGSL.StructType;
            ShaderModuleDescriptor moduleDescriptor = new ShaderModuleDescriptor { NextInChain = &source.Chain };
            ShaderModule module = Gpu.DeviceCreateShaderModule(Device.Device, &moduleDescriptor);
            ColorTargetState target = new ColorTargetState { Format = TextureFormat.RGBA8Unorm, WriteMask = ColorWriteMask.All };
            FragmentState fragment = new FragmentState { Module = module, EntryPoint = WgpuString.FromPinned(fs, 2), TargetCount = 1, Targets = &target };
            RenderPipelineDescriptor descriptor = default;
            descriptor.Vertex.Module = module;
            descriptor.Vertex.EntryPoint = WgpuString.FromPinned(vs, 2);
            descriptor.Primitive.Topology = PrimitiveTopology.TriangleList;
            descriptor.Multisample.Count = 1;
            descriptor.Multisample.Mask = uint.MaxValue;
            descriptor.Fragment = &fragment;
            samplePipeline = Gpu.DeviceCreateRenderPipeline(Device.Device, &descriptor);
            Gpu.ShaderModuleRelease(module);
        }

        sampleLayout = Gpu.RenderPipelineGetBindGroupLayout(samplePipeline, 0);
        return samplePipeline;
    }

    public BindGroup SampleGroup(TextureView view)
    {
        SamplePipeline();
        BindGroupEntry entry = new BindGroupEntry { Binding = 0, TextureView = view };
        BindGroupDescriptor descriptor = new BindGroupDescriptor { Layout = sampleLayout, EntryCount = 1, Entries = &entry };
        return Gpu.DeviceCreateBindGroup(Device.Device, &descriptor);
    }

    /// <summary>Records a pass that draws what a bind group or a bundle samples into a target: all of it, or a part on top of what is there.</summary>
    public void RecordSample(CommandEncoder encoder, BindGroup group, TextureView target, RenderBundle bundle = default, GfxRectI part = default)
    {
        RenderPipeline pipeline = SamplePipeline();
        RenderPassColorAttachment attachment = new RenderPassColorAttachment { View = target, LoadOp = part.IsEmpty ? LoadOp.Clear : LoadOp.Load, StoreOp = StoreOp.Store, DepthSlice = Constants.DepthSliceUndefined };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        RenderPassEncoder pass = Gpu.CommandEncoderBeginRenderPass(encoder, &descriptor);
        if (!part.IsEmpty) Gpu.RenderPassEncoderSetScissorRect(pass, (uint)part.Left, (uint)part.Top, (uint)part.Width, (uint)part.Height);
        if (bundle.IsNull)
        {
            Gpu.RenderPassEncoderSetPipeline(pass, pipeline);
            Gpu.RenderPassEncoderSetBindGroup(pass, 0, group, 0, null);
            Gpu.RenderPassEncoderDraw(pass, 3, 1, 0, 0);
        }
        else
        {
            Gpu.RenderPassEncoderExecuteBundles(pass, 1, &bundle);
        }

        Gpu.RenderPassEncoderEnd(pass);
        Gpu.RenderPassEncoderRelease(pass);
    }

    /// <summary>Samples a texture with a WebGPU pipeline into another texture.</summary>
    public void Sample(Texture from, Texture to)
    {
        TextureView source = Gpu.TextureCreateView(from, null);
        TextureView target = Gpu.TextureCreateView(to, null);
        BindGroup group = SampleGroup(source);
        CommandEncoder encoder = Encoder();
        RecordSample(encoder, group, target);
        Finish(encoder);
        Gpu.BindGroupRelease(group);
        Gpu.TextureViewRelease(source);
        Gpu.TextureViewRelease(target);
    }

    public void Write(Texture texture, uint width, uint height, uint pixel) => Write<uint>(texture, width, height, Enumerable.Repeat(pixel, (int)(width * height)).ToArray());

    public void Write<T>(Texture texture, uint width, uint height, T[] data)
        where T : unmanaged
    {
        TexelCopyTextureInfo destination = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All };
        TexelCopyBufferLayout layout = new TexelCopyBufferLayout { BytesPerRow = (uint)(data.Length * sizeof(T)) / height, RowsPerImage = height };
        Extent3D size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 };
        fixed (T* start = data) Gpu.QueueWriteTexture(Device.Queue, &destination, start, (nuint)(data.Length * sizeof(T)), &layout, &size);
    }

    /// <summary>Copies a texture of four bytes a pixel to memory with WebGPU.</summary>
    public uint[] Read(Texture texture, uint width, uint height)
    {
        uint stride = (width * 4 + 255) & ~255u;
        BufferDescriptor bufferDescriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.CopyDst, Size = stride * height };
        Buffer buffer = Gpu.DeviceCreateBuffer(Device.Device, &bufferDescriptor);
        CommandEncoder encoder = Encoder();
        TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All };
        TexelCopyBufferInfo destination = new TexelCopyBufferInfo { Buffer = buffer, Layout = new TexelCopyBufferLayout { BytesPerRow = stride, RowsPerImage = height } };
        Extent3D size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 };
        Gpu.CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &size);
        Finish(encoder);
        int done = 0;
        Gpu.BufferMapAsync(buffer, MapMode.Read, 0, stride * height, new BufferMapCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnMapped, Userdata1 = &done });

        // One waiting poll has to be enough while nobody else submits; other threads can make it take more.
        for (int attempt = 0; attempt < 1000 && Volatile.Read(ref done) == 0; attempt++) Gpu.DevicePoll(Device.Device, 1, null);
        done.Should().Be(1);
        uint[] pixels = new uint[width * height];
        uint* mapped = (uint*)Gpu.BufferGetConstMappedRange(buffer, 0, stride * height);
        for (uint row = 0; row < height; row++) new ReadOnlySpan<uint>(mapped + row * (stride / 4), (int)width).CopyTo(pixels.AsSpan((int)(row * width)));
        Gpu.BufferUnmap(buffer);
        Gpu.BufferRelease(buffer);
        return pixels;
    }

    // ---- Skia ------------------------------------------------------------------------------------------------------

    public GfxSurface Surface(Texture texture, GfxColorType colorType = GfxColorType.Rgba8888, GfxGpuRecorder recorder = null)
    {
        using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
        return GfxSurface.Create(recorder ?? Recorder, wrapped, colorType);
    }

    public GfxImage Image(Texture texture, GfxColorType colorType = GfxColorType.Rgba8888, GfxAlphaType alphaType = GfxAlphaType.Premul)
    {
        using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
        return GfxImage.FromTexture(Recorder, wrapped, colorType, alphaType);
    }

    /// <summary>A surface whose texture Skia makes itself.</summary>
    public GfxSurface Screen(int width, int height) => GfxSurface.Create(Recorder, new GfxImageInfo(width, height, GfxColorType.Rgba8888, GfxAlphaType.Premul));

    public void Insert()
    {
        using GfxGpuRecording recording = Recorder.Snap();
        Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
    }

    public void Submit(bool sync = false) => Context.Submit(new GfxGpuSubmitInfo { Sync = sync }).Should().BeTrue();

    /// <summary>Reads a surface back with Skia. What was drawn has to be inserted.</summary>
    public uint[] Read(GfxSurface surface, int width, int height)
    {
        uint[] pixels = null;
        Context.RequestReadPixels(surface, new GfxImageInfo(width, height, GfxColorType.Rgba8888, GfxAlphaType.Premul), new GfxRectI(0, 0, width, height), result =>
        {
            pixels = new uint[width * height];
            for (int row = 0; row < height; row++) MemoryMarshal.Cast<byte, uint>(result.GetPlaneData(0).Slice(row * result.GetPlaneRowBytes(0), width * 4)).CopyTo(pixels.AsSpan(row * width));
        });
        Submit(sync: true);
        pixels.Should().NotBeNull("a submit that waits also delivers the pixels");
        return pixels;
    }

    // ---- The end ---------------------------------------------------------------------------------------------------

    /// <summary>The textures the engine has a handle of, the library's own references included.</summary>
    public int EngineTextures()
    {
        Engine.GlobalReport report = default;
        Engine.WebGpu.GenerateReport(new Engine.Instance(Device.Instance.Handle), &report);
        return (int)report.Hub.Textures.NumKeptFromUser;
    }

    /// <summary>The memory of this process on the GPU as the Linux driver tells it, or zero where it does not.</summary>
    public static long GpuMemory()
    {
        long bytes = 0;
        HashSet<string> clients = new HashSet<string>();
        foreach (string file in Directory.Exists("/proc/self/fdinfo") ? Directory.GetFiles("/proc/self/fdinfo") : Array.Empty<string>())
        {
            string[] lines;
            try
            {
                lines = File.ReadAllLines(file);
            }
            catch (IOException)
            {
                continue;   // closed meanwhile
            }

            // One client can have several descriptors: "drm-client-id: 7", "drm-total-system0: 1234 KiB".
            string client = lines.FirstOrDefault(line => line.StartsWith("drm-client-id:"));
            if (client == null || !clients.Add(client)) continue;
            foreach (string[] parts in lines.Where(line => line.StartsWith("drm-total-")).Select(line => line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)))
            {
                bytes += long.Parse(parts[1]) * (parts.Length < 3 ? 1 : parts[2] == "KiB" ? 1024 : 1024 * 1024);
            }
        }

        return bytes;
    }

    /// <summary>Whether a texture still has its image. A destroyed one has none.</summary>
    public static bool HasImage(Texture texture)
    {
        CodebrixVulkanTextureInfo info = default;
        return Gpu.CodebrixTextureGetVulkanInfo(texture, &info) == Status.Success;
    }

    /// <summary>Waits until everything that was dropped is let go, and says what is left when that does not happen.</summary>
    public void ShouldBeDrained()
    {
        SharedGpuStatistics now = default;
        for (int attempt = 0; attempt < 400; attempt++)
        {
            Context?.CheckAsyncWorkCompletion();
            Shared.Collect();
            now = Statistics;
            if (now.LiveTextures == 0 && now.SkiaSessions == 0 && now.Waiting == 0) break;
            Thread.Sleep(5);
        }

        (now.LiveTextures, now.SkiaSessions, now.Waiting, EngineTextures()).Should().Be((0, 0, 0, 0), now.ToString());
        Errors.Should().BeEmpty();
    }

    public void ReleasePipeline()
    {
        if (samplePipeline.IsNull) return;
        Gpu.BindGroupLayoutRelease(sampleLayout);
        Gpu.RenderPipelineRelease(samplePipeline);
        samplePipeline = default;
    }

    public void Dispose()
    {
        ReleasePipeline();
        Recorder?.Dispose();
        Context?.Dispose();
        Device.Dispose();
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMapped(MapAsyncStatus status, StringView message, void* done, void* unused) => Volatile.Write(ref *(int*)done, status == MapAsyncStatus.Success ? 1 : -1);
}
