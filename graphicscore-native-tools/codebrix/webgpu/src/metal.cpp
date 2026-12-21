// wgpuDeviceGetNativeMetalDevice / wgpuQueueGetNativeMetalCommandQueue / wgpuTextureGetNativeMetalTexture on Dawn's
// Metal backend.
//
// Dawn's public MetalBackend.h has only GetMTLDevice (Objective-C callers only, no backend check); the queue's
// MTLCommandQueue and the texture's MTLTexture live in the internal dawn::native::metal::Queue / Texture. Dawn patch
// dawn-patches/0004-codebrix-metal-native-handles.patch adds the three plain-C accessors used below; each checks the
// backend and returns null for another backend, an error object, or a destroyed or multi-planar texture. The macOS
// build always applies the Dawn patches, so the references are plain ones (as on Windows for Direct3D 12).
// wgpu-native semantics: the objects are owned by the engine and handed out borrowed - no reference is added.

#include "layer.h"

#if defined(CODEBRIX_WEBGPU_METAL)
// The MTLDevice, MTLCommandQueue and MTLTexture behind a device, a queue and a texture (Dawn patch 0004).
extern "C" void* codebrix_dawn_metal_device(WGPUDevice device);
extern "C" void* codebrix_dawn_metal_command_queue(WGPUQueue queue);
extern "C" void* codebrix_dawn_metal_texture(WGPUTexture texture);
#endif

namespace codebrix::webgpu {

#if defined(CODEBRIX_WEBGPU_METAL)

void* DeviceMetalDevice(WGPUDevice device) {
    return device == nullptr ? nullptr : codebrix_dawn_metal_device(device);
}

void* QueueMetalCommandQueue(WGPUQueue queue) {
    return queue == nullptr ? nullptr : codebrix_dawn_metal_command_queue(queue);
}

void* TextureMetalTexture(WGPUTexture texture) {
    return texture == nullptr ? nullptr : codebrix_dawn_metal_texture(texture);
}

#else  // !CODEBRIX_WEBGPU_METAL

void* DeviceMetalDevice(WGPUDevice) {
    return nullptr;
}

void* QueueMetalCommandQueue(WGPUQueue) {
    return nullptr;
}

void* TextureMetalTexture(WGPUTexture) {
    return nullptr;
}

#endif  // CODEBRIX_WEBGPU_METAL

}  // namespace codebrix::webgpu
