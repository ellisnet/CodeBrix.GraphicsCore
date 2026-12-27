namespace CodeBrix.GraphicsCore.WebGpu.Native;

// Written by tools/native-layer/native_layer.py from Functions.g.cs; do not edit.
internal abstract unsafe partial class NativeWebGpu
{
    internal virtual void AdapterAddRef(Adapter adapter) =>
        throw NativeBackend.NotSupported(nameof(AdapterAddRef));

    internal virtual void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features) =>
        throw NativeBackend.NotSupported(nameof(AdapterGetFeatures));

    internal virtual Status AdapterGetInfo(Adapter adapter, AdapterInfo* info) =>
        throw NativeBackend.NotSupported(nameof(AdapterGetInfo));

    internal virtual Status AdapterGetLimits(Adapter adapter, Limits* limits) =>
        throw NativeBackend.NotSupported(nameof(AdapterGetLimits));

    internal virtual uint AdapterHasFeature(Adapter adapter, FeatureName feature) =>
        throw NativeBackend.NotSupported(nameof(AdapterHasFeature));

    internal virtual void AdapterInfoFreeMembers(AdapterInfo adapterInfo) =>
        throw NativeBackend.NotSupported(nameof(AdapterInfoFreeMembers));

    internal virtual void AdapterRelease(Adapter adapter) =>
        throw NativeBackend.NotSupported(nameof(AdapterRelease));

    internal virtual Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(AdapterRequestDevice));

    internal virtual void BindGroupAddRef(BindGroup bindGroup) =>
        throw NativeBackend.NotSupported(nameof(BindGroupAddRef));

    internal virtual void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout) =>
        throw NativeBackend.NotSupported(nameof(BindGroupLayoutAddRef));

    internal virtual void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout) =>
        throw NativeBackend.NotSupported(nameof(BindGroupLayoutRelease));

    internal virtual void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label) =>
        throw NativeBackend.NotSupported(nameof(BindGroupLayoutSetLabel));

    internal virtual void BindGroupRelease(BindGroup bindGroup) =>
        throw NativeBackend.NotSupported(nameof(BindGroupRelease));

    internal virtual void BindGroupSetLabel(BindGroup bindGroup, StringView label) =>
        throw NativeBackend.NotSupported(nameof(BindGroupSetLabel));

    internal virtual void BufferAddRef(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferAddRef));

    internal virtual void BufferDestroy(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferDestroy));

    internal virtual void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size) =>
        throw NativeBackend.NotSupported(nameof(BufferGetConstMappedRange));

    internal virtual BufferMapState BufferGetMapState(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferGetMapState));

    internal virtual void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size) =>
        throw NativeBackend.NotSupported(nameof(BufferGetMappedRange));

    internal virtual ulong BufferGetSize(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferGetSize));

    internal virtual BufferUsage BufferGetUsage(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferGetUsage));

    internal virtual Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(BufferMapAsync));

    internal virtual Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(BufferReadMappedRange));

    internal virtual void BufferRelease(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferRelease));

    internal virtual void BufferSetLabel(Buffer buffer, StringView label) =>
        throw NativeBackend.NotSupported(nameof(BufferSetLabel));

    internal virtual void BufferUnmap(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferUnmap));

    internal virtual Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(BufferWriteMappedRange));

    internal virtual Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities) =>
        throw NativeBackend.NotSupported(nameof(CodebrixAdapterGetDownlevelCapabilities));

    internal virtual Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features) =>
        throw NativeBackend.NotSupported(nameof(CodebrixAdapterGetTextureFormatFeatures));

    internal virtual Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state) =>
        throw NativeBackend.NotSupported(nameof(CodebrixCommandEncoderTransitionTexture));

    internal virtual ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceAddFaultListener));

    internal virtual Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceCreateTextureFromD3d12Resource));

    internal virtual Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceCreateTextureFromMetalTexture));

    internal virtual Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceCreateTextureFromVulkanImage));

    internal virtual BackendType CodebrixDeviceGetBackend(Device device) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceGetBackend));

    internal virtual Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceGetD3d12Info));

    internal virtual Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceGetVulkanInfo));

    internal virtual Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDevicePoll));

    internal virtual Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId) =>
        throw NativeBackend.NotSupported(nameof(CodebrixDeviceRemoveFaultListener));

    internal virtual uint CodebrixGetApiVersion() =>
        throw NativeBackend.NotSupported(nameof(CodebrixGetApiVersion));

    internal virtual void CodebrixGetBuildInfo(CodebrixBuildInfo* info) =>
        throw NativeBackend.NotSupported(nameof(CodebrixGetBuildInfo));

    internal virtual CodebrixProcStatus CodebrixGetProcStatus(uint ordinal) =>
        throw NativeBackend.NotSupported(nameof(CodebrixGetProcStatus));

    internal virtual Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment) =>
        throw NativeBackend.NotSupported(nameof(CodebrixGetStructLayout));

    internal virtual Status CodebrixSetMetalPreciseMath(uint enabled) =>
        throw NativeBackend.NotSupported(nameof(CodebrixSetMetalPreciseMath));

    internal virtual Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info) =>
        throw NativeBackend.NotSupported(nameof(CodebrixTextureGetD3d12Info));

    internal virtual Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info) =>
        throw NativeBackend.NotSupported(nameof(CodebrixTextureGetVulkanInfo));

    internal virtual void CommandBufferAddRef(CommandBuffer commandBuffer) =>
        throw NativeBackend.NotSupported(nameof(CommandBufferAddRef));

    internal virtual void CommandBufferRelease(CommandBuffer commandBuffer) =>
        throw NativeBackend.NotSupported(nameof(CommandBufferRelease));

    internal virtual void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label) =>
        throw NativeBackend.NotSupported(nameof(CommandBufferSetLabel));

    internal virtual void CommandEncoderAddRef(CommandEncoder commandEncoder) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderAddRef));

    internal virtual ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderBeginComputePass));

    internal virtual RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderBeginRenderPass));

    internal virtual void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderClearBuffer));

    internal virtual void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderCopyBufferToBuffer));

    internal virtual void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderCopyBufferToTexture));

    internal virtual void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderCopyTextureToBuffer));

    internal virtual void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderCopyTextureToTexture));

    internal virtual CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderFinish));

    internal virtual void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderInsertDebugMarker));

    internal virtual void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderPopDebugGroup));

    internal virtual void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderPushDebugGroup));

    internal virtual void CommandEncoderRelease(CommandEncoder commandEncoder) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderRelease));

    internal virtual void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderResolveQuerySet));

    internal virtual void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderSetLabel));

    internal virtual void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex) =>
        throw NativeBackend.NotSupported(nameof(CommandEncoderWriteTimestamp));

    internal virtual void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderAddRef));

    internal virtual void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderDispatchWorkgroups));

    internal virtual void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderDispatchWorkgroupsIndirect));

    internal virtual void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderEnd));

    internal virtual void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderInsertDebugMarker));

    internal virtual void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderPopDebugGroup));

    internal virtual void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderPushDebugGroup));

    internal virtual void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderRelease));

    internal virtual void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderSetBindGroup));

    internal virtual void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderSetImmediates));

    internal virtual void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderSetLabel));

    internal virtual void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderSetPipeline));

    internal virtual void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex) =>
        throw NativeBackend.NotSupported(nameof(ComputePassEncoderWriteTimestamp));

    internal virtual void ComputePipelineAddRef(ComputePipeline computePipeline) =>
        throw NativeBackend.NotSupported(nameof(ComputePipelineAddRef));

    internal virtual BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex) =>
        throw NativeBackend.NotSupported(nameof(ComputePipelineGetBindGroupLayout));

    internal virtual void ComputePipelineRelease(ComputePipeline computePipeline) =>
        throw NativeBackend.NotSupported(nameof(ComputePipelineRelease));

    internal virtual void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label) =>
        throw NativeBackend.NotSupported(nameof(ComputePipelineSetLabel));

    internal virtual Instance CreateInstance(InstanceDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(CreateInstance));

    internal virtual void DeviceAddRef(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceAddRef));

    internal virtual BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateBindGroup));

    internal virtual BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateBindGroupLayout));

    internal virtual Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateBuffer));

    internal virtual CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateCommandEncoder));

    internal virtual ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateComputePipeline));

    internal virtual Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateComputePipelineAsync));

    internal virtual PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreatePipelineLayout));

    internal virtual QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateQuerySet));

    internal virtual RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateRenderBundleEncoder));

    internal virtual RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateRenderPipeline));

    internal virtual Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateRenderPipelineAsync));

    internal virtual Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateSampler));

    internal virtual ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateShaderModule));

    internal virtual ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateShaderModuleSpirV));

    internal virtual ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateShaderModuleTrusted));

    internal virtual Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(DeviceCreateTexture));

    internal virtual void DeviceDestroy(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceDestroy));

    internal virtual Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetAdapterInfo));

    internal virtual void DeviceGetFeatures(Device device, SupportedFeatures* features) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetFeatures));

    internal virtual Status DeviceGetLimits(Device device, Limits* limits) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetLimits));

    internal virtual Future DeviceGetLostFuture(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetLostFuture));

    internal virtual void* DeviceGetNativeMetalDevice(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetNativeMetalDevice));

    internal virtual Queue DeviceGetQueue(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetQueue));

    internal virtual uint DeviceHasFeature(Device device, FeatureName feature) =>
        throw NativeBackend.NotSupported(nameof(DeviceHasFeature));

    internal virtual uint DevicePoll(Device device, uint wait, ulong* submissionIndex) =>
        throw NativeBackend.NotSupported(nameof(DevicePoll));

    internal virtual Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(DevicePopErrorScope));

    internal virtual void DevicePushErrorScope(Device device, ErrorFilter filter) =>
        throw NativeBackend.NotSupported(nameof(DevicePushErrorScope));

    internal virtual void DeviceRelease(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceRelease));

    internal virtual void DeviceSetLabel(Device device, StringView label) =>
        throw NativeBackend.NotSupported(nameof(DeviceSetLabel));

    internal virtual uint DeviceStartGraphicsDebuggerCapture(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceStartGraphicsDebuggerCapture));

    internal virtual void DeviceStopGraphicsDebuggerCapture(Device device) =>
        throw NativeBackend.NotSupported(nameof(DeviceStopGraphicsDebuggerCapture));

    internal virtual void ExternalTextureAddRef(ExternalTexture externalTexture) =>
        throw NativeBackend.NotSupported(nameof(ExternalTextureAddRef));

    internal virtual void ExternalTextureRelease(ExternalTexture externalTexture) =>
        throw NativeBackend.NotSupported(nameof(ExternalTextureRelease));

    internal virtual void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label) =>
        throw NativeBackend.NotSupported(nameof(ExternalTextureSetLabel));

    internal virtual void GetInstanceFeatures(SupportedInstanceFeatures* features) =>
        throw NativeBackend.NotSupported(nameof(GetInstanceFeatures));

    internal virtual Status GetInstanceLimits(InstanceLimits* limits) =>
        throw NativeBackend.NotSupported(nameof(GetInstanceLimits));

    internal virtual delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName) =>
        throw NativeBackend.NotSupported(nameof(GetProcAddress));

    internal virtual uint GetVersion() =>
        throw NativeBackend.NotSupported(nameof(GetVersion));

    internal virtual uint HasInstanceFeature(InstanceFeatureName feature) =>
        throw NativeBackend.NotSupported(nameof(HasInstanceFeature));

    internal virtual void InstanceAddRef(Instance instance) =>
        throw NativeBackend.NotSupported(nameof(InstanceAddRef));

    internal virtual Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(InstanceCreateSurface));

    internal virtual nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters) =>
        throw NativeBackend.NotSupported(nameof(InstanceEnumerateAdapters));

    internal virtual void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features) =>
        throw NativeBackend.NotSupported(nameof(InstanceGetWGSLLanguageFeatures));

    internal virtual uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature) =>
        throw NativeBackend.NotSupported(nameof(InstanceHasWGSLLanguageFeature));

    internal virtual void InstanceProcessEvents(Instance instance) =>
        throw NativeBackend.NotSupported(nameof(InstanceProcessEvents));

    internal virtual void InstanceRelease(Instance instance) =>
        throw NativeBackend.NotSupported(nameof(InstanceRelease));

    internal virtual Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(InstanceRequestAdapter));

    internal virtual WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS) =>
        throw NativeBackend.NotSupported(nameof(InstanceWaitAny));

    internal virtual void PipelineLayoutAddRef(PipelineLayout pipelineLayout) =>
        throw NativeBackend.NotSupported(nameof(PipelineLayoutAddRef));

    internal virtual void PipelineLayoutRelease(PipelineLayout pipelineLayout) =>
        throw NativeBackend.NotSupported(nameof(PipelineLayoutRelease));

    internal virtual void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label) =>
        throw NativeBackend.NotSupported(nameof(PipelineLayoutSetLabel));

    internal virtual void QuerySetAddRef(QuerySet querySet) =>
        throw NativeBackend.NotSupported(nameof(QuerySetAddRef));

    internal virtual void QuerySetDestroy(QuerySet querySet) =>
        throw NativeBackend.NotSupported(nameof(QuerySetDestroy));

    internal virtual uint QuerySetGetCount(QuerySet querySet) =>
        throw NativeBackend.NotSupported(nameof(QuerySetGetCount));

    internal virtual QueryType QuerySetGetType(QuerySet querySet) =>
        throw NativeBackend.NotSupported(nameof(QuerySetGetType));

    internal virtual void QuerySetRelease(QuerySet querySet) =>
        throw NativeBackend.NotSupported(nameof(QuerySetRelease));

    internal virtual void QuerySetSetLabel(QuerySet querySet, StringView label) =>
        throw NativeBackend.NotSupported(nameof(QuerySetSetLabel));

    internal virtual void QueueAddRef(Queue queue) =>
        throw NativeBackend.NotSupported(nameof(QueueAddRef));

    internal virtual void* QueueGetNativeMetalCommandQueue(Queue queue) =>
        throw NativeBackend.NotSupported(nameof(QueueGetNativeMetalCommandQueue));

    internal virtual float QueueGetTimestampPeriod(Queue queue) =>
        throw NativeBackend.NotSupported(nameof(QueueGetTimestampPeriod));

    internal virtual Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(QueueOnSubmittedWorkDone));

    internal virtual void QueueRelease(Queue queue) =>
        throw NativeBackend.NotSupported(nameof(QueueRelease));

    internal virtual void QueueSetLabel(Queue queue, StringView label) =>
        throw NativeBackend.NotSupported(nameof(QueueSetLabel));

    internal virtual void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        throw NativeBackend.NotSupported(nameof(QueueSubmit));

    internal virtual ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        throw NativeBackend.NotSupported(nameof(QueueSubmitForIndex));

    internal virtual void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(QueueWriteBuffer));

    internal virtual void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize) =>
        throw NativeBackend.NotSupported(nameof(QueueWriteTexture));

    internal virtual void RenderBundleAddRef(RenderBundle renderBundle) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleAddRef));

    internal virtual void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderAddRef));

    internal virtual void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderDraw));

    internal virtual void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderDrawIndexed));

    internal virtual void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderDrawIndexedIndirect));

    internal virtual void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderDrawIndirect));

    internal virtual RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderFinish));

    internal virtual void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderInsertDebugMarker));

    internal virtual void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderPopDebugGroup));

    internal virtual void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderPushDebugGroup));

    internal virtual void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderRelease));

    internal virtual void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetBindGroup));

    internal virtual void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetImmediates));

    internal virtual void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetIndexBuffer));

    internal virtual void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetLabel));

    internal virtual void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetPipeline));

    internal virtual void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleEncoderSetVertexBuffer));

    internal virtual void RenderBundleRelease(RenderBundle renderBundle) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleRelease));

    internal virtual void RenderBundleSetLabel(RenderBundle renderBundle, StringView label) =>
        throw NativeBackend.NotSupported(nameof(RenderBundleSetLabel));

    internal virtual void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderAddRef));

    internal virtual void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderBeginOcclusionQuery));

    internal virtual void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderDraw));

    internal virtual void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderDrawIndexed));

    internal virtual void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderDrawIndexedIndirect));

    internal virtual void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderDrawIndirect));

    internal virtual void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderEnd));

    internal virtual void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderEndOcclusionQuery));

    internal virtual void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderExecuteBundles));

    internal virtual void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderInsertDebugMarker));

    internal virtual void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderMultiDrawIndexedIndirect));

    internal virtual void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderMultiDrawIndexedIndirectCount));

    internal virtual void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderMultiDrawIndirect));

    internal virtual void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderMultiDrawIndirectCount));

    internal virtual void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderPopDebugGroup));

    internal virtual void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderPushDebugGroup));

    internal virtual void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderRelease));

    internal virtual void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetBindGroup));

    internal virtual void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetBlendConstant));

    internal virtual void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetImmediates));

    internal virtual void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetIndexBuffer));

    internal virtual void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetLabel));

    internal virtual void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetPipeline));

    internal virtual void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetScissorRect));

    internal virtual void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetStencilReference));

    internal virtual void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetVertexBuffer));

    internal virtual void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderSetViewport));

    internal virtual void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex) =>
        throw NativeBackend.NotSupported(nameof(RenderPassEncoderWriteTimestamp));

    internal virtual void RenderPipelineAddRef(RenderPipeline renderPipeline) =>
        throw NativeBackend.NotSupported(nameof(RenderPipelineAddRef));

    internal virtual BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex) =>
        throw NativeBackend.NotSupported(nameof(RenderPipelineGetBindGroupLayout));

    internal virtual void RenderPipelineRelease(RenderPipeline renderPipeline) =>
        throw NativeBackend.NotSupported(nameof(RenderPipelineRelease));

    internal virtual void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label) =>
        throw NativeBackend.NotSupported(nameof(RenderPipelineSetLabel));

    internal virtual void SamplerAddRef(Sampler sampler) =>
        throw NativeBackend.NotSupported(nameof(SamplerAddRef));

    internal virtual void SamplerRelease(Sampler sampler) =>
        throw NativeBackend.NotSupported(nameof(SamplerRelease));

    internal virtual void SamplerSetLabel(Sampler sampler, StringView label) =>
        throw NativeBackend.NotSupported(nameof(SamplerSetLabel));

    internal virtual void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata) =>
        throw NativeBackend.NotSupported(nameof(SetLogCallback));

    internal virtual void SetLogLevel(LogLevel level) =>
        throw NativeBackend.NotSupported(nameof(SetLogLevel));

    internal virtual void ShaderModuleAddRef(ShaderModule shaderModule) =>
        throw NativeBackend.NotSupported(nameof(ShaderModuleAddRef));

    internal virtual Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo) =>
        throw NativeBackend.NotSupported(nameof(ShaderModuleGetCompilationInfo));

    internal virtual void ShaderModuleRelease(ShaderModule shaderModule) =>
        throw NativeBackend.NotSupported(nameof(ShaderModuleRelease));

    internal virtual void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label) =>
        throw NativeBackend.NotSupported(nameof(ShaderModuleSetLabel));

    internal virtual void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures) =>
        throw NativeBackend.NotSupported(nameof(SupportedFeaturesFreeMembers));

    internal virtual void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures) =>
        throw NativeBackend.NotSupported(nameof(SupportedInstanceFeaturesFreeMembers));

    internal virtual void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures) =>
        throw NativeBackend.NotSupported(nameof(SupportedWGSLLanguageFeaturesFreeMembers));

    internal virtual void SurfaceAddRef(Surface surface) =>
        throw NativeBackend.NotSupported(nameof(SurfaceAddRef));

    internal virtual void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities) =>
        throw NativeBackend.NotSupported(nameof(SurfaceCapabilitiesFreeMembers));

    internal virtual void SurfaceConfigure(Surface surface, SurfaceConfiguration* config) =>
        throw NativeBackend.NotSupported(nameof(SurfaceConfigure));

    internal virtual Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities) =>
        throw NativeBackend.NotSupported(nameof(SurfaceGetCapabilities));

    internal virtual void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture) =>
        throw NativeBackend.NotSupported(nameof(SurfaceGetCurrentTexture));

    internal virtual Status SurfacePresent(Surface surface) =>
        throw NativeBackend.NotSupported(nameof(SurfacePresent));

    internal virtual void SurfaceRelease(Surface surface) =>
        throw NativeBackend.NotSupported(nameof(SurfaceRelease));

    internal virtual void SurfaceSetLabel(Surface surface, StringView label) =>
        throw NativeBackend.NotSupported(nameof(SurfaceSetLabel));

    internal virtual void SurfaceUnconfigure(Surface surface) =>
        throw NativeBackend.NotSupported(nameof(SurfaceUnconfigure));

    internal virtual void TextureAddRef(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureAddRef));

    internal virtual TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor) =>
        throw NativeBackend.NotSupported(nameof(TextureCreateView));

    internal virtual void TextureDestroy(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureDestroy));

    internal virtual uint TextureGetDepthOrArrayLayers(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetDepthOrArrayLayers));

    internal virtual TextureDimension TextureGetDimension(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetDimension));

    internal virtual TextureFormat TextureGetFormat(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetFormat));

    internal virtual uint TextureGetHeight(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetHeight));

    internal virtual uint TextureGetMipLevelCount(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetMipLevelCount));

    internal virtual void* TextureGetNativeMetalTexture(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetNativeMetalTexture));

    internal virtual uint TextureGetSampleCount(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetSampleCount));

    internal virtual TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetTextureBindingViewDimension));

    internal virtual TextureUsage TextureGetUsage(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetUsage));

    internal virtual uint TextureGetWidth(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureGetWidth));

    internal virtual void TextureRelease(Texture texture) =>
        throw NativeBackend.NotSupported(nameof(TextureRelease));

    internal virtual void TextureSetLabel(Texture texture, StringView label) =>
        throw NativeBackend.NotSupported(nameof(TextureSetLabel));

    internal virtual void TextureViewAddRef(TextureView textureView) =>
        throw NativeBackend.NotSupported(nameof(TextureViewAddRef));

    internal virtual void TextureViewRelease(TextureView textureView) =>
        throw NativeBackend.NotSupported(nameof(TextureViewRelease));

    internal virtual void TextureViewSetLabel(TextureView textureView, StringView label) =>
        throw NativeBackend.NotSupported(nameof(TextureViewSetLabel));
}
