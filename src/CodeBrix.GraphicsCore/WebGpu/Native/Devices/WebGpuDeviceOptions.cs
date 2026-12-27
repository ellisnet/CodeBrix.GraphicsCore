using System;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>How <see cref="WebGpuDevice.Create(WebGpuDeviceOptions)" /> creates its instance, adapter and device.</summary>
public sealed class WebGpuDeviceOptions
{
    /// <summary>
    /// Where the work should run: a hardware GPU, the software (CPU) adapter, or a GPU with the software adapter as the
    /// fallback. Default <see cref="WebGpuRenderPath.GpuAuto" />.
    /// </summary>
    public WebGpuRenderPath RenderPath { get; set; } = WebGpuRenderPath.GpuAuto;

    /// <summary>
    /// The backends the instance may use. Default <see cref="InstanceBackend.Primary" />: the platform's own (Vulkan on
    /// Linux, Metal on macOS, Direct3D 12 or Vulkan on Windows - WARP, the Windows software adapter, is reached through
    /// Direct3D 12).
    /// </summary>
    public InstanceBackend Backends { get; set; } = InstanceBackend.Primary;

    /// <summary>The adapter power preference. Default <see cref="PowerPreference.HighPerformance" />.</summary>
    public PowerPreference PowerPreference { get; set; } = PowerPreference.HighPerformance;

    /// <summary>A label for the device, shown in native validation messages and debuggers. Default null.</summary>
    public string Label { get; set; }

    /// <summary>Standard WebGPU features the device must have (the request fails when the adapter lacks one). Empty by default.</summary>
    public IList<FeatureName> RequiredFeatures { get; set; } = new List<FeatureName>();

    /// <summary>The limits the device must have, or null (the default) for the WebGPU defaults.</summary>
    public Limits? RequiredLimits { get; set; }

    /// <summary>
    /// Called for every WebGPU error that no error scope catches, with its type and message, or null (the default:
    /// such errors go to the callback of <see cref="WebGpu.SetLogCallback" />, or without one to <see cref="System.Diagnostics.Trace" />). It runs on whichever thread made the failing
    /// call, while the engine holds the device's error lock: copy what you need and return - never call WebGPU from it.
    /// An exception it throws is swallowed.
    /// </summary>
    public Action<ErrorType, string> UncapturedError { get; set; }

    /// <summary>
    /// Called once when the device is lost (including <see cref="DeviceLostReason.Destroyed" /> when it is disposed),
    /// or null (the default). It may run on any thread; never call WebGPU from it. An exception it throws is swallowed.
    /// <see cref="WebGpuDevice.IsLost" /> reports the loss either way.
    /// </summary>
    public Action<DeviceLostReason, string> DeviceLost { get; set; }
}
