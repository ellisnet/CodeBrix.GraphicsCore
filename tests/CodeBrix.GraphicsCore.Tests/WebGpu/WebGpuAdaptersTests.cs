using System;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>Choosing an adapter for a render path on an instance the caller created.</summary>
public unsafe class WebGpuAdaptersTests
{
    [Fact]
    public void RequestAdapter_rejects_a_null_instance()
    {
        //Arrange
        Action act = () => WebGpuAdapters.RequestAdapter(Instance.Null, WebGpuRenderPath.GpuAuto, default, out _);

        //Act + Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TryRequestAdapter_reports_a_null_instance()
    {
        //Act
        bool found = WebGpuAdapters.TryRequestAdapter(Instance.Null, WebGpuRenderPath.Cpu, default, out Adapter adapter, out _, out string reason);

        //Assert
        found.Should().BeFalse();
        adapter.IsNull.Should().BeTrue();
        reason.Should().Contain("null");
    }

    [Fact]
    public void GetActiveRenderPath_of_a_null_adapter_is_Gpu()
        => WebGpuAdapters.GetActiveRenderPath(Adapter.Null).Should().Be(WebGpuActiveRenderPath.Gpu);

    [Fact]
    public void RequestAdapter_on_Cpu_returns_a_software_adapter()
    {
        //Arrange
        AdapterInventory.RequireSoftware();
        Instance instance = CreateInstance();

        //Act
        Adapter adapter = WebGpuAdapters.RequestAdapter(instance, WebGpuRenderPath.Cpu, default, out WebGpuActiveRenderPath active);
        WebGpuAdapterDescription description = WebGpuAdapterDescription.FromAdapter(adapter);
        WebGpuActiveRenderPath reported = WebGpuAdapters.GetActiveRenderPath(adapter);
        WebGpu.AdapterRelease(adapter);
        WebGpu.InstanceRelease(instance);

        //Assert
        active.Should().Be(WebGpuActiveRenderPath.Cpu);
        reported.Should().Be(WebGpuActiveRenderPath.Cpu);
        description.IsSoftware.Should().BeTrue();
    }

    [Fact]
    public void RequestAdapter_ignores_ForceFallbackAdapter_in_the_options()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        Instance instance = CreateInstance();
        RequestAdapterOptions options = new RequestAdapterOptions { ForceFallbackAdapter = 1 };

        //Act
        Adapter adapter = WebGpuAdapters.RequestAdapter(instance, WebGpuRenderPath.GpuNoFallback, options, out WebGpuActiveRenderPath active);
        WebGpuAdapterDescription description = WebGpuAdapterDescription.FromAdapter(adapter);
        WebGpu.AdapterRelease(adapter);
        WebGpu.InstanceRelease(instance);

        //Assert
        active.Should().Be(WebGpuActiveRenderPath.Gpu);
        description.IsSoftware.Should().BeFalse();
    }

    [Fact]
    public void RequestAdapter_throws_WgpuException_naming_a_backend_the_platform_lacks()
    {
        //Arrange
        AdapterInventory.RequireHardware();
        BackendType missing = OperatingSystem.IsMacOS() ? BackendType.D3D12 : BackendType.Metal;
        Instance instance = CreateInstance();
        RequestAdapterOptions options = new RequestAdapterOptions { BackendType = missing };

        //Act
        Action act = () => WebGpuAdapters.RequestAdapter(instance, WebGpuRenderPath.GpuAuto, options, out _);

        //Assert
        try
        {
            act.Should().Throw<WgpuException>().WithMessage("*" + missing + " backend*");
        }
        finally
        {
            WebGpu.InstanceRelease(instance);
        }
    }

    private static Instance CreateInstance()
    {
        CodeBrixWebGpuNative.EnsureLoaded();
        InstanceExtras extras = new InstanceExtras { Backends = GpuSession.PlatformBackend };
        extras.Chain.SType = InstanceExtras.StructType;
        InstanceDescriptor descriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
        return WebGpu.CreateInstance(&descriptor);
    }
}
