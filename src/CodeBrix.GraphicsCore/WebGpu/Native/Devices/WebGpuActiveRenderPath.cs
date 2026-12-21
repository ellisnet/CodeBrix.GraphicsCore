namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Which kind of adapter a device actually runs on - the outcome of a <see cref="WebGpuRenderPath" />, decided once
/// when the adapter is chosen.
/// </summary>
public enum WebGpuActiveRenderPath
{
    /// <summary>A hardware GPU adapter (discrete, integrated or of unknown type, but not a software adapter).</summary>
    Gpu = 0,

    /// <summary>The software (CPU-type) adapter: WARP on Windows, Mesa's lavapipe on Linux.</summary>
    Cpu = 1,
}
