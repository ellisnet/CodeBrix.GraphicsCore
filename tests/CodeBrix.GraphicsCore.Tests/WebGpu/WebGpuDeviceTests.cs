using System;
using System.Collections.Concurrent;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>The ready-made instance, adapter and device on a render path.</summary>
public class WebGpuDeviceTests
{
    [Fact]
    public void Create_on_GpuAuto_runs_on_the_hardware_GPU_when_there_is_one()
    {
        //Arrange
        AdapterInventory.RequireHardware();

        //Act
        using WebGpuDevice device = WebGpuDevice.Create();

        //Assert
        device.RenderPath.Should().Be(WebGpuRenderPath.GpuAuto);
        device.ActiveRenderPath.Should().Be(WebGpuActiveRenderPath.Gpu);
        device.AdapterInfo.IsSoftware.Should().BeFalse();
        device.Instance.IsNull.Should().BeFalse();
        device.Adapter.IsNull.Should().BeFalse();
        device.Device.IsNull.Should().BeFalse();
        device.Queue.IsNull.Should().BeFalse();
        device.Backend.Should().Be(GpuSession.ExpectedBackendType);
    }

    [Fact]
    public void Create_on_GpuNoFallback_runs_on_the_hardware_GPU_when_there_is_one()
    {
        //Arrange
        AdapterInventory.RequireHardware();

        //Act
        using WebGpuDevice device = WebGpuDevice.Create(WebGpuRenderPath.GpuNoFallback);

        //Assert
        device.ActiveRenderPath.Should().Be(WebGpuActiveRenderPath.Gpu);
        device.AdapterInfo.AdapterType.Should().NotBe(AdapterType.CPU);
    }

    [Fact]
    public void Create_on_Cpu_runs_on_the_software_adapter_even_beside_a_GPU()
    {
        //Arrange
        AdapterInventory.RequireSoftware();

        //Act
        using WebGpuDevice device = WebGpuDevice.Create(WebGpuRenderPath.Cpu);

        //Assert
        device.RenderPath.Should().Be(WebGpuRenderPath.Cpu);
        device.ActiveRenderPath.Should().Be(WebGpuActiveRenderPath.Cpu);
        device.AdapterInfo.AdapterType.Should().Be(AdapterType.CPU);
        device.AdapterInfo.IsSoftware.Should().BeTrue();
        device.Backend.Should().Be(GpuSession.ExpectedBackendType);
        device.Device.IsNull.Should().BeFalse();
        device.Queue.IsNull.Should().BeFalse();
    }

    [Fact]
    public unsafe void Create_on_Cpu_gives_a_device_that_runs_work()
    {
        //Arrange
        AdapterInventory.RequireSoftware();
        using WebGpuDevice device = WebGpuDevice.Create(WebGpuRenderPath.Cpu);
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.CopyDst | BufferUsage.MapRead, Size = 16 };
        Buffer buffer = WebGpu.DeviceCreateBuffer(device.Device, &descriptor);
        uint[] values = { 1, 2, 3, 4 };

        //Act
        fixed (uint* data = values) WebGpu.QueueWriteBuffer(device.Queue, buffer, 0, data, 16);
        CodebrixPollResult result = WebGpu.PollDevice(device.Device, true, TimeSpan.FromSeconds(30));
        WebGpu.BufferRelease(buffer);

        //Assert
        buffer.IsNull.Should().BeFalse();
        result.Should().NotBe(CodebrixPollResult.Error);
    }

    [Fact]
    public void Create_rejects_a_render_path_that_is_not_defined()
    {
        //Arrange
        Action act = () => WebGpuDevice.Create((WebGpuRenderPath)42);

        //Act + Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TryCreate_reports_a_render_path_that_is_not_defined()
    {
        //Act
        bool created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions { RenderPath = (WebGpuRenderPath)42 }, out WebGpuDevice device, out string reason);

        //Assert
        created.Should().BeFalse();
        device.Should().BeNull();
        reason.Should().Contain("42");
    }

    [Fact]
    public void TryCreate_reports_a_backend_the_platform_lacks()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        InstanceBackend missing = OperatingSystem.IsMacOS() ? InstanceBackend.DX12 : InstanceBackend.Metal;

        //Act
        bool created = WebGpuDevice.TryCreate(new WebGpuDeviceOptions { Backends = missing }, out WebGpuDevice device, out string reason);

        //Assert
        created.Should().BeFalse();
        device.Should().BeNull();
        reason.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Dispose_releases_the_handles_and_is_safe_twice()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        WebGpuDevice device = WebGpuDevice.Create();

        //Act
        device.Dispose();
        device.Dispose();

        //Assert
        device.IsDisposed.Should().BeTrue();
        device.Device.IsNull.Should().BeTrue();
        device.Queue.IsNull.Should().BeTrue();
        device.Adapter.IsNull.Should().BeTrue();
        device.Instance.IsNull.Should().BeTrue();
        device.Backend.Should().Be(BackendType.Undefined);
        device.ToString().Should().EndWith("(disposed)");
    }

    [Fact]
    public unsafe void UncapturedError_receives_errors_no_scope_catches()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        ConcurrentQueue<(ErrorType Type, string Message)> errors = new ConcurrentQueue<(ErrorType, string)>();
        using WebGpuDevice device = WebGpuDevice.Create(new WebGpuDeviceOptions { UncapturedError = (type, message) => errors.Enqueue((type, message)) });
        BufferDescriptor invalid = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.MapWrite, Size = 16 };

        //Act
        Buffer buffer = WebGpu.DeviceCreateBuffer(device.Device, &invalid);
        WebGpu.PollDevice(device.Device, true, TimeSpan.FromSeconds(30));
        WebGpu.InstanceProcessEvents(device.Instance);
        WebGpu.BufferRelease(buffer);

        //Assert
        device.HasUncapturedErrorHandler.Should().BeTrue();
        errors.Should().NotBeEmpty();
        errors.TryPeek(out (ErrorType Type, string Message) first).Should().BeTrue();
        first.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void HasUncapturedErrorHandler_is_false_without_a_handler()
    {
        //Arrange
        AdapterInventory.RequireHardware();

        //Act
        using WebGpuDevice device = WebGpuDevice.Create();

        //Assert
        device.HasUncapturedErrorHandler.Should().BeFalse();
    }

    [Fact]
    public void DeviceLost_is_reported_when_the_device_is_destroyed()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        ConcurrentQueue<DeviceLostReason> reasons = new ConcurrentQueue<DeviceLostReason>();
        using WebGpuDevice device = WebGpuDevice.Create(new WebGpuDeviceOptions { DeviceLost = (reason, message) => reasons.Enqueue(reason) });

        //Act
        WebGpu.DeviceDestroy(device.Device);
        WebGpu.InstanceProcessEvents(device.Instance);

        //Assert
        device.IsLost.Should().BeTrue();
        device.LostReason.Should().StartWith("Destroyed");
        reasons.Should().Contain(DeviceLostReason.Destroyed);
    }

    [Fact]
    public void Dispose_while_somebody_else_holds_the_device_is_not_a_loss()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        ConcurrentQueue<DeviceLostReason> reasons = new ConcurrentQueue<DeviceLostReason>();
        WebGpuDevice device = WebGpuDevice.Create(new WebGpuDeviceOptions { DeviceLost = (reason, message) => reasons.Enqueue(reason) });
        Device held = device.Device;
        WebGpu.DeviceAddRef(held);

        //Act
        device.Dispose();

        //Assert
        device.IsLost.Should().BeFalse();
        reasons.Should().BeEmpty();
        WebGpu.DeviceRelease(held);
    }

    [Fact]
    public void ToString_names_the_active_render_path_and_the_adapter()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        using WebGpuDevice device = WebGpuDevice.Create();

        //Act
        string text = device.ToString();

        //Assert
        text.Should().StartWith("WebGpuDevice Gpu ");
        text.Should().Contain(device.AdapterInfo.Name);
    }
}
