// wgpuCodebrixDeviceGetD3d12Info / wgpuCodebrixTextureGetD3d12Info on Dawn's Direct3D 12 backend.
//
// Dawn's public headers give the device's objects: dawn::native::d3d12::GetD3D12Device and GetD3D12CommandQueue
// (D3D12Backend.h) and dawn::native::d3d::GetDXGIAdapter of the device's adapter (D3DBackend.h). Each returns a
// ComPtr holding its own reference; the device keeps the objects alive, so the raw pointers handed out stay valid
// while the device lives (the struct's contract: COM pointers owned by the engine, no reference added).
// The texture's ID3D12Resource lives in the internal dawn::native::d3d12::Texture: Dawn patch
// dawn-patches/0003-codebrix-d3d12-texture-info.patch adds the accessor used below. The Windows build always applies
// the Dawn patches, so the reference is a plain one (COFF has no weak references to fall back on).

#include <cstdint>

#include "layer.h"

#if defined(CODEBRIX_WEBGPU_D3D12)
#ifndef NOMINMAX
#define NOMINMAX
#endif
#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#include <dawn/native/D3D12Backend.h>
#include <dawn/native/D3DBackend.h>

// The ID3D12Resource, DXGI_FORMAT and sample count of a texture on the Direct3D 12 backend (Dawn patch 0003).
extern "C" bool codebrix_dawn_d3d12_texture_info(WGPUTexture texture, void** resource, uint32_t* format, uint32_t* sampleCount);
#endif

namespace codebrix::webgpu {

#if defined(CODEBRIX_WEBGPU_D3D12)

WGPUStatus DeviceD3d12Info(WGPUDevice device, WGPUCodebrixD3d12DeviceInfo* info) {
    if (device == nullptr || info == nullptr || DeviceBackend(device) != WGPUBackendType_D3D12) {
        return WGPUStatus_Error;
    }
    Microsoft::WRL::ComPtr<ID3D12Device> d3dDevice = dawn::native::d3d12::GetD3D12Device(device);
    Microsoft::WRL::ComPtr<ID3D12CommandQueue> queue = dawn::native::d3d12::GetD3D12CommandQueue(device);
    WGPUAdapter adapter = Procs().deviceGetAdapter(device);  // a new reference
    if (adapter == nullptr) {
        return WGPUStatus_Error;
    }
    Microsoft::WRL::ComPtr<IDXGIAdapter> dxgiAdapter = dawn::native::d3d::GetDXGIAdapter(adapter);
    Procs().adapterRelease(adapter);
    if (d3dDevice == nullptr || queue == nullptr || dxgiAdapter == nullptr) {
        Log(WGPULogLevel_Error, "wgpuCodebrixDeviceGetD3d12Info: the device's Direct3D 12 objects could not be read");
        return WGPUStatus_Error;
    }

    info->adapter = dxgiAdapter.Get();
    info->device = d3dDevice.Get();
    info->queue = queue.Get();
    return WGPUStatus_Success;
}

WGPUStatus TextureD3d12Info(WGPUTexture texture, WGPUCodebrixD3d12TextureInfo* info) {
    if (texture == nullptr || info == nullptr) {
        return WGPUStatus_Error;
    }
    void* resource = nullptr;
    uint32_t format = 0;
    uint32_t sampleCount = 0;
    if (!codebrix_dawn_d3d12_texture_info(texture, &resource, &format, &sampleCount)) {
        return WGPUStatus_Error;
    }
    info->resource = resource;
    info->format = format;
    info->sampleCount = sampleCount;
    return WGPUStatus_Success;
}

#else  // !CODEBRIX_WEBGPU_D3D12

WGPUStatus DeviceD3d12Info(WGPUDevice, WGPUCodebrixD3d12DeviceInfo*) {
    return WGPUStatus_Error;
}

WGPUStatus TextureD3d12Info(WGPUTexture, WGPUCodebrixD3d12TextureInfo*) {
    return WGPUStatus_Error;
}

#endif  // CODEBRIX_WEBGPU_D3D12

}  // namespace codebrix::webgpu
