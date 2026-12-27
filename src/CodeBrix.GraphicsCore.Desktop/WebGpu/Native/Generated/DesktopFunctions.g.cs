using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from Functions.g.cs; do not edit.
internal sealed unsafe partial class DesktopWebGpu
{
    internal override void AdapterAddRef(Adapter adapter) =>
        Native.AdapterAddRef(adapter);

    internal override void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features) =>
        Native.AdapterGetFeatures(adapter, features);

    internal override Status AdapterGetInfo(Adapter adapter, AdapterInfo* info) =>
        Native.AdapterGetInfo(adapter, info);

    internal override Status AdapterGetLimits(Adapter adapter, Limits* limits) =>
        Native.AdapterGetLimits(adapter, limits);

    internal override uint AdapterHasFeature(Adapter adapter, FeatureName feature) =>
        Native.AdapterHasFeature(adapter, feature);

    internal override void AdapterInfoFreeMembers(AdapterInfo adapterInfo) =>
        Native.AdapterInfoFreeMembers(adapterInfo);

    internal override void AdapterRelease(Adapter adapter) =>
        Native.AdapterRelease(adapter);

    internal override void BindGroupAddRef(BindGroup bindGroup) =>
        Native.BindGroupAddRef(bindGroup);

    internal override void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout) =>
        Native.BindGroupLayoutAddRef(bindGroupLayout);

    internal override void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout) =>
        Native.BindGroupLayoutRelease(bindGroupLayout);

    internal override void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label) =>
        Native.BindGroupLayoutSetLabel(bindGroupLayout, label);

    internal override void BindGroupRelease(BindGroup bindGroup) =>
        Native.BindGroupRelease(bindGroup);

    internal override void BindGroupSetLabel(BindGroup bindGroup, StringView label) =>
        Native.BindGroupSetLabel(bindGroup, label);

    internal override void BufferAddRef(Buffer buffer) =>
        Native.BufferAddRef(buffer);

    internal override void BufferDestroy(Buffer buffer) =>
        Native.BufferDestroy(buffer);

    internal override void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Native.BufferGetConstMappedRange(buffer, offset, size);

    internal override BufferMapState BufferGetMapState(Buffer buffer) =>
        Native.BufferGetMapState(buffer);

    internal override void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Native.BufferGetMappedRange(buffer, offset, size);

    internal override ulong BufferGetSize(Buffer buffer) =>
        Native.BufferGetSize(buffer);

    internal override BufferUsage BufferGetUsage(Buffer buffer) =>
        Native.BufferGetUsage(buffer);

    internal override Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo) =>
        Native.BufferMapAsync(buffer, mode, offset, size, callbackInfo);

    internal override Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        Native.BufferReadMappedRange(buffer, offset, data, size);

    internal override void BufferRelease(Buffer buffer) =>
        Native.BufferRelease(buffer);

    internal override void BufferSetLabel(Buffer buffer, StringView label) =>
        Native.BufferSetLabel(buffer, label);

    internal override void BufferUnmap(Buffer buffer) =>
        Native.BufferUnmap(buffer);

    internal override Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        Native.BufferWriteMappedRange(buffer, offset, data, size);

    internal override Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities) =>
        Native.CodebrixAdapterGetDownlevelCapabilities(adapter, capabilities);

    internal override Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features) =>
        Native.CodebrixAdapterGetTextureFormatFeatures(adapter, format, features);

    internal override Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state) =>
        Native.CodebrixCommandEncoderTransitionTexture(commandEncoder, texture, state);

    internal override ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks) =>
        Native.CodebrixDeviceAddFaultListener(device, callbacks);

    internal override Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Native.CodebrixDeviceCreateTextureFromD3d12Resource(device, resource, descriptor, initialState);

    internal override Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Native.CodebrixDeviceCreateTextureFromMetalTexture(device, texture, descriptor, initialState);

    internal override Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Native.CodebrixDeviceCreateTextureFromVulkanImage(device, image, descriptor, initialState);

    internal override BackendType CodebrixDeviceGetBackend(Device device) =>
        Native.CodebrixDeviceGetBackend(device);

    internal override Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info) =>
        Native.CodebrixDeviceGetD3d12Info(device, info);

    internal override Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info) =>
        Native.CodebrixDeviceGetVulkanInfo(device, info);

    internal override Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result) =>
        Native.CodebrixDevicePoll(device, wait, timeoutNs, submissionIndex, result);

    internal override Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId) =>
        Native.CodebrixDeviceRemoveFaultListener(device, listenerId);

    internal override uint CodebrixGetApiVersion() =>
        Native.CodebrixGetApiVersion();

    internal override void CodebrixGetBuildInfo(CodebrixBuildInfo* info) =>
        Native.CodebrixGetBuildInfo(info);

    internal override CodebrixProcStatus CodebrixGetProcStatus(uint ordinal) =>
        Native.CodebrixGetProcStatus(ordinal);

    internal override Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment) =>
        Native.CodebrixGetStructLayout(structName, size, alignment);

    internal override Status CodebrixSetMetalPreciseMath(uint enabled) =>
        Native.CodebrixSetMetalPreciseMath(enabled);

    internal override Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info) =>
        Native.CodebrixTextureGetD3d12Info(texture, info);

    internal override Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info) =>
        Native.CodebrixTextureGetVulkanInfo(texture, info);

    internal override void CommandBufferAddRef(CommandBuffer commandBuffer) =>
        Native.CommandBufferAddRef(commandBuffer);

    internal override void CommandBufferRelease(CommandBuffer commandBuffer) =>
        Native.CommandBufferRelease(commandBuffer);

    internal override void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label) =>
        Native.CommandBufferSetLabel(commandBuffer, label);

    internal override void CommandEncoderAddRef(CommandEncoder commandEncoder) =>
        Native.CommandEncoderAddRef(commandEncoder);

    internal override ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor) =>
        Native.CommandEncoderBeginComputePass(commandEncoder, descriptor);

    internal override RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor) =>
        Native.CommandEncoderBeginRenderPass(commandEncoder, descriptor);

    internal override void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size) =>
        Native.CommandEncoderClearBuffer(commandEncoder, buffer, offset, size);

    internal override void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size) =>
        Native.CommandEncoderCopyBufferToBuffer(commandEncoder, source, sourceOffset, destination, destinationOffset, size);

    internal override void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Native.CommandEncoderCopyBufferToTexture(commandEncoder, source, destination, copySize);

    internal override void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize) =>
        Native.CommandEncoderCopyTextureToBuffer(commandEncoder, source, destination, copySize);

    internal override void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Native.CommandEncoderCopyTextureToTexture(commandEncoder, source, destination, copySize);

    internal override CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor) =>
        Native.CommandEncoderFinish(commandEncoder, descriptor);

    internal override void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel) =>
        Native.CommandEncoderInsertDebugMarker(commandEncoder, markerLabel);

    internal override void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder) =>
        Native.CommandEncoderPopDebugGroup(commandEncoder);

    internal override void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel) =>
        Native.CommandEncoderPushDebugGroup(commandEncoder, groupLabel);

    internal override void CommandEncoderRelease(CommandEncoder commandEncoder) =>
        Native.CommandEncoderRelease(commandEncoder);

    internal override void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset) =>
        Native.CommandEncoderResolveQuerySet(commandEncoder, querySet, firstQuery, queryCount, destination, destinationOffset);

    internal override void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label) =>
        Native.CommandEncoderSetLabel(commandEncoder, label);

    internal override void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex) =>
        Native.CommandEncoderWriteTimestamp(commandEncoder, querySet, queryIndex);

    internal override void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder) =>
        Native.ComputePassEncoderAddRef(computePassEncoder);

    internal override void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ) =>
        Native.ComputePassEncoderDispatchWorkgroups(computePassEncoder, workgroupCountX, workgroupCountY, workgroupCountZ);

    internal override void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Native.ComputePassEncoderDispatchWorkgroupsIndirect(computePassEncoder, indirectBuffer, indirectOffset);

    internal override void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder) =>
        Native.ComputePassEncoderEnd(computePassEncoder);

    internal override void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel) =>
        Native.ComputePassEncoderInsertDebugMarker(computePassEncoder, markerLabel);

    internal override void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder) =>
        Native.ComputePassEncoderPopDebugGroup(computePassEncoder);

    internal override void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel) =>
        Native.ComputePassEncoderPushDebugGroup(computePassEncoder, groupLabel);

    internal override void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder) =>
        Native.ComputePassEncoderRelease(computePassEncoder);

    internal override void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Native.ComputePassEncoderSetBindGroup(computePassEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    internal override void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size) =>
        Native.ComputePassEncoderSetImmediates(computePassEncoder, offset, data, size);

    internal override void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label) =>
        Native.ComputePassEncoderSetLabel(computePassEncoder, label);

    internal override void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline) =>
        Native.ComputePassEncoderSetPipeline(computePassEncoder, pipeline);

    internal override void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex) =>
        Native.ComputePassEncoderWriteTimestamp(computePassEncoder, querySet, queryIndex);

    internal override void ComputePipelineAddRef(ComputePipeline computePipeline) =>
        Native.ComputePipelineAddRef(computePipeline);

    internal override BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex) =>
        Native.ComputePipelineGetBindGroupLayout(computePipeline, groupIndex);

    internal override void ComputePipelineRelease(ComputePipeline computePipeline) =>
        Native.ComputePipelineRelease(computePipeline);

    internal override void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label) =>
        Native.ComputePipelineSetLabel(computePipeline, label);

    internal override Instance CreateInstance(InstanceDescriptor* descriptor) =>
        Native.CreateInstance(descriptor);

    internal override void DeviceAddRef(Device device) =>
        Native.DeviceAddRef(device);

    internal override BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor) =>
        Native.DeviceCreateBindGroup(device, descriptor);

    internal override BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor) =>
        Native.DeviceCreateBindGroupLayout(device, descriptor);

    internal override Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor) =>
        Native.DeviceCreateBuffer(device, descriptor);

    internal override CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor) =>
        Native.DeviceCreateCommandEncoder(device, descriptor);

    internal override ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor) =>
        Native.DeviceCreateComputePipeline(device, descriptor);

    internal override Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo) =>
        Native.DeviceCreateComputePipelineAsync(device, descriptor, callbackInfo);

    internal override PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor) =>
        Native.DeviceCreatePipelineLayout(device, descriptor);

    internal override QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor) =>
        Native.DeviceCreateQuerySet(device, descriptor);

    internal override RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor) =>
        Native.DeviceCreateRenderBundleEncoder(device, descriptor);

    internal override RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor) =>
        Native.DeviceCreateRenderPipeline(device, descriptor);

    internal override Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo) =>
        Native.DeviceCreateRenderPipelineAsync(device, descriptor, callbackInfo);

    internal override Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor) =>
        Native.DeviceCreateSampler(device, descriptor);

    internal override ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor) =>
        Native.DeviceCreateShaderModule(device, descriptor);

    internal override ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor) =>
        Native.DeviceCreateShaderModuleSpirV(device, descriptor);

    internal override ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks) =>
        Native.DeviceCreateShaderModuleTrusted(device, descriptor, runtimeChecks);

    internal override Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor) =>
        Native.DeviceCreateTexture(device, descriptor);

    internal override void DeviceDestroy(Device device) =>
        Native.DeviceDestroy(device);

    internal override Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo) =>
        Native.DeviceGetAdapterInfo(device, adapterInfo);

    internal override void DeviceGetFeatures(Device device, SupportedFeatures* features) =>
        Native.DeviceGetFeatures(device, features);

    internal override Status DeviceGetLimits(Device device, Limits* limits) =>
        Native.DeviceGetLimits(device, limits);

    internal override Future DeviceGetLostFuture(Device device) =>
        Native.DeviceGetLostFuture(device);

    internal override void* DeviceGetNativeMetalDevice(Device device) =>
        Native.DeviceGetNativeMetalDevice(device);

    internal override Queue DeviceGetQueue(Device device) =>
        Native.DeviceGetQueue(device);

    internal override uint DeviceHasFeature(Device device, FeatureName feature) =>
        Native.DeviceHasFeature(device, feature);

    internal override uint DevicePoll(Device device, uint wait, ulong* submissionIndex) =>
        Native.DevicePoll(device, wait, submissionIndex);

    internal override Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo) =>
        Native.DevicePopErrorScope(device, callbackInfo);

    internal override void DevicePushErrorScope(Device device, ErrorFilter filter) =>
        Native.DevicePushErrorScope(device, filter);

    internal override void DeviceRelease(Device device) =>
        Native.DeviceRelease(device);

    internal override void DeviceSetLabel(Device device, StringView label) =>
        Native.DeviceSetLabel(device, label);

    internal override uint DeviceStartGraphicsDebuggerCapture(Device device) =>
        Native.DeviceStartGraphicsDebuggerCapture(device);

    internal override void DeviceStopGraphicsDebuggerCapture(Device device) =>
        Native.DeviceStopGraphicsDebuggerCapture(device);

    internal override void ExternalTextureAddRef(ExternalTexture externalTexture) =>
        Native.ExternalTextureAddRef(externalTexture);

    internal override void ExternalTextureRelease(ExternalTexture externalTexture) =>
        Native.ExternalTextureRelease(externalTexture);

    internal override void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label) =>
        Native.ExternalTextureSetLabel(externalTexture, label);

    internal override void GetInstanceFeatures(SupportedInstanceFeatures* features) =>
        Native.GetInstanceFeatures(features);

    internal override Status GetInstanceLimits(InstanceLimits* limits) =>
        Native.GetInstanceLimits(limits);

    internal override delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName) =>
        Native.GetProcAddress(procName);

    internal override uint GetVersion() =>
        Native.GetVersion();

    internal override uint HasInstanceFeature(InstanceFeatureName feature) =>
        Native.HasInstanceFeature(feature);

    internal override void InstanceAddRef(Instance instance) =>
        Native.InstanceAddRef(instance);

    internal override Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor) =>
        Native.InstanceCreateSurface(instance, descriptor);

    internal override nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters) =>
        Native.InstanceEnumerateAdapters(instance, options, adapters);

    internal override void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features) =>
        Native.InstanceGetWGSLLanguageFeatures(instance, features);

    internal override uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature) =>
        Native.InstanceHasWGSLLanguageFeature(instance, feature);

    internal override void InstanceProcessEvents(Instance instance) =>
        Native.InstanceProcessEvents(instance);

    internal override void InstanceRelease(Instance instance) =>
        Native.InstanceRelease(instance);

    internal override Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo) =>
        Native.InstanceRequestAdapter(instance, options, callbackInfo);

    internal override WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS) =>
        Native.InstanceWaitAny(instance, futureCount, futures, timeoutNS);

    internal override void PipelineLayoutAddRef(PipelineLayout pipelineLayout) =>
        Native.PipelineLayoutAddRef(pipelineLayout);

    internal override void PipelineLayoutRelease(PipelineLayout pipelineLayout) =>
        Native.PipelineLayoutRelease(pipelineLayout);

    internal override void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label) =>
        Native.PipelineLayoutSetLabel(pipelineLayout, label);

    internal override void QuerySetAddRef(QuerySet querySet) =>
        Native.QuerySetAddRef(querySet);

    internal override void QuerySetDestroy(QuerySet querySet) =>
        Native.QuerySetDestroy(querySet);

    internal override uint QuerySetGetCount(QuerySet querySet) =>
        Native.QuerySetGetCount(querySet);

    internal override QueryType QuerySetGetType(QuerySet querySet) =>
        Native.QuerySetGetType(querySet);

    internal override void QuerySetRelease(QuerySet querySet) =>
        Native.QuerySetRelease(querySet);

    internal override void QuerySetSetLabel(QuerySet querySet, StringView label) =>
        Native.QuerySetSetLabel(querySet, label);

    internal override void QueueAddRef(Queue queue) =>
        Native.QueueAddRef(queue);

    internal override void* QueueGetNativeMetalCommandQueue(Queue queue) =>
        Native.QueueGetNativeMetalCommandQueue(queue);

    internal override float QueueGetTimestampPeriod(Queue queue) =>
        Native.QueueGetTimestampPeriod(queue);

    internal override Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo) =>
        Native.QueueOnSubmittedWorkDone(queue, callbackInfo);

    internal override void QueueRelease(Queue queue) =>
        Native.QueueRelease(queue);

    internal override void QueueSetLabel(Queue queue, StringView label) =>
        Native.QueueSetLabel(queue, label);

    internal override void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        Native.QueueSubmit(queue, commandCount, commands);

    internal override ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        Native.QueueSubmitForIndex(queue, commandCount, commands);

    internal override void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size) =>
        Native.QueueWriteBuffer(queue, buffer, bufferOffset, data, size);

    internal override void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize) =>
        Native.QueueWriteTexture(queue, destination, data, dataSize, dataLayout, writeSize);

    internal override void RenderBundleAddRef(RenderBundle renderBundle) =>
        Native.RenderBundleAddRef(renderBundle);

    internal override void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder) =>
        Native.RenderBundleEncoderAddRef(renderBundleEncoder);

    internal override void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Native.RenderBundleEncoderDraw(renderBundleEncoder, vertexCount, instanceCount, firstVertex, firstInstance);

    internal override void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Native.RenderBundleEncoderDrawIndexed(renderBundleEncoder, indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    internal override void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Native.RenderBundleEncoderDrawIndexedIndirect(renderBundleEncoder, indirectBuffer, indirectOffset);

    internal override void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Native.RenderBundleEncoderDrawIndirect(renderBundleEncoder, indirectBuffer, indirectOffset);

    internal override RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor) =>
        Native.RenderBundleEncoderFinish(renderBundleEncoder, descriptor);

    internal override void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel) =>
        Native.RenderBundleEncoderInsertDebugMarker(renderBundleEncoder, markerLabel);

    internal override void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder) =>
        Native.RenderBundleEncoderPopDebugGroup(renderBundleEncoder);

    internal override void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel) =>
        Native.RenderBundleEncoderPushDebugGroup(renderBundleEncoder, groupLabel);

    internal override void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder) =>
        Native.RenderBundleEncoderRelease(renderBundleEncoder);

    internal override void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Native.RenderBundleEncoderSetBindGroup(renderBundleEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    internal override void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size) =>
        Native.RenderBundleEncoderSetImmediates(renderBundleEncoder, offset, data, size);

    internal override void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Native.RenderBundleEncoderSetIndexBuffer(renderBundleEncoder, buffer, format, offset, size);

    internal override void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label) =>
        Native.RenderBundleEncoderSetLabel(renderBundleEncoder, label);

    internal override void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline) =>
        Native.RenderBundleEncoderSetPipeline(renderBundleEncoder, pipeline);

    internal override void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Native.RenderBundleEncoderSetVertexBuffer(renderBundleEncoder, slot, buffer, offset, size);

    internal override void RenderBundleRelease(RenderBundle renderBundle) =>
        Native.RenderBundleRelease(renderBundle);

    internal override void RenderBundleSetLabel(RenderBundle renderBundle, StringView label) =>
        Native.RenderBundleSetLabel(renderBundle, label);

    internal override void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder) =>
        Native.RenderPassEncoderAddRef(renderPassEncoder);

    internal override void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex) =>
        Native.RenderPassEncoderBeginOcclusionQuery(renderPassEncoder, queryIndex);

    internal override void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Native.RenderPassEncoderDraw(renderPassEncoder, vertexCount, instanceCount, firstVertex, firstInstance);

    internal override void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Native.RenderPassEncoderDrawIndexed(renderPassEncoder, indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    internal override void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Native.RenderPassEncoderDrawIndexedIndirect(renderPassEncoder, indirectBuffer, indirectOffset);

    internal override void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Native.RenderPassEncoderDrawIndirect(renderPassEncoder, indirectBuffer, indirectOffset);

    internal override void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder) =>
        Native.RenderPassEncoderEnd(renderPassEncoder);

    internal override void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder) =>
        Native.RenderPassEncoderEndOcclusionQuery(renderPassEncoder);

    internal override void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles) =>
        Native.RenderPassEncoderExecuteBundles(renderPassEncoder, bundleCount, bundles);

    internal override void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel) =>
        Native.RenderPassEncoderInsertDebugMarker(renderPassEncoder, markerLabel);

    internal override void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Native.RenderPassEncoderMultiDrawIndexedIndirect(encoder, buffer, offset, count);

    internal override void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Native.RenderPassEncoderMultiDrawIndexedIndirectCount(encoder, buffer, offset, countBuffer, countBufferOffset, maxCount);

    internal override void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Native.RenderPassEncoderMultiDrawIndirect(encoder, buffer, offset, count);

    internal override void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Native.RenderPassEncoderMultiDrawIndirectCount(encoder, buffer, offset, countBuffer, countBufferOffset, maxCount);

    internal override void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder) =>
        Native.RenderPassEncoderPopDebugGroup(renderPassEncoder);

    internal override void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel) =>
        Native.RenderPassEncoderPushDebugGroup(renderPassEncoder, groupLabel);

    internal override void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder) =>
        Native.RenderPassEncoderRelease(renderPassEncoder);

    internal override void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Native.RenderPassEncoderSetBindGroup(renderPassEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    internal override void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color) =>
        Native.RenderPassEncoderSetBlendConstant(renderPassEncoder, color);

    internal override void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size) =>
        Native.RenderPassEncoderSetImmediates(renderPassEncoder, offset, data, size);

    internal override void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Native.RenderPassEncoderSetIndexBuffer(renderPassEncoder, buffer, format, offset, size);

    internal override void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label) =>
        Native.RenderPassEncoderSetLabel(renderPassEncoder, label);

    internal override void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline) =>
        Native.RenderPassEncoderSetPipeline(renderPassEncoder, pipeline);

    internal override void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height) =>
        Native.RenderPassEncoderSetScissorRect(renderPassEncoder, x, y, width, height);

    internal override void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference) =>
        Native.RenderPassEncoderSetStencilReference(renderPassEncoder, reference);

    internal override void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Native.RenderPassEncoderSetVertexBuffer(renderPassEncoder, slot, buffer, offset, size);

    internal override void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth) =>
        Native.RenderPassEncoderSetViewport(renderPassEncoder, x, y, width, height, minDepth, maxDepth);

    internal override void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex) =>
        Native.RenderPassEncoderWriteTimestamp(renderPassEncoder, querySet, queryIndex);

    internal override void RenderPipelineAddRef(RenderPipeline renderPipeline) =>
        Native.RenderPipelineAddRef(renderPipeline);

    internal override BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex) =>
        Native.RenderPipelineGetBindGroupLayout(renderPipeline, groupIndex);

    internal override void RenderPipelineRelease(RenderPipeline renderPipeline) =>
        Native.RenderPipelineRelease(renderPipeline);

    internal override void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label) =>
        Native.RenderPipelineSetLabel(renderPipeline, label);

    internal override void SamplerAddRef(Sampler sampler) =>
        Native.SamplerAddRef(sampler);

    internal override void SamplerRelease(Sampler sampler) =>
        Native.SamplerRelease(sampler);

    internal override void SamplerSetLabel(Sampler sampler, StringView label) =>
        Native.SamplerSetLabel(sampler, label);

    internal override void ShaderModuleAddRef(ShaderModule shaderModule) =>
        Native.ShaderModuleAddRef(shaderModule);

    internal override Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo) =>
        Native.ShaderModuleGetCompilationInfo(shaderModule, callbackInfo);

    internal override void ShaderModuleRelease(ShaderModule shaderModule) =>
        Native.ShaderModuleRelease(shaderModule);

    internal override void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label) =>
        Native.ShaderModuleSetLabel(shaderModule, label);

    internal override void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures) =>
        Native.SupportedFeaturesFreeMembers(supportedFeatures);

    internal override void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures) =>
        Native.SupportedInstanceFeaturesFreeMembers(supportedInstanceFeatures);

    internal override void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures) =>
        Native.SupportedWGSLLanguageFeaturesFreeMembers(supportedWGSLLanguageFeatures);

    internal override void SurfaceAddRef(Surface surface) =>
        Native.SurfaceAddRef(surface);

    internal override void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities) =>
        Native.SurfaceCapabilitiesFreeMembers(surfaceCapabilities);

    internal override void SurfaceConfigure(Surface surface, SurfaceConfiguration* config) =>
        Native.SurfaceConfigure(surface, config);

    internal override Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities) =>
        Native.SurfaceGetCapabilities(surface, adapter, capabilities);

    internal override void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture) =>
        Native.SurfaceGetCurrentTexture(surface, surfaceTexture);

    internal override Status SurfacePresent(Surface surface) =>
        Native.SurfacePresent(surface);

    internal override void SurfaceRelease(Surface surface) =>
        Native.SurfaceRelease(surface);

    internal override void SurfaceSetLabel(Surface surface, StringView label) =>
        Native.SurfaceSetLabel(surface, label);

    internal override void SurfaceUnconfigure(Surface surface) =>
        Native.SurfaceUnconfigure(surface);

    internal override void TextureAddRef(Texture texture) =>
        Native.TextureAddRef(texture);

    internal override TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor) =>
        Native.TextureCreateView(texture, descriptor);

    internal override void TextureDestroy(Texture texture) =>
        Native.TextureDestroy(texture);

    internal override uint TextureGetDepthOrArrayLayers(Texture texture) =>
        Native.TextureGetDepthOrArrayLayers(texture);

    internal override TextureDimension TextureGetDimension(Texture texture) =>
        Native.TextureGetDimension(texture);

    internal override TextureFormat TextureGetFormat(Texture texture) =>
        Native.TextureGetFormat(texture);

    internal override uint TextureGetHeight(Texture texture) =>
        Native.TextureGetHeight(texture);

    internal override uint TextureGetMipLevelCount(Texture texture) =>
        Native.TextureGetMipLevelCount(texture);

    internal override void* TextureGetNativeMetalTexture(Texture texture) =>
        Native.TextureGetNativeMetalTexture(texture);

    internal override uint TextureGetSampleCount(Texture texture) =>
        Native.TextureGetSampleCount(texture);

    internal override TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture) =>
        Native.TextureGetTextureBindingViewDimension(texture);

    internal override TextureUsage TextureGetUsage(Texture texture) =>
        Native.TextureGetUsage(texture);

    internal override uint TextureGetWidth(Texture texture) =>
        Native.TextureGetWidth(texture);

    internal override void TextureRelease(Texture texture) =>
        Native.TextureRelease(texture);

    internal override void TextureSetLabel(Texture texture, StringView label) =>
        Native.TextureSetLabel(texture, label);

    internal override void TextureViewAddRef(TextureView textureView) =>
        Native.TextureViewAddRef(textureView);

    internal override void TextureViewRelease(TextureView textureView) =>
        Native.TextureViewRelease(textureView);

    internal override void TextureViewSetLabel(TextureView textureView, StringView label) =>
        Native.TextureViewSetLabel(textureView, label);

    internal static unsafe partial class Native
    {
        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterAddRef")]
        public static partial void AdapterAddRef(Adapter adapter);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetFeatures")]
        public static partial void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetInfo")]
        public static partial Status AdapterGetInfo(Adapter adapter, AdapterInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetLimits")]
        public static partial Status AdapterGetLimits(Adapter adapter, Limits* limits);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterHasFeature")]
        public static partial uint AdapterHasFeature(Adapter adapter, FeatureName feature);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterInfoFreeMembers")]
        public static partial void AdapterInfoFreeMembers(AdapterInfo adapterInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterRelease")]
        public static partial void AdapterRelease(Adapter adapter);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterRequestDevice")]
        public static partial Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupAddRef")]
        public static partial void BindGroupAddRef(BindGroup bindGroup);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutAddRef")]
        public static partial void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutRelease")]
        public static partial void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutSetLabel")]
        public static partial void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupRelease")]
        public static partial void BindGroupRelease(BindGroup bindGroup);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupSetLabel")]
        public static partial void BindGroupSetLabel(BindGroup bindGroup, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferAddRef")]
        public static partial void BufferAddRef(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferDestroy")]
        public static partial void BufferDestroy(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetConstMappedRange")]
        public static partial void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetMapState")]
        public static partial BufferMapState BufferGetMapState(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetMappedRange")]
        public static partial void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetSize")]
        public static partial ulong BufferGetSize(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetUsage")]
        public static partial BufferUsage BufferGetUsage(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferMapAsync")]
        public static partial Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferReadMappedRange")]
        public static partial Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferRelease")]
        public static partial void BufferRelease(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferSetLabel")]
        public static partial void BufferSetLabel(Buffer buffer, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferUnmap")]
        public static partial void BufferUnmap(Buffer buffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferWriteMappedRange")]
        public static partial Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixAdapterGetDownlevelCapabilities")]
        public static partial Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixAdapterGetTextureFormatFeatures")]
        public static partial Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixCommandEncoderTransitionTexture")]
        public static partial Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceAddFaultListener")]
        public static partial ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromD3d12Resource")]
        public static partial Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromMetalTexture")]
        public static partial Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromVulkanImage")]
        public static partial Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetBackend")]
        public static partial BackendType CodebrixDeviceGetBackend(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetD3d12Info")]
        public static partial Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetVulkanInfo")]
        public static partial Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDevicePoll")]
        public static partial Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceRemoveFaultListener")]
        public static partial Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetApiVersion")]
        public static partial uint CodebrixGetApiVersion();

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetBuildInfo")]
        public static partial void CodebrixGetBuildInfo(CodebrixBuildInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetProcStatus")]
        public static partial CodebrixProcStatus CodebrixGetProcStatus(uint ordinal);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetStructLayout")]
        public static partial Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixSetMetalPreciseMath")]
        public static partial Status CodebrixSetMetalPreciseMath(uint enabled);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixTextureGetD3d12Info")]
        public static partial Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixTextureGetVulkanInfo")]
        public static partial Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferAddRef")]
        public static partial void CommandBufferAddRef(CommandBuffer commandBuffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferRelease")]
        public static partial void CommandBufferRelease(CommandBuffer commandBuffer);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferSetLabel")]
        public static partial void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderAddRef")]
        public static partial void CommandEncoderAddRef(CommandEncoder commandEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderBeginComputePass")]
        public static partial ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderBeginRenderPass")]
        public static partial RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderClearBuffer")]
        public static partial void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyBufferToBuffer")]
        public static partial void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyBufferToTexture")]
        public static partial void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyTextureToBuffer")]
        public static partial void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyTextureToTexture")]
        public static partial void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderFinish")]
        public static partial CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderInsertDebugMarker")]
        public static partial void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderPopDebugGroup")]
        public static partial void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderPushDebugGroup")]
        public static partial void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderRelease")]
        public static partial void CommandEncoderRelease(CommandEncoder commandEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderResolveQuerySet")]
        public static partial void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderSetLabel")]
        public static partial void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderWriteTimestamp")]
        public static partial void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderAddRef")]
        public static partial void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderDispatchWorkgroups")]
        public static partial void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderDispatchWorkgroupsIndirect")]
        public static partial void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderEnd")]
        public static partial void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderInsertDebugMarker")]
        public static partial void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderPopDebugGroup")]
        public static partial void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderPushDebugGroup")]
        public static partial void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderRelease")]
        public static partial void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetBindGroup")]
        public static partial void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetImmediates")]
        public static partial void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetLabel")]
        public static partial void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetPipeline")]
        public static partial void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderWriteTimestamp")]
        public static partial void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineAddRef")]
        public static partial void ComputePipelineAddRef(ComputePipeline computePipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineGetBindGroupLayout")]
        public static partial BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineRelease")]
        public static partial void ComputePipelineRelease(ComputePipeline computePipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineSetLabel")]
        public static partial void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCreateInstance")]
        public static partial Instance CreateInstance(InstanceDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceAddRef")]
        public static partial void DeviceAddRef(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBindGroup")]
        public static partial BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBindGroupLayout")]
        public static partial BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBuffer")]
        public static partial Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateCommandEncoder")]
        public static partial CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateComputePipeline")]
        public static partial ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateComputePipelineAsync")]
        public static partial Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreatePipelineLayout")]
        public static partial PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateQuerySet")]
        public static partial QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderBundleEncoder")]
        public static partial RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderPipeline")]
        public static partial RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderPipelineAsync")]
        public static partial Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateSampler")]
        public static partial Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModule")]
        public static partial ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModuleSpirV")]
        public static partial ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModuleTrusted")]
        public static partial ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateTexture")]
        public static partial Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceDestroy")]
        public static partial void DeviceDestroy(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetAdapterInfo")]
        public static partial Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetFeatures")]
        public static partial void DeviceGetFeatures(Device device, SupportedFeatures* features);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetLimits")]
        public static partial Status DeviceGetLimits(Device device, Limits* limits);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetLostFuture")]
        public static partial Future DeviceGetLostFuture(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetNativeMetalDevice")]
        public static partial void* DeviceGetNativeMetalDevice(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetQueue")]
        public static partial Queue DeviceGetQueue(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceHasFeature")]
        public static partial uint DeviceHasFeature(Device device, FeatureName feature);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePoll")]
        public static partial uint DevicePoll(Device device, uint wait, ulong* submissionIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePopErrorScope")]
        public static partial Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePushErrorScope")]
        public static partial void DevicePushErrorScope(Device device, ErrorFilter filter);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceRelease")]
        public static partial void DeviceRelease(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceSetLabel")]
        public static partial void DeviceSetLabel(Device device, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceStartGraphicsDebuggerCapture")]
        public static partial uint DeviceStartGraphicsDebuggerCapture(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceStopGraphicsDebuggerCapture")]
        public static partial void DeviceStopGraphicsDebuggerCapture(Device device);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureAddRef")]
        public static partial void ExternalTextureAddRef(ExternalTexture externalTexture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureRelease")]
        public static partial void ExternalTextureRelease(ExternalTexture externalTexture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureSetLabel")]
        public static partial void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetInstanceFeatures")]
        public static partial void GetInstanceFeatures(SupportedInstanceFeatures* features);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetInstanceLimits")]
        public static partial Status GetInstanceLimits(InstanceLimits* limits);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetProcAddress")]
        public static partial delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetVersion")]
        public static partial uint GetVersion();

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuHasInstanceFeature")]
        public static partial uint HasInstanceFeature(InstanceFeatureName feature);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceAddRef")]
        public static partial void InstanceAddRef(Instance instance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceCreateSurface")]
        public static partial Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceEnumerateAdapters")]
        public static partial nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceGetWGSLLanguageFeatures")]
        public static partial void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceHasWGSLLanguageFeature")]
        public static partial uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceProcessEvents")]
        public static partial void InstanceProcessEvents(Instance instance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceRelease")]
        public static partial void InstanceRelease(Instance instance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceRequestAdapter")]
        public static partial Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceWaitAny")]
        public static partial WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutAddRef")]
        public static partial void PipelineLayoutAddRef(PipelineLayout pipelineLayout);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutRelease")]
        public static partial void PipelineLayoutRelease(PipelineLayout pipelineLayout);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutSetLabel")]
        public static partial void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetAddRef")]
        public static partial void QuerySetAddRef(QuerySet querySet);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetDestroy")]
        public static partial void QuerySetDestroy(QuerySet querySet);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetGetCount")]
        public static partial uint QuerySetGetCount(QuerySet querySet);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetGetType")]
        public static partial QueryType QuerySetGetType(QuerySet querySet);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetRelease")]
        public static partial void QuerySetRelease(QuerySet querySet);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetSetLabel")]
        public static partial void QuerySetSetLabel(QuerySet querySet, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueAddRef")]
        public static partial void QueueAddRef(Queue queue);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueGetNativeMetalCommandQueue")]
        public static partial void* QueueGetNativeMetalCommandQueue(Queue queue);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueGetTimestampPeriod")]
        public static partial float QueueGetTimestampPeriod(Queue queue);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueOnSubmittedWorkDone")]
        public static partial Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueRelease")]
        public static partial void QueueRelease(Queue queue);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSetLabel")]
        public static partial void QueueSetLabel(Queue queue, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSubmit")]
        public static partial void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSubmitForIndex")]
        public static partial ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueWriteBuffer")]
        public static partial void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueWriteTexture")]
        public static partial void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleAddRef")]
        public static partial void RenderBundleAddRef(RenderBundle renderBundle);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderAddRef")]
        public static partial void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDraw")]
        public static partial void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndexed")]
        public static partial void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndexedIndirect")]
        public static partial void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndirect")]
        public static partial void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderFinish")]
        public static partial RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderInsertDebugMarker")]
        public static partial void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderPopDebugGroup")]
        public static partial void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderPushDebugGroup")]
        public static partial void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderRelease")]
        public static partial void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetBindGroup")]
        public static partial void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetImmediates")]
        public static partial void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetIndexBuffer")]
        public static partial void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetLabel")]
        public static partial void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetPipeline")]
        public static partial void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetVertexBuffer")]
        public static partial void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleRelease")]
        public static partial void RenderBundleRelease(RenderBundle renderBundle);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleSetLabel")]
        public static partial void RenderBundleSetLabel(RenderBundle renderBundle, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderAddRef")]
        public static partial void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderBeginOcclusionQuery")]
        public static partial void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDraw")]
        public static partial void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndexed")]
        public static partial void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndexedIndirect")]
        public static partial void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndirect")]
        public static partial void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderEnd")]
        public static partial void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderEndOcclusionQuery")]
        public static partial void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderExecuteBundles")]
        public static partial void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderInsertDebugMarker")]
        public static partial void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect")]
        public static partial void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderMultiDrawIndexedIndirectCount")]
        public static partial void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixRenderPassEncoderMultiDrawIndirect")]
        public static partial void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderMultiDrawIndirectCount")]
        public static partial void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderPopDebugGroup")]
        public static partial void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderPushDebugGroup")]
        public static partial void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderRelease")]
        public static partial void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetBindGroup")]
        public static partial void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetBlendConstant")]
        public static partial void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetImmediates")]
        public static partial void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetIndexBuffer")]
        public static partial void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetLabel")]
        public static partial void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetPipeline")]
        public static partial void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetScissorRect")]
        public static partial void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetStencilReference")]
        public static partial void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetVertexBuffer")]
        public static partial void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetViewport")]
        public static partial void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderWriteTimestamp")]
        public static partial void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineAddRef")]
        public static partial void RenderPipelineAddRef(RenderPipeline renderPipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineGetBindGroupLayout")]
        public static partial BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineRelease")]
        public static partial void RenderPipelineRelease(RenderPipeline renderPipeline);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineSetLabel")]
        public static partial void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerAddRef")]
        public static partial void SamplerAddRef(Sampler sampler);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerRelease")]
        public static partial void SamplerRelease(Sampler sampler);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerSetLabel")]
        public static partial void SamplerSetLabel(Sampler sampler, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSetLogCallback")]
        public static partial void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSetLogLevel")]
        public static partial void SetLogLevel(LogLevel level);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleAddRef")]
        public static partial void ShaderModuleAddRef(ShaderModule shaderModule);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleGetCompilationInfo")]
        public static partial Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleRelease")]
        public static partial void ShaderModuleRelease(ShaderModule shaderModule);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleSetLabel")]
        public static partial void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedFeaturesFreeMembers")]
        public static partial void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedInstanceFeaturesFreeMembers")]
        public static partial void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedWGSLLanguageFeaturesFreeMembers")]
        public static partial void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceAddRef")]
        public static partial void SurfaceAddRef(Surface surface);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceCapabilitiesFreeMembers")]
        public static partial void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceConfigure")]
        public static partial void SurfaceConfigure(Surface surface, SurfaceConfiguration* config);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceGetCapabilities")]
        public static partial Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceGetCurrentTexture")]
        public static partial void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfacePresent")]
        public static partial Status SurfacePresent(Surface surface);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceRelease")]
        public static partial void SurfaceRelease(Surface surface);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceSetLabel")]
        public static partial void SurfaceSetLabel(Surface surface, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceUnconfigure")]
        public static partial void SurfaceUnconfigure(Surface surface);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureAddRef")]
        public static partial void TextureAddRef(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureCreateView")]
        public static partial TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureDestroy")]
        public static partial void TextureDestroy(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetDepthOrArrayLayers")]
        public static partial uint TextureGetDepthOrArrayLayers(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetDimension")]
        public static partial TextureDimension TextureGetDimension(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetFormat")]
        public static partial TextureFormat TextureGetFormat(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetHeight")]
        public static partial uint TextureGetHeight(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetMipLevelCount")]
        public static partial uint TextureGetMipLevelCount(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetNativeMetalTexture")]
        public static partial void* TextureGetNativeMetalTexture(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetSampleCount")]
        public static partial uint TextureGetSampleCount(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetTextureBindingViewDimension")]
        public static partial TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetUsage")]
        public static partial TextureUsage TextureGetUsage(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetWidth")]
        public static partial uint TextureGetWidth(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureRelease")]
        public static partial void TextureRelease(Texture texture);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureSetLabel")]
        public static partial void TextureSetLabel(Texture texture, StringView label);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewAddRef")]
        public static partial void TextureViewAddRef(TextureView textureView);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewRelease")]
        public static partial void TextureViewRelease(TextureView textureView);

        [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewSetLabel")]
        public static partial void TextureViewSetLabel(TextureView textureView, StringView label);
    }
}
