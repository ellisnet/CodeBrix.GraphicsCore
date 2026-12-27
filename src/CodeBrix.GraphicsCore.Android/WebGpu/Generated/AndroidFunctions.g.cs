using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

// Written by tools/native-layer/android_webgpu.py from NativeFunctions.g.cs; do not edit.
internal sealed unsafe partial class AndroidWebGpu
{
    internal override void AdapterAddRef(Adapter adapter) =>
        Engine.WebGpu.AdapterAddRef(Unsafe.BitCast<Adapter, Engine.Adapter>(adapter));

    internal override Status AdapterGetInfo(Adapter adapter, AdapterInfo* info) =>
        (Status)Engine.WebGpu.AdapterGetInfo(Unsafe.BitCast<Adapter, Engine.Adapter>(adapter), (Engine.AdapterInfo*)info);

    internal override void AdapterInfoFreeMembers(AdapterInfo adapterInfo) =>
        Engine.WebGpu.AdapterInfoFreeMembers(Unsafe.BitCast<AdapterInfo, Engine.AdapterInfo>(adapterInfo));

    internal override void AdapterRelease(Adapter adapter) =>
        Engine.WebGpu.AdapterRelease(Unsafe.BitCast<Adapter, Engine.Adapter>(adapter));

    internal override void BindGroupAddRef(BindGroup bindGroup) =>
        Engine.WebGpu.BindGroupAddRef(Unsafe.BitCast<BindGroup, Engine.BindGroup>(bindGroup));

    internal override void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout) =>
        Engine.WebGpu.BindGroupLayoutAddRef(Unsafe.BitCast<BindGroupLayout, Engine.BindGroupLayout>(bindGroupLayout));

    internal override void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout) =>
        Engine.WebGpu.BindGroupLayoutRelease(Unsafe.BitCast<BindGroupLayout, Engine.BindGroupLayout>(bindGroupLayout));

    internal override void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label) =>
        Engine.WebGpu.BindGroupLayoutSetLabel(Unsafe.BitCast<BindGroupLayout, Engine.BindGroupLayout>(bindGroupLayout), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void BindGroupRelease(BindGroup bindGroup) =>
        Engine.WebGpu.BindGroupRelease(Unsafe.BitCast<BindGroup, Engine.BindGroup>(bindGroup));

    internal override void BindGroupSetLabel(BindGroup bindGroup, StringView label) =>
        Engine.WebGpu.BindGroupSetLabel(Unsafe.BitCast<BindGroup, Engine.BindGroup>(bindGroup), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void BufferAddRef(Buffer buffer) =>
        Engine.WebGpu.BufferAddRef(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override void BufferDestroy(Buffer buffer) =>
        Engine.WebGpu.BufferDestroy(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Engine.WebGpu.BufferGetConstMappedRange(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, size);

    internal override BufferMapState BufferGetMapState(Buffer buffer) =>
        (BufferMapState)Engine.WebGpu.BufferGetMapState(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Engine.WebGpu.BufferGetMappedRange(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, size);

    internal override ulong BufferGetSize(Buffer buffer) =>
        Engine.WebGpu.BufferGetSize(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override BufferUsage BufferGetUsage(Buffer buffer) =>
        (BufferUsage)Engine.WebGpu.BufferGetUsage(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.BufferMapAsync(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), (Engine.MapMode)mode, offset, size, Unsafe.BitCast<BufferMapCallbackInfo, Engine.BufferMapCallbackInfo>(callbackInfo)));

    internal override Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        (Status)Engine.WebGpu.BufferReadMappedRange(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, data, size);

    internal override void BufferRelease(Buffer buffer) =>
        Engine.WebGpu.BufferRelease(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override void BufferSetLabel(Buffer buffer, StringView label) =>
        Engine.WebGpu.BufferSetLabel(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void BufferUnmap(Buffer buffer) =>
        Engine.WebGpu.BufferUnmap(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer));

    internal override Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        (Status)Engine.WebGpu.BufferWriteMappedRange(Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, data, size);

    internal override Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities) =>
        (Status)Engine.WebGpu.CodebrixAdapterGetDownlevelCapabilities(Unsafe.BitCast<Adapter, Engine.Adapter>(adapter), (Engine.CodebrixDownlevelCapabilities*)capabilities);

    internal override Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features) =>
        (Status)Engine.WebGpu.CodebrixAdapterGetTextureFormatFeatures(Unsafe.BitCast<Adapter, Engine.Adapter>(adapter), (Engine.TextureFormat)format, (Engine.CodebrixTextureFormatFeatures*)features);

    internal override Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state) =>
        (Status)Engine.WebGpu.CodebrixCommandEncoderTransitionTexture(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<Texture, Engine.Texture>(texture), (Engine.CodebrixTextureState)state);

    internal override ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks) =>
        Engine.WebGpu.CodebrixDeviceAddFaultListener(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.CodebrixFaultCallbacks*)callbacks);

    internal override Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Unsafe.BitCast<Engine.Texture, Texture>(Engine.WebGpu.CodebrixDeviceCreateTextureFromD3d12Resource(Unsafe.BitCast<Device, Engine.Device>(device), resource, (Engine.TextureDescriptor*)descriptor, (Engine.CodebrixTextureState)initialState));

    internal override Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Unsafe.BitCast<Engine.Texture, Texture>(Engine.WebGpu.CodebrixDeviceCreateTextureFromMetalTexture(Unsafe.BitCast<Device, Engine.Device>(device), texture, (Engine.TextureDescriptor*)descriptor, (Engine.CodebrixTextureState)initialState));

    internal override Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Unsafe.BitCast<Engine.Texture, Texture>(Engine.WebGpu.CodebrixDeviceCreateTextureFromVulkanImage(Unsafe.BitCast<Device, Engine.Device>(device), image, (Engine.TextureDescriptor*)descriptor, (Engine.CodebrixTextureState)initialState));

    internal override BackendType CodebrixDeviceGetBackend(Device device) =>
        (BackendType)Engine.WebGpu.CodebrixDeviceGetBackend(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info) =>
        (Status)Engine.WebGpu.CodebrixDeviceGetD3d12Info(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.CodebrixD3d12DeviceInfo*)info);

    internal override Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info) =>
        (Status)Engine.WebGpu.CodebrixDeviceGetVulkanInfo(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.CodebrixVulkanDeviceInfo*)info);

    internal override Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result) =>
        (Status)shared.CodebrixDevicePoll(Unsafe.BitCast<Device, Engine.Device>(device), wait, timeoutNs, submissionIndex, (Engine.CodebrixPollResult*)result);

    internal override Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId) =>
        (Status)Engine.WebGpu.CodebrixDeviceRemoveFaultListener(Unsafe.BitCast<Device, Engine.Device>(device), listenerId);

    internal override Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment) =>
        (Status)Engine.WebGpu.CodebrixGetStructLayout(Unsafe.BitCast<StringView, Engine.StringView>(structName), size, alignment);

    internal override Status CodebrixSetMetalPreciseMath(uint enabled) =>
        (Status)Engine.WebGpu.CodebrixSetMetalPreciseMath(enabled);

    internal override Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info) =>
        (Status)Engine.WebGpu.CodebrixTextureGetD3d12Info(Unsafe.BitCast<Texture, Engine.Texture>(texture), (Engine.CodebrixD3d12TextureInfo*)info);

    internal override Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info) =>
        (Status)Engine.WebGpu.CodebrixTextureGetVulkanInfo(Unsafe.BitCast<Texture, Engine.Texture>(texture), (Engine.CodebrixVulkanTextureInfo*)info);

    internal override void CommandBufferAddRef(CommandBuffer commandBuffer) =>
        Engine.WebGpu.CommandBufferAddRef(Unsafe.BitCast<CommandBuffer, Engine.CommandBuffer>(commandBuffer));

    internal override void CommandBufferRelease(CommandBuffer commandBuffer) =>
        Engine.WebGpu.CommandBufferRelease(Unsafe.BitCast<CommandBuffer, Engine.CommandBuffer>(commandBuffer));

    internal override void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label) =>
        Engine.WebGpu.CommandBufferSetLabel(Unsafe.BitCast<CommandBuffer, Engine.CommandBuffer>(commandBuffer), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void CommandEncoderAddRef(CommandEncoder commandEncoder) =>
        Engine.WebGpu.CommandEncoderAddRef(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder));

    internal override ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.ComputePassEncoder, ComputePassEncoder>(Engine.WebGpu.CommandEncoderBeginComputePass(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.ComputePassDescriptor*)descriptor));

    internal override RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.RenderPassEncoder, RenderPassEncoder>(Engine.WebGpu.CommandEncoderBeginRenderPass(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.RenderPassDescriptor*)descriptor));

    internal override void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size) =>
        Engine.WebGpu.CommandEncoderClearBuffer(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, size);

    internal override void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size) =>
        Engine.WebGpu.CommandEncoderCopyBufferToBuffer(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(source), sourceOffset, Unsafe.BitCast<Buffer, Engine.Buffer>(destination), destinationOffset, size);

    internal override void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Engine.WebGpu.CommandEncoderCopyBufferToTexture(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.TexelCopyBufferInfo*)source, (Engine.TexelCopyTextureInfo*)destination, (Engine.Extent3D*)copySize);

    internal override void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize) =>
        Engine.WebGpu.CommandEncoderCopyTextureToBuffer(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.TexelCopyTextureInfo*)source, (Engine.TexelCopyBufferInfo*)destination, (Engine.Extent3D*)copySize);

    internal override void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Engine.WebGpu.CommandEncoderCopyTextureToTexture(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.TexelCopyTextureInfo*)source, (Engine.TexelCopyTextureInfo*)destination, (Engine.Extent3D*)copySize);

    internal override CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.CommandBuffer, CommandBuffer>(Engine.WebGpu.CommandEncoderFinish(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), (Engine.CommandBufferDescriptor*)descriptor));

    internal override void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel) =>
        Engine.WebGpu.CommandEncoderInsertDebugMarker(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<StringView, Engine.StringView>(markerLabel));

    internal override void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder) =>
        Engine.WebGpu.CommandEncoderPopDebugGroup(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder));

    internal override void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel) =>
        Engine.WebGpu.CommandEncoderPushDebugGroup(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<StringView, Engine.StringView>(groupLabel));

    internal override void CommandEncoderRelease(CommandEncoder commandEncoder) =>
        Engine.WebGpu.CommandEncoderRelease(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder));

    internal override void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset) =>
        Engine.WebGpu.CommandEncoderResolveQuerySet(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet), firstQuery, queryCount, Unsafe.BitCast<Buffer, Engine.Buffer>(destination), destinationOffset);

    internal override void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label) =>
        Engine.WebGpu.CommandEncoderSetLabel(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex) =>
        Engine.WebGpu.CommandEncoderWriteTimestamp(Unsafe.BitCast<CommandEncoder, Engine.CommandEncoder>(commandEncoder), Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet), queryIndex);

    internal override void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder) =>
        Engine.WebGpu.ComputePassEncoderAddRef(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder));

    internal override void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ) =>
        Engine.WebGpu.ComputePassEncoderDispatchWorkgroups(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), workgroupCountX, workgroupCountY, workgroupCountZ);

    internal override void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Engine.WebGpu.ComputePassEncoderDispatchWorkgroupsIndirect(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(indirectBuffer), indirectOffset);

    internal override void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder) =>
        Engine.WebGpu.ComputePassEncoderEnd(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder));

    internal override void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel) =>
        Engine.WebGpu.ComputePassEncoderInsertDebugMarker(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(markerLabel));

    internal override void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder) =>
        Engine.WebGpu.ComputePassEncoderPopDebugGroup(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder));

    internal override void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel) =>
        Engine.WebGpu.ComputePassEncoderPushDebugGroup(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(groupLabel));

    internal override void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder) =>
        Engine.WebGpu.ComputePassEncoderRelease(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder));

    internal override void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Engine.WebGpu.ComputePassEncoderSetBindGroup(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), groupIndex, Unsafe.BitCast<BindGroup, Engine.BindGroup>(group), dynamicOffsetCount, dynamicOffsets);

    internal override void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size) =>
        Engine.WebGpu.ComputePassEncoderSetImmediates(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), offset, data, size);

    internal override void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label) =>
        Engine.WebGpu.ComputePassEncoderSetLabel(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline) =>
        Engine.WebGpu.ComputePassEncoderSetPipeline(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<ComputePipeline, Engine.ComputePipeline>(pipeline));

    internal override void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex) =>
        Engine.WebGpu.ComputePassEncoderWriteTimestamp(Unsafe.BitCast<ComputePassEncoder, Engine.ComputePassEncoder>(computePassEncoder), Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet), queryIndex);

    internal override void ComputePipelineAddRef(ComputePipeline computePipeline) =>
        Engine.WebGpu.ComputePipelineAddRef(Unsafe.BitCast<ComputePipeline, Engine.ComputePipeline>(computePipeline));

    internal override BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex) =>
        Unsafe.BitCast<Engine.BindGroupLayout, BindGroupLayout>(Engine.WebGpu.ComputePipelineGetBindGroupLayout(Unsafe.BitCast<ComputePipeline, Engine.ComputePipeline>(computePipeline), groupIndex));

    internal override void ComputePipelineRelease(ComputePipeline computePipeline) =>
        Engine.WebGpu.ComputePipelineRelease(Unsafe.BitCast<ComputePipeline, Engine.ComputePipeline>(computePipeline));

    internal override void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label) =>
        Engine.WebGpu.ComputePipelineSetLabel(Unsafe.BitCast<ComputePipeline, Engine.ComputePipeline>(computePipeline), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void DeviceAddRef(Device device) =>
        shared.DeviceAddRef(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.BindGroup, BindGroup>(Engine.WebGpu.DeviceCreateBindGroup(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.BindGroupDescriptor*)descriptor));

    internal override BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.BindGroupLayout, BindGroupLayout>(Engine.WebGpu.DeviceCreateBindGroupLayout(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.BindGroupLayoutDescriptor*)descriptor));

    internal override CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.CommandEncoder, CommandEncoder>(Engine.WebGpu.DeviceCreateCommandEncoder(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.CommandEncoderDescriptor*)descriptor));

    internal override ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.ComputePipeline, ComputePipeline>(Engine.WebGpu.DeviceCreateComputePipeline(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.ComputePipelineDescriptor*)descriptor));

    internal override Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.DeviceCreateComputePipelineAsync(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.ComputePipelineDescriptor*)descriptor, Unsafe.BitCast<CreateComputePipelineAsyncCallbackInfo, Engine.CreateComputePipelineAsyncCallbackInfo>(callbackInfo)));

    internal override PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.PipelineLayout, PipelineLayout>(Engine.WebGpu.DeviceCreatePipelineLayout(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.PipelineLayoutDescriptor*)descriptor));

    internal override QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.QuerySet, QuerySet>(Engine.WebGpu.DeviceCreateQuerySet(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.QuerySetDescriptor*)descriptor));

    internal override RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.RenderBundleEncoder, RenderBundleEncoder>(Engine.WebGpu.DeviceCreateRenderBundleEncoder(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.RenderBundleEncoderDescriptor*)descriptor));

    internal override RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.RenderPipeline, RenderPipeline>(Engine.WebGpu.DeviceCreateRenderPipeline(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.RenderPipelineDescriptor*)descriptor));

    internal override Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.DeviceCreateRenderPipelineAsync(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.RenderPipelineDescriptor*)descriptor, Unsafe.BitCast<CreateRenderPipelineAsyncCallbackInfo, Engine.CreateRenderPipelineAsyncCallbackInfo>(callbackInfo)));

    internal override Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.Sampler, Sampler>(Engine.WebGpu.DeviceCreateSampler(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.SamplerDescriptor*)descriptor));

    internal override ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.ShaderModule, ShaderModule>(Engine.WebGpu.DeviceCreateShaderModule(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.ShaderModuleDescriptor*)descriptor));

    internal override ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks) =>
        Unsafe.BitCast<Engine.ShaderModule, ShaderModule>(Engine.WebGpu.DeviceCreateShaderModuleTrusted(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.ShaderModuleDescriptor*)descriptor, (Engine.ShaderRuntimeChecks)runtimeChecks));

    internal override Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.Texture, Texture>(shared.DeviceCreateTexture(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.TextureDescriptor*)descriptor));

    internal override void DeviceDestroy(Device device) =>
        shared.DeviceDestroy(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo) =>
        (Status)Engine.WebGpu.DeviceGetAdapterInfo(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.AdapterInfo*)adapterInfo);

    internal override void* DeviceGetNativeMetalDevice(Device device) =>
        Engine.WebGpu.DeviceGetNativeMetalDevice(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override Queue DeviceGetQueue(Device device) =>
        Unsafe.BitCast<Engine.Queue, Queue>(shared.DeviceGetQueue(Unsafe.BitCast<Device, Engine.Device>(device)));

    internal override uint DevicePoll(Device device, uint wait, ulong* submissionIndex) =>
        shared.DevicePoll(Unsafe.BitCast<Device, Engine.Device>(device), wait, submissionIndex);

    internal override Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.DevicePopErrorScope(Unsafe.BitCast<Device, Engine.Device>(device), Unsafe.BitCast<PopErrorScopeCallbackInfo, Engine.PopErrorScopeCallbackInfo>(callbackInfo)));

    internal override void DevicePushErrorScope(Device device, ErrorFilter filter) =>
        Engine.WebGpu.DevicePushErrorScope(Unsafe.BitCast<Device, Engine.Device>(device), (Engine.ErrorFilter)filter);

    internal override void DeviceRelease(Device device) =>
        shared.DeviceRelease(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override void DeviceSetLabel(Device device, StringView label) =>
        Engine.WebGpu.DeviceSetLabel(Unsafe.BitCast<Device, Engine.Device>(device), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override uint DeviceStartGraphicsDebuggerCapture(Device device) =>
        Engine.WebGpu.DeviceStartGraphicsDebuggerCapture(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override void DeviceStopGraphicsDebuggerCapture(Device device) =>
        Engine.WebGpu.DeviceStopGraphicsDebuggerCapture(Unsafe.BitCast<Device, Engine.Device>(device));

    internal override void GetInstanceFeatures(SupportedInstanceFeatures* features) =>
        Engine.WebGpu.GetInstanceFeatures((Engine.SupportedInstanceFeatures*)features);

    internal override Status GetInstanceLimits(InstanceLimits* limits) =>
        (Status)Engine.WebGpu.GetInstanceLimits((Engine.InstanceLimits*)limits);

    internal override uint GetVersion() =>
        Engine.WebGpu.GetVersion();

    internal override uint HasInstanceFeature(InstanceFeatureName feature) =>
        Engine.WebGpu.HasInstanceFeature((Engine.InstanceFeatureName)feature);

    internal override void InstanceAddRef(Instance instance) =>
        Engine.WebGpu.InstanceAddRef(Unsafe.BitCast<Instance, Engine.Instance>(instance));

    internal override Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.Surface, Surface>(Engine.WebGpu.InstanceCreateSurface(Unsafe.BitCast<Instance, Engine.Instance>(instance), (Engine.SurfaceDescriptor*)descriptor));

    internal override nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters) =>
        Engine.WebGpu.InstanceEnumerateAdapters(Unsafe.BitCast<Instance, Engine.Instance>(instance), (Engine.InstanceEnumerateAdapterOptions*)options, (Engine.Adapter*)adapters);

    internal override void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features) =>
        Engine.WebGpu.InstanceGetWGSLLanguageFeatures(Unsafe.BitCast<Instance, Engine.Instance>(instance), (Engine.SupportedWGSLLanguageFeatures*)features);

    internal override uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature) =>
        Engine.WebGpu.InstanceHasWGSLLanguageFeature(Unsafe.BitCast<Instance, Engine.Instance>(instance), (Engine.WGSLLanguageFeatureName)feature);

    internal override void InstanceProcessEvents(Instance instance) =>
        Engine.WebGpu.InstanceProcessEvents(Unsafe.BitCast<Instance, Engine.Instance>(instance));

    internal override void InstanceRelease(Instance instance) =>
        Engine.WebGpu.InstanceRelease(Unsafe.BitCast<Instance, Engine.Instance>(instance));

    internal override Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.InstanceRequestAdapter(Unsafe.BitCast<Instance, Engine.Instance>(instance), (Engine.RequestAdapterOptions*)options, Unsafe.BitCast<RequestAdapterCallbackInfo, Engine.RequestAdapterCallbackInfo>(callbackInfo)));

    internal override void PipelineLayoutAddRef(PipelineLayout pipelineLayout) =>
        Engine.WebGpu.PipelineLayoutAddRef(Unsafe.BitCast<PipelineLayout, Engine.PipelineLayout>(pipelineLayout));

    internal override void PipelineLayoutRelease(PipelineLayout pipelineLayout) =>
        Engine.WebGpu.PipelineLayoutRelease(Unsafe.BitCast<PipelineLayout, Engine.PipelineLayout>(pipelineLayout));

    internal override void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label) =>
        Engine.WebGpu.PipelineLayoutSetLabel(Unsafe.BitCast<PipelineLayout, Engine.PipelineLayout>(pipelineLayout), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void QuerySetAddRef(QuerySet querySet) =>
        Engine.WebGpu.QuerySetAddRef(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet));

    internal override void QuerySetDestroy(QuerySet querySet) =>
        Engine.WebGpu.QuerySetDestroy(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet));

    internal override uint QuerySetGetCount(QuerySet querySet) =>
        Engine.WebGpu.QuerySetGetCount(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet));

    internal override QueryType QuerySetGetType(QuerySet querySet) =>
        (QueryType)Engine.WebGpu.QuerySetGetType(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet));

    internal override void QuerySetRelease(QuerySet querySet) =>
        Engine.WebGpu.QuerySetRelease(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet));

    internal override void QuerySetSetLabel(QuerySet querySet, StringView label) =>
        Engine.WebGpu.QuerySetSetLabel(Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void QueueAddRef(Queue queue) =>
        shared.QueueAddRef(Unsafe.BitCast<Queue, Engine.Queue>(queue));

    internal override void* QueueGetNativeMetalCommandQueue(Queue queue) =>
        Engine.WebGpu.QueueGetNativeMetalCommandQueue(Unsafe.BitCast<Queue, Engine.Queue>(queue));

    internal override float QueueGetTimestampPeriod(Queue queue) =>
        Engine.WebGpu.QueueGetTimestampPeriod(Unsafe.BitCast<Queue, Engine.Queue>(queue));

    internal override Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.QueueOnSubmittedWorkDone(Unsafe.BitCast<Queue, Engine.Queue>(queue), Unsafe.BitCast<QueueWorkDoneCallbackInfo, Engine.QueueWorkDoneCallbackInfo>(callbackInfo)));

    internal override void QueueRelease(Queue queue) =>
        shared.QueueRelease(Unsafe.BitCast<Queue, Engine.Queue>(queue));

    internal override void QueueSetLabel(Queue queue, StringView label) =>
        Engine.WebGpu.QueueSetLabel(Unsafe.BitCast<Queue, Engine.Queue>(queue), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        shared.QueueSubmit(Unsafe.BitCast<Queue, Engine.Queue>(queue), commandCount, (Engine.CommandBuffer*)commands);

    internal override ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        shared.QueueSubmitForIndex(Unsafe.BitCast<Queue, Engine.Queue>(queue), commandCount, (Engine.CommandBuffer*)commands);

    internal override void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size) =>
        Engine.WebGpu.QueueWriteBuffer(Unsafe.BitCast<Queue, Engine.Queue>(queue), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), bufferOffset, data, size);

    internal override void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize) =>
        shared.QueueWriteTexture(Unsafe.BitCast<Queue, Engine.Queue>(queue), (Engine.TexelCopyTextureInfo*)destination, data, dataSize, (Engine.TexelCopyBufferLayout*)dataLayout, (Engine.Extent3D*)writeSize);

    internal override void RenderBundleAddRef(RenderBundle renderBundle) =>
        Engine.WebGpu.RenderBundleAddRef(Unsafe.BitCast<RenderBundle, Engine.RenderBundle>(renderBundle));

    internal override void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder) =>
        Engine.WebGpu.RenderBundleEncoderAddRef(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder));

    internal override void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Engine.WebGpu.RenderBundleEncoderDraw(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), vertexCount, instanceCount, firstVertex, firstInstance);

    internal override void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Engine.WebGpu.RenderBundleEncoderDrawIndexed(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    internal override void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Engine.WebGpu.RenderBundleEncoderDrawIndexedIndirect(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(indirectBuffer), indirectOffset);

    internal override void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Engine.WebGpu.RenderBundleEncoderDrawIndirect(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(indirectBuffer), indirectOffset);

    internal override RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.RenderBundle, RenderBundle>(Engine.WebGpu.RenderBundleEncoderFinish(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), (Engine.RenderBundleDescriptor*)descriptor));

    internal override void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel) =>
        Engine.WebGpu.RenderBundleEncoderInsertDebugMarker(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<StringView, Engine.StringView>(markerLabel));

    internal override void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder) =>
        Engine.WebGpu.RenderBundleEncoderPopDebugGroup(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder));

    internal override void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel) =>
        Engine.WebGpu.RenderBundleEncoderPushDebugGroup(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<StringView, Engine.StringView>(groupLabel));

    internal override void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder) =>
        Engine.WebGpu.RenderBundleEncoderRelease(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder));

    internal override void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Engine.WebGpu.RenderBundleEncoderSetBindGroup(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), groupIndex, Unsafe.BitCast<BindGroup, Engine.BindGroup>(group), dynamicOffsetCount, dynamicOffsets);

    internal override void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size) =>
        Engine.WebGpu.RenderBundleEncoderSetImmediates(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), offset, data, size);

    internal override void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Engine.WebGpu.RenderBundleEncoderSetIndexBuffer(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), (Engine.IndexFormat)format, offset, size);

    internal override void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label) =>
        Engine.WebGpu.RenderBundleEncoderSetLabel(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline) =>
        Engine.WebGpu.RenderBundleEncoderSetPipeline(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(pipeline));

    internal override void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Engine.WebGpu.RenderBundleEncoderSetVertexBuffer(Unsafe.BitCast<RenderBundleEncoder, Engine.RenderBundleEncoder>(renderBundleEncoder), slot, Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, size);

    internal override void RenderBundleRelease(RenderBundle renderBundle) =>
        Engine.WebGpu.RenderBundleRelease(Unsafe.BitCast<RenderBundle, Engine.RenderBundle>(renderBundle));

    internal override void RenderBundleSetLabel(RenderBundle renderBundle, StringView label) =>
        Engine.WebGpu.RenderBundleSetLabel(Unsafe.BitCast<RenderBundle, Engine.RenderBundle>(renderBundle), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder) =>
        Engine.WebGpu.RenderPassEncoderAddRef(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder));

    internal override void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex) =>
        Engine.WebGpu.RenderPassEncoderBeginOcclusionQuery(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), queryIndex);

    internal override void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Engine.WebGpu.RenderPassEncoderDraw(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), vertexCount, instanceCount, firstVertex, firstInstance);

    internal override void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Engine.WebGpu.RenderPassEncoderDrawIndexed(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    internal override void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Engine.WebGpu.RenderPassEncoderDrawIndexedIndirect(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(indirectBuffer), indirectOffset);

    internal override void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Engine.WebGpu.RenderPassEncoderDrawIndirect(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(indirectBuffer), indirectOffset);

    internal override void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder) =>
        Engine.WebGpu.RenderPassEncoderEnd(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder));

    internal override void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder) =>
        Engine.WebGpu.RenderPassEncoderEndOcclusionQuery(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder));

    internal override void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles) =>
        Engine.WebGpu.RenderPassEncoderExecuteBundles(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), bundleCount, (Engine.RenderBundle*)bundles);

    internal override void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel) =>
        Engine.WebGpu.RenderPassEncoderInsertDebugMarker(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(markerLabel));

    internal override void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Engine.WebGpu.RenderPassEncoderMultiDrawIndexedIndirect(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(encoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, count);

    internal override void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Engine.WebGpu.RenderPassEncoderMultiDrawIndexedIndirectCount(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(encoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, Unsafe.BitCast<Buffer, Engine.Buffer>(countBuffer), countBufferOffset, maxCount);

    internal override void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Engine.WebGpu.RenderPassEncoderMultiDrawIndirect(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(encoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, count);

    internal override void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Engine.WebGpu.RenderPassEncoderMultiDrawIndirectCount(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(encoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, Unsafe.BitCast<Buffer, Engine.Buffer>(countBuffer), countBufferOffset, maxCount);

    internal override void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder) =>
        Engine.WebGpu.RenderPassEncoderPopDebugGroup(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder));

    internal override void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel) =>
        Engine.WebGpu.RenderPassEncoderPushDebugGroup(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(groupLabel));

    internal override void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder) =>
        Engine.WebGpu.RenderPassEncoderRelease(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder));

    internal override void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Engine.WebGpu.RenderPassEncoderSetBindGroup(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), groupIndex, Unsafe.BitCast<BindGroup, Engine.BindGroup>(group), dynamicOffsetCount, dynamicOffsets);

    internal override void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color) =>
        Engine.WebGpu.RenderPassEncoderSetBlendConstant(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), (Engine.Color*)color);

    internal override void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size) =>
        Engine.WebGpu.RenderPassEncoderSetImmediates(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), offset, data, size);

    internal override void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Engine.WebGpu.RenderPassEncoderSetIndexBuffer(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), (Engine.IndexFormat)format, offset, size);

    internal override void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label) =>
        Engine.WebGpu.RenderPassEncoderSetLabel(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline) =>
        Engine.WebGpu.RenderPassEncoderSetPipeline(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(pipeline));

    internal override void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height) =>
        Engine.WebGpu.RenderPassEncoderSetScissorRect(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), x, y, width, height);

    internal override void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference) =>
        Engine.WebGpu.RenderPassEncoderSetStencilReference(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), reference);

    internal override void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Engine.WebGpu.RenderPassEncoderSetVertexBuffer(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), slot, Unsafe.BitCast<Buffer, Engine.Buffer>(buffer), offset, size);

    internal override void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth) =>
        Engine.WebGpu.RenderPassEncoderSetViewport(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), x, y, width, height, minDepth, maxDepth);

    internal override void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex) =>
        Engine.WebGpu.RenderPassEncoderWriteTimestamp(Unsafe.BitCast<RenderPassEncoder, Engine.RenderPassEncoder>(renderPassEncoder), Unsafe.BitCast<QuerySet, Engine.QuerySet>(querySet), queryIndex);

    internal override void RenderPipelineAddRef(RenderPipeline renderPipeline) =>
        Engine.WebGpu.RenderPipelineAddRef(Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(renderPipeline));

    internal override BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex) =>
        Unsafe.BitCast<Engine.BindGroupLayout, BindGroupLayout>(Engine.WebGpu.RenderPipelineGetBindGroupLayout(Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(renderPipeline), groupIndex));

    internal override void RenderPipelineRelease(RenderPipeline renderPipeline) =>
        Engine.WebGpu.RenderPipelineRelease(Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(renderPipeline));

    internal override void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label) =>
        Engine.WebGpu.RenderPipelineSetLabel(Unsafe.BitCast<RenderPipeline, Engine.RenderPipeline>(renderPipeline), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void SamplerAddRef(Sampler sampler) =>
        Engine.WebGpu.SamplerAddRef(Unsafe.BitCast<Sampler, Engine.Sampler>(sampler));

    internal override void SamplerRelease(Sampler sampler) =>
        Engine.WebGpu.SamplerRelease(Unsafe.BitCast<Sampler, Engine.Sampler>(sampler));

    internal override void SamplerSetLabel(Sampler sampler, StringView label) =>
        Engine.WebGpu.SamplerSetLabel(Unsafe.BitCast<Sampler, Engine.Sampler>(sampler), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void ShaderModuleAddRef(ShaderModule shaderModule) =>
        Engine.WebGpu.ShaderModuleAddRef(Unsafe.BitCast<ShaderModule, Engine.ShaderModule>(shaderModule));

    internal override Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo) =>
        Unsafe.BitCast<Engine.Future, Future>(Engine.WebGpu.ShaderModuleGetCompilationInfo(Unsafe.BitCast<ShaderModule, Engine.ShaderModule>(shaderModule), Unsafe.BitCast<CompilationInfoCallbackInfo, Engine.CompilationInfoCallbackInfo>(callbackInfo)));

    internal override void ShaderModuleRelease(ShaderModule shaderModule) =>
        Engine.WebGpu.ShaderModuleRelease(Unsafe.BitCast<ShaderModule, Engine.ShaderModule>(shaderModule));

    internal override void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label) =>
        Engine.WebGpu.ShaderModuleSetLabel(Unsafe.BitCast<ShaderModule, Engine.ShaderModule>(shaderModule), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures) =>
        Engine.WebGpu.SupportedInstanceFeaturesFreeMembers(Unsafe.BitCast<SupportedInstanceFeatures, Engine.SupportedInstanceFeatures>(supportedInstanceFeatures));

    internal override void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures) =>
        Engine.WebGpu.SupportedWGSLLanguageFeaturesFreeMembers(Unsafe.BitCast<SupportedWGSLLanguageFeatures, Engine.SupportedWGSLLanguageFeatures>(supportedWGSLLanguageFeatures));

    internal override void SurfaceAddRef(Surface surface) =>
        shared.SurfaceAddRef(Unsafe.BitCast<Surface, Engine.Surface>(surface));

    internal override void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities) =>
        Engine.WebGpu.SurfaceCapabilitiesFreeMembers(Unsafe.BitCast<SurfaceCapabilities, Engine.SurfaceCapabilities>(surfaceCapabilities));

    internal override void SurfaceConfigure(Surface surface, SurfaceConfiguration* config) =>
        shared.SurfaceConfigure(Unsafe.BitCast<Surface, Engine.Surface>(surface), (Engine.SurfaceConfiguration*)config);

    internal override Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities) =>
        (Status)Engine.WebGpu.SurfaceGetCapabilities(Unsafe.BitCast<Surface, Engine.Surface>(surface), Unsafe.BitCast<Adapter, Engine.Adapter>(adapter), (Engine.SurfaceCapabilities*)capabilities);

    internal override void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture) =>
        shared.SurfaceGetCurrentTexture(Unsafe.BitCast<Surface, Engine.Surface>(surface), (Engine.SurfaceTexture*)surfaceTexture);

    internal override Status SurfacePresent(Surface surface) =>
        (Status)shared.SurfacePresent(Unsafe.BitCast<Surface, Engine.Surface>(surface));

    internal override void SurfaceRelease(Surface surface) =>
        shared.SurfaceRelease(Unsafe.BitCast<Surface, Engine.Surface>(surface));

    internal override void SurfaceSetLabel(Surface surface, StringView label) =>
        Engine.WebGpu.SurfaceSetLabel(Unsafe.BitCast<Surface, Engine.Surface>(surface), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void SurfaceUnconfigure(Surface surface) =>
        shared.SurfaceUnconfigure(Unsafe.BitCast<Surface, Engine.Surface>(surface));

    internal override void TextureAddRef(Texture texture) =>
        shared.TextureAddRef(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor) =>
        Unsafe.BitCast<Engine.TextureView, TextureView>(Engine.WebGpu.TextureCreateView(Unsafe.BitCast<Texture, Engine.Texture>(texture), (Engine.TextureViewDescriptor*)descriptor));

    internal override void TextureDestroy(Texture texture) =>
        shared.TextureDestroy(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override uint TextureGetDepthOrArrayLayers(Texture texture) =>
        Engine.WebGpu.TextureGetDepthOrArrayLayers(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override TextureDimension TextureGetDimension(Texture texture) =>
        (TextureDimension)Engine.WebGpu.TextureGetDimension(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override TextureFormat TextureGetFormat(Texture texture) =>
        (TextureFormat)Engine.WebGpu.TextureGetFormat(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override uint TextureGetHeight(Texture texture) =>
        Engine.WebGpu.TextureGetHeight(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override uint TextureGetMipLevelCount(Texture texture) =>
        Engine.WebGpu.TextureGetMipLevelCount(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override void* TextureGetNativeMetalTexture(Texture texture) =>
        Engine.WebGpu.TextureGetNativeMetalTexture(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override uint TextureGetSampleCount(Texture texture) =>
        Engine.WebGpu.TextureGetSampleCount(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture) =>
        (TextureViewDimension)Engine.WebGpu.TextureGetTextureBindingViewDimension(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override TextureUsage TextureGetUsage(Texture texture) =>
        (TextureUsage)shared.TextureGetUsage(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override uint TextureGetWidth(Texture texture) =>
        Engine.WebGpu.TextureGetWidth(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override void TextureRelease(Texture texture) =>
        shared.TextureRelease(Unsafe.BitCast<Texture, Engine.Texture>(texture));

    internal override void TextureSetLabel(Texture texture, StringView label) =>
        Engine.WebGpu.TextureSetLabel(Unsafe.BitCast<Texture, Engine.Texture>(texture), Unsafe.BitCast<StringView, Engine.StringView>(label));

    internal override void TextureViewAddRef(TextureView textureView) =>
        Engine.WebGpu.TextureViewAddRef(Unsafe.BitCast<TextureView, Engine.TextureView>(textureView));

    internal override void TextureViewRelease(TextureView textureView) =>
        Engine.WebGpu.TextureViewRelease(Unsafe.BitCast<TextureView, Engine.TextureView>(textureView));

    internal override void TextureViewSetLabel(TextureView textureView, StringView label) =>
        Engine.WebGpu.TextureViewSetLabel(Unsafe.BitCast<TextureView, Engine.TextureView>(textureView), Unsafe.BitCast<StringView, Engine.StringView>(label));
}
