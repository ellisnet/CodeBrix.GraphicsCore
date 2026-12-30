using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chained in <see cref="ShaderModuleDescriptor" />, beside a SPIR-V source, it chose how the engine reads the SPIR-V. This
/// library refuses SPIR-V (see <see cref="ShaderSourceSPIRV" />), so the struct has no effect.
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
    /// 1 to accept derivatives (and texture samples that need them) in control flow the engine cannot prove uniform. In WGSL
    /// the directive <c>diagnostic(off, derivative_uniformity);</c> does that.
    /// </summary>
    public uint AllowNonUniformDerivatives;
}
