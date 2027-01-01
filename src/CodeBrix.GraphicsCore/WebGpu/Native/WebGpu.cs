using System;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>The hand-written half of the generated <see cref="WebGpu" /> class.</summary>
public static unsafe partial class WebGpu
{
    /// <summary>The library name every import asks for; the resolver maps it to the platform's file.</summary>
    public const string LibraryName = GraphicsCoreNativeLibraries.SkiaLibraryName;

    private static readonly NativeWebGpu Backend;

    // An explicit static constructor, so that nothing is created before the first call.
    static WebGpu()
    {
        Backend = NativeBackend.Require(LibraryName).CreateWebGpu();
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

    /// <summary>
    /// Runs code that submits to the device's NATIVE queue by itself (on Android the <c>VkQueue</c> of
    /// <see cref="CodebrixDeviceGetVulkanInfo" />), for example to wait for a semaphore of another renderer. Until it returns
    /// nothing else uses the queue: WebGPU and the drawing library neither submit nor present. What was submitted before stays
    /// before it, and what comes later after it.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="action">The code. It must not wait for the GPU and must not call this library.</param>
    /// <returns>False, without running it, when the device is lost.</returns>
    /// <exception cref="PlatformNotSupportedException">Everywhere but on Android.</exception>
    public static bool RunOnNativeQueue(Device device, Action action) => NativeBackend.Require(LibraryName).RunOnNativeQueue(device, action);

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
    /// What the adapter allows for one texture format (<c>wgpuCodebrixAdapterGetTextureFormatFeatures</c>).
    /// </summary>
    /// <remarks>
    /// The answer is for a device that is created with every feature of the adapter that concerns the format. The engine
    /// goes by the features enabled on the DEVICE, so request them: <see cref="FeatureName.TextureFormatsTier1" />,
    /// <see cref="WebGpuExtendedFeatures.Unorm16TextureFormats" /> and <see cref="WebGpuExtendedFeatures.Unorm16Filterable" /> for the 16-bit
    /// normalised formats, and <see cref="NativeFeature.TextureAdapterSpecificFormatFeatures" /> where the adapter has it,
    /// for what it can do with any format beyond the WebGPU standard.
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

        features.Flags &= ~NativeBackend.Current.RefusedFormatFeatures(format, feature => AdapterHasFeature(adapter, feature) != 0);
        return features;
    }
}
