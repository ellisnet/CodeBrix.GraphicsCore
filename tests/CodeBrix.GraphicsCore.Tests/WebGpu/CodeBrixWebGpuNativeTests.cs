using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

public class CodeBrixWebGpuNativeTests
{
    [Fact]
    public void EnsureLoaded_loads_the_native_library()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        CodeBrixWebGpuNative.EnsureLoaded();

        //Assert
        CodeBrixWebGpuNative.LoadedPath.Should().NotBeNullOrEmpty();
        File.Exists(CodeBrixWebGpuNative.LoadedPath).Should().BeTrue();
    }

    [Fact]
    public void ApiVersion_is_the_generated_contract_version()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        uint version = CodeBrixWebGpuNative.ApiVersion;

        //Assert
        version.Should().Be(5u);
        version.Should().Be(CodeBrixWebGpuNative.ExpectedApiVersion);
    }

    [Fact]
    public void ExpectedApiVersion_is_5()
        => CodeBrixWebGpuNative.ExpectedApiVersion.Should().Be(5u);

    [Fact]
    public void PackedLibraryVersion_is_skia_milestone_159()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        uint packed = CodeBrixWebGpuNative.PackedLibraryVersion;

        //Assert
        packed.Should().Be(0x9F000000u);
    }

    [Fact]
    public void LibraryVersion_unpacks_the_packed_value()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        Version version = CodeBrixWebGpuNative.LibraryVersion;

        //Assert
        version.Should().Be(new Version(159, 0, 0, 0));
    }

    [Theory]
    [InlineData(0x9F000000u, "159.0.0.0")]
    [InlineData(0x1D000101u, "29.0.1.1")]
    [InlineData(0x04010000u, "4.1.0.0")]
    [InlineData(0xFFFFFFFFu, "255.255.255.255")]
    public void UnpackVersion_reads_one_byte_per_part(uint packed, string expected)
        => CodeBrixWebGpuNative.UnpackVersion(packed).Should().Be(Version.Parse(expected));

    [Fact]
    public void BuildInfo_reports_every_field()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        WgpuBuildInfo info = CodeBrixWebGpuNative.BuildInfo;

        //Assert
        info.ApiVersion.Should().Be(5u);
        info.WgpuNativeVersion.Should().StartWith("Dawn ");
        info.WgpuCoreVersion.Should().StartWith("Skia m159 ");
        info.Backends.Should().NotBeNullOrEmpty();
        info.TargetTriple.Should().NotBeNullOrEmpty();
        info.Profile.Should().NotBeNullOrEmpty();
        info.Patches.Should().NotBeNull();
    }

    [Fact]
    public void BuildInfo_lists_vulkan_on_linux()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Linux builds enable Vulkan; other platforms differ.");
        NativeLibraryPresence.RequireNative();

        //Act
        string backends = CodeBrixWebGpuNative.BuildInfo.Backends;

        //Assert
        backends.Split(',').Should().Contain("vulkan");
    }

    [Fact]
    public void CheckStructLayouts_matches_every_generated_struct()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        IReadOnlyList<StructLayoutCheck> checks = CodeBrixWebGpuNative.CheckStructLayouts();

        //Assert
        checks.Should().HaveCount(CodeBrixWebGpuNative.ManagedStructLayouts().Count);
        checks.Where(check => !check.Matches).Select(check => check.Managed.CName + " " + check.Managed + " vs " + check.Native)
            .Should().BeEmpty();
    }

    [Fact]
    public void ManagedStructLayouts_covers_the_core_extension_and_codebrix_structs()
        => CodeBrixWebGpuNative.ManagedStructLayouts().Select(layout => layout.CName).Should().Contain(new[]
        {
            "WGPUStringView", "WGPUChainedStruct", "WGPUTextureDescriptor", "WGPURequestAdapterCallbackInfo",
            "WGPUInstanceExtras", "WGPUNativeDisplayHandle", "WGPUCodebrixVulkanDeviceInfo", "WGPUCodebrixName",
        });

    [Fact]
    public void ManagedStructLayouts_has_no_struct_of_a_dropped_feature()
        => CodeBrixWebGpuNative.ManagedStructLayouts().Select(layout => layout.CName).Should().NotContain(new[]
        {
            "WGPUShaderSourceGLSL", "WGPUShaderDefine", "WGPUGlobalReport", "WGPUHubReport", "WGPURegistryReport",
            "WGPUQuerySetDescriptorExtras", "WGPUPrimitiveStateExtras", "WGPUBindGroupEntryExtras",
            "WGPUBindGroupLayoutEntryExtras", "WGPUImageSubresourceRange", "WGPUCodebrixVulkanAdoptDescriptor",
            "WGPUCodebrixVulkanAdoptRequirements", "WGPUCodebrixPipelineCacheDescriptor",
        });

    [Fact]
    public void NativeStructLayout_returns_null_for_an_unknown_name()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        StructLayoutInfo? layout = CodeBrixWebGpuNative.NativeStructLayout("WGPUNoSuchStruct");

        //Assert
        layout.Should().BeNull();
    }

    [Fact]
    public void NativeStructLayout_reports_the_string_view()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        StructLayoutInfo? layout = CodeBrixWebGpuNative.NativeStructLayout("WGPUStringView");

        //Assert
        layout.Should().Be(new StructLayoutInfo("WGPUStringView", IntPtr.Size * 2, IntPtr.Size));
    }

    [Fact]
    public void VerifyStructLayouts_does_not_throw()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        Action act = CodeBrixWebGpuNative.VerifyStructLayouts;

        //Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void RuntimeIdentifier_names_this_platform()
    {
        //Arrange
        string operatingSystem = OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : OperatingSystem.IsLinux() ? "linux" : null;
        string architecture = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X64 => "x64",
            Architecture.Arm64 => "arm64",
            Architecture.RiscV64 => "riscv64",
            _ => null,
        };
        string expected = operatingSystem + "-" + architecture;
        string[] platformsWithPackages = { "linux-x64", "linux-arm64", "linux-riscv64", "osx-arm64", "osx-x64", "win-x64", "win-arm64" };
        Assert.SkipUnless(operatingSystem != null && architecture != null && platformsWithPackages.Contains(expected),
            "No platform package carries natives for " + RuntimeInformation.OSDescription + " / " + RuntimeInformation.ProcessArchitecture + ".");

        //Act
        string runtimeIdentifier = CodeBrixWebGpuNative.RuntimeIdentifier;

        //Assert
        runtimeIdentifier.Should().Be(expected);
    }

    [Fact]
    public unsafe void CodebrixGetStructLayout_returns_error_for_an_unknown_name()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();
        byte[] name = "WGPUNotAStruct"u8.ToArray();
        nuint size = 99;
        nuint alignment = 99;
        Status status;

        //Act
        fixed (byte* text = name)
        {
            status = WebGpu.CodebrixGetStructLayout(WgpuString.FromPinned(text, name.Length), &size, &alignment);
        }

        //Assert
        status.Should().Be(Status.Error);
    }

    [Fact]
    public void ProcOrdinal_is_the_index_in_the_function_table()
    {
        //Act
        int ordinal = CodeBrixWebGpuNative.ProcOrdinal("wgpuDeviceCreateBuffer");

        //Assert
        ordinal.Should().BeGreaterThanOrEqualTo(0);
        CodebrixProcTable.Symbols[ordinal].Should().Be("wgpuDeviceCreateBuffer");
        CodeBrixWebGpuNative.ProcOrdinal("wgpuNoSuchFunction").Should().Be(-1);
        CodeBrixWebGpuNative.ProcOrdinal(CodebrixProcTable.Symbols[0]).Should().Be(0);
        CodeBrixWebGpuNative.ProcOrdinal(CodebrixProcTable.Symbols[^1]).Should().Be(CodebrixProcTable.Symbols.Count - 1);
    }

    [Theory]
    [InlineData("wgpuRenderPassEncoderMultiDrawIndirect", "wgpuCodebrixRenderPassEncoderMultiDrawIndirect")]
    [InlineData("wgpuRenderPassEncoderMultiDrawIndexedIndirect", "wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect")]
    [InlineData("wgpuDeviceCreateBuffer", "wgpuDeviceCreateBuffer")]
    [InlineData("wgpuRenderPassEncoderMultiDrawIndirectCount", "wgpuRenderPassEncoderMultiDrawIndirectCount")]
    public void ExportName_maps_only_the_wgpu_multi_draw_pair(string symbol, string expected)
    {
        if (symbol != expected) AndroidLayer.Skip("the engine exports every function under its own name.");
        CodeBrixWebGpuNative.ExportName(symbol).Should().Be(expected);
    }

    [Fact]
    public void GetProcStatus_reports_what_the_loaded_library_knows()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Assert
        CodeBrixWebGpuNative.GetProcStatus("wgpuInstanceWaitAny").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuBufferSetLabel").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuQueueSubmit").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuDeviceCreateBuffer").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDevicePoll").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuDevicePoll").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixSetMetalPreciseMath").Should().Be(CodebrixProcStatus.Unsupported);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceCreateTextureFromVulkanImage").Should().Be(CodebrixProcStatus.Unsupported);
        CodeBrixWebGpuNative.GetProcStatus("wgpuNoSuchFunction").Should().Be(CodebrixProcStatus.Unknown);
        WebGpu.CodebrixGetProcStatus((uint)CodebrixProcTable.EntryCount).Should().Be(CodebrixProcStatus.Unknown);
        WebGpu.CodebrixGetProcStatus(uint.MaxValue).Should().Be(CodebrixProcStatus.Unknown);
    }

    [Fact]
    public void GetProcStatus_resolves_the_backends_of_this_build()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The Linux native compiles Vulkan, not Direct3D 12 or Metal.");
        NativeLibraryPresence.RequireNative();

        //Assert
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetVulkanInfo").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetD3d12Info").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
        CodeBrixWebGpuNative.GetProcStatus("wgpuDeviceGetNativeMetalDevice").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
    }

    [Fact]
    public void GetProcStatus_resolves_the_backends_of_the_windows_build()
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The Windows native compiles Direct3D 12, not Vulkan or Metal.");
        NativeLibraryPresence.RequireNative();

        //Assert
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetD3d12Info").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixTextureGetD3d12Info").Should().Be(CodebrixProcStatus.Implemented);
        CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixDeviceGetVulkanInfo").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
        CodeBrixWebGpuNative.GetProcStatus("wgpuDeviceGetNativeMetalDevice").Should().Be(CodebrixProcStatus.NotAvailableOnBackend);
    }

    [Fact]
    public void GetProcStatus_matches_the_static_table_for_every_entry()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();
        List<string> problems = new List<string>();

        //Act
        for (int ordinal = 0; ordinal < CodebrixProcTable.Symbols.Count; ordinal++)
        {
            CodebrixProcStatus loaded = WebGpu.CodebrixGetProcStatus((uint)ordinal);
            CodebrixProcStatus header = CodebrixProcTable.Statuses[ordinal];
            bool backendMissing = loaded == CodebrixProcStatus.NotAvailableOnBackend && CodebrixProcTable.RequiredBackends[ordinal] != BackendType.Undefined;

            // The one status the library decides at run time: the texture getter needs an optional Dawn accessor.
            bool optionalAccessor = CodebrixProcTable.Symbols[ordinal] == "wgpuCodebrixTextureGetVulkanInfo" && loaded == CodebrixProcStatus.Unsupported;
            if (loaded != header && !backendMissing && !optionalAccessor) problems.Add(CodebrixProcTable.Symbols[ordinal] + ": library " + loaded + ", table " + header);
        }

        //Assert
        CodebrixProcTable.Statuses.Count.Should().Be((int)CodebrixProcTable.EntryCount);
        CodebrixProcTable.RequiredBackends.Count.Should().Be((int)CodebrixProcTable.EntryCount);
        problems.Should().BeEmpty();
    }

    [Fact]
    public void Symbols_has_no_function_of_a_dropped_feature()
        => CodebrixProcTable.Symbols.Should().NotContain(new[]
        {
            "wgpuGenerateReport", "wgpuCommandEncoderClearTexture", "wgpuComputePassEncoderBeginPipelineStatisticsQuery",
            "wgpuComputePassEncoderEndPipelineStatisticsQuery", "wgpuRenderPassEncoderBeginPipelineStatisticsQuery",
            "wgpuRenderPassEncoderEndPipelineStatisticsQuery", "wgpuCodebrixInstanceAdoptVulkanDevice",
            "wgpuCodebrixInstanceAdoptD3d12Device", "wgpuCodebrixInstanceAdoptMetalDevice",
            "wgpuCodebrixVulkanGetAdoptRequirements", "wgpuCodebrixDeviceCreatePipelineCache",
            "wgpuCodebrixAdapterGetPipelineCacheKey", "wgpuCodebrixPipelineCacheGetData",
        });
}
