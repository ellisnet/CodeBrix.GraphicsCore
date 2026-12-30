using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// <see cref="WebGpu.GetTextureFormatFeatures" />, and the native library's own table behind it, against the engine
/// itself: every answer is compared with what happens when the texture, the pipeline, the bind group or the resolving
/// pass is made on a device. On the hardware adapter and on the software adapter, because they have different features; a
/// missing one skips its tests.
/// </summary>
public unsafe class TextureFormatFeaturesTests
{
    private const CodebrixTextureFormatFeatureFlags Compared =
        CodebrixTextureFormatFeatureFlags.MultisampleX4 | CodebrixTextureFormatFeatureFlags.MultisampleResolve
        | CodebrixTextureFormatFeatureFlags.Blendable | CodebrixTextureFormatFeatureFlags.Filterable;

    private static readonly FeatureName[] FormatFeatures =
    {
        FeatureName.TextureFormatsTier1, WebGpuExtendedFeatures.Unorm16TextureFormats, WebGpuExtendedFeatures.Unorm16Filterable,
    };

    // Every feature that changes what a color format can do.
    private static readonly FeatureName[] ColorFormatFeatures = FormatFeatures.Concat(new[]
    {
        FeatureName.TextureFormatsTier2, FeatureName.Float32Filterable, FeatureName.Float32Blendable,
        FeatureName.RG11B10UfloatRenderable, FeatureName.BGRA8UnormStorage,
    }).ToArray();

    // R8Unorm to RGBA32Sint: every color format that is not compressed.
    private static readonly TextureFormat[] ColorFormats = Enum.GetValues<TextureFormat>()
        .Where(format => format >= TextureFormat.R8Unorm && format <= TextureFormat.RGBA32Sint).ToArray();

    private static readonly TextureFormat[] Norm16Formats =
    {
        TextureFormat.R16Unorm, TextureFormat.RG16Unorm, TextureFormat.RGBA16Unorm,
        TextureFormat.R16Snorm, TextureFormat.RG16Snorm, TextureFormat.RGBA16Snorm,
    };

    // RGBA8Unorm allows everything: it shows that the engine refuses the others for the format and nothing else.
    private static readonly TextureFormat[] Formats =
        Norm16Formats.Concat(new[] { TextureFormat.R32Uint, TextureFormat.R32Sint, TextureFormat.RGBA8Unorm }).ToArray();

    [Theory]
    [InlineData(WebGpuRenderPath.GpuNoFallback)]
    [InlineData(WebGpuRenderPath.Cpu)]
    public void GetTextureFormatFeatures_promises_what_a_device_with_all_the_features_accepts(WebGpuRenderPath renderPath)
    {
        //Arrange
        using WebGpuDevice gpu = CreateDevice(renderPath, AvailableFeatures(renderPath, FormatFeatures));
        List<string> wrong = new List<string>();

        //Act
        foreach (TextureFormat format in Formats)
        {
            CodebrixTextureFormatFeatures features = WebGpu.GetTextureFormatFeatures(gpu.Adapter, format);
            CodebrixTextureFormatFeatureFlags accepted = features.AllowedUsages == TextureUsage.None ? CodebrixTextureFormatFeatureFlags.None : Accepted(gpu, format);
            if ((features.Flags & Compared) != accepted) wrong.Add(format + ": says " + (features.Flags & Compared) + ", accepts " + accepted);
        }

        //Assert
        string.Join("; ", wrong).Should().BeEmpty();
    }

    [Theory]
    [InlineData(WebGpuRenderPath.GpuNoFallback)]
    [InlineData(WebGpuRenderPath.Cpu)]
    public void the_raw_call_promises_what_a_device_with_all_the_features_accepts_for_every_color_format(WebGpuRenderPath renderPath)
    {
        //Arrange
        Assert.SkipUnless(NativeBackend.Current.GetType().Name == "DesktopBackend", "This is about the table in this repository's own native library.");
        using WebGpuDevice gpu = CreateDevice(renderPath, AvailableFeatures(renderPath, ColorFormatFeatures));
        List<string> wrong = new List<string>();

        //Act
        foreach (TextureFormat format in ColorFormats)
        {
            CodebrixTextureFormatFeatures raw = default;
            Status status = WebGpu.CodebrixAdapterGetTextureFormatFeatures(gpu.Adapter, format, &raw);
            CodebrixTextureFormatFeatureFlags accepted = Accepted(gpu, format) | AcceptedForStorage(gpu, format);
            if (status != Status.Success || raw.Flags != accepted) wrong.Add(format + ": says " + raw.Flags + ", accepts " + accepted);
            bool renderable = Accepts(gpu, () => WebGpu.TextureRelease(CreateTexture(gpu, format, 1)));
            if (raw.AllowedUsages.HasFlag(TextureUsage.RenderAttachment) != renderable) wrong.Add(format + ": usages " + raw.AllowedUsages + ", renderable " + renderable);
        }

        //Assert
        string.Join("; ", wrong).Should().BeEmpty();
    }

    [Theory]
    [InlineData(WebGpuRenderPath.GpuNoFallback)]
    [InlineData(WebGpuRenderPath.Cpu)]
    public void refused_format_features_follow_the_features_of_the_device(WebGpuRenderPath renderPath)
    {
        AndroidLayer.Skip("the engine has no flags to correct: its answer is right for a device with the features the guide says to request.");
        //Arrange
        FeatureName[] available = AvailableFeatures(renderPath, FormatFeatures);
        List<string> wrong = new List<string>();

        //Act
        for (int subset = 0; subset < 1 << available.Length; subset++)
        {
            FeatureName[] enabled = available.Where((_, index) => (subset & (1 << index)) != 0).ToArray();
            using WebGpuDevice gpu = CreateDevice(renderPath, enabled);
            foreach (TextureFormat format in Formats.Where(format => IsAvailable(gpu, format)))
            {
                CodebrixTextureFormatFeatures raw = default;
                WebGpu.CodebrixAdapterGetTextureFormatFeatures(gpu.Adapter, format, &raw);
                CodebrixTextureFormatFeatureFlags expected = raw.Flags & Compared & ~NativeBackend.Current.RefusedFormatFeatures(format, feature => WebGpu.DeviceHasFeature(gpu.Device, feature) != 0);
                CodebrixTextureFormatFeatureFlags accepted = Accepted(gpu, format);
                if (expected != accepted) wrong.Add("[" + string.Join(", ", enabled) + "] " + format + ": rule " + expected + ", accepts " + accepted);
            }
        }

        //Assert
        string.Join("; ", wrong).Should().BeEmpty();
    }

    [Fact]
    public void refused_format_features_are_never_multisampled_32_bit_integers_and_never_resolved_snorm()
    {
        AndroidLayer.Skip("the engine has no flags to correct: its answer is right for a device with the features the guide says to request.");
        //Act + Assert
        NativeBackend.Current.RefusedFormatFeatures(TextureFormat.R32Uint, _ => true).Should().Be(CodebrixTextureFormatFeatureFlags.MultisampleX4);
        NativeBackend.Current.RefusedFormatFeatures(TextureFormat.R32Sint, _ => true).Should().Be(CodebrixTextureFormatFeatureFlags.MultisampleX4);
        NativeBackend.Current.RefusedFormatFeatures(TextureFormat.R16Snorm, _ => true).Should().Be(CodebrixTextureFormatFeatureFlags.MultisampleResolve);
        NativeBackend.Current.RefusedFormatFeatures(TextureFormat.R16Unorm, _ => true).Should().Be(CodebrixTextureFormatFeatureFlags.None);
        NativeBackend.Current.RefusedFormatFeatures(TextureFormat.RGBA8Unorm, _ => false).Should().Be(CodebrixTextureFormatFeatureFlags.None);
    }

    private static WebGpuDevice CreateDevice(WebGpuRenderPath renderPath, params FeatureName[] features)
    {
        if (renderPath == WebGpuRenderPath.Cpu) AdapterInventory.RequireSoftware();
        else AdapterInventory.RequireHardware();
        return WebGpuDevice.Create(new WebGpuDeviceOptions { RenderPath = renderPath, RequiredFeatures = features, UncapturedError = (_, _) => { } });
    }

    private static FeatureName[] AvailableFeatures(WebGpuRenderPath renderPath, FeatureName[] features)
    {
        using WebGpuDevice gpu = CreateDevice(renderPath);
        return features.Where(feature => WebGpu.AdapterHasFeature(gpu.Adapter, feature) != 0).ToArray();
    }

    private static bool IsAvailable(WebGpuDevice gpu, TextureFormat format)
        => Accepts(gpu, () => WebGpu.TextureRelease(CreateTexture(gpu, format, 1)));

    private static CodebrixTextureFormatFeatureFlags Accepted(WebGpuDevice gpu, TextureFormat format)
    {
        CodebrixTextureFormatFeatureFlags flags = CodebrixTextureFormatFeatureFlags.None;
        if (Accepts(gpu, () => WebGpu.TextureRelease(CreateTexture(gpu, format, 4)))) flags |= CodebrixTextureFormatFeatureFlags.MultisampleX4;
        if (Accepts(gpu, () => Resolve(gpu, format))) flags |= CodebrixTextureFormatFeatureFlags.MultisampleResolve;
        if (Accepts(gpu, () => Blend(gpu, format))) flags |= CodebrixTextureFormatFeatureFlags.Blendable;
        if (Accepts(gpu, () => BindFilterable(gpu, format))) flags |= CodebrixTextureFormatFeatureFlags.Filterable;
        return flags;
    }

    private static CodebrixTextureFormatFeatureFlags AcceptedForStorage(WebGpuDevice gpu, TextureFormat format)
    {
        CodebrixTextureFormatFeatureFlags flags = CodebrixTextureFormatFeatureFlags.None;
        if (Accepts(gpu, () => BindForStorage(gpu, format, StorageTextureAccess.ReadOnly))) flags |= CodebrixTextureFormatFeatureFlags.StorageReadOnly;
        if (Accepts(gpu, () => BindForStorage(gpu, format, StorageTextureAccess.WriteOnly))) flags |= CodebrixTextureFormatFeatureFlags.StorageWriteOnly;
        if (Accepts(gpu, () => BindForStorage(gpu, format, StorageTextureAccess.ReadWrite))) flags |= CodebrixTextureFormatFeatureFlags.StorageReadWrite;
        return flags;
    }

    // Whether the engine makes the object without a validation error.
    private static bool Accepts(WebGpuDevice gpu, Action make)
    {
        WebGpu.DevicePushErrorScope(gpu.Device, ErrorFilter.Validation);
        make();
        PopResult result = default;
        WebGpu.DevicePopErrorScope(gpu.Device, new PopErrorScopeCallbackInfo { Mode = CallbackMode.AllowSpontaneous, Callback = &OnPopped, Userdata1 = &result });
        for (int attempt = 0; attempt < 1000 && Volatile.Read(ref result.Called) == 0; attempt++) WebGpu.InstanceProcessEvents(gpu.Instance);
        result.Called.Should().Be(1);
        return result.Type == ErrorType.NoError;
    }

    private static Texture CreateTexture(WebGpuDevice gpu, TextureFormat format, uint sampleCount, TextureUsage usage = TextureUsage.TextureBinding | TextureUsage.RenderAttachment)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = usage,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = 4, Height = 4, DepthOrArrayLayers = 1 },
            Format = format,
            MipLevelCount = 1,
            SampleCount = sampleCount,
        };
        return WebGpu.DeviceCreateTexture(gpu.Device, &descriptor);
    }

    // A render pass that resolves a multisampled texture of the format; recorded, never submitted.
    private static void Resolve(WebGpuDevice gpu, TextureFormat format)
    {
        Texture multisampled = CreateTexture(gpu, format, 4);
        Texture target = CreateTexture(gpu, format, 1);
        TextureView multisampledView = WebGpu.TextureCreateView(multisampled, null);
        TextureView targetView = WebGpu.TextureCreateView(target, null);
        RenderPassColorAttachment attachment = new RenderPassColorAttachment
        {
            View = multisampledView,
            DepthSlice = Constants.DepthSliceUndefined,
            ResolveTarget = targetView,
            LoadOp = LoadOp.Clear,
            StoreOp = StoreOp.Store,
        };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);
        RenderPassEncoder pass = WebGpu.CommandEncoderBeginRenderPass(encoder, &descriptor);
        WebGpu.RenderPassEncoderEnd(pass);
        WebGpu.RenderPassEncoderRelease(pass);
        WebGpu.CommandBufferRelease(WebGpu.CommandEncoderFinish(encoder, null));
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.TextureViewRelease(targetView);
        WebGpu.TextureViewRelease(multisampledView);
        WebGpu.TextureRelease(target);
        WebGpu.TextureRelease(multisampled);
    }

    // A render pipeline that blends into the format.
    private static void Blend(WebGpuDevice gpu, TextureFormat format)
    {
        ReadOnlySpan<byte> source =
            "@vertex fn vs() -> @builtin(position) vec4f { return vec4f(0.0, 0.0, 0.0, 1.0); }\n@fragment fn fs() -> @location(0) vec4f { return vec4f(1.0); }"u8;
        fixed (byte* code = source)
        fixed (byte* vertexEntry = "vs"u8)
        fixed (byte* fragmentEntry = "fs"u8)
        {
            ShaderSourceWGSL wgsl = new ShaderSourceWGSL { Code = WgpuString.FromPinned(code, source.Length) };
            wgsl.Chain.SType = ShaderSourceWGSL.StructType;
            ShaderModuleDescriptor moduleDescriptor = new ShaderModuleDescriptor { NextInChain = &wgsl.Chain };
            ShaderModule module = WebGpu.DeviceCreateShaderModule(gpu.Device, &moduleDescriptor);

            BlendComponent add = new BlendComponent { Operation = BlendOperation.Add, SrcFactor = BlendFactor.One, DstFactor = BlendFactor.One };
            BlendState blend = new BlendState { Color = add, Alpha = add };
            ColorTargetState target = new ColorTargetState { Format = format, Blend = &blend, WriteMask = ColorWriteMask.All };
            FragmentState fragment = new FragmentState { Module = module, EntryPoint = WgpuString.FromPinned(fragmentEntry, 2), TargetCount = 1, Targets = &target };
            RenderPipelineDescriptor descriptor = default;
            descriptor.Vertex.Module = module;
            descriptor.Vertex.EntryPoint = WgpuString.FromPinned(vertexEntry, 2);
            descriptor.Primitive.Topology = PrimitiveTopology.TriangleList;
            descriptor.Multisample.Count = 1;
            descriptor.Multisample.Mask = uint.MaxValue;
            descriptor.Fragment = &fragment;
            WebGpu.RenderPipelineRelease(WebGpu.DeviceCreateRenderPipeline(gpu.Device, &descriptor));
            WebGpu.ShaderModuleRelease(module);
        }
    }

    // A bind group with a texture of the format where the shader may use a filtering sampler.
    private static void BindFilterable(WebGpuDevice gpu, TextureFormat format)
    {
        BindGroupLayoutEntry layoutEntry = new BindGroupLayoutEntry { Visibility = ShaderStage.Fragment };
        layoutEntry.Texture.SampleType = TextureSampleType.Float;
        layoutEntry.Texture.ViewDimension = TextureViewDimension.Dimension2D;
        BindGroupLayoutDescriptor layoutDescriptor = new BindGroupLayoutDescriptor { EntryCount = 1, Entries = &layoutEntry };
        BindGroupLayout layout = WebGpu.DeviceCreateBindGroupLayout(gpu.Device, &layoutDescriptor);
        Texture texture = CreateTexture(gpu, format, 1, TextureUsage.TextureBinding);
        TextureView view = WebGpu.TextureCreateView(texture, null);
        BindGroupEntry entry = new BindGroupEntry { TextureView = view };
        BindGroupDescriptor descriptor = new BindGroupDescriptor { Layout = layout, EntryCount = 1, Entries = &entry };
        WebGpu.BindGroupRelease(WebGpu.DeviceCreateBindGroup(gpu.Device, &descriptor));
        WebGpu.TextureViewRelease(view);
        WebGpu.TextureRelease(texture);
        WebGpu.BindGroupLayoutRelease(layout);
    }

    // A bind group layout with a storage texture of the format.
    private static void BindForStorage(WebGpuDevice gpu, TextureFormat format, StorageTextureAccess access)
    {
        BindGroupLayoutEntry entry = new BindGroupLayoutEntry { Visibility = ShaderStage.Compute };
        entry.StorageTexture.Access = access;
        entry.StorageTexture.Format = format;
        entry.StorageTexture.ViewDimension = TextureViewDimension.Dimension2D;
        BindGroupLayoutDescriptor descriptor = new BindGroupLayoutDescriptor { EntryCount = 1, Entries = &entry };
        WebGpu.BindGroupLayoutRelease(WebGpu.DeviceCreateBindGroupLayout(gpu.Device, &descriptor));
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnPopped(PopErrorScopeStatus status, ErrorType type, StringView message, void* userdata1, void* userdata2)
    {
        PopResult* result = (PopResult*)userdata1;
        result->Type = type;
        Volatile.Write(ref result->Called, 1);
    }

    private struct PopResult
    {
        public int Called;
        public ErrorType Type;
    }
}
