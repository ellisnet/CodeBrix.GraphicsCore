using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// The CodeBrix WebGPU extras of the CodeBrixSkia library on a Linux Vulkan device: native getters, transitions, the
/// capability queries and the bounded poll.
/// </summary>
public unsafe class CodebrixExtrasTests : IClassFixture<GpuFixture>
{
    private readonly GpuSession gpu;

    public CodebrixExtrasTests(GpuFixture fixture)
    {
        gpu = fixture.Session;
    }

    private void RequireLinuxGpu()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The Vulkan extras are exercised on Linux.");
        Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);
    }

    private static List<string> Names(CodebrixName* names, nuint count)
    {
        List<string> result = new List<string>();
        for (nuint index = 0; index < count; index++) result.Add(WgpuString.ToManaged(names[index].Name));
        return result;
    }

    private Texture CreateTexture(TextureUsage usage)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = usage,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = 8, Height = 8, DepthOrArrayLayers = 1 },
            Format = TextureFormat.RGBA8Unorm,
            MipLevelCount = 1,
            SampleCount = 1,
        };
        return WebGpu.DeviceCreateTexture(gpu.Device, &descriptor);
    }

    [Fact]
    public void CodebrixDeviceGetBackend_reports_vulkan()
    {
        //Arrange
        RequireLinuxGpu();

        //Act
        BackendType backend = WebGpu.CodebrixDeviceGetBackend(gpu.Device);

        //Assert
        backend.Should().Be(BackendType.Vulkan);
    }

    [Fact]
    public void RunOnNativeQueue_is_refused_on_the_desktop()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        bool called = false;

        //Act
        Action act = () => WebGpu.RunOnNativeQueue(gpu.Device, () => called = true);

        //Assert
        act.Should().Throw<PlatformNotSupportedException>().WithMessage("*RunOnNativeQueue*");
        called.Should().BeFalse();
    }

    [Fact]
    public void CodebrixDeviceGetBackend_reports_undefined_for_a_null_device()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();

        //Act
        BackendType backend = WebGpu.CodebrixDeviceGetBackend(Device.Null);

        //Assert
        backend.Should().Be(BackendType.Undefined);
    }

    [Fact]
    public void CodebrixDeviceGetVulkanInfo_returns_the_vulkan_objects_and_extensions()
    {
        //Arrange
        RequireLinuxGpu();
        CodebrixVulkanDeviceInfo info = default;

        //Act
        Status status = WebGpu.CodebrixDeviceGetVulkanInfo(gpu.Device, &info);

        //Assert
        status.Should().Be(Status.Success);
        ((IntPtr)info.Instance).Should().NotBe(IntPtr.Zero);
        ((IntPtr)info.PhysicalDevice).Should().NotBe(IntPtr.Zero);
        ((IntPtr)info.Device).Should().NotBe(IntPtr.Zero);
        ((IntPtr)info.Queue).Should().NotBe(IntPtr.Zero);
        ((IntPtr)info.GetInstanceProcAddr).Should().NotBe(IntPtr.Zero);
        info.InstanceApiVersion.Should().BeGreaterThan(0u);
        info.QueueIndex.Should().Be(0u);
        AndroidLayer.Skip("the engine reports the enabled extensions.");
        Names(info.EnabledDeviceExtensions, info.EnabledDeviceExtensionCount).Should().BeEmpty("this engine does not report the enabled extensions");
        Names(info.EnabledInstanceExtensions, info.EnabledInstanceExtensionCount).Should().BeEmpty("this engine does not report the enabled extensions");
    }

    [Fact]
    public void CodebrixTextureGetVulkanInfo_returns_the_image()
    {
        //Arrange
        RequireLinuxGpu();
        Assert.SkipWhen(
            CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixTextureGetVulkanInfo") == CodebrixProcStatus.Unsupported,
            "The native library was built without the optional Dawn texture accessor (dawn-patches/0001).");
        Texture texture = CreateTexture(TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        CodebrixVulkanTextureInfo info = default;

        //Act
        Status status = WebGpu.CodebrixTextureGetVulkanInfo(texture, &info);

        //Assert
        status.Should().Be(Status.Success);
        ((IntPtr)info.Image).Should().NotBe(IntPtr.Zero);
        info.Format.Should().Be(37u);
        info.SampleCount.Should().Be(1u);
        WebGpu.TextureRelease(texture);
    }

    [Fact]
    public void CodebrixCommandEncoderTransitionTexture_refuses_a_state_the_usage_does_not_permit()
    {
        //Arrange
        RequireLinuxGpu();
        Texture texture = CreateTexture(TextureUsage.CopyDst);
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);

        //Act
        Status toCopyDst = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.CopyDst);
        Status toTarget = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.ColorTarget);
        Status toShader = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.ShaderResource);
        Status toUndefined = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.Undefined);

        //Assert
        toCopyDst.Should().Be(Status.Success);
        toTarget.Should().Be(Status.Error);
        toShader.Should().Be(Status.Error);
        toUndefined.Should().Be(Status.Error);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.TextureRelease(texture);
    }

    [Fact]
    public void CodebrixCommandEncoderTransitionTexture_succeeds_for_a_render_target()
    {
        //Arrange
        RequireLinuxGpu();
        Texture texture = CreateTexture(TextureUsage.RenderAttachment | TextureUsage.TextureBinding);
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);

        //Act
        Status toTarget = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.ColorTarget);
        Status toShader = WebGpu.CodebrixCommandEncoderTransitionTexture(encoder, texture, CodebrixTextureState.ShaderResource);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(gpu.Queue, 1, &commands);
        WebGpu.DevicePoll(gpu.Device, 1, null);

        //Assert
        toTarget.Should().Be(Status.Success);
        toShader.Should().Be(Status.Success);
        gpu.UncapturedErrors.Should().BeEmpty();
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.TextureRelease(texture);
    }

    [Fact]
    public void the_d3d12_and_metal_getters_refuse_a_vulkan_device()
    {
        //Arrange
        RequireLinuxGpu();
        CodebrixD3d12DeviceInfo d3d12 = default;

        //Act
        Status status = WebGpu.CodebrixDeviceGetD3d12Info(gpu.Device, &d3d12);
        void* metal = WebGpu.DeviceGetNativeMetalDevice(gpu.Device);

        //Assert
        status.Should().Be(Status.Error);
        ((IntPtr)d3d12.Device).Should().Be(IntPtr.Zero);
        ((IntPtr)metal).Should().Be(IntPtr.Zero);
    }

    // vkGetInstanceProcAddr(instance, "vkGetDeviceProcAddr"), then vkGetDeviceProcAddr(device, name).
    private static void* DeviceProcAddress(CodebrixVulkanDeviceInfo info, string name)
    {
        delegate* unmanaged<void*, byte*, void*> getInstanceProcAddr = (delegate* unmanaged<void*, byte*, void*>)info.GetInstanceProcAddr;
        byte[] getDevice = Encoding.ASCII.GetBytes("vkGetDeviceProcAddr\0");
        byte[] wanted = Encoding.ASCII.GetBytes(name + "\0");
        fixed (byte* getDeviceName = getDevice)
        fixed (byte* wantedName = wanted)
        {
            delegate* unmanaged<void*, byte*, void*> getDeviceProcAddr = (delegate* unmanaged<void*, byte*, void*>)getInstanceProcAddr(info.Instance, getDeviceName);
            return getDeviceProcAddr == null ? null : getDeviceProcAddr(info.Device, wantedName);
        }
    }

    [Fact]
    public void CodebrixDeviceGetVulkanInfo_reports_a_usable_device_and_the_instance_api_version()
    {
        //Arrange
        RequireLinuxGpu();
        CodebrixVulkanDeviceInfo info = default;
        WebGpu.CodebrixDeviceGetVulkanInfo(gpu.Device, &info).Should().Be(Status.Success);
        const uint Vulkan11 = (1u << 22) | (1u << 12);

        //Act
        void* core10 = DeviceProcAddress(info, "vkGetDeviceQueue");

        //Assert
        info.InstanceApiVersion.Should().BeGreaterThanOrEqualTo(Vulkan11, "Dawn needs Vulkan 1.1 or later");
        ((IntPtr)core10).Should().NotBe(IntPtr.Zero);
    }

    [Fact]
    public void the_create_texture_from_functions_return_null_with_this_engine()
    {
        AndroidLayer.Skip("the engine can wrap a Vulkan image.");
        //Arrange
        RequireLinuxGpu();
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = TextureUsage.TextureBinding,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = 8, Height = 8, DepthOrArrayLayers = 1 },
            Format = TextureFormat.RGBA8Unorm,
            MipLevelCount = 1,
            SampleCount = 1,
        };

        //Act
        Texture vulkan = WebGpu.CodebrixDeviceCreateTextureFromVulkanImage(gpu.Device, (void*)0x1000, &descriptor, CodebrixTextureState.ShaderResource);
        Texture d3d12 = WebGpu.CodebrixDeviceCreateTextureFromD3d12Resource(gpu.Device, (void*)0x1000, &descriptor, CodebrixTextureState.ShaderResource);
        Texture metal = WebGpu.CodebrixDeviceCreateTextureFromMetalTexture(gpu.Device, (void*)0x1000, &descriptor, CodebrixTextureState.ShaderResource);

        //Assert
        vulkan.IsNull.Should().BeTrue();
        d3d12.IsNull.Should().BeTrue();
        metal.IsNull.Should().BeTrue();
    }

    [Fact]
    public void GetDownlevelCapabilities_reports_a_compliant_vulkan_adapter()
    {
        //Arrange
        RequireLinuxGpu();

        //Act
        CodebrixDownlevelCapabilities capabilities = WebGpu.GetDownlevelCapabilities(gpu.Adapter);

        //Assert
        capabilities.Flags.HasFlag(CodebrixDownlevelFlags.ComputeShaders).Should().BeTrue();
        capabilities.Flags.HasFlag(CodebrixDownlevelFlags.FragmentWritableStorage).Should().BeTrue();
        capabilities.ShaderModel.Should().Be(CodebrixShaderModel.Sm5);
        capabilities.WebgpuCompliant.Should().Be(1u);
    }

    [Fact]
    public void CodebrixAdapterGetDownlevelCapabilities_refuses_a_null_adapter()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();
        CodebrixDownlevelCapabilities capabilities = default;

        //Act
        Status status = WebGpu.CodebrixAdapterGetDownlevelCapabilities(Adapter.Null, &capabilities);
        Action managed = () => WebGpu.GetDownlevelCapabilities(Adapter.Null);

        //Assert
        status.Should().Be(Status.Error);
        managed.Should().Throw<WgpuException>();
    }

    [Fact]
    public void GetTextureFormatFeatures_reports_rgba8_as_renderable_and_filterable()
    {
        //Arrange
        RequireLinuxGpu();

        //Act
        CodebrixTextureFormatFeatures rgba8 = WebGpu.GetTextureFormatFeatures(gpu.Adapter, TextureFormat.RGBA8Unorm);
        CodebrixTextureFormatFeatures float32 = WebGpu.GetTextureFormatFeatures(gpu.Adapter, TextureFormat.RGBA32Float);

        //Assert
        TextureUsage expected = TextureUsage.CopySrc | TextureUsage.CopyDst | TextureUsage.TextureBinding | TextureUsage.RenderAttachment;
        (rgba8.AllowedUsages & expected).Should().Be(expected);
        rgba8.Flags.HasFlag(CodebrixTextureFormatFeatureFlags.Filterable).Should().BeTrue();
        rgba8.Flags.HasFlag(CodebrixTextureFormatFeatureFlags.MultisampleX4).Should().BeTrue();
        rgba8.Flags.HasFlag(CodebrixTextureFormatFeatureFlags.Blendable).Should().BeTrue();
        float32.AllowedUsages.HasFlag(TextureUsage.StorageBinding).Should().BeTrue();
    }

    [Fact]
    public void CodebrixAdapterGetTextureFormatFeatures_refuses_an_unknown_format_without_ending_the_process()
    {
        //Arrange
        RequireLinuxGpu();
        CodebrixTextureFormatFeatures features = default;

        //Act
        Status unknown = WebGpu.CodebrixAdapterGetTextureFormatFeatures(gpu.Adapter, (TextureFormat)0x7FFF0000, &features);
        Status undefined = WebGpu.CodebrixAdapterGetTextureFormatFeatures(gpu.Adapter, TextureFormat.Undefined, &features);

        //Assert
        unknown.Should().Be(Status.Error);
        undefined.Should().Be(Status.Error);
    }

    [Fact]
    public void PollDevice_on_an_empty_queue_returns_QueueEmpty_quickly()
    {
        //Arrange
        RequireLinuxGpu();
        Stopwatch watch = Stopwatch.StartNew();

        //Act
        CodebrixPollResult waited = WebGpu.PollDevice(gpu.Device, true, TimeSpan.FromSeconds(5));
        CodebrixPollResult polled = WebGpu.PollDevice(gpu.Device, false, TimeSpan.Zero);

        //Assert
        waited.Should().Be(CodebrixPollResult.QueueEmpty);
        (polled == CodebrixPollResult.QueueEmpty || polled == CodebrixPollResult.Poll).Should().BeTrue();
        watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void PollDevice_waits_for_a_real_submission_index()
    {
        //Arrange
        RequireLinuxGpu();
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        ulong index = WebGpu.QueueSubmitForIndex(gpu.Queue, 1, &commands);
        CodebrixPollResult result = CodebrixPollResult.Error;

        //Act
        Status status = WebGpu.CodebrixDevicePoll(gpu.Device, 1, 5_000_000_000UL, &index, &result);

        //Assert
        status.Should().Be(Status.Success);
        (result == CodebrixPollResult.QueueEmpty || result == CodebrixPollResult.WaitSucceeded).Should().BeTrue();
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
    }

    [Fact]
    public void PollDevice_reports_a_foreign_submission_index_instead_of_ending_the_process()
    {
        //Arrange
        RequireLinuxGpu();
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        ulong index = WebGpu.QueueSubmitForIndex(gpu.Queue, 1, &commands);

        //Act
        CodebrixPollResult result = WebGpu.PollDevice(gpu.Device, true, TimeSpan.Zero, index + 1_000_000UL);
        CodebrixPollResult after = WebGpu.PollDevice(gpu.Device, true, TimeSpan.FromSeconds(5));

        //Assert
        result.Should().Be(CodebrixPollResult.InvalidSubmissionIndex);
        after.Should().Be(CodebrixPollResult.QueueEmpty, "the device is unaffected");
        gpu.UncapturedErrors.Should().BeEmpty();
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
    }

    [Fact]
    public void CodebrixDevicePoll_reports_a_null_device_as_an_error()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();
        CodebrixPollResult result = CodebrixPollResult.QueueEmpty;

        //Act
        Status status = WebGpu.CodebrixDevicePoll(Device.Null, 1, 0, null, &result);
        Status noResult = WebGpu.CodebrixDevicePoll(Device.Null, 0, 0, null, null);

        //Assert
        status.Should().Be(Status.Error);
        result.Should().Be(CodebrixPollResult.Error);
        noResult.Should().Be(Status.Error);
    }
}
