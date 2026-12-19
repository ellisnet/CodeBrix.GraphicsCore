using System;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// <c>wgpuQueueGetNativeMetalCommandQueue</c>: a Metal function, so on the Linux native it needs a backend the
/// library is built without and returns NULL. The GPU test skips, with the reason, when the machine has no adapter.
/// </summary>
public unsafe class MetalCommandQueueTests : IClassFixture<GpuFixture>
{
    private readonly GpuSession gpu;

    public MetalCommandQueueTests(GpuFixture fixture)
    {
        gpu = fixture.Session;
    }

    [Fact]
    public void QueueGetNativeMetalCommandQueue_is_a_Metal_function_in_the_proc_status_table()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The Linux native is built without Metal.");
        NativeLibraryPresence.RequireNative();

        //Act
        CodebrixProcStatus status = CodeBrixWebGpuNative.GetProcStatus("wgpuQueueGetNativeMetalCommandQueue");

        //Assert
        status.Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
    }

    [Fact]
    public void QueueGetNativeMetalCommandQueue_is_null_off_Metal()
    {
        //Arrange
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "The device is on Metal here.");
        Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);

        //Act
        void* metalQueue = WebGpu.QueueGetNativeMetalCommandQueue(gpu.Queue);

        //Assert
        ((IntPtr)metalQueue).Should().Be(IntPtr.Zero);
    }
}
