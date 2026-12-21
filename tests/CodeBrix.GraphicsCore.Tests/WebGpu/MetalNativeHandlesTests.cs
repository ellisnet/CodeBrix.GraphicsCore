using System;
using System.Runtime.InteropServices;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// The Metal handle getters of the macOS native (<c>wgpuDeviceGetNativeMetalDevice</c>,
/// <c>wgpuQueueGetNativeMetalCommandQueue</c>, <c>wgpuTextureGetNativeMetalTexture</c>; Dawn patch 0004): on a Metal
/// device each returns the borrowed Objective-C object, checked through the Objective-C runtime (it conforms to the
/// Metal protocol, and the queue and texture name the same MTLDevice). macOS only; skipped elsewhere and when the
/// machine has no adapter.
/// </summary>
public unsafe class MetalNativeHandlesTests : IClassFixture<GpuFixture>
{
    private readonly GpuSession gpu;

    public MetalNativeHandlesTests(GpuFixture fixture)
    {
        gpu = fixture.Session;
    }

    private void RequireMacGpu()
    {
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "The Metal handle getters are exercised on macOS.");
        Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);
    }

    private Texture CreateTexture()
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Usage = TextureUsage.RenderAttachment | TextureUsage.TextureBinding,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = 8, Height = 8, DepthOrArrayLayers = 1 },
            Format = TextureFormat.RGBA8Unorm,
            MipLevelCount = 1,
            SampleCount = 1,
        };
        return WebGpu.DeviceCreateTexture(gpu.Device, &descriptor);
    }

    [Fact]
    public void GetProcStatus_resolves_the_backends_of_the_macos_build()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsMacOS(), "The macOS native compiles Metal, not Vulkan or Direct3D 12.");
        NativeLibraryPresence.RequireNative();

        //Assert
        CodeBrixWebGpuNative.GetProcStatus("wgpuDeviceGetNativeMetalDevice").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuQueueGetNativeMetalCommandQueue").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuTextureGetNativeMetalTexture").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetVulkanInfo").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetD3d12Info").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
    }

    [Fact]
    public void CodebrixDeviceGetBackend_reports_metal()
    {
        //Arrange
        RequireMacGpu();

        //Act
        BackendType backend = WebGpu.CodebrixDeviceGetBackend(gpu.Device);

        //Assert
        backend.Should().Be(BackendType.Metal);
    }

    [Fact]
    public void DeviceGetNativeMetalDevice_returns_an_MTLDevice()
    {
        //Arrange
        RequireMacGpu();

        //Act
        IntPtr device = (IntPtr)WebGpu.DeviceGetNativeMetalDevice(gpu.Device);

        //Assert
        device.Should().NotBe(IntPtr.Zero);
        ObjectiveC.ConformsTo(device, "MTLDevice").Should().BeTrue();
        ((IntPtr)WebGpu.DeviceGetNativeMetalDevice(gpu.Device)).Should().Be(device);
    }

    [Fact]
    public void QueueGetNativeMetalCommandQueue_returns_an_MTLCommandQueue_of_the_device()
    {
        //Arrange
        RequireMacGpu();
        IntPtr device = (IntPtr)WebGpu.DeviceGetNativeMetalDevice(gpu.Device);

        //Act
        IntPtr queue = (IntPtr)WebGpu.QueueGetNativeMetalCommandQueue(gpu.Queue);

        //Assert
        queue.Should().NotBe(IntPtr.Zero);
        ObjectiveC.ConformsTo(queue, "MTLCommandQueue").Should().BeTrue();
        ObjectiveC.Device(queue).Should().Be(device);
    }

    [Fact]
    public void TextureGetNativeMetalTexture_returns_an_MTLTexture_until_the_texture_is_destroyed()
    {
        //Arrange
        RequireMacGpu();
        IntPtr device = (IntPtr)WebGpu.DeviceGetNativeMetalDevice(gpu.Device);
        Texture texture = CreateTexture();

        //Act
        IntPtr metal = (IntPtr)WebGpu.TextureGetNativeMetalTexture(texture);
        bool conforms = ObjectiveC.ConformsTo(metal, "MTLTexture");
        IntPtr owner = ObjectiveC.Device(metal);
        WebGpu.TextureDestroy(texture);
        IntPtr destroyed = (IntPtr)WebGpu.TextureGetNativeMetalTexture(texture);
        WebGpu.TextureRelease(texture);

        //Assert
        metal.Should().NotBe(IntPtr.Zero);
        conforms.Should().BeTrue();
        owner.Should().Be(device);
        destroyed.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void the_vulkan_and_d3d12_getters_refuse_a_metal_device()
    {
        //Arrange
        RequireMacGpu();
        CodebrixVulkanDeviceInfo vulkan = default;
        CodebrixD3d12DeviceInfo d3d12 = default;

        //Act
        Status vulkanStatus = WebGpu.CodebrixDeviceGetVulkanInfo(gpu.Device, &vulkan);
        Status d3d12Status = WebGpu.CodebrixDeviceGetD3d12Info(gpu.Device, &d3d12);

        //Assert
        vulkanStatus.Should().Be(Status.Error);
        d3d12Status.Should().Be(Status.Error);
    }

    [Fact]
    public void the_metal_getters_return_null_for_null_handles()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();

        //Act
        IntPtr device = (IntPtr)WebGpu.DeviceGetNativeMetalDevice(Device.Null);
        IntPtr queue = (IntPtr)WebGpu.QueueGetNativeMetalCommandQueue(Queue.Null);
        IntPtr texture = (IntPtr)WebGpu.TextureGetNativeMetalTexture(Texture.Null);

        //Assert
        device.Should().Be(IntPtr.Zero);
        queue.Should().Be(IntPtr.Zero);
        texture.Should().Be(IntPtr.Zero);
    }

    // Just enough of the Objective-C runtime to check what an object is: [object conformsToProtocol:] and
    // [object device] (MTLCommandQueue and MTLTexture both have a device property).
    private static class ObjectiveC
    {
        private const string Library = "/usr/lib/libobjc.A.dylib";

        public static bool ConformsTo(IntPtr instance, string protocolName)
        {
            IntPtr protocol = objc_getProtocol(protocolName);
            protocol.Should().NotBe(IntPtr.Zero, "the Objective-C runtime knows the {0} protocol", protocolName);
            return instance != IntPtr.Zero && objc_msgSend_bool(instance, sel_registerName("conformsToProtocol:"), protocol) != 0;
        }

        public static IntPtr Device(IntPtr instance) => objc_msgSend_id(instance, sel_registerName("device"));

        [DllImport(Library)]
        private static extern IntPtr objc_getProtocol(string name);

        [DllImport(Library)]
        private static extern IntPtr sel_registerName(string name);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern byte objc_msgSend_bool(IntPtr receiver, IntPtr selector, IntPtr argument);

        [DllImport(Library, EntryPoint = "objc_msgSend")]
        private static extern IntPtr objc_msgSend_id(IntPtr receiver, IntPtr selector);
    }
}
