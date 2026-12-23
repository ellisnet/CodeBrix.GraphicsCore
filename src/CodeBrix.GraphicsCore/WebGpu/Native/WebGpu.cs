using System;
using CodeBrix.GraphicsCore.WebGpu.Native.Interop;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>The hand-written half of the generated <see cref="WebGpu" /> import class.</summary>
public static unsafe partial class WebGpu
{
    /// <summary>The library name every import asks for; the resolver maps it to the platform's file.</summary>
    public const string LibraryName = WgpuLibrary.LibraryName;

    // Installs the DllImportResolver before any import can run, so a first call that does not go through
    // CodeBrixWebGpuNative.EnsureLoaded still finds the native under runtimes/<rid>/native/.
    static WebGpu()
    {
        WgpuLibrary.EnsureResolverInstalled();
    }

    /// <summary>
    /// Polls or waits for the device's queue without ever ending the process (<c>wgpuCodebrixDevicePoll</c>): every
    /// failure - a timeout, a lost device, a submission index this device never returned - comes back as the result.
    /// Callbacks of finished work run during the call.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="wait">True to block until the submission finished or <paramref name="timeout" /> passed; false for one non-blocking poll.</param>
    /// <param name="timeout">The longest wait; <see cref="TimeSpan.Zero" /> or less waits without limit. Ignored when <paramref name="wait" /> is false.</param>
    /// <param name="submissionIndex">The submission to wait for (from <see cref="QueueSubmitForIndex" />), or null for the most recent one.</param>
    /// <returns>The outcome.</returns>
    public static CodebrixPollResult PollDevice(Device device, bool wait, TimeSpan timeout, ulong? submissionIndex = null)
    {
        ulong nanoseconds = timeout <= TimeSpan.Zero ? 0UL : Math.Max(1UL, (ulong)timeout.Ticks * 100UL);
        ulong index = submissionIndex.GetValueOrDefault();
        CodebrixPollResult result = CodebrixPollResult.Error;
        CodebrixDevicePoll(device, wait ? 1u : 0u, nanoseconds, submissionIndex.HasValue ? &index : null, &result);
        return result;
    }

    /// <summary>The adapter's capabilities compared with the WebGPU baseline (<c>wgpuCodebrixAdapterGetDownlevelCapabilities</c>).</summary>
    /// <param name="adapter">The adapter.</param>
    /// <returns>The capabilities.</returns>
    /// <exception cref="WgpuException">The adapter is null.</exception>
    public static CodebrixDownlevelCapabilities GetDownlevelCapabilities(Adapter adapter)
    {
        CodebrixDownlevelCapabilities capabilities = default;
        if (CodebrixAdapterGetDownlevelCapabilities(adapter, &capabilities) != Status.Success)
        {
            throw new WgpuException("wgpuCodebrixAdapterGetDownlevelCapabilities failed (null adapter).");
        }

        return capabilities;
    }

    /// <summary>
    /// What the adapter allows for one texture format (<c>wgpuCodebrixAdapterGetTextureFormatFeatures</c>), without the
    /// flags the native library reports although the engine then refuses them.
    /// </summary>
    /// <remarks>
    /// The answer is for a device that is created with every feature of the adapter that concerns the format. The engine
    /// goes by the features enabled on the DEVICE, so request them: <see cref="FeatureName.TextureFormatsTier1" />,
    /// <see cref="DawnFeatures.Unorm16TextureFormats" /> and <see cref="DawnFeatures.Unorm16Filterable" /> for the 16-bit
    /// normalised formats. The raw call <see cref="CodebrixAdapterGetTextureFormatFeatures" />, and native modules that
    /// use the function table, get the uncorrected answer: R32Uint and R32Sint as multisampled, and the 16-bit normalised
    /// formats as resolvable, blendable and filterable whatever the features.
    /// </remarks>
    /// <param name="adapter">The adapter.</param>
    /// <param name="format">The format.</param>
    /// <returns>The allowed usages and feature flags.</returns>
    /// <exception cref="WgpuException">The adapter is null or the format unknown to the library.</exception>
    public static CodebrixTextureFormatFeatures GetTextureFormatFeatures(Adapter adapter, TextureFormat format)
    {
        CodebrixTextureFormatFeatures features = default;
        if (CodebrixAdapterGetTextureFormatFeatures(adapter, format, &features) != Status.Success)
        {
            throw new WgpuException("wgpuCodebrixAdapterGetTextureFormatFeatures failed for format " + format + " (null adapter or unknown format).");
        }

        features.Flags &= ~RefusedFormatFeatures(format, feature => AdapterHasFeature(adapter, feature) != 0);
        return features;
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
                if (!hasFeature(DawnFeatures.Unorm16TextureFormats)) refused |= CodebrixTextureFormatFeatureFlags.MultisampleResolve;
                if (!hasFeature(FeatureName.TextureFormatsTier1)) refused |= CodebrixTextureFormatFeatureFlags.Blendable;
                break;
            default:
                return refused;
        }

        if (!hasFeature(DawnFeatures.Unorm16TextureFormats) && !hasFeature(DawnFeatures.Unorm16Filterable))
        {
            refused |= CodebrixTextureFormatFeatureFlags.Filterable;
        }

        return refused;
    }
}
