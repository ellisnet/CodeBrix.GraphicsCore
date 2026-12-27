using System;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The WebGPU operations, as calls into CodeBrixSkia.</summary>
internal sealed unsafe partial class DesktopWebGpu : NativeWebGpu
{
    /// <summary>
    /// Installs the import resolver before any import can run, so a first call that does not go through
    /// <see cref="CodeBrixWebGpuNative.EnsureLoaded" /> still finds the native under <c>runtimes/&lt;rid&gt;/native/</c>.
    /// </summary>
    public DesktopWebGpu() => WgpuLibrary.EnsureResolverInstalled();

    // By hand: the engine says nothing of an error on a device without an uncaptured-error callback.
    internal override Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo)
    {
        DeviceDescriptor request = descriptor != null ? *descriptor : default;
        UncapturedErrorLog.Install(&request);
        return Native.AdapterRequestDevice(adapter, &request, callbackInfo);
    }

    internal override void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata)
    {
        UncapturedErrorLog.SetLogCallback(callback, userdata);
        Native.SetLogCallback(callback, userdata);
    }

    internal override void SetLogLevel(LogLevel level)
    {
        UncapturedErrorLog.SetLogLevel(level);
        Native.SetLogLevel(level);
    }

    /// <summary>
    /// The flags the engine refuses for a format, whatever the native library's own table says. The rules are Dawn's
    /// (<c>ComputeFormatCapabilities</c> and <c>sampleTypeForNorm16Formats</c> in its <c>Format.cpp</c>).
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="hasFeature">Whether a feature is there.</param>
    /// <returns>The flags to clear; none for a format the table has right.</returns>
    internal static CodebrixTextureFormatFeatureFlags RefusedFormatFeatures(TextureFormat format, Func<FeatureName, bool> hasFeature)
    {
        CodebrixTextureFormatFeatureFlags refused = CodebrixTextureFormatFeatureFlags.None;
        switch (format)
        {
            case TextureFormat.R32Uint:
            case TextureFormat.R32Sint:
                return CodebrixTextureFormatFeatureFlags.MultisampleX4;
            case TextureFormat.R16Snorm:
            case TextureFormat.RG16Snorm:
            case TextureFormat.RGBA16Snorm:
                refused |= CodebrixTextureFormatFeatureFlags.MultisampleResolve;
                break;
            case TextureFormat.R16Unorm:
            case TextureFormat.RG16Unorm:
            case TextureFormat.RGBA16Unorm:
                if (!hasFeature(WebGpuExtendedFeatures.Unorm16TextureFormats)) refused |= CodebrixTextureFormatFeatureFlags.MultisampleResolve;
                if (!hasFeature(FeatureName.TextureFormatsTier1)) refused |= CodebrixTextureFormatFeatureFlags.Blendable;
                break;
            default:
                return refused;
        }

        if (!hasFeature(WebGpuExtendedFeatures.Unorm16TextureFormats) && !hasFeature(WebGpuExtendedFeatures.Unorm16Filterable))
        {
            refused |= CodebrixTextureFormatFeatureFlags.Filterable;
        }

        return refused;
    }
}
