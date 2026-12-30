using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.Tests;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>The WebGPU operations that are more than a call to the engine, through the main library's public API.</summary>
/// <remarks>What only passes through is compared with the desktop engine in the scenes of <see cref="WebGpuScenes" />.</remarks>
[Collection(nameof(RunAloneCollection))]
public unsafe class AndroidWebGpuTests : IClassFixture<GpuFixture>
{
    private static readonly List<(LogLevel Level, string Message)> Logged = new List<(LogLevel, string)>();

    private readonly GpuSession gpu;

    public AndroidWebGpuTests(GpuFixture fixture) => gpu = fixture.Session;

    [Fact]
    public void the_library_is_the_engines_and_answers_for_the_main_librarys_contract()
    {
        //Act
        CodeBrixWebGpuNative.EnsureLoaded();
        CodebrixBuildInfo info = default;
        Gpu.CodebrixGetBuildInfo(&info);

        //Assert
        CodeBrixWebGpuNative.LoadedPath.Should().Contain("codebrix_wgpu");
        CodeBrixWebGpuNative.ApiVersion.Should().Be(CodeBrixWebGpuNative.ExpectedApiVersion);
        info.ApiVersion.Should().Be(CodeBrixWebGpuNative.ExpectedApiVersion);
        WgpuString.ToManaged(info.WgpuNativeVersion).Should().NotBeNullOrEmpty();
        CodeBrixWebGpuNative.CheckStructLayouts().Should().OnlyContain(check => check.Matches);
    }

    [Fact]
    public void the_status_of_a_function_is_the_same_by_name_and_by_position()
    {
        //Act
        CodebrixProcStatus[] byName = CodebrixProcTable.Symbols.Select(CodeBrixWebGpuNative.GetProcStatus).ToArray();
        CodebrixProcStatus[] byPosition = Enumerable.Range(0, CodebrixProcTable.Symbols.Count).Select(position => Gpu.CodebrixGetProcStatus((uint)position)).ToArray();

        //Assert
        byPosition.Should().Equal(byName);
        byName.Should().NotContain(CodebrixProcStatus.Unknown);
        // The engine these tests run on is the one of this machine, and on Windows it has Direct3D 12.
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetD3d12Info").Should().Be(OperatingSystem.IsWindows() ? CodebrixProcStatus.Implemented : CodebrixProcStatus.NotAvailableOnBackend);
        CodeBrixWebGpuNative.GetProcStatus("wgpuQueueSubmit").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuNoSuchFunction").Should().Be(CodebrixProcStatus.Unknown);
        Gpu.CodebrixGetProcStatus((uint)CodebrixProcTable.Symbols.Count).Should().Be(CodebrixProcStatus.Unknown);
    }

    [Fact]
    public void operations_that_are_not_supported_say_so_in_their_status()
    {
        //Arrange
        IEnumerable<string> marked = typeof(AndroidWebGpu).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttribute<NotOnAndroidAttribute>() != null).Select(method => "wgpu" + method.Name);

        //Assert
        marked.Should().NotBeEmpty();
        marked.Should().OnlyContain(symbol => CodeBrixWebGpuNative.GetProcStatus(symbol) == CodebrixProcStatus.Unsupported);
    }

    [Fact]
    public void the_function_table_for_native_modules_is_refused()
    {
        //Arrange
        using WebGpuDevice device = WebGpuDevice.Create();
        Action table = () => CodeBrixWebGpuNative.GetProcTable();
        Action handoff = () => CodebrixDeviceHandoff.From(device);

        //Assert
        table.Should().Throw<PlatformNotSupportedException>().WithMessage("*function table*not supported on Android*");
        handoff.Should().Throw<PlatformNotSupportedException>().WithMessage("*function table*not supported on Android*");
    }

    [Theory]
    [InlineData("wgpuQueueSubmit", true)]
    [InlineData("wgpuNoSuchFunction", false)]
    [InlineData("wgpuCodebrixGetProcStatus", false)]
    [InlineData("wgpuCodebrixGetApiVersion", false)]
    [InlineData("wgpuCodebrixGetBuildInfo", false)]
    public void a_function_address_is_only_given_when_the_function_means_the_same(string symbol, bool given)
    {
        //Arrange
        using WgpuUtf8String name = new WgpuUtf8String(symbol);

        //Act
        void* address = Gpu.GetProcAddress(name.View);

        //Assert
        (address != null).Should().Be(given);
    }

    [Fact]
    public void timed_waits_are_refused()
    {
        //Arrange
        Action act = static () =>
        {
            InstanceLimits limits = new InstanceLimits { TimedWaitAnyMaxCount = 1 };
            InstanceDescriptor descriptor = new InstanceDescriptor { RequiredLimits = &limits };
            Gpu.CreateInstance(&descriptor);
        };

        //Assert
        act.Should().Throw<PlatformNotSupportedException>().WithMessage("*CreateInstance*timed waits*");
    }

    [Fact]
    public void buffers_over_memory_of_the_application_are_refused()
    {
        //Arrange
        RequireGpu();
        Device device = gpu.Device;
        byte* memory = stackalloc byte[256];
        nint address = (nint)memory;
        Action act = () =>
        {
            BufferHostMappedPointer host = new BufferHostMappedPointer { Pointer = (void*)address };
            host.Chain.SType = BufferHostMappedPointer.StructType;
            BufferDescriptor descriptor = new BufferDescriptor { NextInChain = &host.Chain, Usage = BufferUsage.CopySrc, Size = 256 };
            Gpu.DeviceCreateBuffer(device, &descriptor);
        };
        HostMappedPointerLimits ofAdapter = default;
        ofAdapter.Chain.SType = HostMappedPointerLimits.StructType;
        HostMappedPointerLimits ofDevice = ofAdapter;
        Limits limits = new Limits { NextInChain = &ofAdapter.Chain };
        Limits deviceLimits = new Limits { NextInChain = &ofDevice.Chain };

        //Act
        Status status = Gpu.AdapterGetLimits(gpu.Adapter, &limits);
        Status deviceStatus = Gpu.DeviceGetLimits(device, &deviceLimits);
        string message = RequestDevice(out Device refused, WebGpuExtendedFeatures.HostMappedPointer);

        //Assert
        act.Should().Throw<PlatformNotSupportedException>().WithMessage("*DeviceCreateBuffer*BufferHostMappedPointer*");
        status.Should().Be(Status.Success);
        deviceStatus.Should().Be(Status.Success);
        limits.MaxTextureDimension2D.Should().BeGreaterThan(0u);
        ofAdapter.HostMappedPointerAlignment.Should().Be(uint.MaxValue);
        ofDevice.HostMappedPointerAlignment.Should().Be(uint.MaxValue);
        Gpu.AdapterHasFeature(gpu.Adapter, WebGpuExtendedFeatures.HostMappedPointer).Should().Be(0u);
        refused.IsNull.Should().BeTrue();
        message.Should().Contain("0x0005000F");
    }

    // On the desktop our own layer translates this struct for the engine. Here nobody does, and it must not end the process.
    [Fact]
    public void a_surface_on_a_WinUI_panel_is_null()
    {
        AndroidLayer.SkipOnWindows("wgpu knows such panels there, and calls the one it is given.");
        //Arrange
        RequireGpu();
        SurfaceSourceSwapChainPanel panel = new SurfaceSourceSwapChainPanel { PanelNative = (void*)16 };
        panel.Chain.SType = SurfaceSourceSwapChainPanel.StructType;
        SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &panel.Chain };

        //Act
        Surface surface = Gpu.InstanceCreateSurface(gpu.Instance, &descriptor);

        //Assert
        surface.IsNull.Should().BeTrue();
    }

    [Fact]
    public void every_listed_feature_can_be_requested_and_is_then_there()
    {
        //Arrange
        RequireGpu();
        SupportedFeatures supported = default;
        Gpu.AdapterGetFeatures(gpu.Adapter, &supported);
        FeatureName[] listed = new Span<FeatureName>(supported.Features, (int)supported.FeatureCount).ToArray();
        Gpu.SupportedFeaturesFreeMembers(supported);

        //Act
        string message = RequestDevice(out Device device, listed);
        device.IsNull.Should().BeFalse(message);
        SupportedFeatures enabled = default;
        Gpu.DeviceGetFeatures(device, &enabled);
        FeatureName[] there = new Span<FeatureName>(enabled.Features, (int)enabled.FeatureCount).ToArray();
        Gpu.SupportedFeaturesFreeMembers(enabled);

        //Assert
        listed.Should().NotBeEmpty().And.OnlyHaveUniqueItems();
        listed.Should().OnlyContain(feature => Enum.IsDefined(feature) || Enum.IsDefined((NativeFeature)feature));
        listed.Should().OnlyContain(feature => Gpu.AdapterHasFeature(gpu.Adapter, feature) != 0 && Gpu.DeviceHasFeature(device, feature) != 0);
        there.Should().Contain(listed);
        Gpu.DeviceRelease(device);
    }

    [Theory]
    [InlineData((FeatureName)0x0005000C)]
    [InlineData((FeatureName)0x0005003D)]
    [InlineData((FeatureName)NativeFeature.TextureFormat16bitNorm)]
    public void a_device_with_a_16_bit_normalised_feature_draws_into_such_a_texture(FeatureName feature)
    {
        //Arrange
        RequireGpu();
        Assert.SkipWhen(Gpu.AdapterHasFeature(gpu.Adapter, feature) == 0, "The adapter lacks the feature.");
        using WebGpuDevice device = WebGpuDevice.Create(new WebGpuDeviceOptions { RequiredFeatures = new[] { feature }, UncapturedError = static (_, message) => throw new InvalidOperationException(message) });

        //Act
        ushort[] pixels = ClearAndRead(device, TextureFormat.R16Unorm, new Color { R = 0.75, A = 1 });

        //Assert
        Gpu.DeviceHasFeature(device.Device, feature).Should().Be(1u);
        pixels.Should().OnlyContain(pixel => pixel >= 49151 && pixel <= 49152);
    }

    [Theory]
    [InlineData(NativeFeature.TimestampQueryInsideEncoders)]
    [InlineData(NativeFeature.TimestampQueryInsidePasses)]
    public void a_device_with_timestamps_at_more_places_has_timestamps(NativeFeature feature)
    {
        //Arrange
        RequireGpu();
        Assert.SkipWhen(Gpu.AdapterHasFeature(gpu.Adapter, (FeatureName)feature) == 0, "The adapter lacks the feature.");

        //Act
        RequestDevice(out Device device, (FeatureName)feature);

        //Assert
        Gpu.DeviceHasFeature(device, FeatureName.TimestampQuery).Should().Be(1u);
        Gpu.DeviceRelease(device);
    }

    [Theory]
    [InlineData(FeatureName.Subgroups)]
    [InlineData((FeatureName)NativeFeature.Subgroup)]
    public void the_standard_subgroups_feature_and_the_engines_own_come_together(FeatureName requested)
    {
        //Arrange
        RequireGpu();
        const string Body = "@compute @workgroup_size(1) fn main(@builtin(subgroup_size) size: u32) { _ = subgroupAdd(size); }";
        Assert.SkipWhen(Gpu.AdapterHasFeature(gpu.Adapter, (FeatureName)NativeFeature.Subgroup) == 0, "The adapter lacks subgroups.");
        using GpuSession session = GpuSession.CreateWithFeatures(requested);

        //Act
        ErrorType standard = ErrorOf(session, "enable subgroups;\n" + Body);
        ErrorType native = ErrorOf(session, Body);
        ErrorType without = ErrorOf(gpu, "enable subgroups;\n" + Body);

        //Assert
        (standard, native, without).Should().Be((ErrorType.NoError, ErrorType.NoError, ErrorType.Validation));
        Gpu.AdapterHasFeature(gpu.Adapter, FeatureName.Subgroups).Should().Be(1u);
        Gpu.DeviceHasFeature(session.Device, FeatureName.Subgroups).Should().Be(1u);
        Gpu.DeviceHasFeature(session.Device, (FeatureName)NativeFeature.Subgroup).Should().Be(1u);
    }

    [Fact]
    public void the_subgroup_id_language_feature_is_reported_and_compiles()
    {
        //Arrange
        RequireGpu();
        Assert.SkipWhen(Gpu.AdapterHasFeature(gpu.Adapter, FeatureName.Subgroups) == 0, "The adapter lacks subgroups.");
        using GpuSession session = GpuSession.CreateWithFeatures(FeatureName.Subgroups);

        //Act
        SupportedWGSLLanguageFeatures found = default;
        Gpu.InstanceGetWGSLLanguageFeatures(gpu.Instance, &found);
        WGSLLanguageFeatureName[] listed = new Span<WGSLLanguageFeatureName>(found.Features, (int)found.FeatureCount).ToArray();
        Gpu.SupportedWGSLLanguageFeaturesFreeMembers(found);
        ErrorType error = ErrorOf(session, "enable subgroups;\nrequires subgroup_id;\n@compute @workgroup_size(4, 4) fn main(@builtin(subgroup_id) id: u32, @builtin(num_subgroups) count: u32) { _ = id + count; }");

        //Assert
        listed.Should().Contain(WGSLLanguageFeatureName.SubgroupId);
        Gpu.InstanceHasWGSLLanguageFeature(gpu.Instance, WGSLLanguageFeatureName.SubgroupId).Should().Be(1u);
        error.Should().Be(ErrorType.NoError);
    }

    // What ShaderModuleSPIRVOptionsDescriptor asks for with AllowNonUniformDerivatives = 1: the engine has no such check.
    [Fact]
    public void derivatives_in_non_uniform_control_flow_are_accepted()
    {
        //Arrange
        RequireGpu();

        //Act
        ErrorType error = ErrorOf(gpu, "@fragment fn main(@location(0) at: vec2f) -> @location(0) vec4f { if (at.x > 0.5) { return vec4f(dpdx(at.y)); } return vec4f(); }");

        //Assert
        error.Should().Be(ErrorType.NoError);
    }

    [Fact]
    public void a_capture_without_a_debugger_does_not_start()
    {
        //Arrange
        RequireGpu();
        Assert.SkipWhen(OperatingSystem.IsLinux() && File.ReadLines("/proc/self/maps").Any(line => line.Contains("renderdoc", StringComparison.OrdinalIgnoreCase)), "RenderDoc is there.");

        //Act
        uint started = Gpu.DeviceStartGraphicsDebuggerCapture(gpu.Device);
        Gpu.DeviceStopGraphicsDebuggerCapture(gpu.Device);

        //Assert
        started.Should().Be(0u);
    }

    [Fact]
    public void an_error_on_a_device_without_a_callback_goes_to_the_applications_log_callback()
    {
        //Arrange
        lock (Logged) Logged.Clear();
        Gpu.SetLogLevel(LogLevel.Error);
        Gpu.SetLogCallback(&OnLog, null);

        //Act
        try
        {
            using WebGpuDevice device = WebGpuDevice.Create();
            Gpu.BufferRelease(CreateInvalidBuffer(device.Device));
        }
        finally
        {
            Gpu.SetLogCallback(null, null);
            Gpu.SetLogLevel(LogLevel.Warn);
        }

        //Assert
        lock (Logged) Logged.Should().ContainSingle(entry => entry.Level == LogLevel.Error && entry.Message.Contains("without an uncaptured-error callback") && entry.Message.Contains("Validation"));
    }

    [Fact]
    public void an_error_on_a_device_without_a_callback_goes_to_the_trace_when_nobody_listens_to_the_log()
    {
        //Arrange
        NoticeListener listener = new NoticeListener();
        Trace.Listeners.Add(listener);

        //Act
        try
        {
            using WebGpuDevice device = WebGpuDevice.Create();
            Gpu.BufferRelease(CreateInvalidBuffer(device.Device));
            device.HasUncapturedErrorHandler.Should().BeFalse();
        }
        finally
        {
            Trace.Listeners.Remove(listener);
        }

        //Assert
        listener.Lines.Should().ContainSingle(line => line.StartsWith("CodeBrix.GraphicsCore: WebGPU Validation error"));
    }

    [Fact]
    public void the_applications_callback_and_a_fault_listener_both_hear_of_an_error()
    {
        //Arrange
        List<string> heard = new List<string>();
        using WebGpuDevice device = WebGpuDevice.Create(new WebGpuDeviceOptions { UncapturedError = (type, _) => heard.Add("application " + type) });
        using WebGpuFaultListener listener = WebGpuFaultListener.Attach(device.Device);
        listener.UncapturedError += (type, _) => heard.Add("listener " + type);

        //Act
        Gpu.BufferRelease(CreateInvalidBuffer(device.Device));

        //Assert
        heard.Should().Equal("application Validation", "listener Validation");
    }

    [Fact]
    public void a_render_pass_draws_what_it_should()
    {
        //Act
        ReadOnlySpan<uint> pixels = MemoryMarshal.Cast<byte, uint>(WebGpuScenes.triangles_with_depth());

        //Assert
        pixels[0].Should().Be(0xFFBF8040);
        pixels[(32 * 64) + 32].Should().Be(0xFF0000FF);
        pixels[(14 * 64) + 14].Should().Be(0x80FF0000);
    }

    private static ushort[] ClearAndRead(WebGpuDevice device, TextureFormat format, Color color)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = TextureUsage.RenderAttachment | TextureUsage.CopySrc,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = 128, Height = 4, DepthOrArrayLayers = 1 },
            Format = format,
            MipLevelCount = 1,
            SampleCount = 1,
        };
        Texture texture = Gpu.DeviceCreateTexture(device.Device, &descriptor);
        TextureView view = Gpu.TextureCreateView(texture, null);
        RenderPassColorAttachment attachment = new RenderPassColorAttachment { View = view, DepthSlice = Constants.DepthSliceUndefined, LoadOp = LoadOp.Clear, StoreOp = StoreOp.Store, ClearValue = color };
        RenderPassDescriptor passDescriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        BufferDescriptor bufferDescriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.CopyDst, Size = 1024 };
        Buffer buffer = Gpu.DeviceCreateBuffer(device.Device, &bufferDescriptor);
        CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(device.Device, null);
        RenderPassEncoder pass = Gpu.CommandEncoderBeginRenderPass(encoder, &passDescriptor);
        Gpu.RenderPassEncoderEnd(pass);
        Gpu.RenderPassEncoderRelease(pass);
        TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All };
        TexelCopyBufferInfo destination = new TexelCopyBufferInfo { Buffer = buffer, Layout = new TexelCopyBufferLayout { BytesPerRow = 256, RowsPerImage = 4 } };
        Gpu.CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &descriptor.Size);
        CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
        Gpu.QueueSubmit(device.Queue, 1, &commands);

        GpuSession.MapRead(device.Device, buffer, 1024).Should().Be(MapAsyncStatus.Success);
        ushort[] pixels = new ReadOnlySpan<ushort>(Gpu.BufferGetConstMappedRange(buffer, 0, 1024), 512).ToArray();
        Gpu.CommandBufferRelease(commands);
        Gpu.CommandEncoderRelease(encoder);
        Gpu.BufferRelease(buffer);
        Gpu.TextureViewRelease(view);
        Gpu.TextureRelease(texture);
        return pixels;
    }

    private static Buffer CreateInvalidBuffer(Device device)
    {
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.MapWrite, Size = 16 };
        return Gpu.DeviceCreateBuffer(device, &descriptor);
    }

    private static ErrorType ErrorOf(GpuSession session, string wgsl)
    {
        Gpu.DevicePushErrorScope(session.Device, ErrorFilter.Validation);
        Gpu.ShaderModuleRelease(session.CreateWgslModule(wgsl));
        return session.PopErrorScope().Type;
    }

    private void RequireGpu() => Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);

    private string RequestDevice(out Device device, params FeatureName[] features)
    {
        string message;
        fixed (FeatureName* required = features)
        {
            DeviceDescriptor descriptor = new DeviceDescriptor { RequiredFeatureCount = (nuint)features.Length, RequiredFeatures = required };
            device = GpuSession.RequestDevice(gpu.Instance, gpu.Adapter, &descriptor, out message);
        }

        return message;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnLog(LogLevel level, StringView message, void* userdata)
    {
        lock (Logged) Logged.Add((level, WgpuString.ToManaged(message)));
    }

    private sealed class NoticeListener : TraceListener
    {
        public List<string> Lines { get; } = new List<string>();

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
            lock (Lines) Lines.Add(message);
        }
    }
}
