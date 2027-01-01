using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Shaders in SPIR-V are refused wherever they come in: the module is in error, the error says what to do, and nobody reads
/// the words. Some of them would end the process in the shader compiler.
/// </summary>
public sealed unsafe class SpirVRefusalTests : IClassFixture<GpuFixture>
{
    private readonly GpuSession gpu;

    public SpirVRefusalTests(GpuFixture fixture) => gpu = fixture.Session;

    public enum Way
    {
        Chained,
        ChainedBehindOptions,
        ChainedBeforeOptions,
        DawnsOwnStruct,
        SpirVFunction,
        TrustedFunction,
    }

    public static readonly TheoryData<Way> Ways = new TheoryData<Way>(Enum.GetValues<Way>());

    // The words are at an address that cannot be read. Whoever looks at them ends the process.
    [Theory]
    [MemberData(nameof(Ways))]
    public void a_module_is_refused_without_reading_it(Way way)
    {
        //Arrange
        RequireGpu();
        gpu.ClearUncapturedErrors();
        WebGpu.DevicePushErrorScope(gpu.Device, ErrorFilter.Validation);

        //Act
        ShaderModule module = Create(way, (uint*)4096, 1000);
        (PopErrorScopeStatus Status, ErrorType Type, string Message) error = gpu.PopErrorScope();

        //Assert
        module.IsNull.Should().BeFalse("a shader that does not compile gives a module as well");
        error.Type.Should().Be(ErrorType.Validation);
        error.Message.Should().Contain(SpirVRefusal.Message);
        gpu.UncapturedErrors.Should().BeEmpty();
        WebGpu.ShaderModuleRelease(module);
    }

    [Fact]
    public void a_refused_module_fails_like_one_that_does_not_compile()
    {
        //Arrange
        RequireGpu();
        gpu.ClearUncapturedErrors();
        ShaderModule module;

        //Act
        fixed (uint* words = WgslSources.EmptyComputeSpirV) module = Create(Way.Chained, words, WgslSources.EmptyComputeSpirV.Length);
        WebGpu.DevicePushErrorScope(gpu.Device, ErrorFilter.Validation);
        ComputePipeline pipeline = gpu.CreateComputePipeline(module, PipelineLayout.Null);
        (PopErrorScopeStatus Status, ErrorType Type, string Message) error = gpu.PopErrorScope();
        ShaderModule wgsl = gpu.CreateWgslModule(WgslSources.DoubleEveryElement);
        WebGpu.InstanceProcessEvents(gpu.Instance);

        //Assert
        gpu.UncapturedErrors.Should().ContainSingle("the first one had no scope").Which.Message.Should().Contain(SpirVRefusal.Message);
        error.Type.Should().Be(ErrorType.Validation);
        wgsl.IsNull.Should().BeFalse();
        WebGpu.ComputePipelineRelease(pipeline);
        WebGpu.ShaderModuleRelease(module);
        WebGpu.ShaderModuleRelease(wgsl);
    }

    [Fact]
    public void a_missing_descriptor_gives_no_module()
    {
        //Arrange
        RequireGpu();

        //Act + Assert
        WebGpu.DeviceCreateShaderModuleSpirV(gpu.Device, null).IsNull.Should().BeTrue();
    }

    [Fact]
    public void the_feature_is_not_offered()
    {
        //Arrange
        RequireGpu();
        SupportedInstanceFeatures features = default;
        SupportedInstanceFeatures again = default;

        //Act
        WebGpu.GetInstanceFeatures(&features);
        InstanceFeatureName[] listed = new ReadOnlySpan<InstanceFeatureName>(features.Features, (int)features.FeatureCount).ToArray();
        WebGpu.SupportedInstanceFeaturesFreeMembers(features);
        WebGpu.GetInstanceFeatures(&again);

        //Assert
        listed.Should().Contain(InstanceFeatureName.MultipleDevicesPerAdapter).And.NotContain(InstanceFeatureName.ShaderSourceSPIRV);
        new ReadOnlySpan<InstanceFeatureName>(again.Features, (int)again.FeatureCount).ToArray().Should().Equal(listed);
        WebGpu.HasInstanceFeature(InstanceFeatureName.ShaderSourceSPIRV).Should().Be(0u);
        listed.Should().OnlyContain(feature => WebGpu.HasInstanceFeature(feature) != 0);
    }

    // Its modules are refused one by one, with the message.
    [Fact]
    public void an_instance_that_asks_for_the_feature_is_made()
    {
        //Arrange
        RequireGpu();
        InstanceFeatureName feature = InstanceFeatureName.ShaderSourceSPIRV;
        InstanceDescriptor descriptor = new InstanceDescriptor { RequiredFeatureCount = 1, RequiredFeatures = &feature };

        //Act
        Instance instance = WebGpu.CreateInstance(&descriptor);

        //Assert
        instance.IsNull.Should().BeFalse();
        WebGpu.InstanceRelease(instance);
    }

    // Native code of an application has the addresses of the functions, which are not those of the managed code.
    [Theory]
    [MemberData(nameof(Ways))]
    public void the_native_library_refuses_a_module_with_the_same_message(Way way)
    {
        //Arrange
        RequireGpu();
        gpu.ClearUncapturedErrors();
        WebGpu.DevicePushErrorScope(gpu.Device, ErrorFilter.Validation);

        //Act
        ShaderModule module;
        fixed (uint* words = WgslSources.EmptyComputeSpirV) module = Create(way, words, WgslSources.EmptyComputeSpirV.Length, native: true);
        (PopErrorScopeStatus Status, ErrorType Type, string Message) error = gpu.PopErrorScope();

        //Assert
        module.IsNull.Should().BeFalse();
        error.Type.Should().Be(ErrorType.Validation);
        error.Message.Should().Contain(SpirVRefusal.Message);
        WebGpu.ShaderModuleRelease(module);
    }

    [Fact]
    public void the_native_library_does_not_offer_the_feature()
    {
        //Arrange
        RequireDesktopLibrary();
        SupportedInstanceFeatures features = default;

        //Act
        ((delegate* unmanaged[Cdecl]<SupportedInstanceFeatures*, void>)Function("wgpuGetInstanceFeatures"))(&features);
        uint has = ((delegate* unmanaged[Cdecl]<InstanceFeatureName, uint>)Function("wgpuHasInstanceFeature"))(InstanceFeatureName.ShaderSourceSPIRV);
        uint hasOther = ((delegate* unmanaged[Cdecl]<InstanceFeatureName, uint>)Function("wgpuHasInstanceFeature"))(InstanceFeatureName.TimedWaitAny);

        //Assert
        new ReadOnlySpan<InstanceFeatureName>(features.Features, (int)features.FeatureCount).ToArray()
            .Should().Contain(InstanceFeatureName.TimedWaitAny).And.NotContain(InstanceFeatureName.ShaderSourceSPIRV);
        (has, hasOther).Should().Be((0u, 1u));
    }

    private void RequireGpu() => Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);

    private void RequireDesktopLibrary()
    {
        RequireGpu();
        Assert.SkipWhen(NativeBackend.Current.GetType().Name == "AndroidBackend", "The Android library has no native code of its own.");
    }

    private ShaderModule Create(Way way, uint* words, int count, bool native = false)
    {
        ShaderModuleSPIRVOptionsDescriptor options = default;
        options.Chain.SType = ShaderModuleSPIRVOptionsDescriptor.StructType;
        ShaderSourceSPIRV source = new ShaderSourceSPIRV { CodeSize = (uint)count, Code = words };
        source.Chain.SType = way == Way.DawnsOwnStruct ? (SType)0x00050053 : ShaderSourceSPIRV.StructType;
        ShaderModuleDescriptor descriptor = new ShaderModuleDescriptor { NextInChain = &source.Chain };
        if (way == Way.ChainedBeforeOptions) source.Chain.Next = &options.Chain;
        if (way == Way.ChainedBehindOptions)
        {
            options.Chain.Next = &source.Chain;
            descriptor.NextInChain = &options.Chain;
        }

        ShaderModuleDescriptorSpirV spirv = new ShaderModuleDescriptorSpirV { SourceSize = (uint)count, Source = words };
        return (way, native) switch
        {
            (Way.SpirVFunction, false) => WebGpu.DeviceCreateShaderModuleSpirV(gpu.Device, &spirv),
            (Way.SpirVFunction, true) => ((delegate* unmanaged[Cdecl]<Device, ShaderModuleDescriptorSpirV*, ShaderModule>)Function("wgpuDeviceCreateShaderModuleSpirV"))(gpu.Device, &spirv),
            (Way.TrustedFunction, false) => WebGpu.DeviceCreateShaderModuleTrusted(gpu.Device, &descriptor, ShaderRuntimeChecks.None),
            (Way.TrustedFunction, true) => ((delegate* unmanaged[Cdecl]<Device, ShaderModuleDescriptor*, ShaderRuntimeChecks, ShaderModule>)Function("wgpuDeviceCreateShaderModuleTrusted"))(gpu.Device, &descriptor, ShaderRuntimeChecks.None),
            (_, false) => WebGpu.DeviceCreateShaderModule(gpu.Device, &descriptor),
            (_, true) => ((delegate* unmanaged[Cdecl]<Device, ShaderModuleDescriptor*, ShaderModule>)Function("wgpuDeviceCreateShaderModule"))(gpu.Device, &descriptor),
        };
    }

    private static void* Function(string name)
    {
        using WgpuUtf8String text = new WgpuUtf8String(name);
        return WebGpu.GetProcAddress(text.View);
    }
}
