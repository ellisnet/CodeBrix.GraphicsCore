namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Where WebGPU work should run - on a hardware GPU, or on the operating system's software (CPU) adapter - and what to
/// do when the preferred one is missing. <see cref="WebGpuDevice" /> and <see cref="WebGpuAdapters" /> take it, and so
/// does CodeBrix.GraphicsCore.Graphics3D's <c>GraphicsContextOptions.RenderPath</c>.
/// </summary>
/// <remarks>
/// <para>
/// The value states the application's INTENT, so there is no separate "allow fallback" flag: an application that
/// would rather run slowly than not at all asks for <see cref="GpuAuto" />; one that is pointless without a real GPU
/// asks for <see cref="GpuNoFallback" /> and gets a clear failure instead of a silently slow device.
/// </para>
/// <para>
/// The software adapter is the WebGPU fallback adapter of the platform: WARP (part of Windows, through Direct3D 12)
/// on Windows, and Mesa's lavapipe (through Vulkan; the Debian package mesa-vulkan-drivers) on Linux. macOS has none.
/// What actually runs is reported once, at creation, as a <see cref="WebGpuActiveRenderPath" />.
/// </para>
/// </remarks>
public enum WebGpuRenderPath
{
    /// <summary>
    /// Use a hardware GPU adapter; when there is none, use the software adapter instead - with no exception, and with
    /// one notice per process written to <see cref="System.Diagnostics.Trace" /> at information level. Fails only when
    /// there is neither. The default.
    /// </summary>
    GpuAuto = 0,

    /// <summary>
    /// Use a hardware GPU adapter, and fail with a clear error naming what is missing when there is none. A software
    /// (CPU-type) adapter is refused even when it is the only adapter the engine offers.
    /// </summary>
    GpuNoFallback = 1,

    /// <summary>
    /// Use the software adapter even where a hardware GPU exists: no GPU driver involved, the same output on every
    /// machine with the same software adapter. Fails with a clear error when there is no software adapter (always on
    /// macOS).
    /// </summary>
    Cpu = 2,
}
