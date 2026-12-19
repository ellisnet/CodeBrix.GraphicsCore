// wgpuCodebrixDeviceGetVulkanInfo / wgpuCodebrixTextureGetVulkanInfo on Dawn's Vulkan backend.
//
// Dawn's public Vulkan header gives the VkInstance and vkGetInstanceProcAddr of a device. The VkDevice comes from
// dawn::native::vulkan::GetVkDevice, which Dawn defines (src/dawn/native/vulkan/VulkanBackend.cpp) but does not
// declare in its public header; it links because Dawn is compiled into the same library. The VkPhysicalDevice is
// found by the device and driver UUIDs Dawn reports for the adapter, and the VkQueue is queue 0 of the first
// graphics + compute queue family - the queue Dawn creates (DeviceVk.cpp, "Find a universal queue family").

#include <cstring>
#include <vector>

#include "layer.h"

#if defined(CODEBRIX_WEBGPU_VULKAN)
#include <dawn/native/VulkanBackend.h>

namespace dawn::native::vulkan {
VkDevice GetVkDevice(WGPUDevice device);
}  // namespace dawn::native::vulkan

// The VkImage, VkFormat and sample count of a texture. Defined only when the native build applies the optional
// Dawn patch that adds it (graphicscore-native-tools/codebrix/webgpu/dawn-patches/); without it this weak
// reference is null and wgpuCodebrixTextureGetVulkanInfo reports WGPUStatus_Error.
extern "C" bool codebrix_dawn_vk_texture_info(WGPUTexture texture, uint64_t* image, uint32_t* format, uint32_t* sampleCount)
    __attribute__((weak, visibility("hidden")));
#endif

namespace codebrix::webgpu {

#if defined(CODEBRIX_WEBGPU_VULKAN)

namespace {

VkPhysicalDevice FindPhysicalDevice(VkInstance instance, PFN_vkGetInstanceProcAddr getInstanceProcAddr, WGPUDevice device) {
    auto enumerate = reinterpret_cast<PFN_vkEnumeratePhysicalDevices>(getInstanceProcAddr(instance, "vkEnumeratePhysicalDevices"));
    if (enumerate == nullptr) {
        return VK_NULL_HANDLE;
    }
    uint32_t count = 0;
    if (enumerate(instance, &count, nullptr) != VK_SUCCESS || count == 0) {
        return VK_NULL_HANDLE;
    }
    std::vector<VkPhysicalDevice> physicalDevices(count);
    if (enumerate(instance, &count, physicalDevices.data()) != VK_SUCCESS) {
        return VK_NULL_HANDLE;
    }
    physicalDevices.resize(count);
    if (count == 1) {
        return physicalDevices[0];
    }

    dawn::native::vulkan::AdapterPropertiesVulkanUUIDs uuids;
    WGPUAdapterInfo info = WGPU_ADAPTER_INFO_INIT;
    info.nextInChain = reinterpret_cast<WGPUChainedStruct*>(static_cast<wgpu::ChainedStructOut*>(&uuids));
    if (Procs().deviceGetAdapterInfo(device, &info) != WGPUStatus_Success) {
        return VK_NULL_HANDLE;
    }
    Procs().adapterInfoFreeMembers(info);

    auto properties2 = reinterpret_cast<PFN_vkGetPhysicalDeviceProperties2>(getInstanceProcAddr(instance, "vkGetPhysicalDeviceProperties2"));
    if (properties2 == nullptr) {
        properties2 = reinterpret_cast<PFN_vkGetPhysicalDeviceProperties2>(getInstanceProcAddr(instance, "vkGetPhysicalDeviceProperties2KHR"));
    }
    if (properties2 == nullptr) {
        return VK_NULL_HANDLE;
    }
    for (VkPhysicalDevice physicalDevice : physicalDevices) {
        VkPhysicalDeviceIDProperties ids{};
        ids.sType = VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_ID_PROPERTIES;
        VkPhysicalDeviceProperties2 properties{};
        properties.sType = VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PROPERTIES_2;
        properties.pNext = &ids;
        properties2(physicalDevice, &properties);
        if (std::memcmp(ids.deviceUUID, uuids.deviceUUID.data(), VK_UUID_SIZE) == 0 &&
            std::memcmp(ids.driverUUID, uuids.driverUUID.data(), VK_UUID_SIZE) == 0) {
            return physicalDevice;
        }
    }
    return VK_NULL_HANDLE;
}

}  // namespace

WGPUStatus DeviceVulkanInfo(WGPUDevice device, WGPUCodebrixVulkanDeviceInfo* info) {
    if (device == nullptr || info == nullptr || DeviceBackend(device) != WGPUBackendType_Vulkan) {
        return WGPUStatus_Error;
    }
    VkInstance instance = dawn::native::vulkan::GetInstance(device);
    auto getInstanceProcAddr = reinterpret_cast<PFN_vkGetInstanceProcAddr>(
        dawn::native::vulkan::GetInstanceProcAddr(device, "vkGetInstanceProcAddr"));
    VkDevice vkDevice = dawn::native::vulkan::GetVkDevice(device);
    if (instance == VK_NULL_HANDLE || getInstanceProcAddr == nullptr || vkDevice == VK_NULL_HANDLE) {
        return WGPUStatus_Error;
    }

    VkPhysicalDevice physicalDevice = FindPhysicalDevice(instance, getInstanceProcAddr, device);
    if (physicalDevice == VK_NULL_HANDLE) {
        Log(WGPULogLevel_Error, "wgpuCodebrixDeviceGetVulkanInfo: the device's VkPhysicalDevice could not be identified");
        return WGPUStatus_Error;
    }

    auto familyProperties = reinterpret_cast<PFN_vkGetPhysicalDeviceQueueFamilyProperties>(
        getInstanceProcAddr(instance, "vkGetPhysicalDeviceQueueFamilyProperties"));
    auto getDeviceProcAddr = reinterpret_cast<PFN_vkGetDeviceProcAddr>(getInstanceProcAddr(instance, "vkGetDeviceProcAddr"));
    if (familyProperties == nullptr || getDeviceProcAddr == nullptr) {
        return WGPUStatus_Error;
    }
    uint32_t familyCount = 0;
    familyProperties(physicalDevice, &familyCount, nullptr);
    std::vector<VkQueueFamilyProperties> families(familyCount);
    familyProperties(physicalDevice, &familyCount, families.data());
    constexpr VkQueueFlags kUniversal = VK_QUEUE_GRAPHICS_BIT | VK_QUEUE_COMPUTE_BIT;
    uint32_t family = familyCount;
    for (uint32_t i = 0; i < familyCount; ++i) {
        if ((families[i].queueFlags & kUniversal) == kUniversal) {
            family = i;
            break;
        }
    }
    auto getDeviceQueue = reinterpret_cast<PFN_vkGetDeviceQueue>(getDeviceProcAddr(vkDevice, "vkGetDeviceQueue"));
    if (family == familyCount || getDeviceQueue == nullptr) {
        return WGPUStatus_Error;
    }
    VkQueue queue = VK_NULL_HANDLE;
    getDeviceQueue(vkDevice, family, 0, &queue);

    uint32_t apiVersion = VK_API_VERSION_1_0;
    auto enumerateVersion = reinterpret_cast<PFN_vkEnumerateInstanceVersion>(getInstanceProcAddr(VK_NULL_HANDLE, "vkEnumerateInstanceVersion"));
    if (enumerateVersion != nullptr) {
        enumerateVersion(&apiVersion);
    }

    info->instance = instance;
    info->physicalDevice = physicalDevice;
    info->device = vkDevice;
    info->queue = queue;
    info->queueFamilyIndex = family;
    info->queueIndex = 0;
    info->instanceApiVersion = apiVersion;
    info->getInstanceProcAddr = reinterpret_cast<void*>(getInstanceProcAddr);
    info->enabledInstanceExtensionCount = 0;
    info->enabledInstanceExtensions = nullptr;
    info->enabledDeviceExtensionCount = 0;
    info->enabledDeviceExtensions = nullptr;
    return WGPUStatus_Success;
}

bool HasTextureVulkanAccessor() {
    return codebrix_dawn_vk_texture_info != nullptr;
}

WGPUStatus TextureVulkanInfo(WGPUTexture texture, WGPUCodebrixVulkanTextureInfo* info) {
    if (texture == nullptr || info == nullptr || !HasTextureVulkanAccessor()) {
        return WGPUStatus_Error;
    }
    uint64_t image = 0;
    uint32_t format = 0;
    uint32_t sampleCount = 0;
    if (!codebrix_dawn_vk_texture_info(texture, &image, &format, &sampleCount)) {
        return WGPUStatus_Error;
    }
    info->image = reinterpret_cast<void*>(static_cast<uintptr_t>(image));
    info->format = format;
    info->sampleCount = sampleCount;
    return WGPUStatus_Success;
}

#else  // !CODEBRIX_WEBGPU_VULKAN

WGPUStatus DeviceVulkanInfo(WGPUDevice, WGPUCodebrixVulkanDeviceInfo*) {
    return WGPUStatus_Error;
}

bool HasTextureVulkanAccessor() {
    return false;
}

WGPUStatus TextureVulkanInfo(WGPUTexture, WGPUCodebrixVulkanTextureInfo*) {
    return WGPUStatus_Error;
}

#endif  // CODEBRIX_WEBGPU_VULKAN

}  // namespace codebrix::webgpu
