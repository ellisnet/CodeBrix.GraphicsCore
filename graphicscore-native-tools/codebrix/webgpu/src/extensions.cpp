// The wgpu.h and codebrix_wgpu.h extensions on Dawn, and wgpuGetProcAddress.

#include <algorithm>
#include <atomic>
#include <chrono>
#include <cstdio>
#include <cstring>
#include <mutex>
#include <string_view>
#include <thread>
#include <unordered_map>
#include <vector>

#include "codebrix_wgpu_procs.h"
#include "layer.h"

// What the library was built from; the native build passes the real values (webgpu_layer.gni).
#ifndef CODEBRIX_DAWN_COMMIT
#define CODEBRIX_DAWN_COMMIT "72aee74975dac127091ec430b3403af941b2d084"
#endif
#ifndef CODEBRIX_SKIA_COMMIT
#define CODEBRIX_SKIA_COMMIT "b2cfee470d3dd16c94fdc84e68184795aead852e"
#endif
#ifndef CODEBRIX_SKIA_MILESTONE
#define CODEBRIX_SKIA_MILESTONE 159
#endif
#ifndef CODEBRIX_WEBGPU_BACKENDS
#define CODEBRIX_WEBGPU_BACKENDS "vulkan"
#endif
#ifndef CODEBRIX_PATCHES
#define CODEBRIX_PATCHES ""
#endif
#define CODEBRIX_STRINGIFY_(x) #x
#define CODEBRIX_STRINGIFY(x) CODEBRIX_STRINGIFY_(x)

namespace codebrix::webgpu {

// ---------------------------------------------------------------------------------------------- submissions

namespace {

struct QueueState {
    std::atomic<uint64_t> submitted{0};
    std::atomic<uint64_t> completed{0};
    // The highest index that marks application work (wgpuQueueSubmitForIndex). The markers a waiting poll adds on
    // its own are NOT work: with several threads polling, counting them made a finished queue look busy.
    std::atomic<uint64_t> lastWork{0};
};

// The state of each queue, by its address. A state is made when its queue is first used here, and never freed: a
// callback of a finished submission may still arrive after the queue is released. That keeps a few bytes for each
// device that was polled or submitted to by index, however many are made one after the other; the map itself has at most
// one entry for each address.
struct QueueStates {
    std::mutex mutex;
    std::unordered_map<WGPUQueue, QueueState*> states;
};

QueueStates& Queues() {
    static QueueStates queues;
    return queues;
}

QueueState* StateOf(WGPUQueue queue) {
    QueueStates& queues = Queues();
    std::lock_guard<std::mutex> lock(queues.mutex);
    QueueState*& state = queues.states[queue];
    if (state == nullptr) {
        state = new QueueState();
    }
    return state;
}

void OnWorkDone(WGPUQueueWorkDoneStatus, WGPUStringView, void* userdata1, void* userdata2) {
    QueueState* state = static_cast<QueueState*>(userdata1);
    uint64_t index = static_cast<uint64_t>(reinterpret_cast<uintptr_t>(userdata2));
    uint64_t current = state->completed.load();
    while (current < index && !state->completed.compare_exchange_weak(current, index)) {
    }
}

// Gives the work submitted so far an index: the index completes when all of it has. `work` is true for a submission
// of the application's, false for a marker a waiting poll adds for itself.
uint64_t AddMarker(WGPUQueue queue, QueueState* state, bool work) {
    uint64_t index = state->submitted.fetch_add(1) + 1;
    if (work) {
        uint64_t current = state->lastWork.load();
        while (current < index && !state->lastWork.compare_exchange_weak(current, index)) {
        }
    }
    WGPUQueueWorkDoneCallbackInfo info = WGPU_QUEUE_WORK_DONE_CALLBACK_INFO_INIT;
    info.mode = WGPUCallbackMode_AllowSpontaneous;
    info.callback = OnWorkDone;
    info.userdata1 = state;
    info.userdata2 = reinterpret_cast<void*>(static_cast<uintptr_t>(index));
    Procs().queueOnSubmittedWorkDone(queue, info);
    return index;
}

}  // namespace

void ForgetQueueState(WGPUDevice device) {
    WGPUQueue queue = Procs().deviceGetQueue(device);
    {
        QueueStates& queues = Queues();
        std::lock_guard<std::mutex> lock(queues.mutex);
        queues.states.erase(queue);
    }
    Procs().queueRelease(queue);
}

uint64_t SubmitForIndex(WGPUQueue queue, size_t commandCount, const WGPUCommandBuffer* commands) {
    Procs().queueSubmit(queue, commandCount, commands);
    return AddMarker(queue, StateOf(queue), true);
}

WGPUCodebrixPollResult PollDevice(WGPUDevice device, bool wait, uint64_t timeoutNs, const uint64_t* submissionIndex) {
    if (device == nullptr) {
        return WGPUCodebrixPollResult_Error;
    }
    WGPUQueue queue = Procs().deviceGetQueue(device);
    QueueState* state = StateOf(queue);
    WGPUAdapter adapter = Procs().deviceGetAdapter(device);
    WGPUInstance instance = adapter != nullptr ? Procs().adapterGetInstance(adapter) : nullptr;

    WGPUCodebrixPollResult result = WGPUCodebrixPollResult_Error;
    uint64_t target = 0;
    bool valid = true;
    if (wait && submissionIndex != nullptr) {
        if (*submissionIndex == 0 || *submissionIndex > state->submitted.load()) {
            result = WGPUCodebrixPollResult_InvalidSubmissionIndex;
            valid = false;
        }
        target = *submissionIndex;
    } else if (wait) {
        target = AddMarker(queue, state, false);
    }

    if (valid) {
        auto start = std::chrono::steady_clock::now();
        auto pause = std::chrono::microseconds(20);
        for (;;) {
            dawn::native::DeviceTick(device);
            if (instance != nullptr) {
                Procs().instanceProcessEvents(instance);
            }
            if (dawn::native::IsDeviceLost(device)) {
                result = WGPUCodebrixPollResult_DeviceLost;
                break;
            }
            uint64_t completed = state->completed.load();
            bool empty = completed >= state->lastWork.load();
            if (!wait) {
                result = empty ? WGPUCodebrixPollResult_QueueEmpty : WGPUCodebrixPollResult_Poll;
                break;
            }
            if (completed >= target) {
                result = empty ? WGPUCodebrixPollResult_QueueEmpty : WGPUCodebrixPollResult_WaitSucceeded;
                break;
            }
            if (timeoutNs != 0 &&
                static_cast<uint64_t>(std::chrono::duration_cast<std::chrono::nanoseconds>(std::chrono::steady_clock::now() - start).count()) >= timeoutNs) {
                result = WGPUCodebrixPollResult_Timeout;
                break;
            }
            std::this_thread::sleep_for(pause);
            pause = std::min(pause * 2, std::chrono::microseconds(1000));
        }
    }

    if (instance != nullptr) {
        Procs().instanceRelease(instance);
    }
    if (adapter != nullptr) {
        Procs().adapterRelease(adapter);
    }
    Procs().queueRelease(queue);
    return result;
}

// ---------------------------------------------------------------------------------------------- downlevel

namespace {

constexpr WGPUCodebrixDownlevelFlags kAllDownlevelFlags = 0x0000000000FFFFFFull;

// What compatibility mode removes from the WebGPU baseline.
constexpr WGPUCodebrixDownlevelFlags kCompatibilityMissing =
    WGPUCodebrixDownlevelFlags_IndependentBlend | WGPUCodebrixDownlevelFlags_CubeArrayTextures |
    WGPUCodebrixDownlevelFlags_DepthBiasClamp | WGPUCodebrixDownlevelFlags_ViewFormats |
    WGPUCodebrixDownlevelFlags_SurfaceViewFormats | WGPUCodebrixDownlevelFlags_MultisampledShading;

}  // namespace

// ---------------------------------------------------------------------------------------------- proc status

namespace {

struct ProcStatusEntry {
    uint32_t status;
    uint8_t backend;  // 0 none, 1 Vulkan, 2 Direct3D 12, 3 Metal
    const char* name;
};

constexpr ProcStatusEntry kProcStatus[] = {
#define CODEBRIX_PROC(status, backend, name) {status, backend, #name},
#include "../generated/proc_status.inc"
#undef CODEBRIX_PROC
};
static_assert(sizeof(kProcStatus) / sizeof(kProcStatus[0]) == CODEBRIX_PROC_TABLE_COUNT, "proc status table");

bool BackendCompiled(uint8_t backend) {
    switch (backend) {
        case 0:
            return true;
        case 1:
#if defined(CODEBRIX_WEBGPU_VULKAN)
            return true;
#else
            return false;
#endif
        case 2:
#if defined(CODEBRIX_WEBGPU_D3D12)
            return true;
#else
            return false;
#endif
        case 3:
#if defined(CODEBRIX_WEBGPU_METAL)
            return true;
#else
            return false;
#endif
        default:
            return false;
    }
}

// ---------------------------------------------------------------------------------------------- struct layouts

struct StructLayout {
    const char* name;
    size_t size;
    size_t alignment;
};

constexpr StructLayout kStructLayouts[] = {
#define CODEBRIX_STRUCT(name) {#name, sizeof(name), alignof(name)},
#include "../generated/struct_layouts.inc"
#undef CODEBRIX_STRUCT
};

// ---------------------------------------------------------------------------------------------- proc addresses

struct ProcAddress {
    std::string_view name;
    WGPUProc proc;
};

}  // namespace
}  // namespace codebrix::webgpu

using namespace codebrix::webgpu;

extern "C" {

// ---------------------------------------------------------------------------------------------- wgpu.h

WGPU_EXPORT size_t wgpuInstanceEnumerateAdapters(WGPUInstance instance, WGPU_NULLABLE WGPUInstanceEnumerateAdapterOptions const* options, WGPUAdapter* adapters) {
    if (instance == nullptr) {
        return 0;
    }
    WGPUInstanceBackend mask = options != nullptr ? options->backends : InstanceBackends(instance);
    WGPUBackendType backends[6];
    size_t backendCount = mask == WGPUInstanceBackend_All ? 0 : DawnBackendsFor(mask, backends, 6);

    dawn::native::Instance wrapper(reinterpret_cast<dawn::native::InstanceBase*>(instance));
    std::vector<dawn::native::Adapter> found;
    if (backendCount == 0) {
        found = wrapper.EnumerateAdapters(static_cast<const WGPURequestAdapterOptions*>(nullptr));
    } else {
        for (size_t i = 0; i < backendCount; ++i) {
            WGPURequestAdapterOptions request = WGPU_REQUEST_ADAPTER_OPTIONS_INIT;
            request.backendType = backends[i];
            std::vector<dawn::native::Adapter> some = wrapper.EnumerateAdapters(&request);
            found.insert(found.end(), some.begin(), some.end());
        }
    }
    if (adapters != nullptr) {
        for (size_t i = 0; i < found.size(); ++i) {
            adapters[i] = found[i].Get();
            Procs().adapterAddRef(adapters[i]);
        }
    }
    return found.size();
}

WGPU_EXPORT WGPUSubmissionIndex wgpuQueueSubmitForIndex(WGPUQueue queue, size_t commandCount, WGPUCommandBuffer const* commands) {
    if (queue == nullptr) {
        return 0;
    }
    return SubmitForIndex(queue, commandCount, commands);
}

WGPU_EXPORT float wgpuQueueGetTimestampPeriod(WGPUQueue) {
    return 1.0f;
}

WGPU_EXPORT WGPUBool wgpuDevicePoll(WGPUDevice device, WGPUBool wait, WGPU_NULLABLE WGPUSubmissionIndex const* submissionIndex) {
    WGPUCodebrixPollResult result = PollDevice(device, wait != 0, 0, submissionIndex);
    switch (result) {
        case WGPUCodebrixPollResult_QueueEmpty:
            return true;
        case WGPUCodebrixPollResult_WaitSucceeded:
        case WGPUCodebrixPollResult_Poll:
            return false;
        case WGPUCodebrixPollResult_InvalidSubmissionIndex: {
            // wgpu-native semantics: the failure goes to the device's error path (error scopes, then the
            // uncaptured-error callback) instead of ending the process.
            static constexpr std::string_view kMessage =
                "wgpuDevicePoll: the submission index was not returned by this device's queue (wgpuQueueSubmitForIndex)";
            Procs().deviceInjectError(device, WGPUErrorType_Validation, FromStringView(kMessage));
            return false;
        }
        default:
            Log(WGPULogLevel_Error, "wgpuDevicePoll: the wait failed (a lost device or a null device)");
            return false;
    }
}

WGPU_EXPORT WGPUShaderModule wgpuDeviceCreateShaderModuleSpirV(WGPUDevice device, WGPUShaderModuleDescriptorSpirV const* descriptor) {
    if (descriptor == nullptr) {
        return nullptr;
    }
    WGPUShaderSourceSPIRV source = WGPU_SHADER_SOURCE_SPIRV_INIT;
    source.codeSize = descriptor->sourceSize;
    source.code = descriptor->source;
    WGPUShaderModuleDescriptor module = WGPU_SHADER_MODULE_DESCRIPTOR_INIT;
    module.nextInChain = &source.chain;
    module.label = descriptor->label;
    return Procs().deviceCreateShaderModule(device, &module);
}

WGPU_EXPORT WGPUShaderModule wgpuDeviceCreateShaderModuleTrusted(WGPUDevice device, WGPUShaderModuleDescriptor const* descriptor, WGPUShaderRuntimeChecks) {
    // Dawn keeps its robustness checks per device; the module is created with them.
    return Procs().deviceCreateShaderModule(device, descriptor);
}

WGPU_EXPORT void wgpuSetLogCallback(WGPULogCallback callback, void* userdata) {
    SetLogCallback(callback, userdata);
}

WGPU_EXPORT void wgpuSetLogLevel(WGPULogLevel level) {
    SetLogLevel(level);
}

WGPU_EXPORT uint32_t wgpuGetVersion(void) {
    return static_cast<uint32_t>(CODEBRIX_SKIA_MILESTONE) << 24;
}

WGPU_EXPORT void* wgpuDeviceGetNativeMetalDevice(WGPUDevice device) {
    return DeviceMetalDevice(device);
}

WGPU_EXPORT void* wgpuQueueGetNativeMetalCommandQueue(WGPUQueue queue) {
    return QueueMetalCommandQueue(queue);
}

WGPU_EXPORT void* wgpuTextureGetNativeMetalTexture(WGPUTexture texture) {
    return TextureMetalTexture(texture);
}

WGPU_EXPORT void wgpuCodebrixRenderPassEncoderMultiDrawIndirect(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count) {
    // wgpu-native semantics: `count` draws from consecutive 16-byte indirect records.
    for (uint32_t i = 0; i < count; ++i) {
        Procs().renderPassEncoderDrawIndirect(encoder, buffer, offset + uint64_t{i} * 16u);
    }
}

WGPU_EXPORT void wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, uint32_t count) {
    // wgpu-native semantics: `count` draws from consecutive 20-byte indexed indirect records.
    for (uint32_t i = 0; i < count; ++i) {
        Procs().renderPassEncoderDrawIndexedIndirect(encoder, buffer, offset + uint64_t{i} * 20u);
    }
}

WGPU_EXPORT void wgpuRenderPassEncoderMultiDrawIndirectCount(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount) {
    Procs().renderPassEncoderMultiDrawIndirect(encoder, buffer, offset, maxCount, countBuffer, countBufferOffset);
}

WGPU_EXPORT void wgpuRenderPassEncoderMultiDrawIndexedIndirectCount(WGPURenderPassEncoder encoder, WGPUBuffer buffer, uint64_t offset, WGPUBuffer countBuffer, uint64_t countBufferOffset, uint32_t maxCount) {
    Procs().renderPassEncoderMultiDrawIndexedIndirect(encoder, buffer, offset, maxCount, countBuffer, countBufferOffset);
}

WGPU_EXPORT WGPUBool wgpuDeviceStartGraphicsDebuggerCapture(WGPUDevice) {
    return false;
}

WGPU_EXPORT void wgpuDeviceStopGraphicsDebuggerCapture(WGPUDevice) {
}

// ---------------------------------------------------------------------------------------------- codebrix_wgpu.h

WGPU_EXPORT uint32_t wgpuCodebrixGetApiVersion(void) {
    return WGPU_CODEBRIX_API_VERSION;
}

WGPU_EXPORT void wgpuCodebrixGetBuildInfo(WGPUCodebrixBuildInfo* info) {
    if (info == nullptr) {
        return;
    }
#if defined(__x86_64__)
#define CODEBRIX_ARCH "x86_64"
#elif defined(__aarch64__)
#define CODEBRIX_ARCH "aarch64"
#elif defined(__riscv) && __riscv_xlen == 64
#define CODEBRIX_ARCH "riscv64gc"
#else
#define CODEBRIX_ARCH "unknown"
#endif
#if defined(__ANDROID__)
#define CODEBRIX_OS "linux-android"
#elif defined(__linux__)
#define CODEBRIX_OS "unknown-linux-gnu"
#elif defined(__APPLE__)
#define CODEBRIX_OS "apple-darwin"
#elif defined(_WIN32)
#define CODEBRIX_OS "pc-windows-msvc"
#else
#define CODEBRIX_OS "unknown"
#endif
    static constexpr std::string_view kDawn = "Dawn " CODEBRIX_DAWN_COMMIT;
    static constexpr std::string_view kSkia = "Skia m" CODEBRIX_STRINGIFY(CODEBRIX_SKIA_MILESTONE) " " CODEBRIX_SKIA_COMMIT;
    static constexpr std::string_view kBackends = CODEBRIX_WEBGPU_BACKENDS;
    static constexpr std::string_view kTarget = CODEBRIX_ARCH "-" CODEBRIX_OS;
#if defined(NDEBUG)
    static constexpr std::string_view kProfile = "release";
#else
    static constexpr std::string_view kProfile = "debug";
#endif
    static constexpr std::string_view kPatches = CODEBRIX_PATCHES;
    info->apiVersion = WGPU_CODEBRIX_API_VERSION;
    info->wgpuNativeVersion = FromStringView(kDawn);
    info->wgpuCoreVersion = FromStringView(kSkia);
    info->backends = FromStringView(kBackends);
    info->targetTriple = FromStringView(kTarget);
    info->profile = FromStringView(kProfile);
    info->patches = FromStringView(kPatches);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixGetStructLayout(WGPUStringView structName, size_t* size, size_t* alignment) {
    std::string_view name = ToStringView(structName);
    for (const StructLayout& layout : kStructLayouts) {
        if (name == layout.name) {
            if (size != nullptr) {
                *size = layout.size;
            }
            if (alignment != nullptr) {
                *alignment = layout.alignment;
            }
            return WGPUStatus_Success;
        }
    }
    return WGPUStatus_Error;
}

WGPU_EXPORT WGPUBackendType wgpuCodebrixDeviceGetBackend(WGPUDevice device) {
    return DeviceBackend(device);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixDeviceGetVulkanInfo(WGPUDevice device, WGPUCodebrixVulkanDeviceInfo* info) {
    return DeviceVulkanInfo(device, info);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixTextureGetVulkanInfo(WGPUTexture texture, WGPUCodebrixVulkanTextureInfo* info) {
    return TextureVulkanInfo(texture, info);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixDeviceGetD3d12Info(WGPUDevice device, WGPUCodebrixD3d12DeviceInfo* info) {
    return DeviceD3d12Info(device, info);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixTextureGetD3d12Info(WGPUTexture texture, WGPUCodebrixD3d12TextureInfo* info) {
    return TextureD3d12Info(texture, info);
}

WGPU_EXPORT WGPUTexture wgpuCodebrixDeviceCreateTextureFromVulkanImage(WGPUDevice, void*, WGPUTextureDescriptor const*, WGPUCodebrixTextureState) {
    Log(WGPULogLevel_Error, "wgpuCodebrixDeviceCreateTextureFromVulkanImage: not available with this engine (Dawn imports Vulkan memory only through shared texture memory)");
    return nullptr;
}

WGPU_EXPORT WGPUTexture wgpuCodebrixDeviceCreateTextureFromD3d12Resource(WGPUDevice, void*, WGPUTextureDescriptor const*, WGPUCodebrixTextureState) {
    Log(WGPULogLevel_Error, "wgpuCodebrixDeviceCreateTextureFromD3d12Resource: not available with this engine");
    return nullptr;
}

WGPU_EXPORT WGPUTexture wgpuCodebrixDeviceCreateTextureFromMetalTexture(WGPUDevice, void*, WGPUTextureDescriptor const*, WGPUCodebrixTextureState) {
    Log(WGPULogLevel_Error, "wgpuCodebrixDeviceCreateTextureFromMetalTexture: not available with this engine");
    return nullptr;
}

WGPU_EXPORT WGPUStatus wgpuCodebrixCommandEncoderTransitionTexture(WGPUCommandEncoder commandEncoder, WGPUTexture texture, WGPUCodebrixTextureState state) {
    if (commandEncoder == nullptr || texture == nullptr) {
        return WGPUStatus_Error;
    }
    // The contract (wgpu-native semantics): a state a texture can be transitioned to (not Undefined), and one the
    // texture's usage permits. Dawn tracks the texture states itself, so nothing is recorded.
    WGPUTextureUsage needed;
    switch (state) {
        case WGPUCodebrixTextureState_CopySrc:
            needed = WGPUTextureUsage_CopySrc;
            break;
        case WGPUCodebrixTextureState_CopyDst:
            needed = WGPUTextureUsage_CopyDst;
            break;
        case WGPUCodebrixTextureState_ShaderResource:
            needed = WGPUTextureUsage_TextureBinding;
            break;
        case WGPUCodebrixTextureState_StorageReadWrite:
            needed = WGPUTextureUsage_StorageBinding;
            break;
        case WGPUCodebrixTextureState_ColorTarget:
        case WGPUCodebrixTextureState_DepthStencilRead:
        case WGPUCodebrixTextureState_DepthStencilWrite:
        case WGPUCodebrixTextureState_Present:
            needed = WGPUTextureUsage_RenderAttachment;
            break;
        default: {
            char text[160];
            std::snprintf(text, sizeof(text), "wgpuCodebrixCommandEncoderTransitionTexture: 0x%08X is not a state a texture can be transitioned to",
                          static_cast<unsigned>(state));
            Log(WGPULogLevel_Error, text);
            return WGPUStatus_Error;
        }
    }
    WGPUTextureUsage usage = Procs().textureGetUsage(texture);
    if ((usage & needed) != needed) {
        char text[192];
        std::snprintf(text, sizeof(text), "wgpuCodebrixCommandEncoderTransitionTexture: the texture's usage (0x%llX) does not permit state 0x%08X",
                      static_cast<unsigned long long>(usage), static_cast<unsigned>(state));
        Log(WGPULogLevel_Error, text);
        return WGPUStatus_Error;
    }
    return WGPUStatus_Success;
}

WGPU_EXPORT WGPUCodebrixProcStatus wgpuCodebrixGetProcStatus(uint32_t ordinal) {
    if (ordinal >= sizeof(kProcStatus) / sizeof(kProcStatus[0])) {
        return WGPUCodebrixProcStatus_Unknown;
    }
    const ProcStatusEntry& entry = kProcStatus[ordinal];
    if (std::string_view(entry.name) == "wgpuCodebrixTextureGetVulkanInfo" && !HasTextureVulkanAccessor()) {
        return WGPUCodebrixProcStatus_Unsupported;
    }
    if (entry.status == WGPUCodebrixProcStatus_Implemented && !BackendCompiled(entry.backend)) {
        return WGPUCodebrixProcStatus_NotAvailableOnBackend;
    }
    return static_cast<WGPUCodebrixProcStatus>(entry.status);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixAdapterGetDownlevelCapabilities(WGPUAdapter adapter, WGPUCodebrixDownlevelCapabilities* capabilities) {
    if (adapter == nullptr || capabilities == nullptr) {
        return WGPUStatus_Error;
    }
    bool core = Procs().adapterHasFeature(adapter, WGPUFeatureName_CoreFeaturesAndLimits) != 0;
    capabilities->flags = core ? kAllDownlevelFlags : (kAllDownlevelFlags & ~kCompatibilityMissing);
    capabilities->shaderModel = WGPUCodebrixShaderModel_Sm5;
    capabilities->webgpuCompliant = core;
    return WGPUStatus_Success;
}

WGPU_EXPORT WGPUStatus wgpuCodebrixAdapterGetTextureFormatFeatures(WGPUAdapter adapter, WGPUTextureFormat format, WGPUCodebrixTextureFormatFeatures* features) {
    return TextureFormatFeatures(adapter, format, features);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixDevicePoll(WGPUDevice device, WGPUBool wait, uint64_t timeoutNs, uint64_t const* submissionIndex, WGPUCodebrixPollResult* result) {
    WGPUCodebrixPollResult outcome = PollDevice(device, wait != 0, timeoutNs, submissionIndex);
    if (result != nullptr) {
        *result = outcome;
    }
    switch (outcome) {
        case WGPUCodebrixPollResult_QueueEmpty:
        case WGPUCodebrixPollResult_WaitSucceeded:
        case WGPUCodebrixPollResult_Poll:
            return WGPUStatus_Success;
        default:
            return WGPUStatus_Error;
    }
}

WGPU_EXPORT uint64_t wgpuCodebrixDeviceAddFaultListener(WGPUDevice device, WGPUCodebrixFaultCallbacks const* callbacks) {
    return AddFaultListener(device, callbacks);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixDeviceRemoveFaultListener(WGPUDevice device, uint64_t listenerId) {
    return RemoveFaultListener(device, listenerId);
}

WGPU_EXPORT WGPUStatus wgpuCodebrixSetMetalPreciseMath(WGPUBool) {
    return WGPUStatus_Error;
}

// ---------------------------------------------------------------------------------------------- proc addresses

WGPU_EXPORT WGPUProc wgpuGetProcAddress(WGPUStringView procName) {
    static const std::vector<ProcAddress>* const table = [] {
        std::vector<ProcAddress>* entries = new std::vector<ProcAddress>{
#define CODEBRIX_DAWN_PROC(name) {#name, reinterpret_cast<WGPUProc>(&name)},
#include "../generated/dawn_proc_names.inc"
#undef CODEBRIX_DAWN_PROC
#define CODEBRIX_EXTENSION(name) {#name, reinterpret_cast<WGPUProc>(&name)},
            CODEBRIX_EXTENSION(wgpuInstanceEnumerateAdapters)
            CODEBRIX_EXTENSION(wgpuQueueSubmitForIndex)
            CODEBRIX_EXTENSION(wgpuQueueGetTimestampPeriod)
            CODEBRIX_EXTENSION(wgpuDevicePoll)
            CODEBRIX_EXTENSION(wgpuDeviceCreateShaderModuleSpirV)
            CODEBRIX_EXTENSION(wgpuDeviceCreateShaderModuleTrusted)
            CODEBRIX_EXTENSION(wgpuSetLogCallback)
            CODEBRIX_EXTENSION(wgpuSetLogLevel)
            CODEBRIX_EXTENSION(wgpuGetVersion)
            CODEBRIX_EXTENSION(wgpuDeviceGetNativeMetalDevice)
            CODEBRIX_EXTENSION(wgpuQueueGetNativeMetalCommandQueue)
            CODEBRIX_EXTENSION(wgpuTextureGetNativeMetalTexture)
            CODEBRIX_EXTENSION(wgpuCodebrixRenderPassEncoderMultiDrawIndirect)
            CODEBRIX_EXTENSION(wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect)
            CODEBRIX_EXTENSION(wgpuRenderPassEncoderMultiDrawIndirectCount)
            CODEBRIX_EXTENSION(wgpuRenderPassEncoderMultiDrawIndexedIndirectCount)
            CODEBRIX_EXTENSION(wgpuDeviceStartGraphicsDebuggerCapture)
            CODEBRIX_EXTENSION(wgpuDeviceStopGraphicsDebuggerCapture)
            CODEBRIX_EXTENSION(wgpuCodebrixGetApiVersion)
            CODEBRIX_EXTENSION(wgpuCodebrixGetBuildInfo)
            CODEBRIX_EXTENSION(wgpuCodebrixGetStructLayout)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceGetBackend)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceGetVulkanInfo)
            CODEBRIX_EXTENSION(wgpuCodebrixTextureGetVulkanInfo)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceGetD3d12Info)
            CODEBRIX_EXTENSION(wgpuCodebrixTextureGetD3d12Info)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceCreateTextureFromVulkanImage)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceCreateTextureFromD3d12Resource)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceCreateTextureFromMetalTexture)
            CODEBRIX_EXTENSION(wgpuCodebrixCommandEncoderTransitionTexture)
            CODEBRIX_EXTENSION(wgpuCodebrixGetProcStatus)
            CODEBRIX_EXTENSION(wgpuCodebrixAdapterGetDownlevelCapabilities)
            CODEBRIX_EXTENSION(wgpuCodebrixAdapterGetTextureFormatFeatures)
            CODEBRIX_EXTENSION(wgpuCodebrixDevicePoll)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceAddFaultListener)
            CODEBRIX_EXTENSION(wgpuCodebrixDeviceRemoveFaultListener)
            CODEBRIX_EXTENSION(wgpuCodebrixSetMetalPreciseMath)
#undef CODEBRIX_EXTENSION
        };
        std::sort(entries->begin(), entries->end(), [](const ProcAddress& a, const ProcAddress& b) { return a.name < b.name; });
        return entries;
    }();
    std::string_view name = ToStringView(procName);
    auto it = std::lower_bound(table->begin(), table->end(), name, [](const ProcAddress& entry, std::string_view key) { return entry.name < key; });
    return it != table->end() && it->name == name ? it->proc : nullptr;
}

}  // extern "C"
