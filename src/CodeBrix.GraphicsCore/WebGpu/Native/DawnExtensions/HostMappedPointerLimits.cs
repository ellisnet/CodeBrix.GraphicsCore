using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chained in <see cref="Limits" /> when asking an adapter or a device for its limits: receives the alignment
/// <see cref="BufferHostMappedPointer" /> needs. For queries only; it has no effect in a device's required limits. It
/// belongs to an optional feature outside the WebGPU standard (<see cref="WebGpuExtendedFeatures.HostMappedPointer" />),
/// available with the desktop engine (Linux, macOS and Windows).
/// </summary>
/// <remarks>C type: <c>WGPUDawnHostMappedPointerLimits</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct HostMappedPointerLimits
{
    /// <summary>The <see cref="SType" /> value that identifies this struct in <see cref="ChainedStruct.SType" />.</summary>
    public const SType StructType = (SType)0x00050043;

    /// <summary>The chain header; its <c>sType</c> must be <see cref="StructType" />.</summary>
    public ChainedStruct Chain;

    /// <summary>
    /// The alignment in bytes, for the pointer and for the buffer's size. <see cref="uint.MaxValue" /> when
    /// <see cref="WebGpuExtendedFeatures.HostMappedPointer" /> is not available.
    /// </summary>
    public uint HostMappedPointerAlignment;
}
