#!/usr/bin/env python3
# Trims CodeBrix.WebGpu's hand-written codebrix_wgpu.h to the CodeBrix.GraphicsCore contract (api version 5).
# Usage: python3 -I trim_codebrix_header.py <original codebrix_wgpu.h> <output>
import re
import sys

DROP_TYPES = ['WGPUCodebrixSType', 'WGPUCodebrixVulkanAdoptDescriptor', 'WGPUCodebrixD3d12AdoptDescriptor',
              'WGPUCodebrixMetalAdoptDescriptor', 'WGPUCodebrixVulkanAdoptRequirements',
              'WGPUCodebrixPipelineCacheDescriptor', 'WGPUCodebrixPipelineDescriptorExtras']
DROP_FUNCS = ['CodebrixInstanceAdoptVulkanDevice', 'CodebrixInstanceAdoptD3d12Device', 'CodebrixInstanceAdoptMetalDevice',
              'CodebrixVulkanGetAdoptRequirements', 'CodebrixVulkanAdoptRequirementsFreeMembers',
              'CodebrixDeviceCreatePipelineCache', 'CodebrixAdapterGetPipelineCacheKey', 'CodebrixPipelineCacheGetData',
              'CodebrixPipelineCacheAddRef', 'CodebrixPipelineCacheRelease']

lines = open(sys.argv[1], encoding='utf-8').read().split('\n')


def comment_start(index):
    """Index of the first line of the /** */ comment that ends right above `index`, or `index`."""
    j = index - 1
    if j >= 0 and lines[j].strip().endswith('*/'):
        while j >= 0 and not lines[j].strip().startswith('/**'):
            j -= 1
        return j
    return index


remove = set()
for i, line in enumerate(lines):
    for t in DROP_TYPES:
        if re.match(r'^\} ' + t + r'\b', line):
            k = i
            while not lines[k].startswith('typedef '):
                k -= 1
            remove.update(range(comment_start(k), i + 1))
    if 'WGPUCodebrixPipelineCacheImpl' in line:
        remove.update(range(comment_start(i), i + 1))
    for f in DROP_FUNCS:
        if re.search(r'\(\*WGPUProc' + f + r'\)', line) or re.search(r'\bwgpu' + f + r'\(', line):
            remove.update(range(comment_start(i), i + 1))

out = [l for i, l in enumerate(lines) if i not in remove]
text = '\n'.join(out)
text = re.sub(r'\n{3,}', '\n\n', text)
text = text.replace('#define WGPU_CODEBRIX_API_VERSION (4)', '#define WGPU_CODEBRIX_API_VERSION (5)')
head_end = text.index('#ifndef CODEBRIX_WGPU_H_')
text = """/**
 * @file codebrix_wgpu.h
 *
 * CodeBrix extensions to the WebGPU C API, implemented by the CodeBrixSkia native library on Dawn. The
 * CodeBrix.GraphicsCore.WebGpu.Native binding was generated from the same contract (api version 5).
 *
 * Include after Dawn's webgpu.h and wgpu.h. Every function here is exported on every runtime identifier. A function
 * for a backend the platform does not have returns WGPUStatus_Error (or NULL) and sets no output; call
 * wgpuCodebrixDeviceGetBackend first. wgpuCodebrixGetProcStatus tells which functions always fail with this engine.
 */

""" + text[head_end:]
text = text.replace('#include "webgpu.h"', '#include <webgpu/webgpu.h>')
open(sys.argv[2], 'w', encoding='utf-8', newline='\n').write(text)
