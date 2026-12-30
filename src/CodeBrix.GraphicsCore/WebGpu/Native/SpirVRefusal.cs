using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// The answer to shaders in SPIR-V, for every platform. Some SPIR-V modules, valid ones included, end the process in the
/// engine's shader compiler, so none gets there: each is answered like a shader that does not compile, with a module that is
/// in error and a validation error of the device, whose message says what to do instead. The native layer of the desktop
/// libraries refuses them as well (wrappers.cpp, with the same text), for native code that calls it directly.
/// </summary>
internal static unsafe class SpirVRefusal
{
    /// <summary>What the error says. The same text as <c>kSpirVRefused</c> in the native layer.</summary>
    public const string Message =
        "This library does not accept SPIR-V: its shader compiler cannot handle every SPIR-V module, and one that it cannot "
        + "handle would end the process. Translate the shader to WGSL with ShaderTranslator.Translate of the package "
        + "CodeBrix.GraphicsCore.Shader.ApacheLicenseForever, and pass the WGSL (ShaderSourceWGSL).";

    // WGPUSType_DawnShaderSourceSPIRV: the desktop engine's own struct for the same.
    private const SType DawnShaderSourceSpirV = (SType)0x00050053;

    private static readonly object Gate = new object();
    private static InstanceFeatureName* features; // kept as long as the process: the engine's own list is a constant too
    private static nuint featureCount;

    /// <summary>Whether a shader module's chain has a SPIR-V source.</summary>
    /// <param name="descriptor">The descriptor, or null.</param>
    /// <returns>True when the module must be refused.</returns>
    public static bool IsIn(ShaderModuleDescriptor* descriptor)
    {
        if (descriptor == null) return false;
        for (ChainedStruct* node = descriptor->NextInChain; node != null; node = node->Next)
        {
            if (node->SType == ShaderSourceSPIRV.StructType || node->SType == DawnShaderSourceSpirV) return true;
        }

        return false;
    }

    /// <summary>Takes the feature "shader modules from SPIR-V" out of the engine's list of instance features.</summary>
    /// <param name="supported">The engine's answer, or null.</param>
    public static void RemoveFeature(SupportedInstanceFeatures* supported)
    {
        if (supported == null) return;
        lock (Gate)
        {
            if (features == null)
            {
                InstanceFeatureName* list = (InstanceFeatureName*)NativeMemory.Alloc(supported->FeatureCount + 1, sizeof(InstanceFeatureName));
                for (nuint index = 0; index < supported->FeatureCount; index++)
                {
                    if (supported->Features[index] != InstanceFeatureName.ShaderSourceSPIRV) list[featureCount++] = supported->Features[index];
                }

                features = list;
            }

            supported->Features = features;
            supported->FeatureCount = featureCount;
        }
    }
}
