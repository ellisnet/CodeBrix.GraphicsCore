/**
 * @file wgpu.h
 *
 * The wgpu-native extension API (the `wgpu.h` of the wgpu-native project) as the CodeBrixSkia library keeps it on
 * Dawn: the types, values and functions the CodeBrix.GraphicsCore.WebGpu.Native binding was generated from, minus
 * the features Dawn lacks (GLSL shader source, pipeline-statistics queries, the hub report, polygon modes,
 * conservative rasterization, binding arrays, clear-texture). Values, names and layouts are those of wgpu-native,
 * so code written against wgpu-native's header compiles and keeps its ABI.
 *
 * Two functions differ in NAME only: wgpu-native's four-argument wgpuRenderPassEncoderMultiDrawIndirect /
 * wgpuRenderPassEncoderMultiDrawIndexedIndirect are exported as wgpuCodebrixRenderPassEncoderMultiDrawIndirect /
 * wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect, because Dawn's webgpu.h uses the plain names for its
 * six-argument functions (with a draw-count buffer), which this library exports as well.
 *
 * Include it after Dawn's webgpu.h.
 */

#ifndef CODEBRIX_WGPU_EXTENSIONS_H_
#define CODEBRIX_WGPU_EXTENSIONS_H_

#include <webgpu/webgpu.h>

typedef uint64_t WGPUSubmissionIndex;

typedef enum WGPUNativeSType {
    WGPUSType_DeviceExtras = 0x00030001,
    WGPUSType_NativeLimits = 0x00030002,
    WGPUSType_InstanceExtras = 0x00030004,
    WGPUSType_SurfaceConfigurationExtras = 0x00030008,
    WGPUSType_SurfaceSourceSwapChainPanel = 0x00030009,
    WGPUSType_SamplerDescriptorExtras = 0x0003000B,
    WGPUNativeSType_Force32 = 0x7FFFFFFF
} WGPUNativeSType;

typedef enum WGPUNativeSurfaceGetCurrentTextureStatus {
    WGPUSurfaceGetCurrentTextureStatus_Occluded = 0x00030001,
    WGPUNativeSurfaceGetCurrentTextureStatus_Force32 = 0x7FFFFFFF
} WGPUNativeSurfaceGetCurrentTextureStatus;

typedef enum WGPUNativeFeature {
    WGPUNativeFeature_Immediates = 0x00030001,
    WGPUNativeFeature_TextureAdapterSpecificFormatFeatures = 0x00030002,
    WGPUNativeFeature_MultiDrawIndirectCount = 0x00030004,
    WGPUNativeFeature_VertexWritableStorage = 0x00030005,
    WGPUNativeFeature_TextureFormat16bitNorm = 0x0003000B,
    WGPUNativeFeature_TextureCompressionAstcHdr = 0x0003000C,
    WGPUNativeFeature_MappablePrimaryBuffers = 0x0003000E,
    WGPUNativeFeature_AddressModeClampToZero = 0x00030011,
    WGPUNativeFeature_AddressModeClampToBorder = 0x00030012,
    WGPUNativeFeature_Multiview = 0x00030018,
    WGPUNativeFeature_VertexAttribute64bit = 0x00030019,
    WGPUNativeFeature_TextureFormatNv12 = 0x0003001A,
    WGPUNativeFeature_ShaderI16 = 0x0003001E,
    WGPUNativeFeature_ShaderEarlyDepthTest = 0x00030020,
    WGPUNativeFeature_Subgroup = 0x00030021,
    WGPUNativeFeature_SubgroupVertex = 0x00030022,
    WGPUNativeFeature_SubgroupBarrier = 0x00030023,
    WGPUNativeFeature_TimestampQueryInsideEncoders = 0x00030024,
    WGPUNativeFeature_TimestampQueryInsidePasses = 0x00030025,
    WGPUNativeFeature_ShaderInt64 = 0x00030026,
    WGPUNativeFeature_ShaderFloat32Atomic = 0x00030027,
    WGPUNativeFeature_TextureAtomic = 0x00030028,
    WGPUNativeFeature_TextureFormatP010 = 0x00030029,
    WGPUNativeFeature_ShaderInt64AtomicMinMax = 0x0003002C,
    WGPUNativeFeature_ShaderInt64AtomicAllOps = 0x0003002D,
    WGPUNativeFeature_TextureInt64Atomic = 0x00030030,
    WGPUNativeFeature_ShaderBarycentrics = 0x00030037,
    WGPUNativeFeature_SelectiveMultiview = 0x00030038,
    WGPUNativeFeature_MultisampleArray = 0x0003003A,
    WGPUNativeFeature_ShaderPerVertex = 0x0003003C,
    WGPUNativeFeature_ShaderDrawIndex = 0x0003003D,
    WGPUNativeFeature_MemoryDecorationCoherent = 0x0003003F,
    WGPUNativeFeature_MemoryDecorationVolatile = 0x00030040,
    WGPUNativeFeature_Force32 = 0x7FFFFFFF
} WGPUNativeFeature;

typedef enum WGPUNativeTextureFormat {
    WGPUNativeTextureFormat_NV12 = 0x00030007,
    WGPUNativeTextureFormat_P010 = 0x00030008,
    WGPUNativeTextureFormat_Force32 = 0x7FFFFFFF
} WGPUNativeTextureFormat;

typedef enum WGPULogLevel {
    WGPULogLevel_Off = 0x00000000,
    WGPULogLevel_Error = 0x00000001,
    WGPULogLevel_Warn = 0x00000002,
    WGPULogLevel_Info = 0x00000003,
    WGPULogLevel_Debug = 0x00000004,
    WGPULogLevel_Trace = 0x00000005,
    WGPULogLevel_Force32 = 0x7FFFFFFF
} WGPULogLevel;

typedef enum WGPUDx12Compiler {
    WGPUDx12Compiler_Undefined = 0x00000000,
    WGPUDx12Compiler_Fxc = 0x00000001,
    WGPUDx12Compiler_Dxc = 0x00000002,
    WGPUDx12Compiler_Force32 = 0x7FFFFFFF
} WGPUDx12Compiler;

typedef enum WGPUGles3MinorVersion {
    WGPUGles3MinorVersion_Automatic = 0x00000000,
    WGPUGles3MinorVersion_Version0 = 0x00000001,
    WGPUGles3MinorVersion_Version1 = 0x00000002,
    WGPUGles3MinorVersion_Version2 = 0x00000003,
    WGPUGles3MinorVersion_Force32 = 0x7FFFFFFF
} WGPUGles3MinorVersion;

typedef enum WGPUDxcMaxShaderModel {
    WGPUDxcMaxShaderModel_V6_0 = 0x00000000,
    WGPUDxcMaxShaderModel_V6_1 = 0x00000001,
    WGPUDxcMaxShaderModel_V6_2 = 0x00000002,
    WGPUDxcMaxShaderModel_V6_3 = 0x00000003,
    WGPUDxcMaxShaderModel_V6_4 = 0x00000004,
    WGPUDxcMaxShaderModel_V6_5 = 0x00000005,
    WGPUDxcMaxShaderModel_V6_6 = 0x00000006,
    WGPUDxcMaxShaderModel_V6_7 = 0x00000007,
    WGPUDxcMaxShaderModel_Force32 = 0x7FFFFFFF
} WGPUDxcMaxShaderModel;

typedef enum WGPUGLFenceBehaviour {
    WGPUGLFenceBehaviour_Normal = 0x00000000,
    WGPUGLFenceBehaviour_AutoFinish = 0x00000001,
    WGPUGLFenceBehaviour_Force32 = 0x7FFFFFFF
} WGPUGLFenceBehaviour;

typedef enum WGPUDx12SwapchainKind {
    WGPUDx12SwapchainKind_Undefined = 0x00000000,
    WGPUDx12SwapchainKind_DxgiFromHwnd = 0x00000001,
    WGPUDx12SwapchainKind_DxgiFromVisual = 0x00000002,
    WGPUDx12SwapchainKind_Force32 = 0x7FFFFFFF
} WGPUDx12SwapchainKind;

typedef enum WGPUNativeDisplayHandleType {
    WGPUNativeDisplayHandleType_None = 0x00000000,
    WGPUNativeDisplayHandleType_Xlib = 0x00000001,
    WGPUNativeDisplayHandleType_Xcb = 0x00000002,
    WGPUNativeDisplayHandleType_Wayland = 0x00000003,
    WGPUNativeDisplayHandleType_Force32 = 0x7FFFFFFF
} WGPUNativeDisplayHandleType;

typedef enum WGPUNativeAddressMode {
    WGPUAddressMode_ClampToBorder = 0x00000004,
    WGPUNativeAddressMode_Force32 = 0x7FFFFFFF
} WGPUNativeAddressMode;

typedef enum WGPUSamplerBorderColor {
    WGPUSamplerBorderColor_Undefined = 0x00000000,
    WGPUSamplerBorderColor_TransparentBlack = 0x00000001,
    WGPUSamplerBorderColor_OpaqueBlack = 0x00000002,
    WGPUSamplerBorderColor_OpaqueWhite = 0x00000003,
    WGPUSamplerBorderColor_Zero = 0x00000004,
    WGPUSamplerBorderColor_Force32 = 0x7FFFFFFF
} WGPUSamplerBorderColor;

typedef WGPUFlags WGPUInstanceBackend;
static const WGPUInstanceBackend WGPUInstanceBackend_All = 0x00000000;
static const WGPUInstanceBackend WGPUInstanceBackend_Vulkan = 1 << 0;
static const WGPUInstanceBackend WGPUInstanceBackend_GL = 1 << 1;
static const WGPUInstanceBackend WGPUInstanceBackend_Metal = 1 << 2;
static const WGPUInstanceBackend WGPUInstanceBackend_DX12 = 1 << 3;
static const WGPUInstanceBackend WGPUInstanceBackend_BrowserWebGPU = 1 << 5;
static const WGPUInstanceBackend WGPUInstanceBackend_Primary = (1 << 0) | (1 << 2) | (1 << 3) | (1 << 5);
static const WGPUInstanceBackend WGPUInstanceBackend_Secondary = (1 << 1);

typedef WGPUFlags WGPUInstanceFlag;
static const WGPUInstanceFlag WGPUInstanceFlag_Empty = 0x00000000;
static const WGPUInstanceFlag WGPUInstanceFlag_Debug = 1 << 0;
static const WGPUInstanceFlag WGPUInstanceFlag_Validation = 1 << 1;
static const WGPUInstanceFlag WGPUInstanceFlag_DiscardHalLabels = 1 << 2;
static const WGPUInstanceFlag WGPUInstanceFlag_AllowUnderlyingNoncompliantAdapter = 1 << 3;
static const WGPUInstanceFlag WGPUInstanceFlag_GPUBasedValidation = 1 << 4;
static const WGPUInstanceFlag WGPUInstanceFlag_ValidationIndirectCall = 1 << 5;
static const WGPUInstanceFlag WGPUInstanceFlag_AutomaticTimestampNormalization = 1 << 6;
static const WGPUInstanceFlag WGPUInstanceFlag_Default = 1 << 24;
static const WGPUInstanceFlag WGPUInstanceFlag_Debugging = 1 << 25;
static const WGPUInstanceFlag WGPUInstanceFlag_AdvancedDebugging = 1 << 26;
static const WGPUInstanceFlag WGPUInstanceFlag_WithEnv = 1 << 27;

typedef WGPUFlags WGPUShaderRuntimeChecks;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_None = 0x00000000;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_BoundsChecks = 1 << 0;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_ForceLoopBounding = 1 << 1;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_RayQueryInitializationTracking = 1 << 2;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_TaskShaderDispatchTracking = 1 << 3;
static const WGPUShaderRuntimeChecks WGPUShaderRuntimeChecks_MeshShaderPrimitiveIndicesClamp = 1 << 4;

typedef struct WGPUXlibDisplayHandle {
    void * display;
    int screen;
} WGPUXlibDisplayHandle;

typedef struct WGPUXcbDisplayHandle {
    void * connection;
    int screen;
} WGPUXcbDisplayHandle;

typedef struct WGPUWaylandDisplayHandle {
    void * display;
} WGPUWaylandDisplayHandle;

typedef struct WGPUNativeDisplayHandle {
    WGPUNativeDisplayHandleType type;
    union {
        WGPUXlibDisplayHandle xlib;
        WGPUXcbDisplayHandle xcb;
        WGPUWaylandDisplayHandle wayland;
    } data;
} WGPUNativeDisplayHandle;

typedef struct WGPUInstanceExtras {
    WGPUChainedStruct chain;
    WGPUInstanceBackend backends;
    WGPUInstanceFlag flags;
    WGPUDx12Compiler dx12ShaderCompiler;
    WGPUGles3MinorVersion gles3MinorVersion;
    WGPUGLFenceBehaviour glFenceBehaviour;
    WGPUStringView dxcPath;
    WGPUDxcMaxShaderModel dxcMaxShaderModel;
    WGPUDx12SwapchainKind dx12PresentationSystem;
    const uint8_t * budgetForDeviceCreation;
    const uint8_t * budgetForDeviceLoss;
    WGPUNativeDisplayHandle displayHandle;
} WGPUInstanceExtras;

typedef struct WGPUDeviceExtras {
    WGPUChainedStruct chain;
    WGPUStringView tracePath;
} WGPUDeviceExtras;

typedef struct WGPUNativeLimits {
    /** This struct chain is used as mutable in some places and immutable in others. */
    WGPUChainedStruct chain;
    uint32_t maxNonSamplerBindings;
    uint32_t maxBindingArrayElementsPerShaderStage;
    uint32_t maxBindingArraySamplerElementsPerShaderStage;
    uint32_t maxMultiviewViewCount;
} WGPUNativeLimits;

typedef struct WGPUShaderModuleDescriptorSpirV {
    WGPUStringView label;
    uint32_t sourceSize;
    uint32_t const * source;
} WGPUShaderModuleDescriptorSpirV;

typedef struct WGPUInstanceEnumerateAdapterOptions {
    WGPUChainedStruct const * nextInChain;
    WGPUInstanceBackend backends;
} WGPUInstanceEnumerateAdapterOptions;

typedef struct WGPUSurfaceConfigurationExtras {
    WGPUChainedStruct chain;
    uint32_t desiredMaximumFrameLatency;
} WGPUSurfaceConfigurationExtras;

typedef struct WGPUSurfaceSourceSwapChainPanel {
    WGPUChainedStruct chain;
    void * panelNative;
} WGPUSurfaceSourceSwapChainPanel;

typedef struct WGPUSamplerDescriptorExtras {
    WGPUChainedStruct chain;
    WGPUSamplerBorderColor samplerBorderColor;
} WGPUSamplerDescriptorExtras;

typedef void (*WGPULogCallback)(WGPULogLevel level, WGPUStringView message, void * userdata);

#ifdef __cplusplus
extern "C" {
#endif

WGPU_EXPORT size_t wgpuInstanceEnumerateAdapters(WGPUInstance instance, WGPU_NULLABLE WGPUInstanceEnumerateAdapterOptions const * options, WGPUAdapter * adapters);
WGPU_EXPORT WGPUSubmissionIndex wgpuQueueSubmitForIndex(WGPUQueue queue, size_t commandCount, WGPUCommandBuffer const * commands);
WGPU_EXPORT float wgpuQueueGetTimestampPeriod(WGPUQueue queue);
WGPU_EXPORT WGPUBool wgpuDevicePoll(WGPUDevice device, WGPUBool wait, WGPU_NULLABLE WGPUSubmissionIndex const * submissionIndex);
/** CodeBrixSkia accepts no SPIR-V: the module is in error, and the device gets a validation error that says so. Give wgpuDeviceCreateShaderModule WGSL. */
WGPU_EXPORT WGPUShaderModule wgpuDeviceCreateShaderModuleSpirV(WGPUDevice device, WGPUShaderModuleDescriptorSpirV const * descriptor);
WGPU_EXPORT void wgpuSetLogCallback(WGPULogCallback callback, void * userdata);
WGPU_EXPORT void wgpuSetLogLevel(WGPULogLevel level);
WGPU_EXPORT uint32_t wgpuGetVersion(void);
WGPU_EXPORT void * wgpuDeviceGetNativeMetalDevice(WGPUDevice device);
WGPU_EXPORT void * wgpuQueueGetNativeMetalCommandQueue(WGPUQueue queue);
WGPU_EXPORT void * wgpuTextureGetNativeMetalTexture(WGPUTexture texture);
WGPU_EXPORT void wgpuCodebrixRenderPassEncoderMultiDrawIndirect(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count);
WGPU_EXPORT void wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count);
WGPU_EXPORT void wgpuRenderPassEncoderMultiDrawIndirectCount(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount);
WGPU_EXPORT void wgpuRenderPassEncoderMultiDrawIndexedIndirectCount(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount);
WGPU_EXPORT WGPUBool wgpuDeviceStartGraphicsDebuggerCapture(WGPUDevice device);
WGPU_EXPORT void wgpuDeviceStopGraphicsDebuggerCapture(WGPUDevice device);
WGPU_EXPORT WGPUShaderModule wgpuDeviceCreateShaderModuleTrusted(WGPUDevice device, WGPUShaderModuleDescriptor const * descriptor, WGPUShaderRuntimeChecks runtimeChecks);

/* wgpuComputePassEncoderWriteTimestamp and wgpuRenderPassEncoderWriteTimestamp are declared by Dawn's webgpu.h
   with the same signature as in wgpu-native's header. */

#ifdef __cplusplus
} // extern "C"
#endif

#endif // CODEBRIX_WGPU_EXTENSIONS_H_
