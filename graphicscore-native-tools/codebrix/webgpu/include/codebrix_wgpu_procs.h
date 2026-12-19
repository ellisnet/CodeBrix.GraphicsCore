/**
 * @file codebrix_wgpu_procs.h
 *
 * Native-module interop for the CodeBrixSkia library (CodeBrix.GraphicsCore.WebGpu.Native):
 *   - WGPUCodebrixProcTable: one function pointer for EVERY exported function (webgpu.h, wgpu.h,
 *     codebrix_wgpu.h) in ordinal order of the C symbol, after a header. The .NET side fills it from the
 *     library it loaded (CodeBrixWebGpuNative.GetProcTable) - use it when the module does not link to
 *     CodeBrixSkia itself (no load-order dependency).
 *   - WGPUCodebrixDeviceHandoff / WGPUCodebrixFrameHandoff: the versioned structs that carry a device and
 *     one frame's target into a module.
 * Check apiVersion, functionCount and signatureHash (or the hand-off struct's size and version) against
 * the constants below before using anything. The two wgpu.h multi-draw entries point at
 * wgpuCodebrixRenderPassEncoderMultiDrawIndirect / wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect.
 */

#ifndef CODEBRIX_WGPU_PROCS_H_
#define CODEBRIX_WGPU_PROCS_H_

#include <stddef.h>
#include <stdint.h>

#include <webgpu/webgpu.h>
#include "wgpu.h"
#include "codebrix_wgpu.h"

/** The number of function pointers in @ref WGPUCodebrixProcTable. */
#define WGPU_CODEBRIX_PROC_TABLE_FUNCTION_COUNT (241)
/** FNV-1a 64 of every entry's C signature ("return name(type, type)", one per line), in table order. */
#define WGPU_CODEBRIX_PROC_TABLE_SIGNATURE_HASH (UINT64_C(0x23F72588CBB2F7BF))
/** The layout version of @ref WGPUCodebrixDeviceHandoff. */
#define WGPU_CODEBRIX_DEVICE_HANDOFF_VERSION (1)
/** Set in flags when the device has an uncaptured-error handler (errors no scope catches are reported, not fatal). */
#define WGPU_CODEBRIX_DEVICE_HANDOFF_FLAG_UNCAPTURED_ERROR_HANDLER (UINT32_C(1))
/** The layout version of @ref WGPUCodebrixFrameHandoff. */
#define WGPU_CODEBRIX_FRAME_HANDOFF_VERSION (1)

#ifdef __cplusplus
extern "C" {
#endif

/** The function table. Filled by the library side; read-only for modules; valid for the life of the process. */
typedef struct WGPUCodebrixProcTable {
    /** sizeof(WGPUCodebrixProcTable) of the library side that filled the table. */
    uint32_t size;
    /** WGPU_CODEBRIX_API_VERSION of the loaded library (wgpuCodebrixGetApiVersion). */
    uint32_t apiVersion;
    /** The number of function pointers that follow the header (WGPU_CODEBRIX_PROC_TABLE_FUNCTION_COUNT). */
    uint32_t functionCount;
    /** Zero. */
    uint32_t reserved;
    /** FNV-1a 64 of every entry's C signature, in table order (WGPU_CODEBRIX_PROC_TABLE_SIGNATURE_HASH). */
    uint64_t signatureHash;
    /** wgpuAdapterAddRef. */
    void (*adapterAddRef)(WGPUAdapter adapter);
    /** wgpuAdapterGetFeatures. */
    void (*adapterGetFeatures)(WGPUAdapter adapter, WGPUSupportedFeatures * features);
    /** wgpuAdapterGetInfo. */
    WGPUStatus (*adapterGetInfo)(WGPUAdapter adapter, WGPUAdapterInfo * info);
    /** wgpuAdapterGetLimits. */
    WGPUStatus (*adapterGetLimits)(WGPUAdapter adapter, WGPULimits * limits);
    /** wgpuAdapterHasFeature. */
    WGPUBool (*adapterHasFeature)(WGPUAdapter adapter, WGPUFeatureName feature);
    /** wgpuAdapterInfoFreeMembers. */
    void (*adapterInfoFreeMembers)(WGPUAdapterInfo adapterInfo);
    /** wgpuAdapterRelease. */
    void (*adapterRelease)(WGPUAdapter adapter);
    /** wgpuAdapterRequestDevice. */
    WGPUFuture (*adapterRequestDevice)(WGPUAdapter adapter, WGPUDeviceDescriptor const * descriptor, WGPURequestDeviceCallbackInfo callbackInfo);
    /** wgpuBindGroupAddRef. */
    void (*bindGroupAddRef)(WGPUBindGroup bindGroup);
    /** wgpuBindGroupLayoutAddRef. */
    void (*bindGroupLayoutAddRef)(WGPUBindGroupLayout bindGroupLayout);
    /** wgpuBindGroupLayoutRelease. */
    void (*bindGroupLayoutRelease)(WGPUBindGroupLayout bindGroupLayout);
    /** wgpuBindGroupLayoutSetLabel. */
    void (*bindGroupLayoutSetLabel)(WGPUBindGroupLayout bindGroupLayout, WGPUStringView label);
    /** wgpuBindGroupRelease. */
    void (*bindGroupRelease)(WGPUBindGroup bindGroup);
    /** wgpuBindGroupSetLabel. */
    void (*bindGroupSetLabel)(WGPUBindGroup bindGroup, WGPUStringView label);
    /** wgpuBufferAddRef. */
    void (*bufferAddRef)(WGPUBuffer buffer);
    /** wgpuBufferDestroy. */
    void (*bufferDestroy)(WGPUBuffer buffer);
    /** wgpuBufferGetConstMappedRange. */
    void const * (*bufferGetConstMappedRange)(WGPUBuffer buffer, size_t offset, size_t size);
    /** wgpuBufferGetMapState. */
    WGPUBufferMapState (*bufferGetMapState)(WGPUBuffer buffer);
    /** wgpuBufferGetMappedRange. */
    void * (*bufferGetMappedRange)(WGPUBuffer buffer, size_t offset, size_t size);
    /** wgpuBufferGetSize. */
    uint64_t (*bufferGetSize)(WGPUBuffer buffer);
    /** wgpuBufferGetUsage. */
    WGPUBufferUsage (*bufferGetUsage)(WGPUBuffer buffer);
    /** wgpuBufferMapAsync. */
    WGPUFuture (*bufferMapAsync)(WGPUBuffer buffer, WGPUMapMode mode, size_t offset, size_t size, WGPUBufferMapCallbackInfo callbackInfo);
    /** wgpuBufferReadMappedRange. */
    WGPUStatus (*bufferReadMappedRange)(WGPUBuffer buffer, size_t offset, void * data, size_t size);
    /** wgpuBufferRelease. */
    void (*bufferRelease)(WGPUBuffer buffer);
    /** wgpuBufferSetLabel. */
    void (*bufferSetLabel)(WGPUBuffer buffer, WGPUStringView label);
    /** wgpuBufferUnmap. */
    void (*bufferUnmap)(WGPUBuffer buffer);
    /** wgpuBufferWriteMappedRange. */
    WGPUStatus (*bufferWriteMappedRange)(WGPUBuffer buffer, size_t offset, void const * data, size_t size);
    /** wgpuCodebrixAdapterGetDownlevelCapabilities. */
    WGPUStatus (*codebrixAdapterGetDownlevelCapabilities)(WGPUAdapter adapter, WGPUCodebrixDownlevelCapabilities * capabilities);
    /** wgpuCodebrixAdapterGetTextureFormatFeatures. */
    WGPUStatus (*codebrixAdapterGetTextureFormatFeatures)(WGPUAdapter adapter, WGPUTextureFormat format, WGPUCodebrixTextureFormatFeatures * features);
    /** wgpuCodebrixCommandEncoderTransitionTexture. NOTE: Dawn tracks texture states itself; the call validates its arguments and records nothing. */
    WGPUStatus (*codebrixCommandEncoderTransitionTexture)(WGPUCommandEncoder commandEncoder, WGPUTexture texture, WGPUCodebrixTextureState state);
    /** wgpuCodebrixDeviceAddFaultListener. */
    uint64_t (*codebrixDeviceAddFaultListener)(WGPUDevice device, WGPUCodebrixFaultCallbacks const * callbacks);
    /** wgpuCodebrixDeviceCreateTextureFromD3d12Resource. UNSUPPORTED: always returns NULL with this engine. */
    WGPUTexture (*codebrixDeviceCreateTextureFromD3d12Resource)(WGPUDevice device, void * resource, WGPUTextureDescriptor const * descriptor, WGPUCodebrixTextureState initialState);
    /** wgpuCodebrixDeviceCreateTextureFromMetalTexture. UNSUPPORTED: always returns NULL with this engine. */
    WGPUTexture (*codebrixDeviceCreateTextureFromMetalTexture)(WGPUDevice device, void * texture, WGPUTextureDescriptor const * descriptor, WGPUCodebrixTextureState initialState);
    /** wgpuCodebrixDeviceCreateTextureFromVulkanImage. UNSUPPORTED: always returns NULL with this engine (Dawn imports Vulkan memory only through shared texture memory). */
    WGPUTexture (*codebrixDeviceCreateTextureFromVulkanImage)(WGPUDevice device, void * image, WGPUTextureDescriptor const * descriptor, WGPUCodebrixTextureState initialState);
    /** wgpuCodebrixDeviceGetBackend. */
    WGPUBackendType (*codebrixDeviceGetBackend)(WGPUDevice device);
    /** wgpuCodebrixDeviceGetD3d12Info. */
    WGPUStatus (*codebrixDeviceGetD3d12Info)(WGPUDevice device, WGPUCodebrixD3d12DeviceInfo * info);
    /** wgpuCodebrixDeviceGetVulkanInfo. */
    WGPUStatus (*codebrixDeviceGetVulkanInfo)(WGPUDevice device, WGPUCodebrixVulkanDeviceInfo * info);
    /** wgpuCodebrixDevicePoll. */
    WGPUStatus (*codebrixDevicePoll)(WGPUDevice device, WGPUBool wait, uint64_t timeoutNs, uint64_t const * submissionIndex, WGPUCodebrixPollResult * result);
    /** wgpuCodebrixDeviceRemoveFaultListener. */
    WGPUStatus (*codebrixDeviceRemoveFaultListener)(WGPUDevice device, uint64_t listenerId);
    /** wgpuCodebrixGetApiVersion. */
    uint32_t (*codebrixGetApiVersion)(void);
    /** wgpuCodebrixGetBuildInfo. */
    void (*codebrixGetBuildInfo)(WGPUCodebrixBuildInfo * info);
    /** wgpuCodebrixGetProcStatus. */
    WGPUCodebrixProcStatus (*codebrixGetProcStatus)(uint32_t ordinal);
    /** wgpuCodebrixGetStructLayout. */
    WGPUStatus (*codebrixGetStructLayout)(WGPUStringView structName, size_t * size, size_t * alignment);
    /** wgpuCodebrixSetMetalPreciseMath. UNSUPPORTED: always returns WGPUStatus_Error with this engine (Dawn has no process-wide precise-math switch). */
    WGPUStatus (*codebrixSetMetalPreciseMath)(WGPUBool enabled);
    /** wgpuCodebrixTextureGetD3d12Info. */
    WGPUStatus (*codebrixTextureGetD3d12Info)(WGPUTexture texture, WGPUCodebrixD3d12TextureInfo * info);
    /** wgpuCodebrixTextureGetVulkanInfo. */
    WGPUStatus (*codebrixTextureGetVulkanInfo)(WGPUTexture texture, WGPUCodebrixVulkanTextureInfo * info);
    /** wgpuCommandBufferAddRef. */
    void (*commandBufferAddRef)(WGPUCommandBuffer commandBuffer);
    /** wgpuCommandBufferRelease. */
    void (*commandBufferRelease)(WGPUCommandBuffer commandBuffer);
    /** wgpuCommandBufferSetLabel. */
    void (*commandBufferSetLabel)(WGPUCommandBuffer commandBuffer, WGPUStringView label);
    /** wgpuCommandEncoderAddRef. */
    void (*commandEncoderAddRef)(WGPUCommandEncoder commandEncoder);
    /** wgpuCommandEncoderBeginComputePass. */
    WGPUComputePassEncoder (*commandEncoderBeginComputePass)(WGPUCommandEncoder commandEncoder, WGPUComputePassDescriptor const * descriptor);
    /** wgpuCommandEncoderBeginRenderPass. */
    WGPURenderPassEncoder (*commandEncoderBeginRenderPass)(WGPUCommandEncoder commandEncoder, WGPURenderPassDescriptor const * descriptor);
    /** wgpuCommandEncoderClearBuffer. */
    void (*commandEncoderClearBuffer)(WGPUCommandEncoder commandEncoder, WGPUBuffer buffer, uint64_t offset, uint64_t size);
    /** wgpuCommandEncoderCopyBufferToBuffer. */
    void (*commandEncoderCopyBufferToBuffer)(WGPUCommandEncoder commandEncoder, WGPUBuffer source, uint64_t sourceOffset, WGPUBuffer destination, uint64_t destinationOffset, uint64_t size);
    /** wgpuCommandEncoderCopyBufferToTexture. */
    void (*commandEncoderCopyBufferToTexture)(WGPUCommandEncoder commandEncoder, WGPUTexelCopyBufferInfo const * source, WGPUTexelCopyTextureInfo const * destination, WGPUExtent3D const * copySize);
    /** wgpuCommandEncoderCopyTextureToBuffer. */
    void (*commandEncoderCopyTextureToBuffer)(WGPUCommandEncoder commandEncoder, WGPUTexelCopyTextureInfo const * source, WGPUTexelCopyBufferInfo const * destination, WGPUExtent3D const * copySize);
    /** wgpuCommandEncoderCopyTextureToTexture. */
    void (*commandEncoderCopyTextureToTexture)(WGPUCommandEncoder commandEncoder, WGPUTexelCopyTextureInfo const * source, WGPUTexelCopyTextureInfo const * destination, WGPUExtent3D const * copySize);
    /** wgpuCommandEncoderFinish. */
    WGPUCommandBuffer (*commandEncoderFinish)(WGPUCommandEncoder commandEncoder, WGPUCommandBufferDescriptor const * descriptor);
    /** wgpuCommandEncoderInsertDebugMarker. */
    void (*commandEncoderInsertDebugMarker)(WGPUCommandEncoder commandEncoder, WGPUStringView markerLabel);
    /** wgpuCommandEncoderPopDebugGroup. */
    void (*commandEncoderPopDebugGroup)(WGPUCommandEncoder commandEncoder);
    /** wgpuCommandEncoderPushDebugGroup. */
    void (*commandEncoderPushDebugGroup)(WGPUCommandEncoder commandEncoder, WGPUStringView groupLabel);
    /** wgpuCommandEncoderRelease. */
    void (*commandEncoderRelease)(WGPUCommandEncoder commandEncoder);
    /** wgpuCommandEncoderResolveQuerySet. */
    void (*commandEncoderResolveQuerySet)(WGPUCommandEncoder commandEncoder, WGPUQuerySet querySet, uint32_t firstQuery, uint32_t queryCount, WGPUBuffer destination, uint64_t destinationOffset);
    /** wgpuCommandEncoderSetLabel. */
    void (*commandEncoderSetLabel)(WGPUCommandEncoder commandEncoder, WGPUStringView label);
    /** wgpuCommandEncoderWriteTimestamp. */
    void (*commandEncoderWriteTimestamp)(WGPUCommandEncoder commandEncoder, WGPUQuerySet querySet, uint32_t queryIndex);
    /** wgpuComputePassEncoderAddRef. */
    void (*computePassEncoderAddRef)(WGPUComputePassEncoder computePassEncoder);
    /** wgpuComputePassEncoderDispatchWorkgroups. */
    void (*computePassEncoderDispatchWorkgroups)(WGPUComputePassEncoder computePassEncoder, uint32_t workgroupCountX, uint32_t workgroupCountY, uint32_t workgroupCountZ);
    /** wgpuComputePassEncoderDispatchWorkgroupsIndirect. */
    void (*computePassEncoderDispatchWorkgroupsIndirect)(WGPUComputePassEncoder computePassEncoder, WGPUBuffer indirectBuffer, uint64_t indirectOffset);
    /** wgpuComputePassEncoderEnd. */
    void (*computePassEncoderEnd)(WGPUComputePassEncoder computePassEncoder);
    /** wgpuComputePassEncoderInsertDebugMarker. */
    void (*computePassEncoderInsertDebugMarker)(WGPUComputePassEncoder computePassEncoder, WGPUStringView markerLabel);
    /** wgpuComputePassEncoderPopDebugGroup. */
    void (*computePassEncoderPopDebugGroup)(WGPUComputePassEncoder computePassEncoder);
    /** wgpuComputePassEncoderPushDebugGroup. */
    void (*computePassEncoderPushDebugGroup)(WGPUComputePassEncoder computePassEncoder, WGPUStringView groupLabel);
    /** wgpuComputePassEncoderRelease. */
    void (*computePassEncoderRelease)(WGPUComputePassEncoder computePassEncoder);
    /** wgpuComputePassEncoderSetBindGroup. */
    void (*computePassEncoderSetBindGroup)(WGPUComputePassEncoder computePassEncoder, uint32_t groupIndex, WGPUBindGroup group, size_t dynamicOffsetCount, uint32_t const * dynamicOffsets);
    /** wgpuComputePassEncoderSetImmediates. */
    void (*computePassEncoderSetImmediates)(WGPUComputePassEncoder computePassEncoder, uint32_t offset, void const * data, size_t size);
    /** wgpuComputePassEncoderSetLabel. */
    void (*computePassEncoderSetLabel)(WGPUComputePassEncoder computePassEncoder, WGPUStringView label);
    /** wgpuComputePassEncoderSetPipeline. */
    void (*computePassEncoderSetPipeline)(WGPUComputePassEncoder computePassEncoder, WGPUComputePipeline pipeline);
    /** wgpuComputePassEncoderWriteTimestamp. */
    void (*computePassEncoderWriteTimestamp)(WGPUComputePassEncoder computePassEncoder, WGPUQuerySet querySet, uint32_t queryIndex);
    /** wgpuComputePipelineAddRef. */
    void (*computePipelineAddRef)(WGPUComputePipeline computePipeline);
    /** wgpuComputePipelineGetBindGroupLayout. */
    WGPUBindGroupLayout (*computePipelineGetBindGroupLayout)(WGPUComputePipeline computePipeline, uint32_t groupIndex);
    /** wgpuComputePipelineRelease. */
    void (*computePipelineRelease)(WGPUComputePipeline computePipeline);
    /** wgpuComputePipelineSetLabel. */
    void (*computePipelineSetLabel)(WGPUComputePipeline computePipeline, WGPUStringView label);
    /** wgpuCreateInstance. */
    WGPUInstance (*createInstance)(WGPUInstanceDescriptor const * descriptor);
    /** wgpuDeviceAddRef. */
    void (*deviceAddRef)(WGPUDevice device);
    /** wgpuDeviceCreateBindGroup. */
    WGPUBindGroup (*deviceCreateBindGroup)(WGPUDevice device, WGPUBindGroupDescriptor const * descriptor);
    /** wgpuDeviceCreateBindGroupLayout. */
    WGPUBindGroupLayout (*deviceCreateBindGroupLayout)(WGPUDevice device, WGPUBindGroupLayoutDescriptor const * descriptor);
    /** wgpuDeviceCreateBuffer. */
    WGPUBuffer (*deviceCreateBuffer)(WGPUDevice device, WGPUBufferDescriptor const * descriptor);
    /** wgpuDeviceCreateCommandEncoder. */
    WGPUCommandEncoder (*deviceCreateCommandEncoder)(WGPUDevice device, WGPUCommandEncoderDescriptor const * descriptor);
    /** wgpuDeviceCreateComputePipeline. */
    WGPUComputePipeline (*deviceCreateComputePipeline)(WGPUDevice device, WGPUComputePipelineDescriptor const * descriptor);
    /** wgpuDeviceCreateComputePipelineAsync. */
    WGPUFuture (*deviceCreateComputePipelineAsync)(WGPUDevice device, WGPUComputePipelineDescriptor const * descriptor, WGPUCreateComputePipelineAsyncCallbackInfo callbackInfo);
    /** wgpuDeviceCreatePipelineLayout. */
    WGPUPipelineLayout (*deviceCreatePipelineLayout)(WGPUDevice device, WGPUPipelineLayoutDescriptor const * descriptor);
    /** wgpuDeviceCreateQuerySet. */
    WGPUQuerySet (*deviceCreateQuerySet)(WGPUDevice device, WGPUQuerySetDescriptor const * descriptor);
    /** wgpuDeviceCreateRenderBundleEncoder. */
    WGPURenderBundleEncoder (*deviceCreateRenderBundleEncoder)(WGPUDevice device, WGPURenderBundleEncoderDescriptor const * descriptor);
    /** wgpuDeviceCreateRenderPipeline. */
    WGPURenderPipeline (*deviceCreateRenderPipeline)(WGPUDevice device, WGPURenderPipelineDescriptor const * descriptor);
    /** wgpuDeviceCreateRenderPipelineAsync. */
    WGPUFuture (*deviceCreateRenderPipelineAsync)(WGPUDevice device, WGPURenderPipelineDescriptor const * descriptor, WGPUCreateRenderPipelineAsyncCallbackInfo callbackInfo);
    /** wgpuDeviceCreateSampler. */
    WGPUSampler (*deviceCreateSampler)(WGPUDevice device, WGPUSamplerDescriptor const * descriptor);
    /** wgpuDeviceCreateShaderModule. */
    WGPUShaderModule (*deviceCreateShaderModule)(WGPUDevice device, WGPUShaderModuleDescriptor const * descriptor);
    /** wgpuDeviceCreateShaderModuleSpirV. */
    WGPUShaderModule (*deviceCreateShaderModuleSpirV)(WGPUDevice device, WGPUShaderModuleDescriptorSpirV const * descriptor);
    /** wgpuDeviceCreateShaderModuleTrusted. */
    WGPUShaderModule (*deviceCreateShaderModuleTrusted)(WGPUDevice device, WGPUShaderModuleDescriptor const * descriptor, WGPUShaderRuntimeChecks runtimeChecks);
    /** wgpuDeviceCreateTexture. */
    WGPUTexture (*deviceCreateTexture)(WGPUDevice device, WGPUTextureDescriptor const * descriptor);
    /** wgpuDeviceDestroy. */
    void (*deviceDestroy)(WGPUDevice device);
    /** wgpuDeviceGetAdapterInfo. */
    WGPUStatus (*deviceGetAdapterInfo)(WGPUDevice device, WGPUAdapterInfo * adapterInfo);
    /** wgpuDeviceGetFeatures. */
    void (*deviceGetFeatures)(WGPUDevice device, WGPUSupportedFeatures * features);
    /** wgpuDeviceGetLimits. */
    WGPUStatus (*deviceGetLimits)(WGPUDevice device, WGPULimits * limits);
    /** wgpuDeviceGetLostFuture. */
    WGPUFuture (*deviceGetLostFuture)(WGPUDevice device);
    /** wgpuDeviceGetNativeMetalDevice. */
    void * (*deviceGetNativeMetalDevice)(WGPUDevice device);
    /** wgpuDeviceGetQueue. */
    WGPUQueue (*deviceGetQueue)(WGPUDevice device);
    /** wgpuDeviceHasFeature. */
    WGPUBool (*deviceHasFeature)(WGPUDevice device, WGPUFeatureName feature);
    /** wgpuDevicePoll. NOTE: returns false when the wait fails (a foreign submission index, a lost device); use wgpuCodebrixDevicePoll for a structured result. */
    WGPUBool (*devicePoll)(WGPUDevice device, WGPUBool wait, WGPUSubmissionIndex const * submissionIndex);
    /** wgpuDevicePopErrorScope. */
    WGPUFuture (*devicePopErrorScope)(WGPUDevice device, WGPUPopErrorScopeCallbackInfo callbackInfo);
    /** wgpuDevicePushErrorScope. */
    void (*devicePushErrorScope)(WGPUDevice device, WGPUErrorFilter filter);
    /** wgpuDeviceRelease. */
    void (*deviceRelease)(WGPUDevice device);
    /** wgpuDeviceSetLabel. */
    void (*deviceSetLabel)(WGPUDevice device, WGPUStringView label);
    /** wgpuDeviceStartGraphicsDebuggerCapture. UNSUPPORTED: always returns false with this engine. */
    WGPUBool (*deviceStartGraphicsDebuggerCapture)(WGPUDevice device);
    /** wgpuDeviceStopGraphicsDebuggerCapture. UNSUPPORTED: does nothing with this engine. */
    void (*deviceStopGraphicsDebuggerCapture)(WGPUDevice device);
    /** wgpuExternalTextureAddRef. */
    void (*externalTextureAddRef)(WGPUExternalTexture externalTexture);
    /** wgpuExternalTextureRelease. */
    void (*externalTextureRelease)(WGPUExternalTexture externalTexture);
    /** wgpuExternalTextureSetLabel. */
    void (*externalTextureSetLabel)(WGPUExternalTexture externalTexture, WGPUStringView label);
    /** wgpuGetInstanceFeatures. */
    void (*getInstanceFeatures)(WGPUSupportedInstanceFeatures * features);
    /** wgpuGetInstanceLimits. */
    WGPUStatus (*getInstanceLimits)(WGPUInstanceLimits * limits);
    /** wgpuGetProcAddress. */
    WGPUProc (*getProcAddress)(WGPUStringView procName);
    /** wgpuGetVersion. */
    uint32_t (*getVersion)(void);
    /** wgpuHasInstanceFeature. */
    WGPUBool (*hasInstanceFeature)(WGPUInstanceFeatureName feature);
    /** wgpuInstanceAddRef. */
    void (*instanceAddRef)(WGPUInstance instance);
    /** wgpuInstanceCreateSurface. */
    WGPUSurface (*instanceCreateSurface)(WGPUInstance instance, WGPUSurfaceDescriptor const * descriptor);
    /** wgpuInstanceEnumerateAdapters. */
    size_t (*instanceEnumerateAdapters)(WGPUInstance instance, WGPUInstanceEnumerateAdapterOptions const * options, WGPUAdapter * adapters);
    /** wgpuInstanceGetWGSLLanguageFeatures. */
    void (*instanceGetWGSLLanguageFeatures)(WGPUInstance instance, WGPUSupportedWGSLLanguageFeatures * features);
    /** wgpuInstanceHasWGSLLanguageFeature. */
    WGPUBool (*instanceHasWGSLLanguageFeature)(WGPUInstance instance, WGPUWGSLLanguageFeatureName feature);
    /** wgpuInstanceProcessEvents. */
    void (*instanceProcessEvents)(WGPUInstance instance);
    /** wgpuInstanceRelease. */
    void (*instanceRelease)(WGPUInstance instance);
    /** wgpuInstanceRequestAdapter. */
    WGPUFuture (*instanceRequestAdapter)(WGPUInstance instance, WGPURequestAdapterOptions const * options, WGPURequestAdapterCallbackInfo callbackInfo);
    /** wgpuInstanceWaitAny. */
    WGPUWaitStatus (*instanceWaitAny)(WGPUInstance instance, size_t futureCount, WGPUFutureWaitInfo * futures, uint64_t timeoutNS);
    /** wgpuPipelineLayoutAddRef. */
    void (*pipelineLayoutAddRef)(WGPUPipelineLayout pipelineLayout);
    /** wgpuPipelineLayoutRelease. */
    void (*pipelineLayoutRelease)(WGPUPipelineLayout pipelineLayout);
    /** wgpuPipelineLayoutSetLabel. */
    void (*pipelineLayoutSetLabel)(WGPUPipelineLayout pipelineLayout, WGPUStringView label);
    /** wgpuQuerySetAddRef. */
    void (*querySetAddRef)(WGPUQuerySet querySet);
    /** wgpuQuerySetDestroy. */
    void (*querySetDestroy)(WGPUQuerySet querySet);
    /** wgpuQuerySetGetCount. */
    uint32_t (*querySetGetCount)(WGPUQuerySet querySet);
    /** wgpuQuerySetGetType. */
    WGPUQueryType (*querySetGetType)(WGPUQuerySet querySet);
    /** wgpuQuerySetRelease. */
    void (*querySetRelease)(WGPUQuerySet querySet);
    /** wgpuQuerySetSetLabel. */
    void (*querySetSetLabel)(WGPUQuerySet querySet, WGPUStringView label);
    /** wgpuQueueAddRef. */
    void (*queueAddRef)(WGPUQueue queue);
    /** wgpuQueueGetNativeMetalCommandQueue. */
    void * (*queueGetNativeMetalCommandQueue)(WGPUQueue queue);
    /** wgpuQueueGetTimestampPeriod. NOTE: always 1.0 - Dawn resolves timestamp queries to nanoseconds. */
    float (*queueGetTimestampPeriod)(WGPUQueue queue);
    /** wgpuQueueOnSubmittedWorkDone. */
    WGPUFuture (*queueOnSubmittedWorkDone)(WGPUQueue queue, WGPUQueueWorkDoneCallbackInfo callbackInfo);
    /** wgpuQueueRelease. */
    void (*queueRelease)(WGPUQueue queue);
    /** wgpuQueueSetLabel. */
    void (*queueSetLabel)(WGPUQueue queue, WGPUStringView label);
    /** wgpuQueueSubmit. */
    void (*queueSubmit)(WGPUQueue queue, size_t commandCount, WGPUCommandBuffer const * commands);
    /** wgpuQueueSubmitForIndex. */
    WGPUSubmissionIndex (*queueSubmitForIndex)(WGPUQueue queue, size_t commandCount, WGPUCommandBuffer const * commands);
    /** wgpuQueueWriteBuffer. */
    void (*queueWriteBuffer)(WGPUQueue queue, WGPUBuffer buffer, uint64_t bufferOffset, void const * data, size_t size);
    /** wgpuQueueWriteTexture. */
    void (*queueWriteTexture)(WGPUQueue queue, WGPUTexelCopyTextureInfo const * destination, void const * data, size_t dataSize, WGPUTexelCopyBufferLayout const * dataLayout, WGPUExtent3D const * writeSize);
    /** wgpuRenderBundleAddRef. */
    void (*renderBundleAddRef)(WGPURenderBundle renderBundle);
    /** wgpuRenderBundleEncoderAddRef. */
    void (*renderBundleEncoderAddRef)(WGPURenderBundleEncoder renderBundleEncoder);
    /** wgpuRenderBundleEncoderDraw. */
    void (*renderBundleEncoderDraw)(WGPURenderBundleEncoder renderBundleEncoder, uint32_t vertexCount, uint32_t instanceCount, uint32_t firstVertex, uint32_t firstInstance);
    /** wgpuRenderBundleEncoderDrawIndexed. */
    void (*renderBundleEncoderDrawIndexed)(WGPURenderBundleEncoder renderBundleEncoder, uint32_t indexCount, uint32_t instanceCount, uint32_t firstIndex, int32_t baseVertex, uint32_t firstInstance);
    /** wgpuRenderBundleEncoderDrawIndexedIndirect. */
    void (*renderBundleEncoderDrawIndexedIndirect)(WGPURenderBundleEncoder renderBundleEncoder, WGPUBuffer indirectBuffer, uint64_t indirectOffset);
    /** wgpuRenderBundleEncoderDrawIndirect. */
    void (*renderBundleEncoderDrawIndirect)(WGPURenderBundleEncoder renderBundleEncoder, WGPUBuffer indirectBuffer, uint64_t indirectOffset);
    /** wgpuRenderBundleEncoderFinish. */
    WGPURenderBundle (*renderBundleEncoderFinish)(WGPURenderBundleEncoder renderBundleEncoder, WGPURenderBundleDescriptor const * descriptor);
    /** wgpuRenderBundleEncoderInsertDebugMarker. */
    void (*renderBundleEncoderInsertDebugMarker)(WGPURenderBundleEncoder renderBundleEncoder, WGPUStringView markerLabel);
    /** wgpuRenderBundleEncoderPopDebugGroup. */
    void (*renderBundleEncoderPopDebugGroup)(WGPURenderBundleEncoder renderBundleEncoder);
    /** wgpuRenderBundleEncoderPushDebugGroup. */
    void (*renderBundleEncoderPushDebugGroup)(WGPURenderBundleEncoder renderBundleEncoder, WGPUStringView groupLabel);
    /** wgpuRenderBundleEncoderRelease. */
    void (*renderBundleEncoderRelease)(WGPURenderBundleEncoder renderBundleEncoder);
    /** wgpuRenderBundleEncoderSetBindGroup. */
    void (*renderBundleEncoderSetBindGroup)(WGPURenderBundleEncoder renderBundleEncoder, uint32_t groupIndex, WGPUBindGroup group, size_t dynamicOffsetCount, uint32_t const * dynamicOffsets);
    /** wgpuRenderBundleEncoderSetImmediates. */
    void (*renderBundleEncoderSetImmediates)(WGPURenderBundleEncoder renderBundleEncoder, uint32_t offset, void const * data, size_t size);
    /** wgpuRenderBundleEncoderSetIndexBuffer. */
    void (*renderBundleEncoderSetIndexBuffer)(WGPURenderBundleEncoder renderBundleEncoder, WGPUBuffer buffer, WGPUIndexFormat format, uint64_t offset, uint64_t size);
    /** wgpuRenderBundleEncoderSetLabel. */
    void (*renderBundleEncoderSetLabel)(WGPURenderBundleEncoder renderBundleEncoder, WGPUStringView label);
    /** wgpuRenderBundleEncoderSetPipeline. */
    void (*renderBundleEncoderSetPipeline)(WGPURenderBundleEncoder renderBundleEncoder, WGPURenderPipeline pipeline);
    /** wgpuRenderBundleEncoderSetVertexBuffer. */
    void (*renderBundleEncoderSetVertexBuffer)(WGPURenderBundleEncoder renderBundleEncoder, uint32_t slot, WGPUBuffer buffer, uint64_t offset, uint64_t size);
    /** wgpuRenderBundleRelease. */
    void (*renderBundleRelease)(WGPURenderBundle renderBundle);
    /** wgpuRenderBundleSetLabel. */
    void (*renderBundleSetLabel)(WGPURenderBundle renderBundle, WGPUStringView label);
    /** wgpuRenderPassEncoderAddRef. */
    void (*renderPassEncoderAddRef)(WGPURenderPassEncoder renderPassEncoder);
    /** wgpuRenderPassEncoderBeginOcclusionQuery. */
    void (*renderPassEncoderBeginOcclusionQuery)(WGPURenderPassEncoder renderPassEncoder, uint32_t queryIndex);
    /** wgpuRenderPassEncoderDraw. */
    void (*renderPassEncoderDraw)(WGPURenderPassEncoder renderPassEncoder, uint32_t vertexCount, uint32_t instanceCount, uint32_t firstVertex, uint32_t firstInstance);
    /** wgpuRenderPassEncoderDrawIndexed. */
    void (*renderPassEncoderDrawIndexed)(WGPURenderPassEncoder renderPassEncoder, uint32_t indexCount, uint32_t instanceCount, uint32_t firstIndex, int32_t baseVertex, uint32_t firstInstance);
    /** wgpuRenderPassEncoderDrawIndexedIndirect. */
    void (*renderPassEncoderDrawIndexedIndirect)(WGPURenderPassEncoder renderPassEncoder, WGPUBuffer indirectBuffer, uint64_t indirectOffset);
    /** wgpuRenderPassEncoderDrawIndirect. */
    void (*renderPassEncoderDrawIndirect)(WGPURenderPassEncoder renderPassEncoder, WGPUBuffer indirectBuffer, uint64_t indirectOffset);
    /** wgpuRenderPassEncoderEnd. */
    void (*renderPassEncoderEnd)(WGPURenderPassEncoder renderPassEncoder);
    /** wgpuRenderPassEncoderEndOcclusionQuery. */
    void (*renderPassEncoderEndOcclusionQuery)(WGPURenderPassEncoder renderPassEncoder);
    /** wgpuRenderPassEncoderExecuteBundles. */
    void (*renderPassEncoderExecuteBundles)(WGPURenderPassEncoder renderPassEncoder, size_t bundleCount, WGPURenderBundle const * bundles);
    /** wgpuRenderPassEncoderInsertDebugMarker. */
    void (*renderPassEncoderInsertDebugMarker)(WGPURenderPassEncoder renderPassEncoder, WGPUStringView markerLabel);
    /** wgpuRenderPassEncoderMultiDrawIndexedIndirect. */
    void (*renderPassEncoderMultiDrawIndexedIndirect)(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count);
    /** wgpuRenderPassEncoderMultiDrawIndexedIndirectCount. */
    void (*renderPassEncoderMultiDrawIndexedIndirectCount)(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount);
    /** wgpuRenderPassEncoderMultiDrawIndirect. */
    void (*renderPassEncoderMultiDrawIndirect)(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count);
    /** wgpuRenderPassEncoderMultiDrawIndirectCount. */
    void (*renderPassEncoderMultiDrawIndirectCount)(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount);
    /** wgpuRenderPassEncoderPopDebugGroup. */
    void (*renderPassEncoderPopDebugGroup)(WGPURenderPassEncoder renderPassEncoder);
    /** wgpuRenderPassEncoderPushDebugGroup. */
    void (*renderPassEncoderPushDebugGroup)(WGPURenderPassEncoder renderPassEncoder, WGPUStringView groupLabel);
    /** wgpuRenderPassEncoderRelease. */
    void (*renderPassEncoderRelease)(WGPURenderPassEncoder renderPassEncoder);
    /** wgpuRenderPassEncoderSetBindGroup. */
    void (*renderPassEncoderSetBindGroup)(WGPURenderPassEncoder renderPassEncoder, uint32_t groupIndex, WGPUBindGroup group, size_t dynamicOffsetCount, uint32_t const * dynamicOffsets);
    /** wgpuRenderPassEncoderSetBlendConstant. */
    void (*renderPassEncoderSetBlendConstant)(WGPURenderPassEncoder renderPassEncoder, WGPUColor const * color);
    /** wgpuRenderPassEncoderSetImmediates. */
    void (*renderPassEncoderSetImmediates)(WGPURenderPassEncoder renderPassEncoder, uint32_t offset, void const * data, size_t size);
    /** wgpuRenderPassEncoderSetIndexBuffer. */
    void (*renderPassEncoderSetIndexBuffer)(WGPURenderPassEncoder renderPassEncoder, WGPUBuffer buffer, WGPUIndexFormat format, uint64_t offset, uint64_t size);
    /** wgpuRenderPassEncoderSetLabel. */
    void (*renderPassEncoderSetLabel)(WGPURenderPassEncoder renderPassEncoder, WGPUStringView label);
    /** wgpuRenderPassEncoderSetPipeline. */
    void (*renderPassEncoderSetPipeline)(WGPURenderPassEncoder renderPassEncoder, WGPURenderPipeline pipeline);
    /** wgpuRenderPassEncoderSetScissorRect. */
    void (*renderPassEncoderSetScissorRect)(WGPURenderPassEncoder renderPassEncoder, uint32_t x, uint32_t y, uint32_t width, uint32_t height);
    /** wgpuRenderPassEncoderSetStencilReference. */
    void (*renderPassEncoderSetStencilReference)(WGPURenderPassEncoder renderPassEncoder, uint32_t reference);
    /** wgpuRenderPassEncoderSetVertexBuffer. */
    void (*renderPassEncoderSetVertexBuffer)(WGPURenderPassEncoder renderPassEncoder, uint32_t slot, WGPUBuffer buffer, uint64_t offset, uint64_t size);
    /** wgpuRenderPassEncoderSetViewport. */
    void (*renderPassEncoderSetViewport)(WGPURenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth);
    /** wgpuRenderPassEncoderWriteTimestamp. */
    void (*renderPassEncoderWriteTimestamp)(WGPURenderPassEncoder renderPassEncoder, WGPUQuerySet querySet, uint32_t queryIndex);
    /** wgpuRenderPipelineAddRef. */
    void (*renderPipelineAddRef)(WGPURenderPipeline renderPipeline);
    /** wgpuRenderPipelineGetBindGroupLayout. */
    WGPUBindGroupLayout (*renderPipelineGetBindGroupLayout)(WGPURenderPipeline renderPipeline, uint32_t groupIndex);
    /** wgpuRenderPipelineRelease. */
    void (*renderPipelineRelease)(WGPURenderPipeline renderPipeline);
    /** wgpuRenderPipelineSetLabel. */
    void (*renderPipelineSetLabel)(WGPURenderPipeline renderPipeline, WGPUStringView label);
    /** wgpuSamplerAddRef. */
    void (*samplerAddRef)(WGPUSampler sampler);
    /** wgpuSamplerRelease. */
    void (*samplerRelease)(WGPUSampler sampler);
    /** wgpuSamplerSetLabel. */
    void (*samplerSetLabel)(WGPUSampler sampler, WGPUStringView label);
    /** wgpuSetLogCallback. NOTE: receives the messages of every Dawn instance created after the call (Dawn delivers log messages per instance). */
    void (*setLogCallback)(WGPULogCallback callback, void * userdata);
    /** wgpuSetLogLevel. NOTE: filters the messages wgpuSetLogCallback receives; Dawn's own logging is not otherwise configurable. */
    void (*setLogLevel)(WGPULogLevel level);
    /** wgpuShaderModuleAddRef. */
    void (*shaderModuleAddRef)(WGPUShaderModule shaderModule);
    /** wgpuShaderModuleGetCompilationInfo. */
    WGPUFuture (*shaderModuleGetCompilationInfo)(WGPUShaderModule shaderModule, WGPUCompilationInfoCallbackInfo callbackInfo);
    /** wgpuShaderModuleRelease. */
    void (*shaderModuleRelease)(WGPUShaderModule shaderModule);
    /** wgpuShaderModuleSetLabel. */
    void (*shaderModuleSetLabel)(WGPUShaderModule shaderModule, WGPUStringView label);
    /** wgpuSupportedFeaturesFreeMembers. */
    void (*supportedFeaturesFreeMembers)(WGPUSupportedFeatures supportedFeatures);
    /** wgpuSupportedInstanceFeaturesFreeMembers. */
    void (*supportedInstanceFeaturesFreeMembers)(WGPUSupportedInstanceFeatures supportedInstanceFeatures);
    /** wgpuSupportedWGSLLanguageFeaturesFreeMembers. */
    void (*supportedWGSLLanguageFeaturesFreeMembers)(WGPUSupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures);
    /** wgpuSurfaceAddRef. */
    void (*surfaceAddRef)(WGPUSurface surface);
    /** wgpuSurfaceCapabilitiesFreeMembers. */
    void (*surfaceCapabilitiesFreeMembers)(WGPUSurfaceCapabilities surfaceCapabilities);
    /** wgpuSurfaceConfigure. */
    void (*surfaceConfigure)(WGPUSurface surface, WGPUSurfaceConfiguration const * config);
    /** wgpuSurfaceGetCapabilities. */
    WGPUStatus (*surfaceGetCapabilities)(WGPUSurface surface, WGPUAdapter adapter, WGPUSurfaceCapabilities * capabilities);
    /** wgpuSurfaceGetCurrentTexture. */
    void (*surfaceGetCurrentTexture)(WGPUSurface surface, WGPUSurfaceTexture * surfaceTexture);
    /** wgpuSurfacePresent. */
    WGPUStatus (*surfacePresent)(WGPUSurface surface);
    /** wgpuSurfaceRelease. */
    void (*surfaceRelease)(WGPUSurface surface);
    /** wgpuSurfaceSetLabel. */
    void (*surfaceSetLabel)(WGPUSurface surface, WGPUStringView label);
    /** wgpuSurfaceUnconfigure. */
    void (*surfaceUnconfigure)(WGPUSurface surface);
    /** wgpuTextureAddRef. */
    void (*textureAddRef)(WGPUTexture texture);
    /** wgpuTextureCreateView. */
    WGPUTextureView (*textureCreateView)(WGPUTexture texture, WGPUTextureViewDescriptor const * descriptor);
    /** wgpuTextureDestroy. */
    void (*textureDestroy)(WGPUTexture texture);
    /** wgpuTextureGetDepthOrArrayLayers. */
    uint32_t (*textureGetDepthOrArrayLayers)(WGPUTexture texture);
    /** wgpuTextureGetDimension. */
    WGPUTextureDimension (*textureGetDimension)(WGPUTexture texture);
    /** wgpuTextureGetFormat. */
    WGPUTextureFormat (*textureGetFormat)(WGPUTexture texture);
    /** wgpuTextureGetHeight. */
    uint32_t (*textureGetHeight)(WGPUTexture texture);
    /** wgpuTextureGetMipLevelCount. */
    uint32_t (*textureGetMipLevelCount)(WGPUTexture texture);
    /** wgpuTextureGetNativeMetalTexture. */
    void * (*textureGetNativeMetalTexture)(WGPUTexture texture);
    /** wgpuTextureGetSampleCount. */
    uint32_t (*textureGetSampleCount)(WGPUTexture texture);
    /** wgpuTextureGetTextureBindingViewDimension. */
    WGPUTextureViewDimension (*textureGetTextureBindingViewDimension)(WGPUTexture texture);
    /** wgpuTextureGetUsage. */
    WGPUTextureUsage (*textureGetUsage)(WGPUTexture texture);
    /** wgpuTextureGetWidth. */
    uint32_t (*textureGetWidth)(WGPUTexture texture);
    /** wgpuTextureRelease. */
    void (*textureRelease)(WGPUTexture texture);
    /** wgpuTextureSetLabel. */
    void (*textureSetLabel)(WGPUTexture texture, WGPUStringView label);
    /** wgpuTextureViewAddRef. */
    void (*textureViewAddRef)(WGPUTextureView textureView);
    /** wgpuTextureViewRelease. */
    void (*textureViewRelease)(WGPUTextureView textureView);
    /** wgpuTextureViewSetLabel. */
    void (*textureViewSetLabel)(WGPUTextureView textureView, WGPUStringView label);
} WGPUCodebrixProcTable;

/**
 * Everything a native module needs to work on a device another library owns: the contract version, the
 * function table and the instance / adapter / device / queue handles. Filled from any IWebGpuDeviceSource.
 *
 * The handles are BORROWED: valid while the owner keeps its device (until the owner is disposed); reading them
 * takes no reference. A module that keeps a handle longer calls its *AddRef and later *Release on it.
 */
typedef struct WGPUCodebrixDeviceHandoff {
    /** sizeof(WGPUCodebrixDeviceHandoff) as filled by the producer. */
    uint32_t size;
    /** The layout version of this struct (WGPU_CODEBRIX_DEVICE_HANDOFF_VERSION). */
    uint32_t version;
    /** WGPU_CODEBRIX_API_VERSION of the loaded library; refuse the hand-off when it differs from the one the module was built against. */
    uint32_t apiVersion;
    /** The backend the device runs on (WGPUBackendType_Undefined without a device). */
    WGPUBackendType backend;
    /** Bit WGPU_CODEBRIX_DEVICE_HANDOFF_FLAG_UNCAPTURED_ERROR_HANDLER: the device has an uncaptured-error handler. Without it any uncaptured validation error ENDS THE PROCESS - keep risky work inside error scopes. */
    uint32_t flags;
    /** Zero. */
    uint32_t reserved;
    /** The function table of the loaded library (process lifetime; never free it). */
    WGPUCodebrixProcTable const * procs;
    /** The instance, or NULL when the owner has none. */
    WGPUInstance instance;
    /** The adapter, or NULL when the owner has none. */
    WGPUAdapter adapter;
    /** The device; NULL means no usable device. */
    WGPUDevice device;
    /** The queue the owner submits to. */
    WGPUQueue queue;
} WGPUCodebrixDeviceHandoff;

/**
 * One frame's target for a native module: the texture another library owns (IWebGpuTextureTarget) and the
 * command encoder of its open pass.
 *
 * The handles are BORROWED for the pass only (from BeginWebGpuPass to EndWebGpuPass): record every command
 * that touches the texture into commandEncoder, on the thread that opened the pass, close your own render /
 * compute passes before returning, and never finish, submit or release the encoder.
 */
typedef struct WGPUCodebrixFrameHandoff {
    /** sizeof(WGPUCodebrixFrameHandoff) as filled by the producer. */
    uint32_t size;
    /** The layout version of this struct (WGPU_CODEBRIX_FRAME_HANDOFF_VERSION). */
    uint32_t version;
    /** The texture's format (pipelines must target it). */
    WGPUTextureFormat format;
    /** The width in pixels. */
    uint32_t width;
    /** The height in pixels. */
    uint32_t height;
    /** The texture's sample count (pipelines and depth attachments must match). */
    uint32_t sampleCount;
    /** The texture's usage flags. */
    WGPUTextureUsage usage;
    /** The texture. */
    WGPUTexture texture;
    /** A default view of the texture (a render attachment). */
    WGPUTextureView textureView;
    /** The encoder of the open pass (from BeginWebGpuPass); NULL when no pass is open - then record nothing. */
    WGPUCommandEncoder commandEncoder;
} WGPUCodebrixFrameHandoff;

#ifdef __cplusplus
} // extern "C"
#endif

/* Layout checks: any C or C++ compiler that includes this header verifies the generator's layouts. */
#if defined(__cplusplus)
#  define WGPU_CODEBRIX_STATIC_ASSERT(condition, message) static_assert(condition, message)
#else
#  define WGPU_CODEBRIX_STATIC_ASSERT(condition, message) _Static_assert(condition, message)
#endif

WGPU_CODEBRIX_STATIC_ASSERT((sizeof(WGPUCodebrixProcTable) - offsetof(WGPUCodebrixProcTable, adapterAddRef)) / sizeof(void (*)(void)) == WGPU_CODEBRIX_PROC_TABLE_FUNCTION_COUNT, "function table entry count");
#if UINTPTR_MAX == UINT64_MAX
WGPU_CODEBRIX_STATIC_ASSERT(sizeof(WGPUCodebrixProcTable) == 1952, "WGPUCodebrixProcTable size");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, size) == 0, "WGPUCodebrixProcTable.size offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, apiVersion) == 4, "WGPUCodebrixProcTable.apiVersion offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, functionCount) == 8, "WGPUCodebrixProcTable.functionCount offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, reserved) == 12, "WGPUCodebrixProcTable.reserved offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, signatureHash) == 16, "WGPUCodebrixProcTable.signatureHash offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixProcTable, adapterAddRef) == 24, "WGPUCodebrixProcTable.adapterAddRef offset");
WGPU_CODEBRIX_STATIC_ASSERT(sizeof(WGPUCodebrixDeviceHandoff) == 64, "WGPUCodebrixDeviceHandoff size");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, size) == 0, "WGPUCodebrixDeviceHandoff.size offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, version) == 4, "WGPUCodebrixDeviceHandoff.version offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, apiVersion) == 8, "WGPUCodebrixDeviceHandoff.apiVersion offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, backend) == 12, "WGPUCodebrixDeviceHandoff.backend offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, flags) == 16, "WGPUCodebrixDeviceHandoff.flags offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, reserved) == 20, "WGPUCodebrixDeviceHandoff.reserved offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, procs) == 24, "WGPUCodebrixDeviceHandoff.procs offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, instance) == 32, "WGPUCodebrixDeviceHandoff.instance offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, adapter) == 40, "WGPUCodebrixDeviceHandoff.adapter offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, device) == 48, "WGPUCodebrixDeviceHandoff.device offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixDeviceHandoff, queue) == 56, "WGPUCodebrixDeviceHandoff.queue offset");
WGPU_CODEBRIX_STATIC_ASSERT(sizeof(WGPUCodebrixFrameHandoff) == 56, "WGPUCodebrixFrameHandoff size");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, size) == 0, "WGPUCodebrixFrameHandoff.size offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, version) == 4, "WGPUCodebrixFrameHandoff.version offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, format) == 8, "WGPUCodebrixFrameHandoff.format offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, width) == 12, "WGPUCodebrixFrameHandoff.width offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, height) == 16, "WGPUCodebrixFrameHandoff.height offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, sampleCount) == 20, "WGPUCodebrixFrameHandoff.sampleCount offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, usage) == 24, "WGPUCodebrixFrameHandoff.usage offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, texture) == 32, "WGPUCodebrixFrameHandoff.texture offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, textureView) == 40, "WGPUCodebrixFrameHandoff.textureView offset");
WGPU_CODEBRIX_STATIC_ASSERT(offsetof(WGPUCodebrixFrameHandoff, commandEncoder) == 48, "WGPUCodebrixFrameHandoff.commandEncoder offset");
#endif

/**
 * Initializers of the static status and required-backend tables, one element per function-table entry, in
 * table order (from the notes; the library's wgpuCodebrixGetProcStatus also reports
 * WGPUCodebrixProcStatus_NotAvailableOnBackend for a backend it was built without). Use as
 *     static const WGPUCodebrixProcStatus statuses[] = WGPU_CODEBRIX_PROC_STATUS_TABLE;
 */
#define WGPU_CODEBRIX_PROC_STATUS_TABLE { \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Unsupported, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
    WGPUCodebrixProcStatus_Implemented, \
}
#define WGPU_CODEBRIX_PROC_BACKEND_TABLE { \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_D3D12, \
    WGPUBackendType_Metal, \
    WGPUBackendType_Vulkan, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_D3D12, \
    WGPUBackendType_Vulkan, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Metal, \
    WGPUBackendType_D3D12, \
    WGPUBackendType_Vulkan, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Metal, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Metal, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Metal, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
    WGPUBackendType_Undefined, \
}

#endif  /* CODEBRIX_WGPU_PROCS_H_ */
