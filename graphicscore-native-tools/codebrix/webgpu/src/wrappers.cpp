// The standard wgpu* exports the layer implements itself instead of forwarding them unchanged: they take the
// wgpu-native extension structs out of descriptor chains, translate wgpu-native feature values to Dawn's, put the
// fault-listener hooks around a device's callbacks, give devices and instances the layer's logging callback, and
// refuse shaders in SPIR-V.

#include <algorithm>
#include <atomic>
#include <cstdlib>
#include <cstring>
#include <mutex>
#include <unordered_map>
#include <vector>

#include "layer.h"

namespace codebrix::webgpu {

// ---------------------------------------------------------------------------------------------- chains

ChainUnlinker::ChainUnlinker(WGPUChainedStruct** head, const uint32_t* sTypes, size_t sTypeCount) {
    WGPUChainedStruct** slot = head;
    while (slot != nullptr && *slot != nullptr) {
        WGPUChainedStruct* node = *slot;
        bool drop = false;
        for (size_t i = 0; i < sTypeCount; ++i) {
            if (static_cast<uint32_t>(node->sType) == sTypes[i]) {
                drop = true;
                break;
            }
        }
        if (drop && mCount < kMaxRemoved) {
            mRemoved[mCount++] = Removed{slot, node};
            *slot = node->next;
            continue;
        }
        slot = &node->next;
    }
}

ChainUnlinker::~ChainUnlinker() {
    while (mCount > 0) {
        --mCount;
        *mRemoved[mCount].slot = mRemoved[mCount].node;
    }
}

WGPUChainedStruct* ChainUnlinker::Find(uint32_t sType) const {
    for (size_t i = 0; i < mCount; ++i) {
        if (static_cast<uint32_t>(mRemoved[i].node->sType) == sType) {
            return mRemoved[i].node;
        }
    }
    return nullptr;
}

// ---------------------------------------------------------------------------------------------- features

namespace {

struct FeatureMapping {
    uint32_t native;
    uint32_t dawn;  // 0: needs no Dawn feature (IsVirtualFeature)
};

// wgpu-native features Dawn offers under another name. Every other WGPUNativeFeature value is one Dawn lacks: it is
// never reported, and requesting it fails device creation as for any unsupported feature.
constexpr FeatureMapping kFeatureMappings[] = {
    {WGPUNativeFeature_Immediates, 0},
    {WGPUNativeFeature_MultiDrawIndirectCount, WGPUFeatureName_MultiDrawIndirect},
    {WGPUNativeFeature_TextureFormat16bitNorm, WGPUFeatureName_Unorm16TextureFormats},
    {WGPUNativeFeature_MappablePrimaryBuffers, WGPUFeatureName_BufferMapExtendedUsages},
    {WGPUNativeFeature_Subgroup, WGPUFeatureName_Subgroups},
    {WGPUNativeFeature_TimestampQueryInsideEncoders, WGPUFeatureName_TimestampQuery},
    {WGPUNativeFeature_TimestampQueryInsidePasses, WGPUFeatureName_ChromiumExperimentalTimestampQueryInsidePasses},
};

// Immediates need no feature in Dawn: they are available whenever the immediate-data limit is above zero.
bool ImmediatesAvailable(uint32_t maxImmediateSize) {
    return maxImmediateSize != 0 && maxImmediateSize != WGPU_LIMIT_U32_UNDEFINED;
}

// The standard features this library's API names (the FeatureName values of wgpu-native's webgpu.h:
// CoreFeaturesAndLimits 0x01 .. TextureComponentSwizzle 0x16).
constexpr uint32_t kFirstApiStandardFeature = WGPUFeatureName_CoreFeaturesAndLimits;
constexpr uint32_t kLastApiStandardFeature = WGPUFeatureName_TextureComponentSwizzle;

// Whether Get*Features reports a feature Dawn offers. The enumeration is "every feature that can be requested
// together": the standard features the API names, plus (added by TranslatedFeatures) the wgpu-native NativeFeature
// values Dawn offers under another name. Dawn's own features (0x0005xxxx) are left out: some are mutually exclusive
// (at most one of the SharedFenceVkSemaphoreOpaqueFD / SharedFenceSyncFD / SharedFenceVkSemaphoreZirconHandle
// group may be enabled), many are Dawn-internal or platform-interop features (DawnInternalUsages, DawnNative,
// SharedTextureMemory*, SharedFence*, AdapterProperties*, ...) that mean nothing to this API, and the ones the API
// knows are reported as their NativeFeature values. Newer standard features the API does not name yet are left out
// too. Every feature Dawn offers can still be requested by value and is answered by wgpu*HasFeature.
bool IsEnumeratedDawnFeature(uint32_t feature) {
    return feature >= kFirstApiStandardFeature && feature <= kLastApiStandardFeature;
}

template <typename HasFeature>
std::vector<WGPUFeatureName> TranslatedFeatures(const WGPUSupportedFeatures& dawn, HasFeature has, uint32_t maxImmediateSize) {
    std::vector<WGPUFeatureName> features;
    for (size_t i = 0; i < dawn.featureCount; ++i) {
        if (IsEnumeratedDawnFeature(static_cast<uint32_t>(dawn.features[i]))) {
            features.push_back(dawn.features[i]);
        }
    }
    for (const FeatureMapping& mapping : kFeatureMappings) {
        bool present = mapping.dawn == 0 ? ImmediatesAvailable(maxImmediateSize) : has(static_cast<WGPUFeatureName>(mapping.dawn));
        if (present) {
            features.push_back(static_cast<WGPUFeatureName>(mapping.native));
        }
    }
    return features;
}

void FillSupportedFeatures(const std::vector<WGPUFeatureName>& features, WGPUSupportedFeatures* out) {
    WGPUFeatureName* copy = static_cast<WGPUFeatureName*>(std::malloc(sizeof(WGPUFeatureName) * (features.empty() ? 1 : features.size())));
    if (copy == nullptr) {
        out->featureCount = 0;
        out->features = nullptr;
        return;
    }
    if (!features.empty()) {
        std::memcpy(copy, features.data(), sizeof(WGPUFeatureName) * features.size());
    }
    out->featureCount = features.size();
    out->features = copy;
}

}  // namespace

bool IsNativeFeature(uint32_t feature) {
    return (feature & 0xFFFF0000u) == 0x00030000u;
}

uint32_t DawnFeatureFor(uint32_t nativeFeature) {
    for (const FeatureMapping& mapping : kFeatureMappings) {
        if (mapping.native == nativeFeature) {
            return mapping.dawn;
        }
    }
    return kNoDawnFeature;
}

// ---------------------------------------------------------------------------------------------- logging

namespace {

struct LogState {
    std::mutex mutex;
    WGPULogCallback callback = nullptr;
    void* userdata = nullptr;
    WGPULogLevel level = WGPULogLevel_Warn;
};

LogState& Logs() {
    static LogState state;
    return state;
}

}  // namespace

void SetLogCallback(WGPULogCallback callback, void* userdata) {
    LogState& logs = Logs();
    std::lock_guard<std::mutex> lock(logs.mutex);
    logs.callback = callback;
    logs.userdata = userdata;
}

void SetLogLevel(WGPULogLevel level) {
    LogState& logs = Logs();
    std::lock_guard<std::mutex> lock(logs.mutex);
    logs.level = level;
}

void Log(WGPULogLevel level, std::string_view message) {
    LogState& logs = Logs();
    WGPULogCallback callback;
    void* userdata;
    {
        std::lock_guard<std::mutex> lock(logs.mutex);
        if (logs.callback == nullptr || level == WGPULogLevel_Off || static_cast<uint32_t>(level) > static_cast<uint32_t>(logs.level)) {
            return;
        }
        callback = logs.callback;
        userdata = logs.userdata;
    }
    callback(level, FromStringView(message), userdata);
}

void DawnLoggingCallback(WGPULoggingType type, WGPUStringView message, void*, void*) {
    WGPULogLevel level;
    switch (type) {
        case WGPULoggingType_Error:
            level = WGPULogLevel_Error;
            break;
        case WGPULoggingType_Warning:
            level = WGPULogLevel_Warn;
            break;
        case WGPULoggingType_Info:
            level = WGPULogLevel_Info;
            break;
        default:
            level = WGPULogLevel_Debug;
            break;
    }
    Log(level, ToStringView(message));
}

}  // namespace codebrix::webgpu

// Dawn's process-wide log sink, added by dawn-patches/0002-codebrix-log-sink.patch: Dawn's own dawn::*Log messages
// (e.g. "maxDynamicStorageBuffersPerPipelineLayout artificially reduced ...") go to the layer's log instead of
// stdout/stderr. Without the patch this weak reference is null and Dawn prints them itself.
extern "C" void codebrix_dawn_set_log_sink(void (*sink)(int severity, const char* message, size_t length))
    __attribute__((weak, visibility("hidden")));

namespace codebrix::webgpu {

namespace {

// dawn::LogSeverity: 0 Debug, 1 Info, 2 Warning, 3 Error.
void DawnLogSink(int severity, const char* message, size_t length) {
    WGPULogLevel level;
    switch (severity) {
        case 3:
            level = WGPULogLevel_Error;
            break;
        case 2:
            level = WGPULogLevel_Warn;
            break;
        case 1:
            level = WGPULogLevel_Info;
            break;
        default:
            level = WGPULogLevel_Debug;
            break;
    }
    Log(level, std::string_view(message, length));
}

// Installed when the library is loaded, before any Dawn object exists.
[[maybe_unused]] const bool kDawnLogSinkInstalled = [] {
    if (codebrix_dawn_set_log_sink != nullptr) {
        codebrix_dawn_set_log_sink(DawnLogSink);
        return true;
    }
    return false;
}();

}  // namespace

// ---------------------------------------------------------------------------------------------- toggles

namespace {

// A Dawn toggle the layer sets unless the caller's own DawnTogglesDescriptor names it (enabled or disabled).
struct DefaultToggle {
    const char* name;
    bool enabled;
};

// Native applications have no browser sandbox to protect, and wgpu-native restricts nothing: allow_unsafe_apis
// lets every feature Dawn reports be enabled and used (experimental features such as MultiDrawIndirect and
// BufferMapExtendedUsages, CommandEncoder.WriteTimestamp for TimestampQueryInsideEncoders).
constexpr DefaultToggle kInstanceToggles[] = {
    {"allow_unsafe_apis", true},
};

// Devices: allow_unsafe_apis as above (also when the adapter's instance did not enable it), and no timestamp
// quantization - Dawn rounds timestamps to a coarse grid by default (a browser fingerprinting defence), which
// turns short GPU timings into 0; wgpu-native reports the raw timestamps.
constexpr DefaultToggle kDeviceToggles[] = {
    {"allow_unsafe_apis", true},
    {"timestamp_quantization", false},
};

bool NamesToggle(const char* const* names, size_t count, const char* toggle) {
    for (size_t i = 0; i < count; ++i) {
        if (names[i] != nullptr && std::strcmp(names[i], toggle) == 0) {
            return true;
        }
    }
    return false;
}

// Puts a DawnTogglesDescriptor with the layer's default toggles into a chain for the duration of a call. A
// DawnTogglesDescriptor the caller chained is replaced by a merged copy (the caller's toggles, plus each default the
// caller does not name, so the caller's choice always wins); otherwise the layer's descriptor is linked in at the
// head. The chain is restored when this goes out of scope.
class MergedToggles {
  public:
    template <size_t N>
    MergedToggles(WGPUChainedStruct** head, const DefaultToggle (&defaults)[N]) : mHead(head) {
        WGPUChainedStruct** slot = head;
        while (*slot != nullptr && (*slot)->sType != WGPUSType_DawnTogglesDescriptor) {
            slot = &(*slot)->next;
        }
        const WGPUDawnTogglesDescriptor* caller = reinterpret_cast<const WGPUDawnTogglesDescriptor*>(*slot);
        if (caller != nullptr) {
            mEnabled.assign(caller->enabledToggles, caller->enabledToggles + caller->enabledToggleCount);
            mDisabled.assign(caller->disabledToggles, caller->disabledToggles + caller->disabledToggleCount);
        }
        for (const DefaultToggle& toggle : defaults) {
            bool named = caller != nullptr && (NamesToggle(caller->enabledToggles, caller->enabledToggleCount, toggle.name) ||
                                               NamesToggle(caller->disabledToggles, caller->disabledToggleCount, toggle.name));
            if (!named) {
                (toggle.enabled ? mEnabled : mDisabled).push_back(toggle.name);
            }
        }
        mToggles.enabledToggleCount = mEnabled.size();
        mToggles.enabledToggles = mEnabled.empty() ? nullptr : mEnabled.data();
        mToggles.disabledToggleCount = mDisabled.size();
        mToggles.disabledToggles = mDisabled.empty() ? nullptr : mDisabled.data();
        if (caller != nullptr) {
            mSlot = slot;
            mReplaced = *slot;
            mToggles.chain.next = (*slot)->next;
            *slot = &mToggles.chain;
        } else {
            mToggles.chain.next = *head;
            *head = &mToggles.chain;
        }
    }

    ~MergedToggles() {
        if (mSlot != nullptr) {
            *mSlot = mReplaced;
        } else if (*mHead == &mToggles.chain) {
            // (The head belongs to the caller's copy of the descriptor; when more was linked in front, the copy is
            // being discarded and nothing in the caller's own structs points at this descriptor.)
            *mHead = mToggles.chain.next;
        }
    }

    MergedToggles(const MergedToggles&) = delete;
    MergedToggles& operator=(const MergedToggles&) = delete;

  private:
    WGPUChainedStruct** mHead;
    WGPUChainedStruct** mSlot = nullptr;   // the caller's link to its DawnTogglesDescriptor, when one was replaced
    WGPUChainedStruct* mReplaced = nullptr;
    std::vector<const char*> mEnabled;
    std::vector<const char*> mDisabled;
    WGPUDawnTogglesDescriptor mToggles = WGPU_DAWN_TOGGLES_DESCRIPTOR_INIT;
};

}  // namespace

// ---------------------------------------------------------------------------------------------- instances

namespace {

struct InstanceRegistry {
    std::mutex mutex;
    std::unordered_map<WGPUInstance, WGPUInstanceBackend> backends;
};

InstanceRegistry& Instances() {
    static InstanceRegistry registry;
    return registry;
}

}  // namespace

void SetInstanceBackends(WGPUInstance instance, WGPUInstanceBackend backends) {
    InstanceRegistry& registry = Instances();
    std::lock_guard<std::mutex> lock(registry.mutex);
    registry.backends[instance] = backends;
}

WGPUInstanceBackend InstanceBackends(WGPUInstance instance) {
    InstanceRegistry& registry = Instances();
    std::lock_guard<std::mutex> lock(registry.mutex);
    auto it = registry.backends.find(instance);
    return it == registry.backends.end() ? WGPUInstanceBackend_All : it->second;
}

size_t DawnBackendsFor(WGPUInstanceBackend mask, WGPUBackendType* out, size_t capacity) {
    struct Pair {
        WGPUInstanceBackend bit;
        WGPUBackendType type;
    };
    static constexpr Pair kPairs[] = {
        {WGPUInstanceBackend_Vulkan, WGPUBackendType_Vulkan},
        {WGPUInstanceBackend_Metal, WGPUBackendType_Metal},
        {WGPUInstanceBackend_DX12, WGPUBackendType_D3D12},
        {WGPUInstanceBackend_GL, WGPUBackendType_OpenGL},
        {WGPUInstanceBackend_GL, WGPUBackendType_OpenGLES},
        {WGPUInstanceBackend_BrowserWebGPU, WGPUBackendType_WebGPU},
    };
    size_t count = 0;
    for (const Pair& pair : kPairs) {
        if ((mask & pair.bit) != 0 && count < capacity) {
            out[count++] = pair.type;
        }
    }
    return count;
}

// ---------------------------------------------------------------------------------------------- devices

namespace {

thread_local bool tInsideFaultCallback = false;

struct Listener {
    uint64_t id;
    WGPUCodebrixFaultCallbacks callbacks;
};

}  // namespace

struct DeviceHooks {
    std::atomic<int> references{2};
    WGPUUncapturedErrorCallbackInfo application{};
    WGPUDeviceLostCallbackInfo applicationLost{};
    std::mutex listMutex;
    std::mutex dispatchMutex;
    std::vector<Listener> listeners;
    uint64_t nextId = 1;
    WGPUDevice device = nullptr;
};

namespace {

struct DeviceRegistry {
    std::mutex mutex;
    std::unordered_map<WGPUDevice, DeviceHooks*> devices;
};

DeviceRegistry& Devices() {
    static DeviceRegistry registry;
    return registry;
}

std::vector<Listener> ListenersOf(DeviceHooks* hooks) {
    std::lock_guard<std::mutex> lock(hooks->listMutex);
    return hooks->listeners;
}

void OnUncapturedError(WGPUDevice const* device, WGPUErrorType type, WGPUStringView message, void* userdata1, void*) {
    DeviceHooks* hooks = static_cast<DeviceHooks*>(userdata1);
    if (hooks->application.callback != nullptr) {
        hooks->application.callback(device, type, message, hooks->application.userdata1, hooks->application.userdata2);
    }
    std::lock_guard<std::mutex> dispatch(hooks->dispatchMutex);
    tInsideFaultCallback = true;
    for (const Listener& listener : ListenersOf(hooks)) {
        const WGPUUncapturedErrorCallbackInfo& info = listener.callbacks.uncapturedErrorCallbackInfo;
        if (info.callback != nullptr) {
            info.callback(device, type, message, info.userdata1, info.userdata2);
        }
    }
    tInsideFaultCallback = false;
}

void OnDeviceLost(WGPUDevice const* device, WGPUDeviceLostReason reason, WGPUStringView message, void* userdata1, void*) {
    DeviceHooks* hooks = static_cast<DeviceHooks*>(userdata1);
    if (hooks->applicationLost.callback != nullptr) {
        hooks->applicationLost.callback(device, reason, message, hooks->applicationLost.userdata1, hooks->applicationLost.userdata2);
    }
    {
        std::lock_guard<std::mutex> dispatch(hooks->dispatchMutex);
        tInsideFaultCallback = true;
        for (const Listener& listener : ListenersOf(hooks)) {
            const WGPUDeviceLostCallbackInfo& info = listener.callbacks.deviceLostCallbackInfo;
            if (info.callback != nullptr) {
                info.callback(device, reason, message, info.userdata1, info.userdata2);
            }
        }
        tInsideFaultCallback = false;
    }
    {
        DeviceRegistry& registry = Devices();
        std::lock_guard<std::mutex> lock(registry.mutex);
        auto it = registry.devices.find(hooks->device);
        if (it != registry.devices.end() && it->second == hooks) {
            registry.devices.erase(it);
        }
    }
    ReleaseHooks(hooks);
}

}  // namespace

DeviceHooks* InstallDeviceHooks(WGPUDeviceDescriptor* descriptor) {
    DeviceHooks* hooks = new DeviceHooks();
    hooks->application = descriptor->uncapturedErrorCallbackInfo;
    hooks->applicationLost = descriptor->deviceLostCallbackInfo;

    descriptor->uncapturedErrorCallbackInfo.callback = OnUncapturedError;
    descriptor->uncapturedErrorCallbackInfo.userdata1 = hooks;
    descriptor->uncapturedErrorCallbackInfo.userdata2 = nullptr;

    descriptor->deviceLostCallbackInfo.callback = OnDeviceLost;
    descriptor->deviceLostCallbackInfo.userdata1 = hooks;
    descriptor->deviceLostCallbackInfo.userdata2 = nullptr;
    if (descriptor->deviceLostCallbackInfo.mode != WGPUCallbackMode_WaitAnyOnly &&
        descriptor->deviceLostCallbackInfo.mode != WGPUCallbackMode_AllowProcessEvents) {
        descriptor->deviceLostCallbackInfo.mode = WGPUCallbackMode_AllowSpontaneous;
    }
    return hooks;
}

void RegisterDevice(DeviceHooks* hooks, WGPUDevice device) {
    {
        DeviceRegistry& registry = Devices();
        std::lock_guard<std::mutex> lock(registry.mutex);
        hooks->device = device;
        registry.devices[device] = hooks;
    }
    WGPULoggingCallbackInfo logging = WGPU_LOGGING_CALLBACK_INFO_INIT;
    logging.callback = DawnLoggingCallback;
    Procs().deviceSetLoggingCallback(device, logging);
    ForgetQueueState(device);
}

void ReleaseHooks(DeviceHooks* hooks) {
    if (hooks->references.fetch_sub(1) == 1) {
        delete hooks;
    }
}

uint64_t AddFaultListener(WGPUDevice device, const WGPUCodebrixFaultCallbacks* callbacks) {
    if (device == nullptr || callbacks == nullptr || tInsideFaultCallback) {
        return 0;
    }
    if (callbacks->uncapturedErrorCallbackInfo.callback == nullptr && callbacks->deviceLostCallbackInfo.callback == nullptr) {
        return 0;
    }
    DeviceRegistry& registry = Devices();
    std::lock_guard<std::mutex> lock(registry.mutex);
    auto it = registry.devices.find(device);
    if (it == registry.devices.end()) {
        Log(WGPULogLevel_Warn, "wgpuCodebrixDeviceAddFaultListener: the device was not created through wgpuAdapterRequestDevice of this library");
        return 0;
    }
    DeviceHooks* hooks = it->second;
    std::lock_guard<std::mutex> list(hooks->listMutex);
    uint64_t id = hooks->nextId++;
    hooks->listeners.push_back(Listener{id, *callbacks});
    return id;
}

WGPUStatus RemoveFaultListener(WGPUDevice device, uint64_t listenerId) {
    if (device == nullptr || tInsideFaultCallback) {
        return WGPUStatus_Error;
    }
    DeviceRegistry& registry = Devices();
    std::unique_lock<std::mutex> lock(registry.mutex);
    auto it = registry.devices.find(device);
    if (it == registry.devices.end()) {
        return WGPUStatus_Error;
    }
    DeviceHooks* hooks = it->second;
    hooks->references.fetch_add(1);
    lock.unlock();

    WGPUStatus status = WGPUStatus_Error;
    {
        // Waiting for the dispatch lock means no listener is running when this returns.
        std::lock_guard<std::mutex> dispatch(hooks->dispatchMutex);
        std::lock_guard<std::mutex> list(hooks->listMutex);
        auto found = std::find_if(hooks->listeners.begin(), hooks->listeners.end(), [listenerId](const Listener& listener) { return listener.id == listenerId; });
        if (found != hooks->listeners.end()) {
            hooks->listeners.erase(found);
            status = WGPUStatus_Success;
        }
    }
    ReleaseHooks(hooks);
    return status;
}

namespace {

// Everything a device descriptor needs before Dawn sees it: the wgpu-native structs out of its chains, the
// wgpu-native feature values in Dawn's terms. Lives as long as the call that uses the descriptor.
class PreparedDeviceDescriptor {
  public:
    PreparedDeviceDescriptor(WGPUAdapter adapter, const WGPUDeviceDescriptor* source)
        : mDescriptor(source != nullptr ? *source : WGPUDeviceDescriptor WGPU_DEVICE_DESCRIPTOR_INIT),
          mChain(&mDescriptor.nextInChain, kNativeSTypes, kNativeSTypeCount),
          mLimits(mDescriptor.requiredLimits != nullptr ? *mDescriptor.requiredLimits : WGPULimits WGPU_LIMITS_INIT),
          mLimitsChain(&mLimits.nextInChain, kNativeSTypes, kNativeSTypeCount),
          mToggles(&mDescriptor.nextInChain, kDeviceToggles) {
        if (mDescriptor.requiredLimits != nullptr) {
            mDescriptor.requiredLimits = &mLimits;
        }
        for (size_t i = 0; i < mDescriptor.requiredFeatureCount; ++i) {
            uint32_t feature = static_cast<uint32_t>(mDescriptor.requiredFeatures[i]);
            if (IsNativeFeature(feature)) {
                uint32_t dawn = DawnFeatureFor(feature);
                if (dawn == 0) {
                    continue;  // needs no Dawn feature
                }
                if (dawn != kNoDawnFeature) {
                    feature = dawn;
                }
            }
            if (std::find(mFeatures.begin(), mFeatures.end(), static_cast<WGPUFeatureName>(feature)) == mFeatures.end()) {
                mFeatures.push_back(static_cast<WGPUFeatureName>(feature));
            }
        }
        // wgpu-native semantics: every object may be used from any thread (an application may poll the device on a
        // worker thread while it records on another). Dawn gives that only with ImplicitDeviceSynchronization (one
        // device-wide lock around its API calls), so every device gets it when the adapter offers it. It is a Dawn
        // feature, so Get*Features does not list it; wgpuDeviceHasFeature answers for it.
        if (adapter != nullptr && Procs().adapterHasFeature(adapter, WGPUFeatureName_ImplicitDeviceSynchronization) != 0 &&
            std::find(mFeatures.begin(), mFeatures.end(), WGPUFeatureName_ImplicitDeviceSynchronization) == mFeatures.end()) {
            mFeatures.push_back(WGPUFeatureName_ImplicitDeviceSynchronization);
        }
        mDescriptor.requiredFeatureCount = mFeatures.size();
        mDescriptor.requiredFeatures = mFeatures.empty() ? nullptr : mFeatures.data();
    }

    WGPUDeviceDescriptor* Get() {
        return &mDescriptor;
    }

  private:
    WGPUDeviceDescriptor mDescriptor;
    ChainUnlinker mChain;
    WGPULimits mLimits;
    ChainUnlinker mLimitsChain;
    MergedToggles mToggles;  // after mChain: links in after the wgpu-native structs are out, unlinks before they return
    std::vector<WGPUFeatureName> mFeatures;
};

struct RequestDeviceContext {
    WGPURequestDeviceCallback callback;
    void* userdata1;
    void* userdata2;
    DeviceHooks* hooks;
};

void OnRequestDevice(WGPURequestDeviceStatus status, WGPUDevice device, WGPUStringView message, void* userdata1, void*) {
    RequestDeviceContext* context = static_cast<RequestDeviceContext*>(userdata1);
    if (status == WGPURequestDeviceStatus_Success && device != nullptr) {
        RegisterDevice(context->hooks, device);
    }
    ReleaseHooks(context->hooks);
    if (context->callback != nullptr) {
        context->callback(status, device, message, context->userdata1, context->userdata2);
    }
    delete context;
}

// Removes the wgpu-native structs from an out chain for the call, and fills the WGPUNativeLimits ones afterwards.
WGPUStatus GetLimitsWithNative(WGPULimits* limits, WGPUStatus (*get)(void*, WGPULimits*), void* object) {
    if (limits == nullptr) {
        return get(object, limits);
    }
    WGPUNativeLimits* native = nullptr;
    WGPUStatus status;
    {
        ChainUnlinker chain(&limits->nextInChain, kNativeSTypes, kNativeSTypeCount);
        native = reinterpret_cast<WGPUNativeLimits*>(chain.Find(WGPUSType_NativeLimits));
        status = get(object, limits);
    }
    if (native != nullptr) {
        native->maxNonSamplerBindings = 1000000;
        native->maxBindingArrayElementsPerShaderStage = 0;
        native->maxBindingArraySamplerElementsPerShaderStage = 0;
        native->maxMultiviewViewCount = 0;
    }
    return status;
}

uint32_t AdapterMaxImmediateSize(WGPUAdapter adapter) {
    WGPULimits limits = WGPU_LIMITS_INIT;
    return Procs().adapterGetLimits(adapter, &limits) == WGPUStatus_Success ? limits.maxImmediateSize : 0;
}

uint32_t DeviceMaxImmediateSize(WGPUDevice device) {
    WGPULimits limits = WGPU_LIMITS_INIT;
    return Procs().deviceGetLimits(device, &limits) == WGPUStatus_Success ? limits.maxImmediateSize : 0;
}

// Puts Dawn's struct for a WinUI SwapChainPanel in the place of the wgpu-native one (WGPUSurfaceSourceSwapChainPanel)
// while the chain is in Dawn's hands; the rest of the chain stays as it is, and the caller's links are restored when this
// goes out of scope. Both structs carry a COM pointer to the panel. wgpu-native asks for its ISwapChainPanelNative; Dawn
// takes any interface of it (IUnknown), holds a reference, and queries it for ISwapChainPanelNative itself. Every COM
// interface is an IUnknown, so the pointer goes over unchanged. Dawn refuses the struct where there is no WinUI.
class SwapChainPanelTranslation {
  public:
    explicit SwapChainPanelTranslation(WGPUChainedStruct** head) {
        for (WGPUChainedStruct** slot = head; *slot != nullptr; slot = &(*slot)->next) {
            if (static_cast<uint32_t>((*slot)->sType) != WGPUSType_SurfaceSourceSwapChainPanel) {
                continue;
            }
            mSlot = slot;
            mOriginal = *slot;
            mTranslated.chain.next = mOriginal->next;
            mTranslated.swapChainPanel = reinterpret_cast<const WGPUSurfaceSourceSwapChainPanel*>(mOriginal)->panelNative;
            *mSlot = &mTranslated.chain;
            return;
        }
    }
    ~SwapChainPanelTranslation() {
        if (mSlot != nullptr) {
            *mSlot = mOriginal;
        }
    }
    SwapChainPanelTranslation(const SwapChainPanelTranslation&) = delete;
    SwapChainPanelTranslation& operator=(const SwapChainPanelTranslation&) = delete;

  private:
    WGPUChainedStruct** mSlot = nullptr;
    WGPUChainedStruct* mOriginal = nullptr;
    WGPUSurfaceDescriptorFromWindowsWinUISwapChainPanel mTranslated = WGPU_SURFACE_DESCRIPTOR_FROM_WINDOWS_WINUI_SWAP_CHAIN_PANEL_INIT;
};

// Dawn's instance features without the one this layer does not offer (SPIR-V shader modules). The list is Dawn's own
// constant one, so it is the same for every call and never freed.
const std::vector<WGPUInstanceFeatureName>& InstanceFeatures() {
    static const std::vector<WGPUInstanceFeatureName>* const features = [] {
        WGPUSupportedInstanceFeatures dawn = WGPU_SUPPORTED_INSTANCE_FEATURES_INIT;
        Procs().getInstanceFeatures(&dawn);
        auto* list = new std::vector<WGPUInstanceFeatureName>(dawn.features, dawn.features + dawn.featureCount);
        list->erase(std::remove(list->begin(), list->end(), WGPUInstanceFeatureName_ShaderSourceSPIRV), list->end());
        Procs().supportedInstanceFeaturesFreeMembers(dawn);
        return list;
    }();
    return *features;
}

bool HasInstanceFeature(WGPUInstanceFeatureName feature) {
    const std::vector<WGPUInstanceFeatureName>& features = InstanceFeatures();
    return std::find(features.begin(), features.end(), feature) != features.end();
}

// Some SPIR-V modules, valid ones included, end the process in Dawn's shader compiler, so none gets there. The text is
// the one of the managed guard (SpirVRefusal.Message in src/CodeBrix.GraphicsCore/WebGpu/Native/SpirVRefusal.cs).
constexpr std::string_view kSpirVRefused =
    "This library does not accept SPIR-V: its shader compiler cannot handle every SPIR-V module, and one that it cannot "
    "handle would end the process. Translate the shader to WGSL with ShaderTranslator.Translate of the package "
    "CodeBrix.GraphicsCore.Shader.ApacheLicenseForever, and pass the WGSL (ShaderSourceWGSL).";

}  // namespace

WGPUShaderModule RefuseSpirV(WGPUDevice device, WGPUStringView label) {
    WGPUShaderModuleDescriptor module = WGPU_SHADER_MODULE_DESCRIPTOR_INIT;
    module.label = label;
    // Dawn's own error for such a module does not say why. So that one is taken away, and the message goes the same way.
    WGPUPopErrorScopeCallbackInfo ignore = WGPU_POP_ERROR_SCOPE_CALLBACK_INFO_INIT;
    ignore.mode = WGPUCallbackMode_AllowSpontaneous;
    ignore.callback = [](WGPUPopErrorScopeStatus, WGPUErrorType, WGPUStringView, void*, void*) {};
    Procs().devicePushErrorScope(device, WGPUErrorFilter_Validation);
    WGPUShaderModule refused = Procs().deviceCreateErrorShaderModule(device, &module, FromStringView(kSpirVRefused));
    Procs().devicePopErrorScope(device, ignore);
    Procs().deviceInjectError(device, WGPUErrorType_Validation, FromStringView(kSpirVRefused));
    return refused;
}

WGPUShaderModule CreateShaderModule(WGPUDevice device, WGPUShaderModuleDescriptor const* descriptor) {
    if (descriptor != nullptr) {
        for (const WGPUChainedStruct* node = descriptor->nextInChain; node != nullptr; node = node->next) {
            if (node->sType == WGPUSType_ShaderSourceSPIRV || node->sType == WGPUSType_DawnShaderSourceSPIRV) {
                return RefuseSpirV(device, descriptor->label);
            }
        }
    }
    return Procs().deviceCreateShaderModule(device, descriptor);
}

WGPUBackendType DeviceBackend(WGPUDevice device) {
    if (device == nullptr) {
        return WGPUBackendType_Undefined;
    }
    WGPUAdapterInfo info = WGPU_ADAPTER_INFO_INIT;
    if (Procs().deviceGetAdapterInfo(device, &info) != WGPUStatus_Success) {
        return WGPUBackendType_Undefined;
    }
    WGPUBackendType backend = info.backendType;
    Procs().adapterInfoFreeMembers(info);
    return backend;
}

}  // namespace codebrix::webgpu

using namespace codebrix::webgpu;

extern "C" {

WGPU_EXPORT WGPUInstance wgpuCreateInstance(WGPUInstanceDescriptor const* descriptor) {
    WGPUInstanceDescriptor copy = descriptor != nullptr ? *descriptor : WGPUInstanceDescriptor WGPU_INSTANCE_DESCRIPTOR_INIT;
    ChainUnlinker chain(&copy.nextInChain, kNativeSTypes, kNativeSTypeCount);
    const WGPUInstanceExtras* extras = reinterpret_cast<const WGPUInstanceExtras*>(chain.Find(WGPUSType_InstanceExtras));
    // allow_unsafe_apis (unless the caller's toggles say otherwise): adapters inherit it and then report, and let
    // devices enable, Dawn's experimental features.
    MergedToggles toggles(&copy.nextInChain, kInstanceToggles);

    bool hasDawnDescriptor = false;
    for (const WGPUChainedStruct* node = copy.nextInChain; node != nullptr; node = node->next) {
        if (node->sType == WGPUSType_DawnInstanceDescriptor) {
            hasDawnDescriptor = true;
        }
    }

    // Our own DawnInstanceDescriptor (unless the caller chained one): the layer's logging callback, and backend
    // validation when the wgpu-native instance flags ask for validation.
    dawn::native::DawnInstanceDescriptor dawnDescriptor;
    if (!hasDawnDescriptor) {
        dawnDescriptor.loggingCallbackInfo.callback = DawnLoggingCallback;
        if (extras != nullptr && (extras->flags & (WGPUInstanceFlag_Validation | WGPUInstanceFlag_GPUBasedValidation | WGPUInstanceFlag_Debugging | WGPUInstanceFlag_AdvancedDebugging)) != 0) {
            dawnDescriptor.backendValidationLevel = dawn::native::BackendValidationLevel::Full;
        }
        dawnDescriptor.nextInChain = reinterpret_cast<const wgpu::ChainedStruct*>(copy.nextInChain);
        copy.nextInChain = reinterpret_cast<WGPUChainedStruct*>(static_cast<wgpu::ChainedStruct*>(&dawnDescriptor));
    }

    // wgpu-native semantics on top of what the caller asked for: timed waits and several devices per adapter are always
    // available there, so the instance gets those features when Dawn offers them.
    std::vector<WGPUInstanceFeatureName> features(copy.requiredFeatures, copy.requiredFeatures + copy.requiredFeatureCount);
    // An application that asks for SPIR-V shader modules still gets its instance: each such module is refused with a
    // message that says what to do, which a null instance would not.
    auto spirv = std::remove(features.begin(), features.end(), WGPUInstanceFeatureName_ShaderSourceSPIRV);
    if (spirv != features.end()) {
        features.erase(spirv, features.end());
        Log(WGPULogLevel_Warn, kSpirVRefused);
    }
    for (WGPUInstanceFeatureName feature : {WGPUInstanceFeatureName_TimedWaitAny, WGPUInstanceFeatureName_MultipleDevicesPerAdapter}) {
        if (std::find(features.begin(), features.end(), feature) == features.end() && HasInstanceFeature(feature)) {
            features.push_back(feature);
        }
    }
    copy.requiredFeatureCount = features.size();
    copy.requiredFeatures = features.empty() ? nullptr : features.data();

    WGPUInstance instance = Procs().createInstance(&copy);
    if (instance != nullptr) {
        // The C entry point does not initialize Tint; Dawn's C++ Instance wrapper does (and takes and drops a reference).
        dawn::native::Instance initialize(reinterpret_cast<dawn::native::InstanceBase*>(instance));
        SetInstanceBackends(instance, extras != nullptr ? extras->backends : WGPUInstanceBackend_All);
    }
    return instance;
}

WGPU_EXPORT void wgpuGetInstanceFeatures(WGPUSupportedInstanceFeatures* features) {
    if (features == nullptr) {
        return;
    }
    const std::vector<WGPUInstanceFeatureName>& all = InstanceFeatures();
    features->featureCount = all.size();
    features->features = all.data();
}

WGPU_EXPORT WGPUBool wgpuHasInstanceFeature(WGPUInstanceFeatureName feature) {
    return HasInstanceFeature(feature);
}

WGPU_EXPORT WGPUSurface wgpuInstanceCreateSurface(WGPUInstance instance, WGPUSurfaceDescriptor const* descriptor) {
    if (descriptor == nullptr) {
        return Procs().instanceCreateSurface(instance, descriptor);
    }
    WGPUSurfaceDescriptor copy = *descriptor;
    SwapChainPanelTranslation translation(&copy.nextInChain);
    return Procs().instanceCreateSurface(instance, &copy);
}

WGPU_EXPORT WGPUShaderModule wgpuDeviceCreateShaderModule(WGPUDevice device, WGPUShaderModuleDescriptor const* descriptor) {
    return CreateShaderModule(device, descriptor);
}

WGPU_EXPORT WGPUFuture wgpuInstanceRequestAdapter(WGPUInstance instance, WGPU_NULLABLE WGPURequestAdapterOptions const* options, WGPURequestAdapterCallbackInfo callbackInfo) {
    WGPURequestAdapterOptions copy = options != nullptr ? *options : WGPURequestAdapterOptions WGPU_REQUEST_ADAPTER_OPTIONS_INIT;
    if (copy.backendType == WGPUBackendType_Undefined && instance != nullptr) {
        WGPUInstanceBackend mask = InstanceBackends(instance);
        WGPUBackendType backends[6];
        if (mask != WGPUInstanceBackend_All && DawnBackendsFor(mask, backends, 6) > 0) {
            copy.backendType = backends[0];
        }
    }
    return Procs().instanceRequestAdapter(instance, &copy, callbackInfo);
}

WGPU_EXPORT void wgpuAdapterGetFeatures(WGPUAdapter adapter, WGPUSupportedFeatures* features) {
    if (features == nullptr) {
        return;
    }
    WGPUSupportedFeatures dawn = WGPU_SUPPORTED_FEATURES_INIT;
    Procs().adapterGetFeatures(adapter, &dawn);
    std::vector<WGPUFeatureName> all = TranslatedFeatures(
        dawn, [adapter](WGPUFeatureName feature) { return Procs().adapterHasFeature(adapter, feature) != 0; },
        adapter != nullptr ? AdapterMaxImmediateSize(adapter) : 0);
    Procs().supportedFeaturesFreeMembers(dawn);
    FillSupportedFeatures(all, features);
}

WGPU_EXPORT WGPUBool wgpuAdapterHasFeature(WGPUAdapter adapter, WGPUFeatureName feature) {
    uint32_t value = static_cast<uint32_t>(feature);
    if (IsNativeFeature(value)) {
        uint32_t dawn = DawnFeatureFor(value);
        if (dawn == kNoDawnFeature) {
            return false;
        }
        if (dawn == 0) {
            return ImmediatesAvailable(AdapterMaxImmediateSize(adapter));
        }
        value = dawn;
    }
    return Procs().adapterHasFeature(adapter, static_cast<WGPUFeatureName>(value));
}

WGPU_EXPORT WGPUStatus wgpuAdapterGetLimits(WGPUAdapter adapter, WGPULimits* limits) {
    return GetLimitsWithNative(
        limits, [](void* object, WGPULimits* out) { return Procs().adapterGetLimits(static_cast<WGPUAdapter>(object), out); }, adapter);
}

WGPU_EXPORT WGPUFuture wgpuAdapterRequestDevice(WGPUAdapter adapter, WGPU_NULLABLE WGPUDeviceDescriptor const* descriptor, WGPURequestDeviceCallbackInfo callbackInfo) {
    PreparedDeviceDescriptor prepared(adapter, descriptor);
    DeviceHooks* hooks = InstallDeviceHooks(prepared.Get());
    RequestDeviceContext* context = new RequestDeviceContext{callbackInfo.callback, callbackInfo.userdata1, callbackInfo.userdata2, hooks};
    WGPURequestDeviceCallbackInfo ours = callbackInfo;
    ours.callback = OnRequestDevice;
    ours.userdata1 = context;
    ours.userdata2 = nullptr;
    return Procs().adapterRequestDevice(adapter, prepared.Get(), ours);
}

WGPU_EXPORT WGPUDevice wgpuAdapterCreateDevice(WGPUAdapter adapter, WGPU_NULLABLE WGPUDeviceDescriptor const* descriptor) {
    PreparedDeviceDescriptor prepared(adapter, descriptor);
    DeviceHooks* hooks = InstallDeviceHooks(prepared.Get());
    WGPUDevice device = Procs().adapterCreateDevice(adapter, prepared.Get());
    if (device != nullptr) {
        RegisterDevice(hooks, device);
    }
    ReleaseHooks(hooks);
    return device;
}

WGPU_EXPORT void wgpuDeviceGetFeatures(WGPUDevice device, WGPUSupportedFeatures* features) {
    if (features == nullptr) {
        return;
    }
    WGPUSupportedFeatures dawn = WGPU_SUPPORTED_FEATURES_INIT;
    Procs().deviceGetFeatures(device, &dawn);
    std::vector<WGPUFeatureName> all = TranslatedFeatures(
        dawn, [device](WGPUFeatureName feature) { return Procs().deviceHasFeature(device, feature) != 0; },
        device != nullptr ? DeviceMaxImmediateSize(device) : 0);
    Procs().supportedFeaturesFreeMembers(dawn);
    FillSupportedFeatures(all, features);
}

WGPU_EXPORT WGPUBool wgpuDeviceHasFeature(WGPUDevice device, WGPUFeatureName feature) {
    uint32_t value = static_cast<uint32_t>(feature);
    if (IsNativeFeature(value)) {
        uint32_t dawn = DawnFeatureFor(value);
        if (dawn == kNoDawnFeature) {
            return false;
        }
        if (dawn == 0) {
            return ImmediatesAvailable(DeviceMaxImmediateSize(device));
        }
        value = dawn;
    }
    return Procs().deviceHasFeature(device, static_cast<WGPUFeatureName>(value));
}

WGPU_EXPORT WGPUStatus wgpuDeviceGetLimits(WGPUDevice device, WGPULimits* limits) {
    return GetLimitsWithNative(
        limits, [](void* object, WGPULimits* out) { return Procs().deviceGetLimits(static_cast<WGPUDevice>(object), out); }, device);
}

WGPU_EXPORT WGPUSampler wgpuDeviceCreateSampler(WGPUDevice device, WGPU_NULLABLE WGPUSamplerDescriptor const* descriptor) {
    if (descriptor == nullptr) {
        return Procs().deviceCreateSampler(device, descriptor);
    }
    WGPUSamplerDescriptor copy = *descriptor;
    ChainUnlinker chain(&copy.nextInChain, kNativeSTypes, kNativeSTypeCount);
    const WGPUSamplerDescriptorExtras* extras = reinterpret_cast<const WGPUSamplerDescriptorExtras*>(chain.Find(WGPUSType_SamplerDescriptorExtras));
    if (extras != nullptr && extras->samplerBorderColor != WGPUSamplerBorderColor_Undefined) {
        Log(WGPULogLevel_Warn, "wgpuDeviceCreateSampler: sampler border colours are not available with this engine; the border colour is ignored");
    }
    return Procs().deviceCreateSampler(device, &copy);
}

WGPU_EXPORT void wgpuSupportedFeaturesFreeMembers(WGPUSupportedFeatures supportedFeatures) {
    // Every WGPUSupportedFeatures this library hands out was allocated by FillSupportedFeatures.
    std::free(const_cast<WGPUFeatureName*>(supportedFeatures.features));
}

WGPU_EXPORT void wgpuSurfaceConfigure(WGPUSurface surface, WGPUSurfaceConfiguration const* config) {
    if (config == nullptr) {
        Procs().surfaceConfigure(surface, config);
        return;
    }
    WGPUSurfaceConfiguration copy = *config;
    ChainUnlinker chain(&copy.nextInChain, kNativeSTypes, kNativeSTypeCount);
    Procs().surfaceConfigure(surface, &copy);
}

}  // extern "C"
