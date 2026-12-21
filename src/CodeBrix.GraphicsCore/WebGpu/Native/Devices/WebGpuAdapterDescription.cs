namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// A managed copy of an adapter's <see cref="AdapterInfo" />: its name, vendor, backend and type. Read it with
/// <see cref="FromAdapter(Adapter)" />; <see cref="WebGpuDevice.AdapterInfo" /> is the one a device runs on.
/// </summary>
public sealed class WebGpuAdapterDescription
{
    private WebGpuAdapterDescription(AdapterInfo info)
    {
        Name = WgpuString.ToManaged(info.Device) ?? string.Empty;
        Vendor = WgpuString.ToManaged(info.Vendor) ?? string.Empty;
        Architecture = WgpuString.ToManaged(info.Architecture) ?? string.Empty;
        Description = WgpuString.ToManaged(info.Description) ?? string.Empty;
        Backend = info.BackendType;
        AdapterType = info.AdapterType;
        VendorId = info.VendorID;
        DeviceId = info.DeviceID;
    }

    /// <summary>The adapter's name, for example <c>Intel(R) UHD Graphics</c> or <c>llvmpipe (LLVM 19.1.7, 256 bits)</c>.</summary>
    public string Name { get; }

    /// <summary>The vendor or driver name the backend reports (may be empty).</summary>
    public string Vendor { get; }

    /// <summary>The architecture (may be empty).</summary>
    public string Architecture { get; }

    /// <summary>The driver description (may be empty).</summary>
    public string Description { get; }

    /// <summary>The native GPU API the adapter runs on.</summary>
    public BackendType Backend { get; }

    /// <summary>Discrete GPU, integrated GPU, CPU (a software adapter) or unknown.</summary>
    public AdapterType AdapterType { get; }

    /// <summary>The PCI vendor id (0 when unknown).</summary>
    public uint VendorId { get; }

    /// <summary>The PCI device id (0 when unknown).</summary>
    public uint DeviceId { get; }

    /// <summary>True for a software adapter (<see cref="AdapterType" /> is <see cref="Native.AdapterType.CPU" />).</summary>
    public bool IsSoftware => AdapterType == AdapterType.CPU;

    /// <summary>Reads an adapter's info.</summary>
    /// <param name="adapter">The adapter.</param>
    /// <returns>The description, or null when the adapter is null or reports no info.</returns>
    public static unsafe WebGpuAdapterDescription FromAdapter(Adapter adapter)
    {
        if (adapter.IsNull) return null;
        AdapterInfo info = default;
        if (WebGpu.AdapterGetInfo(adapter, &info) != Status.Success) return null;
        try
        {
            return new WebGpuAdapterDescription(info);
        }
        finally
        {
            WebGpu.AdapterInfoFreeMembers(info);
        }
    }

    /// <summary>Describes the adapter.</summary>
    /// <returns>For example <c>llvmpipe (LLVM 19.1.7, 256 bits) (Vulkan, CPU)</c>.</returns>
    public override string ToString() => Name + " (" + Backend + ", " + AdapterType + ")";
}
