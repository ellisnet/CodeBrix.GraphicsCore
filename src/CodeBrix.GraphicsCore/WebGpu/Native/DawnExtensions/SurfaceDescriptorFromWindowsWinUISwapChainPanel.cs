using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chained in <see cref="SurfaceDescriptor" /> to make a <see cref="Surface" /> on a WinUI <c>SwapChainPanel</c>. The struct
/// of the engine itself; <see cref="SurfaceSourceSwapChainPanel" />, that of wgpu-native, does the same.
/// </summary>
/// <remarks>C type: <c>WGPUSurfaceDescriptorFromWindowsWinUISwapChainPanel</c>. Windows only.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct SurfaceDescriptorFromWindowsWinUISwapChainPanel
{
    /// <summary>The <see cref="SType" /> value that identifies this struct in <see cref="ChainedStruct.SType" />.</summary>
    public const SType StructType = (SType)0x00050041;

    /// <summary>The chain header; its <c>sType</c> must be <see cref="StructType" />.</summary>
    public ChainedStruct Chain;

    /// <summary>
    /// A COM pointer (<c>IUnknown</c>) to the WinUI <c>SwapChainPanel</c>. The engine itself asks it for its
    /// <c>ISwapChainPanelNative</c> interface when the surface is configured, and holds a reference to the panel until the
    /// surface is released.
    /// </summary>
    public void* SwapChainPanel;
}
