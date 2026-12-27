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
