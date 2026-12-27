using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The WebGPU operations, as calls to the public C# API of CodeBrix.WebGpu.Native. Both libraries are bindings of the
/// same C headers, so most operations only cast: tools/native-layer/android_webgpu.py writes those. The ones written by
/// hand, in this folder, are those where the two engines differ.
/// </summary>
internal sealed unsafe partial class AndroidWebGpu : NativeWebGpu
{
    // Functions whose answer is about the engine's own function table and contract version, not about the main library's.
    private static readonly string[] AnsweredHere = { "wgpuCodebrixGetApiVersion", "wgpuCodebrixGetBuildInfo", "wgpuCodebrixGetProcStatus" };

    // The engine's own changes that let Skia draw into its textures, and that leave Skia the images it was given when the engine
    // loses the device. Nothing else says whether an engine has them.
    private static readonly string[] ChangesSkiaNeeds = { "vulkan-color-target-input-attachment", "vulkan-handed-out-images" };

    private readonly SharedGpuCalls shared;

    /// <summary>Creates the operations.</summary>
    /// <param name="shared">Receives the calls that concern what WebGPU and Skia can share.</param>
    public AndroidWebGpu(SharedGpuCalls shared) => this.shared = shared;

    /// <inheritdoc cref="NativeBackend.WebGpuLibraryPath" />
    public static string LibraryPath => Engine.CodeBrixWebGpuNative.LoadedPath;

    /// <inheritdoc cref="NativeBackend.EnsureWebGpuLoaded" />
    /// <remarks>
    /// The engine's library is checked against the engine's own binding: its contract version is another number than the main library's.
    /// An application that does not call this meets the second check in <see cref="CreateInstance" />.
    /// </remarks>
    public static void EnsureLoaded()
    {
        try
        {
            Engine.CodeBrixWebGpuNative.EnsureLoaded();
        }
        catch (Engine.WgpuException exception)
        {
            throw new WgpuException(exception.Message, exception);
        }

        RequireChangesForSkia(new SharedGpuCalls());
    }

    // With an older engine everything would seem to work, but Skia would draw into images that are not made for it, or are gone.
    private static void RequireChangesForSkia(SharedGpuCalls engine)
    {
        Engine.CodebrixBuildInfo info = default;
        engine.CodebrixGetBuildInfo(&info);
        string changes = Engine.WgpuString.ToManaged(info.Patches) ?? string.Empty;
        if (ChangesSkiaNeeds.All(change => changes.Contains(change, StringComparison.Ordinal))) return;
        throw new WgpuException(
            "CodeBrix.GraphicsCore: the WebGPU library at '" + LibraryPath + "' is too old: Skia cannot use its textures safely. Update the package CodeBrix.WebGpu.Native.MitLicenseForever "
            + "to the version that CodeBrix.GraphicsCore.Android.ApacheLicenseForever depends on, or a newer one.");
    }

    /// <inheritdoc cref="NativeBackend.ExportName" />
    public static string ExportName(string symbol) => symbol;

    /// <inheritdoc cref="NativeBackend.GetProcStatus" />
    public static CodebrixProcStatus GetProcStatus(string symbol)
    {
        // The engine knows its functions by their position in its own, longer table; asked by name, it finds them itself.
        if (CodeBrixWebGpuNative.ProcOrdinal(symbol) < 0) return CodebrixProcStatus.Unknown;
        return NotSupportedSymbols.Contains(symbol) ? CodebrixProcStatus.Unsupported : (CodebrixProcStatus)Engine.CodeBrixWebGpuNative.GetProcStatus(symbol);
    }

    /// <inheritdoc cref="NativeBackend.CreateProcTable" />
    public static CodebrixProcTable* CreateProcTable() =>
        throw new PlatformNotSupportedException("CodeBrix.GraphicsCore: the WebGPU function table for native modules is not supported on Android.");

    internal override uint CodebrixGetApiVersion() => Constants.ApiVersion;

    internal override void CodebrixGetBuildInfo(CodebrixBuildInfo* info)
    {
        shared.CodebrixGetBuildInfo((Engine.CodebrixBuildInfo*)info);
        if (info != null) info->ApiVersion = Constants.ApiVersion;
    }

    internal override CodebrixProcStatus CodebrixGetProcStatus(uint ordinal)
    {
        IReadOnlyList<string> symbols = CodebrixProcTable.Symbols;
        return ordinal < symbols.Count ? GetProcStatus(symbols[(int)ordinal]) : CodebrixProcStatus.Unknown;
    }

    internal override delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName) =>
        AnsweredHere.Contains(WgpuString.ToManaged(procName)) ? null : Engine.WebGpu.GetProcAddress(new Engine.StringView { Data = procName.Data, Length = procName.Length });

    internal override Instance CreateInstance(InstanceDescriptor* descriptor)
    {
        RequireChangesForSkia(shared);
        if (descriptor != null && descriptor->RequiredLimits != null && descriptor->RequiredLimits->TimedWaitAnyMaxCount > 0) throw NotOnAndroid.With("timed waits (InstanceLimits.TimedWaitAnyMaxCount)");
        return new Instance(Engine.WebGpu.CreateInstance((Engine.InstanceDescriptor*)descriptor).Handle);
    }

    internal override Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor)
    {
        // The engine ignores structs it does not know: it would return a buffer over memory of its own.
        if (descriptor != null && FindChained(descriptor->NextInChain, BufferHostMappedPointer.StructType) != null) throw NotOnAndroid.With("a buffer over memory of the application (BufferHostMappedPointer)");
        return new Buffer(Engine.WebGpu.DeviceCreateBuffer(new Engine.Device(device.Handle), (Engine.BufferDescriptor*)descriptor).Handle);
    }

    internal override Status AdapterGetLimits(Adapter adapter, Limits* limits)
    {
        Status status = (Status)Engine.WebGpu.AdapterGetLimits(new Engine.Adapter(adapter.Handle), (Engine.Limits*)limits);
        FillHostMappedPointerLimits(limits);
        return status;
    }

    internal override Status DeviceGetLimits(Device device, Limits* limits)
    {
        Status status = (Status)Engine.WebGpu.DeviceGetLimits(new Engine.Device(device.Handle), (Engine.Limits*)limits);
        FillHostMappedPointerLimits(limits);
        return status;
    }

    // The engine gives such a module to the driver unchecked, for which it needs a feature it does not offer.
    internal override ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor)
    {
        if (descriptor == null) return ShaderModule.Null;
        ShaderSourceSPIRV source = new ShaderSourceSPIRV { CodeSize = descriptor->SourceSize, Code = descriptor->Source };
        source.Chain.SType = ShaderSourceSPIRV.StructType;
        ShaderModuleDescriptor module = new ShaderModuleDescriptor { NextInChain = &source.Chain, Label = descriptor->Label };
        return DeviceCreateShaderModule(device, &module);
    }

    [NotOnAndroid(NoFutures)]
    internal override Future DeviceGetLostFuture(Device device) => throw NotOnAndroid.Operation();

    [NotOnAndroid(NoFutures)]
    internal override WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS) => throw NotOnAndroid.Operation();

    [NotOnAndroid(NoExternalTextures)]
    internal override void ExternalTextureAddRef(ExternalTexture externalTexture) => throw NotOnAndroid.Operation();

    [NotOnAndroid(NoExternalTextures)]
    internal override void ExternalTextureRelease(ExternalTexture externalTexture) => throw NotOnAndroid.Operation();

    [NotOnAndroid(NoExternalTextures)]
    internal override void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label) => throw NotOnAndroid.Operation();

    private const string NoFutures = "The engine has no futures: every asynchronous function returns the null one. Callbacks come from InstanceProcessEvents and DevicePoll.";
    private const string NoExternalTextures = "No function creates an external texture.";

    private static readonly string[] NotSupportedSymbols =
    {
        "wgpuDeviceGetLostFuture", "wgpuExternalTextureAddRef", "wgpuExternalTextureRelease", "wgpuExternalTextureSetLabel", "wgpuInstanceWaitAny",
    };

    // What the struct promises where buffers over memory of the application are not available.
    private static void FillHostMappedPointerLimits(Limits* limits)
    {
        if (limits == null) return;
        HostMappedPointerLimits* hostMapped = (HostMappedPointerLimits*)FindChained(limits->NextInChain, HostMappedPointerLimits.StructType);
        if (hostMapped != null) hostMapped->HostMappedPointerAlignment = uint.MaxValue;
    }

    private static ChainedStruct* FindChained(ChainedStruct* first, SType type)
    {
        ChainedStruct* node = first;
        while (node != null && node->SType != type) node = node->Next;
        return node;
    }
}
