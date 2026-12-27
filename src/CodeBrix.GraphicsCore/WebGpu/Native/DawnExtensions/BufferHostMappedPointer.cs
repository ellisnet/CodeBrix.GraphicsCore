using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chained in <see cref="BufferDescriptor" /> to make a buffer over memory the application owns, instead of memory the
/// engine allocates. The device must be created with <see cref="WebGpuExtendedFeatures.HostMappedPointer" />.
/// </summary>
/// <remarks>
/// C type: <c>WGPUBufferHostMappedPointer</c>. <see cref="Pointer" /> and the buffer's size must be multiples of
/// <see cref="HostMappedPointerLimits.HostMappedPointerAlignment" />. If a device is lost while such buffers are
/// alive, releasing it can end the process, and the dispose callbacks never come (a defect in Dawn).
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct BufferHostMappedPointer
{
    /// <summary>The <see cref="SType" /> value that identifies this struct in <see cref="ChainedStruct.SType" />.</summary>
    public const SType StructType = (SType)0x00050012;

    /// <summary>The chain header; its <c>sType</c> must be <see cref="StructType" />.</summary>
    public ChainedStruct Chain;

    /// <summary>The memory. It must stay valid until <see cref="DisposeCallback" /> runs.</summary>
    public void* Pointer;

    /// <summary>
    /// Called with <see cref="Userdata" /> when the engine no longer uses the memory. A static
    /// <see cref="UnmanagedCallersOnlyAttribute" /> method; no exception may escape it.
    /// </summary>
    public delegate* unmanaged[Cdecl]<void*, void> DisposeCallback;

    /// <summary>The value <see cref="DisposeCallback" /> receives.</summary>
    public void* Userdata;
}
