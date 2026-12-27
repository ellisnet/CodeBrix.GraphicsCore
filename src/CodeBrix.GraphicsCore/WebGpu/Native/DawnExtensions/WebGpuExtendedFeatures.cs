namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Optional features outside the WebGPU standard, which <see cref="FeatureName" /> does not name. They are available with
/// the desktop engine (Linux, macOS and Windows), as far as the adapter supports them. Use them like any other feature:
/// ask with <see cref="WebGpu.AdapterHasFeature" />, which returns 0 where a feature is not supported, and request the
/// feature when the device is created.
/// </summary>
public static class WebGpuExtendedFeatures
{
    /// <summary>
    /// Buffers over memory the application owns (<c>WGPUFeatureName_HostMappedPointer</c>): see
    /// <see cref="BufferHostMappedPointer" />.
    /// </summary>
    public const FeatureName HostMappedPointer = (FeatureName)0x0005000F;

    /// <summary>
    /// The formats R16Unorm, RG16Unorm and RGBA16Unorm as filterable, multisampled and resolvable colour targets, without
    /// blending (<c>WGPUFeatureName_Unorm16TextureFormats</c>).
    /// </summary>
    public const FeatureName Unorm16TextureFormats = (FeatureName)0x0005000C;

    /// <summary>
    /// Filtered sampling of the 16-bit normalised formats, Unorm and Snorm (<c>WGPUFeatureName_Unorm16Filterable</c>). It
    /// adds no format: that takes <see cref="FeatureName.TextureFormatsTier1" /> or <see cref="Unorm16TextureFormats" />.
    /// </summary>
    public const FeatureName Unorm16Filterable = (FeatureName)0x0005003D;
}
