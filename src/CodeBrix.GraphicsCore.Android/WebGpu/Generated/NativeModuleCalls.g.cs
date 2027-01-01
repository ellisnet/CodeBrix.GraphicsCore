using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Engine = CodeBrix.WebGpu.Native;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android;

// Written by tools/native-layer/android_webgpu.py from NativeFunctions.g.cs; do not edit.
internal static unsafe partial class NativeModuleCalls
{
    // The engine's own function where AndroidWebGpu only casts, an entry point below where it does more.
    private static void Fill(CodebrixProcTable* table, Engine.CodebrixProcTable* engine)
    {
        table->AdapterAddRef = (delegate* unmanaged[Cdecl]<Adapter, void>)engine->AdapterAddRef;
        table->AdapterGetFeatures = &AdapterGetFeatures;
        table->AdapterGetInfo = (delegate* unmanaged[Cdecl]<Adapter, AdapterInfo*, Status>)engine->AdapterGetInfo;
        table->AdapterGetLimits = &AdapterGetLimits;
        table->AdapterHasFeature = &AdapterHasFeature;
        table->AdapterInfoFreeMembers = (delegate* unmanaged[Cdecl]<AdapterInfo, void>)engine->AdapterInfoFreeMembers;
        table->AdapterRelease = (delegate* unmanaged[Cdecl]<Adapter, void>)engine->AdapterRelease;
        table->AdapterRequestDevice = &AdapterRequestDevice;
        table->BindGroupAddRef = (delegate* unmanaged[Cdecl]<BindGroup, void>)engine->BindGroupAddRef;
        table->BindGroupLayoutAddRef = (delegate* unmanaged[Cdecl]<BindGroupLayout, void>)engine->BindGroupLayoutAddRef;
        table->BindGroupLayoutRelease = (delegate* unmanaged[Cdecl]<BindGroupLayout, void>)engine->BindGroupLayoutRelease;
        table->BindGroupLayoutSetLabel = (delegate* unmanaged[Cdecl]<BindGroupLayout, StringView, void>)engine->BindGroupLayoutSetLabel;
        table->BindGroupRelease = (delegate* unmanaged[Cdecl]<BindGroup, void>)engine->BindGroupRelease;
        table->BindGroupSetLabel = (delegate* unmanaged[Cdecl]<BindGroup, StringView, void>)engine->BindGroupSetLabel;
        table->BufferAddRef = (delegate* unmanaged[Cdecl]<Buffer, void>)engine->BufferAddRef;
        table->BufferDestroy = (delegate* unmanaged[Cdecl]<Buffer, void>)engine->BufferDestroy;
        table->BufferGetConstMappedRange = (delegate* unmanaged[Cdecl]<Buffer, nuint, nuint, void*>)engine->BufferGetConstMappedRange;
        table->BufferGetMapState = (delegate* unmanaged[Cdecl]<Buffer, BufferMapState>)engine->BufferGetMapState;
        table->BufferGetMappedRange = (delegate* unmanaged[Cdecl]<Buffer, nuint, nuint, void*>)engine->BufferGetMappedRange;
        table->BufferGetSize = (delegate* unmanaged[Cdecl]<Buffer, ulong>)engine->BufferGetSize;
        table->BufferGetUsage = (delegate* unmanaged[Cdecl]<Buffer, BufferUsage>)engine->BufferGetUsage;
        table->BufferMapAsync = (delegate* unmanaged[Cdecl]<Buffer, MapMode, nuint, nuint, BufferMapCallbackInfo, Future>)engine->BufferMapAsync;
        table->BufferReadMappedRange = (delegate* unmanaged[Cdecl]<Buffer, nuint, void*, nuint, Status>)engine->BufferReadMappedRange;
        table->BufferRelease = (delegate* unmanaged[Cdecl]<Buffer, void>)engine->BufferRelease;
        table->BufferSetLabel = (delegate* unmanaged[Cdecl]<Buffer, StringView, void>)engine->BufferSetLabel;
        table->BufferUnmap = (delegate* unmanaged[Cdecl]<Buffer, void>)engine->BufferUnmap;
        table->BufferWriteMappedRange = (delegate* unmanaged[Cdecl]<Buffer, nuint, void*, nuint, Status>)engine->BufferWriteMappedRange;
        table->CodebrixAdapterGetDownlevelCapabilities = (delegate* unmanaged[Cdecl]<Adapter, CodebrixDownlevelCapabilities*, Status>)engine->CodebrixAdapterGetDownlevelCapabilities;
        table->CodebrixAdapterGetTextureFormatFeatures = (delegate* unmanaged[Cdecl]<Adapter, TextureFormat, CodebrixTextureFormatFeatures*, Status>)engine->CodebrixAdapterGetTextureFormatFeatures;
        table->CodebrixCommandEncoderTransitionTexture = (delegate* unmanaged[Cdecl]<CommandEncoder, Texture, CodebrixTextureState, Status>)engine->CodebrixCommandEncoderTransitionTexture;
        table->CodebrixDeviceAddFaultListener = (delegate* unmanaged[Cdecl]<Device, CodebrixFaultCallbacks*, ulong>)engine->CodebrixDeviceAddFaultListener;
        table->CodebrixDeviceCreateTextureFromD3d12Resource = (delegate* unmanaged[Cdecl]<Device, void*, TextureDescriptor*, CodebrixTextureState, Texture>)engine->CodebrixDeviceCreateTextureFromD3d12Resource;
        table->CodebrixDeviceCreateTextureFromMetalTexture = (delegate* unmanaged[Cdecl]<Device, void*, TextureDescriptor*, CodebrixTextureState, Texture>)engine->CodebrixDeviceCreateTextureFromMetalTexture;
        table->CodebrixDeviceCreateTextureFromVulkanImage = (delegate* unmanaged[Cdecl]<Device, void*, TextureDescriptor*, CodebrixTextureState, Texture>)engine->CodebrixDeviceCreateTextureFromVulkanImage;
        table->CodebrixDeviceGetBackend = (delegate* unmanaged[Cdecl]<Device, BackendType>)engine->CodebrixDeviceGetBackend;
        table->CodebrixDeviceGetD3d12Info = (delegate* unmanaged[Cdecl]<Device, CodebrixD3d12DeviceInfo*, Status>)engine->CodebrixDeviceGetD3d12Info;
        table->CodebrixDeviceGetVulkanInfo = (delegate* unmanaged[Cdecl]<Device, CodebrixVulkanDeviceInfo*, Status>)engine->CodebrixDeviceGetVulkanInfo;
        table->CodebrixDevicePoll = &CodebrixDevicePoll;
        table->CodebrixDeviceRemoveFaultListener = (delegate* unmanaged[Cdecl]<Device, ulong, Status>)engine->CodebrixDeviceRemoveFaultListener;
        table->CodebrixGetApiVersion = &CodebrixGetApiVersion;
        table->CodebrixGetBuildInfo = &CodebrixGetBuildInfo;
        table->CodebrixGetProcStatus = &CodebrixGetProcStatus;
        table->CodebrixGetStructLayout = (delegate* unmanaged[Cdecl]<StringView, nuint*, nuint*, Status>)engine->CodebrixGetStructLayout;
        table->CodebrixSetMetalPreciseMath = (delegate* unmanaged[Cdecl]<uint, Status>)engine->CodebrixSetMetalPreciseMath;
        table->CodebrixTextureGetD3d12Info = (delegate* unmanaged[Cdecl]<Texture, CodebrixD3d12TextureInfo*, Status>)engine->CodebrixTextureGetD3d12Info;
        table->CodebrixTextureGetVulkanInfo = (delegate* unmanaged[Cdecl]<Texture, CodebrixVulkanTextureInfo*, Status>)engine->CodebrixTextureGetVulkanInfo;
        table->CommandBufferAddRef = (delegate* unmanaged[Cdecl]<CommandBuffer, void>)engine->CommandBufferAddRef;
        table->CommandBufferRelease = (delegate* unmanaged[Cdecl]<CommandBuffer, void>)engine->CommandBufferRelease;
        table->CommandBufferSetLabel = (delegate* unmanaged[Cdecl]<CommandBuffer, StringView, void>)engine->CommandBufferSetLabel;
        table->CommandEncoderAddRef = (delegate* unmanaged[Cdecl]<CommandEncoder, void>)engine->CommandEncoderAddRef;
        table->CommandEncoderBeginComputePass = (delegate* unmanaged[Cdecl]<CommandEncoder, ComputePassDescriptor*, ComputePassEncoder>)engine->CommandEncoderBeginComputePass;
        table->CommandEncoderBeginRenderPass = (delegate* unmanaged[Cdecl]<CommandEncoder, RenderPassDescriptor*, RenderPassEncoder>)engine->CommandEncoderBeginRenderPass;
        table->CommandEncoderClearBuffer = (delegate* unmanaged[Cdecl]<CommandEncoder, Buffer, ulong, ulong, void>)engine->CommandEncoderClearBuffer;
        table->CommandEncoderCopyBufferToBuffer = (delegate* unmanaged[Cdecl]<CommandEncoder, Buffer, ulong, Buffer, ulong, ulong, void>)engine->CommandEncoderCopyBufferToBuffer;
        table->CommandEncoderCopyBufferToTexture = (delegate* unmanaged[Cdecl]<CommandEncoder, TexelCopyBufferInfo*, TexelCopyTextureInfo*, Extent3D*, void>)engine->CommandEncoderCopyBufferToTexture;
        table->CommandEncoderCopyTextureToBuffer = (delegate* unmanaged[Cdecl]<CommandEncoder, TexelCopyTextureInfo*, TexelCopyBufferInfo*, Extent3D*, void>)engine->CommandEncoderCopyTextureToBuffer;
        table->CommandEncoderCopyTextureToTexture = (delegate* unmanaged[Cdecl]<CommandEncoder, TexelCopyTextureInfo*, TexelCopyTextureInfo*, Extent3D*, void>)engine->CommandEncoderCopyTextureToTexture;
        table->CommandEncoderFinish = (delegate* unmanaged[Cdecl]<CommandEncoder, CommandBufferDescriptor*, CommandBuffer>)engine->CommandEncoderFinish;
        table->CommandEncoderInsertDebugMarker = (delegate* unmanaged[Cdecl]<CommandEncoder, StringView, void>)engine->CommandEncoderInsertDebugMarker;
        table->CommandEncoderPopDebugGroup = (delegate* unmanaged[Cdecl]<CommandEncoder, void>)engine->CommandEncoderPopDebugGroup;
        table->CommandEncoderPushDebugGroup = (delegate* unmanaged[Cdecl]<CommandEncoder, StringView, void>)engine->CommandEncoderPushDebugGroup;
        table->CommandEncoderRelease = (delegate* unmanaged[Cdecl]<CommandEncoder, void>)engine->CommandEncoderRelease;
        table->CommandEncoderResolveQuerySet = (delegate* unmanaged[Cdecl]<CommandEncoder, QuerySet, uint, uint, Buffer, ulong, void>)engine->CommandEncoderResolveQuerySet;
        table->CommandEncoderSetLabel = (delegate* unmanaged[Cdecl]<CommandEncoder, StringView, void>)engine->CommandEncoderSetLabel;
        table->CommandEncoderWriteTimestamp = (delegate* unmanaged[Cdecl]<CommandEncoder, QuerySet, uint, void>)engine->CommandEncoderWriteTimestamp;
        table->ComputePassEncoderAddRef = (delegate* unmanaged[Cdecl]<ComputePassEncoder, void>)engine->ComputePassEncoderAddRef;
        table->ComputePassEncoderDispatchWorkgroups = (delegate* unmanaged[Cdecl]<ComputePassEncoder, uint, uint, uint, void>)engine->ComputePassEncoderDispatchWorkgroups;
        table->ComputePassEncoderDispatchWorkgroupsIndirect = (delegate* unmanaged[Cdecl]<ComputePassEncoder, Buffer, ulong, void>)engine->ComputePassEncoderDispatchWorkgroupsIndirect;
        table->ComputePassEncoderEnd = (delegate* unmanaged[Cdecl]<ComputePassEncoder, void>)engine->ComputePassEncoderEnd;
        table->ComputePassEncoderInsertDebugMarker = (delegate* unmanaged[Cdecl]<ComputePassEncoder, StringView, void>)engine->ComputePassEncoderInsertDebugMarker;
        table->ComputePassEncoderPopDebugGroup = (delegate* unmanaged[Cdecl]<ComputePassEncoder, void>)engine->ComputePassEncoderPopDebugGroup;
        table->ComputePassEncoderPushDebugGroup = (delegate* unmanaged[Cdecl]<ComputePassEncoder, StringView, void>)engine->ComputePassEncoderPushDebugGroup;
        table->ComputePassEncoderRelease = (delegate* unmanaged[Cdecl]<ComputePassEncoder, void>)engine->ComputePassEncoderRelease;
        table->ComputePassEncoderSetBindGroup = (delegate* unmanaged[Cdecl]<ComputePassEncoder, uint, BindGroup, nuint, uint*, void>)engine->ComputePassEncoderSetBindGroup;
        table->ComputePassEncoderSetImmediates = (delegate* unmanaged[Cdecl]<ComputePassEncoder, uint, void*, nuint, void>)engine->ComputePassEncoderSetImmediates;
        table->ComputePassEncoderSetLabel = (delegate* unmanaged[Cdecl]<ComputePassEncoder, StringView, void>)engine->ComputePassEncoderSetLabel;
        table->ComputePassEncoderSetPipeline = (delegate* unmanaged[Cdecl]<ComputePassEncoder, ComputePipeline, void>)engine->ComputePassEncoderSetPipeline;
        table->ComputePassEncoderWriteTimestamp = (delegate* unmanaged[Cdecl]<ComputePassEncoder, QuerySet, uint, void>)engine->ComputePassEncoderWriteTimestamp;
        table->ComputePipelineAddRef = (delegate* unmanaged[Cdecl]<ComputePipeline, void>)engine->ComputePipelineAddRef;
        table->ComputePipelineGetBindGroupLayout = (delegate* unmanaged[Cdecl]<ComputePipeline, uint, BindGroupLayout>)engine->ComputePipelineGetBindGroupLayout;
        table->ComputePipelineRelease = (delegate* unmanaged[Cdecl]<ComputePipeline, void>)engine->ComputePipelineRelease;
        table->ComputePipelineSetLabel = (delegate* unmanaged[Cdecl]<ComputePipeline, StringView, void>)engine->ComputePipelineSetLabel;
        table->CreateInstance = &CreateInstance;
        table->DeviceAddRef = &DeviceAddRef;
        table->DeviceCreateBindGroup = (delegate* unmanaged[Cdecl]<Device, BindGroupDescriptor*, BindGroup>)engine->DeviceCreateBindGroup;
        table->DeviceCreateBindGroupLayout = (delegate* unmanaged[Cdecl]<Device, BindGroupLayoutDescriptor*, BindGroupLayout>)engine->DeviceCreateBindGroupLayout;
        table->DeviceCreateBuffer = &DeviceCreateBuffer;
        table->DeviceCreateCommandEncoder = (delegate* unmanaged[Cdecl]<Device, CommandEncoderDescriptor*, CommandEncoder>)engine->DeviceCreateCommandEncoder;
        table->DeviceCreateComputePipeline = (delegate* unmanaged[Cdecl]<Device, ComputePipelineDescriptor*, ComputePipeline>)engine->DeviceCreateComputePipeline;
        table->DeviceCreateComputePipelineAsync = (delegate* unmanaged[Cdecl]<Device, ComputePipelineDescriptor*, CreateComputePipelineAsyncCallbackInfo, Future>)engine->DeviceCreateComputePipelineAsync;
        table->DeviceCreatePipelineLayout = (delegate* unmanaged[Cdecl]<Device, PipelineLayoutDescriptor*, PipelineLayout>)engine->DeviceCreatePipelineLayout;
        table->DeviceCreateQuerySet = (delegate* unmanaged[Cdecl]<Device, QuerySetDescriptor*, QuerySet>)engine->DeviceCreateQuerySet;
        table->DeviceCreateRenderBundleEncoder = (delegate* unmanaged[Cdecl]<Device, RenderBundleEncoderDescriptor*, RenderBundleEncoder>)engine->DeviceCreateRenderBundleEncoder;
        table->DeviceCreateRenderPipeline = (delegate* unmanaged[Cdecl]<Device, RenderPipelineDescriptor*, RenderPipeline>)engine->DeviceCreateRenderPipeline;
        table->DeviceCreateRenderPipelineAsync = (delegate* unmanaged[Cdecl]<Device, RenderPipelineDescriptor*, CreateRenderPipelineAsyncCallbackInfo, Future>)engine->DeviceCreateRenderPipelineAsync;
        table->DeviceCreateSampler = (delegate* unmanaged[Cdecl]<Device, SamplerDescriptor*, Sampler>)engine->DeviceCreateSampler;
        table->DeviceCreateShaderModule = &DeviceCreateShaderModule;
        table->DeviceCreateShaderModuleSpirV = &DeviceCreateShaderModuleSpirV;
        table->DeviceCreateShaderModuleTrusted = &DeviceCreateShaderModuleTrusted;
        table->DeviceCreateTexture = &DeviceCreateTexture;
        table->DeviceDestroy = &DeviceDestroy;
        table->DeviceGetAdapterInfo = (delegate* unmanaged[Cdecl]<Device, AdapterInfo*, Status>)engine->DeviceGetAdapterInfo;
        table->DeviceGetFeatures = &DeviceGetFeatures;
        table->DeviceGetLimits = &DeviceGetLimits;
        table->DeviceGetLostFuture = &DeviceGetLostFuture;
        table->DeviceGetNativeMetalDevice = (delegate* unmanaged[Cdecl]<Device, void*>)engine->DeviceGetNativeMetalDevice;
        table->DeviceGetQueue = &DeviceGetQueue;
        table->DeviceHasFeature = &DeviceHasFeature;
        table->DevicePoll = &DevicePoll;
        table->DevicePopErrorScope = (delegate* unmanaged[Cdecl]<Device, PopErrorScopeCallbackInfo, Future>)engine->DevicePopErrorScope;
        table->DevicePushErrorScope = (delegate* unmanaged[Cdecl]<Device, ErrorFilter, void>)engine->DevicePushErrorScope;
        table->DeviceRelease = &DeviceRelease;
        table->DeviceSetLabel = (delegate* unmanaged[Cdecl]<Device, StringView, void>)engine->DeviceSetLabel;
        table->DeviceStartGraphicsDebuggerCapture = &DeviceStartGraphicsDebuggerCapture;
        table->DeviceStopGraphicsDebuggerCapture = &DeviceStopGraphicsDebuggerCapture;
        table->ExternalTextureAddRef = &ExternalTextureAddRef;
        table->ExternalTextureRelease = &ExternalTextureRelease;
        table->ExternalTextureSetLabel = &ExternalTextureSetLabel;
        table->GetInstanceFeatures = &GetInstanceFeatures;
        table->GetInstanceLimits = (delegate* unmanaged[Cdecl]<InstanceLimits*, Status>)engine->GetInstanceLimits;
        table->GetProcAddress = &GetProcAddress;
        table->GetVersion = (delegate* unmanaged[Cdecl]<uint>)engine->GetVersion;
        table->HasInstanceFeature = &HasInstanceFeature;
        table->InstanceAddRef = (delegate* unmanaged[Cdecl]<Instance, void>)engine->InstanceAddRef;
        table->InstanceCreateSurface = (delegate* unmanaged[Cdecl]<Instance, SurfaceDescriptor*, Surface>)engine->InstanceCreateSurface;
        table->InstanceEnumerateAdapters = (delegate* unmanaged[Cdecl]<Instance, InstanceEnumerateAdapterOptions*, Adapter*, nuint>)engine->InstanceEnumerateAdapters;
        table->InstanceGetWGSLLanguageFeatures = (delegate* unmanaged[Cdecl]<Instance, SupportedWGSLLanguageFeatures*, void>)engine->InstanceGetWGSLLanguageFeatures;
        table->InstanceHasWGSLLanguageFeature = (delegate* unmanaged[Cdecl]<Instance, WGSLLanguageFeatureName, uint>)engine->InstanceHasWGSLLanguageFeature;
        table->InstanceProcessEvents = (delegate* unmanaged[Cdecl]<Instance, void>)engine->InstanceProcessEvents;
        table->InstanceRelease = (delegate* unmanaged[Cdecl]<Instance, void>)engine->InstanceRelease;
        table->InstanceRequestAdapter = (delegate* unmanaged[Cdecl]<Instance, RequestAdapterOptions*, RequestAdapterCallbackInfo, Future>)engine->InstanceRequestAdapter;
        table->InstanceWaitAny = &InstanceWaitAny;
        table->PipelineLayoutAddRef = (delegate* unmanaged[Cdecl]<PipelineLayout, void>)engine->PipelineLayoutAddRef;
        table->PipelineLayoutRelease = (delegate* unmanaged[Cdecl]<PipelineLayout, void>)engine->PipelineLayoutRelease;
        table->PipelineLayoutSetLabel = (delegate* unmanaged[Cdecl]<PipelineLayout, StringView, void>)engine->PipelineLayoutSetLabel;
        table->QuerySetAddRef = (delegate* unmanaged[Cdecl]<QuerySet, void>)engine->QuerySetAddRef;
        table->QuerySetDestroy = (delegate* unmanaged[Cdecl]<QuerySet, void>)engine->QuerySetDestroy;
        table->QuerySetGetCount = (delegate* unmanaged[Cdecl]<QuerySet, uint>)engine->QuerySetGetCount;
        table->QuerySetGetType = (delegate* unmanaged[Cdecl]<QuerySet, QueryType>)engine->QuerySetGetType;
        table->QuerySetRelease = (delegate* unmanaged[Cdecl]<QuerySet, void>)engine->QuerySetRelease;
        table->QuerySetSetLabel = (delegate* unmanaged[Cdecl]<QuerySet, StringView, void>)engine->QuerySetSetLabel;
        table->QueueAddRef = &QueueAddRef;
        table->QueueGetNativeMetalCommandQueue = (delegate* unmanaged[Cdecl]<Queue, void*>)engine->QueueGetNativeMetalCommandQueue;
        table->QueueGetTimestampPeriod = (delegate* unmanaged[Cdecl]<Queue, float>)engine->QueueGetTimestampPeriod;
        table->QueueOnSubmittedWorkDone = (delegate* unmanaged[Cdecl]<Queue, QueueWorkDoneCallbackInfo, Future>)engine->QueueOnSubmittedWorkDone;
        table->QueueRelease = &QueueRelease;
        table->QueueSetLabel = (delegate* unmanaged[Cdecl]<Queue, StringView, void>)engine->QueueSetLabel;
        table->QueueSubmit = &QueueSubmit;
        table->QueueSubmitForIndex = &QueueSubmitForIndex;
        table->QueueWriteBuffer = (delegate* unmanaged[Cdecl]<Queue, Buffer, ulong, void*, nuint, void>)engine->QueueWriteBuffer;
        table->QueueWriteTexture = &QueueWriteTexture;
        table->RenderBundleAddRef = (delegate* unmanaged[Cdecl]<RenderBundle, void>)engine->RenderBundleAddRef;
        table->RenderBundleEncoderAddRef = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, void>)engine->RenderBundleEncoderAddRef;
        table->RenderBundleEncoderDraw = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, uint, uint, uint, uint, void>)engine->RenderBundleEncoderDraw;
        table->RenderBundleEncoderDrawIndexed = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, uint, uint, uint, int, uint, void>)engine->RenderBundleEncoderDrawIndexed;
        table->RenderBundleEncoderDrawIndexedIndirect = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, Buffer, ulong, void>)engine->RenderBundleEncoderDrawIndexedIndirect;
        table->RenderBundleEncoderDrawIndirect = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, Buffer, ulong, void>)engine->RenderBundleEncoderDrawIndirect;
        table->RenderBundleEncoderFinish = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, RenderBundleDescriptor*, RenderBundle>)engine->RenderBundleEncoderFinish;
        table->RenderBundleEncoderInsertDebugMarker = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, StringView, void>)engine->RenderBundleEncoderInsertDebugMarker;
        table->RenderBundleEncoderPopDebugGroup = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, void>)engine->RenderBundleEncoderPopDebugGroup;
        table->RenderBundleEncoderPushDebugGroup = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, StringView, void>)engine->RenderBundleEncoderPushDebugGroup;
        table->RenderBundleEncoderRelease = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, void>)engine->RenderBundleEncoderRelease;
        table->RenderBundleEncoderSetBindGroup = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, uint, BindGroup, nuint, uint*, void>)engine->RenderBundleEncoderSetBindGroup;
        table->RenderBundleEncoderSetImmediates = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, uint, void*, nuint, void>)engine->RenderBundleEncoderSetImmediates;
        table->RenderBundleEncoderSetIndexBuffer = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, Buffer, IndexFormat, ulong, ulong, void>)engine->RenderBundleEncoderSetIndexBuffer;
        table->RenderBundleEncoderSetLabel = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, StringView, void>)engine->RenderBundleEncoderSetLabel;
        table->RenderBundleEncoderSetPipeline = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, RenderPipeline, void>)engine->RenderBundleEncoderSetPipeline;
        table->RenderBundleEncoderSetVertexBuffer = (delegate* unmanaged[Cdecl]<RenderBundleEncoder, uint, Buffer, ulong, ulong, void>)engine->RenderBundleEncoderSetVertexBuffer;
        table->RenderBundleRelease = (delegate* unmanaged[Cdecl]<RenderBundle, void>)engine->RenderBundleRelease;
        table->RenderBundleSetLabel = (delegate* unmanaged[Cdecl]<RenderBundle, StringView, void>)engine->RenderBundleSetLabel;
        table->RenderPassEncoderAddRef = (delegate* unmanaged[Cdecl]<RenderPassEncoder, void>)engine->RenderPassEncoderAddRef;
        table->RenderPassEncoderBeginOcclusionQuery = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, void>)engine->RenderPassEncoderBeginOcclusionQuery;
        table->RenderPassEncoderDraw = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, uint, uint, uint, void>)engine->RenderPassEncoderDraw;
        table->RenderPassEncoderDrawIndexed = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, uint, uint, int, uint, void>)engine->RenderPassEncoderDrawIndexed;
        table->RenderPassEncoderDrawIndexedIndirect = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, void>)engine->RenderPassEncoderDrawIndexedIndirect;
        table->RenderPassEncoderDrawIndirect = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, void>)engine->RenderPassEncoderDrawIndirect;
        table->RenderPassEncoderEnd = (delegate* unmanaged[Cdecl]<RenderPassEncoder, void>)engine->RenderPassEncoderEnd;
        table->RenderPassEncoderEndOcclusionQuery = (delegate* unmanaged[Cdecl]<RenderPassEncoder, void>)engine->RenderPassEncoderEndOcclusionQuery;
        table->RenderPassEncoderExecuteBundles = (delegate* unmanaged[Cdecl]<RenderPassEncoder, nuint, RenderBundle*, void>)engine->RenderPassEncoderExecuteBundles;
        table->RenderPassEncoderInsertDebugMarker = (delegate* unmanaged[Cdecl]<RenderPassEncoder, StringView, void>)engine->RenderPassEncoderInsertDebugMarker;
        table->RenderPassEncoderMultiDrawIndexedIndirect = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, uint, void>)engine->RenderPassEncoderMultiDrawIndexedIndirect;
        table->RenderPassEncoderMultiDrawIndexedIndirectCount = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, Buffer, ulong, uint, void>)engine->RenderPassEncoderMultiDrawIndexedIndirectCount;
        table->RenderPassEncoderMultiDrawIndirect = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, uint, void>)engine->RenderPassEncoderMultiDrawIndirect;
        table->RenderPassEncoderMultiDrawIndirectCount = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, ulong, Buffer, ulong, uint, void>)engine->RenderPassEncoderMultiDrawIndirectCount;
        table->RenderPassEncoderPopDebugGroup = (delegate* unmanaged[Cdecl]<RenderPassEncoder, void>)engine->RenderPassEncoderPopDebugGroup;
        table->RenderPassEncoderPushDebugGroup = (delegate* unmanaged[Cdecl]<RenderPassEncoder, StringView, void>)engine->RenderPassEncoderPushDebugGroup;
        table->RenderPassEncoderRelease = (delegate* unmanaged[Cdecl]<RenderPassEncoder, void>)engine->RenderPassEncoderRelease;
        table->RenderPassEncoderSetBindGroup = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, BindGroup, nuint, uint*, void>)engine->RenderPassEncoderSetBindGroup;
        table->RenderPassEncoderSetBlendConstant = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Color*, void>)engine->RenderPassEncoderSetBlendConstant;
        table->RenderPassEncoderSetImmediates = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, void*, nuint, void>)engine->RenderPassEncoderSetImmediates;
        table->RenderPassEncoderSetIndexBuffer = (delegate* unmanaged[Cdecl]<RenderPassEncoder, Buffer, IndexFormat, ulong, ulong, void>)engine->RenderPassEncoderSetIndexBuffer;
        table->RenderPassEncoderSetLabel = (delegate* unmanaged[Cdecl]<RenderPassEncoder, StringView, void>)engine->RenderPassEncoderSetLabel;
        table->RenderPassEncoderSetPipeline = (delegate* unmanaged[Cdecl]<RenderPassEncoder, RenderPipeline, void>)engine->RenderPassEncoderSetPipeline;
        table->RenderPassEncoderSetScissorRect = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, uint, uint, uint, void>)engine->RenderPassEncoderSetScissorRect;
        table->RenderPassEncoderSetStencilReference = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, void>)engine->RenderPassEncoderSetStencilReference;
        table->RenderPassEncoderSetVertexBuffer = (delegate* unmanaged[Cdecl]<RenderPassEncoder, uint, Buffer, ulong, ulong, void>)engine->RenderPassEncoderSetVertexBuffer;
        table->RenderPassEncoderSetViewport = (delegate* unmanaged[Cdecl]<RenderPassEncoder, float, float, float, float, float, float, void>)engine->RenderPassEncoderSetViewport;
        table->RenderPassEncoderWriteTimestamp = (delegate* unmanaged[Cdecl]<RenderPassEncoder, QuerySet, uint, void>)engine->RenderPassEncoderWriteTimestamp;
        table->RenderPipelineAddRef = (delegate* unmanaged[Cdecl]<RenderPipeline, void>)engine->RenderPipelineAddRef;
        table->RenderPipelineGetBindGroupLayout = (delegate* unmanaged[Cdecl]<RenderPipeline, uint, BindGroupLayout>)engine->RenderPipelineGetBindGroupLayout;
        table->RenderPipelineRelease = (delegate* unmanaged[Cdecl]<RenderPipeline, void>)engine->RenderPipelineRelease;
        table->RenderPipelineSetLabel = (delegate* unmanaged[Cdecl]<RenderPipeline, StringView, void>)engine->RenderPipelineSetLabel;
        table->SamplerAddRef = (delegate* unmanaged[Cdecl]<Sampler, void>)engine->SamplerAddRef;
        table->SamplerRelease = (delegate* unmanaged[Cdecl]<Sampler, void>)engine->SamplerRelease;
        table->SamplerSetLabel = (delegate* unmanaged[Cdecl]<Sampler, StringView, void>)engine->SamplerSetLabel;
        table->SetLogCallback = &SetLogCallback;
        table->SetLogLevel = &SetLogLevel;
        table->ShaderModuleAddRef = (delegate* unmanaged[Cdecl]<ShaderModule, void>)engine->ShaderModuleAddRef;
        table->ShaderModuleGetCompilationInfo = (delegate* unmanaged[Cdecl]<ShaderModule, CompilationInfoCallbackInfo, Future>)engine->ShaderModuleGetCompilationInfo;
        table->ShaderModuleRelease = (delegate* unmanaged[Cdecl]<ShaderModule, void>)engine->ShaderModuleRelease;
        table->ShaderModuleSetLabel = (delegate* unmanaged[Cdecl]<ShaderModule, StringView, void>)engine->ShaderModuleSetLabel;
        table->SupportedFeaturesFreeMembers = &SupportedFeaturesFreeMembers;
        table->SupportedInstanceFeaturesFreeMembers = (delegate* unmanaged[Cdecl]<SupportedInstanceFeatures, void>)engine->SupportedInstanceFeaturesFreeMembers;
        table->SupportedWGSLLanguageFeaturesFreeMembers = (delegate* unmanaged[Cdecl]<SupportedWGSLLanguageFeatures, void>)engine->SupportedWGSLLanguageFeaturesFreeMembers;
        table->SurfaceAddRef = &SurfaceAddRef;
        table->SurfaceCapabilitiesFreeMembers = (delegate* unmanaged[Cdecl]<SurfaceCapabilities, void>)engine->SurfaceCapabilitiesFreeMembers;
        table->SurfaceConfigure = &SurfaceConfigure;
        table->SurfaceGetCapabilities = (delegate* unmanaged[Cdecl]<Surface, Adapter, SurfaceCapabilities*, Status>)engine->SurfaceGetCapabilities;
        table->SurfaceGetCurrentTexture = &SurfaceGetCurrentTexture;
        table->SurfacePresent = &SurfacePresent;
        table->SurfaceRelease = &SurfaceRelease;
        table->SurfaceSetLabel = (delegate* unmanaged[Cdecl]<Surface, StringView, void>)engine->SurfaceSetLabel;
        table->SurfaceUnconfigure = &SurfaceUnconfigure;
        table->TextureAddRef = &TextureAddRef;
        table->TextureCreateView = (delegate* unmanaged[Cdecl]<Texture, TextureViewDescriptor*, TextureView>)engine->TextureCreateView;
        table->TextureDestroy = &TextureDestroy;
        table->TextureGetDepthOrArrayLayers = (delegate* unmanaged[Cdecl]<Texture, uint>)engine->TextureGetDepthOrArrayLayers;
        table->TextureGetDimension = (delegate* unmanaged[Cdecl]<Texture, TextureDimension>)engine->TextureGetDimension;
        table->TextureGetFormat = (delegate* unmanaged[Cdecl]<Texture, TextureFormat>)engine->TextureGetFormat;
        table->TextureGetHeight = (delegate* unmanaged[Cdecl]<Texture, uint>)engine->TextureGetHeight;
        table->TextureGetMipLevelCount = (delegate* unmanaged[Cdecl]<Texture, uint>)engine->TextureGetMipLevelCount;
        table->TextureGetNativeMetalTexture = (delegate* unmanaged[Cdecl]<Texture, void*>)engine->TextureGetNativeMetalTexture;
        table->TextureGetSampleCount = (delegate* unmanaged[Cdecl]<Texture, uint>)engine->TextureGetSampleCount;
        table->TextureGetTextureBindingViewDimension = (delegate* unmanaged[Cdecl]<Texture, TextureViewDimension>)engine->TextureGetTextureBindingViewDimension;
        table->TextureGetUsage = &TextureGetUsage;
        table->TextureGetWidth = (delegate* unmanaged[Cdecl]<Texture, uint>)engine->TextureGetWidth;
        table->TextureRelease = &TextureRelease;
        table->TextureSetLabel = (delegate* unmanaged[Cdecl]<Texture, StringView, void>)engine->TextureSetLabel;
        table->TextureViewAddRef = (delegate* unmanaged[Cdecl]<TextureView, void>)engine->TextureViewAddRef;
        table->TextureViewRelease = (delegate* unmanaged[Cdecl]<TextureView, void>)engine->TextureViewRelease;
        table->TextureViewSetLabel = (delegate* unmanaged[Cdecl]<TextureView, StringView, void>)engine->TextureViewSetLabel;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features)
    {
        try
        {
            Gpu.AdapterGetFeatures(adapter, features);
        }
        catch (Exception exception)
        {
            Report("wgpuAdapterGetFeatures", exception);
            AdapterGetFeaturesFailed(adapter, features);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Status AdapterGetLimits(Adapter adapter, Limits* limits)
    {
        try
        {
            return Gpu.AdapterGetLimits(adapter, limits);
        }
        catch (Exception exception)
        {
            Report("wgpuAdapterGetLimits", exception);
            return Status.Error;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint AdapterHasFeature(Adapter adapter, FeatureName feature)
    {
        try
        {
            return Gpu.AdapterHasFeature(adapter, feature);
        }
        catch (Exception exception)
        {
            Report("wgpuAdapterHasFeature", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo)
    {
        try
        {
            return Gpu.AdapterRequestDevice(adapter, descriptor, callbackInfo);
        }
        catch (Exception exception)
        {
            Report("wgpuAdapterRequestDevice", exception);
            AdapterRequestDeviceFailed(adapter, descriptor, callbackInfo);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result)
    {
        try
        {
            return Gpu.CodebrixDevicePoll(device, wait, timeoutNs, submissionIndex, result);
        }
        catch (Exception exception)
        {
            Report("wgpuCodebrixDevicePoll", exception);
            CodebrixDevicePollFailed(device, wait, timeoutNs, submissionIndex, result);
            return Status.Error;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint CodebrixGetApiVersion()
    {
        try
        {
            return Gpu.CodebrixGetApiVersion();
        }
        catch (Exception exception)
        {
            Report("wgpuCodebrixGetApiVersion", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void CodebrixGetBuildInfo(CodebrixBuildInfo* info)
    {
        try
        {
            Gpu.CodebrixGetBuildInfo(info);
        }
        catch (Exception exception)
        {
            Report("wgpuCodebrixGetBuildInfo", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static CodebrixProcStatus CodebrixGetProcStatus(uint ordinal)
    {
        try
        {
            return Gpu.CodebrixGetProcStatus(ordinal);
        }
        catch (Exception exception)
        {
            Report("wgpuCodebrixGetProcStatus", exception);
            return CodebrixProcStatus.Unknown;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Instance CreateInstance(InstanceDescriptor* descriptor)
    {
        try
        {
            return Gpu.CreateInstance(descriptor);
        }
        catch (Exception exception)
        {
            Report("wgpuCreateInstance", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DeviceAddRef(Device device)
    {
        try
        {
            Gpu.DeviceAddRef(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceAddRef", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor)
    {
        try
        {
            return Gpu.DeviceCreateBuffer(device, descriptor);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceCreateBuffer", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor)
    {
        try
        {
            return Gpu.DeviceCreateShaderModule(device, descriptor);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceCreateShaderModule", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor)
    {
        try
        {
            return Gpu.DeviceCreateShaderModuleSpirV(device, descriptor);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceCreateShaderModuleSpirV", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks)
    {
        try
        {
            return Gpu.DeviceCreateShaderModuleTrusted(device, descriptor, runtimeChecks);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceCreateShaderModuleTrusted", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor)
    {
        try
        {
            return Gpu.DeviceCreateTexture(device, descriptor);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceCreateTexture", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DeviceDestroy(Device device)
    {
        try
        {
            Gpu.DeviceDestroy(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceDestroy", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DeviceGetFeatures(Device device, SupportedFeatures* features)
    {
        try
        {
            Gpu.DeviceGetFeatures(device, features);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceGetFeatures", exception);
            DeviceGetFeaturesFailed(device, features);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Status DeviceGetLimits(Device device, Limits* limits)
    {
        try
        {
            return Gpu.DeviceGetLimits(device, limits);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceGetLimits", exception);
            return Status.Error;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Future DeviceGetLostFuture(Device device)
    {
        try
        {
            return Gpu.DeviceGetLostFuture(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceGetLostFuture", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Queue DeviceGetQueue(Device device)
    {
        try
        {
            return Gpu.DeviceGetQueue(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceGetQueue", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint DeviceHasFeature(Device device, FeatureName feature)
    {
        try
        {
            return Gpu.DeviceHasFeature(device, feature);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceHasFeature", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint DevicePoll(Device device, uint wait, ulong* submissionIndex)
    {
        try
        {
            return Gpu.DevicePoll(device, wait, submissionIndex);
        }
        catch (Exception exception)
        {
            Report("wgpuDevicePoll", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DeviceRelease(Device device)
    {
        try
        {
            Gpu.DeviceRelease(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceRelease", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint DeviceStartGraphicsDebuggerCapture(Device device)
    {
        try
        {
            return Gpu.DeviceStartGraphicsDebuggerCapture(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceStartGraphicsDebuggerCapture", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DeviceStopGraphicsDebuggerCapture(Device device)
    {
        try
        {
            Gpu.DeviceStopGraphicsDebuggerCapture(device);
        }
        catch (Exception exception)
        {
            Report("wgpuDeviceStopGraphicsDebuggerCapture", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void ExternalTextureAddRef(ExternalTexture externalTexture)
    {
        try
        {
            Gpu.ExternalTextureAddRef(externalTexture);
        }
        catch (Exception exception)
        {
            Report("wgpuExternalTextureAddRef", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void ExternalTextureRelease(ExternalTexture externalTexture)
    {
        try
        {
            Gpu.ExternalTextureRelease(externalTexture);
        }
        catch (Exception exception)
        {
            Report("wgpuExternalTextureRelease", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label)
    {
        try
        {
            Gpu.ExternalTextureSetLabel(externalTexture, label);
        }
        catch (Exception exception)
        {
            Report("wgpuExternalTextureSetLabel", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void GetInstanceFeatures(SupportedInstanceFeatures* features)
    {
        try
        {
            Gpu.GetInstanceFeatures(features);
        }
        catch (Exception exception)
        {
            Report("wgpuGetInstanceFeatures", exception);
            GetInstanceFeaturesFailed(features);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName)
    {
        try
        {
            return Gpu.GetProcAddress(procName);
        }
        catch (Exception exception)
        {
            Report("wgpuGetProcAddress", exception);
            return null;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint HasInstanceFeature(InstanceFeatureName feature)
    {
        try
        {
            return Gpu.HasInstanceFeature(feature);
        }
        catch (Exception exception)
        {
            Report("wgpuHasInstanceFeature", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS)
    {
        try
        {
            return Gpu.InstanceWaitAny(instance, futureCount, futures, timeoutNS);
        }
        catch (Exception exception)
        {
            Report("wgpuInstanceWaitAny", exception);
            return WaitStatus.Error;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void QueueAddRef(Queue queue)
    {
        try
        {
            Gpu.QueueAddRef(queue);
        }
        catch (Exception exception)
        {
            Report("wgpuQueueAddRef", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void QueueRelease(Queue queue)
    {
        try
        {
            Gpu.QueueRelease(queue);
        }
        catch (Exception exception)
        {
            Report("wgpuQueueRelease", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands)
    {
        try
        {
            Gpu.QueueSubmit(queue, commandCount, commands);
        }
        catch (Exception exception)
        {
            Report("wgpuQueueSubmit", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands)
    {
        try
        {
            return Gpu.QueueSubmitForIndex(queue, commandCount, commands);
        }
        catch (Exception exception)
        {
            Report("wgpuQueueSubmitForIndex", exception);
            return default;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize)
    {
        try
        {
            Gpu.QueueWriteTexture(queue, destination, data, dataSize, dataLayout, writeSize);
        }
        catch (Exception exception)
        {
            Report("wgpuQueueWriteTexture", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata)
    {
        try
        {
            Gpu.SetLogCallback(callback, userdata);
        }
        catch (Exception exception)
        {
            Report("wgpuSetLogCallback", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetLogLevel(LogLevel level)
    {
        try
        {
            Gpu.SetLogLevel(level);
        }
        catch (Exception exception)
        {
            Report("wgpuSetLogLevel", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures)
    {
        try
        {
            Gpu.SupportedFeaturesFreeMembers(supportedFeatures);
        }
        catch (Exception exception)
        {
            Report("wgpuSupportedFeaturesFreeMembers", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SurfaceAddRef(Surface surface)
    {
        try
        {
            Gpu.SurfaceAddRef(surface);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfaceAddRef", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SurfaceConfigure(Surface surface, SurfaceConfiguration* config)
    {
        try
        {
            Gpu.SurfaceConfigure(surface, config);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfaceConfigure", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture)
    {
        try
        {
            Gpu.SurfaceGetCurrentTexture(surface, surfaceTexture);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfaceGetCurrentTexture", exception);
            SurfaceGetCurrentTextureFailed(surface, surfaceTexture);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static Status SurfacePresent(Surface surface)
    {
        try
        {
            return Gpu.SurfacePresent(surface);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfacePresent", exception);
            return Status.Error;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SurfaceRelease(Surface surface)
    {
        try
        {
            Gpu.SurfaceRelease(surface);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfaceRelease", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SurfaceUnconfigure(Surface surface)
    {
        try
        {
            Gpu.SurfaceUnconfigure(surface);
        }
        catch (Exception exception)
        {
            Report("wgpuSurfaceUnconfigure", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void TextureAddRef(Texture texture)
    {
        try
        {
            Gpu.TextureAddRef(texture);
        }
        catch (Exception exception)
        {
            Report("wgpuTextureAddRef", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void TextureDestroy(Texture texture)
    {
        try
        {
            Gpu.TextureDestroy(texture);
        }
        catch (Exception exception)
        {
            Report("wgpuTextureDestroy", exception);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static TextureUsage TextureGetUsage(Texture texture)
    {
        try
        {
            return Gpu.TextureGetUsage(texture);
        }
        catch (Exception exception)
        {
            Report("wgpuTextureGetUsage", exception);
            return TextureUsage.None;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void TextureRelease(Texture texture)
    {
        try
        {
            Gpu.TextureRelease(texture);
        }
        catch (Exception exception)
        {
            Report("wgpuTextureRelease", exception);
        }
    }
}
