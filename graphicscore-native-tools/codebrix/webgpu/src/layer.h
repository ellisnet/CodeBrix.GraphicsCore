// The CodeBrix WebGPU layer of libCodeBrixSkia: shared declarations of the layer's translation units.
//
// The layer exports every Dawn C entry point (wgpu*) itself, forwarding through Dawn's native proc table, plus
// the wgpu.h and codebrix_wgpu.h extensions implemented on Dawn. Skia's own webgpu_cpp.h calls resolve to the
// same exports, so there is exactly one Dawn per process and one set of C entry points.

#ifndef CODEBRIX_WEBGPU_LAYER_H_
#define CODEBRIX_WEBGPU_LAYER_H_

#include <dawn/native/DawnNative.h>
#include <webgpu/webgpu.h>

#include <cstddef>
#include <cstdint>
#include <string_view>

#include "codebrix_wgpu.h"
#include "wgpu.h"

namespace codebrix::webgpu {

// Dawn's native proc table: the functions every export forwards to.
inline const DawnProcTable& Procs() {
    return dawn::native::GetProcs();
}

// ---------------------------------------------------------------------------------------------- chains

// Temporarily unlinks the chained structs with the given sTypes from a chain, and links them back when it goes out
// of scope. Dawn rejects sTypes it does not know, so the wgpu-native extension structs are taken out of a
// descriptor's chain before the descriptor reaches Dawn. The chain links live in the caller's structs; they are
// restored before the export returns, so the caller sees its chain unchanged.
class ChainUnlinker {
  public:
    ChainUnlinker(WGPUChainedStruct** head, const uint32_t* sTypes, size_t sTypeCount);
    ~ChainUnlinker();
    ChainUnlinker(const ChainUnlinker&) = delete;
    ChainUnlinker& operator=(const ChainUnlinker&) = delete;

    // The first unlinked struct with this sType, or nullptr.
    WGPUChainedStruct* Find(uint32_t sType) const;

  private:
    static constexpr size_t kMaxRemoved = 8;
    struct Removed {
        WGPUChainedStruct** slot;      // the link that pointed at `node`
        WGPUChainedStruct* node;
    };
    Removed mRemoved[kMaxRemoved];
    size_t mCount = 0;
};

// The wgpu-native extension sTypes (wgpu.h), none of which Dawn knows.
inline constexpr uint32_t kNativeSTypes[] = {
    WGPUSType_DeviceExtras,          WGPUSType_NativeLimits,
    WGPUSType_InstanceExtras,        WGPUSType_SurfaceConfigurationExtras,
    WGPUSType_SamplerDescriptorExtras,
};
inline constexpr size_t kNativeSTypeCount = sizeof(kNativeSTypes) / sizeof(kNativeSTypes[0]);

// ---------------------------------------------------------------------------------------------- features

// A wgpu-native feature (WGPUNativeFeature_*) as Dawn feature: the Dawn value, 0 for a feature that needs no
// Dawn feature (see IsVirtualFeature), or kNoDawnFeature for one Dawn does not have.
inline constexpr uint32_t kNoDawnFeature = 0xFFFFFFFFu;
uint32_t DawnFeatureFor(uint32_t nativeFeature);
bool IsNativeFeature(uint32_t feature);

// ---------------------------------------------------------------------------------------------- logging

// wgpuSetLogCallback / wgpuSetLogLevel.
void SetLogCallback(WGPULogCallback callback, void* userdata);
void SetLogLevel(WGPULogLevel level);
// Sends one message to the wgpuSetLogCallback callback when its level is enabled.
void Log(WGPULogLevel level, std::string_view message);
// The Dawn logging callback every device and instance this layer creates is given.
void DawnLoggingCallback(WGPULoggingType type, WGPUStringView message, void* userdata1, void* userdata2);

// ---------------------------------------------------------------------------------------------- instances

// The backends an instance was created for (WGPUInstanceExtras.backends; 0 = all).
void SetInstanceBackends(WGPUInstance instance, WGPUInstanceBackend backends);
WGPUInstanceBackend InstanceBackends(WGPUInstance instance);
// Dawn backend types allowed by a wgpu-native backend mask, in preference order; returns the count.
size_t DawnBackendsFor(WGPUInstanceBackend mask, WGPUBackendType* out, size_t capacity);

// ---------------------------------------------------------------------------------------------- devices

// Puts the layer's hooks into a device descriptor (a copy the caller owns): fault-listener trampolines around the
// application's uncaptured-error and device-lost callbacks. Returns the hooks object; the device-lost trampoline
// releases it.
struct DeviceHooks;
DeviceHooks* InstallDeviceHooks(WGPUDeviceDescriptor* descriptor);
// Associates a created device with its hooks, so fault listeners can be added to it, gives the device the layer's
// logging callback, and lets its queue begin without submissions (ForgetQueueState). For every device the layer creates.
void RegisterDevice(DeviceHooks* hooks, WGPUDevice device);
// Drops one of the two references the hooks start with (one belongs to the device-lost trampoline, one to the
// code that creates the device).
void ReleaseHooks(DeviceHooks* hooks);

uint64_t AddFaultListener(WGPUDevice device, const WGPUCodebrixFaultCallbacks* callbacks);
WGPUStatus RemoveFaultListener(WGPUDevice device, uint64_t listenerId);

// ---------------------------------------------------------------------------------------------- queues

// For a device that was just created: drops what is recorded for the address of its queue. That is the state of an
// earlier queue, already released, whose submission indices would otherwise count as this device's.
void ForgetQueueState(WGPUDevice device);
// Submission indices (wgpuQueueSubmitForIndex) and the poll that waits for them.
uint64_t SubmitForIndex(WGPUQueue queue, size_t commandCount, const WGPUCommandBuffer* commands);
WGPUCodebrixPollResult PollDevice(WGPUDevice device, bool wait, uint64_t timeoutNs, const uint64_t* submissionIndex);

// ---------------------------------------------------------------------------------------------- capabilities

WGPUStatus TextureFormatFeatures(WGPUAdapter adapter, WGPUTextureFormat format, WGPUCodebrixTextureFormatFeatures* out);

// ---------------------------------------------------------------------------------------------- Vulkan

WGPUStatus DeviceVulkanInfo(WGPUDevice device, WGPUCodebrixVulkanDeviceInfo* info);
WGPUStatus TextureVulkanInfo(WGPUTexture texture, WGPUCodebrixVulkanTextureInfo* info);
bool HasTextureVulkanAccessor();

// ---------------------------------------------------------------------------------------------- Direct3D 12

WGPUStatus DeviceD3d12Info(WGPUDevice device, WGPUCodebrixD3d12DeviceInfo* info);
WGPUStatus TextureD3d12Info(WGPUTexture texture, WGPUCodebrixD3d12TextureInfo* info);

// ---------------------------------------------------------------------------------------------- Metal

void* DeviceMetalDevice(WGPUDevice device);
void* QueueMetalCommandQueue(WGPUQueue queue);
void* TextureMetalTexture(WGPUTexture texture);

// ---------------------------------------------------------------------------------------------- helpers

inline std::string_view ToStringView(WGPUStringView view) {
    if (view.data == nullptr) {
        return {};
    }
    return view.length == WGPU_STRLEN ? std::string_view(view.data) : std::string_view(view.data, view.length);
}

inline WGPUStringView FromStringView(std::string_view view) {
    return WGPUStringView{view.data(), view.size()};
}

WGPUBackendType DeviceBackend(WGPUDevice device);

// ---------------------------------------------------------------------------------------------- shaders

// The answer to every shader module made from SPIR-V: a module that is in error, and a validation error of the device
// (error scopes, then the uncaptured-error callback) with a message that says what to do instead.
WGPUShaderModule RefuseSpirV(WGPUDevice device, WGPUStringView label);
// wgpuDeviceCreateShaderModule of this layer: Dawn's, but SPIR-V in the chain is refused.
WGPUShaderModule CreateShaderModule(WGPUDevice device, WGPUShaderModuleDescriptor const* descriptor);

}  // namespace codebrix::webgpu

#endif  // CODEBRIX_WEBGPU_LAYER_H_
