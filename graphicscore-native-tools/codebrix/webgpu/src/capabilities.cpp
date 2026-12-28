// wgpuCodebrixAdapterGetTextureFormatFeatures on Dawn: the WebGPU texture format capability tables, widened by the
// optional features the adapter has (float32-filterable, float32-blendable, rg11b10ufloat-renderable,
// bgra8unorm-storage, texture-formats-tier1 / tier2, Dawn's unorm16 formats, the compressed families).
// The rules are those of ComputeFormatCapabilities() and BuildFormatTable() in Dawn's src/dawn/native/Format.cpp:
// compare them after a Dawn update. A flag here is a promise that Dawn accepts the use on a device with the features.

#include "layer.h"

namespace codebrix::webgpu {

namespace {

struct Caps {
    bool known = false;
    bool available = true;  // false when the format's feature is missing: no usages at all
    bool render = false;
    bool blend = false;
    bool multisample = false;
    bool resolve = false;
    bool filter = false;
    bool storageWrite = false;
    bool storageRead = false;
    bool storageReadWrite = false;
    bool depthStencil = false;
    bool copy = true;
};

// A renderable, blendable, multisampled, resolvable, filterable colour format (unorm / float).
void FullColor(Caps& c) {
    c.known = c.render = c.blend = c.multisample = c.resolve = c.filter = true;
}

// A renderable, multisampled integer format.
void IntegerColor(Caps& c, bool multisample) {
    c.known = c.render = true;
    c.multisample = multisample;
}

void Storage(Caps& c, bool read, bool write, bool readWrite) {
    c.storageRead = c.storageRead || read;
    c.storageWrite = c.storageWrite || write;
    c.storageReadWrite = c.storageReadWrite || readWrite;
}

template <typename Has>
Caps Compute(WGPUTextureFormat format, Has has) {
    const bool tier2 = has(WGPUFeatureName_TextureFormatsTier2);
    const bool tier1 = tier2 || has(WGPUFeatureName_TextureFormatsTier1);
    // Without it (an adapter that only has WebGPU's compatibility mode) most integer and float formats lose
    // multisampling, and the two-channel 32-bit ones storage.
    const bool core = has(WGPUFeatureName_CoreFeaturesAndLimits);
    const bool unorm16 = has(WGPUFeatureName_Unorm16TextureFormats);
    const bool norm16Filterable = unorm16 || has(WGPUFeatureName_Unorm16Filterable);
    const bool float32Filterable = has(WGPUFeatureName_Float32Filterable);
    const bool float32Blendable = has(WGPUFeatureName_Float32Blendable);
    Caps c;
    switch (format) {
        case WGPUTextureFormat_R8Unorm:
            FullColor(c);
            Storage(c, tier1, tier1, tier2);
            break;
        case WGPUTextureFormat_R8Snorm:
        case WGPUTextureFormat_RG8Snorm:
            c.known = c.filter = true;
            if (tier1) {
                c.render = c.blend = c.multisample = c.resolve = true;
                Storage(c, true, true, false);
            }
            break;
        case WGPUTextureFormat_R8Uint:
        case WGPUTextureFormat_R8Sint:
            IntegerColor(c, core);
            Storage(c, tier1, tier1, tier2);
            break;
        case WGPUTextureFormat_R16Unorm:
        case WGPUTextureFormat_RG16Unorm:
        case WGPUTextureFormat_RGBA16Unorm:
            c.known = true;
            if (tier1 || unorm16) {
                c.render = c.multisample = true;
                c.resolve = unorm16;
                c.blend = tier1;
                c.filter = norm16Filterable;
                Storage(c, tier1, tier1, false);
            } else {
                c.available = false;
            }
            break;
        case WGPUTextureFormat_R16Snorm:
        case WGPUTextureFormat_RG16Snorm:
        case WGPUTextureFormat_RGBA16Snorm:
            c.known = true;
            if (tier1) {
                c.render = c.multisample = c.blend = true;  // never resolvable
                c.filter = norm16Filterable;
                Storage(c, true, true, false);
            } else {
                c.available = false;
            }
            break;
        case WGPUTextureFormat_R16Uint:
        case WGPUTextureFormat_R16Sint:
            IntegerColor(c, core);
            Storage(c, tier1, tier1, tier2);
            break;
        case WGPUTextureFormat_R16Float:
            FullColor(c);
            Storage(c, tier1, tier1, tier2);
            break;
        case WGPUTextureFormat_RG8Unorm:
            FullColor(c);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RG8Uint:
        case WGPUTextureFormat_RG8Sint:
            IntegerColor(c, core);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_R32Float:
            c.known = c.render = true;
            c.multisample = core;
            c.filter = float32Filterable;
            c.blend = float32Blendable;
            Storage(c, true, true, true);
            break;
        case WGPUTextureFormat_R32Uint:
        case WGPUTextureFormat_R32Sint:
            IntegerColor(c, false);
            Storage(c, true, true, true);
            break;
        case WGPUTextureFormat_RG16Uint:
        case WGPUTextureFormat_RG16Sint:
            IntegerColor(c, core);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RG16Float:
            FullColor(c);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RGBA8Unorm:
            FullColor(c);
            Storage(c, true, true, tier2);
            break;
        case WGPUTextureFormat_RGBA8UnormSrgb:
            FullColor(c);
            break;
        case WGPUTextureFormat_BGRA8UnormSrgb:
            FullColor(c);
            c.available = core;
            break;
        case WGPUTextureFormat_RGBA8Snorm:
            c.known = c.filter = true;
            Storage(c, true, true, false);
            if (tier1) {
                c.render = c.blend = c.multisample = c.resolve = true;
            }
            break;
        case WGPUTextureFormat_RGBA8Uint:
        case WGPUTextureFormat_RGBA8Sint:
            IntegerColor(c, core);
            Storage(c, true, true, tier2);
            break;
        case WGPUTextureFormat_BGRA8Unorm:
            FullColor(c);
            Storage(c, false, has(WGPUFeatureName_BGRA8UnormStorage), false);
            break;
        case WGPUTextureFormat_RGB10A2Uint:
            IntegerColor(c, core);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RGB10A2Unorm:
            FullColor(c);
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RG11B10Ufloat:
            c.known = c.filter = true;
            if (tier1 || has(WGPUFeatureName_RG11B10UfloatRenderable)) {
                c.render = c.blend = c.multisample = c.resolve = true;
            }
            Storage(c, tier1, tier1, false);
            break;
        case WGPUTextureFormat_RGB9E5Ufloat:
            c.known = c.filter = true;
            break;
        case WGPUTextureFormat_RG32Float:
        case WGPUTextureFormat_RGBA32Float:
            c.known = c.render = true;
            c.filter = float32Filterable;
            c.blend = float32Blendable;
            if (format == WGPUTextureFormat_RGBA32Float) {
                Storage(c, true, true, tier2);
            } else {
                Storage(c, core, core, false);
            }
            break;
        case WGPUTextureFormat_RG32Uint:
        case WGPUTextureFormat_RG32Sint:
            IntegerColor(c, false);
            Storage(c, core, core, false);
            break;
        case WGPUTextureFormat_RGBA16Uint:
        case WGPUTextureFormat_RGBA16Sint:
            IntegerColor(c, core);
            Storage(c, true, true, tier2);
            break;
        case WGPUTextureFormat_RGBA16Float:
            FullColor(c);
            c.multisample = c.resolve = core;
            Storage(c, true, true, tier2);
            break;
        case WGPUTextureFormat_RGBA32Uint:
        case WGPUTextureFormat_RGBA32Sint:
            IntegerColor(c, false);
            Storage(c, true, true, tier2);
            break;
        case WGPUTextureFormat_Stencil8:
        case WGPUTextureFormat_Depth16Unorm:
        case WGPUTextureFormat_Depth32Float:
            c.known = c.render = c.multisample = c.depthStencil = true;
            break;
        case WGPUTextureFormat_Depth24Plus:
        case WGPUTextureFormat_Depth24PlusStencil8:
            c.known = c.render = c.multisample = c.depthStencil = true;
            c.copy = false;
            break;
        case WGPUTextureFormat_Depth32FloatStencil8:
            c.known = c.render = c.multisample = c.depthStencil = true;
            c.available = has(WGPUFeatureName_Depth32FloatStencil8);
            break;
        default: {
            uint32_t value = static_cast<uint32_t>(format);
            if (value >= WGPUTextureFormat_BC1RGBAUnorm && value <= WGPUTextureFormat_BC7RGBAUnormSrgb) {
                c.known = c.filter = true;
                c.available = has(WGPUFeatureName_TextureCompressionBC);
            } else if (value >= WGPUTextureFormat_ETC2RGB8Unorm && value <= WGPUTextureFormat_EACRG11Snorm) {
                c.known = c.filter = true;
                c.available = has(WGPUFeatureName_TextureCompressionETC2);
            } else if (value >= WGPUTextureFormat_ASTC4x4Unorm && value <= WGPUTextureFormat_ASTC12x12UnormSrgb) {
                c.known = c.filter = true;
                c.available = has(WGPUFeatureName_TextureCompressionASTC);
            } else if (value >= WGPUTextureFormat_R8BG8Biplanar420Unorm && value <= WGPUTextureFormat_OpaqueYCbCrAndroid) {
                c.known = c.filter = true;
                c.copy = false;
                c.available = has(WGPUFeatureName_DawnMultiPlanarFormats);
            }
            break;
        }
    }
    return c;
}

}  // namespace

WGPUStatus TextureFormatFeatures(WGPUAdapter adapter, WGPUTextureFormat format, WGPUCodebrixTextureFormatFeatures* out) {
    if (adapter == nullptr || out == nullptr) {
        return WGPUStatus_Error;
    }
    Caps c = Compute(format, [adapter](WGPUFeatureName feature) { return Procs().adapterHasFeature(adapter, feature) != 0; });
    if (!c.known) {
        return WGPUStatus_Error;
    }
    out->allowedUsages = WGPUTextureUsage_None;
    out->flags = WGPUCodebrixTextureFormatFeatureFlags_None;
    if (!c.available) {
        return WGPUStatus_Success;
    }
    WGPUTextureUsage usages = WGPUTextureUsage_TextureBinding;
    if (c.copy) {
        usages |= WGPUTextureUsage_CopySrc | WGPUTextureUsage_CopyDst;
    }
    if (c.render) {
        usages |= WGPUTextureUsage_RenderAttachment;
    }
    if (c.storageRead || c.storageWrite || c.storageReadWrite) {
        usages |= WGPUTextureUsage_StorageBinding;
    }
    WGPUCodebrixTextureFormatFeatureFlags flags = WGPUCodebrixTextureFormatFeatureFlags_None;
    if (c.filter) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_Filterable;
    }
    if (c.multisample) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_MultisampleX4;
    }
    if (c.resolve) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_MultisampleResolve;
    }
    if (c.storageRead) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_StorageReadOnly;
    }
    if (c.storageWrite) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_StorageWriteOnly;
    }
    if (c.storageReadWrite) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_StorageReadWrite;
    }
    if (c.blend) {
        flags |= WGPUCodebrixTextureFormatFeatureFlags_Blendable;
    }
    out->allowedUsages = usages;
    out->flags = flags;
    return WGPUStatus_Success;
}

}  // namespace codebrix::webgpu
