#!/usr/bin/env python3
# Copies the binding generator's C# output (run on the trimmed specs) into CodeBrix.GraphicsCore:
# namespace CodeBrix.WebGpu.Native -> CodeBrix.GraphicsCore.WebGpu.Native, library codebrix_wgpu -> CodeBrixSkia,
# the wgpu.h MultiDrawIndirect pair pointed at their wgpuCodebrix* exports, generator banners removed.
# Functions.g.cs is written with its LibraryImport declarations; tools/native-layer/native_layer.py must run next.
# Usage: python3 -I port_generated.py <generator scratch root> <CodeBrix.GraphicsCore repo root>
import os
import re
import sys

gen, repo = sys.argv[1], sys.argv[2]
src = os.path.join(gen, 'src/CodeBrix.WebGpu.Native/Generated')
dst = os.path.join(repo, 'src/CodeBrix.GraphicsCore/WebGpu/Native/Generated')
os.makedirs(dst, exist_ok=True)

MULTI = {
    'wgpuRenderPassEncoderMultiDrawIndirect': 'wgpuCodebrixRenderPassEncoderMultiDrawIndirect',
    'wgpuRenderPassEncoderMultiDrawIndexedIndirect': 'wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect',
}

DOC_FIXES = [
    # The declarations end up in CodeBrix.GraphicsCore.Desktop (tools/native-layer/native_layer.py).
    ('one <c>LibraryImport</c> per C function,', 'one method per C function,'),
    ('Not implemented by the engine: calling it ENDS THE PROCESS. Never call it.',
     'Not implemented by the engine. Never call it.'),
    ('Implemented, but ENDS THE PROCESS on the inputs or states its note names',
     'Implemented, but fails hard on the inputs or states its note names'),
    ('Without it any uncaptured validation error ENDS THE PROCESS - keep risky work inside error scopes.',
     'Without it uncaptured validation errors are only logged - keep risky work inside error scopes.'),
    ('Ownership is retained by wgpu-native; callers must not release or destroy it.',
     'Ownership is retained by the library; callers must not release or destroy it.'),
    ('parameters used by wgpu-native.', 'parameters of the wgpu-native extension API.'),
    # What this library does with shaders in SPIR-V, window surfaces and border colors.
    ('''    /// Calls <c>wgpuDeviceCreateShaderModule</c>.
    /// </summary>
''',
     '''    /// Calls <c>wgpuDeviceCreateShaderModule</c>.
    /// </summary>
    /// <remarks>
    /// It takes WGSL (<see cref="ShaderSourceWGSL" />). A descriptor with SPIR-V in its chain is refused like a shader that
    /// does not compile: the module is in error, and the device gets a validation error that says what to do.
    /// </remarks>
'''),
    ('''    /// Calls <c>wgpuDeviceCreateShaderModuleSpirV</c>.
    /// </summary>
''',
     '''    /// Calls <c>wgpuDeviceCreateShaderModuleSpirV</c>, which refuses every module: this library does not accept SPIR-V.
    /// The module it returns is in error, and the device gets a validation error. Translate the shader to WGSL
    /// (<c>ShaderTranslator.Translate</c> of the package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever) and pass the WGSL
    /// to <see cref="DeviceCreateShaderModule" />.
    /// </summary>
'''),
    ('''/// Descriptor for creating a SPIR-V shader module.
/// </summary>
''',
     '''/// Descriptor for creating a SPIR-V shader module, which this library refuses: see <see cref="WebGpu.DeviceCreateShaderModuleSpirV" />.
/// </summary>
'''),
    ('''/// Mirrors <c>WGPUShaderSourceSPIRV</c>.
/// </summary>
''',
     '''/// A shader in SPIR-V, which this library refuses: chained in <see cref="ShaderModuleDescriptor" /> it makes
/// <see cref="WebGpu.DeviceCreateShaderModule" /> return a module in error. Translate the shader to WGSL
/// (<c>ShaderTranslator.Translate</c> of the package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever) and chain
/// <see cref="ShaderSourceWGSL" />.
/// </summary>
'''),
    ('''    /// Enable passing SPIR-V shaders to <see cref="WebGpu.DeviceCreateShaderModule" />,
    /// via <see cref="ShaderSourceSPIRV" />.
''',
     '''    /// SPIR-V shaders in <see cref="WebGpu.DeviceCreateShaderModule" />. Never offered: this library refuses them
    /// (<see cref="ShaderSourceSPIRV" />). An instance that asks for it is created without it.
'''),
    ('''    /// Some operation timed out while trying to acquire the frame.
''',
     '''    /// The window system gave no image back within the time limit, for example because the window is hidden, minimised or
    /// covered. There is no texture. Nothing is wrong with the surface: draw and present nothing, and try again at the next
    /// frame.
'''),
    ('''    /// Returns <c>NULL</c> and <see cref="SurfaceGetCurrentTextureStatus.Error" /> if the surface is not configured.
    /// </para>
''',
     '''    /// Returns <c>NULL</c> and <see cref="SurfaceGetCurrentTextureStatus.Error" /> if the surface is not configured.
    /// </para>
    /// <para>
    /// Waits until the window system has an image for the window. While it holds them back, the call gives up after a time
    /// limit (a second on Linux and macOS) with <see cref="SurfaceGetCurrentTextureStatus.Timeout" /> and no texture.
    /// </para>
'''),
    ('''    /// interface of the SwapChainPanel that will be wrapped by the <see cref="Surface" />.
''',
     '''    /// interface of the SwapChainPanel that will be wrapped by the <see cref="Surface" />. Any other COM interface pointer of the panel
    /// will do. The surface holds a reference until it is released. The same as <see cref="SurfaceDescriptorFromWindowsWinUISwapChainPanel" />.
'''),
    ('''/// Mirrors <c>WGPUSamplerDescriptorExtras</c>.
/// </summary>
''',
     '''/// Chained in <see cref="SamplerDescriptor" /> to ask for a border color. The desktop engine has none: it accepts the struct
/// and ignores it, with a warning to the log callback (<see cref="WebGpu.SetLogCallback" />).
/// </summary>
'''),
    # What the specification has not described yet.
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If <see cref="BufferDescriptor.MappedAtCreation" />''',
     '''    /// Creates a <see cref="Buffer" />.
    /// </para>
    /// <para>
    /// If <see cref="BufferDescriptor.MappedAtCreation" />'''),
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If any argument is non-finite, produces a NonFiniteFloatValueError.
''',
     '''    /// Sets the viewport of the draws that follow: the rectangle of the attachments, in pixels, that they fill, and the range
    /// that their depths are mapped to.
    /// </para>
    /// <para>
    /// If any argument is non-finite, produces a NonFiniteFloatValueError.
'''),
    ('''/// TODO
/// </para>
/// <para>
/// Releasing the last ref to a <c>WGPUDevice</c>''',
     '''/// A connection to an <see cref="Adapter" />, with the features and limits that were asked for. Everything else on the GPU is
/// created with it and belongs to it.
/// </para>
/// <para>
/// Releasing the last ref to a <c>WGPUDevice</c>'''),
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float DepthBiasSlopeScale;
''',
     '''    /// The depth bias that is added in proportion to the slope of the primitive.
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float DepthBiasSlopeScale;
'''),
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float DepthBiasClamp;
''',
     '''    /// The largest depth bias of a fragment (the smallest for a negative value); 0 for no limit.
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float DepthBiasClamp;
'''),
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float LodMinClamp;
''',
     '''    /// The lowest level of detail (the most detailed mip level) that is sampled.
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float LodMinClamp;
'''),
    ('''    /// TODO
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float LodMaxClamp;
''',
     '''    /// The highest level of detail (the least detailed mip level) that is sampled.
    /// </para>
    /// <para>
    /// If non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    public float LodMaxClamp;
'''),
    (''' in the JS API. (TODO: If the JS API changes not to
/// distinguish these cases, then this distinction doesn't matter and we can
/// remove this documentation.)
''',
     ''' in the JS API.
'''),
]


def strip_banner(text):
    lines = text.split('\n')
    i = 0
    while i < len(lines) and lines[i].startswith('//'):
        i += 1
    while i < len(lines) and lines[i] == '':
        i += 1
    return '\n'.join(lines[i:])

for name in sorted(os.listdir(src)):
    text = open(os.path.join(src, name), encoding='utf-8').read()
    text = strip_banner(text)
    text = text.replace('namespace CodeBrix.WebGpu.Native;', 'namespace CodeBrix.GraphicsCore.WebGpu.Native;')
    text = text.replace('[LibraryImport("codebrix_wgpu"', '[LibraryImport("CodeBrixSkia"')
    for old, new in MULTI.items():
        text = text.replace('EntryPoint = "' + old + '")', 'EntryPoint = "' + new + '")')
    text = text.replace('the codebrix_wgpu native library', 'the CodeBrixSkia native library')
    text = text.replace('codebrix_wgpu native library', 'CodeBrixSkia native library')
    text = text.replace('codebrix_wgpu library', 'CodeBrixSkia library')
    text = text.replace('CodeBrix.WebGpu.Native', 'CodeBrix.GraphicsCore.WebGpu.Native')
    text = text.replace(' (include/codebrix_wgpu_procs.h in the package); Rust: include/codebrix_wgpu_procs.rs.', ' (codebrix_wgpu_procs.h).')
    text = text.replace('include/codebrix_wgpu_procs.h', 'codebrix_wgpu_procs.h')
    # Doc text that described wgpu-native behaviour and is wrong on Dawn.
    for old_doc, new_doc in DOC_FIXES:
        text = text.replace(old_doc, new_doc)
    if 'codebrix_wgpu"' in text:
        raise SystemExit('unconverted library name in ' + name)
    open(os.path.join(dst, name), 'w', encoding='utf-8', newline='\n').write(text)
    print('wrote', name)
