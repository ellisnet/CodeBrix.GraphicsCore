using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chained in <see cref="ShaderModuleDescriptor" />, beside the SPIR-V source, to choose how the engine reads the SPIR-V.
/// It is an optional extension outside the WebGPU standard, available with the desktop engine (Linux, macOS and Windows).
/// </summary>
/// <remarks>C type: <c>WGPUDawnShaderModuleSPIRVOptionsDescriptor</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct ShaderModuleSPIRVOptionsDescriptor
{
    /// <summary>The <see cref="SType" /> value that identifies this struct in <see cref="ChainedStruct.SType" />.</summary>
    public const SType StructType = (SType)0x0005000B;

    /// <summary>The chain header; its <c>sType</c> must be <see cref="StructType" />.</summary>
    public ChainedStruct Chain;

    /// <summary>
    /// 1 to accept derivatives (and texture samples that need them) in control flow the engine cannot prove uniform, which
    /// it refuses otherwise; 0 to refuse them.
    /// </summary>
    public uint AllowNonUniformDerivatives;
}
